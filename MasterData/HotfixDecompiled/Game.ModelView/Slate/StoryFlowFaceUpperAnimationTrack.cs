namespace Slate
{
	[UniqueElement]
	[Name("StoryFlow 眉眼层轨道")]
	[Description("眉眼层 BlendShape 分区轨道，提交到 FaceUpper 层；BS 区域 mask 与清零拓扑由面部专用 Graph layer 负责。")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("StoryFlow 序列器/基础动画")]
	public class StoryFlowFaceUpperAnimationTrack : StoryFlowAnimatorBlendTrack<StoryFlowFaceUpperAnimationClip>
	{
		protected override StoryFlowAnimationTrackProfile animationTrackProfile => StoryFlowAnimationTrackProfile.FaceUpper;

		protected override bool earlyOutWhenNoClipCoverage => (byte)(0) != 0;

		protected override StoryFlowAnimationLayerSettings CreateLayerSettings()
		{
			StoryFlowAnimationLayerSettings result = ((StoryFlowAnimatorBlendTrackBase)(this)).CreateLayerSettings();
			result.faceBlendShapeMaskProfile = StoryFlowFaceBlendShapeMaskProfileResolver.Resolve((GameObject)(((CutsceneTrack)(this)).actor));
			return result;
		}
	}
}
