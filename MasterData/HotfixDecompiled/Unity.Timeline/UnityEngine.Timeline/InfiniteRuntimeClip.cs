namespace UnityEngine.Timeline
{
	internal class InfiniteRuntimeClip : RuntimeElement
	{
		private Playable m_Playable;

		private static readonly long kIntervalEnd = DiscreteTime.GetNearestTick(TimelineClip.kMaxTimeValue);

		public override long intervalStart => 0L;

		public override long intervalEnd => kIntervalEnd;

		public override bool enable
		{
			set
			{
				if (value)
				{
					m_Playable.Play();
				}
				else
				{
					m_Playable.Pause();
				}
			}
		}

		public InfiniteRuntimeClip(Playable playable)
		{
			m_Playable = playable;
		}

		public override void EvaluateAt(double localTime, FrameData frameData)
		{
			m_Playable.SetTime(localTime);
		}

		public override void DisableAt(double localTime, double rootDuration, FrameData frameData)
		{
			m_Playable.SetTime(localTime);
			enable = false;
		}
	}
}
