namespace Slate
{
	[UniqueElement]
	[Name("StoryFlow 右手覆写轨道")]
	[Description("StoryFlow 右手覆写轨道：以 AnimationClip 显式覆写右手姿态，压过手持物派生与 Body 派生的覆写。")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("StoryFlow 序列器/手持物")]
	public sealed class StoryFlowHandOverrideRightTrack : StoryFlowHandOverrideTrackBase
	{
		protected override StoryFlowHandOverrideTargets targetHand => (StoryFlowHandOverrideTargets)ExprUtility.Xor((-2097817526), (-2097817525));

		public override string info => "右手覆写 Clip";

		public override string trackDisplayName => "StoryFlow 右手覆写轨道";
	}
}
