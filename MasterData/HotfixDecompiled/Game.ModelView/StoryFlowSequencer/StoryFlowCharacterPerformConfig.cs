namespace StoryFlowSequencer
{
	[CreateAssetMenu(menuName = "StoryFlowSequencer/角色表现总配置", fileName = "StoryFlowCharacterPerformConfig")]
	public sealed class StoryFlowCharacterPerformConfig : ScriptableObject
	{
		[UnityEngine.Header("BS绑定")]
		[InspectorName("BS组合配置")]
		public StoryFlowBlendShapeCompositionConfig blendShapeCompositionConfig;

		[UnityEngine.Header("面部")]
		[InspectorName("旧角色BS分区配置")]
		public StoryFlowFaceBlendShapeMaskProfile oldFaceBlendShapeMaskProfile;

		[InspectorName("新角色BS分区配置")]
		public StoryFlowFaceBlendShapeMaskProfile newFaceBlendShapeMaskProfile;

		[UnityEngine.Header("镜像")]
		[InspectorName("动画镜像表")]
		public StoryFlowMirrorTable mirrorTable;

		[UnityEngine.Header("肢体")]
		[InspectorName("C类肢体骨骼遮罩")]
		public AvatarMask bodyBoneMask;

		[UnityEngine.Header("手部覆写")]
		[InspectorName("右手遮罩")]
		public AvatarMask handOverrideRightMask;

		[InspectorName("左手遮罩")]
		public AvatarMask handOverrideLeftMask;

		[UnityEngine.Header("眨眼闭眼")]
		[InspectorName("旧角色资产配置")]
		public StoryFlowProceduralEyesAssetProfile oldProceduralEyesAssetProfile;

		[InspectorName("新角色资产配置")]
		public StoryFlowProceduralEyesAssetProfile newProceduralEyesAssetProfile;

		[InspectorName("常驻眨眼配置")]
		public StoryFlowProceduralEyesResidentConfig proceduralEyesResidentConfig;

		[UnityEngine.Header("IK")]
		[InspectorName("程序化同步IK目标到骨骼（兜底）")]
		public bool syncFullBodyIKTargetsToBones;
	}
}
