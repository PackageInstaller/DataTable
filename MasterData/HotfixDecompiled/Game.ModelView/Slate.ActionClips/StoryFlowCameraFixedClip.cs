namespace Slate.ActionClips
{
	[Name("StoryFlow 固定镜头Clip")]
	[Description("固定镜头 Clip，可一键捕获当前预览相机参数，并通过 Cinemachine 虚拟镜头参与镜头混合。")]
	[Attachable(new System.Type[] { typeof(StoryFlowCameraTrack) })]
	[Category("StoryFlow 序列器")]
	public sealed class StoryFlowCameraFixedClip : StoryFlowCameraOffsetClipBase
	{
		[UnityEngine.Header("固定镜头姿态")]
		[InspectorName("镜头姿态")]
		public StoryFlowCameraPoseData cameraPose = StoryFlowCameraPoseData.Default;

		public override string info
		{
			get
			{
				switch (0)
				{
				default:
					if (cameraPose.space != (StoryFlowCameraPoseSpace)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						return "固定镜头";
					}
					return "固定镜头（挂点空间）";
				}
			}
		}

		public override bool isValid => ((Slate.ActionClip)(this)).root != null;

		public override StoryFlowCameraClipState CreateCameraState(float localTime, float weight, float blendDuration, int order)
		{
			return new StoryFlowCameraClipState(((StoryFlowBlendableDirectorActionClip)(this)).CreateClipIdentity(), ((Slate.ActionClip)(this)).info, (StoryFlowCameraClipKind)(0), weight, order, 1913848805, blendDuration, ((StoryFlowCameraClipBase)(this)).IsBlendInActive((localTime)), null, cameraPose, ((StoryFlowCameraOffsetClipBase)(this)).CreateCharacterAnchorCameraData((Transform)(null), (Transform)(null), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0), nearClipPlane, farClipPlane);
		}

		[ContextMenu("捕获当前预览相机")]
		public void CaptureCurrentPreviewCamera()
		{
			int num = 0;
			Camera camera = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					StoryFlowSequencerDebug.LogWarning((string)("StoryFlow fixed camera clip failed to capture preview camera because no camera was found."), (UnityEngine.Object)(null));
					return;
				default:
					camera = ((StoryFlowCameraClipBase)(this)).ResolvePreviewCamera();
					num = ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null) ? 1 : 2);
					break;
				case 2:
					cameraPose = StoryFlowCameraPoseData.FromCamera((Camera)(camera));
					cameraPose.space = (StoryFlowCameraPoseSpace)(0);
					nearClipPlane = ((Camera)(camera)).nearClipPlane;
					farClipPlane = ((Camera)(camera)).farClipPlane;
					return;
				}
			}
		}
	}
}
