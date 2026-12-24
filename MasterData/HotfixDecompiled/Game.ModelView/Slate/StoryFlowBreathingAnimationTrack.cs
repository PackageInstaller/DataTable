namespace Slate
{
	[UniqueElement]
	[Name("StoryFlow 呼吸层轨道")]
	[Description("专用呼吸层轨道，Clip 行为与肢体层一致，并作为角色呼吸/附加动画层提交。")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("StoryFlow 序列器/基础动画")]
	public class StoryFlowBreathingAnimationTrack : StoryFlowAnimatorBlendTrack<StoryFlowBreathingAnimationClip>
	{
		protected override StoryFlowAnimationTrackProfile animationTrackProfile => StoryFlowAnimationTrackProfile.Breathing;

		protected override bool earlyOutWhenNoClipCoverage => (byte)(0) != 0;
	}
}
