namespace StoryFlowSequencer
{
	[CreateAssetMenu(menuName = "StoryFlowSequencer/面部BS分区配置", fileName = "StoryFlowFaceBlendShapeMaskProfile")]
	public sealed class StoryFlowFaceBlendShapeMaskProfile : ScriptableObject
	{
		[UnityEngine.Header("全量清零")]
		[InspectorName("全量面部BS清零动画")]
		public AnimationClip fullFaceClearClip;

		[UnityEngine.Header("区域蒙版")]
		[InspectorName("眉眼区域BS动画")]
		public AnimationClip faceUpperMaskClip;

		[InspectorName("嘴部区域BS动画")]
		public AnimationClip faceMouthMaskClip;

		[UnityEngine.Header("骨骼清零")]
		[InspectorName("面部骨骼清零动画")]
		public AnimationClip faceBoneClearClip;
	}
}
