namespace Slate
{
	[UniqueElement]
	[Name("StoryFlow 嘴部层轨道")]
	[Description("嘴部层 BlendShape 分区轨道，提交到 FaceMouth 层；口型、闭嘴等覆写能力后续以更高优先级层接入。")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("StoryFlow 序列器/基础动画")]
	public class StoryFlowFaceMouthAnimationTrack : StoryFlowAnimatorBlendTrack<StoryFlowFaceMouthAnimationClip>
	{
		protected override StoryFlowAnimationTrackProfile animationTrackProfile => StoryFlowAnimationTrackProfile.FaceMouth;

		protected override bool earlyOutWhenNoClipCoverage => (byte)(0) != 0;

		protected override StoryFlowAnimationLayerSettings CreateLayerSettings()
		{
			StoryFlowAnimationLayerSettings result = ((StoryFlowAnimatorBlendTrackBase)(this)).CreateLayerSettings();
			result.faceBlendShapeMaskProfile = StoryFlowFaceBlendShapeMaskProfileResolver.Resolve((GameObject)(((CutsceneTrack)(this)).actor));
			return result;
		}
	}
}
