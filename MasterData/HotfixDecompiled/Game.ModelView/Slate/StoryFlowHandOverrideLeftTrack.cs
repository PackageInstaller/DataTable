namespace Slate
{
	[UniqueElement]
	[Name("StoryFlow 左手覆写轨道")]
	[Description("StoryFlow 左手覆写轨道：以 AnimationClip 显式覆写左手姿态，压过手持物派生与 Body 派生的覆写。")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("StoryFlow 序列器/手持物")]
	public sealed class StoryFlowHandOverrideLeftTrack : StoryFlowHandOverrideTrackBase
	{
		protected override StoryFlowHandOverrideTargets targetHand => (StoryFlowHandOverrideTargets)2;

		public override string info => "左手覆写 Clip";

		public override string trackDisplayName => "StoryFlow 左手覆写轨道";
	}
}
