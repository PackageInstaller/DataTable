namespace VGame.ModelView.Biz.Audio
{
	public class WaveformData
	{
		public int OriSampleRate;

		public int Channels;

		public int OriSampleCount;

		public int DownsampledCount;

		public int DownsampledStep;

		public List<float> SamplePoints;
	}
}
