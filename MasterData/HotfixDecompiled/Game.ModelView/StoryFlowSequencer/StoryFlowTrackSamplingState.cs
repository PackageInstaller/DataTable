namespace StoryFlowSequencer
{
	public sealed class StoryFlowTrackSamplingState
	{
		private bool _hasLastSampledRootTime;

		private float _lastSampledRootTime;

		public float GetEffectivePreviousTime(float fallbackPreviousTime)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_hasLastSampledRootTime)
					{
						return fallbackPreviousTime;
					}
					break;
				case 0:
					return _lastSampledRootTime;
				}
				num = 0;
			}
		}

		public void MarkSampled(float rootTime)
		{
			_hasLastSampledRootTime = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			_lastSampledRootTime = rootTime;
		}

		public void Reset()
		{
			_hasLastSampledRootTime = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_lastSampledRootTime = 1913848805;
		}
	}
}
