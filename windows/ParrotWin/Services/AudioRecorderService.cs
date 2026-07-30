using System;
using System.IO;
using System.Threading.Tasks;
using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace ParrotWin.Services
{
    public class AudioRecorderService : IDisposable
    {
        private WasapiCapture? _capture;
        private MemoryStream? _recordingStream;
        private WaveFileWriter? _waveWriter;

        public bool IsRecording { get; private set; }
        public event Action<float>? AudioLevelChanged;

        private readonly WaveFormat _targetFormat = new WaveFormat(16000, 16, 1); // 16kHz, 16bit, Mono for Whisper

        public void StartRecording()
        {
            if (IsRecording) return;

            _recordingStream = new MemoryStream();
            _capture = new WasapiCapture();

            var captureFormat = _capture.WaveFormat;
            _waveWriter = new WaveFileWriter(new IgnoreDisposeStream(_recordingStream), captureFormat);

            _capture.DataAvailable += (s, e) =>
            {
                if (_waveWriter != null && e.BytesRecorded > 0)
                {
                    _waveWriter.Write(e.Buffer, 0, e.BytesRecorded);

                    // Calcular RMS / Peak Level para o indicador visual
                    float maxSample = 0f;
                    int bytesPerSample = captureFormat.BitsPerSample / 8;
                    if (bytesPerSample > 0)
                    {
                        for (int i = 0; i < e.BytesRecorded; i += bytesPerSample)
                        {
                            if (bytesPerSample == 2)
                            {
                                short sample = BitConverter.ToInt16(e.Buffer, i);
                                float sample32 = sample / 32768f;
                                if (Math.Abs(sample32) > maxSample) maxSample = Math.Abs(sample32);
                            }
                            else if (bytesPerSample == 4)
                            {
                                float sample32 = BitConverter.ToSingle(e.Buffer, i);
                                if (Math.Abs(sample32) > maxSample) maxSample = Math.Abs(sample32);
                            }
                        }
                    }

                    AudioLevelChanged?.Invoke(maxSample);
                }
            };

            _capture.StartRecording();
            IsRecording = true;
        }

        public async Task<byte[]?> StopRecordingAsync()
        {
            if (!IsRecording || _capture == null || _recordingStream == null) return null;

            _capture.StopRecording();
            await Task.Delay(100);

            _waveWriter?.Flush();
            _waveWriter?.Dispose();
            _waveWriter = null;

            var originalFormat = _capture.WaveFormat;
            _capture.Dispose();
            _capture = null;
            IsRecording = false;

            byte[] rawAudioBytes = _recordingStream.ToArray();
            _recordingStream.Dispose();
            _recordingStream = null;

            if (rawAudioBytes.Length == 0) return null;

            return ResampleTo16kHzMono(rawAudioBytes, originalFormat);
        }

        private byte[] ResampleTo16kHzMono(byte[] inputBytes, WaveFormat inputFormat)
        {
            if (inputFormat.SampleRate == 16000 && inputFormat.BitsPerSample == 16 && inputFormat.Channels == 1)
            {
                return inputBytes;
            }

            using var inputStream = new MemoryStream(inputBytes);
            using var rawReader = new WaveFileReader(inputStream);
            using var resampler = new MediaFoundationResampler(rawReader, _targetFormat);

            using var outStream = new MemoryStream();
            WaveFileWriter.WriteWavFileToStream(outStream, resampler);
            return outStream.ToArray();
        }

        public void Dispose()
        {
            if (IsRecording)
            {
                _capture?.StopRecording();
            }
            _capture?.Dispose();
            _waveWriter?.Dispose();
            _recordingStream?.Dispose();
        }
    }

    internal class IgnoreDisposeStream : Stream
    {
        private readonly Stream _source;
        public IgnoreDisposeStream(Stream source) => _source = source;

        public override bool CanRead => _source.CanRead;
        public override bool CanSeek => _source.CanSeek;
        public override bool CanWrite => _source.CanWrite;
        public override long Length => _source.Length;
        public override long Position { get => _source.Position; set => _source.Position = value; }

        public override void Flush() => _source.Flush();
        public override int Read(byte[] buffer, int offset, int count) => _source.Read(buffer, offset, count);
        public override long Seek(long offset, SeekOrigin origin) => _source.Seek(offset, origin);
        public override void SetLength(long value) => _source.SetLength(value);
        public override void Write(byte[] buffer, int offset, int count) => _source.Write(buffer, offset, count);
        protected override void Dispose(bool disposing) { }
    }
}
