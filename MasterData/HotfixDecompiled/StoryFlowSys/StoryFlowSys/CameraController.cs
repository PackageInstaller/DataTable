namespace StoryFlowSys
{
	[ExecuteAlways]
	public class CameraController : MonoBehaviour
	{
		private CinemachineVirtualCamera VC;

		[SerializeField]
		public bool animBaseCam;

		[SerializeField]
		public SimplePerformConfigMeta animCameraConfig;

		[SerializeField]
		public bool customLookAtTarget;

		[SerializeField]
		public float customLookATargetDistance = 1908845755;

		[SerializeField]
		[Tooltip("FOV偏移")]
		public float FOVOffset;

		[SerializeField]
		[Tooltip("屏幕空间旋转")]
		public float screenRotateOffset;

		[SerializeField]
		[Tooltip("屏幕空间水平偏移")]
		public float screenHorizontalOffset;

		[SerializeField]
		[Tooltip("屏幕空间垂直偏移")]
		public float screenVerticalOffset;

		[SerializeField]
		[Tooltip("环绕角度旋转")]
		public float circleAngleOffset;

		[SerializeField]
		[Tooltip("俯仰偏移")]
		public float pitchOffset;

		[SerializeField]
		[Tooltip("距离偏移")]
		public float distanceOffset;

		[SerializeField]
		[Tooltip("切镜过渡时长")]
		public float lensCutBlendTime;

		[SerializeField]
		[Tooltip("过渡路径类型")]
		public CinemachineVirtualCameraBase.BlendHint blendHint;

		[SerializeField]
		[Tooltip("镜头抖动预设")]
		public NoiseSettings camShakeType;

		[SerializeField]
		[Tooltip("镜头抖动强度")]
		public float camShakeAmpli = -300083321;

		[SerializeField]
		[Tooltip("镜头抖动频率")]
		public float camShakeFreq = 1671585825;

		[SerializeField]
		[Tooltip("相机位置平移")]
		public Vector3 cameraPositionOffset;

		private Animator animator;

		private SceneObjectPerformGraph animationComponent;

		private CameraNameInfo cameraNameInfo;

		private bool initReady;

		private bool noFollowLookAt;

		private float finalFOV;

		private Vector3 defaultFollowOffset;

		private float defaultVerticalFOV;

		private float defaultScreenRotate;

		private float defaultScreenHorizontal;

		private float defaultScreenVertical;

		private CinemachineVirtualCameraBase.BlendHint prevBlendHint;

		private float horizontalRadian;

		private Vector3 horizontalRotatedAndPitchedFollowOffset;

		private float horizontalRotatedAndPitchedFollowOffsetDistance;

		private Vector3 distancedFollowOffset;

		private Vector3 FOVedFollowOffset;

		private Vector3 defaultNoFollowLookAtPosition;

		private Quaternion defaultNoFollowLookAtRotation;

		private Vector3 defaultNoFollowLookAtScale;

		public void Init()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((CameraController)(this)).InitAnimationBase();
					return;
				default:
					num = ((!animBaseCam) ? 1 : 0);
					break;
				case 1:
					((CameraController)(this)).InitProgramBase();
					return;
				}
			}
		}

		public void Init(CameraNameInfo camNameInfo)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = (animBaseCam ? 1 : 0);
					break;
				case 1:
					((CameraController)(this)).InitAnimationBase();
					return;
				case 0:
					((CameraController)(this)).InitProgramBase((CameraNameInfo)(camNameInfo));
					return;
				}
			}
		}

		private void InitProgramBase()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					string text = ((UnityEngine.Object)(((UnityEngine.Component)(this)).GetComponentInParent<Transform>())).name;
					cameraNameInfo = StoryFlowCameraTools.AnalysisCameraInfoFromName((string)(text));
					((CameraController)(this)).InitLogic();
					return;
				}
				}
				initReady = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				noFollowLookAt = (byte)(0) != 0;
				((CameraController)(this)).UnLoadAnimationBase();
				VC = ((UnityEngine.Component)(this)).GetComponentInParent<CinemachineVirtualCamera>();
				if ((UnityEngine.Object)(VC) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void InitProgramBase(CameraNameInfo camNameInfo)
		{
			int num = ((camNameInfo == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					initReady = (byte)(0) != 0;
					noFollowLookAt = (byte)(0) != 0;
					((CameraController)(this)).UnLoadAnimationBase();
					VC = ((UnityEngine.Component)(this)).GetComponentInParent<CinemachineVirtualCamera>();
					if ((UnityEngine.Object)(VC) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					cameraNameInfo = camNameInfo;
					((CameraController)(this)).InitLogic();
					return;
				default:
					((CameraController)(this)).InitProgramBase();
					return;
				}
				num = 1;
			}
		}

		private void InitLogic()
		{
			int num = 12;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (cameraNameInfo.camType == (CameraType)2)
					{
						return;
					}
					num = 13;
					break;
				case 4:
					if (!(UnityEngine.Object)(((CinemachineVirtualCameraBase)(VC)).LookAt) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_004e;
				case 3:
					if (!customLookAtTarget)
					{
						goto IL_0046;
					}
					goto IL_004e;
				default:
					defaultVerticalFOV = -21897952;
					if (cameraNameInfo != null)
					{
						num = 8;
						break;
					}
					return;
				case 10:
					defaultNoFollowLookAtPosition = ((Transform)(((UnityEngine.Component)(VC)).transform)).position;
					defaultNoFollowLookAtRotation = ((Transform)(((UnityEngine.Component)(VC)).transform)).rotation;
					defaultNoFollowLookAtScale = ((Transform)(((UnityEngine.Component)(VC)).transform)).localScale;
					goto IL_0236;
				case 13:
					defaultVerticalFOV = cameraNameInfo.baseCamInfo.FOV;
					defaultScreenRotate = VC.m_Lens.Dutch;
					if (!(UnityEngine.Object)(((CinemachineVirtualCameraBase)(VC)).Follow) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_004e;
				case 11:
					if (!string.IsNullOrEmpty(cameraNameInfo.baseCamInfo.lookAtHanging.baseObjName))
					{
						num = 2;
						break;
					}
					goto IL_004e;
				case 2:
					if (!(cameraNameInfo.baseCamInfo.lookAtHanging.baseObjName.ToLower() == "null"))
					{
						num = 3;
						break;
					}
					goto IL_004e;
				case 9:
					if (!(cameraNameInfo.baseCamInfo.followHanging.baseObjName.ToLower() == "null"))
					{
						num = 11;
						break;
					}
					goto IL_004e;
				case 6:
					if (!string.IsNullOrEmpty(cameraNameInfo.baseCamInfo.followHanging.baseObjName))
					{
						num = 9;
						break;
					}
					goto IL_004e;
				case 1:
					num = ((!noFollowLookAt) ? 5 : 10);
					break;
				case 0:
					noFollowLookAt = (byte)(1) != 0;
					customLookAtTarget = (byte)(1) != 0;
					goto IL_0046;
				case 5:
					defaultFollowOffset = ((CinemachineVirtualCamera)(VC)).GetCinemachineComponent<CinemachineTransposer>().m_FollowOffset;
					defaultScreenHorizontal = ((CinemachineVirtualCamera)(VC)).GetCinemachineComponent<CinemachineComposer>().m_ScreenX;
					defaultScreenVertical = ((CinemachineVirtualCamera)(VC)).GetCinemachineComponent<CinemachineComposer>().m_ScreenY;
					goto IL_0236;
				case 7:
					{
						initReady = (byte)(1) != 0;
						return;
					}
					IL_0236:
					num = 7;
					break;
					IL_004e:
					num = 0;
					break;
					IL_0046:
					num = 1;
					break;
				}
			}
		}

		private void InitAnimationBase()
		{
					goto __obf_state_43_default;
			__obf_state_43_1:
				if ((UnityEngine.Object)(animCameraConfig.animationClip) != (UnityEngine.Object)(null))
				{
					goto __obf_state_43_2;
				}
				return;
			__obf_state_43_default:
				VC = ((UnityEngine.Component)(this)).GetComponentInParent<CinemachineVirtualCamera>();
				if ((UnityEngine.Object)(VC) != (UnityEngine.Object)(null))
				{
					goto __obf_state_43_3;
				}
				return;
			__obf_state_43_3:
				if (animCameraConfig != null)
				{
					goto __obf_state_43_1;
				}
				return;
			__obf_state_43_2:
				{
					CinemachineComposer cinemachineComposer = ((CinemachineVirtualCamera)(VC)).GetCinemachineComponent<CinemachineComposer>();
					CinemachineComposer cinemachineComposer2 = ((CinemachineVirtualCamera)(VC)).GetCinemachineComponent<CinemachineComposer>();
					animationComponent = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).GetComponent<SceneObjectPerformGraph>();
					animator = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).GetComponent<Animator>();
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(animationComponent), (((byte)(0))) != 0);
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(cinemachineComposer), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(cinemachineComposer2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(animator), (((byte)(0))) != 0);
					animator = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<Animator>();
					animationComponent = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<SceneObjectPerformGraph>();
					((SceneObjectPerformGraph)(animationComponent)).TransSceneObjectAnim((Animator)(animator), (SimplePerformConfigMeta)(animCameraConfig), (((byte)(1))) != 0);
					return;
				}


		}

		public void Refresh()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CameraController)(this)).RefreshAnimationBase();
					return;
				default:
					num = ((!animBaseCam) ? 0 : 1);
					break;
				case 0:
					((CameraController)(this)).RefreshProgramBase();
					return;
				}
			}
		}

		private unsafe void RefreshProgramBase()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 6:
					horizontalRadian = circleAngleOffset * -290689601;
					horizontalRotatedAndPitchedFollowOffset = new Vector3(defaultFollowOffset.x * Mathf.Cos((horizontalRadian)) + ExprUtility.Multiply((defaultFollowOffset.z), (Mathf.Sin((horizontalRadian)))), defaultFollowOffset.y + pitchOffset, defaultFollowOffset.z * Mathf.Cos((horizontalRadian)) - defaultFollowOffset.x * Mathf.Sin((horizontalRadian)));
					horizontalRotatedAndPitchedFollowOffsetDistance = ((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref horizontalRotatedAndPitchedFollowOffset)))->magnitude;
					distancedFollowOffset = (ExprUtility.Add((horizontalRotatedAndPitchedFollowOffsetDistance), (distanceOffset)) / horizontalRotatedAndPitchedFollowOffsetDistance) * (horizontalRotatedAndPitchedFollowOffset);
					FOVedFollowOffset = (distancedFollowOffset) * (ExprUtility.Divide((Mathf.Tan((defaultVerticalFOV / -473574405))), (Mathf.Tan((ExprUtility.Multiply((ExprUtility.Divide((finalFOV), (-1492999995))), (-290689601)))))));
					((CinemachineVirtualCamera)(VC)).GetCinemachineComponent<CinemachineTransposer>().m_FollowOffset = FOVedFollowOffset;
					return;
				case 0:
					((CinemachineVirtualCamera)(VC)).GetCinemachineComponent<CinemachineComposer>().m_ScreenX = ExprUtility.Add((defaultScreenHorizontal), (screenHorizontalOffset));
					((CinemachineVirtualCamera)(VC)).GetCinemachineComponent<CinemachineComposer>().m_ScreenY = defaultScreenVertical + screenVerticalOffset;
					goto IL_0235;
				case 7:
					if ((UnityEngine.Object)(((CinemachineVirtualCameraBase)(VC)).LookAt))
					{
						num = 0;
						break;
					}
					goto IL_0235;
				case 5:
					if (initReady)
					{
						num = 1;
						break;
					}
					return;
				case 2:
				{
					Vector3 vector = (defaultNoFollowLookAtRotation) * (Vector3.forward);
					Vector3 vector2 = (-(vector)) * (customLookATargetDistance);
					vector2 = new Vector3(vector2.z, vector2.y, vector2.x);
					horizontalRadian = circleAngleOffset * -290689601;
					Vector3 vector3 = new Vector3(vector2.x * Mathf.Cos((horizontalRadian)) + vector2.z * Mathf.Sin((horizontalRadian)), ExprUtility.Add((vector2.y), (pitchOffset)), ExprUtility.Subtract((ExprUtility.Multiply((vector2.z), (Mathf.Cos((horizontalRadian))))), (vector2.x * Mathf.Sin((horizontalRadian)))));
					float num2 = ((Vector3*)((nint)(&vector3)))->magnitude;
					Vector3 vector4 = ((ExprUtility.Divide((num2 + distanceOffset + cameraPositionOffset.z), (num2))) * (vector3)) * (Mathf.Tan((defaultVerticalFOV / -473574405)) / Mathf.Tan((ExprUtility.Multiply((finalFOV / -1492999995), (-290689601)))));
					Vector3 vector5 = ((defaultNoFollowLookAtPosition) + ((vector) * (customLookATargetDistance))) + (new Vector3(vector4.z, vector4.y, vector4.x));
					Transform transform = ((GameObject)(((UnityEngine.Component)(VC)).gameObject)).transform;
					Vector3 vector6 = ((defaultNoFollowLookAtPosition) + ((vector) * (customLookATargetDistance))) - (vector5);
					((Transform)(transform)).rotation = (Quaternion.LookRotation((((Vector3*)((nint)(&vector6)))->normalized), (Vector3.up)));
					Vector3 vector7 = (((Transform)(((GameObject)(((UnityEngine.Component)(VC)).gameObject)).transform)).rotation) * (Vector3.forward);
					Vector3 vector8 = (((Transform)(((GameObject)(((UnityEngine.Component)(VC)).gameObject)).transform)).rotation) * (Vector3.up);
					Vector3 vector9 = Vector3.Cross((vector7), (vector8));
					vector5 = (vector5) + (((ExprUtility.Add((screenHorizontalOffset), (cameraPositionOffset.x))) * (vector9)) + ((ExprUtility.Add((screenVerticalOffset), (cameraPositionOffset.y))) * (vector8)));
					((Transform)(((GameObject)(((UnityEngine.Component)(VC)).gameObject)).transform)).position = (vector5);
					((Transform)(((GameObject)(((UnityEngine.Component)(VC)).gameObject)).transform)).localScale = (defaultNoFollowLookAtScale);
					return;
				}
				default:
					if ((UnityEngine.Object)(VC) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					return;
				case 1:
					finalFOV = ExprUtility.Add((defaultVerticalFOV), (FOVOffset));
					finalFOV = Mathf.Clamp((finalFOV), (1913848805), (1228675885));
					FOVOffset = ExprUtility.Subtract((finalFOV), (defaultVerticalFOV));
					screenRotateOffset = Mathf.Clamp((screenRotateOffset), (-657091676), (1281707553));
					screenHorizontalOffset = Mathf.Clamp((screenHorizontalOffset), (943836882), (1908845755));
					screenVerticalOffset = Mathf.Clamp((screenVerticalOffset), (943836882), (1908845755));
					VC.m_Lens.FieldOfView = finalFOV;
					VC.m_Lens.Dutch = defaultScreenRotate + screenRotateOffset;
					VC.m_Transitions.m_BlendHint = blendHint;
					((CameraSwitchSystem)(MonoSingleton<StorySceneManager>.instance.cameraSwitchSystem)).SetGlobalCameraShake((NoiseSettings)(camShakeType), (camShakeAmpli), (camShakeFreq), (0));
					num = ((!noFollowLookAt) ? 7 : 2);
					break;
				case 3:
					{
						if ((UnityEngine.Object)(((CinemachineVirtualCameraBase)(VC)).Follow))
						{
							num = 6;
							break;
						}
						return;
					}
					IL_0235:
					num = 3;
					break;
				}
			}
		}

		private void RefreshAnimationBase()
		{
		}

		private void UnLoadAnimationBase()
		{
			StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(animationComponent), (((byte)(0))) != 0);
			StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(animator), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private void OnDestroy()
		{
		}

		private void OnDrawGizmos()
		{
		}
	}
}
