namespace StoryFlowSequencer
{
	public static class StoryFlowLookAtBodyTargetExtensions
	{
		public static string ToHangingName(this StoryFlowLookAtBodyTarget bodyTarget)
		{
			return bodyTarget switch
			{
				StoryFlowLookAtBodyTarget.Head => "Head", 
				StoryFlowLookAtBodyTarget.Chest => "Chest", 
				StoryFlowLookAtBodyTarget.Waist => "Waist", 
				StoryFlowLookAtBodyTarget.Hip => "Hip", 
				StoryFlowLookAtBodyTarget.RightArm => "RightArm", 
				StoryFlowLookAtBodyTarget.LeftArm => "LeftArm", 
				StoryFlowLookAtBodyTarget.RightHand => "RightHand", 
				StoryFlowLookAtBodyTarget.LeftHand => "LeftHand", 
				StoryFlowLookAtBodyTarget.RightLeg => "RightLeg", 
				StoryFlowLookAtBodyTarget.LeftLeg => "LeftLeg", 
				StoryFlowLookAtBodyTarget.RightFoot => "RightFoot", 
				StoryFlowLookAtBodyTarget.LeftFoot => "LeftFoot", 
				_ => null, 
			};
		}
	}
}
