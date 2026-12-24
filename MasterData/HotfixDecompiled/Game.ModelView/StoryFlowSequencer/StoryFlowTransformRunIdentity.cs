namespace StoryFlowSequencer
{
	public readonly struct StoryFlowTransformRunIdentity(int runtimeId) : IEquatable<StoryFlowTransformRunIdentity>
	{
		public readonly int runtimeId = runtimeId;

		public bool isValid => (uint)runtimeId > (uint)(0);

		public bool Equals(StoryFlowTransformRunIdentity other)
		{
			return runtimeId == other.runtimeId;
		}

		public unsafe override bool Equals(object obj)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					StoryFlowTransformRunIdentity storyFlowTransformRunIdentity = (StoryFlowTransformRunIdentity)obj;
					return ((StoryFlowTransformRunIdentity*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Equals((storyFlowTransformRunIdentity));
				}
				default:
					num = ((!(obj is StoryFlowTransformRunIdentity)) ? 2 : 1);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override int GetHashCode()
		{
			return runtimeId;
		}
	}
}
