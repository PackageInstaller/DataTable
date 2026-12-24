namespace Slate.ActionClips
{
	[Category("镜头效果")]
	[Name("镜头抖动")]
	[Description("添加镜头抖动 Cinemachine")]
	public class AddCameraShake : ActorActionClip
	{
		private class ShakeTask
		{
			public bool Enable;

			public float TimeDuration;

			public float TimeDamp;

			public float Amplitude;

			public float Frequency;

			public float PivotOffset;

			public float Timer;
		}

		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		private Camera camera;

		public CinemachineVirtualCamera virtualCamera;

		public string virtualCameraName;

		private CinemachineBrain _brain;

		private GameObject cameraRoot;

		public bool ignoreTimeScale = (byte)(1) != 0;

		public float shakeDuration = 1908845755;

		public float shakeDampTime = 1671585825;

		public float shakeAmplitude = 1908845755;

		public float shakeFrequency = 1908845755;

		public float shakePivotOffset = 1908845755;

		private ShakeTask currentShakeTask;

		private List<CinemachineVirtualCamera> vtCameraList = new List<CinemachineVirtualCamera>();

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		public override string info => "添加镜头抖动";

		protected override void OnRootEnabled()
		{
			CinemachineBrain cinemachineBrain = default;
						goto __obf_state_452_default;
			__obf_state_452_default:
				((Slate.ActionClip)(this)).OnRootEnabled();
				cameraRoot = ((UnityEngine.Component)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).gameObject;
				camera = ((GameObject)(((Slate.ActionClip)(this)).actor)).GetComponentInChildren<Camera>();
				_brain = ((GameObject)(((GameObject)(cameraRoot)).gameObject)).TryAddComponent<CinemachineBrain>();
				_brain.m_IgnoreTimeScale = ignoreTimeScale;
				cinemachineBrain = ((UnityEngine.Component)(camera)).GetComponent<CinemachineBrain>();
				if ((UnityEngine.Object)(cinemachineBrain) != (UnityEngine.Object)(null))
				{
					goto __obf_state_452_1;
				}
				goto IL_00b7;
			__obf_state_452_1:
				UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(cinemachineBrain));
				goto IL_00b7;
			__obf_state_452_0:
				{
					((AddCameraShake)(this)).InitVitualCameraData();
					((AddCameraShake)(this)).EnableCameraShake((((byte)(0))) != 0);
					return;
				}
			IL_00b7:
				goto __obf_state_452_0;


		}

		protected override void OnEnter()
		{
						goto __obf_state_453_default;
			__obf_state_453_0:
				if ((UnityEngine.Object)(((UnityEngine.Component)(virtualCamera)).transform) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_453_1;
			__obf_state_453_default:
				if (!(UnityEngine.Object)(virtualCamera) == (UnityEngine.Object)(null))
				{
					goto __obf_state_453_0;
				}
				return;
			__obf_state_453_1:
				((AddCameraShake)(this)).RefreshVirtualCamera();
				((AddCameraShake)(this)).EnableCameraShake((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				((AddCameraShake)(this)).StartShake((shakeDuration), (shakeDampTime), (shakeAmplitude), (shakeFrequency), (shakePivotOffset));
				return;


		}

		protected override void OnUpdate(float time)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(virtualCamera) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((AddCameraShake)(this)).UpdateShake();
					return;
				}
				num = 1;
			}
		}

		protected override void OnExit()
		{
			((Slate.ActionClip)(this)).OnExit();
			((AddCameraShake)(this)).EnableCameraShake((((byte)(0))) != 0);
		}

		protected override void OnReverse()
		{
			((AddCameraShake)(this)).EnableCameraShake((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private void InitVitualCameraData()
		{
		}

		private unsafe void RefreshVirtualCamera()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 2:
					if ((UnityEngine.Object)(virtualCamera) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 5:
					virtualCamera.m_Lens.OrthographicSize = ((Camera)(camera)).orthographicSize;
					goto IL_0045;
				case 3:
					virtualCamera.m_Lens.FieldOfView = ((Camera)(camera)).fieldOfView;
					goto IL_0045;
				default:
					if ((UnityEngine.Object)(camera) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 1:
					if ((UnityEngine.Object)(cameraRoot) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return;
				case 6:
					virtualCamera.m_Lens.NearClipPlane = ((Camera)(camera)).nearClipPlane;
					virtualCamera.m_Lens.FarClipPlane = ((Camera)(camera)).farClipPlane;
					return;
				case 0:
					{
						num = (((LensSettings*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref virtualCamera.m_Lens)))->Orthographic ? 5 : 3);
						break;
					}
					IL_0045:
					num = 6;
					break;
				}
			}
		}

		private void EnableCameraShake(bool enable)
		{
			object obj = default;
						goto __obf_state_454_default;
			__obf_state_454_default:
				if ((UnityEngine.Object)(_brain) != (UnityEngine.Object)(null))
				{
					goto __obf_state_454_3;
				}
				goto IL_004b;
			__obf_state_454_5:
				((Behaviour)(virtualCamera)).enabled = ((enable ? ((byte)1) : ((byte)0))) != 0;
				((Transform)(((UnityEngine.Component)(virtualCamera)).transform)).SetParent((Transform)(((Transform)(((GameObject)(cameraRoot)).transform)).parent));
				((Transform)(((UnityEngine.Component)(virtualCamera)).transform)).position = (Vector3.zero);
				((Transform)(((UnityEngine.Component)(virtualCamera)).transform)).rotation = (Quaternion.identity);
				((Transform)(((UnityEngine.Component)(virtualCamera)).transform)).localScale = (Vector3.one);
				obj = ((!enable) ? null : virtualCamera);
				goto __obf_state_454_1;
			__obf_state_454_2:
				if ((UnityEngine.Object)(virtualCamera) != (UnityEngine.Object)(null))
				{
					goto __obf_state_454_5;
				}
				goto IL_0140;
			__obf_state_454_0:
				((Transform)(((GameObject)(cameraRoot)).transform)).localPosition = (Vector3.zero);
				((Transform)(((GameObject)(cameraRoot)).transform)).localRotation = (Quaternion.identity);
				((Transform)(((GameObject)(cameraRoot)).transform)).localScale = (Vector3.one);
				return;
			__obf_state_454_3:
				((Behaviour)(_brain)).enabled = ((enable ? ((byte)1) : ((byte)0))) != 0;
				goto IL_004b;
			__obf_state_454_1:
				{
					CinemachineBrain.SoloCamera = (ICinemachineCamera)(obj);
					goto IL_0140;
				}
			IL_0140:
				if (!enable)
				{
					goto __obf_state_454_0;
				}
				return;
			IL_004b:
				goto __obf_state_454_2;


		}

		private void StartShake(float duration, float dampTime, float amplitude, float frequency, float pivotOffset)
		{
			((AddCameraShake)(this)).RemoveCurrentShakeTask();
			currentShakeTask = new ShakeTask
			{
				Enable = ((byte)(1) != 0),
				TimeDuration = duration,
				TimeDamp = dampTime,
				Amplitude = amplitude,
				Frequency = frequency,
				PivotOffset = pivotOffset,
				Timer = 1913848805
			};
		}

		private void UpdateShake()
		{
			int num = 10;
			float num5 = default;
			CinemachineBasicMultiChannelPerlin cinemachineBasicMultiChannelPerlin = default;
			ShakeTask shakeTask2 = default;
			float num3 = default;
			ShakeTask shakeTask4 = default;
			float num6 = default;
			float num7 = default;
			while (true)
			{
				ShakeTask shakeTask;
				float num2;
				float num4;
				switch (num)
				{
				case 0:
					num = ((Time.captureDeltaTime > 1913848805) ? 2 : 11);
					break;
				case 1:
					if (num5 >= 1908845755)
					{
						num = 8;
						break;
					}
					return;
				case 7:
					if (currentShakeTask.Enable)
					{
						num = 3;
						break;
					}
					return;
				case 6:
					cinemachineBasicMultiChannelPerlin.m_PivotOffset = new Vector3(currentShakeTask.PivotOffset, currentShakeTask.PivotOffset, currentShakeTask.PivotOffset);
					cinemachineBasicMultiChannelPerlin.m_AmplitudeGain = Mathf.Lerp((currentShakeTask.Amplitude), (1913848805), (num5));
					cinemachineBasicMultiChannelPerlin.m_FrequencyGain = Mathf.Lerp((currentShakeTask.Frequency), (1913848805), (num5));
					goto IL_0109;
				case 4:
					shakeTask = shakeTask2;
					num2 = num3;
					num4 = Time.unscaledDeltaTime;
					goto IL_027d;
				case 8:
					((AddCameraShake)(this)).RemoveCurrentShakeTask();
					((AddCameraShake)(this)).EnableCameraShake((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				default:
					if (currentShakeTask != null)
					{
						num = 7;
						break;
					}
					return;
				case 9:
					shakeTask4.Timer = ExprUtility.Add((num6), (num7));
					goto IL_0226;
				case 3:
					num5 = Mathf.Clamp01((ExprUtility.Divide((ExprUtility.Subtract((currentShakeTask.Timer), (currentShakeTask.TimeDuration))), (currentShakeTask.TimeDamp))));
					cinemachineBasicMultiChannelPerlin = ((CinemachineVirtualCamera)(virtualCamera)).GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
					if ((UnityEngine.Object)(cinemachineBasicMultiChannelPerlin) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_0109;
				case 2:
					currentShakeTask.Timer += Time.captureDeltaTime;
					goto IL_0226;
				case 11:
				{
					ShakeTask shakeTask3 = currentShakeTask;
					float timer = shakeTask3.Timer;
					if (!ignoreTimeScale)
					{
						num3 = timer;
						shakeTask2 = shakeTask3;
						num = 5;
					}
					else
					{
						num3 = timer;
						shakeTask2 = shakeTask3;
						num = 4;
					}
					break;
				}
				case 5:
					{
						shakeTask = shakeTask2;
						num2 = num3;
						num4 = Time.deltaTime;
						goto IL_027d;
					}
					IL_0109:
					num = 0;
					break;
					IL_0226:
					num = 1;
					break;
					IL_027d:
					num7 = num4;
					num6 = num2;
					shakeTask4 = shakeTask;
					num = 9;
					break;
				}
			}
		}

		private void RemoveCurrentShakeTask()
		{
			currentShakeTask = null;
		}

		public IEnumerable GetSceneVtCamera()
		{
			vtCameraList = ((IEnumerable<CinemachineVirtualCamera>)(UnityEngine.Object.FindObjectsByType<CinemachineVirtualCamera>((FindObjectsInactive)(ExprUtility.Xor((-2097817526), (-2097817525))), (FindObjectsSortMode)(0)))).ToList();
			return vtCameraList;
		}

		private void TestShake()
		{
						goto __obf_state_455_default;
			__obf_state_455_0:
				if ((UnityEngine.Object)(((UnityEngine.Component)(virtualCamera)).transform) == (UnityEngine.Object)(null))
				{
					goto IL_007a;
				}
				goto __obf_state_455_3;
			__obf_state_455_1:
				UnityEngine.Debug.LogWarning(("请添加引用 Virtual Camera"));
				return;
			__obf_state_455_default:
				if (!(UnityEngine.Object)(virtualCamera) == (UnityEngine.Object)(null))
				{
					goto __obf_state_455_0;
				}
				goto IL_007a;
			__obf_state_455_3:
				{
					((AddCameraShake)(this)).RefreshVirtualCamera();
					((AddCameraShake)(this)).EnableCameraShake((((byte)(1))) != 0);
					((AddCameraShake)(this)).StartShake((shakeDuration), (shakeDampTime), (shakeAmplitude), (shakeFrequency), (shakePivotOffset));
					return;
				}
			IL_007a:
				goto __obf_state_455_1;


		}
	}
}
