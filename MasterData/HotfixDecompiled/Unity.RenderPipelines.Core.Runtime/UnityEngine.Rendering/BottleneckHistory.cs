namespace UnityEngine.Rendering
{
	internal class BottleneckHistory
	{
		private List<PerformanceBottleneck> m_Bottlenecks = new List<PerformanceBottleneck>();

		internal BottleneckHistogram Histogram;

		public BottleneckHistory(int initialCapacity)
		{
			m_Bottlenecks.Capacity = initialCapacity;
		}

		internal void DiscardOldSamples(int historySize)
		{
			if (WrappersManagerImpl.IsPatched(639))
			{
				WrappersManagerImpl.GetPatch(639).__Gen_Wrap_53(this, historySize);
				return;
			}
			while (m_Bottlenecks.Count >= historySize)
			{
				m_Bottlenecks.RemoveAt(0);
			}
			m_Bottlenecks.Capacity = historySize;
		}

		internal void AddBottleneckFromAveragedSample(FrameTimeSample frameHistorySampleAverage)
		{
			if (WrappersManagerImpl.IsPatched(640))
			{
				WrappersManagerImpl.GetPatch(640).__Gen_Wrap_250(this, frameHistorySampleAverage);
				return;
			}
			PerformanceBottleneck item = DetermineBottleneck(frameHistorySampleAverage);
			m_Bottlenecks.Add(item);
		}

		internal void ComputeHistogram()
		{
			if (WrappersManagerImpl.IsPatched(642))
			{
				WrappersManagerImpl.GetPatch(642).__Gen_Wrap_12(this);
				return;
			}
			BottleneckHistogram histogram = default;
			for (int i = 0; i < m_Bottlenecks.Count; i++)
			{
				switch (m_Bottlenecks[i])
				{
				case PerformanceBottleneck.Balanced:
					histogram.Balanced++;
					break;
				case PerformanceBottleneck.CPU:
					histogram.CPU++;
					break;
				case PerformanceBottleneck.GPU:
					histogram.GPU++;
					break;
				case PerformanceBottleneck.PresentLimited:
					histogram.PresentLimited++;
					break;
				}
			}
			histogram.Balanced /= m_Bottlenecks.Count;
			histogram.CPU /= m_Bottlenecks.Count;
			histogram.GPU /= m_Bottlenecks.Count;
			histogram.PresentLimited /= m_Bottlenecks.Count;
			Histogram = histogram;
		}

		private static PerformanceBottleneck DetermineBottleneck(FrameTimeSample s)
		{
			if (WrappersManagerImpl.IsPatched(641))
			{
				return WrappersManagerImpl.GetPatch(641).__Gen_Wrap_251(s);
			}
			if (s.GPUFrameTime == 0f || s.MainThreadCPUFrameTime == 0f)
			{
				return PerformanceBottleneck.Indeterminate;
			}
			float num = 0.8f * s.FullFrameTime;
			if (s.GPUFrameTime > num && s.MainThreadCPUFrameTime < num && s.RenderThreadCPUFrameTime < num)
			{
				return PerformanceBottleneck.GPU;
			}
			if (s.GPUFrameTime < num && (s.MainThreadCPUFrameTime > num || s.RenderThreadCPUFrameTime > num))
			{
				return PerformanceBottleneck.CPU;
			}
			if (s.MainThreadCPUPresentWaitTime > 0.5f && s.GPUFrameTime < num && s.MainThreadCPUFrameTime < num && s.RenderThreadCPUFrameTime < num)
			{
				return PerformanceBottleneck.PresentLimited;
			}
			return PerformanceBottleneck.Balanced;
		}

		internal void Clear()
		{
			if (WrappersManagerImpl.IsPatched(668))
			{
				WrappersManagerImpl.GetPatch(668).__Gen_Wrap_12(this);
				return;
			}
			m_Bottlenecks.Clear();
			Histogram = default;
		}
	}
}
