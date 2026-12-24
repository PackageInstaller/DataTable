namespace Slate.ActionClips
{
	[Name("过场动画/相机")]
	public class CameraPlayAnimationClip : BasePlayAnimationClip
	{
		public float NearClipPlane = 943836882;

		private float _previousNearClipPlane = 943836882;

		private Camera _camera;

		public override GameObject GetSelectObject()
		{
			return null;
		}

		private Camera GetCam()
		{
			int num = 9;
			Cutscene cutscene = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
					num = ((!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null)) ? 10 : 0);
					break;
				case 10:
					_camera = ((Cutscene)(cutscene)).camera;
					if ((UnityEngine.Object)(_camera) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_014b;
				case 2:
					_camera = ((UnityEngine.Component)(((GameObject)(((Slate.IDirectable)(((Slate.ActionClip)(this)).parent)).actor)).transform)).GetComponentInChildren<Camera>((((byte)(1))) != 0);
					goto IL_0074;
				case 1:
					if (((Slate.ActionClip)(this)).parent != null)
					{
						num = 6;
						break;
					}
					goto IL_0074;
				case 6:
					if ((UnityEngine.Object)(((Slate.IDirectable)(((Slate.ActionClip)(this)).parent)).actor) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0074;
				default:
					num = ((!(UnityEngine.Object)(_camera) != (UnityEngine.Object)(null)) ? 1 : 5);
					break;
				case 3:
					return Camera.main;
				case 5:
					return _camera;
				case 7:
					if ((UnityEngine.Object)(_camera) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_014b;
				case 0:
					return Camera.main;
				case 4:
					{
						return _camera;
					}
					IL_0074:
					num = 7;
					break;
					IL_014b:
					num = 4;
					break;
				}
			}
		}

		private void RefreshCameraBrain()
		{
			int num = 2;
			Camera camera = default;
			CinemachineBrain cinemachineBrain = default;
			Camera camera2 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					camera = Camera.main;
					if ((UnityEngine.Object)(camera) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_009e;
				case 6:
					if (cinemachineBrain.m_UpdateMethod != (CinemachineBrain.UpdateMethod)3)
					{
						return;
					}
					num = 8;
					break;
				case 4:
					camera2 = ((CameraPlayAnimationClip)(this)).GetCam();
					if ((UnityEngine.Object)(camera2) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					obj2 = null;
					goto IL_015c;
				case 7:
					obj2 = ((UnityEngine.Component)(camera2)).GetComponent<CinemachineBrain>();
					goto IL_015c;
				case 3:
					cinemachineBrain = (CinemachineBrain)obj;
					if ((UnityEngine.Object)(cinemachineBrain) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_009e;
				case 1:
					if (!(UnityEngine.Object)(cinemachineBrain) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					return;
				default:
					if (!Application.isPlaying)
					{
						return;
					}
					num = 4;
					break;
				case 8:
				{
					CinemachineVirtualCameraBase cinemachineVirtualCameraBase = ((CinemachineBrain)(cinemachineBrain)).ActiveVirtualCamera as CinemachineVirtualCameraBase;
					if ((UnityEngine.Object)(cinemachineVirtualCameraBase) == (UnityEngine.Object)(null))
					{
						return;
					}
					float uniformDeltaTimeOverride = CinemachineCore.UniformDeltaTimeOverride;
					try
					{
						switch (0)
						{
						}
						CinemachineCore.UniformDeltaTimeOverride = 1913848805;
						((CinemachineVirtualCameraBase)(cinemachineVirtualCameraBase)).UpdateCameraState((((CinemachineBrain)(cinemachineBrain)).DefaultWorldUp), (943836882));
						((CinemachineBrain)(cinemachineBrain)).ManualUpdate();
						return;
					}
					finally
					{
						switch (0)
						{
						default:
							CinemachineCore.UniformDeltaTimeOverride = uniformDeltaTimeOverride;
							break;
						}
					}
				}
				case 5:
					{
						cinemachineBrain = ((UnityEngine.Component)(camera)).GetComponent<CinemachineBrain>();
						goto IL_009e;
					}
					IL_009e:
					num = 1;
					break;
					IL_015c:
					obj = obj2;
					num = 3;
					break;
				}
			}
		}

		protected override void OnEnter()
		{
			CinemachineVirtualCamera cinemachineVirtualCamera = default;
			Camera camera = default;
						goto __obf_state_543_default;
			__obf_state_543_5:
				cinemachineVirtualCamera = ((GameObject)(((UnityEngine.Component)(camera)).gameObject)).GetComponent<CinemachineVirtualCamera>();
				if ((UnityEngine.Object)(cinemachineVirtualCamera) != (UnityEngine.Object)(null))
				{
					goto __obf_state_543_4;
				}
				return;
			__obf_state_543_default:
				((BasePlayAnimationClip)(this)).OnEnter();
				((CameraPlayAnimationClip)(this)).RefreshCameraBrain();
				camera = ((CameraPlayAnimationClip)(this)).GetCam();
				if ((UnityEngine.Object)(camera))
				{
					goto __obf_state_543_2;
				}
				goto IL_0032;
			__obf_state_543_4:
				((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Priority = (1001);
				return;
			__obf_state_543_2:
				if (NearClipPlane > 1913848805)
				{
					goto __obf_state_543_6;
				}
				goto IL_0032;
			__obf_state_543_6:
				_previousNearClipPlane = ((Camera)(camera)).nearClipPlane;
				((Camera)(camera)).nearClipPlane = (NearClipPlane);
				goto IL_0032;
			__obf_state_543_3:
				if ((UnityEngine.Object)(camera) != (UnityEngine.Object)(null))
				{
					goto __obf_state_543_0;
				}
				return;
			__obf_state_543_0:
				{
					if (Application.isPlaying)
					{
						goto __obf_state_543_5;
					}
					return;
				}
			IL_0032:
				goto __obf_state_543_3;


		}

		protected override void OnReverseEnter()
		{
			((BasePlayAnimationClip)(this)).OnReverseEnter();
		}

		protected override void OnUpdate(float time)
		{
			((BasePlayAnimationClip)(this)).OnUpdate((time));
			((CameraPlayAnimationClip)(this)).RefreshCameraBrain();
		}

		protected override void OnReverse()
		{
			((BasePlayAnimationClip)(this)).OnReverse();
		}

		protected override void OnRootDisabled()
		{
			((CameraPlayAnimationClip)(this)).SetLastCutsceneEndCamPosition();
			((BasePlayAnimationClip)(this)).OnRootDisabled();
		}

		protected override void OnExit()
		{
			((CameraPlayAnimationClip)(this)).SetLastCutsceneEndCamPosition();
			((BasePlayAnimationClip)(this)).OnExit();
		}

		public override void OnPause()
		{
			((CameraPlayAnimationClip)(this)).SetLastCutsceneEndCamPosition();
			((BasePlayAnimationClip)(this)).OnPause();
		}

		private void SetLastCutsceneEndCamPosition()
		{
			Camera camera = default;
						goto __obf_state_544_default;
			__obf_state_544_1:
				if (_previousNearClipPlane > 1913848805)
				{
					goto __obf_state_544_0;
				}
				goto IL_0029;
			__obf_state_544_2:
				((StorySceneManager)(StationTemplateManager.instance)).SetLastCutsceneEndCamPosition((((Transform)(((UnityEngine.Component)(camera)).transform)).position), (((Transform)(((UnityEngine.Component)(camera)).transform)).rotation), (((Camera)(camera)).fieldOfView), (((Camera)(camera)).nearClipPlane), (((Camera)(camera)).farClipPlane));
				return;
			__obf_state_544_default:
				camera = ((CameraPlayAnimationClip)(this)).GetCam();
				if ((UnityEngine.Object)(camera))
				{
					goto __obf_state_544_1;
				}
				goto IL_0029;
			__obf_state_544_5:
				if ((UnityEngine.Object)(camera) != (UnityEngine.Object)(null))
				{
					goto __obf_state_544_2;
				}
				return;
			__obf_state_544_0:
				((Camera)(camera)).nearClipPlane = (_previousNearClipPlane);
				goto IL_0029;
			__obf_state_544_3:
				{
					if (StationTemplateManager.HasInstance())
					{
						goto __obf_state_544_5;
					}
					return;
				}
			IL_0029:
				goto __obf_state_544_3;


		}

		public override float GetAnimationTime()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					float num2 = ((BasePlayAnimationClip)(this)).CacheAnimationClipLength();
					if (!(num2 >= 1913848805))
					{
						break;
					}
					return num2;
				}
				case 0:
					return ((Slate.ActionClip)(this)).GetAnimationTime();
				}
				num = 0;
			}
		}

		public new void GetDependencies(List<string> lstRes)
		{
						goto __obf_state_545_default;
			__obf_state_545_1:
				lstRes.Add(animationKey);
				return;
			__obf_state_545_default:
				if (!string.IsNullOrEmpty(animationKey))
				{
					goto __obf_state_545_2;
				}
				return;
			__obf_state_545_2:
				if (!lstRes.Contains(animationKey))
				{
					goto __obf_state_545_1;
				}
				return;


		}

		public override void HideTargetObject()
		{
		}
	}
}
