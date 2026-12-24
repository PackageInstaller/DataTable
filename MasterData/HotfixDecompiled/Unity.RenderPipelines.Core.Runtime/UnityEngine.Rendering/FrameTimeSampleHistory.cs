namespace UnityEngine.Rendering
{
	internal class FrameTimeSampleHistory
	{
		private List<FrameTimeSample> m_Samples = new List<FrameTimeSample>();

		internal FrameTimeSample SampleAverage;

		internal FrameTimeSample SampleMin;

		internal FrameTimeSample SampleMax;

		private static Func<float, float, float> s_SampleValueAdd = (float value, float other) => value + other;

		private static Func<float, float, float> s_SampleValueMin = (float value, float other) => (!(other > 0f)) ? value : Mathf.Min(value, other);

		private static Func<float, float, float> s_SampleValueMax = (float value, float other) => Mathf.Max(value, other);

		private static Func<float, float, float> s_SampleValueCountValid = (float value, float other) => (!(other > 0f)) ? value : (value + 1f);

		private static Func<float, float, float> s_SampleValueEnsureValid = (float value, float other) => (!(other > 0f)) ? 0f : value;

		private static Func<float, float, float> s_SampleValueDivide = (float value, float other) => (!(other > 0f)) ? 0f : (value / other);

		public FrameTimeSampleHistory(int initialCapacity)
		{
			m_Samples.Capacity = initialCapacity;
		}

		internal void Add(FrameTimeSample sample)
		{
			if (WrappersManagerImpl.IsPatched(635))
			{
				WrappersManagerImpl.GetPatch(635).__Gen_Wrap_250(this, sample);
			}
			else
			{
				m_Samples.Add(sample);
			}
		}

		internal void ComputeAggregateValues()
		{
			if (WrappersManagerImpl.IsPatched(636))
			{
				WrappersManagerImpl.GetPatch(636).__Gen_Wrap_12(this);
				return;
			}
			FrameTimeSample aggregate = default;
			FrameTimeSample aggregate2 = new FrameTimeSample(float.MaxValue);
			FrameTimeSample aggregate3 = new FrameTimeSample(float.MinValue);
			FrameTimeSample aggregate4 = default;
			for (int i = 0; i < m_Samples.Count; i++)
			{
				FrameTimeSample sample = m_Samples[i];
				ForEachSampleMember(ref aggregate2, sample, s_SampleValueMin);
				ForEachSampleMember(ref aggregate3, sample, s_SampleValueMax);
				ForEachSampleMember(ref aggregate, sample, s_SampleValueAdd);
				ForEachSampleMember(ref aggregate4, sample, s_SampleValueCountValid);
			}
			ForEachSampleMember(ref aggregate2, aggregate4, s_SampleValueEnsureValid);
			ForEachSampleMember(ref aggregate3, aggregate4, s_SampleValueEnsureValid);
			ForEachSampleMember(ref aggregate, aggregate4, s_SampleValueDivide);
			SampleAverage = aggregate;
			SampleMin = aggregate2;
			SampleMax = aggregate3;
			static void ForEachSampleMember(ref FrameTimeSample reference, FrameTimeSample frameTimeSample, Func<float, float, float> func)
			{
				reference.FramesPerSecond = func(reference.FramesPerSecond, frameTimeSample.FramesPerSecond);
				reference.FullFrameTime = func(reference.FullFrameTime, frameTimeSample.FullFrameTime);
				reference.MainThreadCPUFrameTime = func(reference.MainThreadCPUFrameTime, frameTimeSample.MainThreadCPUFrameTime);
				reference.MainThreadCPUPresentWaitTime = func(reference.MainThreadCPUPresentWaitTime, frameTimeSample.MainThreadCPUPresentWaitTime);
				reference.RenderThreadCPUFrameTime = func(reference.RenderThreadCPUFrameTime, frameTimeSample.RenderThreadCPUFrameTime);
				reference.GPUFrameTime = func(reference.GPUFrameTime, frameTimeSample.GPUFrameTime);
			}
		}

		internal void DiscardOldSamples(int sampleHistorySize)
		{
			if (WrappersManagerImpl.IsPatched(634))
			{
				WrappersManagerImpl.GetPatch(634).__Gen_Wrap_53(this, sampleHistorySize);
				return;
			}
			while (m_Samples.Count >= sampleHistorySize)
			{
				m_Samples.RemoveAt(0);
			}
			m_Samples.Capacity = sampleHistorySize;
		}

		internal void Clear()
		{
			if (WrappersManagerImpl.IsPatched(669))
			{
				WrappersManagerImpl.GetPatch(669).__Gen_Wrap_12(this);
			}
			else
			{
				m_Samples.Clear();
			}
		}
	}
}
