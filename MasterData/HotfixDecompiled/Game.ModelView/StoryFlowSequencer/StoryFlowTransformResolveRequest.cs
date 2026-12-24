namespace StoryFlowSequencer
{
	internal readonly struct StoryFlowTransformResolveRequest(bool hasMotionSubmission, StoryFlowMotionSubmission motionSubmission, int motionSubmitOrder, bool hasReference, StoryFlowPlacementReferenceFrame reference)
	{
		public readonly bool hasMotionSubmission = hasMotionSubmission;

		public readonly StoryFlowMotionSubmission motionSubmission = motionSubmission;

		public readonly int motionSubmitOrder = motionSubmitOrder;

		public readonly bool hasReference = hasReference;

		public readonly StoryFlowPlacementReferenceFrame reference = reference;

		public bool hasAnyInput
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return hasReference;
					case 1:
						return (byte)(1) != 0;
					}
					num = (hasMotionSubmission ? 1 : 0);
				}
			}
		}
	}
}
