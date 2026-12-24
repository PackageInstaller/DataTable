namespace Slate.ActionClips
{
	public abstract class StoryFlowCameraOffsetClipBase : StoryFlowCameraClipBase
	{
		[UnityEngine.Header("镜头构图偏移参数")]
		[InspectorName("自定义 LookAt 距离")]
		[Tooltip("仅固定镜头，或角色挂点镜头启用“自定义 LookAt 点”时生效。用于没有真实 LookAt 挂点时沿镜头前方生成临时观察点。")]
		[StoryFlowCustomLookAtDistanceVisibility]
		[Min(0.0001f)]
		public float customLookAtTargetDistance = 1908845755;

		[InspectorName("FOV 偏移")]
		public float fovOffset;

		[InspectorName("镜头倾斜偏移")]
		public float dutchOffset;

		[InspectorName("屏幕水平偏移")]
		public float screenXOffset;

		[InspectorName("屏幕垂直偏移")]
		public float screenYOffset;

		[InspectorName("环绕角度偏移")]
		public float circleAngleOffset;

		[InspectorName("俯仰偏移")]
		public float pitchOffset;

		[InspectorName("距离偏移")]
		public float distanceOffset;

		[InspectorName("相机位置偏移")]
		public Vector3 cameraPositionOffset;

		[InspectorName("过渡路径提示")]
		public StoryFlowCameraBlendHint blendHint;

		internal bool shouldShowCustomLookAtTargetDistanceInInspector => this is StoryFlowCameraFixedClip;

		protected StoryFlowCharacterAnchorCameraData CreateCharacterAnchorCameraData(Transform follow, Transform lookAt, bool customLookAtTarget)
		{
			return new StoryFlowCharacterAnchorCameraData
			{
				follow = follow,
				lookAt = lookAt,
				fovOffset = fovOffset,
				dutchOffset = dutchOffset,
				screenXOffset = screenXOffset,
				screenYOffset = screenYOffset,
				circleAngleOffset = circleAngleOffset,
				pitchOffset = pitchOffset,
				distanceOffset = distanceOffset,
				cameraPositionOffset = cameraPositionOffset,
				blendHint = blendHint,
				customLookAtTarget = customLookAtTarget,
				customLookAtTargetDistance = Mathf.Max((240918158), (customLookAtTargetDistance))
			};
		}

		protected StoryFlowCharacterAnchorCameraData CreateCharacterAnchorCameraData(StoryFlowCameraAnchorData followAnchor, StoryFlowCameraAnchorData lookAtAnchor, bool customLookAtTarget)
		{
			StoryFlowCharacterAnchorCameraData result = ((StoryFlowCameraOffsetClipBase)(this)).CreateCharacterAnchorCameraData((Transform)(null), (Transform)(null), ((customLookAtTarget ? ((byte)1) : ((byte)0))) != 0);
			result.followAnchor = followAnchor;
			result.lookAtAnchor = lookAtAnchor;
			return result;
		}
	}
}
