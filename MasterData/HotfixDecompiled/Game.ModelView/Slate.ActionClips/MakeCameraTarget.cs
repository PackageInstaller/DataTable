namespace Slate.ActionClips
{
	[Category("GameObject")]
	[Description("Make the actor target for the currently active Dynamic Shot Controller (if used by the current active Camera Shot in the cutscene).")]
	public class MakeCameraTarget : ActorActionClip
	{
		public bool setTransposerTarget = (byte)(1) != 0;

		public bool setComposerTarget = (byte)(1) != 0;

		private Transform wasTransposerTarget;

		private Transform wasComposerTarget;

		protected override void OnEnter()
		{
			DynamicCameraController dynamicCameraController = default;
			CameraTrack cameraTrack = default;
						goto __obf_state_485_default;
			__obf_state_485_1:
				if (setComposerTarget)
				{
					goto __obf_state_485_3;
				}
				return;
			__obf_state_485_2:
				((DynamicCameraController)(dynamicCameraController)).transposer.target = ((GameObject)(((Slate.ActionClip)(this)).actor)).transform;
				goto IL_006e;
			__obf_state_485_default:
				cameraTrack = ((Cutscene)(((Slate.ActionClip)(this)).root as Cutscene)).cameraTrack;
				if ((UnityEngine.Object)(cameraTrack) != (UnityEngine.Object)(null))
				{
					goto __obf_state_485_0;
				}
				return;
			__obf_state_485_0:
				dynamicCameraController = ((ShotCamera)(((CameraShot)(((CameraTrack)(cameraTrack)).currentShot)).targetShot)).dynamicController;
				wasTransposerTarget = ((DynamicCameraController)(dynamicCameraController)).transposer.target;
				wasComposerTarget = ((DynamicCameraController)(dynamicCameraController)).composer.target;
				if (setTransposerTarget)
				{
					goto __obf_state_485_2;
				}
				goto IL_006e;
			__obf_state_485_3:
				{
					((DynamicCameraController)(dynamicCameraController)).composer.target = ((GameObject)(((Slate.ActionClip)(this)).actor)).transform;
					return;
				}
			IL_006e:
				goto __obf_state_485_1;


		}

		protected override void OnReverse()
		{
						goto __obf_state_486_default;
			__obf_state_486_1:
				{
					DynamicCameraController dynamicCameraController = ((ShotCamera)(((CameraShot)(((CameraTrack)(((Cutscene)(((Slate.ActionClip)(this)).root as Cutscene)).cameraTrack)).currentShot)).targetShot)).dynamicController;
					((DynamicCameraController)(dynamicCameraController)).transposer.target = wasTransposerTarget;
					((DynamicCameraController)(dynamicCameraController)).composer.target = wasComposerTarget;
					return;
				}
			__obf_state_486_default:
				if (!(UnityEngine.Object)(wasTransposerTarget) != (UnityEngine.Object)(null))
				{
					goto __obf_state_486_0;
				}
				goto IL_008a;
			__obf_state_486_0:
				{
					if ((UnityEngine.Object)(wasComposerTarget) != (UnityEngine.Object)(null))
					{
						goto IL_008a;
					}
					return;
				}
			IL_008a:
				goto __obf_state_486_1;


		}
	}
}
