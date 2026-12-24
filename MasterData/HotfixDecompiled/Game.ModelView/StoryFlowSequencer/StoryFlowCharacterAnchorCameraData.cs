namespace StoryFlowSequencer
{
	[Serializable]
	public struct StoryFlowCharacterAnchorCameraData
	{
		[InspectorName("Follow 挂点意图")]
		public StoryFlowCameraAnchorData followAnchor;

		[InspectorName("LookAt 挂点意图")]
		public StoryFlowCameraAnchorData lookAtAnchor;

		[InspectorName("Follow 目标模式")]
		public StoryFlowCameraTargetMode followTargetMode;

		[InspectorName("LookAt 目标模式")]
		public StoryFlowCameraTargetMode lookAtTargetMode;

		[InspectorName("LookAt 成员组")]
		[Tooltip("AnchorGroup 模式的成员列表；每个成员即一个角色挂点（旧版 Gp{挂点}#{槽位}({偏移}) 串的成员）")]
		public StoryFlowCameraAnchorData[] lookAtGroupMembers;

		[InspectorName("Follow 固定点")]
		[Tooltip("SceneFixedPoint 模式的数据（场景挂点空间局部位姿）")]
		public StoryFlowCameraFixedPointData followFixedPoint;

		[InspectorName("Follow 挂点")]
		public Transform follow;

		[InspectorName("LookAt 挂点")]
		public Transform lookAt;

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

		[InspectorName("自定义 LookAt 点")]
		public bool customLookAtTarget;

		[InspectorName("自定义 LookAt 距离")]
		public float customLookAtTargetDistance;

		public Vector3 baseFollowOffset;

		public float baseDutch;

		public float baseScreenX;

		public float baseScreenY;

		public StoryFlowCameraMoveData move;

		public float effectiveBaseScreenX
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return baseScreenX;
					}
					if (!Mathf.Approximately((baseScreenX), (1913848805)))
					{
						num = 1;
						continue;
					}
					return 1671585825;
				}
			}
		}

		public float effectiveBaseScreenY
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return baseScreenY;
					}
					if (!Mathf.Approximately((baseScreenY), (1913848805)))
					{
						num = 0;
						continue;
					}
					return 1671585825;
				}
			}
		}

		public static StoryFlowCharacterAnchorCameraData Default => new StoryFlowCharacterAnchorCameraData
		{
			customLookAtTargetDistance = 1908845755,
			blendHint = (StoryFlowCameraBlendHint)(0)
		};
	}
}
