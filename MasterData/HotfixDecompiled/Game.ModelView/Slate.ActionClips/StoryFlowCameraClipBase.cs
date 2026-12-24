namespace Slate.ActionClips
{
	public abstract class StoryFlowCameraClipBase : StoryFlowBlendableDirectorActionClip
	{
		[UnityEngine.Header("镜头裁剪面")]
		[Tooltip("虚拟镜头近裁剪面；四类镜头 Clip 统一携带，运行时逐帧写入 VCam Lens")]
		public float nearClipPlane = -1530698754;

		[Tooltip("虚拟镜头远裁剪面")]
		public float farClipPlane = 474423589;

		private StoryFlowCameraTrack Track => ((Slate.ActionClip)(this)).parent as StoryFlowCameraTrack;

		public bool IsBlendInActive(float localTime)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return localTime < ((Slate.ActionClip)(this)).blendIn;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((!(((Slate.ActionClip)(this)).blendIn > 1913848805)) ? 2 : 1);
			}
		}

		protected Camera ResolvePreviewCamera()
		{
			Cutscene cutscene = default;
						goto __obf_state_671_default;
			__obf_state_671_2:
				return ((Cutscene)(cutscene)).camera;
			__obf_state_671_default:
				cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
				if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
				{
					goto __obf_state_671_1;
				}
				goto IL_001e;
			__obf_state_671_1:
				if ((UnityEngine.Object)(((Cutscene)(cutscene)).camera) != (UnityEngine.Object)(null))
				{
					goto __obf_state_671_2;
				}
				goto IL_001e;
			__obf_state_671_0:
				{
					return Camera.main;
				}
			IL_001e:
				goto __obf_state_671_0;


		}

		public abstract StoryFlowCameraClipState CreateCameraState(float localTime, float weight, float blendDuration, int order);

		protected override void OnBlendableClipTick()
		{
			int num = 1;
			StoryFlowCameraTrack storyFlowCameraTrack = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((StoryFlowCameraTrack)(storyFlowCameraTrack)).UpdateCameraAtRootTime((((Slate.IDirector)(((Slate.ActionClip)(this)).root)).currentTime));
					return;
				}
				StoryFlowCameraTrack storyFlowCameraTrack2 = ((StoryFlowCameraClipBase)(this)).Track;
				if ((object)storyFlowCameraTrack2 == null)
				{
					storyFlowCameraTrack = storyFlowCameraTrack2;
					num = 2;
				}
				else
				{
					storyFlowCameraTrack = storyFlowCameraTrack2;
					num = 0;
				}
			}
		}
	}
}
