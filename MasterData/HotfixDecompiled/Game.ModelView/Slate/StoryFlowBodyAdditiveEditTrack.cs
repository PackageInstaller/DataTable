namespace Slate
{
	[UniqueElement]
	[Name("StoryFlow 肢体叠加编辑轨道")]
	[Description("承载 StoryFlowBodyAdditiveEditClip，用于在肢体层动画上叠加基于骨骼姿态增量编辑的姿态修正。")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("StoryFlow 序列器/Control Rig")]
	public class StoryFlowBodyAdditiveEditTrack : StoryFlowAnimatorBlendTrack<StoryFlowBodyAdditiveEditClip>
	{
		[UnityEngine.Header("肢体叠加层")]
		[InspectorName("角色遮罩")]
		public AvatarMask mask;

		protected override StoryFlowAnimationTrackProfile animationTrackProfile => new StoryFlowAnimationTrackProfile("StoryFlow 肢体叠加编辑轨道", "叠加编辑 Clip", (StoryFlowTrackStateKind)ExprUtility.Multiply((-1691519837), (0)), (StoryFlowAnimationLayerType)2, (byte)(0) != 0, (StoryFlowAnimationSampleClock)ExprUtility.Multiply((-1691519837), (0)));

		protected override bool earlyOutWhenNoClipCoverage => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		protected override StoryFlowAnimationLayerSettings CreateLayerSettings()
		{
			StoryFlowAnimationLayerSettings result = ((StoryFlowAnimatorBlendTrackBase)(this)).CreateLayerSettings();
			result.mask = mask;
			result.blendMode = (AnimationBlendMode)(1);
			return result;
		}

		protected override void OnUpdate(float time, float previousTime)
		{
			((StoryFlowSequencerTrackBase)(this)).OnUpdate((time), (previousTime));
		}
	}
}
