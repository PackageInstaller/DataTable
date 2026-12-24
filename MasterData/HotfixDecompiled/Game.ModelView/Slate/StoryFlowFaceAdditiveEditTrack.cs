namespace Slate
{
	[UniqueElement]
	[Name("StoryFlow 表情叠加编辑轨道")]
	[Description("承载 StoryFlowFaceAdditiveEditClip，用于在原有表情动画之上叠加基于 Face Control 节点编辑的 BS 权重增量；运行时直接驱动 SkinnedMeshRenderer 的 BlendShape 权重。")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("StoryFlow 序列器/Control Rig")]
	public class StoryFlowFaceAdditiveEditTrack : StoryFlowAnimatorBlendTrack<StoryFlowFaceAdditiveEditClip>
	{
		[UnityEngine.Header("表情叠加层")]
		[InspectorName("角色遮罩（可选；表情轨道通常不需要配置，留空由 FaceAdditive 层默认拓扑处理）")]
		public AvatarMask mask;

		protected override StoryFlowAnimationTrackProfile animationTrackProfile => new StoryFlowAnimationTrackProfile("StoryFlow 表情叠加编辑轨道", "表情叠加编辑 Clip", (StoryFlowTrackStateKind)2, (StoryFlowAnimationLayerType)6, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, (StoryFlowAnimationSampleClock)ExprUtility.Multiply((-1691519837), (0)));

		protected override bool earlyOutWhenNoClipCoverage => (byte)(0) != 0;

		protected override StoryFlowAnimationLayerSettings CreateLayerSettings()
		{
			StoryFlowAnimationLayerSettings result = ((StoryFlowAnimatorBlendTrackBase)(this)).CreateLayerSettings();
			result.mask = mask;
			result.blendMode = (AnimationBlendMode)ExprUtility.Xor((-2097817526), (-2097817525));
			return result;
		}

		protected override void OnUpdate(float time, float previousTime)
		{
			((StoryFlowSequencerTrackBase)(this)).OnUpdate((time), (previousTime));
		}
	}
}
