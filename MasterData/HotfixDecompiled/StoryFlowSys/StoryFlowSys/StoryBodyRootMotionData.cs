namespace StoryFlowSys
{
	public sealed class StoryBodyRootMotionData
	{
		public IStoryBodyRootMotionSource source;

		public bool useStartTransform;

		public BodyRootMotionStartSpace startSpace;

		public bool mirror;

		public bool IsValid
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((IStoryBodyRootMotionSource)(source)).Duration > 1913848805;
					case 1:
						return (byte)(0) != 0;
					}
					num = ((source == null) ? 1 : 2);
				}
			}
		}
	}
}
