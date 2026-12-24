namespace StoryFlowSys
{
	[ExecuteAlways]
	public class CameraSwitchSystem : MonoBehaviour
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Predicate<CloneCameraState> <>9__28_0;

			internal bool <CleanCloneCameras>b__28_0(CloneCameraState x)
			{
				return (UnityEngine.Object)(x.cloneCamera) == (UnityEngine.Object)(null);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass15_0
		{
			public string targetTag;

			internal bool <ChangeSingleCamera>b__0(LogicCameraGroupInfo x)
			{
				return x.targetSlotsTag == targetTag;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass15_1
		{
			public GameObject currentCam;

			internal bool <ChangeSingleCamera>b__1(CloneCameraState x)
			{
				return (object)x.cloneCamera == currentCam;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass16_0
		{
			public string targetTag;

			internal bool <ChangeSingleCameraWithAbsCamBefore>b__0(LogicCameraGroupInfo x)
			{
				return x.targetSlotsTag == targetTag;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass20_0
		{
			public string targetTag;

			public bool checkSimilar;

			public CinemachineBrain brain;

			public CloneCameraState currentCloneCamState;

			public CameraSwitchSystem <>4__this;

			public List<CloneCameraState> childCamState;

			public bool isSim;

			public CinemachineBlendListCamera cineBlendListCam;

			public CameraGroupRefTransParam camGroupParam;

			public Predicate<LogicCameraGroupInfo> <>9__0;

			internal bool <ChangeBlendListCamera>b__0(LogicCameraGroupInfo x)
			{
				return x.targetSlotsTag == targetTag;
			}
		}

		public float similarCamPositionDistanceMax = 1555229842;

		public float similarCamRotationDistanceMax = -1530698754;

		public const float MAX_NEAR_CLIP_PLANE = 0.1f;

		private readonly int _camHighestPriority = ExprUtility.Add((-2060908889), (2060908989));

		private NoiseSettings camShakeType;

		private float camShakeAmpli = 1657413863;

		private float camShakeFreq = 1908845755;

		private int camShakePriority = -1;

		private int? lastCameraStoryId;

		private static FieldInfo s_NoiseTimeField;

		private static FieldInfo s_NoiseOffsetsField;

		private static FieldInfo s_NoiseInitializedField;

		private static bool s_PerlinReflectionInited;

		public float CamShakeAmpli => camShakeAmpli;

		private static float ClampNearClipPlane(float nearClipPlane)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!(nearClipPlane > 1657413863))
					{
						return nearClipPlane;
					}
					return 1657413863;
				}
				if (!(nearClipPlane <= 1913848805))
				{
					num = 1;
					continue;
				}
				return -1114971619;
			}
		}

		public void ResetCameraStoryId()
		{
			lastCameraStoryId = null;
		}

		private void Start()
		{
		}

		private void Update()
		{
			((CameraSwitchSystem)(this)).CleanCloneCameras();
		}

		public void ChangeSingleCamera(CameraRefTransParam camParam, string targetTag, bool checkSimilar, float nearClipPlane, float farClipPlane, int? storyId = null)
		{
			CinemachineBrain cinemachineBrain = default;
			CloneCameraState cloneCameraState2 = default;
			<>c__DisplayClass15_1 obj = default;
			CloneCameraState cloneCameraState = default;
			<>c__DisplayClass15_0 obj2 = default;
			CinemachineVirtualCamera cinemachineVirtualCamera = default;
			GameObject gameObject2 = default;
			LogicCameraGroupInfo logicCameraGroupInfo = default;
			GameObject gameObject = default;
					goto __obf_state_44_default;
			__obf_state_44_0:
				cinemachineBrain.m_DefaultBlend.m_CustomCurve = camParam.cameraPerformConfig.cameraSwitchPerform.custromBlendCurve;
				goto IL_0137;
			__obf_state_44_10:
				cloneCameraState2 = MonoSingleton<StorySceneManager>.instance.cloneCameraBuffer.Find(obj.<ChangeSingleCamera>b__1);
				if (cloneCameraState2 != null)
				{
					goto __obf_state_44_9;
				}
				goto IL_0490;
			__obf_state_44_3:
				MonoSingleton<StorySceneManager>.instance.cloneCameraBuffer.Add(cloneCameraState);
				cinemachineBrain.m_DefaultBlend.m_Style = camParam.cameraPerformConfig.cameraSwitchPerform.blendStyle;
				if (camParam.cameraPerformConfig.cameraSwitchPerform.blendStyle == (CinemachineBlendDefinition.Style)7)
				{
					goto __obf_state_44_0;
				}
				goto IL_0137;
			__obf_state_44_5:
				if ((UnityEngine.Object)(camParam.cam) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_44_16;
			__obf_state_44_default:
				obj2 = new <>c__DisplayClass15_0();
				obj2.targetTag = targetTag;
				if (!((CameraSwitchSystem)(this)).CheckStationTemplateState())
				{
					return;
				}
				goto __obf_state_44_4;
			__obf_state_44_11:
				if (MonoSingleton<StorySceneManager>.instance.cloneCameraBuffer.Count > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_44_21;
				}
				goto IL_0490;
			__obf_state_44_4:
				cinemachineBrain = ((StorySceneManager)(MonoSingleton<StorySceneManager>.instance)).GetCinemachineBrain();
				if (!(UnityEngine.Object)(cinemachineBrain) == (UnityEngine.Object)(null))
				{
					goto __obf_state_44_5;
				}
				return;
			__obf_state_44_1:
				obj.currentCam = ((UnityEngine.Component)(cinemachineVirtualCamera)).gameObject;
				if ((UnityEngine.Object)(obj.currentCam) != (UnityEngine.Object)(null))
				{
					goto __obf_state_44_10;
				}
				goto IL_0490;
			__obf_state_44_19:
				((CameraSwitchSystem)(this)).SetGlobalCameraShake((NoiseSettings)(null), (1913848805), (1913848805), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_036e;
			__obf_state_44_18:
				gameObject2 = ((StorySceneManager)(MonoSingleton<StorySceneManager>.instance)).GetCloneCameraGroup();
				if ((UnityEngine.Object)(gameObject2) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_44_14;
			__obf_state_44_13:
				if (storyId == lastCameraStoryId)
				{
					goto IL_036e;
				}
				goto IL_0484;
			__obf_state_44_7:
				cinemachineBrain.m_DefaultBlend.m_Time = camParam.cameraPerformConfig.cameraSwitchPerform.blendTime;
				if (storyId.HasValue)
				{
					goto __obf_state_44_13;
				}
				goto IL_0484;
			__obf_state_44_9:
				if (((CameraSwitchSystem)(this)).CheckCameraIsSimilar((CloneCameraState)(cloneCameraState), (CloneCameraState)(cloneCameraState2)))
				{
					goto __obf_state_44_20;
				}
				goto IL_0490;
			__obf_state_44_17:
				logicCameraGroupInfo = MonoSingleton<StorySceneManager>.instance.logicCameraGroups.Find(obj2.<ChangeSingleCamera>b__0);
				if (logicCameraGroupInfo == null)
				{
					return;
				}
				goto __obf_state_44_18;
			__obf_state_44_8:
				cloneCameraState.targetTag = obj2.targetTag;
				if (checkSimilar)
				{
					goto __obf_state_44_6;
				}
				goto IL_0490;
			__obf_state_44_20:
				StoryDebug.Log((string)("sim"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				cloneCameraState.justBorn = (byte)(0) != 0;
				cloneCameraState.readyToDestory = (byte)(1) != 0;
				cloneCameraState.parentCamera = null;
				MonoSingleton<StorySceneManager>.instance.cloneCameraBuffer.Add(cloneCameraState);
				return;
			__obf_state_44_14:
				cloneCameraState = ((CameraSwitchSystem)(this)).CloneCameraGenerator((GameObject)(gameObject), (CameraPerformConfig)(camParam.cameraPerformConfig), (LogicCameraGroupInfo)(logicCameraGroupInfo), (GameObject)(null), (Transform)(((GameObject)(gameObject2)).transform), (nearClipPlane), (farClipPlane));
				if (cloneCameraState == null)
				{
					return;
				}
				goto __obf_state_44_8;
			__obf_state_44_15:
				cinemachineVirtualCamera = StoryFlowCameraTools.GetLivedVirturalCamera((CinemachineBrain)(cinemachineBrain));
				if ((UnityEngine.Object)(cinemachineVirtualCamera) != (UnityEngine.Object)(null))
				{
					goto __obf_state_44_1;
				}
				goto IL_0490;
			__obf_state_44_6:
				if (MonoSingleton<StorySceneManager>.instance.cloneCameraBuffer != null)
				{
					goto __obf_state_44_11;
				}
				goto IL_0490;
			__obf_state_44_16:
				gameObject = ((UnityEngine.Component)(camParam.cam)).gameObject;
				if (!(UnityEngine.Object)(gameObject))
				{
					return;
				}
				goto __obf_state_44_17;
			__obf_state_44_21:
				obj = new <>c__DisplayClass15_1();
				StoryDebug.Log((string)("Enter Sim"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				cinemachineVirtualCamera = null;
				obj.currentCam = null;
				cloneCameraState2 = null;
				if (((CinemachineBrain)(cinemachineBrain)).ActiveVirtualCamera != null)
				{
					goto __obf_state_44_15;
				}
				goto IL_0490;
			__obf_state_44_2:
				{
					((CameraSwitchSystem)(this)).SetCamHighestPriority((CinemachineVirtualCameraBase)(((GameObject)(cloneCameraState.cloneCamera)).GetComponent<CinemachineVirtualCamera>()), (CinemachineBrain)(cinemachineBrain), (storyId));
					return;
				}
			IL_0137:
				goto __obf_state_44_7;
			IL_0484:
				goto __obf_state_44_19;
			IL_0490:
				goto __obf_state_44_3;
			IL_036e:
				goto __obf_state_44_2;


		}

		public void ChangeSingleCameraWithAbsCamBefore(CameraRefTransParam camParam, string targetTag, Vector3 animCamPosition, Quaternion animCamRotate, float animCamFOV, float nearClipPlane, float farClipPlane, int? storyId = null)
		{
			int num = 8;
			GameObject gameObject3 = default;
			LogicCameraGroupInfo logicCameraGroupInfo = default;
			<>c__DisplayClass16_0 obj = default;
			CinemachineBrain cinemachineBrain = default;
			GameObject gameObject2 = default;
			GameObject gameObject = default;
			CinemachineBlendListCamera cinemachineBlendListCamera = default;
			CloneCameraState cloneCameraState = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					gameObject3 = ((UnityEngine.Component)(camParam.cam)).gameObject;
					if (!(UnityEngine.Object)(gameObject3))
					{
						return;
					}
					num = 0;
					break;
				case 3:
					if ((UnityEngine.Object)(camParam.cam) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 6;
					break;
				case 0:
					logicCameraGroupInfo = MonoSingleton<StorySceneManager>.instance.logicCameraGroups.Find(obj.<ChangeSingleCameraWithAbsCamBefore>b__0);
					if (logicCameraGroupInfo != null)
					{
						num = 4;
						break;
					}
					return;
				case 2:
					cinemachineBrain = ((StorySceneManager)(MonoSingleton<StorySceneManager>.instance)).GetCinemachineBrain();
					if (!(UnityEngine.Object)(cinemachineBrain) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 4:
					gameObject2 = ((StorySceneManager)(MonoSingleton<StorySceneManager>.instance)).GetCloneCameraGroup();
					if ((UnityEngine.Object)(gameObject2) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 5;
					break;
				case 7:
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(gameObject), (((byte)(0))) != 0);
					return;
				case 5:
					gameObject = new GameObject(StoryFlowCameraTools.GetUniqueGameObjectName((string)("BlendListCamera"), (Transform)(((GameObject)(gameObject2)).transform)));
					((Transform)(((GameObject)(gameObject)).transform)).parent = (Transform)(((GameObject)(gameObject2)).transform);
					((Transform)(((GameObject)(gameObject)).transform)).localPosition = (Vector3.zero);
					((Transform)(((GameObject)(gameObject)).transform)).localRotation = (Quaternion.identity);
					((Transform)(((GameObject)(gameObject)).transform)).localScale = (Vector3.one);
					cinemachineBlendListCamera = ((GameObject)(gameObject)).AddComponent<CinemachineBlendListCamera>();
					cinemachineBlendListCamera.m_Instructions = new CinemachineBlendListCamera.Instruction[2];
					cloneCameraState = ((CameraSwitchSystem)(this)).CloneCameraGenerator((GameObject)(gameObject3), (CameraPerformConfig)(camParam.cameraPerformConfig), (LogicCameraGroupInfo)(logicCameraGroupInfo), (GameObject)(gameObject), (Transform)(((GameObject)(gameObject2)).transform), (nearClipPlane), (farClipPlane));
					num = ((cloneCameraState == null) ? 7 : 1);
					break;
				default:
					obj = new <>c__DisplayClass16_0();
					obj.targetTag = targetTag;
					if (!((CameraSwitchSystem)(this)).CheckStationTemplateState())
					{
						return;
					}
					num = 2;
					break;
				case 1:
				{
					cloneCameraState.targetTag = obj.targetTag;
					CloneCameraState cloneCameraState2 = ((CameraSwitchSystem)(this)).AbsTransformCameraGenerate((animCamPosition), (animCamRotate), (animCamFOV), (GameObject)(gameObject), (Transform)(((GameObject)(gameObject2)).transform), (nearClipPlane), (farClipPlane));
					CinemachineBlendDefinition blend = new CinemachineBlendDefinition
					{
						m_Style = (CinemachineBlendDefinition.Style)(0),
						m_CustomCurve = null,
						m_Time = 1913848805
					};
					((Transform)(((GameObject)(cloneCameraState2.cloneCamera)).transform)).parent = (Transform)(((GameObject)(gameObject)).transform);
					cinemachineBlendListCamera.m_Instructions[0].m_VirtualCamera = ((GameObject)(cloneCameraState2.cloneCamera)).GetComponent<CinemachineVirtualCamera>();
					cinemachineBlendListCamera.m_Instructions[0].m_Blend = blend;
					cinemachineBlendListCamera.m_Instructions[0].m_Hold = 1913848805;
					CinemachineBlendDefinition blend2 = new CinemachineBlendDefinition
					{
						m_Style = camParam.cameraPerformConfig.cameraSwitchPerform.blendStyle,
						m_CustomCurve = camParam.cameraPerformConfig.cameraSwitchPerform.custromBlendCurve,
						m_Time = camParam.cameraPerformConfig.cameraSwitchPerform.blendTime
					};
					((Transform)(((GameObject)(cloneCameraState.cloneCamera)).transform)).parent = (Transform)(((GameObject)(gameObject)).transform);
					cinemachineBlendListCamera.m_Instructions[1].m_VirtualCamera = ((GameObject)(cloneCameraState.cloneCamera)).GetComponent<CinemachineVirtualCamera>();
					cinemachineBlendListCamera.m_Instructions[1].m_Blend = blend2;
					cinemachineBlendListCamera.m_Instructions[ExprUtility.Xor((-2097817526), (-2097817525))].m_Hold = 1913848805;
					CloneCameraState cloneCameraState3 = new CloneCameraState();
					cloneCameraState3.cloneCamera = gameObject;
					cloneCameraState3.relevantObject = null;
					cloneCameraState3.hangingGarbage = null;
					cloneCameraState3.parentCamera = null;
					cloneCameraState3.targetTag = null;
					cloneCameraState3.cameraPerformConfig = null;
					cloneCameraState3.hasChild = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					cloneCameraState3.justBorn = (byte)(1) != 0;
					cloneCameraState3.readyToDestory = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					cloneCameraState3.isAbsTransformCam = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					MonoSingleton<StorySceneManager>.instance.cloneCameraBuffer.Add(cloneCameraState2);
					MonoSingleton<StorySceneManager>.instance.cloneCameraBuffer.Add(cloneCameraState);
					MonoSingleton<StorySceneManager>.instance.cloneCameraBuffer.Add(cloneCameraState3);
					cinemachineBrain.m_DefaultBlend.m_Style = (CinemachineBlendDefinition.Style)(0);
					cinemachineBrain.m_DefaultBlend.m_CustomCurve = null;
					cinemachineBrain.m_DefaultBlend.m_Time = 1913848805;
					((CameraSwitchSystem)(this)).SetCamHighestPriority((CinemachineVirtualCameraBase)(((GameObject)(gameObject)).GetComponent<CinemachineBlendListCamera>()), (CinemachineBrain)(cinemachineBrain), (storyId));
					return;
				}
				}
			}
		}

		public void ChangeAbsCamera(CameraSwitchPerformConfig cameraSwitchPerform, Vector3 animCamPosition, Vector3 animCamRotate, float animCamFOV, float nearClipPlane, float farClipPlane)
		{
			Quaternion quaternion = Quaternion.Euler((animCamRotate));
			((CameraSwitchSystem)(this)).ChangeAbsCamera((CameraSwitchPerformConfig)(cameraSwitchPerform), (animCamPosition), (quaternion), (animCamFOV), (nearClipPlane), (farClipPlane));
		}

		public void ChangeAbsCamera(CameraSwitchPerformConfig cameraSwitchPerform, Vector3 animCamPosition, Quaternion animCamRotate, float animCamFOV, float nearClipPlane, float farClipPlane)
		{
			CloneCameraState cloneCameraState = default;
			CinemachineBrain cinemachineBrain = default;
			GameObject gameObject = default;
					goto __obf_state_45_default;
			__obf_state_45_5:
				MonoSingleton<StorySceneManager>.instance.cloneCameraBuffer.Add(cloneCameraState);
				cinemachineBrain.m_DefaultBlend.m_Style = cameraSwitchPerform.blendStyle;
				if (cameraSwitchPerform.blendStyle == (CinemachineBlendDefinition.Style)7)
				{
					goto __obf_state_45_2;
				}
				goto IL_00eb;
			__obf_state_45_default:
				if (!((CameraSwitchSystem)(this)).CheckStationTemplateState())
				{
					return;
				}
				goto __obf_state_45_1;
			__obf_state_45_4:
				gameObject = ((StorySceneManager)(MonoSingleton<StorySceneManager>.instance)).GetCloneCameraGroup();
				if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_45_6;
			__obf_state_45_2:
				cinemachineBrain.m_DefaultBlend.m_CustomCurve = cameraSwitchPerform.custromBlendCurve;
				goto IL_00eb;
			__obf_state_45_1:
				cinemachineBrain = ((StorySceneManager)(MonoSingleton<StorySceneManager>.instance)).GetCinemachineBrain();
				if ((UnityEngine.Object)(cinemachineBrain) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_45_4;
			__obf_state_45_6:
				cloneCameraState = ((CameraSwitchSystem)(this)).AbsTransformCameraGenerate((animCamPosition), (animCamRotate), (animCamFOV), (GameObject)(null), (Transform)(((GameObject)(gameObject)).transform), (nearClipPlane), (farClipPlane));
				if (cloneCameraState != null)
				{
					goto __obf_state_45_5;
				}
				return;
			__obf_state_45_3:
				{
					cinemachineBrain.m_DefaultBlend.m_Time = cameraSwitchPerform.blendTime;
					((CameraSwitchSystem)(this)).SetCamHighestPriority((CinemachineVirtualCameraBase)(((GameObject)(cloneCameraState.cloneCamera)).GetComponent<CinemachineVirtualCamera>()), (CinemachineBrain)(cinemachineBrain), (null));
					return;
				}
			IL_00eb:
				goto __obf_state_45_3;


		}

		public void ChangeAnimatedCamera(CameraSwitchPerformConfig cameraSwitchPerform, SimplePerformConfigMeta animCameraConfig, float nearClipPlane, float farClipPlane)
		{
			CloneCameraState cloneCameraState = default;
			CinemachineBrain cinemachineBrain = default;
			GameObject gameObject = default;
					goto __obf_state_46_default;
			__obf_state_46_2:
				MonoSingleton<StorySceneManager>.instance.cloneCameraBuffer.Add(cloneCameraState);
				cinemachineBrain.m_DefaultBlend.m_Style = cameraSwitchPerform.blendStyle;
				if (cameraSwitchPerform.blendStyle == (CinemachineBlendDefinition.Style)7)
				{
					goto __obf_state_46_5;
				}
				goto IL_00f2;
			__obf_state_46_1:
				gameObject = ((StorySceneManager)(MonoSingleton<StorySceneManager>.instance)).GetCloneCameraGroup();
				if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_46_4;
			__obf_state_46_4:
				cloneCameraState = ((CameraSwitchSystem)(this)).AnimatedCameraGenerate((SimplePerformConfigMeta)(animCameraConfig), (Transform)(((GameObject)(gameObject)).transform), (nearClipPlane), (farClipPlane));
				if (cloneCameraState != null)
				{
					goto __obf_state_46_2;
				}
				return;
			__obf_state_46_0:
				cinemachineBrain = ((StorySceneManager)(MonoSingleton<StorySceneManager>.instance)).GetCinemachineBrain();
				if (!(UnityEngine.Object)(cinemachineBrain) == (UnityEngine.Object)(null))
				{
					goto __obf_state_46_1;
				}
				return;
			__obf_state_46_5:
				cinemachineBrain.m_DefaultBlend.m_CustomCurve = cameraSwitchPerform.custromBlendCurve;
				goto IL_00f2;
			__obf_state_46_default:
				if (!((CameraSwitchSystem)(this)).CheckStationTemplateState())
				{
					return;
				}
				goto __obf_state_46_0;
			__obf_state_46_6:
				{
					cinemachineBrain.m_DefaultBlend.m_Time = cameraSwitchPerform.blendTime;
					((CameraSwitchSystem)(this)).SetCamHighestPriority((CinemachineVirtualCameraBase)(((GameObject)(cloneCameraState.cloneCamera)).GetComponent<CinemachineVirtualCamera>()), (CinemachineBrain)(cinemachineBrain), (null));
					return;
				}
			IL_00f2:
				goto __obf_state_46_6;


		}

		public unsafe void ChangeBlendListCamera(CameraGroupRefTransParam camGroupParam, string targetTag, bool checkSimilar, float nearClipPlane, float farClipPlane, int? storyId = null)
		{
			int num = 19;
			LogicCameraGroupInfo logicCameraGroupInfo = default;
			List<LogicCameraGroupInfo> list = default;
			Predicate<LogicCameraGroupInfo> match = default;
			GameObject gameObject2 = default;
			<>c__DisplayClass20_0 obj = default;
			<>c__DisplayClass20_1 obj2 = default;
			CinemachineBlendDefinition cinemachineBlendDefinition = default;
			CloneCameraState cloneCameraState2 = default;
			GameObject gameObject = default;
			GameObject gameObject3 = default;
			while (true)
			{
				List<LogicCameraGroupInfo> list2;
				Predicate<LogicCameraGroupInfo> predicate;
				switch (num)
				{
				case 8:
					logicCameraGroupInfo = list.Find(match);
					if (logicCameraGroupInfo != null)
					{
						num = 6;
						break;
					}
					goto IL_007d;
				case 3:
					gameObject2 = ((UnityEngine.Component)(obj.camGroupParam.camGroup[obj2.i].cam)).gameObject;
					if ((UnityEngine.Object)(gameObject2))
					{
						num = 7;
						break;
					}
					goto IL_007d;
				case 11:
					obj.brain = ((StorySceneManager)(MonoSingleton<StorySceneManager>.instance)).GetCinemachineBrain();
					if ((UnityEngine.Object)(obj.brain) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 18;
					break;
				default:
					obj = new <>c__DisplayClass20_0();
					obj.targetTag = targetTag;
					obj.checkSimilar = checkSimilar;
					obj.<>4__this = this;
					obj.camGroupParam = camGroupParam;
					if (!((CameraSwitchSystem)(this)).CheckStationTemplateState())
					{
						return;
					}
					num = 11;
					break;
				case 14:
				{
					int num2 = obj2.i;
					obj2.i = num2 + ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0100;
				}
				case 6:
					cinemachineBlendDefinition = new CinemachineBlendDefinition
					{
						m_CustomCurve = obj.camGroupParam.camGroup[obj2.i].cameraPerformConfig.cameraSwitchPerform.custromBlendCurve,
						m_Style = obj.camGroupParam.camGroup[obj2.i].cameraPerformConfig.cameraSwitchPerform.blendStyle,
						m_Time = obj.camGroupParam.camGroup[obj2.i].cameraPerformConfig.cameraSwitchPerform.blendTime
					};
					cloneCameraState2 = ((CameraSwitchSystem)(this)).CloneCameraGenerator((GameObject)(gameObject2), (CameraPerformConfig)(obj.camGroupParam.camGroup[obj2.i].cameraPerformConfig), (LogicCameraGroupInfo)(logicCameraGroupInfo), (GameObject)(gameObject), (Transform)(((GameObject)(gameObject3)).transform), (nearClipPlane), (farClipPlane));
					num = ((cloneCameraState2 == null) ? 4 : 5);
					break;
				case 18:
					if (obj.camGroupParam.camGroup != null)
					{
						num = 15;
						break;
					}
					return;
				case 7:
					list2 = MonoSingleton<StorySceneManager>.instance.logicCameraGroups;
					predicate = obj.<>9__0;
					if (predicate == null)
					{
						match = predicate;
						list = list2;
						num = 12;
						break;
					}
					goto IL_067d;
				case 4:
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(gameObject), (((byte)(0))) != 0);
					return;
				case 2:
					((Transform)(((GameObject)(cloneCameraState2.cloneCamera)).transform)).parent = (Transform)(((GameObject)(gameObject)).transform);
					obj.cineBlendListCam.m_Instructions[obj2.i].m_VirtualCamera = ((GameObject)(cloneCameraState2.cloneCamera)).GetComponent<CinemachineVirtualCamera>();
					obj.cineBlendListCam.m_Instructions[obj2.i].m_Blend = cinemachineBlendDefinition;
					obj.cineBlendListCam.m_Instructions[obj2.i].m_Hold = obj.camGroupParam.camGroup[obj2.i].cameraPerformConfig.blendListHoldOnTime;
					obj.childCamState.Add(cloneCameraState2);
					goto IL_007d;
				case 12:
					list2 = list;
					predicate = (obj.<>9__0 = obj.<ChangeBlendListCamera>b__0);
					goto IL_067d;
				case 15:
					if (obj.camGroupParam.camGroup.Count <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 17;
					break;
				case 13:
					if (obj.isSim)
					{
						num = 0;
						break;
					}
					goto IL_0661;
				case 9:
					gameObject = new GameObject(StoryFlowCameraTools.GetUniqueGameObjectName((string)("BlendListCamera"), (Transform)(((GameObject)(gameObject3)).transform)));
					((Transform)(((GameObject)(gameObject)).transform)).parent = (Transform)(((GameObject)(gameObject3)).transform);
					((Transform)(((GameObject)(gameObject)).transform)).localPosition = (Vector3.zero);
					((Transform)(((GameObject)(gameObject)).transform)).localRotation = (Quaternion.identity);
					((Transform)(((GameObject)(gameObject)).transform)).localScale = (Vector3.one);
					obj.cineBlendListCam = ((GameObject)(gameObject)).AddComponent<CinemachineBlendListCamera>();
					obj.cineBlendListCam.m_Instructions = new CinemachineBlendListCamera.Instruction[obj.camGroupParam.camGroup.Count];
					obj.childCamState = new List<CloneCameraState>();
					obj.currentCloneCamState = null;
					obj.isSim = (byte)(0) != 0;
					obj2.i = 0;
					goto IL_0100;
				case 17:
					gameObject3 = ((StorySceneManager)(MonoSingleton<StorySceneManager>.instance)).GetCloneCameraGroup();
					if ((UnityEngine.Object)(gameObject3) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				case 1:
					if (MonoSingleton<StorySceneManager>.instance.logicCameraGroups == null)
					{
						return;
					}
					num = 9;
					break;
				case 5:
					cloneCameraState2.targetTag = obj.targetTag;
					if (!CheckFirstCamSimilar((CloneCameraState)(cloneCameraState2), (cinemachineBlendDefinition), ref *(CameraSwitchSystem.<>c__DisplayClass20_1*)((UIntPtr)(&obj2))))
					{
						num = 2;
						break;
					}
					goto IL_007d;
				case 0:
					((Transform)(((GameObject)(obj.currentCloneCamState.cloneCamera)).transform)).parent = (Transform)(((GameObject)(gameObject)).transform);
					obj.currentCloneCamState.parentCamera = gameObject;
					obj.currentCloneCamState.justBorn = (byte)(1) != 0;
					obj.currentCloneCamState.hasChild = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					obj.currentCloneCamState.readyToDestory = (byte)(0) != 0;
					goto IL_0661;
				case 16:
					num = ((obj2.i < obj.camGroupParam.camGroup.Count) ? 3 : 13);
					break;
				case 10:
					{
						List<CloneCameraState>.Enumerator enumerator = obj.childCamState.GetEnumerator();
						try
						{
							while (true)
							{
								IL_06e2:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_06a3;
										}
										num = 1;
										continue;
									}
									CloneCameraState current = enumerator.Current;
									MonoSingleton<StorySceneManager>.instance.cloneCameraBuffer.Add(current);
									goto IL_06e2;
									continue;
									end_IL_06a3:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								obj.brain.m_DefaultBlend.m_CustomCurve = obj.camGroupParam.camGroupTransInPerform.custromBlendCurve;
								goto IL_073d;
							default:
							{
								CloneCameraState cloneCameraState = new CloneCameraState();
								cloneCameraState.cloneCamera = gameObject;
								cloneCameraState.relevantObject = null;
								cloneCameraState.hangingGarbage = null;
								cloneCameraState.parentCamera = null;
								cloneCameraState.targetTag = null;
								cloneCameraState.cameraPerformConfig = null;
								cloneCameraState.hasChild = (byte)(1) != 0;
								cloneCameraState.justBorn = (byte)(1) != 0;
								cloneCameraState.readyToDestory = (byte)(0) != 0;
								cloneCameraState.isAbsTransformCam = (byte)(0) != 0;
								MonoSingleton<StorySceneManager>.instance.cloneCameraBuffer.Add(cloneCameraState);
								obj.brain.m_DefaultBlend.m_Style = obj.camGroupParam.camGroupTransInPerform.blendStyle;
								if (obj.camGroupParam.camGroupTransInPerform.blendStyle == (CinemachineBlendDefinition.Style)7)
								{
									num = 2;
									break;
								}
								goto IL_073d;
							}
							case 1:
								{
									obj.brain.m_DefaultBlend.m_Time = obj.camGroupParam.camGroupTransInPerform.blendTime;
									((CameraSwitchSystem)(this)).SetCamHighestPriority((CinemachineVirtualCameraBase)(((GameObject)(gameObject)).GetComponent<CinemachineBlendListCamera>()), (CinemachineBrain)(obj.brain), (storyId));
									return;
								}
								IL_073d:
								num = 1;
								break;
							}
						}
					}
					IL_067d:
					match = predicate;
					list = list2;
					num = 8;
					break;
					IL_0100:
					num = 16;
					break;
					IL_0661:
					num = 10;
					break;
					IL_007d:
					num = 14;
					break;
				}
			}
		}

		public void SetGlobalCameraShake(NoiseSettings noise, float ampli = 0.1f, float freq = 1f, int priority = 0)
		{
			int num = 0;
			CinemachineBrain cinemachineBrain = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((CameraSwitchSystem)(this)).ResetCameraShake((CinemachineVirtualCameraBase)(((CinemachineBrain)(cinemachineBrain)).ActiveBlend.CamA as CinemachineVirtualCameraBase));
					((CameraSwitchSystem)(this)).ResetCameraShake((CinemachineVirtualCameraBase)(((CinemachineBrain)(cinemachineBrain)).ActiveBlend.CamB as CinemachineVirtualCameraBase));
					goto IL_00ae;
				case 6:
					if ((UnityEngine.Object)(camShakeType) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					return;
				case 5:
					camShakePriority = -1;
					return;
				case 1:
					((CameraSwitchSystem)(this)).ResetCameraShake((CinemachineVirtualCameraBase)(((CinemachineBrain)(cinemachineBrain)).ActiveVirtualCamera as CinemachineVirtualCameraBase));
					goto IL_00ae;
				default:
					if (priority >= camShakePriority)
					{
						num = 4;
						break;
					}
					goto IL_00ae;
				case 3:
					num = (((CinemachineBrain)(cinemachineBrain)).IsBlending ? 2 : 1);
					break;
				case 4:
					{
						camShakeType = noise;
						camShakeAmpli = ampli;
						camShakeFreq = freq;
						camShakePriority = priority;
						cinemachineBrain = ((StorySceneManager)(MonoSingleton<StorySceneManager>.instance)).GetCinemachineBrain();
						if ((UnityEngine.Object)(cinemachineBrain) == (UnityEngine.Object)(null))
						{
							return;
						}
						num = 3;
						break;
					}
					IL_00ae:
					num = 6;
					break;
				}
			}
		}

		public void SyncCameraShakeToGlobal(CinemachineVirtualCameraBase vc)
		{
			((CameraSwitchSystem)(this)).ResetCameraShake((CinemachineVirtualCameraBase)(vc));
		}

		private unsafe CloneCameraState CloneCameraGenerator(GameObject oriCam, CameraPerformConfig cameraPerformConfig, LogicCameraGroupInfo logicCameraGroupInfo, GameObject parentCamera, Transform cloneGameraGroupTransform, float nearClipPlane, float farClipPlane)
		{
			int num = 39;
			GameObject gameObject4 = default;
			GameObject gameObject8 = default;
			GameObject gameObject = default;
			GameObject gameObject5 = default;
			Transform transform4 = default;
			ref LensSettings reference2 = default;
			CinemachineVirtualCamera cinemachineVirtualCamera = default;
			GameObject gameObject2 = default;
			List<GameObject> list3 = default;
			Vector3 vector = default;
			int num3 = default;
			CinemachineTargetGroup.Target[] targets2 = default;
			CameraNameInfo cameraNameInfo = default;
			HangingWithRelevantObjects hangingWithRelevantObjects2 = default;
			object obj27 = default;
			HangingInfoStringOffsetByName hangingInfoStringOffsetByName10 = default;
			object obj25 = default;
			List<GameObject> list = default;
			object obj28 = default;
			HangingWithRelevantObjects hangingWithRelevantObjects = default;
			int num2 = default;
			CameraController cameraController = default;
			List<GameObject> list2 = default;
			CinemachineTargetGroup.Target[] targets = default;
			ref LensSettings reference3 = default;
			float farClipPlane2 = default;
			GameObject gameObject6 = default;
			GameObject gameObject7 = default;
			CinemachineComposer cinemachineComposer = default;
			CinemachineTransposer cinemachineTransposer = default;
			object obj23 = default;
			HangingInfoStringOffsetByName hangingInfoStringOffsetByName8 = default;
			object obj22 = default;
			object obj21 = default;
			object obj20 = default;
			HangingInfoStringOffsetByName hangingInfoStringOffsetByName7 = default;
			object obj19 = default;
			object obj18 = default;
			object obj2 = default;
			HangingInfoStringOffsetByName hangingInfoStringOffsetByName2 = default;
			object obj4 = default;
			object obj6 = default;
			object obj8 = default;
			HangingInfoStringOffsetByName hangingInfoStringOffsetByName4 = default;
			object obj10 = default;
			object obj13 = default;
			HangingInfoStringOffsetByName hangingInfoStringOffsetByName6 = default;
			object obj15 = default;
			object obj17 = default;
			while (true)
			{
				GameObject gameObject3;
				Transform transform3;
				ref LensSettings reference;
				float num4;
				object obj11;
				object obj24;
				HangingInfoStringOffsetByName hangingInfoStringOffsetByName9;
				object obj26;
				string text2;
				object obj;
				HangingInfoStringOffsetByName hangingInfoStringOffsetByName;
				object obj3;
				object obj5;
				object obj7;
				HangingInfoStringOffsetByName hangingInfoStringOffsetByName3;
				object obj9;
				string text;
				switch (num)
				{
				case 52:
					gameObject3 = gameObject4;
					transform3 = ((GameObject)(gameObject8)).transform;
					goto IL_1970;
				case 27:
					gameObject = UnityEngine.Object.Instantiate((GameObject)(gameObject5), (Transform)(transform4));
					((GameObject)(gameObject)).SetActive((((byte)(0))) != 0);
					((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(cloneGameraGroupTransform), (((byte)(0))) != 0);
					StoryFlowCameraTools.StandardizeCamera((GameObject)(gameObject));
					num = ((!(UnityEngine.Object)(parentCamera) != (UnityEngine.Object)(null)) ? 28 : 31);
					continue;
				case 51:
					reference = ref reference2;
					num4 = farClipPlane;
					goto IL_199c;
				case 54:
				{
					Transform transform5 = ((CameraSwitchSystem)(this)).GeneratePositionOffsetsTransform((Transform)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt), (cameraPerformConfig.lookAtHangingOffset), (((Transform)(((GameObject)(gameObject2)).transform)).rotation), (((byte)(1))) != 0, (((byte)(0))) != 0);
					((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt = (Transform)(transform5);
					list3.Add(((UnityEngine.Component)(((Transform)(transform5)).parent)).gameObject);
					vector = (((Transform)(transform5)).position) - (((Transform)(((Transform)(transform5)).parent)).position);
					goto IL_1747;
				}
				case 20:
					if (num3 >= targets2.Length)
					{
						goto IL_1894;
					}
					num = 7;
					continue;
				case 8:
				{
					HangingInfoStringOffsetByName lookAtHanging = cameraNameInfo.baseCamInfo.lookAtHanging;
					if (hangingWithRelevantObjects2 != null)
					{
						obj27 = "（解析";
						hangingInfoStringOffsetByName10 = lookAtHanging;
						obj25 = "StoryFlow 找不到镜头挂点目标，无法生成克隆相机：lookAtHanging=";
						num = 17;
					}
					else
					{
						obj27 = "（解析";
						hangingInfoStringOffsetByName10 = lookAtHanging;
						obj25 = "StoryFlow 找不到镜头挂点目标，无法生成克隆相机：lookAtHanging=";
						num = 14;
					}
					continue;
				}
				case 29:
				{
					list.Remove(((UnityEngine.Component)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt)).gameObject);
					GameObject gameObject11 = new GameObject(StoryFlowCameraTools.GetHangingStructuredName((string)(((UnityEngine.Object)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt)).name), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
					((UnityEngine.Object)(gameObject11)).name = (string)(StoryFlowCameraTools.GetUniqueGameObjectName((string)(((UnityEngine.Object)(gameObject11)).name), (Transform)(((GameObject)(((StorySceneManager)(MonoSingleton<StorySceneManager>.instance)).GetHangingGroup())).transform)));
					((Transform)(((GameObject)(gameObject11)).transform)).parent = (Transform)(((GameObject)(((StorySceneManager)(MonoSingleton<StorySceneManager>.instance)).GetHangingGroup())).transform);
					((Transform)(((GameObject)(gameObject11)).transform)).position = (((Transform)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt)).position);
					((Transform)(((GameObject)(gameObject11)).transform)).rotation = (((Transform)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt)).rotation);
					((Transform)(((GameObject)(gameObject11)).transform)).localScale = (Vector3.one);
					Transform transform11 = ((CameraSwitchSystem)(this)).GeneratePositionOffsetsTransform((Transform)(((GameObject)(gameObject11)).transform), (cameraPerformConfig.lookAtHangingOffset), (((Transform)(((GameObject)(gameObject2)).transform)).rotation), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0);
					((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt = (Transform)(transform11);
					list3.Add(gameObject11);
					list.Add(gameObject11);
					vector = (((Transform)(transform11)).position) - (((Transform)(((Transform)(transform11)).parent)).position);
					goto IL_1747;
				}
				case 7:
				{
					list.Remove(((UnityEngine.Component)(targets2[num3].target)).gameObject);
					GameObject gameObject9 = new GameObject(StoryFlowCameraTools.GetHangingStructuredName((string)(((UnityEngine.Object)(targets2[num3].target)).name), (((byte)(0))) != 0));
					((UnityEngine.Object)(gameObject9)).name = (string)(StoryFlowCameraTools.GetUniqueGameObjectName((string)(((UnityEngine.Object)(gameObject9)).name), (Transform)(((GameObject)(((StorySceneManager)(MonoSingleton<StorySceneManager>.instance)).GetHangingGroup())).transform)));
					((Transform)(((GameObject)(gameObject9)).transform)).parent = (Transform)(((GameObject)(((StorySceneManager)(MonoSingleton<StorySceneManager>.instance)).GetHangingGroup())).transform);
					((Transform)(((GameObject)(gameObject9)).transform)).position = (((Transform)(targets2[num3].target)).position);
					((Transform)(((GameObject)(gameObject9)).transform)).rotation = (((Transform)(targets2[num3].target)).rotation);
					((Transform)(((GameObject)(gameObject9)).transform)).localScale = (Vector3.one);
					targets2[num3].target = ((GameObject)(gameObject9)).transform;
					list3.Add(gameObject9);
					list.Add(gameObject9);
					num3 += 1;
					goto IL_0ad3;
				}
				case 37:
				{
					Transform transform8 = (Transform)obj28;
					hangingWithRelevantObjects2 = ((StorySceneManager)(MonoSingleton<StorySceneManager>.instance)).GetHangingTarget((HangingInfoStringOffsetByName)(cameraNameInfo.baseCamInfo.lookAtHanging), (LogicCameraGroupInfo)(logicCameraGroupInfo), (Transform)(transform8), (HangingPerformType)((int)cameraPerformConfig.lookAtPerform));
					hangingWithRelevantObjects = ((StorySceneManager)(MonoSingleton<StorySceneManager>.instance)).GetHangingTarget((HangingInfoStringOffsetByName)(cameraNameInfo.baseCamInfo.followHanging), (LogicCameraGroupInfo)(logicCameraGroupInfo), (Transform)(transform8), (HangingPerformType)((int)cameraPerformConfig.followPerform));
					num = ((hangingWithRelevantObjects2 != null && hangingWithRelevantObjects != null) ? 33 : 8);
					continue;
				}
				case 4:
				{
					Transform transform6 = ((CameraSwitchSystem)(this)).GeneratePositionOffsetsTransform((Transform)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt), (cameraPerformConfig.lookAtHangingOffset), (((Transform)(((GameObject)(gameObject2)).transform)).rotation), (((byte)(1))) != 0, (((byte)(0))) != 0);
					((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt = (Transform)(transform6);
					vector = (((Transform)(transform6)).position) - (((Transform)(((Transform)(transform6)).parent)).position);
					list3.Add(((UnityEngine.Component)(((Transform)(((Transform)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt)).parent)).parent)).gameObject);
					goto IL_1747;
				}
				case 50:
					num2 = 0;
					goto IL_0238;
				case 2:
					cameraController = ((GameObject)(gameObject)).GetComponent<CameraController>();
					cinemachineVirtualCamera = ((GameObject)(gameObject)).GetComponent<CinemachineVirtualCamera>();
					num = ((UnityEngine.Object)(cinemachineVirtualCamera) == (UnityEngine.Object)(null) ? 40 : 46);
					continue;
				case 22:
					gameObject3 = gameObject4;
					transform3 = cloneGameraGroupTransform;
					goto IL_1970;
				case 36:
					list = new List<GameObject>();
					list2 = new List<GameObject>();
					if (cameraNameInfo != null)
					{
						num = 23;
						continue;
					}
					goto IL_0101;
				case 47:
					if (num2 >= targets.Length)
					{
						goto IL_05ee;
					}
					num = 0;
					continue;
				case 19:
				{
					Transform transform12 = ((CameraSwitchSystem)(this)).GeneratePositionOffsetsTransform((Transform)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Follow), (vector), (Quaternion.identity), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Follow = (Transform)(transform12);
					list3.Add(((UnityEngine.Component)(((Transform)(transform12)).parent)).gameObject);
					goto IL_191e;
				}
				case 31:
					((UnityEngine.Object)(gameObject)).name = (string)(StoryFlowCameraTools.GetUniqueGameObjectName((string)(StoryFlowCameraTools.TransToCloneCameraName((string)(((UnityEngine.Object)(oriCam)).name))), (Transform)(((GameObject)(parentCamera)).transform)));
					goto IL_0e89;
				case 16:
					if ((UnityEngine.Object)(((GameObject)(oriCam)).GetComponent<CinemachineVirtualCamera>()) == (UnityEngine.Object)(null))
					{
						goto IL_1739;
					}
					num = 41;
					continue;
				case 42:
					reference3.FarClipPlane = farClipPlane2;
					((GameObject)(gameObject)).SetActive((((byte)(1))) != 0);
					if ((UnityEngine.Object)(cameraController) != (UnityEngine.Object)(null))
					{
						num = 24;
						continue;
					}
					break;
				case 0:
				{
					list2.Remove(((UnityEngine.Component)(targets[num2].target)).gameObject);
					GameObject gameObject12 = new GameObject(StoryFlowCameraTools.GetHangingStructuredName((string)(((UnityEngine.Object)(targets[num2].target)).name), (((byte)(0))) != 0));
					((UnityEngine.Object)(gameObject12)).name = (string)(StoryFlowCameraTools.GetUniqueGameObjectName((string)(((UnityEngine.Object)(gameObject12)).name), (Transform)(((GameObject)(((StorySceneManager)(MonoSingleton<StorySceneManager>.instance)).GetHangingGroup())).transform)));
					((Transform)(((GameObject)(gameObject12)).transform)).parent = (Transform)(((GameObject)(((StorySceneManager)(MonoSingleton<StorySceneManager>.instance)).GetHangingGroup())).transform);
					((Transform)(((GameObject)(gameObject12)).transform)).position = (((Transform)(targets[num2].target)).position);
					((Transform)(((GameObject)(gameObject12)).transform)).rotation = (((Transform)(targets[num2].target)).rotation);
					((Transform)(((GameObject)(gameObject12)).transform)).localScale = (Vector3.one);
					targets[num2].target = ((GameObject)(gameObject12)).transform;
					list3.Add(gameObject12);
					list2.Add(gameObject12);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0238;
				}
				case 28:
					((UnityEngine.Object)(gameObject)).name = (string)(StoryFlowCameraTools.GetUniqueGameObjectName((string)(StoryFlowCameraTools.TransToCloneCameraName((string)(((UnityEngine.Object)(oriCam)).name))), (Transform)(cloneGameraGroupTransform)));
					goto IL_0e89;
				case 23:
					if (!(UnityEngine.Object)(logicCameraGroupInfo.groupGameObject) != (UnityEngine.Object)(null))
					{
						obj11 = null;
						goto IL_19ac;
					}
					num = 18;
					continue;
				case 11:
				{
					((CameraController)(cameraController)).Init((CameraNameInfo)(cameraNameInfo));
					((CameraController)(cameraController)).Refresh();
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(gameObject6), (((byte)(0))) != 0);
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(gameObject2), (((byte)(0))) != 0);
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(gameObject7), (((byte)(0))) != 0);
					CloneCameraState cloneCameraState = new CloneCameraState
					{
						cloneCamera = gameObject,
						hangingGarbage = list3
					};
					List<GameObject> list4 = new List<GameObject>(list);
					list4.AddRange(((IEnumerable<GameObject>)(list2)).Except((IEnumerable<GameObject>)(list)));
					cloneCameraState.relevantObject = list4;
					cloneCameraState.cameraPerformConfig = cameraPerformConfig;
					cloneCameraState.parentCamera = parentCamera;
					cloneCameraState.hasChild = (byte)(0) != 0;
					cloneCameraState.justBorn = (byte)(1) != 0;
					cloneCameraState.readyToDestory = (byte)(0) != 0;
					cloneCameraState.isAbsTransformCam = (byte)(0) != 0;
					return cloneCameraState;
				}
				case 15:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0ad3;
				case 40:
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(gameObject), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return null;
				case 26:
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(cinemachineComposer), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0723;
				case 12:
				{
					list2.Remove(((UnityEngine.Component)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Follow)).gameObject);
					GameObject gameObject10 = new GameObject(StoryFlowCameraTools.GetHangingStructuredName((string)(((UnityEngine.Object)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Follow)).name), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
					((UnityEngine.Object)(gameObject10)).name = (string)(StoryFlowCameraTools.GetUniqueGameObjectName((string)(((UnityEngine.Object)(gameObject10)).name), (Transform)(((GameObject)(((StorySceneManager)(MonoSingleton<StorySceneManager>.instance)).GetHangingGroup())).transform)));
					((Transform)(((GameObject)(gameObject10)).transform)).parent = (Transform)(((GameObject)(((StorySceneManager)(MonoSingleton<StorySceneManager>.instance)).GetHangingGroup())).transform);
					((Transform)(((GameObject)(gameObject10)).transform)).position = (((Transform)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Follow)).position);
					((Transform)(((GameObject)(gameObject10)).transform)).rotation = (((Transform)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Follow)).rotation);
					((Transform)(((GameObject)(gameObject10)).transform)).localScale = (Vector3.one);
					Transform transform10 = ((CameraSwitchSystem)(this)).GeneratePositionOffsetsTransform((Transform)(((GameObject)(gameObject10)).transform), (vector), (Quaternion.identity), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
					((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Follow = (Transform)(transform10);
					list3.Add(gameObject10);
					list2.Add(gameObject10);
					goto IL_191e;
				}
				case 46:
				{
					cinemachineVirtualCamera.m_Lens.NearClipPlane = CameraSwitchSystem.ClampNearClipPlane((nearClipPlane));
					ref LensSettings lens = ref cinemachineVirtualCamera.m_Lens;
					if (!(farClipPlane > cinemachineVirtualCamera.m_Lens.NearClipPlane))
					{
						reference2 = ref lens;
						num = 38;
					}
					else
					{
						reference2 = ref lens;
						num = 51;
					}
					continue;
				}
				case 41:
					StoryFlowAnimCore.FlushPendingEvaluations();
					gameObject8 = ((StorySceneManager)(MonoSingleton<StorySceneManager>.instance)).GetInactiveHolder();
					if (!(UnityEngine.Object)(gameObject8) != (UnityEngine.Object)(null))
					{
						gameObject4 = oriCam;
						num = 22;
					}
					else
					{
						gameObject4 = oriCam;
						num = 52;
					}
					continue;
				case 45:
				{
					list3 = new List<GameObject>();
					gameObject2 = new GameObject();
					((Transform)(((GameObject)(gameObject2)).transform)).parent = (Transform)(((UnityEngine.Component)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt)).transform);
					((UnityEngine.Object)(gameObject2)).name = (string)(StoryFlowCameraTools.GetUniqueGameObjectName((string)("tempLookAtHanging"), (Transform)(((Transform)(((GameObject)(gameObject2)).transform)).parent)));
					((Transform)(((GameObject)(gameObject2)).transform)).localRotation = (Quaternion.identity);
					((Transform)(((GameObject)(gameObject2)).transform)).localPosition = (Vector3.zero);
					gameObject6 = new GameObject();
					((Transform)(((GameObject)(gameObject6)).transform)).parent = (Transform)(((UnityEngine.Component)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Follow)).transform);
					((UnityEngine.Object)(gameObject6)).name = (string)(StoryFlowCameraTools.GetUniqueGameObjectName((string)("tempFollowHanging"), (Transform)(((Transform)(((GameObject)(gameObject6)).transform)).parent)));
					((Transform)(((GameObject)(gameObject6)).transform)).localRotation = (Quaternion.identity);
					((Transform)(((GameObject)(gameObject6)).transform)).localPosition = (Vector3.zero);
					Transform transform9 = ((GameObject)(gameObject6)).transform;
					Quaternion quaternion = ((Transform)(((GameObject)(gameObject6)).transform)).rotation;
					float x = ((Quaternion*)((nint)(&quaternion)))->eulerAngles.x;
					quaternion = ((Transform)(((GameObject)(gameObject6)).transform)).rotation;
					((Transform)(transform9)).rotation = (Quaternion.Euler((new Vector3(x, ((Quaternion*)((nint)(&quaternion)))->eulerAngles.y, 1913848805))));
					gameObject7 = new GameObject();
					((Transform)(((GameObject)(gameObject7)).transform)).parent = (Transform)(((GameObject)(gameObject6)).transform);
					((UnityEngine.Object)(gameObject7)).name = (string)(StoryFlowCameraTools.GetUniqueGameObjectName((string)("tempCamPositoin"), (Transform)(((Transform)(((GameObject)(gameObject7)).transform)).parent)));
					((Transform)(((GameObject)(gameObject7)).transform)).localRotation = (Quaternion.identity);
					((Transform)(((GameObject)(gameObject7)).transform)).localPosition = (((CinemachineVirtualCamera)(cinemachineVirtualCamera)).GetCinemachineComponent<CinemachineTransposer>().m_FollowOffset);
					((Transform)(((GameObject)(gameObject2)).transform)).rotation = (Quaternion.LookRotation(((((Transform)(((GameObject)(gameObject7)).transform)).position) - (((Transform)(((GameObject)(gameObject2)).transform)).position))));
					vector = Vector3.zero;
					switch (cameraNameInfo.baseCamInfo.lookAtHanging.type)
					{
					case HangingType.FixedPoint:
						num = 54;
						continue;
					case HangingType.TargetGroup:
						num = 30;
						continue;
					case HangingType.ActorBaseHanging:
						num = 32;
						continue;
					}
					goto IL_1747;
				}
				case 32:
					num = ((cameraPerformConfig.lookAtPerform == (HangingPerformType)(1)) ? 29 : 43);
					continue;
				case 49:
				{
					list2.Remove(((UnityEngine.Component)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Follow)).gameObject);
					Transform transform7 = ((CameraSwitchSystem)(this)).GeneratePositionOffsetsTransform((Transform)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Follow), (vector), (Quaternion.identity), (((byte)(0))) != 0, (((byte)(1))) != 0);
					((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Follow = (Transform)(transform7);
					list3.Add(((UnityEngine.Component)(((Transform)(transform7)).parent)).gameObject);
					list2.Add(((UnityEngine.Component)(((Transform)(((Transform)(transform7)).parent)).parent)).gameObject);
					goto IL_191e;
				}
				case 17:
					obj24 = obj25;
					hangingInfoStringOffsetByName9 = hangingInfoStringOffsetByName10;
					obj26 = obj27;
					text2 = "成功";
					goto IL_19de;
				case 10:
					if (!(UnityEngine.Object)(cloneGameraGroupTransform) == (UnityEngine.Object)(null))
					{
						num = 16;
						continue;
					}
					goto IL_1739;
				case 25:
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(cinemachineTransposer), (((byte)(0))) != 0);
					goto IL_173b;
				case 14:
					obj24 = obj25;
					hangingInfoStringOffsetByName9 = hangingInfoStringOffsetByName10;
					obj26 = obj27;
					text2 = "失败";
					goto IL_19de;
				default:
					if (!(UnityEngine.Object)(oriCam) == (UnityEngine.Object)(null) && cameraPerformConfig != null)
					{
						num = 10;
						continue;
					}
					goto IL_1739;
				case 38:
					reference = ref reference2;
					num4 = ExprUtility.Add((cinemachineVirtualCamera.m_Lens.NearClipPlane), (-1114971619));
					goto IL_199c;
				case 48:
					((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt = (Transform)(null);
					((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Follow = (Transform)(null);
					cinemachineTransposer = ((CinemachineVirtualCamera)(cinemachineVirtualCamera)).GetCinemachineComponent<CinemachineTransposer>();
					cinemachineComposer = ((CinemachineVirtualCamera)(cinemachineVirtualCamera)).GetCinemachineComponent<CinemachineComposer>();
					if ((UnityEngine.Object)(cinemachineTransposer) != (UnityEngine.Object)(null))
					{
						num = 25;
						continue;
					}
					goto IL_173b;
				case 35:
					StoryDebug.LogError((string)(StoryFlowStringUtility.Concat((string)(obj23), (HangingInfoStringOffsetByName)(hangingInfoStringOffsetByName8), (string)(obj22), (string)(obj21), (string)(obj20), (HangingInfoStringOffsetByName)(hangingInfoStringOffsetByName7), (string)(obj19), (string)(obj18), (string)("）。请检查角色模型下是否存在对应的 StaticHangings 挂点节点。"))), (((byte)(1))) != 0);
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(gameObject), (((byte)(0))) != 0);
					return null;
				case 9:
					num = ((cameraPerformConfig.followPerform == (HangingPerformType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 12 : 49);
					continue;
				case 6:
					if ((UnityEngine.Object)(cinemachineComposer) != (UnityEngine.Object)(null))
					{
						num = 26;
						continue;
					}
					goto IL_0723;
				case 24:
					if ((UnityEngine.Object)(cinemachineVirtualCamera) != (UnityEngine.Object)(null))
					{
						num = 44;
						continue;
					}
					break;
				case 43:
				{
					list.Remove(((UnityEngine.Component)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt)).gameObject);
					Transform transform2 = ((CameraSwitchSystem)(this)).GeneratePositionOffsetsTransform((Transform)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt), (cameraPerformConfig.lookAtHangingOffset), (((Transform)(((GameObject)(gameObject2)).transform)).rotation), (((byte)(1))) != 0, (((byte)(0))) != 0);
					((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt = (Transform)(transform2);
					list3.Add(((UnityEngine.Component)(((Transform)(transform2)).parent)).gameObject);
					list.Add(((UnityEngine.Component)(((Transform)(((Transform)(transform2)).parent)).parent)).gameObject);
					vector = (((Transform)(transform2)).position) - (((Transform)(((Transform)(transform2)).parent)).position);
					goto IL_1747;
				}
				case 13:
				{
					Transform transform = ((CameraSwitchSystem)(this)).GeneratePositionOffsetsTransform((Transform)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Follow), (vector), (Quaternion.identity), (((byte)(0))) != 0, (((byte)(1))) != 0);
					((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Follow = (Transform)(transform);
					list3.Add(((UnityEngine.Component)(((Transform)(((Transform)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Follow)).parent)).parent)).gameObject);
					goto IL_191e;
				}
				case 34:
					switch (cameraNameInfo.baseCamInfo.followHanging.type)
					{
					case HangingType.FixedPoint:
						num = 19;
						continue;
					case HangingType.TargetGroup:
						num = 1;
						continue;
					case HangingType.ActorBaseHanging:
						num = 9;
						continue;
					}
					goto IL_191e;
				case 30:
					targets2 = ((UnityEngine.Component)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt)).GetComponent<CinemachineTargetGroup>().m_Targets;
					if (cameraPerformConfig.lookAtPerform == (HangingPerformType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 15;
						continue;
					}
					goto IL_1894;
				case 33:
					((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt = (Transform)(hangingWithRelevantObjects2.hangings);
					((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Follow = (Transform)(hangingWithRelevantObjects.hangings);
					list = hangingWithRelevantObjects2.relevantObjects;
					list2 = hangingWithRelevantObjects.relevantObjects;
					goto IL_0101;
				case 5:
				{
					CloneCameraState result = new CloneCameraState
					{
						cloneCamera = gameObject,
						hangingGarbage = new List<GameObject>(),
						relevantObject = new List<GameObject>(),
						cameraPerformConfig = null,
						parentCamera = parentCamera,
						hasChild = ((byte)(0) != 0),
						justBorn = ((byte)(1) != 0),
						readyToDestory = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0),
						isAbsTransformCam = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
					};
					((CameraController)(cameraController)).Init((CameraNameInfo)(cameraNameInfo));
					((CameraController)(cameraController)).Refresh();
					return result;
				}
				case 21:
					obj = obj2;
					hangingInfoStringOffsetByName = hangingInfoStringOffsetByName2;
					obj3 = obj4;
					obj5 = obj6;
					obj7 = obj8;
					hangingInfoStringOffsetByName3 = hangingInfoStringOffsetByName4;
					obj9 = obj10;
					text = "失败";
					goto IL_1a26;
				case 44:
					cinemachineVirtualCamera.m_StandbyUpdate = (CinemachineVirtualCameraBase.StandbyUpdateMode)ExprUtility.Xor((-2097817526), (-2097817525));
					cameraController.FOVOffset = cameraPerformConfig.cameraControllerData.FOVOffset;
					cameraController.screenRotateOffset = cameraPerformConfig.cameraControllerData.screenRotateOffset;
					cameraController.screenHorizontalOffset = cameraPerformConfig.cameraControllerData.screenHorizontalOffset;
					cameraController.screenVerticalOffset = cameraPerformConfig.cameraControllerData.screenVerticalOffset;
					cameraController.circleAngleOffset = cameraPerformConfig.cameraControllerData.circleAngleOffset;
					cameraController.pitchOffset = cameraPerformConfig.cameraControllerData.pitchOffset;
					cameraController.distanceOffset = cameraPerformConfig.cameraControllerData.distanceOffset;
					cameraController.blendHint = cameraPerformConfig.cameraControllerData.blendHint;
					cameraController.camShakeType = cameraPerformConfig.cameraControllerData.camShakeType;
					cameraController.camShakeAmpli = cameraPerformConfig.cameraControllerData.camShakeAmpli;
					cameraController.camShakeFreq = cameraPerformConfig.cameraControllerData.camShakeFreq;
					cameraController.customLookAtTarget = cameraPerformConfig.cameraControllerData.customLookAtTarget;
					cameraController.customLookATargetDistance = cameraPerformConfig.cameraControllerData.customLookATargetDistance;
					cameraController.cameraPositionOffset = cameraPerformConfig.cameraControllerData.cameraPositionOffset;
					cameraNameInfo = StoryFlowCameraTools.AnalysisCameraInfoFromName((string)(((UnityEngine.Object)(oriCam)).name));
					num = (StoryFlowCameraTools.IsNoFollowOrLookAtCam((CameraNameInfo)(cameraNameInfo)) ? 48 : 36);
					continue;
				case 3:
				{
					object obj12 = obj13;
					HangingInfoStringOffsetByName hangingInfoStringOffsetByName5 = hangingInfoStringOffsetByName6;
					object obj14 = obj15;
					object obj16 = obj17;
					HangingInfoStringOffsetByName followHanging = cameraNameInfo.baseCamInfo.followHanging;
					if (hangingWithRelevantObjects != null)
					{
						obj10 = "（解析";
						hangingInfoStringOffsetByName4 = followHanging;
						obj8 = "），followHanging=";
						obj6 = obj16;
						obj4 = obj14;
						hangingInfoStringOffsetByName2 = hangingInfoStringOffsetByName5;
						obj2 = obj12;
						num = 53;
					}
					else
					{
						obj10 = "（解析";
						hangingInfoStringOffsetByName4 = followHanging;
						obj8 = "），followHanging=";
						obj6 = obj16;
						obj4 = obj14;
						hangingInfoStringOffsetByName2 = hangingInfoStringOffsetByName5;
						obj2 = obj12;
						num = 21;
					}
					continue;
				}
				case 1:
					targets = ((UnityEngine.Component)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Follow)).GetComponent<CinemachineTargetGroup>().m_Targets;
					if (cameraPerformConfig.followPerform == (HangingPerformType)(1))
					{
						num = 50;
						continue;
					}
					goto IL_05ee;
				case 18:
					obj11 = ((GameObject)(logicCameraGroupInfo.groupGameObject)).transform;
					goto IL_19ac;
				case 53:
					{
						obj = obj2;
						hangingInfoStringOffsetByName = hangingInfoStringOffsetByName2;
						obj3 = obj4;
						obj5 = obj6;
						obj7 = obj8;
						hangingInfoStringOffsetByName3 = hangingInfoStringOffsetByName4;
						obj9 = obj10;
						text = "成功";
						goto IL_1a26;
					}
					IL_191e:
					num = 11;
					continue;
					IL_05ee:
					num = 13;
					continue;
					IL_1a26:
					obj18 = text;
					obj19 = obj9;
					hangingInfoStringOffsetByName7 = hangingInfoStringOffsetByName3;
					obj20 = obj7;
					obj21 = obj5;
					obj22 = obj3;
					hangingInfoStringOffsetByName8 = hangingInfoStringOffsetByName;
					obj23 = obj;
					num = 35;
					continue;
					IL_1894:
					num = 4;
					continue;
					IL_0101:
					num = 45;
					continue;
					IL_1970:
					transform4 = transform3;
					gameObject5 = gameObject3;
					num = 27;
					continue;
					IL_0238:
					num = 47;
					continue;
					IL_173b:
					num = 6;
					continue;
					IL_19de:
					obj17 = text2;
					obj15 = obj26;
					hangingInfoStringOffsetByName6 = hangingInfoStringOffsetByName9;
					obj13 = obj24;
					num = 3;
					continue;
					IL_199c:
					farClipPlane2 = num4;
					reference3 = ref reference;
					num = 42;
					continue;
					IL_1747:
					num = 34;
					continue;
					IL_0ad3:
					num = 20;
					continue;
					IL_0723:
					num = 5;
					continue;
					IL_19ac:
					obj28 = obj11;
					num = 37;
					continue;
					IL_1739:
					return null;
					IL_0e89:
					num = 2;
					continue;
				}
				break;
			}
			return null;
		}

		private CloneCameraState AbsTransformCameraGenerate(Vector3 animCamPosition, Quaternion animCamRotate, float animCamFOV, GameObject parentCamera, Transform cloneGameraGroupTransform, float nearClipPlane, float farClipPlane)
		{
			int num = 3;
			GameObject gameObject = default;
			CinemachineVirtualCamera cinemachineVirtualCamera = default;
			CinemachineTransposer cinemachineTransposer = default;
			CinemachineComposer cinemachineComposer = default;
			ref LensSettings reference2 = default;
			ref LensSettings reference3 = default;
			float farClipPlane2 = default;
			while (true)
			{
				ref LensSettings reference;
				float num2;
				switch (num)
				{
				default:
				{
					gameObject = new GameObject("AbsTransformCam");
					cinemachineVirtualCamera = ((GameObject)(gameObject)).AddComponent<CinemachineVirtualCamera>();
					cinemachineTransposer = ((CinemachineVirtualCamera)(cinemachineVirtualCamera)).GetCinemachineComponent<CinemachineTransposer>();
					cinemachineComposer = ((CinemachineVirtualCamera)(cinemachineVirtualCamera)).GetCinemachineComponent<CinemachineComposer>();
					cinemachineVirtualCamera.m_Lens.NearClipPlane = CameraSwitchSystem.ClampNearClipPlane((nearClipPlane));
					ref LensSettings lens = ref cinemachineVirtualCamera.m_Lens;
					if (!(farClipPlane > cinemachineVirtualCamera.m_Lens.NearClipPlane))
					{
						reference2 = ref lens;
						num = 4;
					}
					else
					{
						reference2 = ref lens;
						num = 1;
					}
					break;
				}
				case 2:
					if ((UnityEngine.Object)(cinemachineComposer) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_0116;
				case 7:
					reference3.FarClipPlane = farClipPlane2;
					if ((UnityEngine.Object)(cinemachineTransposer) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0093;
				case 5:
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(cinemachineTransposer), (((byte)(0))) != 0);
					goto IL_0093;
				case 4:
					reference = ref reference2;
					num2 = cinemachineVirtualCamera.m_Lens.NearClipPlane + -1114971619;
					goto IL_0162;
				case 1:
					reference = ref reference2;
					num2 = farClipPlane;
					goto IL_0162;
				case 6:
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(cinemachineComposer), (((byte)(0))) != 0);
					goto IL_0116;
				case 0:
					{
						((Transform)(((GameObject)(gameObject)).transform)).parent = (Transform)(cloneGameraGroupTransform);
						((Transform)(((GameObject)(gameObject)).transform)).position = (animCamPosition);
						((Transform)(((GameObject)(gameObject)).transform)).rotation = (animCamRotate);
						((Transform)(((GameObject)(gameObject)).transform)).localScale = (Vector3.one);
						cinemachineVirtualCamera.m_Lens.FieldOfView = animCamFOV;
						return new CloneCameraState
						{
							cloneCamera = gameObject,
							hangingGarbage = new List<GameObject>(),
							relevantObject = new List<GameObject>(),
							cameraPerformConfig = null,
							parentCamera = parentCamera,
							hasChild = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0),
							justBorn = ((byte)(1) != 0),
							readyToDestory = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0),
							isAbsTransformCam = ((byte)(1) != 0)
						};
					}
					IL_0162:
					farClipPlane2 = num2;
					reference3 = ref reference;
					num = 7;
					break;
					IL_0116:
					num = 0;
					break;
					IL_0093:
					num = 2;
					break;
				}
			}
		}

		private CloneCameraState AnimatedCameraGenerate(SimplePerformConfigMeta animCameraConfig, Transform cloneGameraGroupTransform, float nearClipPlane, float farClipPlane)
		{
			int num = 6;
			CameraController cameraController2 = default;
			CinemachineComposer cinemachineComposer = default;
			CameraController cameraController4 = default;
			ref LensSettings reference = default;
			CinemachineVirtualCamera cinemachineVirtualCamera = default;
			CameraController cameraController8 = default;
			CinemachineTransposer cinemachineTransposer = default;
			CameraController cameraController6 = default;
			ref LensSettings reference3 = default;
			float farClipPlane2 = default;
			GameObject gameObject = default;
			while (true)
			{
				CameraController cameraController9;
				CameraController cameraController5;
				ref LensSettings reference2;
				float num2;
				CameraController cameraController7;
				switch (num)
				{
				case 7:
					cameraController9 = cameraController2;
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(cinemachineComposer), (((byte)(0))) != 0);
					goto IL_0216;
				case 4:
					cameraController5 = cameraController4;
					reference2 = ref reference;
					num2 = ExprUtility.Add((cinemachineVirtualCamera.m_Lens.NearClipPlane), (-1114971619));
					goto IL_01da;
				case 2:
					cameraController9 = cameraController8;
					if ((UnityEngine.Object)(cinemachineComposer) != (UnityEngine.Object)(null))
					{
						cameraController2 = cameraController9;
						num = 7;
						break;
					}
					goto IL_0216;
				case 5:
					cameraController5 = cameraController4;
					reference2 = ref reference;
					num2 = farClipPlane;
					goto IL_01da;
				case 0:
					cameraController7 = cameraController8;
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(cinemachineTransposer), (((byte)(0))) != 0);
					goto IL_01fa;
				case 3:
					cameraController7 = cameraController6;
					reference3.FarClipPlane = farClipPlane2;
					((Transform)(((GameObject)(gameObject)).transform)).parent = (Transform)(cloneGameraGroupTransform);
					((Transform)(((GameObject)(gameObject)).transform)).localPosition = (Vector3.zero);
					((Transform)(((GameObject)(gameObject)).transform)).localRotation = (Quaternion.identity);
					((Transform)(((GameObject)(gameObject)).transform)).localScale = (Vector3.one);
					cinemachineTransposer = ((CinemachineVirtualCamera)(cinemachineVirtualCamera)).GetCinemachineComponent<CinemachineTransposer>();
					cinemachineComposer = ((CinemachineVirtualCamera)(cinemachineVirtualCamera)).GetCinemachineComponent<CinemachineComposer>();
					if ((UnityEngine.Object)(cinemachineTransposer) != (UnityEngine.Object)(null))
					{
						cameraController8 = cameraController7;
						num = 0;
						break;
					}
					goto IL_01fa;
				default:
				{
					gameObject = new GameObject("AnimatedCam");
					cinemachineVirtualCamera = ((GameObject)(gameObject)).AddComponent<CinemachineVirtualCamera>();
					CameraController cameraController3 = ((GameObject)(gameObject)).AddComponent<CameraController>();
					cinemachineVirtualCamera.m_Lens.NearClipPlane = CameraSwitchSystem.ClampNearClipPlane((nearClipPlane));
					ref LensSettings lens = ref cinemachineVirtualCamera.m_Lens;
					if (!(farClipPlane > cinemachineVirtualCamera.m_Lens.NearClipPlane))
					{
						reference = ref lens;
						cameraController4 = cameraController3;
						num = 4;
					}
					else
					{
						reference = ref lens;
						cameraController4 = cameraController3;
						num = 5;
					}
					break;
				}
				case 1:
					{
						CameraController cameraController = cameraController2;
						cameraController.animBaseCam = (byte)(1) != 0;
						cameraController.animCameraConfig = animCameraConfig;
						((CameraController)(cameraController)).Init();
						((CameraController)(cameraController)).Refresh();
						return new CloneCameraState
						{
							cloneCamera = gameObject,
							hangingGarbage = new List<GameObject>(),
							relevantObject = new List<GameObject>(),
							cameraPerformConfig = null,
							parentCamera = null,
							hasChild = ((byte)(0) != 0),
							justBorn = ((byte)(1) != 0),
							readyToDestory = ((byte)(0) != 0),
							isAbsTransformCam = ((byte)(0) != 0)
						};
					}
					IL_01da:
					farClipPlane2 = num2;
					reference3 = ref reference2;
					cameraController6 = cameraController5;
					num = 3;
					break;
					IL_01fa:
					cameraController8 = cameraController7;
					num = 2;
					break;
					IL_0216:
					cameraController2 = cameraController9;
					num = 1;
					break;
				}
			}
		}

		private Transform GeneratePositionOffsetsTransform(Transform ori, Vector3 positionOffset, Quaternion aimCamRotate, bool isLocalOffset, bool isLocalRotate)
		{
			int num = 4;
			GameObject gameObject2 = default;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				default:
					gameObject2 = new GameObject(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(ori)).name), (string)("<RotatePipe>")));
					((Transform)(((GameObject)(gameObject2)).transform)).parent = (Transform)(ori);
					((Transform)(((GameObject)(gameObject2)).transform)).localPosition = (new Vector3(1913848805, 1913848805, 1913848805));
					num = (isLocalRotate ? 6 : 2);
					break;
				case 6:
					((Transform)(((GameObject)(gameObject2)).transform)).localRotation = (aimCamRotate);
					goto IL_003a;
				case 2:
					((Transform)(((GameObject)(gameObject2)).transform)).rotation = (aimCamRotate);
					goto IL_003a;
				case 1:
					((Transform)(((GameObject)(gameObject)).transform)).localPosition = (positionOffset);
					goto IL_016e;
				case 0:
					((Transform)(((GameObject)(gameObject2)).transform)).localScale = (Vector3.one);
					gameObject = new GameObject(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(ori)).name), (string)("<PositionOffset>")));
					((Transform)(((GameObject)(gameObject)).transform)).parent = (Transform)(((GameObject)(gameObject2)).transform);
					num = (isLocalOffset ? 1 : 3);
					break;
				case 3:
				{
					((Transform)(((GameObject)(gameObject)).transform)).localPosition = (Vector3.zero);
					Transform transform = ((GameObject)(gameObject)).transform;
					((Transform)(transform)).position = ((((Transform)(transform)).position) + (positionOffset));
					goto IL_016e;
				}
				case 5:
					{
						((Transform)(((GameObject)(gameObject)).transform)).localRotation = (Quaternion.identity);
						((Transform)(((GameObject)(gameObject)).transform)).localScale = (Vector3.one);
						return ((GameObject)(gameObject)).transform;
					}
					IL_003a:
					num = 0;
					break;
					IL_016e:
					num = 5;
					break;
				}
			}
		}

		private unsafe bool CheckCameraIsSimilar(CloneCameraState cam1State, CloneCameraState cam2State)
		{
			int num;
			if (cam1State != null && cam2State != null)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_03ab;
			IL_000c:
			Transform transform2 = default;
			Transform transform3 = default;
			float num2 = default;
			float num4 = default;
			Transform transform = default;
			Transform transform4 = default;
			CinemachineVirtualCamera cinemachineVirtualCamera2 = default;
			CinemachineVirtualCamera cinemachineVirtualCamera = default;
			while (true)
			{
				switch (num)
				{
				case 9:
				{
					float num3 = Vector3.Distance((((Transform)(transform2)).position), (((Transform)(transform3)).position));
					Quaternion quaternion = ((Transform)(transform2)).rotation;
					Vector3 vector = ((Quaternion*)((nint)(&quaternion)))->eulerAngles;
					quaternion = ((Transform)(transform3)).rotation;
					num2 = Vector3.Distance((vector), (((Quaternion*)((nint)(&quaternion)))->eulerAngles));
					num4 = Vector3.Distance((((Transform)(transform)).position), (((Transform)(transform4)).position));
					StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("followDist: "), (num3))), (((byte)(0))) != 0);
					StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("followRotateDist: "), (num2))), (((byte)(0))) != 0);
					StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("lookAtDist: "), (num4))), (((byte)(0))) != 0);
					if (num3 <= similarCamPositionDistanceMax)
					{
						num = 21;
						continue;
					}
					break;
				}
				case 23:
					return (byte)(1) != 0;
				case 22:
					if (cam1State.cameraPerformConfig.cameraControllerData.circleAngleOffset == cam2State.cameraPerformConfig.cameraControllerData.circleAngleOffset)
					{
						num = 24;
						continue;
					}
					break;
				case 10:
					if (cam1State.cameraPerformConfig.cameraControllerData.screenVerticalOffset == cam2State.cameraPerformConfig.cameraControllerData.screenVerticalOffset)
					{
						num = 22;
						continue;
					}
					break;
				case 7:
					if (cam1State.cameraPerformConfig.cameraControllerData.screenHorizontalOffset == cam2State.cameraPerformConfig.cameraControllerData.screenHorizontalOffset)
					{
						num = 10;
						continue;
					}
					break;
				case 26:
					if ((cam1State.cameraPerformConfig.lookAtHangingOffset) == (cam2State.cameraPerformConfig.lookAtHangingOffset))
					{
						num = 17;
						continue;
					}
					break;
				case 17:
					if (cam1State.cameraPerformConfig.lookAtPerform == cam2State.cameraPerformConfig.lookAtPerform)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					if (cam1State.cameraPerformConfig.followPerform == cam2State.cameraPerformConfig.followPerform)
					{
						num = 8;
						continue;
					}
					break;
				case 11:
					if (cam1State.cameraPerformConfig != null)
					{
						num = 28;
						continue;
					}
					break;
				case 24:
					if (cam1State.cameraPerformConfig.cameraControllerData.pitchOffset == cam2State.cameraPerformConfig.cameraControllerData.pitchOffset)
					{
						num = 6;
						continue;
					}
					break;
				case 2:
					transform2 = ((CinemachineVirtualCameraBase)(cinemachineVirtualCamera2)).Follow;
					transform3 = ((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Follow;
					transform = ((CinemachineVirtualCameraBase)(cinemachineVirtualCamera2)).LookAt;
					transform4 = ((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt;
					if ((UnityEngine.Object)(transform2) != (UnityEngine.Object)(null))
					{
						num = 18;
						continue;
					}
					break;
				default:
					if ((UnityEngine.Object)(cam1State.cloneCamera) != (UnityEngine.Object)(null))
					{
						num = 13;
						continue;
					}
					break;
				case 19:
					if (num2 <= similarCamRotationDistanceMax)
					{
						num = 23;
						continue;
					}
					break;
				case 28:
					if (cam2State.cameraPerformConfig != null)
					{
						num = 25;
						continue;
					}
					break;
				case 0:
					if ((UnityEngine.Object)(transform4) != (UnityEngine.Object)(null))
					{
						num = 9;
						continue;
					}
					break;
				case 21:
					if (num4 <= similarCamPositionDistanceMax)
					{
						num = 19;
						continue;
					}
					break;
				case 8:
					StoryDebug.Log((string)("base param sim"), (((byte)(0))) != 0);
					cinemachineVirtualCamera2 = ((GameObject)(cam1State.cloneCamera)).GetComponent<CinemachineVirtualCamera>();
					cinemachineVirtualCamera = ((GameObject)(cam2State.cloneCamera)).GetComponent<CinemachineVirtualCamera>();
					if ((UnityEngine.Object)(cinemachineVirtualCamera2) != (UnityEngine.Object)(null))
					{
						num = 12;
						continue;
					}
					break;
				case 18:
					if ((UnityEngine.Object)(transform3) != (UnityEngine.Object)(null))
					{
						num = 14;
						continue;
					}
					break;
				case 13:
					if ((UnityEngine.Object)(cam2State.cloneCamera) != (UnityEngine.Object)(null))
					{
						num = 11;
						continue;
					}
					break;
				case 15:
					if ((cam1State.cameraPerformConfig.cameraControllerData.cameraPositionOffset) == (cam2State.cameraPerformConfig.cameraControllerData.cameraPositionOffset))
					{
						num = 20;
						continue;
					}
					break;
				case 5:
					if (cam1State.cameraPerformConfig.cameraControllerData.screenRotateOffset == cam2State.cameraPerformConfig.cameraControllerData.screenRotateOffset)
					{
						num = 7;
						continue;
					}
					break;
				case 6:
					if (cam1State.cameraPerformConfig.cameraControllerData.distanceOffset == cam2State.cameraPerformConfig.cameraControllerData.distanceOffset)
					{
						num = 15;
						continue;
					}
					break;
				case 20:
					if ((cam1State.cameraPerformConfig.followHangingOffset) == (cam2State.cameraPerformConfig.followHangingOffset))
					{
						num = 26;
						continue;
					}
					break;
				case 14:
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					break;
				case 25:
					if (StoryFlowCameraTools.GetOriCamNameFromClone((string)(((UnityEngine.Object)(cam1State.cloneCamera)).name)) == StoryFlowCameraTools.GetOriCamNameFromClone((string)(((UnityEngine.Object)(cam2State.cloneCamera)).name)))
					{
						num = 27;
						continue;
					}
					break;
				case 27:
					if (cam1State.targetTag == cam2State.targetTag)
					{
						num = 16;
						continue;
					}
					break;
				case 16:
					if (cam1State.cameraPerformConfig.cameraControllerData.FOVOffset == cam2State.cameraPerformConfig.cameraControllerData.FOVOffset)
					{
						num = 5;
						continue;
					}
					break;
				case 12:
					if ((UnityEngine.Object)(cinemachineVirtualCamera) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				break;
			}
			goto IL_03ab;
			IL_03ab:
			num = 1;
			goto IL_000c;
		}

		private void CleanCloneCameras()
		{
			int num = 5;
			List<CloneCameraState> list2 = default;
			CinemachineBrain cinemachineBrain = default;
			Predicate<CloneCameraState> match = default;
			CloneCameraState current = default;
			CinemachineVirtualCameraBase cinemachineVirtualCameraBase = default;
			CloneCameraState current2 = default;
			while (true)
			{
				List<CloneCameraState> list3;
				Predicate<CloneCameraState> predicate;
				switch (num)
				{
				default:
					if (!((CameraSwitchSystem)(this)).CheckStationTemplateState())
					{
						return;
					}
					num = 3;
					break;
				case 3:
					if (MonoSingleton<StorySceneManager>.instance.cloneCameraBuffer.Count <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 0;
					break;
				case 2:
					list3 = list2;
					predicate = (<>c.<>9__28_0 = (CloneCameraState x) => (UnityEngine.Object)(x.cloneCamera) == (UnityEngine.Object)(null));
					goto IL_010a;
				case 0:
					cinemachineBrain = ((StorySceneManager)(MonoSingleton<StorySceneManager>.instance)).GetCinemachineBrain();
					if (!(UnityEngine.Object)(cinemachineBrain) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 1:
				{
					List<CloneCameraState> list = new List<CloneCameraState>();
					list3 = MonoSingleton<StorySceneManager>.instance.cloneCameraBuffer;
					predicate = <>c.<>9__28_0;
					if (predicate == null)
					{
						match = predicate;
						list2 = list3;
						num = 2;
						break;
					}
					goto IL_010a;
				}
				case 4:
					{
						List<CloneCameraState> list = list2.FindAll(match);
						((CameraSwitchSystem)(this)).CleanUpGarbage((List<CloneCameraState>)(list));
						List<CloneCameraState>.Enumerator enumerator = MonoSingleton<StorySceneManager>.instance.cloneCameraBuffer.GetEnumerator();
						try
						{
							while (true)
							{
								IL_03aa:
								num = 1;
								while (true)
								{
									IL_0395:
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0395;
										}
										num = 7;
										while (true)
										{
											switch (num)
											{
											case 3:
												break;
											case 2:
												current.readyToDestory = (byte)(0) != 0;
												goto IL_01a2;
											case 0:
												goto IL_01c7;
											case 1:
												goto end_IL_0151;
											case 8:
												goto IL_0208;
											case 5:
												goto IL_0221;
											case 6:
												if (((CinemachineVirtualCameraBase)(cinemachineVirtualCameraBase)).Priority == _camHighestPriority)
												{
													num = 2;
													continue;
												}
												goto IL_01a2;
											default:
												goto IL_026b;
											case 4:
												goto IL_02bc;
												IL_01a2:
												num = 0;
												continue;
											}
											if ((UnityEngine.Object)(current.parentCamera) == (UnityEngine.Object)(null))
											{
												num = 6;
												continue;
											}
											goto IL_03c1;
											IL_02bc:
											List<CloneCameraState>.Enumerator enumerator2 = MonoSingleton<StorySceneManager>.instance.cloneCameraBuffer.GetEnumerator();
											try
											{
												while (true)
												{
													IL_0355:
													num = 0;
													while (true)
													{
														switch (num)
														{
														case 2:
															if ((UnityEngine.Object)(current2.parentCamera) == (UnityEngine.Object)(current.cloneCamera))
															{
																num = 1;
																continue;
															}
															break;
														case 1:
															list.Add(current2);
															break;
														default:
															current2 = enumerator2.Current;
															if (!current2.hasChild)
															{
																num = 2;
																continue;
															}
															break;
														case 0:
															if (enumerator2.MoveNext())
															{
																num = 3;
																continue;
															}
															goto end_IL_02db;
														}
														goto IL_0355;
														continue;
														end_IL_02db:
														break;
													}
													break;
												}
											}
											finally
											{
												switch (0)
												{
												default:
													((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
													break;
												}
											}
											goto IL_03c1;
											IL_026b:
											current = enumerator.Current;
											cinemachineVirtualCameraBase = ((GameObject)(current.cloneCamera)).GetComponent<CinemachineVirtualCameraBase>();
											if (!((CinemachineBrain)(cinemachineBrain)).IsLive((ICinemachineCamera)(cinemachineVirtualCameraBase), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))
											{
												num = 8;
												continue;
											}
											goto IL_03c1;
											IL_01c7:
											num = ((!current.readyToDestory) ? 1 : 5);
											continue;
											IL_0221:
											list.Add(current);
											if (current.hasChild)
											{
												num = 4;
												continue;
											}
											goto IL_03c1;
											IL_03c1:
											num = 2;
											goto IL_0395;
											IL_0208:
											if (!current.justBorn)
											{
												num = 3;
												continue;
											}
											goto IL_03c1;
											continue;
											end_IL_0151:
											break;
										}
										current.readyToDestory = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
										break;
									default:
										if (current.justBorn)
										{
											num = 0;
											continue;
										}
										break;
									case 0:
										current.justBorn = (byte)(0) != 0;
										break;
									}
									goto IL_03aa;
									continue;
									end_IL_0395:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						switch (0)
						{
						}
						((CameraSwitchSystem)(this)).CleanUpGarbage((List<CloneCameraState>)(list));
						return;
					}
					IL_010a:
					match = predicate;
					list2 = list3;
					num = 4;
					break;
				}
			}
		}

		private void CleanUpGarbage(List<CloneCameraState> garbage)
		{
			switch (0)
			{
			}
			List<CloneCameraState>.Enumerator enumerator = garbage.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0049:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (!enumerator.MoveNext())
							{
								goto end_IL_002d;
							}
							num = 0;
							continue;
						}
						CloneCameraState current = enumerator.Current;
						MonoSingleton<StorySceneManager>.instance.cloneCameraBuffer.Remove(current);
						goto IL_0049;
						continue;
						end_IL_002d:
						break;
					}
					break;
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			switch (0)
			{
			}
			enumerator = garbage.GetEnumerator();
			try
			{
				CloneCameraState current2 = default;
				while (true)
				{
					switch (0)
					{
					default:
					{
						if (!enumerator.MoveNext())
						{
							break;
						}
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (current2.hangingGarbage != null)
								{
									num = 3;
									continue;
								}
								break;
							default:
								current2 = enumerator.Current;
								if ((UnityEngine.Object)(current2.cloneCamera) != (UnityEngine.Object)(null))
								{
									num = 1;
									continue;
								}
								goto IL_0157;
							case 1:
								StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(current2.cloneCamera), (((byte)(0))) != 0);
								goto IL_0157;
							case 3:
								{
									List<GameObject>.Enumerator enumerator2 = current2.hangingGarbage.GetEnumerator();
									try
									{
										while (true)
										{
											IL_019f:
											num = 1;
											while (true)
											{
												switch (num)
												{
												case 1:
													if (enumerator2.MoveNext())
													{
														num = 0;
														continue;
													}
													goto end_IL_0178;
												}
												StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(enumerator2.Current), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
												goto IL_019f;
												continue;
												end_IL_0178:
												break;
											}
											break;
										}
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									break;
								}
								IL_0157:
								num = 2;
								continue;
							}
							break;
						}
						continue;
					}
					}
					break;
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			switch (0)
			{
			}
			garbage.Clear();
		}

		private void SetCamHighestPriority(CinemachineVirtualCameraBase vCam, CinemachineBrain brain, int? storyId = null)
		{
					goto __obf_state_47_default;
			__obf_state_47_default:
				if (!(UnityEngine.Object)(vCam) == (UnityEngine.Object)(null))
				{
					goto __obf_state_47_2;
				}
				return;
			__obf_state_47_2:
				if (!(UnityEngine.Object)(brain) == (UnityEngine.Object)(null))
				{
					goto __obf_state_47_0;
				}
				return;
			__obf_state_47_0:
				((CameraSwitchSystem)(this)).ResetCameraShake((CinemachineVirtualCameraBase)(vCam));
				((CameraSwitchSystem)(this)).ResetCloneCameraPriority();
				((CinemachineVirtualCameraBase)(vCam)).Priority = (_camHighestPriority);
				lastCameraStoryId = storyId;
				StoryFlowAnimCore.FlushPendingEvaluations();
				((CinemachineBrain)(brain)).ManualUpdate();
				return;


		}

		private void ResetCameraShake(CinemachineVirtualCameraBase vCam)
		{
			int num = 7;
			CinemachineVirtualCamera cinemachineVirtualCamera = default;
			int num3 = default;
			CinemachineBasicMultiChannelPerlin cinemachineBasicMultiChannelPerlin2 = default;
			int num4 = default;
			CinemachineBasicMultiChannelPerlin cinemachineBasicMultiChannelPerlin = default;
			while (true)
			{
				int num2;
				int num5;
				switch (num)
				{
				default:
					cinemachineVirtualCamera = vCam as CinemachineVirtualCamera;
					if ((object)cinemachineVirtualCamera == null)
					{
						return;
					}
					num = 5;
					break;
				case 5:
					num = ((!(UnityEngine.Object)(camShakeType) != (UnityEngine.Object)(null)) ? 0 : 9);
					break;
				case 8:
					num2 = num3;
					cinemachineBasicMultiChannelPerlin2 = ((CinemachineVirtualCamera)(cinemachineVirtualCamera)).AddCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
					goto IL_0205;
				case 2:
					CameraSwitchSystem.WriteNoiseInitialized((CinemachineBasicMultiChannelPerlin)(cinemachineBasicMultiChannelPerlin2), (((byte)(1))) != 0);
					return;
				case 3:
					num5 = num4;
					cinemachineBasicMultiChannelPerlin2.m_NoiseProfile = camShakeType;
					cinemachineBasicMultiChannelPerlin2.m_PivotOffset = new Vector3(1913848805, 1913848805, 1913848805);
					cinemachineBasicMultiChannelPerlin2.m_AmplitudeGain = camShakeAmpli;
					cinemachineBasicMultiChannelPerlin2.m_FrequencyGain = camShakeFreq;
					goto IL_0221;
				case 6:
					num5 = num3;
					if ((UnityEngine.Object)(cinemachineBasicMultiChannelPerlin2) != (UnityEngine.Object)(null))
					{
						num4 = num5;
						num = 3;
						break;
					}
					goto IL_0221;
				case 4:
					cinemachineBasicMultiChannelPerlin = ((CameraSwitchSystem)(this)).FindLiveSourceNoise((CinemachineVirtualCamera)(cinemachineVirtualCamera));
					if ((UnityEngine.Object)(cinemachineBasicMultiChannelPerlin) != (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					return;
				case 1:
					if (num4 != 0)
					{
						num = 4;
						break;
					}
					return;
				case 9:
					cinemachineBasicMultiChannelPerlin2 = ((CinemachineVirtualCamera)(cinemachineVirtualCamera)).GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
					num2 = ((UnityEngine.Object)(cinemachineBasicMultiChannelPerlin2) == (UnityEngine.Object)(null) ? 1 : 0);
					if (num2 != 0)
					{
						num3 = num2;
						num = 8;
						break;
					}
					goto IL_0205;
				case 10:
				{
					Vector3 vector = CameraSwitchSystem.ReadNoiseOffsets((CinemachineBasicMultiChannelPerlin)(cinemachineBasicMultiChannelPerlin));
					CameraSwitchSystem.WriteNoiseTime((CinemachineBasicMultiChannelPerlin)(cinemachineBasicMultiChannelPerlin2), (CameraSwitchSystem.ReadNoiseTime((CinemachineBasicMultiChannelPerlin)(cinemachineBasicMultiChannelPerlin))));
					CameraSwitchSystem.WriteNoiseOffsets((CinemachineBasicMultiChannelPerlin)(cinemachineBasicMultiChannelPerlin2), (vector));
					if ((vector) != (Vector3.zero))
					{
						num = 2;
						break;
					}
					return;
				}
				case 0:
					{
						StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(((CinemachineVirtualCamera)(cinemachineVirtualCamera)).GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>()), (((byte)(0))) != 0);
						return;
					}
					IL_0205:
					num3 = num2;
					num = 6;
					break;
					IL_0221:
					num4 = num5;
					num = 1;
					break;
				}
			}
		}

		private CinemachineBasicMultiChannelPerlin FindLiveSourceNoise(CinemachineVirtualCamera excludeVc)
		{
			CinemachineVirtualCamera cinemachineVirtualCamera = default;
			CinemachineBrain cinemachineBrain = default;
					goto __obf_state_48_default;
			__obf_state_48_0:
				if (!(UnityEngine.Object)(cinemachineVirtualCamera) == (UnityEngine.Object)(excludeVc))
				{
					goto __obf_state_48_9;
				}
				goto IL_00ee;
			__obf_state_48_1:
				cinemachineVirtualCamera = ((CinemachineBrain)(cinemachineBrain)).ActiveVirtualCamera as CinemachineVirtualCamera;
				goto IL_00a9;
			__obf_state_48_3:
				cinemachineVirtualCamera = ((CinemachineBrain)(cinemachineBrain)).ActiveBlend.CamB as CinemachineVirtualCamera;
				if (!(UnityEngine.Object)(cinemachineVirtualCamera) == (UnityEngine.Object)(null))
				{
					goto __obf_state_48_2;
				}
				goto IL_0155;
			__obf_state_48_7:
				if (!(UnityEngine.Object)(cinemachineVirtualCamera) == (UnityEngine.Object)(null))
				{
					goto __obf_state_48_0;
				}
				goto IL_00ee;
			__obf_state_48_10:
				if (((CinemachineBrain)(cinemachineBrain)).ActiveBlend != null)
				{
					goto __obf_state_48_3;
				}
				goto IL_011f;
			__obf_state_48_2:
				if (!(UnityEngine.Object)(cinemachineVirtualCamera) == (UnityEngine.Object)(excludeVc))
				{
					goto IL_00a9;
				}
				goto IL_0155;
			__obf_state_48_default:
				if (MonoSingleton<StorySceneManager>.HasInstance())
				{
					goto __obf_state_48_8;
				}
				return null;
			__obf_state_48_8:
				cinemachineBrain = ((StorySceneManager)(MonoSingleton<StorySceneManager>.instance)).GetCinemachineBrain();
				if (!(UnityEngine.Object)(cinemachineBrain) == (UnityEngine.Object)(null))
				{
					goto __obf_state_48_4;
				}
				return null;
			__obf_state_48_5:
				cinemachineVirtualCamera = ((CinemachineBrain)(cinemachineBrain)).ActiveBlend.CamA as CinemachineVirtualCamera;
				goto IL_00a9;
			__obf_state_48_4:
				cinemachineVirtualCamera = null;
				if (((CinemachineBrain)(cinemachineBrain)).IsBlending)
				{
					goto __obf_state_48_10;
				}
				goto IL_011f;
			__obf_state_48_9:
				{
					return ((CinemachineVirtualCamera)(cinemachineVirtualCamera)).GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
				}
			IL_00ee:
				return null;
			IL_0155:
				goto __obf_state_48_5;
			IL_00a9:
				goto __obf_state_48_7;
			IL_011f:
				goto __obf_state_48_1;


		}

		private static void InitPerlinReflection()
		{
			if (s_PerlinReflectionInited)
			{
				return;
			}
			int num = 5;
			Type typeFromHandle = default;
			FieldInfo fieldInfo3 = default;
			FieldInfo fieldInfo2 = default;
			FieldInfo fieldInfo = default;
			while (true)
			{
				FieldInfo field3;
				FieldInfo field;
				FieldInfo field2;
				switch (num)
				{
				case 3:
					field3 = typeFromHandle.GetField("m_NoiseTime", (BindingFlags)36);
					goto IL_00f0;
				default:
					s_PerlinReflectionInited = (byte)(1) != 0;
					typeFromHandle = typeof(CinemachineBasicMultiChannelPerlin);
					field3 = typeFromHandle.GetField("mNoiseTime", (BindingFlags)36);
					if ((object)field3 == null)
					{
						fieldInfo3 = field3;
						num = 3;
						break;
					}
					goto IL_00f0;
				case 1:
					s_NoiseTimeField = fieldInfo3;
					field = typeFromHandle.GetField("mNoiseOffsets", (BindingFlags)36);
					if ((object)field == null)
					{
						fieldInfo2 = field;
						num = 0;
						break;
					}
					goto IL_0108;
				case 6:
					field2 = typeFromHandle.GetField("m_Initialized", (BindingFlags)36);
					goto IL_0121;
				case 4:
					s_NoiseOffsetsField = fieldInfo2;
					field2 = typeFromHandle.GetField("mInitialized", (BindingFlags)36);
					if ((object)field2 == null)
					{
						fieldInfo = field2;
						num = 6;
						break;
					}
					goto IL_0121;
				case 0:
					field = typeFromHandle.GetField("m_NoiseOffsets", (BindingFlags)36);
					goto IL_0108;
				case 2:
					{
						s_NoiseInitializedField = fieldInfo;
						return;
					}
					IL_00f0:
					fieldInfo3 = field3;
					num = 1;
					break;
					IL_0121:
					fieldInfo = field2;
					num = 2;
					break;
					IL_0108:
					fieldInfo2 = field;
					num = 4;
					break;
				}
			}
		}

		private static void WriteNoiseInitialized(CinemachineBasicMultiChannelPerlin noise, bool initialized)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (s_NoiseInitializedField == null)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					s_NoiseInitializedField.SetValue(noise, initialized);
					return;
				}
				CameraSwitchSystem.InitPerlinReflection();
				if ((UnityEngine.Object)(noise) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 2;
			}
		}

		private static float ReadNoiseTime(CinemachineBasicMultiChannelPerlin noise)
		{
			object value = default;
					goto __obf_state_49_default;
			__obf_state_49_default:
				CameraSwitchSystem.InitPerlinReflection();
				if (!(UnityEngine.Object)(noise) == (UnityEngine.Object)(null))
				{
					goto __obf_state_49_3;
				}
				goto IL_0065;
			__obf_state_49_3:
				if (!(s_NoiseTimeField == null))
				{
					goto __obf_state_49_1;
				}
				goto IL_0065;
			__obf_state_49_0:
				return (float)value;
			__obf_state_49_1:
				{
					value = s_NoiseTimeField.GetValue(noise);
					if (!(value is float))
					{
						return 1913848805;
					}
					goto __obf_state_49_0;
				}
			IL_0065:
				return 1913848805;


		}

		private static void WriteNoiseTime(CinemachineBasicMultiChannelPerlin noise, float t)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (s_NoiseTimeField == null)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					s_NoiseTimeField.SetValue(noise, t);
					return;
				}
				CameraSwitchSystem.InitPerlinReflection();
				if ((UnityEngine.Object)(noise) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 2;
			}
		}

		private static Vector3 ReadNoiseOffsets(CinemachineBasicMultiChannelPerlin noise)
		{
			int num = 3;
			object value = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return Vector3.zero;
				case 1:
					value = s_NoiseOffsetsField.GetValue(noise);
					num = ((value is Vector3) ? 0 : 5);
					continue;
				case 5:
					return Vector3.zero;
				case 2:
					if (!(s_NoiseOffsetsField == null))
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					return (Vector3)value;
				default:
					CameraSwitchSystem.InitPerlinReflection();
					if (!(UnityEngine.Object)(noise) == (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					break;
				}
				num = 4;
			}
		}

		private static void WriteNoiseOffsets(CinemachineBasicMultiChannelPerlin noise, Vector3 v)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (s_NoiseOffsetsField == null)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					s_NoiseOffsetsField.SetValue(noise, v);
					return;
				}
				CameraSwitchSystem.InitPerlinReflection();
				if (!(UnityEngine.Object)(noise) == (UnityEngine.Object)(null))
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		private void ResetCloneCameraPriority()
		{
			int num = 2;
			CloneCameraState current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((CameraSwitchSystem)(this)).CheckStationTemplateState())
					{
						return;
					}
					num = 0;
					break;
				case 0:
					if (MonoSingleton<StorySceneManager>.instance.cloneCameraBuffer != null)
					{
						num = 1;
						break;
					}
					return;
				case 1:
				{
					List<CloneCameraState>.Enumerator enumerator = MonoSingleton<StorySceneManager>.instance.cloneCameraBuffer.GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 4;
										continue;
									}
									break;
								case 3:
									if ((UnityEngine.Object)(current.parentCamera) == (UnityEngine.Object)(null))
									{
										num = 0;
										continue;
									}
									break;
								case 4:
									if ((UnityEngine.Object)(current.cloneCamera) != (UnityEngine.Object)(null))
									{
										num = 3;
										continue;
									}
									break;
								case 0:
									((CinemachineVirtualCameraBase)(((GameObject)(current.cloneCamera)).GetComponent<CinemachineVirtualCameraBase>())).Priority = (0);
									break;
								}
								break;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
		}

		private bool CheckStationTemplateState()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				default:
					num = (MonoSingleton<StorySceneManager>.HasInstance() ? 3 : 2);
					break;
				case 0:
					return (byte)(0) != 0;
				case 4:
					num = ((UnityEngine.Object)(((StorySceneManager)(MonoSingleton<StorySceneManager>.instance)).GetCinemachineBrain()) == (UnityEngine.Object)(null) ? 0 : 6);
					break;
				case 1:
					return (byte)(0) != 0;
				case 3:
					num = ((MonoSingleton<StorySceneManager>.instance.cloneCameraBuffer != null) ? 4 : 1);
					break;
				case 6:
					return (byte)(1) != 0;
				}
			}
		}
	}
}
