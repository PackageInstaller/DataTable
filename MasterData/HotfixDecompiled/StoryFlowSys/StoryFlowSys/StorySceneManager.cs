namespace StoryFlowSys
{
	[Serializable]
	[ExecuteAlways]
	public class StorySceneManager : MonoSingleton<StorySceneManager>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Predicate<LogicCameraGroupInfo> <>9__60_0;

			public static Func<LogicCameraGroupInfo, string> <>9__89_0;

			public static Func<LogicCameraGroupInfo, string> <>9__91_0;

			public static Func<LogicCameraGroupInfo, string> <>9__142_0;

			internal bool <BuildCameraGroupTable>b__60_0(LogicCameraGroupInfo x)
			{
				return x.templateID == -1;
			}

			internal string <SignUpRelevantCameraGroup>b__89_0(LogicCameraGroupInfo x)
			{
				return x.targetSlotsTag;
			}

			internal string <RegisterActor>b__91_0(LogicCameraGroupInfo x)
			{
				return x.targetSlotsTag;
			}

			internal string <GetTargetSlotsList>b__142_0(LogicCameraGroupInfo x)
			{
				return x.targetSlotsTag;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass105_0
		{
			public string targetHangingName;

			internal bool <GetOrCreateHangingOnBoneRoot>b__0(Transform x)
			{
				return ((UnityEngine.Object)(x)).name == targetHangingName;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass43_0
		{
			public GameObject cam;

			internal bool <ReleaseCameraBrainAbnormalState>b__0(CloneCameraState x)
			{
				return (object)x.cloneCamera == cam;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass60_0
		{
			public List<int> subset;

			internal bool <BuildCameraGroupTable>b__2(DerivativeCameraGroupInfo x)
			{
				return x.slotNum == subset.Count;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass60_1
		{
			public string tag;

			internal bool <BuildCameraGroupTable>b__1(LogicCameraGroupInfo x)
			{
				return x.targetSlotsTag == tag;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass60_2
		{
			public LogicCameraGroupInfo item;

			internal bool <BuildCameraGroupTable>b__3(LogicCameraGroupInfo x)
			{
				return x.targetSlotsTag == item.targetSlotsTag;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass62_0
		{
			public string baseTag;

			public int templateID;

			internal bool <MergeCameraGroupTable>b__0(LogicCameraGroupInfo x)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return x.templateID == templateID;
					case 1:
						return (byte)(0) != 0;
					}
					num = ((!(x.targetSlotsTag == baseTag)) ? 1 : 2);
				}
			}

			internal bool <MergeCameraGroupTable>b__1(LogicCameraGroupInfo x)
			{
				return x.targetSlotsTag == baseTag;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass69_0
		{
			public string targetTag;

			public string camName;

			internal bool <TransCameraIDAndTargetTagToCameraRefParam>b__0(LogicCameraGroupInfo x)
			{
				return x.targetSlotsTag == targetTag;
			}

			internal bool <TransCameraIDAndTargetTagToCameraRefParam>b__2(string n)
			{
				return n == camName;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass69_1
		{
			public CameraNameInfo cni;

			internal bool <TransCameraIDAndTargetTagToCameraRefParam>b__1(string n)
			{
				return StoryFlowCameraTools.GetCameraLensID((string)(n)) == cni.derivativeCamInfo.baseCamLensID;
			}
		}

		public Camera mainCamera;

		public CinemachineBrain brain;

		public CameraSwitchSystem cameraSwitchSystem;

		public bool useOutsetUniteCam = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public StationTemplateInfo stationTemplate = new StationTemplateInfo();

		public List<ActorSlotInfo> actorSlots = new List<ActorSlotInfo>();

		public static Action<int, int, GameObject, GameObject> ActorBoundToStationSlot;

		public static Action<int, int, GameObject> ActorUnbindingFromStationSlot;

		public List<LogicCameraGroupInfo> logicCameraGroups = new List<LogicCameraGroupInfo>();

		public List<CloneCameraState> cloneCameraBuffer = new List<CloneCameraState>();

		public List<PostprocessTemplateInfo> postprocessTemplates = new List<PostprocessTemplateInfo>();

		public List<CatchInitPoseState> catchInitPoseStateBuffer = new List<CatchInitPoseState>();

		private int historyStationTemplateID = -1;

		private StationTemplateType historyStationTemplateType = (StationTemplateType)(21);

		private Vector3 historyStationTemplatePosition = Vector3.zero;

		private Quaternion historyStationTemplateRotation = Quaternion.identity;

		private Vector3 prevCutsceneEndCamPosition = Vector3.zero;

		private Quaternion prevCutsceneEndCamRotation = Quaternion.identity;

		private float prevCutsceneEndCamFOV = 479382049;

		private float prevCutsceneEndCamNearClipPlane = 755033775;

		private float prevCutsceneEndCamFarClipPlane = 474423589;

		[CompilerGenerated]
		private static Action<PostprocessTemplateInfo> m_PostprocessTemplateChanged;

		private List<NamingConventionTypes> groupList = new List<NamingConventionTypes>(4)
		{
			(NamingConventionTypes)2,
			(NamingConventionTypes)3,
			(NamingConventionTypes)ExprUtility.Add((2018297415), (-2018297411)),
			(NamingConventionTypes)8
		};

		private static LookAtSettingScrpitableObject s_defaultLookAtSetting;

		public List<GameObject> historysHolder { get; set; } = new List<GameObject>();

		public bool readyTransCameraAToC { get; set; }

		public bool canFreezeAllCharacterAnimTrans { get; set; }

		public static event Action<PostprocessTemplateInfo> PostprocessTemplateChanged
		{
			[CompilerGenerated]
			add
			{
				Action<PostprocessTemplateInfo> action = StorySceneManager.m_PostprocessTemplateChanged;
				while (true)
				{
					switch (0)
					{
					}
					Action<PostprocessTemplateInfo> action2 = action;
					Action<PostprocessTemplateInfo> value2 = (Action<PostprocessTemplateInfo>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref StorySceneManager.m_PostprocessTemplateChanged, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				Action<PostprocessTemplateInfo> action = StorySceneManager.m_PostprocessTemplateChanged;
				while (true)
				{
					switch (0)
					{
					}
					Action<PostprocessTemplateInfo> action2 = action;
					Action<PostprocessTemplateInfo> value2 = (Action<PostprocessTemplateInfo>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref StorySceneManager.m_PostprocessTemplateChanged, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
		}

		private static void NotifyActorUnbindingFromStationSlot(int stationTemplateID, int slotIndex, GameObject actor)
		{
			int num = 2;
			Delegate[] invocationList = default;
			Action<int, int, GameObject> actorUnbindingFromStationSlot = default;
			int num2 = default;
			Exception ex6 = default;
			object obj6 = default;
			int num8 = default;
			int num10 = default;
			object obj8 = default;
			Type type = default;
			Exception ex8 = default;
			object obj13 = default;
			int num14 = default;
			int num13 = default;
			object obj12 = default;
			Exception ex4 = default;
			object obj4 = default;
			int num6 = default;
			int num5 = default;
			Exception ex3 = default;
			object obj = default;
			int num3 = default;
			int num4 = default;
			object obj2 = default;
			object obj3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					invocationList = actorUnbindingFromStationSlot.GetInvocationList();
					num2 = 0;
					goto IL_0239;
				default:
					actorUnbindingFromStationSlot = ActorUnbindingFromStationSlot;
					if (actorUnbindingFromStationSlot == null)
					{
						return;
					}
					num = 0;
					break;
				case 1:
					{
						Action<int, int, GameObject> action = (Action<int, int, GameObject>)invocationList[num2];
						try
						{
							switch (0)
							{
							default:
								action(stationTemplateID, slotIndex, actor);
								break;
							}
						}
						catch (Exception ex)
						{
							num = 5;
							while (true)
							{
								Exception ex5;
								object obj5;
								int num7;
								int num9;
								object obj7;
								object obj9;
								Exception ex7;
								object obj10;
								int num11;
								int num12;
								object obj11;
								switch (num)
								{
								case 0:
									ex5 = ex6;
									obj5 = obj6;
									num7 = num8;
									num9 = num10;
									obj7 = obj8;
									obj9 = type.FullName;
									goto IL_01b3;
								case 1:
								{
									Exception ex9 = ex8;
									object obj14 = obj13;
									int num15 = num14;
									int num16 = num13;
									object obj15 = obj12;
									Type declaringType = action.Method.DeclaringType;
									if ((object)declaringType == null)
									{
										type = declaringType;
										obj8 = obj15;
										num10 = num16;
										num8 = num15;
										obj6 = obj14;
										ex6 = ex9;
										num = 3;
									}
									else
									{
										type = declaringType;
										obj8 = obj15;
										num10 = num16;
										num8 = num15;
										obj6 = obj14;
										ex6 = ex9;
										num = 0;
									}
									continue;
								}
								case 2:
									ex7 = ex4;
									obj10 = obj4;
									num11 = num6;
									num12 = num5;
									obj11 = null;
									goto IL_016d;
								case 3:
									ex5 = ex6;
									obj5 = obj6;
									num7 = num8;
									num9 = num10;
									obj7 = obj8;
									obj9 = null;
									goto IL_01b3;
								case 4:
									ex7 = ex4;
									obj10 = obj4;
									num11 = num6;
									num12 = num5;
									obj11 = ((UnityEngine.Object)(actor)).name;
									goto IL_016d;
								default:
									if ((object)actor == null)
									{
										num5 = slotIndex;
										num6 = stationTemplateID;
										obj4 = "ActorUnbindingFromStationSlot 执行失败：StationTemplateID={0}, SlotIndex={1}, Actor={2}, Handler={3}.{4}";
										ex4 = ex;
										num = 2;
									}
									else
									{
										num5 = slotIndex;
										num6 = stationTemplateID;
										obj4 = "ActorUnbindingFromStationSlot 执行失败：StationTemplateID={0}, SlotIndex={1}, Actor={2}, Handler={3}.{4}";
										ex4 = ex;
										num = 4;
									}
									continue;
								case 6:
									{
										Exception ex2 = ex3;
										StoryDebug.LogError((string)(StoryFlowStringUtility.Format((string)(obj), (num3), (num4), (string)(obj2), (string)(obj3), (string)(action.Method.Name))), (((byte)(1))) != 0);
										StoryDebug.LogException((Exception)(ex2));
										break;
									}
									IL_01b3:
									obj3 = obj9;
									obj2 = obj7;
									num4 = num9;
									num3 = num7;
									obj = obj5;
									ex3 = ex5;
									num = 6;
									continue;
									IL_016d:
									obj12 = obj11;
									num13 = num12;
									num14 = num11;
									obj13 = obj10;
									ex8 = ex7;
									num = 1;
									continue;
								}
								break;
							}
						}
						num = 1;
						goto IL_0214;
					}
					IL_0214:
					switch (num)
					{
					case 0:
						break;
					default:
						goto IL_0242;
					}
					if (num2 < invocationList.Length)
					{
						num = 1;
						break;
					}
					return;
					IL_0242:
					num2 += 1;
					goto IL_0239;
					IL_0239:
					num = 0;
					goto IL_0214;
				}
			}
		}

		protected override void Init()
		{
					goto __obf_state_98_default;
			__obf_state_98_2:
				cameraSwitchSystem = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).GetComponent<CameraSwitchSystem>();
				if ((UnityEngine.Object)(cameraSwitchSystem) == (UnityEngine.Object)(null))
				{
					goto __obf_state_98_0;
				}
				goto IL_00c6;
			__obf_state_98_default:
				((MonoSingleton<StorySceneManager>)(this)).Init();
				StoryDebug.Log((string)("StationTemplateManager Generated"), (((byte)(1))) != 0);
				if ((UnityEngine.Object)(cameraSwitchSystem) == (UnityEngine.Object)(null))
				{
					goto __obf_state_98_2;
				}
				goto IL_00c6;
			__obf_state_98_0:
				cameraSwitchSystem = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<CameraSwitchSystem>();
				goto IL_00c6;
			__obf_state_98_3:
				{
					((StorySceneManager)(this)).CompleteClearErrorState();
					return;
				}
			IL_00c6:
				goto __obf_state_98_3;


		}

		protected override void Uninit()
		{
					goto __obf_state_99_default;
			__obf_state_99_0:
				((StorySceneManager)(this)).DestroyCameraBrain();
				goto IL_001a;
			__obf_state_99_default:
				((MonoSingleton<StorySceneManager>)(this)).Uninit();
				((StorySceneManager)(this)).DestroyHistorysHolder();
				if (!useOutsetUniteCam)
				{
					goto __obf_state_99_0;
				}
				goto IL_001a;
			__obf_state_99_1:
				{
					((StorySceneManager)(this)).CompletelyClear();
					return;
				}
			IL_001a:
				goto __obf_state_99_1;


		}

		private void Start()
		{
		}

		private void Update()
		{
			int num = 1;
			CatchInitPoseState current = default;
			while (true)
			{
				switch (num)
				{
				default:
					((StorySceneManager)(this)).CleanUpHistory();
					if (catchInitPoseStateBuffer != null)
					{
						num = 0;
						break;
					}
					return;
				case 0:
					if (catchInitPoseStateBuffer.Count > 0)
					{
						num = 2;
						break;
					}
					return;
				case 2:
				{
					List<CatchInitPoseState> list = new List<CatchInitPoseState>();
					List<CatchInitPoseState>.Enumerator enumerator = catchInitPoseStateBuffer.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00ce:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 2:
									num = ((current.life <= 0) ? 0 : 3);
									continue;
								case 3:
									current.life -= ExprUtility.Xor((-2097817526), (-2097817525));
									break;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 4;
										continue;
									}
									goto end_IL_008a;
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 2;
										continue;
									}
									break;
								case 0:
									((StorySceneManager)(this)).CatchInitPoseFromPerBuild((current.slotIndex), ((current.loadHistroyInitPose ? ((byte)1) : ((byte)0))) != 0);
									((StorySceneManager)(this)).ReleaseInitPose((current.slotIndex));
									list.Add(current);
									break;
								}
								goto IL_00ce;
								continue;
								end_IL_008a:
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
					enumerator = list.GetEnumerator();
					try
					{
						while (true)
						{
							IL_01e8:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_01b7;
								}
								CatchInitPoseState current2 = enumerator.Current;
								catchInitPoseStateBuffer.Remove(current2);
								goto IL_01e8;
								continue;
								end_IL_01b7:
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
					list.Clear();
					return;
				}
				}
			}
		}

		private void FixedUpdate()
		{
		}

		private void LateUpdate()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!useOutsetUniteCam)
					{
						break;
					}
					return;
				case 1:
					((StorySceneManager)(this)).SyncCameraState((((byte)(0))) != 0);
					return;
				}
				num = 1;
			}
		}

		private void InitCameraBrain()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 7:
					brain = ((GameObject)(((UnityEngine.Component)(mainCamera)).gameObject)).AddComponent<CinemachineBrain>();
					goto IL_015b;
				case 3:
					if (!(UnityEngine.Object)(mainCamera) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				default:
					StoryFlowAnimCore.FlushPendingEvaluations();
					num = (useOutsetUniteCam ? 3 : 5);
					break;
				case 4:
					((StorySceneManager)(this)).DestroyCameraBrain();
					goto IL_00c6;
				case 2:
				{
					GameObject gameObject = new GameObject();
					((UnityEngine.Object)(gameObject)).name = (string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(10)]);
					((Transform)(((GameObject)(gameObject)).transform)).parent = (Transform)(null);
					brain = ((GameObject)(gameObject)).AddComponent<CinemachineBrain>();
					brain.m_UpdateMethod = (CinemachineBrain.UpdateMethod)(1);
					brain.m_BlendUpdateMethod = (CinemachineBrain.BrainUpdateMethod)(1);
					((CinemachineBrain)(brain)).ManualUpdate();
					return;
				}
				case 0:
					brain = ((UnityEngine.Component)(mainCamera)).GetComponent<CinemachineBrain>();
					if ((UnityEngine.Object)(brain) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_015b;
				case 5:
					if ((UnityEngine.Object)(brain) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_00c6;
				case 6:
					{
						brain.m_UpdateMethod = (CinemachineBrain.UpdateMethod)(1);
						brain.m_BlendUpdateMethod = (CinemachineBrain.BrainUpdateMethod)(1);
						((CinemachineBrain)(brain)).ManualUpdate();
						return;
					}
					IL_00c6:
					num = 2;
					break;
					IL_015b:
					num = 6;
					break;
				}
			}
		}

		private void DestroyCameraBrain()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(brain) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(((UnityEngine.Component)(brain)).gameObject), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				num = 1;
			}
		}

		private void InitMainCamParam()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(mainCamera) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((GameObject)(((UnityEngine.Component)(mainCamera)).gameObject)).SetActive((((byte)(1))) != 0);
					((StorySceneManager)(this)).InitCameraBrain();
					((StorySceneManager)(this)).SyncCameraState((((byte)(1))) != 0);
					return;
				}
				num = 1;
			}
		}

		private void ReleaseCameraBrainAbnormalState()
		{
			<>c__DisplayClass43_0 obj = default;
			ICinemachineCamera cinemachineCamera = default;
					goto __obf_state_100_default;
			__obf_state_100_1:
				if (((IEnumerable<CloneCameraState>)(((IEnumerable<CloneCameraState>)(cloneCameraBuffer)).Where((Func<CloneCameraState, bool>)(new Func<CloneCameraState, bool>(obj.<ReleaseCameraBrainAbnormalState>b__0))))).Count() == 0)
				{
					goto __obf_state_100_2;
				}
				return;
			__obf_state_100_0:
				cinemachineCamera = ((CinemachineBrain)(brain)).ActiveVirtualCamera;
				if (cinemachineCamera == null)
				{
					return;
				}
				goto __obf_state_100_4;
			__obf_state_100_4:
				obj.cam = ((ICinemachineCamera)(cinemachineCamera)).VirtualCameraGameObject;
				StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("ReleaseCameraBrainAbnormalState "), (string)(((UnityEngine.Object)(obj.cam)).name))), (((byte)(1))) != 0);
				if (cloneCameraBuffer != null)
				{
					goto __obf_state_100_1;
				}
				return;
			__obf_state_100_2:
				((StorySceneManager)(this)).ClearUnrelevantVirtualCameras();
				((StorySceneManager)(this)).InitCameraBrain();
				return;
			__obf_state_100_default:
				obj = new <>c__DisplayClass43_0();
				StoryDebug.Log((string)("ReleaseCameraBrainAbnormalState"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				if ((UnityEngine.Object)(brain) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_100_0;


		}

		private void ClearUnrelevantVirtualCameras()
		{
			CinemachineVirtualCameraBase[] array = default;
			int num2 = default;
					goto __obf_state_101_default;
			__obf_state_101_1:
				((GameObject)(((UnityEngine.Component)(array[num2])).gameObject)).SetActive((((byte)(0))) != 0);
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_005e;
			__obf_state_101_0:
				if (num2 >= array.Length)
				{
					return;
				}
				goto __obf_state_101_1;
			__obf_state_101_default:
				{
					array = UnityEngine.Object.FindObjectsOfType<CinemachineVirtualCameraBase>();
					num2 = 0;
					goto IL_005e;
				}
			IL_005e:
				goto __obf_state_101_0;


		}

		private void DestroyHistorysHolder()
		{
			int num2 = default;
					goto __obf_state_102_default;
			__obf_state_102_0:
				if (((StorySceneManager)(this)).historysHolder.Count > 0)
				{
					goto __obf_state_102_2;
				}
				return;
			__obf_state_102_1:
				StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(((StorySceneManager)(this)).historysHolder[num2]), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00ca;
			__obf_state_102_default:
				if (((StorySceneManager)(this)).historysHolder != null)
				{
					goto __obf_state_102_0;
				}
				return;
			__obf_state_102_2:
				num2 = 0;
				goto IL_00ca;
			__obf_state_102_3:
				{
					if (num2 < ((StorySceneManager)(this)).historysHolder.Count)
					{
						goto __obf_state_102_1;
					}
					return;
				}
			IL_00ca:
				goto __obf_state_102_3;


		}

		private void CompleteClearErrorState()
		{
			int num = 4;
			GameObject gameObject = default;
			GameObject gameObject2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					gameObject = GameObject.Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)9]));
					goto IL_0042;
				case 1:
					gameObject2 = GameObject.Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(10)]));
					goto IL_006c;
				case 3:
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(gameObject2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					gameObject2 = GameObject.Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(10)]));
					goto IL_006c;
				case 2:
					if ((UnityEngine.Object)(gameObject2) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 5:
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(gameObject), (((byte)(0))) != 0);
					gameObject = GameObject.Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)9]));
					goto IL_0042;
				case 0:
					{
						num = ((!(UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null)) ? 1 : 5);
						break;
					}
					IL_006c:
					num = 2;
					break;
					IL_0042:
					num = 0;
					break;
				}
			}
		}

		public bool IsPostprocessTemplateRegistered(int templateID)
		{
			int num = 0;
			PostprocessTemplateInfo current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				default:
					num = ((postprocessTemplates != null) ? 1 : 2);
					break;
				case 1:
				{
					List<PostprocessTemplateInfo>.Enumerator enumerator = postprocessTemplates.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0074:
							num = 3;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (current.templateID == templateID)
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									if ((UnityEngine.Object)(current.templateInstance) != (UnityEngine.Object)(null))
									{
										num = 1;
										continue;
									}
									break;
								case 3:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_005c;
								case 1:
									return (byte)(1) != 0;
								}
								goto IL_0074;
								continue;
								end_IL_005c:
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
					return 0 switch
					{
						_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
					};
				}
				}
			}
		}

		public void ReusePostprocessTemplate(int templateID, object owner, bool normalize = true)
		{
			int num = 0;
			PostprocessTemplateInfo current = default;
			Action<PostprocessTemplateInfo> action = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (postprocessTemplates == null)
					{
						return;
					}
					break;
				case 1:
				{
					PostprocessTemplateInfo postprocessTemplateInfo = null;
					List<PostprocessTemplateInfo>.Enumerator enumerator = postprocessTemplates.GetEnumerator();
					try
					{
						while (true)
						{
							IL_007d:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 2:
									postprocessTemplateInfo = current;
									goto end_IL_0047;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_0047;
								}
								current = enumerator.Current;
								if (current.templateID == templateID)
								{
									num = 2;
									continue;
								}
								goto IL_007d;
								continue;
								end_IL_0047:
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
					if (postprocessTemplateInfo == null)
					{
						return;
					}
					num = 1;
					while (true)
					{
						switch (num)
						{
						case 3:
						{
							((PostprocessTemplateInfo)(postprocessTemplateInfo)).PruneDeadOwners();
							((PostprocessTemplateInfo)(postprocessTemplateInfo)).AddOwner((owner));
							((StorySceneManager)(this)).ActivatePostprocessTemplate((GameObject)(postprocessTemplateInfo.templateInstance), ((normalize ? ((byte)1) : ((byte)0))) != 0);
							Action<PostprocessTemplateInfo> postprocessTemplateChanged = StorySceneManager.m_PostprocessTemplateChanged;
							if (postprocessTemplateChanged == null)
							{
								action = postprocessTemplateChanged;
								num = 0;
							}
							else
							{
								action = postprocessTemplateChanged;
								num = 2;
							}
							break;
						}
						case 2:
							action(postprocessTemplateInfo);
							return;
						default:
							if ((UnityEngine.Object)(postprocessTemplateInfo.templateInstance) != (UnityEngine.Object)(null))
							{
								num = 3;
								break;
							}
							return;
						case 0:
							return;
						}
					}
				}
				}
				num = 1;
			}
		}

		public void RegisterPostprocessTemplate(int templateID, GameObject templateInstance, object owner, bool normalize = true, bool onlyOne = false)
		{
			int num = 3;
			PostprocessTemplateInfo current = default;
			Action<PostprocessTemplateInfo> action = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(templateInstance) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				case 0:
					if (postprocessTemplates == null)
					{
						num = 2;
						break;
					}
					goto IL_005e;
				case 2:
					postprocessTemplates = new List<PostprocessTemplateInfo>();
					goto IL_005e;
				case 1:
					{
						List<PostprocessTemplateInfo>.Enumerator enumerator = postprocessTemplates.GetEnumerator();
						try
						{
							while (true)
							{
								IL_009f:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_007a;
										}
										num = 1;
										continue;
									}
									((PostprocessTemplateInfo)(enumerator.Current)).PruneDeadOwners();
									goto IL_009f;
									continue;
									end_IL_007a:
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
						PostprocessTemplateInfo postprocessTemplateInfo;
						switch (0)
						{
						default:
							{
								postprocessTemplateInfo = null;
								enumerator = postprocessTemplates.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0130:
										num = 2;
										while (true)
										{
											switch (num)
											{
											case 2:
												if (!enumerator.MoveNext())
												{
													goto end_IL_0114;
												}
												num = 0;
												continue;
											case 1:
												postprocessTemplateInfo = current;
												goto end_IL_0114;
											}
											current = enumerator.Current;
											if (current.templateID == templateID)
											{
												num = 1;
												continue;
											}
											goto IL_0130;
											continue;
											end_IL_0114:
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
								if (onlyOne)
								{
									switch (0)
									{
									}
									enumerator = postprocessTemplates.GetEnumerator();
									try
									{
										while (true)
										{
											IL_01d7:
											num = 0;
											while (true)
											{
												switch (num)
												{
												case 0:
													if (enumerator.MoveNext())
													{
														num = 1;
														continue;
													}
													goto end_IL_01c7;
												}
												StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(enumerator.Current.templateInstance), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
												goto IL_01d7;
												continue;
												end_IL_01c7:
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
									num = 8;
									goto IL_0253;
								}
								goto IL_0326;
							}
							IL_0326:
							num = ((postprocessTemplateInfo != null) ? 2 : 7);
							goto IL_0253;
							IL_0253:
							while (true)
							{
								switch (num)
								{
								case 2:
									if ((UnityEngine.Object)(postprocessTemplateInfo.templateInstance) != (UnityEngine.Object)(null))
									{
										num = 0;
										continue;
									}
									goto IL_0301;
								case 3:
								{
									((PostprocessTemplateInfo)(postprocessTemplateInfo)).AddOwner((owner));
									((StorySceneManager)(this)).ActivatePostprocessTemplate((GameObject)(templateInstance), ((normalize ? ((byte)1) : ((byte)0))) != 0);
									Action<PostprocessTemplateInfo> postprocessTemplateChanged = StorySceneManager.m_PostprocessTemplateChanged;
									if (postprocessTemplateChanged == null)
									{
										action = postprocessTemplateChanged;
										num = 1;
									}
									else
									{
										action = postprocessTemplateChanged;
										num = 5;
									}
									continue;
								}
								case 0:
									if ((UnityEngine.Object)(postprocessTemplateInfo.templateInstance) != (UnityEngine.Object)(templateInstance))
									{
										num = 4;
										continue;
									}
									goto IL_0301;
								case 6:
									postprocessTemplateInfo.templateInstance = templateInstance;
									postprocessTemplateInfo.owners.Clear();
									goto IL_0379;
								case 1:
									return;
								case 7:
									postprocessTemplateInfo = new PostprocessTemplateInfo
									{
										templateID = templateID,
										templateInstance = templateInstance
									};
									postprocessTemplates.Add(postprocessTemplateInfo);
									goto IL_0379;
								case 4:
									StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(postprocessTemplateInfo.templateInstance), (((byte)(0))) != 0);
									goto IL_0301;
								case 5:
									{
										action(postprocessTemplateInfo);
										return;
									}
									IL_0379:
									num = 3;
									continue;
									IL_0301:
									num = 6;
									continue;
								}
								break;
							}
							postprocessTemplates.Clear();
							postprocessTemplateInfo = null;
							goto IL_0326;
						}
					}
					IL_005e:
					num = 1;
					break;
				}
			}
		}

		private void ActivatePostprocessTemplate(GameObject templateInstance, bool normalize = true)
		{
					goto __obf_state_103_default;
			__obf_state_103_0:
				((Transform)(((GameObject)(templateInstance)).transform)).position = (Vector3.zero);
				((Transform)(((GameObject)(templateInstance)).transform)).rotation = (Quaternion.identity);
				((Transform)(((GameObject)(templateInstance)).transform)).localScale = (Vector3.one);
				return;
			__obf_state_103_default:
				if (!(UnityEngine.Object)(templateInstance) == (UnityEngine.Object)(null))
				{
					goto __obf_state_103_3;
				}
				return;
			__obf_state_103_1:
				((GameObject)(templateInstance)).SetActive((((byte)(0))) != 0);
				((GameObject)(templateInstance)).SetActive((((byte)(1))) != 0);
				goto IL_008b;
			__obf_state_103_3:
				{
					((Transform)(((GameObject)(templateInstance)).transform)).SetParent((Transform)(((UnityEngine.Component)(this)).transform), (((byte)(0))) != 0);
					if (!StorySceneManager.IsPostprocessTemplateTopMost((GameObject)(templateInstance)))
					{
						goto __obf_state_103_1;
					}
					goto IL_008b;
				}
			IL_008b:
				if (normalize)
				{
					goto __obf_state_103_0;
				}
				return;


		}

		private static bool IsPostprocessTemplateTopMost(GameObject templateInstance)
		{
			int num = 8;
			Volume[] array2 = default;
			Transform transform = default;
			bool result = default;
			Volume[] array = default;
			int num2 = default;
			Volume volume2 = default;
			int num3 = default;
			int num4 = default;
			Volume volume = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 11:
				{
					Volume[] array3 = ((GameObject)(templateInstance)).GetComponentsInChildren<Volume>((((byte)(0))) != 0);
					array2 = ((VolumeManager)(VolumeManager.instance)).GetVolumes(((LayerMask)(-1)));
					transform = ((GameObject)(templateInstance)).transform;
					result = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					array = array3;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_004b;
				}
				case 9:
					volume2 = array2[num3];
					if (((Behaviour)(volume2)).isActiveAndEnabled)
					{
						num = 13;
						break;
					}
					goto IL_0060;
				case 0:
					return (byte)(0) != 0;
				case 12:
					num3 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0072;
				default:
					num = ((!((GameObject)(templateInstance)).activeInHierarchy) ? 3 : 11);
					break;
				case 1:
					num3 += 1;
					goto IL_0072;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					if (!((Transform)(((UnityEngine.Component)(volume2)).transform)).IsChildOf((Transform)(transform)))
					{
						num = 0;
						break;
					}
					goto IL_0060;
				case 4:
					volume = array[num2];
					if (((Behaviour)(volume)).enabled)
					{
						num = 10;
						break;
					}
					goto IL_0241;
				case 7:
					if (num3 < array2.Length)
					{
						num = 9;
						break;
					}
					goto IL_0241;
				case 10:
					result = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					num4 = Array.IndexOf(array2, volume);
					num = ((num4 < 0) ? 2 : 12);
					break;
				case 6:
					if (num2 < array.Length)
					{
						num = 4;
						break;
					}
					return result;
				case 5:
					{
						num2 += 1;
						goto IL_004b;
					}
					IL_004b:
					num = 6;
					break;
					IL_0072:
					num = 7;
					break;
					IL_0241:
					num = 5;
					break;
					IL_0060:
					num = 1;
					break;
				}
			}
		}

		public bool UnregisterPostprocessTemplate(int templateID, object owner, bool destroy = false)
		{
			int num = 2;
			PostprocessTemplateInfo current = default;
			Action<PostprocessTemplateInfo> action2 = default;
			Action<PostprocessTemplateInfo> action = default;
			while (true)
			{
				PostprocessTemplateInfo postprocessTemplateInfo;
				switch (num)
				{
				default:
					num = ((postprocessTemplates != null) ? 1 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				case 1:
					{
						postprocessTemplateInfo = null;
						List<PostprocessTemplateInfo>.Enumerator enumerator = postprocessTemplates.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0089:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 0:
										postprocessTemplateInfo = current;
										goto end_IL_005e;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_005e;
									}
									current = enumerator.Current;
									if (current.templateID == templateID)
									{
										num = 0;
										continue;
									}
									goto IL_0089;
									continue;
									end_IL_005e:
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
						if (postprocessTemplateInfo != null)
						{
							num = 1;
							goto IL_00e9;
						}
						goto IL_014d;
					}
					IL_014d:
					num = 11;
					goto IL_00e9;
					IL_00e9:
					while (true)
					{
						switch (num)
						{
						case 4:
							action2(postprocessTemplateInfo);
							goto case 14;
						case 5:
							((GameObject)(postprocessTemplateInfo.templateInstance)).SetActive((((byte)(0))) != 0);
							goto IL_019f;
						case 0:
							if ((UnityEngine.Object)(postprocessTemplateInfo.templateInstance) != (UnityEngine.Object)(null))
							{
								num = (destroy ? 8 : 5);
								continue;
							}
							goto IL_019f;
						case 3:
							postprocessTemplates.Remove(postprocessTemplateInfo);
							goto IL_029b;
						case 11:
							return (byte)(0) != 0;
						case 14:
							num = 9;
							continue;
						case 13:
							num = 10;
							continue;
						case 8:
							StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(postprocessTemplateInfo.templateInstance), (((byte)(0))) != 0);
							goto IL_019f;
						case 2:
						{
							Action<PostprocessTemplateInfo> postprocessTemplateChanged2 = StorySceneManager.m_PostprocessTemplateChanged;
							if (postprocessTemplateChanged2 == null)
							{
								action2 = postprocessTemplateChanged2;
								num = 14;
							}
							else
							{
								action2 = postprocessTemplateChanged2;
								num = 4;
							}
							continue;
						}
						case 10:
							return (byte)(0) != 0;
						case 7:
						{
							Action<PostprocessTemplateInfo> postprocessTemplateChanged = StorySceneManager.m_PostprocessTemplateChanged;
							if (postprocessTemplateChanged == null)
							{
								action = postprocessTemplateChanged;
								num = 13;
							}
							else
							{
								action = postprocessTemplateChanged;
								num = 6;
							}
							continue;
						}
						case 6:
							action(postprocessTemplateInfo);
							goto case 13;
						case 12:
							((PostprocessTemplateInfo)(postprocessTemplateInfo)).PruneDeadOwners();
							num = ((((PostprocessTemplateInfo)(postprocessTemplateInfo)).RemoveOwner((owner)) > ExprUtility.Multiply((-1691519837), (0))) ? 7 : 0);
							continue;
						case 9:
							{
								return (byte)(1) != 0;
							}
							IL_029b:
							num = 2;
							continue;
							IL_019f:
							if (destroy)
							{
								num = 3;
								continue;
							}
							goto IL_029b;
						}
						if (((PostprocessTemplateInfo)(postprocessTemplateInfo)).hasOwner((owner)))
						{
							num = 12;
							continue;
						}
						break;
					}
					goto IL_014d;
				}
			}
		}

		public void SignUpStationTemplate(GameObject templateObject, int templateID, StationTemplateType type, bool triggerCutsceneChange, SwitchStationTemplateMode switchMode = SwitchStationTemplateMode.FillEmptySlot)
		{
					goto __obf_state_104_default;
			__obf_state_104_default:
				if ((UnityEngine.Object)(templateObject) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_104_4;
			__obf_state_104_0:
				((StorySceneManager)(this)).GenerateNewStationTemplate((GameObject)(templateObject), (templateID), (StationTemplateType)((int)type));
				return;
			__obf_state_104_2:
				if (!(UnityEngine.Object)(stationTemplate.stationTemplate) == (UnityEngine.Object)(null))
				{
					goto IL_0096;
				}
				goto IL_00a1;
			__obf_state_104_1:
				if (((Transform)(((UnityEngine.Component)(this)).transform)).childCount == 0)
				{
					goto __obf_state_104_0;
				}
				goto IL_0096;
			__obf_state_104_4:
				if (stationTemplate != null)
				{
					goto __obf_state_104_2;
				}
				goto IL_00a1;
			__obf_state_104_5:
				{
					((StorySceneManager)(this)).SwitchStationTemplate((GameObject)(templateObject), (templateID), (StationTemplateType)((int)type), (SwitchStationTemplateMode)((int)switchMode), ((triggerCutsceneChange ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_00a1:
				goto __obf_state_104_1;
			IL_0096:
				goto __obf_state_104_5;


		}

		private void SwitchStationTemplate(GameObject newTemplateObject, int templateID, StationTemplateType type, SwitchStationTemplateMode switchMode, bool triggerCutsceneChange)
		{
			int num = 2;
			List<ActorSlotSignUpInfo> list = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					list.Add(((StorySceneManager)(this)).CleanUpActorInSlotSoft((num2), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0087;
				case 0:
					list = new List<ActorSlotSignUpInfo>();
					num2 = 0;
					goto IL_0087;
				case 1:
					num = ((num2 >= actorSlots.Count) ? 4 : 3);
					continue;
				case 4:
					{
						((StorySceneManager)(this)).CleanUpRuntimeDataRelevantToStationTemplate();
						((StorySceneManager)(this)).GenerateNewStationTemplate((GameObject)(newTemplateObject), (templateID), (StationTemplateType)((int)type));
						return;
					}
					IL_0087:
					num = 1;
					continue;
				}
				if ((UnityEngine.Object)(newTemplateObject) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 0;
			}
		}

		public unsafe ActorSlotSignUpInfo SwitchActor(int slotIndex, GameObject newActor, int characterID, AnimTransPlayableConfig animTransPlayableConfig, LookAtSettingScrpitableObject lookAtConfig, bool prepareTransA2C, bool triggerCutsceneChange, bool isShowSignBoard = false)
		{
			int num = 14;
			int num2 = default;
			GameObject slot = default;
			ActorSlotInfo actorSlotInfo = default;
			ActorSlotSignUpInfo result = default;
			Vector3 vector = default;
			Quaternion quaternion = default;
			MagClothHandler magClothHandler = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					num2 = ((StorySceneManager)(this)).GetActorIndexByGameObject((GameObject)(newActor));
					if (num2 >= 0)
					{
						num = 11;
						break;
					}
					goto IL_0299;
				case 8:
					num = ((UnityEngine.Object)(newActor) == (UnityEngine.Object)(null) ? 7 : 17);
					break;
				case 5:
					if (((Transform)(((GameObject)(newActor)).transform)).IsChildOf((Transform)(((GameObject)(slot)).transform)))
					{
						num = 12;
						break;
					}
					goto IL_0310;
				case 10:
					if (actorSlotInfo.characterID != characterID)
					{
						goto IL_00f7;
					}
					goto IL_0266;
				case 3:
					((StorySceneManager)(this)).CleanUpActorInSlotSoft((num2), (((byte)(1))) != 0, (((byte)(0))) != 0, (((byte)(0))) != 0);
					((StorySceneManager)(this)).CleanUpActorInSlotHard((num2));
					goto IL_0299;
				case 6:
					result = ((StorySceneManager)(this)).CleanUpActorInSlotSoft((slotIndex), (((byte)(1))) != 0, (((byte)(0))) != 0, (((byte)(0))) != 0);
					((StorySceneManager)(this)).CleanUpActorInSlotHard((slotIndex));
					goto IL_0266;
				case 13:
					StoryDebug.Log((string)("slotIndex Out Of Station Template slots Range"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return null;
				case 4:
					actorSlotInfo = actorSlots[slotIndex];
					result = null;
					if (!(UnityEngine.Object)(actorSlotInfo.actor) != (UnityEngine.Object)(newActor))
					{
						num = 10;
						break;
					}
					goto IL_00f7;
				case 0:
					if (slotIndex < actorSlots.Count)
					{
						num = 8;
						break;
					}
					goto IL_020f;
				case 2:
					((StorySceneManager)(this)).RegisterActor((slotIndex), (GameObject)(newActor), (characterID), (((byte)(0))) != 0, out *(Vector3*)((UIntPtr)(&vector)), out *(Quaternion*)((UIntPtr)(&quaternion)));
					if (Application.isPlaying)
					{
						num = 15;
						break;
					}
					goto IL_021b;
				case 9:
					slot = actorSlots[num2].slot;
					if ((UnityEngine.Object)(slot) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0310;
				case 15:
					if (((GameObject)(newActor)).TryGetComponent(out *(MagClothHandler*)((UIntPtr)(&magClothHandler))))
					{
						num = 16;
						break;
					}
					goto IL_021b;
				default:
					if (slotIndex >= 0)
					{
						num = 0;
						break;
					}
					goto IL_020f;
				case 12:
					((Transform)(((GameObject)(newActor)).transform)).SetParent((Transform)(((UnityEngine.Component)(this)).transform), (((byte)(1))) != 0);
					goto IL_0310;
				case 11:
					if (num2 != slotIndex)
					{
						num = 9;
						break;
					}
					goto IL_0299;
				case 7:
					return ((StorySceneManager)(this)).CleanUpActorInSlotSoft((slotIndex), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(1))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				case 16:
					((MagClothHandler)(magClothHandler)).NotifyStationTeleportIfMoved((vector), (quaternion));
					goto IL_021b;
				case 1:
					{
						((StorySceneManager)(this)).InitActorComponent((slotIndex), (AnimTransPlayableConfig)(animTransPlayableConfig), (LookAtSettingScrpitableObject)(lookAtConfig), (vector), (quaternion), ((triggerCutsceneChange ? ((byte)1) : ((byte)0))) != 0);
						catchInitPoseStateBuffer.Add(new CatchInitPoseState
						{
							slotIndex = slotIndex,
							loadHistroyInitPose = ((byte)(1) != 0),
							releaseInitPoseToSlot = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0),
							life = 0
						});
						return result;
					}
					IL_00f7:
					num = 6;
					break;
					IL_0266:
					num = 2;
					break;
					IL_021b:
					if (!isShowSignBoard)
					{
						num = 1;
						break;
					}
					return result;
					IL_0299:
					num = 4;
					break;
					IL_0310:
					num = 3;
					break;
					IL_020f:
					num = 13;
					break;
				}
			}
		}

		private List<LogicCameraGroupInfo> AnalysisRelevantCameraGroup(int slotIndex)
		{
			int num = 1;
			List<LogicCameraGroupInfo> list = default;
			LogicCameraGroupInfo current = default;
			while (true)
			{
				switch (num)
				{
				default:
					list = new List<LogicCameraGroupInfo>();
					if (logicCameraGroups == null)
					{
						return list;
					}
					break;
				case 0:
				{
					List<LogicCameraGroupInfo>.Enumerator enumerator = logicCameraGroups.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator.MoveNext())
									{
										num = 0;
										while (true)
										{
											switch (num)
											{
											case 2:
												if (current.targetSlotIndex.Count > 0)
												{
													num = 1;
													continue;
												}
												break;
											default:
												current = enumerator.Current;
												if (current.targetSlotIndex != null)
												{
													num = 2;
													continue;
												}
												break;
											case 1:
											{
												bool flag = (byte)(0) != 0;
												List<int>.Enumerator enumerator2 = current.targetSlotIndex.GetEnumerator();
												try
												{
													while (true)
													{
														IL_0111:
														num = 0;
														while (true)
														{
															switch (num)
															{
															case 0:
																if (!enumerator2.MoveNext())
																{
																	goto end_IL_00da;
																}
																num = 1;
																continue;
															case 2:
																flag = (byte)(1) != 0;
																break;
															default:
																if (enumerator2.Current == slotIndex)
																{
																	num = 2;
																	continue;
																}
																break;
															}
															goto IL_0111;
															continue;
															end_IL_00da:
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
												if (!flag)
												{
													break;
												}
												goto end_IL_0051;
											}
											}
											goto end_IL_0169;
											continue;
											end_IL_0051:
											break;
										}
										goto IL_018b;
									}
									return list;
								default:
									{
										list.Add(current);
										break;
									}
									end_IL_0169:
									break;
								}
								break;
								IL_018b:
								num = 1;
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
				num = 0;
			}
		}

		public static List<LogicCameraGroupInfo> BuildCameraGroupTable(int templateID, int slotCount)
		{
			int num = 1;
			List<LogicCameraGroupInfo> list5 = default;
			string text = default;
			<>c__DisplayClass60_0 obj = default;
			<>c__DisplayClass60_1 obj2 = default;
			DerivativeCameraGroupInfo derivativeCameraGroupInfo = default;
			LogicCameraGroupInfo logicCameraGroupInfo4 = default;
			LogicCameraGroupInfo logicCameraGroupInfo2 = default;
			List<LogicCameraGroupInfo> list3 = default;
			List<LogicCameraGroupInfo> list4 = default;
			LogicCameraGroupInfo logicCameraGroupInfo6 = default;
			LogicCameraGroupInfo logicCameraGroupInfo5 = default;
			int templateID2 = default;
			<>c__DisplayClass60_2 obj3 = default;
			LogicCameraGroupInfo logicCameraGroupInfo8 = default;
			LogicCameraGroupInfo current2 = default;
			List<LogicCameraGroupInfo> list9 = default;
			Predicate<LogicCameraGroupInfo> match = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					List<int> list11 = StorySceneManager.FullSlotIndex((slotCount));
					list5 = new List<LogicCameraGroupInfo>
					{
						new LogicCameraGroupInfo
						{
							targetSlotsTag = StorySceneToolsKit.GetTargetTag((List<int>)(list11)),
							targetSlotIndex = list11,
							templateID = templateID
						}
					};
					text = StoryFlowConfigManager.GetDerCamGroupTag((templateID));
					if (text == null)
					{
						return list5;
					}
					break;
				}
				case 0:
				{
					List<DerivativeCameraGroupInfo> list = new List<DerivativeCameraGroupInfo>();
					StorySceneToolsKit.GetDefaultDerCamGroupIDs((string)(text), (List<DerivativeCameraGroupInfo>)(list));
					List<DerivativeCameraGroupInfo>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00e0:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_009c;
								}
								DerivativeCameraGroupInfo current = enumerator.Current;
								current.slotNum = StorySceneToolsKit.GetSlotCountByStationTemplateType((StationTemplateType)((int)StoryFlowConfigManager.GetStationTemplateTypeByID((current.templateID))));
								goto IL_00e0;
								continue;
								end_IL_009c:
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
					default:
					{
						List<List<int>>.Enumerator enumerator2 = StorySceneToolsKit.GetAllSubset((slotCount)).GetEnumerator();
						try
						{
							while (true)
							{
								IL_024d:
								num = 4;
								while (true)
								{
									List<LogicCameraGroupInfo> list2;
									LogicCameraGroupInfo logicCameraGroupInfo;
									LogicCameraGroupInfo logicCameraGroupInfo3;
									int num2;
									switch (num)
									{
									default:
										obj = new <>c__DisplayClass60_0();
										obj.subset = enumerator2.Current;
										obj2 = new <>c__DisplayClass60_1();
										obj2.tag = StorySceneToolsKit.GetTargetTag((List<int>)(obj.subset));
										if (!list5.Exists(obj2.<BuildCameraGroupTable>b__1))
										{
											num = 0;
											continue;
										}
										break;
									case 0:
									{
										derivativeCameraGroupInfo = list.Find(obj.<BuildCameraGroupTable>b__2);
										List<LogicCameraGroupInfo> list7 = list5;
										LogicCameraGroupInfo logicCameraGroupInfo7 = new LogicCameraGroupInfo
										{
											targetSlotsTag = obj2.tag,
											targetSlotIndex = obj.subset
										};
										if (derivativeCameraGroupInfo != null)
										{
											logicCameraGroupInfo4 = logicCameraGroupInfo7;
											logicCameraGroupInfo2 = logicCameraGroupInfo7;
											list3 = list7;
											num = 1;
										}
										else
										{
											logicCameraGroupInfo4 = logicCameraGroupInfo7;
											logicCameraGroupInfo2 = logicCameraGroupInfo7;
											list3 = list7;
											num = 3;
										}
										continue;
									}
									case 2:
									{
										List<LogicCameraGroupInfo> list6 = list4;
										LogicCameraGroupInfo item = logicCameraGroupInfo6;
										logicCameraGroupInfo5.templateID = templateID2;
										list6.Add(item);
										break;
									}
									case 4:
										if (enumerator2.MoveNext())
										{
											num = 5;
											continue;
										}
										goto end_IL_0159;
									case 3:
										list2 = list3;
										logicCameraGroupInfo = logicCameraGroupInfo2;
										logicCameraGroupInfo3 = logicCameraGroupInfo4;
										num2 = -1;
										goto IL_028c;
									case 1:
										{
											list2 = list3;
											logicCameraGroupInfo = logicCameraGroupInfo2;
											logicCameraGroupInfo3 = logicCameraGroupInfo4;
											num2 = derivativeCameraGroupInfo.templateID;
											goto IL_028c;
										}
										IL_028c:
										templateID2 = num2;
										logicCameraGroupInfo5 = logicCameraGroupInfo3;
										logicCameraGroupInfo6 = logicCameraGroupInfo;
										list4 = list2;
										num = 2;
										continue;
									}
									goto IL_024d;
									continue;
									end_IL_0159:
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
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								if (list5.Count == (1))
								{
									return list5;
								}
								break;
							case 0:
							{
								List<LogicCameraGroupInfo> list8 = new List<LogicCameraGroupInfo>();
								StorySceneToolsKit.GetOverwriteDerCamGroupInfo((string)(text), (List<LogicCameraGroupInfo>)(list8));
								List<LogicCameraGroupInfo>.Enumerator enumerator3 = list8.GetEnumerator();
								try
								{
									while (true)
									{
										IL_03a4:
										num = 2;
										while (true)
										{
											switch (num)
											{
											case 2:
												if (!enumerator3.MoveNext())
												{
													goto end_IL_0334;
												}
												num = 1;
												continue;
											default:
												obj3 = new <>c__DisplayClass60_2();
												obj3.item = enumerator3.Current;
												logicCameraGroupInfo8 = list5.Find(obj3.<BuildCameraGroupTable>b__3);
												if (logicCameraGroupInfo8 != null)
												{
													num = 0;
													continue;
												}
												break;
											case 0:
												logicCameraGroupInfo8.templateID = obj3.item.templateID;
												break;
											}
											goto IL_03a4;
											continue;
											end_IL_0334:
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
										((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								switch (0)
								{
								default:
									enumerator3 = list5.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0444:
											num = 2;
											while (true)
											{
												switch (num)
												{
												case 2:
													if (!enumerator3.MoveNext())
													{
														goto end_IL_0417;
													}
													num = 1;
													continue;
												case 0:
													current2.templateID = -1;
													break;
												default:
													current2 = enumerator3.Current;
													if (current2.templateID != -1)
													{
														num = 3;
														continue;
													}
													break;
												case 3:
													if (StoryFlowConfigManager.GetStationTemplateTypeByID((current2.templateID)) == (StationTemplateType)ExprUtility.Add((-225272162), (225272183)))
													{
														num = 0;
														continue;
													}
													break;
												}
												goto IL_0444;
												continue;
												end_IL_0417:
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
											((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									num = 2;
									while (true)
									{
										List<LogicCameraGroupInfo> list10;
										Predicate<LogicCameraGroupInfo> predicate;
										switch (num)
										{
										case 0:
											list10 = list9;
											predicate = (<>c.<>9__60_0 = (LogicCameraGroupInfo x) => x.templateID == -1);
											goto IL_053b;
										default:
											list10 = list5;
											predicate = <>c.<>9__60_0;
											if (predicate == null)
											{
												match = predicate;
												list9 = list10;
												num = 0;
												break;
											}
											goto IL_053b;
										case 1:
											{
												list9.RemoveAll(match);
												return list5;
											}
											IL_053b:
											match = predicate;
											list9 = list10;
											num = 1;
											break;
										}
									}
								}
							}
							}
							num = 0;
						}
					}
					}
				}
				}
				num = 0;
			}
		}

		private static List<int> FullSlotIndex(int slotCount)
		{
			List<int> list = default;
			int num2 = default;
					goto __obf_state_105_default;
			__obf_state_105_0:
				list.Add(num2);
				num2 = ExprUtility.Add((num2), (1));
				goto IL_0050;
			__obf_state_105_1:
				if (num2 < slotCount)
				{
					goto __obf_state_105_0;
				}
				return list;
			__obf_state_105_default:
				{
					list = new List<int>(slotCount);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0050;
				}
			IL_0050:
				goto __obf_state_105_1;


		}

		private static void MergeCameraGroupTable(List<LogicCameraGroupInfo> groups, List<LogicCameraGroupInfo> table, int templateID, int slotCount)
		{
			int num = 0;
			<>c__DisplayClass62_0 obj = default;
			bool flag = default;
			LogicCameraGroupInfo current = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass62_0();
					obj.templateID = templateID;
					obj.baseTag = StorySceneToolsKit.GetTargetTag((List<int>)(StorySceneManager.FullSlotIndex((slotCount))));
					flag = table.Exists(obj.<MergeCameraGroupTable>b__0);
					if (!flag)
					{
						num = 2;
						break;
					}
					goto IL_0071;
				case 2:
					groups.RemoveAll(obj.<MergeCameraGroupTable>b__1);
					goto IL_0071;
				case 1:
					{
						List<LogicCameraGroupInfo>.Enumerator enumerator = table.GetEnumerator();
						try
						{
							while (true)
							{
								num = 3;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (flag)
										{
											num = 2;
											continue;
										}
										goto IL_00e2;
									case 1:
										groups.Add(current);
										break;
									case 3:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 0;
										continue;
									case 2:
										{
											if (!(current.targetSlotsTag != obj.baseTag))
											{
												break;
											}
											goto IL_00e2;
										}
										IL_00e2:
										num = 1;
										continue;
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
					IL_0071:
					num = 1;
					break;
				}
			}
		}

		private void RegisterDerivativeCameraGroups(int templateID, int slotCount)
		{
			StorySceneManager.MergeCameraGroupTable((List<LogicCameraGroupInfo>)(logicCameraGroups), (List<LogicCameraGroupInfo>)(StorySceneManager.BuildCameraGroupTable((templateID), (slotCount))), (templateID), (slotCount));
		}

		private static GameObject LoadStationTemplatePrefab(int templateID)
		{
			int num = 1;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					text = StoryFlowConfigManager.GetStationTemplateFileNameByID((templateID));
					if (!string.IsNullOrEmpty(text))
					{
						break;
					}
					return null;
				case 0:
					return StoryFlowResourceManager.LoadSync<GameObject>((string)(text));
				}
				num = 0;
			}
		}

		private static Transform FindAssetSubGroup(GameObject prefab, int index)
		{
			Transform transform = default;
					goto __obf_state_106_default;
			__obf_state_106_4:
				transform = ((Transform)(((GameObject)(prefab)).transform)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(1)]));
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_106_2;
				}
				goto IL_0022;
			__obf_state_106_2:
				if (index >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_106_3;
				}
				goto IL_0022;
			__obf_state_106_3:
				if (index >= ((Transform)(transform)).childCount)
				{
					goto IL_0022;
				}
				goto __obf_state_106_0;
			__obf_state_106_default:
				if ((UnityEngine.Object)(prefab) == (UnityEngine.Object)(null))
				{
					return null;
				}
				goto __obf_state_106_4;
			__obf_state_106_0:
				{
					return ((Transform)(transform)).GetChild((index));
				}
			IL_0022:
				return null;


		}

		private Transform GetCameraSourceGroup(LogicCameraGroupInfo group)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return group.cameraSource;
				case 2:
					return StorySceneManager.FindAssetSubGroup((GameObject)(StorySceneManager.LoadStationTemplatePrefab((group.templateID))), (group.subGroupIndex));
				}
				num = ((!(UnityEngine.Object)(group.cameraSource) != (UnityEngine.Object)(null)) ? 2 : 0);
			}
		}

		private GameObject FindGroupCamera(LogicCameraGroupInfo group, Func<string, bool> match)
		{
			Transform transform = default;
			Transform transform2 = default;
			int num2 = default;
					goto __obf_state_107_default;
			__obf_state_107_5:
				transform = ((Transform)(transform2)).GetChild((num2));
				if (StoryFlowCameraTools.IsCamera((string)(((UnityEngine.Object)(transform)).name)))
				{
					goto __obf_state_107_2;
				}
				goto IL_00f6;
			__obf_state_107_1:
				if (num2 < ((Transform)(transform2)).childCount)
				{
					goto __obf_state_107_5;
				}
				return null;
			__obf_state_107_8:
				if ((UnityEngine.Object)(((UnityEngine.Component)(transform)).GetComponent<CinemachineVirtualCamera>()) != (UnityEngine.Object)(null))
				{
					goto __obf_state_107_4;
				}
				goto IL_00f6;
			__obf_state_107_3:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_014a;
			__obf_state_107_default:
				transform2 = ((StorySceneManager)(this)).GetCameraSourceGroup((LogicCameraGroupInfo)(group));
				if (!(UnityEngine.Object)(transform2) == (UnityEngine.Object)(null))
				{
					goto __obf_state_107_3;
				}
				return null;
			__obf_state_107_0:
				if (match(((UnityEngine.Object)(transform)).name))
				{
					goto __obf_state_107_8;
				}
				goto IL_00f6;
			__obf_state_107_4:
				return ((UnityEngine.Component)(transform)).gameObject;
			__obf_state_107_6:
				num2 += 1;
				goto IL_014a;
			__obf_state_107_2:
				{
					if (!StoryFlowCameraTools.IsCloneCamera((string)(((UnityEngine.Object)(transform)).name)))
					{
						goto __obf_state_107_0;
					}
					goto IL_00f6;
				}
			IL_00f6:
				goto __obf_state_107_6;
			IL_014a:
				goto __obf_state_107_1;


		}

		private bool CalculateCamAutoPitchOffset(string cameraTag, float minHeight, float maxHeight, float minOffset, float maxOffset, out float offset)
		{
			int num = 13;
			int num2 = default;
			float num3 = default;
			float num7 = default;
			int num5 = default;
			string text = default;
			int num4 = default;
			List<float> list = default;
			while (true)
			{
				switch (num)
				{
				case 19:
					if (!(UnityEngine.Object)(actorSlots[num2].actor) == (UnityEngine.Object)(null))
					{
						num = 17;
						break;
					}
					goto IL_0196;
				case 7:
					offset = 1913848805;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					num3 = StoryFlowConfigManager.GetCharacterHeightByCharacterID((actorSlots[num2].characterID));
					if (num3 > 1913848805)
					{
						num = 10;
						break;
					}
					goto IL_0196;
				case 2:
				{
					float num6 = ExprUtility.Divide((maxHeight - Mathf.Clamp((num7), (minHeight), (maxHeight))), (maxHeight - minHeight));
					offset = Mathf.Lerp((minOffset), (maxOffset), (num6));
					return (byte)(1) != 0;
				}
				case 4:
					num = ((num5 >= text.Length) ? 20 : 0);
					break;
				case 18:
					num4 = StorySceneToolsKit.GetSlotIndexByStringName((string)(cameraTag));
					if (num4 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 16;
						break;
					}
					goto IL_02c1;
				case 21:
					num = ((cameraTag.Length == (1)) ? 18 : 6);
					break;
				case 10:
					list.Add(num3);
					goto IL_0196;
				default:
					num = ((!string.IsNullOrEmpty(cameraTag)) ? 21 : 5);
					break;
				case 12:
					offset = 1913848805;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 14:
					offset = 1913848805;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					list = new List<float>();
					text = cameraTag;
					num5 = 0;
					goto IL_02b5;
				case 15:
					num7 = StoryFlowConfigManager.GetCharacterHeightByCharacterID((actorSlots[num4].characterID));
					num = ((num7 > 1913848805) ? 2 : 11);
					break;
				case 9:
					num5 += 1;
					goto IL_02b5;
				case 16:
					if (num4 < actorSlots.Count)
					{
						num = 3;
						break;
					}
					goto IL_02c1;
				case 8:
				{
					float num8 = (maxHeight - Mathf.Clamp((((IEnumerable<float>)(list)).Max()), (minHeight), (maxHeight))) / ExprUtility.Subtract((maxHeight), (minHeight));
					offset = Mathf.Lerp((minOffset), (maxOffset), (num8));
					return (byte)(1) != 0;
				}
				case 20:
					num = ((list.Count != 0) ? 8 : 12);
					break;
				case 5:
					offset = 1913848805;
					return (byte)(0) != 0;
				case 0:
					num2 = StorySceneToolsKit.GetSlotIndexByStringName((string)(text[num5].ToString()));
					if (num2 >= 0)
					{
						num = 1;
						break;
					}
					goto IL_0232;
				case 3:
					if (!(UnityEngine.Object)(actorSlots[num4].actor) == (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					goto IL_02c1;
				case 1:
					if (num2 < actorSlots.Count)
					{
						num = 19;
						break;
					}
					goto IL_0232;
				case 11:
					{
						offset = 1913848805;
						return (byte)(0) != 0;
					}
					IL_0232:
					num = 14;
					break;
					IL_0196:
					num = 9;
					break;
					IL_02c1:
					num = 7;
					break;
					IL_02b5:
					num = 4;
					break;
				}
			}
		}

		private unsafe CameraRefTransParam TransCameraIDAndTargetTagToCameraRefParam(CameraIDTransParam camParam, string targetTag, bool canUseAutoPitch)
		{
			int num = 12;
			bool flag = default;
			<>c__DisplayClass69_0 obj = default;
			float pitchOffset = default;
			<>c__DisplayClass69_1 obj2 = default;
			GameObject gameObject2 = default;
			LogicCameraGroupInfo logicCameraGroupInfo = default;
			CameraRefTransParam cameraRefTransParam2 = default;
			GameObject gameObject = default;
			CameraRefTransParam cameraRefTransParam = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					flag = ((StorySceneManager)(this)).CalculateCamAutoPitchOffset((string)(obj.targetTag), (camParam.cameraPerformConfig.autoPerform.minHeight), (camParam.cameraPerformConfig.autoPerform.maxHeight), (camParam.cameraPerformConfig.autoPerform.minPatchOffset), (camParam.cameraPerformConfig.autoPerform.maxPatchOffset), out *(float*)((UIntPtr)(&pitchOffset)));
					goto IL_03e6;
				case 7:
					obj2 = new <>c__DisplayClass69_1();
					obj2.cni = StoryFlowCameraTools.AnalysisCameraInfoFromName((string)(obj.camName));
					pitchOffset = 1913848805;
					flag = (byte)(0) != 0;
					if (ExprUtility.And((camParam.cameraPerformConfig.autoPerform.autoPatch ? 1 : 0), (canUseAutoPitch ? 1 : 0)) != 0)
					{
						num = 2;
						continue;
					}
					goto IL_03e6;
				case 9:
					obj.camName = StoryFlowConfigManager.GetCameraNameByID((camParam.camID));
					if (!string.IsNullOrEmpty(obj.camName))
					{
						num = 7;
						continue;
					}
					break;
				case 13:
					gameObject2 = ((StorySceneManager)(this)).FindGroupCamera((LogicCameraGroupInfo)(logicCameraGroupInfo), (Func<string, bool>)(new Func<string, bool>(obj2.<TransCameraIDAndTargetTagToCameraRefParam>b__1)));
					if ((UnityEngine.Object)(gameObject2) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					logicCameraGroupInfo = logicCameraGroups.Find(obj.<TransCameraIDAndTargetTagToCameraRefParam>b__0);
					if (logicCameraGroupInfo != null)
					{
						num = 0;
						continue;
					}
					goto IL_0272;
				default:
					obj = new <>c__DisplayClass69_0();
					obj.targetTag = targetTag;
					if (camParam != null)
					{
						num = 9;
						continue;
					}
					return null;
				case 10:
					num = ((obj2.cni == null) ? 11 : 3);
					continue;
				case 1:
					num = ((obj2.cni.camType != (CameraType)2) ? 5 : 13);
					continue;
				case 8:
					cameraRefTransParam2.cameraPerformConfig.cameraControllerData.pitchOffset = pitchOffset;
					goto IL_0360;
				case 11:
					StoryDebug.LogError((string)(StoryFlowStringUtility.Concat((string)("CamName:"), (string)(obj.camName), (string)(" not valid"))), (((byte)(1))) != 0);
					return null;
				case 0:
					if (!((StorySceneManager)(this)).EnsureGroupObject((LogicCameraGroupInfo)(logicCameraGroupInfo)))
					{
						goto IL_0272;
					}
					num = 1;
					continue;
				case 4:
				{
					cameraRefTransParam2 = new CameraRefTransParam();
					cameraRefTransParam2.cam = ((GameObject)(gameObject2)).GetComponent<CinemachineVirtualCamera>();
					cameraRefTransParam2.cameraPerformConfig = camParam.cameraPerformConfig;
					cameraRefTransParam2.cameraPerformConfig.cameraControllerData.screenRotateOffset += obj2.cni.derivativeCamInfo.dutch;
					cameraRefTransParam2.cameraPerformConfig.cameraControllerData.screenHorizontalOffset += obj2.cni.derivativeCamInfo.screenXOffset;
					CameraControllerData cameraControllerData = cameraRefTransParam2.cameraPerformConfig.cameraControllerData;
					cameraControllerData.pitchOffset = ExprUtility.Add((cameraControllerData.pitchOffset), (obj2.cni.derivativeCamInfo.followYOffset));
					if (flag)
					{
						num = 8;
						continue;
					}
					goto IL_0360;
				}
				case 5:
					gameObject = ((StorySceneManager)(this)).FindGroupCamera((LogicCameraGroupInfo)(logicCameraGroupInfo), (Func<string, bool>)(new Func<string, bool>(obj.<TransCameraIDAndTargetTagToCameraRefParam>b__2)));
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 6;
						continue;
					}
					break;
				case 6:
					cameraRefTransParam = new CameraRefTransParam();
					cameraRefTransParam.cam = ((GameObject)(gameObject)).GetComponent<CinemachineVirtualCamera>();
					cameraRefTransParam.cameraPerformConfig = camParam.cameraPerformConfig;
					if (flag)
					{
						num = 14;
						continue;
					}
					goto IL_00b4;
				case 14:
					{
						cameraRefTransParam.cameraPerformConfig.cameraControllerData.pitchOffset = pitchOffset;
						goto IL_00b4;
					}
					IL_00b4:
					return cameraRefTransParam;
					IL_0360:
					return cameraRefTransParam2;
					IL_0272:
					return null;
					IL_03e6:
					num = 10;
					continue;
				}
				break;
			}
			return null;
		}

		private bool CheckCameraTargetValid(string targetGroupTag)
		{
			int num = 11;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					num2 = StorySceneToolsKit.GetSlotIndexByStringName((string)(targetGroupTag[num3].ToString()));
					if (num2 >= 0)
					{
						num = 9;
						break;
					}
					goto IL_0102;
				case 1:
					return (byte)(0) != 0;
				case 12:
					num3 += 1;
					goto IL_0123;
				case 6:
					return (byte)(0) != 0;
				case 7:
					if (stationTemplate.type == StationTemplateType.Nobody)
					{
						num = 8;
						break;
					}
					goto IL_00e9;
				case 8:
					return (byte)(1) != 0;
				case 9:
					if (num2 >= actorSlots.Count)
					{
						goto IL_0102;
					}
					num = 3;
					break;
				case 2:
					num3 = 0;
					goto IL_0123;
				case 0:
					num = ((num3 < targetGroupTag.Length) ? 10 : 5);
					break;
				case 3:
					if (actorSlots[num2].characterID > 0)
					{
						num = 4;
						break;
					}
					goto IL_009c;
				default:
					if (string.IsNullOrEmpty(targetGroupTag))
					{
						num = 7;
						break;
					}
					goto IL_00e9;
				case 4:
					if ((UnityEngine.Object)(actorSlots[num2].actor) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_009c;
				case 5:
					{
						return (byte)(1) != 0;
					}
					IL_00e9:
					num = 2;
					break;
					IL_009c:
					num = 12;
					break;
					IL_0123:
					num = 0;
					break;
					IL_0102:
					num = 1;
					break;
				}
			}
		}

		private bool EnsureGroupObject(LogicCameraGroupInfo group)
		{
			int num = 4;
			GameObject gameObject = default;
			GameObject gameObject2 = default;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					StoryDebug.LogWarning((string)(StoryFlowStringUtility.Concat((string)("镜头组模板缺失：templateID="), (group.templateID), (string)(" tag="), (string)(group.targetSlotsTag))), (((byte)(1))) != 0);
					return (byte)(0) != 0;
				default:
					num = ((UnityEngine.Object)(group.groupGameObject) != (UnityEngine.Object)(null) ? 5 : 1);
					break;
				case 5:
					return (byte)(1) != 0;
				case 1:
					gameObject = ((StorySceneManager)(this)).GetCameraGroup();
					gameObject2 = StorySceneManager.LoadStationTemplatePrefab((group.templateID));
					transform = StorySceneManager.FindAssetSubGroup((GameObject)(gameObject2), (group.subGroupIndex));
					if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_00da;
				case 2:
					if (!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_00da;
				case 3:
					{
						group.groupGameObject = StorySceneManager.CreateGroupSkeleton((Transform)(transform), (Transform)(((GameObject)(gameObject)).transform), (((byte)(0))) != 0);
						((StorySceneManager)(this)).AlignGroupToSlots((LogicCameraGroupInfo)(group), (GameObject)(gameObject2));
						return (byte)(1) != 0;
					}
					IL_00da:
					num = 0;
					break;
				}
			}
		}

		private static GameObject CreateTemplateSkeleton(GameObject prefab)
		{
			int num = 3;
			int num2 = default;
			Transform transform2 = default;
			GameObject gameObject = default;
			GameObject gameObject2 = default;
			string text = default;
			Transform transform = default;
			Transform transform3 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (num2 >= ((Transform)(transform2)).childCount)
					{
						break;
					}
					num = 0;
					continue;
				case 1:
					gameObject = new GameObject(((UnityEngine.Object)(transform2)).name);
					((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(((GameObject)(gameObject2)).transform), (((byte)(0))) != 0);
					StorySceneManager.CopyLocalTransform((Transform)(transform2), (Transform)(((GameObject)(gameObject)).transform));
					text = StationTemplateDataCollector.namingConvention[(NamingConventionTypes)5];
					num2 = 0;
					goto IL_01e6;
				case 4:
					StorySceneManager.InstantiateKeepName((Transform)(transform), (Transform)(((GameObject)(gameObject)).transform));
					goto IL_01da;
				case 7:
					StorySceneManager.CreateGroupSkeleton((Transform)(transform), (Transform)(((GameObject)(gameObject)).transform), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_01da;
				case 6:
					transform2 = ((Transform)(((GameObject)(prefab)).transform)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(1)]));
					if ((UnityEngine.Object)(transform2) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					break;
				default:
					gameObject2 = new GameObject(((UnityEngine.Object)(prefab)).name);
					transform3 = ((Transform)(((GameObject)(prefab)).transform)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(0)]));
					if ((UnityEngine.Object)(transform3) != (UnityEngine.Object)(null))
					{
						num = 8;
						continue;
					}
					goto IL_015e;
				case 8:
					StorySceneManager.InstantiateKeepName((Transform)(transform3), (Transform)(((GameObject)(gameObject2)).transform));
					goto IL_015e;
				case 0:
					transform = ((Transform)(transform2)).GetChild((num2));
					num = ((!(((UnityEngine.Object)(transform)).name == text)) ? 7 : 4);
					continue;
				case 2:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_01e6;
					}
					IL_01da:
					num = 2;
					continue;
					IL_01e6:
					num = 5;
					continue;
					IL_015e:
					num = 6;
					continue;
				}
				break;
			}
			return gameObject2;
		}

		private static GameObject CreateGroupSkeleton(Transform assetGroup, Transform parent, bool keepLocalTransform)
		{
			int num2 = default;
			GameObject gameObject = default;
			Transform transform = default;
					goto __obf_state_108_default;
			__obf_state_108_5:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_00ad;
			__obf_state_108_2:
				StorySceneManager.CopyLocalTransform((Transform)(assetGroup), (Transform)(((GameObject)(gameObject)).transform));
				goto IL_0121;
			__obf_state_108_3:
				transform = ((Transform)(assetGroup)).GetChild((num2));
				if (!StoryFlowCameraTools.IsCamera((string)(((UnityEngine.Object)(transform)).name)))
				{
					goto __obf_state_108_0;
				}
				goto IL_00fd;
			__obf_state_108_1:
				if (num2 < ((Transform)(assetGroup)).childCount)
				{
					goto __obf_state_108_3;
				}
				return gameObject;
			__obf_state_108_default:
				gameObject = new GameObject(((UnityEngine.Object)(assetGroup)).name);
				((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(parent), (((byte)(0))) != 0);
				if (keepLocalTransform)
				{
					goto __obf_state_108_2;
				}
				goto IL_0121;
			__obf_state_108_4:
				num2 = 0;
				goto IL_00ad;
			__obf_state_108_0:
				{
					StorySceneManager.InstantiateKeepName((Transform)(transform), (Transform)(((GameObject)(gameObject)).transform));
					goto IL_00fd;
				}
			IL_0121:
				goto __obf_state_108_4;
			IL_00ad:
				goto __obf_state_108_1;
			IL_00fd:
				goto __obf_state_108_5;


		}

		private static GameObject InstantiateKeepName(Transform source, Transform parent)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate((GameObject)(((UnityEngine.Component)(source)).gameObject), (Transform)(parent));
			((UnityEngine.Object)(gameObject)).name = (string)(((UnityEngine.Object)(source)).name);
			return gameObject;
		}

		private static void CopyLocalTransform(Transform from, Transform to)
		{
			((Transform)(to)).localPosition = (((Transform)(from)).localPosition);
			((Transform)(to)).localRotation = (((Transform)(from)).localRotation);
			((Transform)(to)).localScale = (((Transform)(from)).localScale);
		}

		private void AlignGroupToSlots(LogicCameraGroupInfo group, GameObject prefab)
		{
			ActorSlotInfo actorSlotInfo = default;
			Transform transform4 = default;
			int num2 = default;
			List<int> targetSlotIndex = default;
			int num3 = default;
			Transform transform2 = default;
			Transform transform = default;
			int num6 = default;
			ActorSlotInfo actorSlotInfo3 = default;
			int num5 = default;
			object obj3 = default;
			object obj2 = default;
			while (true)
			{
				object obj4;
				object obj;
				switch (num)
				{
				case 0:
					obj4 = actorSlotInfo.slot;
					goto IL_03bd;
				case 8:
					transform4 = ((Transform)(((GameObject)(prefab)).transform)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(0)]));
					num2 = targetSlotIndex[0];
					num3 = targetSlotIndex[targetSlotIndex.Count - (1)];
					if (!(UnityEngine.Object)(transform4) == (UnityEngine.Object)(null))
					{
						num = 14;
						break;
					}
					return;
				case 14:
					if (((Transform)(transform4)).childCount != 0)
					{
						num = 3;
						break;
					}
					return;
				case 19:
					transform2 = ((GameObject)(group.groupGameObject)).transform;
					transform = ((GameObject)(new GameObject(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)6]))).transform;
					((Transform)(transform)).SetParent((Transform)(transform2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num6 = 0;
					goto IL_015d;
				case 6:
					obj = actorSlotInfo3.slot;
					goto IL_03e7;
				default:
					num5 = StorySceneToolsKit.GetSlotCountByStationTemplateType((StationTemplateType)((int)StoryFlowConfigManager.GetStationTemplateTypeByID((group.templateID))));
					targetSlotIndex = group.targetSlotIndex;
					if (num5 < 2 || targetSlotIndex == null)
					{
						return;
					}
					num = 1;
					break;
				case 2:
					if ((UnityEngine.Object)(obj3) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 19;
					break;
				case 5:
					if (num2 < actorSlots.Count)
					{
						num = 13;
						break;
					}
					return;
				case 4:
				{
					ActorSlotInfo actorSlotInfo4 = actorSlots[num3];
					if (actorSlotInfo4 == null)
					{
						actorSlotInfo3 = actorSlotInfo4;
						num = 11;
					}
					else
					{
						actorSlotInfo3 = actorSlotInfo4;
						num = 6;
					}
					break;
				}
				case 3:
					if (num2 < 0)
					{
						return;
					}
					num = 5;
					break;
				case 17:
					obj4 = null;
					goto IL_03bd;
				case 7:
				{
					ActorSlotInfo actorSlotInfo2 = actorSlots[num2];
					if (actorSlotInfo2 == null)
					{
						actorSlotInfo = actorSlotInfo2;
						num = 17;
					}
					else
					{
						actorSlotInfo = actorSlotInfo2;
						num = 0;
					}
					break;
				}
				case 12:
					num = ((num6 < ((Transform)(transform4)).childCount) ? 15 : 10);
					break;
				case 15:
				{
					Transform transform5 = ((GameObject)(new GameObject(((UnityEngine.Object)(((Transform)(transform4)).GetChild((num6)))).name))).transform;
					((Transform)(transform5)).SetParent((Transform)(transform), (((byte)(0))) != 0);
					StorySceneManager.CopyLocalTransform((Transform)(((Transform)(transform4)).GetChild((num6))), (Transform)(transform5));
					num6 = ExprUtility.Add((num6), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_015d;
				}
				case 1:
					if (targetSlotIndex.Count != num5)
					{
						return;
					}
					num = 8;
					break;
				case 9:
					if (num3 < actorSlots.Count)
					{
						num = 7;
						break;
					}
					return;
				case 16:
					if (!(UnityEngine.Object)(obj2) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 11:
					obj = null;
					goto IL_03e7;
				case 13:
					if (num3 >= 0)
					{
						num = 9;
						break;
					}
					return;
				case 10:
					{
						Vector3 vector = ((Transform)(((GameObject)(actorSlots[num2].slot)).transform)).position;
						Vector3 vector2 = ((Transform)(((GameObject)(actorSlots[num3].slot)).transform)).position;
						float num4 = StorySceneToolsKit.CalculateAlign1To2RotateYOffset((((Transform)(((Transform)(transform)).GetChild((0)))).position), (((Transform)(((Transform)(transform)).GetChild((((Transform)(transform)).childCount - ExprUtility.Xor((-2097817526), (-2097817525)))))).position), (vector), (vector2));
						((Transform)(transform2)).localRotation = (Quaternion.Euler((1913848805), (num4), (1913848805)));
						Transform transform3 = transform2;
						((Transform)(transform3)).position = ((((Transform)(transform3)).position) + (StorySceneToolsKit.CalculateAlign1To2PositionOffset((((Transform)(((Transform)(transform)).GetChild((ExprUtility.Multiply((-1691519837), (0)))))).position), (vector))));
						return;
					}
					IL_03bd:
					obj2 = obj4;
					num = 16;
					break;
					IL_03e7:
					obj3 = obj;
					num = 2;
					break;
					IL_015d:
					num = 12;
					break;
				}
			}
		}

		private void ReloadActorSlotsAndObject(List<ActorSlotSignUpInfo> oldActors, SwitchStationTemplateMode switchMode, bool triggerCutsceneChange)
		{
			if (oldActors == null)
			{
				return;
			}
			int num = ((switchMode == SwitchStationTemplateMode.FillEmptySlot) ? 1 : 2);
			int num3 = default;
			CharacterPerformGraph characterPerformGraph2 = default;
			int num2 = default;
			int num4 = default;
			CharacterPerformGraph characterPerformGraph = default;
			LookAtSettingScrpitableObject lookAtSettingScrpitableObject = default;
			LookAtManager lookAtManager2 = default;
			LookAtSettingScrpitableObject lookAtSettingScrpitableObject2 = default;
			LookAtManager lookAtManager = default;
					goto __obf_state_109_18;
			__obf_state_109_0:
				num3 = ExprUtility.Add((num3), (1));
				goto IL_0242;
			__obf_state_109_5:
				if ((UnityEngine.Object)(((CharacterPerformGraph)(characterPerformGraph2)).Config) != (UnityEngine.Object)(null))
				{
					goto __obf_state_109_7;
				}
				goto IL_038a;
			__obf_state_109_12:
				if (num2 < oldActors.Count)
				{
					goto __obf_state_109_4;
				}
				goto IL_038a;
			__obf_state_109_1:
				num3 = 0;
				num4 = 0;
				goto IL_00e0;
			__obf_state_109_10:
				if ((UnityEngine.Object)(characterPerformGraph) != (UnityEngine.Object)(null))
				{
					goto __obf_state_109_15;
				}
				goto IL_02fc;
			__obf_state_109_18:
				if (oldActors[num4] != null)
				{
					goto __obf_state_109_17;
				}
				goto IL_0242;
			__obf_state_109_20:
				lookAtSettingScrpitableObject = lookAtManager2.lookAtSetting;
				goto IL_0308;
			__obf_state_109_default:
				if (switchMode == (SwitchStationTemplateMode)(1))
				{
					goto __obf_state_109_14;
				}
				return;
			__obf_state_109_16:
				characterPerformGraph2 = ((GameObject)(oldActors[num2].go)).GetComponent<CharacterPerformGraph>();
				lookAtManager2 = ((GameObject)(oldActors[num2].go)).GetComponent<LookAtManager>();
				lookAtSettingScrpitableObject = null;
				if ((UnityEngine.Object)(lookAtManager2) != (UnityEngine.Object)(null))
				{
					goto __obf_state_109_20;
				}
				goto IL_0308;
			__obf_state_109_8:
				lookAtSettingScrpitableObject2 = lookAtManager.lookAtSetting;
				goto IL_010f;
			__obf_state_109_13:
				num4 += 1;
				goto IL_00e0;
			__obf_state_109_17:
				characterPerformGraph = ((GameObject)(oldActors[num4].go)).GetComponent<CharacterPerformGraph>();
				lookAtManager = ((GameObject)(oldActors[num4].go)).GetComponent<LookAtManager>();
				lookAtSettingScrpitableObject2 = null;
				if ((UnityEngine.Object)(lookAtManager) != (UnityEngine.Object)(null))
				{
					goto __obf_state_109_8;
				}
				goto IL_010f;
			__obf_state_109_6:
				if (num4 >= oldActors.Count)
				{
					return;
				}
				goto __obf_state_109_18;
			__obf_state_109_11:
				((StorySceneManager)(this)).SwitchActor((num3), (GameObject)(oldActors[num4].go), (oldActors[num4].CharacterID), (AnimTransPlayableConfig)(null), (LookAtSettingScrpitableObject)(lookAtSettingScrpitableObject2), (((byte)(0))) != 0, ((triggerCutsceneChange ? ((byte)1) : ((byte)0))) != 0, ((oldActors[num4].isSignBoard ? ((byte)1) : ((byte)0))) != 0);
				goto IL_02fc;
			__obf_state_109_4:
				if (oldActors[num2] != null)
				{
					goto __obf_state_109_16;
				}
				goto IL_038a;
			__obf_state_109_19:
				if ((UnityEngine.Object)(characterPerformGraph2) != (UnityEngine.Object)(null))
				{
					goto __obf_state_109_5;
				}
				goto IL_038a;
			__obf_state_109_14:
				num2 = 0;
				goto IL_0327;
			__obf_state_109_3:
				num2 += 1;
				goto IL_0327;
			__obf_state_109_9:
				if (num2 < actorSlots.Count)
				{
					goto __obf_state_109_12;
				}
				return;
			__obf_state_109_7:
				((StorySceneManager)(this)).SwitchActor((num2), (GameObject)(oldActors[num2].go), (oldActors[num2].CharacterID), (AnimTransPlayableConfig)(null), (LookAtSettingScrpitableObject)(lookAtSettingScrpitableObject), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, ((triggerCutsceneChange ? ((byte)1) : ((byte)0))) != 0, ((oldActors[num2].isSignBoard ? ((byte)1) : ((byte)0))) != 0);
				goto IL_038a;
			__obf_state_109_15:
				{
					if ((UnityEngine.Object)(((CharacterPerformGraph)(characterPerformGraph)).Config) != (UnityEngine.Object)(null))
					{
						goto __obf_state_109_11;
					}
					goto IL_02fc;
				}
			IL_038a:
				goto __obf_state_109_3;
			IL_0327:
				goto __obf_state_109_9;
			IL_02fc:
				goto __obf_state_109_0;
			IL_00e0:
				goto __obf_state_109_6;
			IL_010f:
				goto __obf_state_109_10;
			IL_0308:
				goto __obf_state_109_19;
			IL_0242:
				goto __obf_state_109_13;


		}

		private void HoldCameraStateBeforClear()
		{
			GameObject gameObject4 = default;
			GameObject gameObject2 = default;
			GameObject gameObject = default;
			GameObject gameObject3 = default;
			CloneCameraState current = default;
			GameObject current2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					gameObject4 = new GameObject(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)9]);
					if (cloneCameraBuffer != null)
					{
						num = 3;
						break;
					}
					goto IL_03af;
				case 0:
					gameObject2 = ((StorySceneManager)(this)).GetCloneCameraGroup();
					gameObject = ((StorySceneManager)(this)).GetHangingGroup();
					gameObject3 = ((StorySceneManager)(this)).GetTargetGroup();
					if ((UnityEngine.Object)(gameObject2) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 4:
					if (((Transform)(((GameObject)(gameObject2)).transform)).childCount > 0)
					{
						num = 1;
						break;
					}
					return;
				case 5:
					if ((UnityEngine.Object)(stationTemplate.stationTemplate) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				default:
					if (stationTemplate != null)
					{
						num = 5;
						break;
					}
					return;
				case 3:
					{
						List<CloneCameraState>.Enumerator enumerator = cloneCameraBuffer.GetEnumerator();
						try
						{
							while (true)
							{
								switch (0)
								{
								default:
									if (!enumerator.MoveNext())
									{
										break;
									}
									num = 1;
									while (true)
									{
										switch (num)
										{
										default:
											current = enumerator.Current;
											if (current != null)
											{
												num = 2;
												continue;
											}
											break;
										case 2:
											if (current.hangingGarbage != null)
											{
												num = 3;
												continue;
											}
											break;
										case 3:
											if (current.relevantObject != null)
											{
												num = 0;
												continue;
											}
											break;
										case 0:
										{
											List<GameObject> list = new List<GameObject>(current.relevantObject);
											list.AddRange(((IEnumerable<GameObject>)(current.hangingGarbage)).Except((IEnumerable<GameObject>)(current.relevantObject)));
											current.hangingGarbage.Clear();
											current.hangingGarbage = list;
											List<GameObject>.Enumerator enumerator2 = current.hangingGarbage.GetEnumerator();
											try
											{
												while (true)
												{
													IL_026a:
													num = 0;
													while (true)
													{
														switch (num)
														{
														case 0:
															if (enumerator2.MoveNext())
															{
																num = 1;
																continue;
															}
															goto end_IL_01f9;
														case 2:
															((Transform)(((GameObject)(current2)).transform)).parent = (Transform)(((GameObject)(gameObject)).transform);
															break;
														default:
															current2 = enumerator2.Current;
															if ((UnityEngine.Object)(current2) != (UnityEngine.Object)(null))
															{
																num = 2;
																continue;
															}
															break;
														}
														goto IL_026a;
														continue;
														end_IL_01f9:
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
										}
										break;
									}
									continue;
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
						goto IL_03af;
					}
					IL_03af:
					num = 4;
									goto __obf_state_110_2;
					__obf_state_110_0:
						((Transform)(((GameObject)(gameObject3)).transform)).parent = (Transform)(((GameObject)(gameObject4)).transform);
						goto IL_0353;
					__obf_state_110_1:
						if ((UnityEngine.Object)(gameObject3) != (UnityEngine.Object)(null))
						{
							goto __obf_state_110_0;
						}
						goto IL_0353;
					__obf_state_110_3:
						((StorySceneManager)(this)).historysHolder.Add(gameObject4);
						return;
					__obf_state_110_default:
						((Transform)(((GameObject)(gameObject2)).transform)).parent = (Transform)(((GameObject)(gameObject4)).transform);
						if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
						{
							goto __obf_state_110_2;
						}
						goto IL_034a;
					__obf_state_110_2:
						{
							((Transform)(((GameObject)(gameObject)).transform)).parent = (Transform)(((GameObject)(gameObject4)).transform);
							goto IL_034a;
						}
					IL_034a:
						goto __obf_state_110_1;
					IL_0353:
						goto __obf_state_110_3;


				}
			}
		}

		private void CleanUpHistory()
		{
			int num = 1;
			Transform transform = default;
			List<GameObject> list = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((Transform)(transform)).childCount != 0)
					{
						goto IL_00f3;
					}
					goto IL_029d;
				case 8:
					((StorySceneManager)(this)).historysHolder.Remove(list[num3]);
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(list[num3]), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					list.Clear();
					num3 += 1;
					goto IL_019b;
				case 6:
					num = ((num2 >= ((StorySceneManager)(this)).historysHolder.Count) ? 12 : 10);
					break;
				case 9:
					list.Add(((StorySceneManager)(this)).historysHolder[num2]);
					goto IL_01fc;
				default:
					if (((StorySceneManager)(this)).historysHolder != null)
					{
						num = 2;
						break;
					}
					return;
				case 10:
					num = ((!(UnityEngine.Object)(((StorySceneManager)(this)).historysHolder[num2]) == (UnityEngine.Object)(null)) ? 13 : 9);
					break;
				case 2:
					if (((StorySceneManager)(this)).historysHolder.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						break;
					}
					return;
				case 0:
					if (!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						goto IL_01fc;
					}
					goto IL_029d;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0291;
				case 11:
					if (num3 < list.Count)
					{
						num = 8;
						break;
					}
					return;
				case 12:
					num3 = 0;
					goto IL_019b;
				case 4:
					list = new List<GameObject>();
					num2 = 0;
					goto IL_0291;
				case 13:
					transform = ((Transform)(((GameObject)(((StorySceneManager)(this)).historysHolder[num2])).transform)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)3]));
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_00f3;
				case 7:
					{
						list.Add(((StorySceneManager)(this)).historysHolder[num2]);
						goto IL_01fc;
					}
					IL_00f3:
					num = 0;
					break;
					IL_0291:
					num = 6;
					break;
					IL_029d:
					num = 7;
					break;
					IL_019b:
					num = 11;
					break;
					IL_01fc:
					num = 3;
					break;
				}
			}
		}

		public void CleanUpRuntimeDataRelevantToStationTemplate()
		{
			int num = 11;
			object obj2 = default;
			int num3 = default;
			int num4 = default;
			int num2 = default;
			ActorSlotInfo actorSlotInfo = default;
			while (true)
			{
				object obj;
				int num5;
				switch (num)
				{
				case 13:
					if ((UnityEngine.Object)(obj2) != (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					goto IL_0150;
				case 16:
					if ((UnityEngine.Object)(stationTemplate.stationTemplate) != (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					goto IL_00a5;
				case 14:
					num3 = num4;
					num2 = 0;
					goto IL_0061;
				case 6:
				{
					ActorSlotInfo actorSlotInfo2 = actorSlots[num2];
					if (actorSlotInfo2 == null)
					{
						actorSlotInfo = actorSlotInfo2;
						num = 10;
					}
					else
					{
						actorSlotInfo = actorSlotInfo2;
						num = 0;
					}
					break;
				}
				case 1:
					if (logicCameraGroups != null)
					{
						num = 5;
						break;
					}
					goto IL_01c6;
				case 4:
					actorSlots.Clear();
					goto IL_016b;
				case 12:
					StorySceneManager.NotifyActorUnbindingFromStationSlot((num3), (num2), (GameObject)(actorSlots[num2].actor));
					goto IL_0150;
				case 10:
					obj = null;
					goto IL_0252;
				case 9:
					num5 = stationTemplate.ID;
					goto IL_022c;
				case 2:
					if (stationTemplate != null)
					{
						num = 9;
						break;
					}
					num5 = -1;
					goto IL_022c;
				case 7:
					if (stationTemplate != null)
					{
						num = 16;
						break;
					}
					goto IL_00a5;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0061;
				case 17:
					num = ((num2 >= actorSlots.Count) ? 4 : 6);
					break;
				default:
					if (actorSlots != null)
					{
						num = 2;
						break;
					}
					goto IL_016b;
				case 0:
					obj = actorSlotInfo.actor;
					goto IL_0252;
				case 5:
					logicCameraGroups.Clear();
					goto IL_01c6;
				case 15:
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(stationTemplate.stationTemplate), (((byte)(0))) != 0);
					goto IL_00a5;
				case 8:
					{
						stationTemplate = null;
						return;
					}
					IL_00a5:
					num = 8;
					break;
					IL_0061:
					num = 17;
					break;
					IL_022c:
					num4 = num5;
					num = 14;
					break;
					IL_0252:
					obj2 = obj;
					num = 13;
					break;
					IL_016b:
					num = 1;
					break;
					IL_0150:
					num = 3;
					break;
					IL_01c6:
					num = 7;
					break;
				}
			}
		}

		private void CleanUpActorInSlotHard(int slotIndex)
		{
			int num2 = default;
					goto __obf_state_111_default;
			__obf_state_111_11:
				actorSlots[slotIndex].initBoneCacheMap.Clear();
				goto IL_033d;
			__obf_state_111_8:
				num2 = 0;
				goto IL_00a5;
			__obf_state_111_6:
				if (actorSlots[slotIndex].boneCacheMap != null)
				{
					goto __obf_state_111_17;
				}
				goto IL_0270;
			__obf_state_111_18:
				if (actorSlots[slotIndex].initBoneCacheMap != null)
				{
					goto __obf_state_111_11;
				}
				goto IL_033d;
			__obf_state_111_14:
				if ((UnityEngine.Object)(actorSlots[slotIndex].initBoneTree) != (UnityEngine.Object)(null))
				{
					goto __obf_state_111_9;
				}
				goto IL_0081;
			__obf_state_111_10:
				if (slotIndex >= 0)
				{
					goto __obf_state_111_13;
				}
				return;
			__obf_state_111_12:
				if (actorSlots[slotIndex].relativeLogicCameraGroupSlogTag != null)
				{
					goto __obf_state_111_5;
				}
				goto IL_036b;
			__obf_state_111_default:
				if (actorSlots == null)
				{
					return;
				}
				goto __obf_state_111_15;
			__obf_state_111_9:
				StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(actorSlots[slotIndex].initBoneTree), (((byte)(0))) != 0);
				goto IL_0081;
			__obf_state_111_1:
				actorSlots[slotIndex].initPoseHanging.Clear();
				goto IL_00ec;
			__obf_state_111_15:
				if (slotIndex >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_111_7;
				}
				return;
			__obf_state_111_13:
				if (slotIndex <= actorSlots.Count)
				{
					goto __obf_state_111_16;
				}
				return;
			__obf_state_111_5:
				actorSlots[slotIndex].relativeLogicCameraGroupSlogTag.Clear();
				goto IL_036b;
			__obf_state_111_2:
				if (actorSlots[slotIndex].initPoseHanging != null)
				{
					goto __obf_state_111_1;
				}
				goto IL_00ec;
			__obf_state_111_17:
				actorSlots[slotIndex].boneCacheMap.Clear();
				goto IL_0270;
			__obf_state_111_0:
				StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(((UnityEngine.Component)(((Transform)(((GameObject)(actorSlots[slotIndex].slot)).transform)).GetChild((num2)))).gameObject), (((byte)(0))) != 0);
				num2 = ExprUtility.Add((num2), (1));
				goto IL_00a5;
			__obf_state_111_3:
				if (num2 < ((Transform)(((GameObject)(actorSlots[slotIndex].slot)).transform)).childCount)
				{
					goto __obf_state_111_0;
				}
				return;
			__obf_state_111_7:
				if (slotIndex < actorSlots.Count)
				{
					goto __obf_state_111_6;
				}
				return;
			__obf_state_111_16:
				{
					if ((UnityEngine.Object)(actorSlots[slotIndex].slot) != (UnityEngine.Object)(null))
					{
						goto __obf_state_111_8;
					}
					return;
				}
			IL_00a5:
				goto __obf_state_111_3;
			IL_0081:
				goto __obf_state_111_10;
			IL_00ec:
				goto __obf_state_111_14;
			IL_033d:
				goto __obf_state_111_2;
			IL_0270:
				goto __obf_state_111_12;
			IL_036b:
				goto __obf_state_111_18;


		}

		private unsafe ActorSlotSignUpInfo CleanUpActorInSlotSoft(int slotIndex, bool maintainCameraPerformance, bool resetSession, bool destroyInitPose)
		{
			int num = 7;
			Dictionary<string, Transform> dictionary = default;
			GameObject gameObject2 = default;
			Dictionary<string, Transform> dictionary2 = default;
			ActorSlotInfo actorSlotInfo = default;
			List<string> list = default;
			object obj = default;
			Transform current = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 13:
					dictionary.Clear();
					goto case 4;
				case 10:
					if (maintainCameraPerformance)
					{
						num = 15;
						continue;
					}
					break;
				case 16:
					obj2 = null;
					goto IL_0211;
				case 5:
					obj2 = ((GameObject)(gameObject2)).transform;
					goto IL_0211;
				case 6:
					dictionary2.Clear();
					goto case 10;
				case 11:
				{
					actorSlotInfo = actorSlots[slotIndex];
					Dictionary<string, Transform> boneCacheMap = actorSlotInfo.boneCacheMap;
					if (boneCacheMap == null)
					{
						dictionary = boneCacheMap;
						num = 4;
					}
					else
					{
						dictionary = boneCacheMap;
						num = 13;
					}
					continue;
				}
				case 15:
					if (actorSlotInfo.initPoseHanging != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					if (slotIndex >= actorSlots.Count)
					{
						goto IL_0183;
					}
					num = 11;
					continue;
				case 8:
				{
					Dictionary<string, Transform> initBoneCacheMap = actorSlotInfo.initBoneCacheMap;
					if (initBoneCacheMap == null)
					{
						dictionary2 = initBoneCacheMap;
						num = 10;
					}
					else
					{
						dictionary2 = initBoneCacheMap;
						num = 6;
					}
					continue;
				}
				case 4:
					num = 0;
					continue;
				case 9:
					list.Clear();
					goto case 12;
				case 0:
				{
					List<string> relativeLogicCameraGroupSlogTag = actorSlotInfo.relativeLogicCameraGroupSlogTag;
					if (relativeLogicCameraGroupSlogTag == null)
					{
						list = relativeLogicCameraGroupSlogTag;
						num = 12;
					}
					else
					{
						list = relativeLogicCameraGroupSlogTag;
						num = 9;
					}
					continue;
				}
				case 1:
					if (slotIndex >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						continue;
					}
					goto IL_0183;
				case 12:
					num = 8;
					continue;
				default:
					if (actorSlots != null)
					{
						num = 1;
						continue;
					}
					goto IL_0183;
				case 2:
				{
					GameObject gameObject = ((StorySceneManager)(this)).GetHangingGroup();
					if ((object)gameObject == null)
					{
						gameObject2 = gameObject;
						num = 16;
					}
					else
					{
						gameObject2 = gameObject;
						num = 5;
					}
					continue;
				}
				case 14:
					{
						Transform transform = (Transform)obj;
						List<Transform>.Enumerator enumerator = actorSlotInfo.initPoseHanging.GetEnumerator();
						try
						{
							while (true)
							{
								IL_02b6:
								num = 0;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
										{
											num = 1;
											continue;
										}
										break;
									case 2:
										((Transform)(current)).parent = (Transform)(transform);
										break;
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0239;
										}
										num = 3;
										continue;
									case 1:
										if (((StorySceneManager)(this)).CheckHangingIsUsing((GameObject)(((UnityEngine.Component)(current)).gameObject)))
										{
											num = 2;
											continue;
										}
										break;
									}
									goto IL_02b6;
									continue;
									end_IL_0239:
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
						break;
					}
					IL_0183:
					return null;
					IL_0211:
					obj = obj2;
					num = 14;
					continue;
				}
				break;
			}
			num = 24;
			GameObject actor = default;
			CharacterPerformMaster characterPerformMaster = default;
			Func<Transform> func = default;
			ActorSlotSignUpInfo result = default;
			List<Transform> list2 = default;
			int num6 = default;
			Transform transform3 = default;
			int num5 = default;
			int num2 = default;
			Transform transform2 = default;
			object obj4 = default;
			while (true)
			{
				int num3;
				int num4;
				object obj3;
				switch (num)
				{
				case 7:
					if (((GameObject)(actor)).TryGetComponent(out *(CharacterPerformMaster*)((UIntPtr)(&characterPerformMaster))))
					{
						num = 23;
						continue;
					}
					goto IL_071e;
				case 3:
					actor = actorSlotInfo.actor;
					if ((UnityEngine.Object)(actor) == (UnityEngine.Object)(null))
					{
						return null;
					}
					num = 20;
					continue;
				case 21:
				{
					Func<Transform> func2 = StoryFlowParentManager.GetActorParentOverwrite;
					if (func2 == null)
					{
						func = func2;
						num = 19;
					}
					else
					{
						func = func2;
						num = 10;
					}
					continue;
				}
				case 27:
					num3 = stationTemplate.ID;
					goto IL_0814;
				case 2:
					num4 = 0;
					goto IL_0822;
				case 15:
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(actorSlotInfo.initBoneTree), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_03ca;
				case 0:
					result = new ActorSlotSignUpInfo
					{
						go = actor,
						CharacterID = actorSlotInfo.characterID,
						slotIndex = -1
					};
					actorSlotInfo.actor = null;
					num = (resetSession ? 25 : 7);
					continue;
				case 11:
					list2.Clear();
					goto case 13;
				case 16:
					StorySceneManager.NotifyActorUnbindingFromStationSlot((num6), (slotIndex), (GameObject)(actor));
					transform3 = ((Transform)(((GameObject)(actor)).transform)).parent;
					num = ((!(UnityEngine.Object)(transform3) != (UnityEngine.Object)(null)) ? 2 : 14);
					continue;
				case 13:
					num = 3;
					continue;
				case 26:
				{
					List<Transform> initPoseHanging = actorSlotInfo.initPoseHanging;
					if (initPoseHanging == null)
					{
						list2 = initPoseHanging;
						num = 13;
					}
					else
					{
						list2 = initPoseHanging;
						num = 11;
					}
					continue;
				}
				case 23:
					if (((CharacterPerformMaster)(characterPerformMaster)).canNextClearRecordRootmotion)
					{
						num = 5;
						continue;
					}
					goto IL_03d6;
				case 25:
					StoryFlowActorLifecycle.EndSession((GameObject)(actor));
					goto IL_071e;
				case 5:
				{
					((CharacterPerformMaster)(characterPerformMaster)).TriggerRecordRootmotion((((Transform)(((GameObject)(actor)).transform)).position), (((Transform)(((GameObject)(actor)).transform)).rotation));
					string text = ((UnityEngine.Object)(actor)).name;
					Vector3 vector = ((Transform)(((GameObject)(actor)).transform)).position;
					StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(text), (string)(" 清出槽位记录位姿，供跨剧情延续分支恢复 pos="), (string)(((Vector3*)((nint)(&vector)))->ToString((string)("F3"))))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((CharacterPerformMaster)(characterPerformMaster)).canNextClearRecordRootmotion = (((byte)(0))) != 0;
					goto IL_03d6;
				}
				case 9:
					((StorySceneManager)(this)).TakeBackInitPose((slotIndex));
					goto IL_03ca;
				case 19:
					obj3 = null;
					goto IL_084c;
				case 6:
					if (num5 == 0)
					{
						num = 21;
						continue;
					}
					goto IL_0704;
				case 17:
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(((UnityEngine.Component)(((Transform)(((GameObject)(actorSlotInfo.slot)).transform)).GetChild((num2)))).gameObject), (((byte)(0))) != 0);
					num2 += 1;
					goto IL_0658;
				default:
					if ((UnityEngine.Object)(actorSlotInfo.initBoneTree) != (UnityEngine.Object)(null))
					{
						num = (destroyInitPose ? 15 : 9);
						continue;
					}
					goto IL_03ca;
				case 12:
					transform2 = (Transform)obj4;
					if ((UnityEngine.Object)(transform2) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					goto IL_0704;
				case 8:
					if (num2 >= ((Transform)(((GameObject)(actorSlotInfo.slot)).transform)).childCount)
					{
						break;
					}
					num = 17;
					continue;
				case 14:
					num4 = (((UnityEngine.Object)(transform3)).name.EndsWith("Pool") ? 1 : 0);
					goto IL_0822;
				case 4:
					((Transform)(((GameObject)(actor)).transform)).SetParent((Transform)(transform2), (((byte)(1))) != 0);
					goto IL_0704;
				case 10:
					obj3 = func();
					goto IL_084c;
				case 20:
					if (stationTemplate != null)
					{
						num = 27;
						continue;
					}
					num3 = -1;
					goto IL_0814;
				case 22:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0658;
				case 1:
					if ((UnityEngine.Object)(actorSlotInfo.slot) != (UnityEngine.Object)(null))
					{
						num = 22;
						continue;
					}
					break;
				case 18:
					{
						characterPerformMaster.FreezeAnimTrans = (byte)(0) != 0;
						goto IL_071e;
					}
					IL_071e:
					num = 1;
					continue;
					IL_03ca:
					num = 26;
					continue;
					IL_0658:
					num = 8;
					continue;
					IL_0704:
					num = 0;
					continue;
					IL_084c:
					obj4 = obj3;
					num = 12;
					continue;
					IL_0822:
					num5 = num4;
					num = 6;
					continue;
					IL_03d6:
					num = 18;
					continue;
					IL_0814:
					num6 = num3;
					num = 16;
					continue;
				}
				break;
			}
			return result;
		}

		private bool CheckHangingIsUsing(GameObject targetHanging)
		{
			int num = 2;
			CloneCameraState current = default;
			CinemachineVirtualCamera cinemachineVirtualCamera = default;
			int num2 = default;
			CinemachineTargetGroup.Target[] targets = default;
			CinemachineTargetGroup.Target target2 = default;
			CinemachineTargetGroup.Target target = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(targetHanging) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					if (cloneCameraBuffer != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
				{
					List<CloneCameraState>.Enumerator enumerator = cloneCameraBuffer.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0445:
							num = 15;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 16;
										continue;
									}
									break;
								case 7:
									if ((UnityEngine.Object)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt) != (UnityEngine.Object)(null))
									{
										num = 25;
										continue;
									}
									break;
								case 3:
									if ((UnityEngine.Object)(((Transform)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt)).parent) != (UnityEngine.Object)(null))
									{
										num = 8;
										continue;
									}
									break;
								case 19:
									if ((UnityEngine.Object)(((Transform)(((Transform)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Follow)).parent)).parent) != (UnityEngine.Object)(null))
									{
										num = 9;
										continue;
									}
									goto IL_010b;
								case 15:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_006f;
								case 0:
									return (byte)(1) != 0;
								case 21:
									if (num2 >= targets.Length)
									{
										break;
									}
									num = 28;
									continue;
								case 2:
									if ((UnityEngine.Object)(((UnityEngine.Component)(((Transform)(((Transform)(target2.target)).parent)).parent)).gameObject) == (UnityEngine.Object)(targetHanging))
									{
										num = 0;
										continue;
									}
									goto IL_04c9;
								case 24:
									num = ((UnityEngine.Object)(((UnityEngine.Component)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Follow)).GetComponent<CinemachineTargetGroup>()) != (UnityEngine.Object)(null) ? 13 : 23);
									continue;
								case 12:
									if ((UnityEngine.Object)(((UnityEngine.Component)(((Transform)(((Transform)(target.target)).parent)).parent)).gameObject) == (UnityEngine.Object)(targetHanging))
									{
										num = 22;
										continue;
									}
									goto IL_00ff;
								case 20:
									return (byte)(1) != 0;
								case 17:
									if ((UnityEngine.Object)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Follow) != (UnityEngine.Object)(null))
									{
										num = 24;
										continue;
									}
									goto IL_010b;
								case 25:
									num = ((!(UnityEngine.Object)(((UnityEngine.Component)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt)).GetComponent<CinemachineTargetGroup>()) != (UnityEngine.Object)(null)) ? 3 : 18);
									continue;
								case 10:
									num2 += 1;
									goto IL_0334;
								case 13:
									targets = ((UnityEngine.Component)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Follow)).GetComponent<CinemachineTargetGroup>().m_Targets;
									num2 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_036a;
								case 18:
									targets = ((UnityEngine.Component)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt)).GetComponent<CinemachineTargetGroup>().m_Targets;
									num2 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_0334;
								case 26:
									if ((UnityEngine.Object)(((Transform)(((Transform)(target.target)).parent)).parent) != (UnityEngine.Object)(null))
									{
										num = 12;
										continue;
									}
									goto IL_00ff;
								case 11:
									if (num2 >= targets.Length)
									{
										goto IL_010b;
									}
									num = 5;
									continue;
								case 4:
									if ((UnityEngine.Object)(((Transform)(((Transform)(target2.target)).parent)).parent) != (UnityEngine.Object)(null))
									{
										num = 2;
										continue;
									}
									goto IL_04c9;
								case 16:
									cinemachineVirtualCamera = ((GameObject)(current.cloneCamera)).GetComponent<CinemachineVirtualCamera>();
									if ((UnityEngine.Object)(cinemachineVirtualCamera) != (UnityEngine.Object)(null))
									{
										num = 17;
										continue;
									}
									break;
								case 28:
									target = targets[num2];
									if ((UnityEngine.Object)(((Transform)(target.target)).parent) != (UnityEngine.Object)(null))
									{
										num = 26;
										continue;
									}
									goto IL_00ff;
								case 23:
									if ((UnityEngine.Object)(((Transform)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Follow)).parent) != (UnityEngine.Object)(null))
									{
										num = 19;
										continue;
									}
									goto IL_010b;
								case 14:
									if ((UnityEngine.Object)(((UnityEngine.Component)(((Transform)(((Transform)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt)).parent)).parent)).gameObject) == (UnityEngine.Object)(targetHanging))
									{
										num = 20;
										continue;
									}
									break;
								case 5:
									target2 = targets[num2];
									if ((UnityEngine.Object)(((Transform)(target2.target)).parent) != (UnityEngine.Object)(null))
									{
										num = 4;
										continue;
									}
									goto IL_04c9;
								case 27:
									num2 += 1;
									goto IL_036a;
								case 9:
									if ((UnityEngine.Object)(((UnityEngine.Component)(((Transform)(((Transform)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Follow)).parent)).parent)).gameObject) == (UnityEngine.Object)(targetHanging))
									{
										num = 6;
										continue;
									}
									goto IL_010b;
								case 8:
									if ((UnityEngine.Object)(((Transform)(((Transform)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt)).parent)).parent) != (UnityEngine.Object)(null))
									{
										num = 14;
										continue;
									}
									break;
								case 22:
									return (byte)(1) != 0;
								case 6:
									{
										return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									}
									IL_00ff:
									num = 10;
									continue;
									IL_010b:
									num = 7;
									continue;
									IL_04c9:
									num = 27;
									continue;
									IL_036a:
									num = 11;
									continue;
									IL_0334:
									num = 21;
									continue;
								}
								goto IL_0445;
								continue;
								end_IL_006f:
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
					break;
				}
				}
				break;
			}
			return 0 switch
			{
				_ => (byte)(0) != 0, 
			};
		}

		private void GenerateNewStationTemplate(GameObject templateObject, int templateID, StationTemplateType type)
		{
					goto __obf_state_112_default;
			__obf_state_112_0:
				if (((StorySceneManager)(this)).RegisterStationTemplate((GameObject)(templateObject), (templateID), (StationTemplateType)((int)type)))
				{
					goto __obf_state_112_1;
				}
				return;
			__obf_state_112_1:
				{
					Transform transform = ((GameObject)(((StorySceneManager)(this)).GetActorGroup())).transform;
					((StorySceneManager)(this)).CollectTemplateActorSlot((Transform)(transform));
					((StorySceneManager)(this)).SignUpRelevantCameraGroup();
					((StorySceneManager)(this)).RegisterDerivativeCameraGroups((templateID), (actorSlots.Count));
					return;
				}
			__obf_state_112_default:
				if (!(UnityEngine.Object)(templateObject) == (UnityEngine.Object)(null))
				{
					goto __obf_state_112_0;
				}
				return;


		}

		private bool RegisterStationTemplate(GameObject newStationTemplate, int templateID, StationTemplateType type)
		{
			int num = 18;
			int num4 = default;
			GameObject gameObject = default;
			int num3 = default;
			string targetSlotsTag = default;
			List<int> list3 = default;
			Transform transform = default;
			bool flag = default;
			LogicCameraGroupInfo logicCameraGroupInfo6 = default;
			LogicCameraGroupInfo logicCameraGroupInfo4 = default;
			List<LogicCameraGroupInfo> list5 = default;
			GameObject gameObject2 = default;
			Transform transform2 = default;
			int num2 = default;
			List<LogicCameraGroupInfo> list2 = default;
			LogicCameraGroupInfo logicCameraGroupInfo = default;
			LogicCameraGroupInfo logicCameraGroupInfo2 = default;
			object cameraSource = default;
			while (true)
			{
				List<LogicCameraGroupInfo> list4;
				LogicCameraGroupInfo logicCameraGroupInfo3;
				LogicCameraGroupInfo logicCameraGroupInfo5;
				object obj;
				switch (num)
				{
				default:
					num = ((!(UnityEngine.Object)(newStationTemplate) == (UnityEngine.Object)(null)) ? 24 : 9);
					break;
				case 0:
					num = ((num4 == StorySceneToolsKit.GetSlotCountByStationTemplateType((StationTemplateType)((int)type))) ? 3 : 21);
					break;
				case 24:
					((Transform)(((GameObject)(newStationTemplate)).transform)).parent = (Transform)(((UnityEngine.Component)(this)).transform);
					((GameObject)(newStationTemplate)).ResetLocalTransform();
					stationTemplate = new StationTemplateInfo
					{
						stationTemplate = newStationTemplate,
						ID = templateID,
						type = type
					};
					((StorySceneManager)(this)).GenerateRuntimeGroups();
					gameObject = ((StorySceneManager)(this)).GetCameraGroup();
					num = ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null) ? 5 : 13);
					break;
				case 13:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 22:
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_035a;
				case 7:
				{
					List<LogicCameraGroupInfo> list6 = logicCameraGroups;
					LogicCameraGroupInfo logicCameraGroupInfo7 = new LogicCameraGroupInfo
					{
						targetSlotsTag = targetSlotsTag,
						targetSlotIndex = list3,
						templateID = templateID,
						subGroupIndex = num3,
						groupGameObject = ((UnityEngine.Component)(transform)).gameObject
					};
					if (!flag)
					{
						logicCameraGroupInfo6 = logicCameraGroupInfo7;
						logicCameraGroupInfo4 = logicCameraGroupInfo7;
						list5 = list6;
						num = 2;
					}
					else
					{
						logicCameraGroupInfo6 = logicCameraGroupInfo7;
						logicCameraGroupInfo4 = logicCameraGroupInfo7;
						list5 = list6;
						num = 11;
					}
					break;
				}
				case 9:
					return (byte)(0) != 0;
				case 16:
					gameObject2 = ((StorySceneManager)(this)).GetActorGroup();
					num = ((!(UnityEngine.Object)(gameObject2) != (UnityEngine.Object)(null)) ? 6 : 15);
					break;
				case 21:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 20:
					StorySceneManager.StandardizeSceneCameras((Transform)(transform));
					goto IL_02f7;
				case 4:
					return (byte)(0) != 0;
				case 3:
					num = ((num4 < 0) ? 4 : 23);
					break;
				case 1:
					num = ((num3 < ((Transform)(transform2)).childCount) ? 8 : 10);
					break;
				case 5:
					transform2 = ((GameObject)(gameObject)).transform;
					num = 16;
					break;
				case 19:
					num = ((num2 >= num4) ? 14 : 17);
					break;
				case 11:
					list4 = list5;
					logicCameraGroupInfo3 = logicCameraGroupInfo4;
					logicCameraGroupInfo5 = logicCameraGroupInfo6;
					obj = transform;
					goto IL_046b;
				case 15:
					num4 = ((Transform)(((GameObject)(gameObject2)).transform)).childCount;
					num = 0;
					break;
				case 2:
					list4 = list5;
					logicCameraGroupInfo3 = logicCameraGroupInfo4;
					logicCameraGroupInfo5 = logicCameraGroupInfo6;
					obj = null;
					goto IL_046b;
				case 8:
					transform = ((Transform)(transform2)).GetChild((num3));
					if (((UnityEngine.Object)(transform)).name == StationTemplateDataCollector.namingConvention[(NamingConventionTypes)5])
					{
						goto IL_02ba;
					}
					if (flag)
					{
						num = 20;
						break;
					}
					goto IL_02f7;
				case 14:
					targetSlotsTag = StorySceneToolsKit.GetTargetTag((List<int>)(list3));
					flag = (Application.isPlaying ? 1 : 0) == 0;
					num3 = 0;
					goto IL_035a;
				case 23:
					list3 = new List<int>();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0166;
				case 17:
					list3.Add(num2);
					num2 += 1;
					goto IL_0166;
				case 12:
				{
					List<LogicCameraGroupInfo> list = list2;
					LogicCameraGroupInfo item = logicCameraGroupInfo;
					logicCameraGroupInfo2.cameraSource = (Transform)cameraSource;
					list.Add(item);
					goto IL_02ba;
				}
				case 10:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0166:
					num = 19;
					break;
					IL_02ba:
					num = 22;
					break;
					IL_046b:
					cameraSource = obj;
					logicCameraGroupInfo2 = logicCameraGroupInfo5;
					logicCameraGroupInfo = logicCameraGroupInfo3;
					list2 = list4;
					num = 12;
					break;
					IL_035a:
					num = 1;
					break;
					IL_02f7:
					num = 7;
					break;
				}
			}
		}

		private void GenerateRuntimeGroups()
		{
			int num = 1;
			GameObject gameObject = default;
			NamingConventionTypes current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if ((UnityEngine.Object)(stationTemplate.stationTemplate) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				default:
					if (stationTemplate != null)
					{
						num = 2;
						break;
					}
					return;
				case 0:
				{
					List<NamingConventionTypes>.Enumerator enumerator = groupList.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 3;
									continue;
								case 2:
									((GameObject)(gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
									break;
								case 1:
									gameObject = new GameObject(StationTemplateDataCollector.namingConvention[current]);
									((Transform)(((GameObject)(gameObject)).transform)).parent = (Transform)(((GameObject)(stationTemplate.stationTemplate)).transform);
									((GameObject)(gameObject)).ResetLocalTransform();
									if (current == (NamingConventionTypes)8)
									{
										num = 2;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									if (!(UnityEngine.Object)(((Transform)(((GameObject)(stationTemplate.stationTemplate)).transform)).Find((string)(StationTemplateDataCollector.namingConvention[current]))))
									{
										num = 1;
										continue;
									}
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

		private void CollectTemplateActorSlot(Transform actorGroup)
		{
			int num3 = default;
			ActorSlotInfo value = default;
			int num2 = default;
					goto __obf_state_113_default;
			__obf_state_113_2:
				actorSlots[num3] = value;
				goto IL_0091;
			__obf_state_113_1:
				num2 += 1;
				goto IL_011a;
			__obf_state_113_0:
				if (num2 >= ((Transform)(actorGroup)).childCount)
				{
					return;
				}
				goto __obf_state_113_3;
			__obf_state_113_default:
				((IList<ActorSlotInfo>)(actorSlots)).SetLength((((Transform)(actorGroup)).childCount));
				num2 = 0;
				goto IL_011a;
			__obf_state_113_3:
				{
					value = new ActorSlotInfo
					{
						slot = ((UnityEngine.Component)(((Transform)(actorGroup)).GetChild((num2)))).gameObject,
						actor = null,
						relativeLogicCameraGroupSlogTag = new List<string>(),
						boneCacheMap = new Dictionary<string, Transform>()
					};
					num3 = StorySceneToolsKit.GetSlotIndexByStringName((string)(((UnityEngine.Object)(((Transform)(actorGroup)).GetChild((num2)))).name));
					if (num3 >= 0)
					{
						goto __obf_state_113_2;
					}
					goto IL_0091;
				}
			IL_0091:
				goto __obf_state_113_1;
			IL_011a:
				goto __obf_state_113_0;


		}

		private void SignUpRelevantCameraGroup()
		{
			int num = 1;
			int num2 = default;
			Func<LogicCameraGroupInfo, string> func = default;
			List<LogicCameraGroupInfo> list = default;
			ActorSlotInfo actorSlotInfo = default;
			while (true)
			{
				ActorSlotInfo actorSlotInfo2;
				List<LogicCameraGroupInfo> list2;
				Func<LogicCameraGroupInfo, string> func2;
				switch (num)
				{
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_005e;
				case 4:
					actorSlotInfo2 = actorSlots[num2];
					list2 = ((StorySceneManager)(this)).AnalysisRelevantCameraGroup((num2));
					func2 = <>c.<>9__89_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						actorSlotInfo = actorSlotInfo2;
						num = 0;
						continue;
					}
					break;
				case 0:
					actorSlotInfo2 = actorSlotInfo;
					list2 = list;
					func2 = (<>c.<>9__89_0 = (LogicCameraGroupInfo x) => x.targetSlotsTag);
					break;
				case 2:
					if (num2 >= actorSlots.Count)
					{
						return;
					}
					num = 4;
					continue;
				case 3:
					{
						actorSlotInfo.relativeLogicCameraGroupSlogTag = ((IEnumerable<string>)(((IEnumerable<LogicCameraGroupInfo>)(list)).Select((Func<LogicCameraGroupInfo, string>)(func)))).ToList();
						num2 += 1;
						goto IL_005e;
					}
					IL_005e:
					num = 2;
					continue;
				}
				func = func2;
				list = list2;
				actorSlotInfo = actorSlotInfo2;
				num = 3;
			}
		}

		private static void StandardizeSceneCameras(Transform group)
		{
			int num = 6;
			Transform transform = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!(UnityEngine.Object)(((UnityEngine.Component)(transform)).GetComponent<CinemachineVirtualCamera>()) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0117;
				case 4:
					StoryFlowCameraTools.StandardizeCamera((GameObject)(((UnityEngine.Component)(transform)).gameObject));
					((GameObject)(((UnityEngine.Component)(transform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0117;
				case 7:
					if (num2 < 0)
					{
						return;
					}
					num = 2;
					break;
				default:
					num2 = ((Transform)(group)).childCount - (1);
					goto IL_00ea;
				case 3:
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(((UnityEngine.Component)(transform)).gameObject), (((byte)(0))) != 0);
					goto IL_0117;
				case 1:
					num = (StoryFlowCameraTools.IsCloneCamera((string)(((UnityEngine.Object)(transform)).name)) ? 3 : 0);
					break;
				case 5:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00ea;
				case 2:
					{
						transform = ((Transform)(group)).GetChild((num2));
						if (StoryFlowCameraTools.IsCamera((string)(((UnityEngine.Object)(transform)).name)))
						{
							num = 1;
							break;
						}
						goto IL_0117;
					}
					IL_0117:
					num = 5;
					break;
					IL_00ea:
					num = 7;
					break;
				}
			}
		}

		private unsafe bool RegisterActor(int slotIndex, GameObject actor, int characterID, bool instantiate, out Vector3 initWorldPosition, out Quaternion initWorldRotation)
		{
			int num = 0;
			ActorSlotInfo actorSlotInfo2 = default;
			List<LogicCameraGroupInfo> list2 = default;
			Action<int, int, GameObject, GameObject> action = default;
			int arg = default;
			BoxCollider boxCollider = default;
			Func<LogicCameraGroupInfo, string> func2 = default;
			int num3 = default;
			while (true)
			{
				ActorSlotInfo actorSlotInfo;
				List<LogicCameraGroupInfo> list;
				Func<LogicCameraGroupInfo, string> func;
				int num2;
				switch (num)
				{
				case 9:
					actorSlotInfo = actorSlotInfo2;
					list = list2;
					func = (<>c.<>9__91_0 = (LogicCameraGroupInfo x) => x.targetSlotsTag);
					goto IL_04ad;
				case 3:
					actorSlots[slotIndex].actor = actor;
					initWorldPosition = ((Transform)(((GameObject)(actor)).transform)).position;
					initWorldRotation = ((Transform)(((GameObject)(actor)).transform)).rotation;
					((Transform)(((GameObject)(actor)).transform)).parent = (Transform)(((GameObject)(actorSlots[slotIndex].slot)).transform);
					((Transform)(((GameObject)(actor)).transform)).localPosition = (new Vector3(1913848805, 1913848805, 1913848805));
					((Transform)(((GameObject)(actor)).transform)).localRotation = (Quaternion.identity);
					((Transform)(((GameObject)(actor)).transform)).localScale = (Vector3.one);
					StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(actor)).name), (string)(" RegisterActor 挂槽归零 槽"), (slotIndex), (string)(" 归零前="), (string)(((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref initWorldPosition)))->ToString((string)("F3"))))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_020d;
				case 10:
					action(arg, slotIndex, actorSlots[slotIndex].slot, actorSlots[slotIndex].actor);
					goto case 7;
				case 16:
					if (slotIndex >= 0)
					{
						num = 4;
						break;
					}
					goto IL_045b;
				case 8:
					if ((UnityEngine.Object)(actorSlots[slotIndex].slot) != (UnityEngine.Object)(null))
					{
						num = 17;
						break;
					}
					goto IL_045b;
				case 1:
				{
					GameObject gameObject = UnityEngine.Object.Instantiate((GameObject)(actor), (Transform)(((GameObject)(actorSlots[slotIndex].slot)).transform));
					actorSlots[slotIndex].actor = gameObject;
					initWorldPosition = ((Transform)(((GameObject)(gameObject)).transform)).position;
					initWorldRotation = ((Transform)(((GameObject)(gameObject)).transform)).rotation;
					goto IL_020d;
				}
				case 6:
					((Collider)(boxCollider)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					((Collider)(boxCollider)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					goto IL_03ce;
				case 2:
					actorSlotInfo2.relativeLogicCameraGroupSlogTag = ((IEnumerable<string>)(((IEnumerable<LogicCameraGroupInfo>)(list2)).Select((Func<LogicCameraGroupInfo, string>)(func2)))).ToList();
					actorSlots[slotIndex].boneCacheMap = new Dictionary<string, Transform>();
					actorSlots[slotIndex].initBoneCacheMap = new Dictionary<string, Transform>();
					actorSlots[slotIndex].initPoseHanging = new List<Transform>();
					boxCollider = ((GameObject)(actor)).GetComponent<BoxCollider>();
					if ((UnityEngine.Object)(boxCollider) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_03ce;
				case 15:
					if (stationTemplate == null)
					{
						num2 = -1;
						goto IL_04be;
					}
					num = 12;
					break;
				default:
					if (actorSlots != null)
					{
						num = 16;
						break;
					}
					goto IL_045b;
				case 5:
				{
					arg = num3;
					Action<int, int, GameObject, GameObject> actorBoundToStationSlot = ActorBoundToStationSlot;
					if (actorBoundToStationSlot == null)
					{
						action = actorBoundToStationSlot;
						num = 7;
					}
					else
					{
						action = actorBoundToStationSlot;
						num = 10;
					}
					break;
				}
				case 4:
					if (slotIndex < actorSlots.Count)
					{
						num = 8;
						break;
					}
					goto IL_045b;
				case 17:
					if ((UnityEngine.Object)(actor) != (UnityEngine.Object)(null))
					{
						num = (instantiate ? 1 : 3);
						break;
					}
					goto IL_045b;
				case 7:
					num = 13;
					break;
				case 14:
					actorSlots[slotIndex].characterID = characterID;
					actorSlotInfo = actorSlots[slotIndex];
					list = ((StorySceneManager)(this)).AnalysisRelevantCameraGroup((slotIndex));
					func = <>c.<>9__91_0;
					if (func == null)
					{
						func2 = func;
						list2 = list;
						actorSlotInfo2 = actorSlotInfo;
						num = 9;
						break;
					}
					goto IL_04ad;
				case 12:
					num2 = stationTemplate.ID;
					goto IL_04be;
				case 13:
					return (byte)(1) != 0;
				case 11:
					{
						initWorldPosition = Vector3.zero;
						initWorldRotation = Quaternion.identity;
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_03ce:
					num = 15;
					break;
					IL_04ad:
					func2 = func;
					list2 = list;
					actorSlotInfo2 = actorSlotInfo;
					num = 2;
					break;
					IL_045b:
					num = 11;
					break;
					IL_04be:
					num3 = num2;
					num = 5;
					break;
					IL_020d:
					num = 14;
					break;
				}
			}
		}

		private void InitActorComponent(int slotIndex, AnimTransPlayableConfig playableParamConfig, LookAtSettingScrpitableObject lookAtParamConfig, Vector3 initWorldPosition, Quaternion initWorldRotation, bool triggerCutsceneChange)
		{
			int num = 5;
			GameObject actor = default;
			CharacterPerformMaster characterPerformMaster = default;
			object obj2 = default;
			object obj4 = default;
			StationTemplateInfo stationTemplateInfo = default;
			int num5 = default;
			object obj5 = default;
			object obj6 = default;
			int? num4 = default;
			while (true)
			{
				int num2;
				object obj;
				object obj3;
				int? num3;
				switch (num)
				{
				case 13:
					num2 = ((stationTemplate != null) ? 1 : 0);
					goto IL_029e;
				case 6:
					StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(actor)).name), (string)("  Rootmotion TriggerCutsceneChange Is Valid "), (stationTemplate.ID))), (((byte)(1))) != 0);
					((CharacterPerformMaster)(characterPerformMaster)).TriggerCutsceneChange((GameObject)(actorSlots[slotIndex].slot), (stationTemplate.ID), (initWorldPosition), (initWorldRotation));
					goto IL_0262;
				case 9:
					if (slotIndex >= actorSlots.Count)
					{
						return;
					}
					num = 12;
					break;
				case 7:
					obj = obj2;
					obj3 = obj4;
					num3 = stationTemplateInfo.ID;
					goto IL_02cd;
				case 11:
					characterPerformMaster.CharacterID = actorSlots[slotIndex].characterID;
					return;
				case 1:
					num = ((ExprUtility.And((num5), (triggerCutsceneChange ? 1 : 0)) == 0) ? 14 : 6);
					break;
				case 14:
				{
					string text = ((UnityEngine.Object)(actor)).name;
					StationTemplateInfo stationTemplateInfo2 = stationTemplate;
					if (stationTemplateInfo2 == null)
					{
						stationTemplateInfo = stationTemplateInfo2;
						obj4 = "  Rootmotion TriggerCutsceneChange No Valid ";
						obj2 = text;
						num = 10;
					}
					else
					{
						stationTemplateInfo = stationTemplateInfo2;
						obj4 = "  Rootmotion TriggerCutsceneChange No Valid ";
						obj2 = text;
						num = 7;
					}
					break;
				}
				case 4:
					characterPerformMaster = StorySceneManager.InitActorComponentCore((GameObject)(actor), (AnimTransPlayableConfig)(playableParamConfig), (LookAtSettingScrpitableObject)(lookAtParamConfig), (((byte)(1))) != 0, (((byte)(1))) != 0);
					num = ((!(UnityEngine.Object)(characterPerformMaster) != (UnityEngine.Object)(null)) ? 0 : 13);
					break;
				case 2:
					if (slotIndex < 0)
					{
						return;
					}
					num = 9;
					break;
				case 0:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_029e;
				case 8:
					StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(obj5), (string)(obj6), (num4))), (((byte)(1))) != 0);
					goto IL_0262;
				case 3:
					if ((UnityEngine.Object)(characterPerformMaster) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					return;
				case 10:
					obj = obj2;
					obj3 = obj4;
					num3 = null;
					goto IL_02cd;
				default:
					if (actorSlots == null)
					{
						return;
					}
					num = 2;
					break;
				case 12:
					{
						actor = actorSlots[slotIndex].actor;
						if (!(UnityEngine.Object)(actor) == (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						return;
					}
					IL_0262:
					num = 3;
					break;
					IL_02cd:
					num4 = num3;
					obj6 = obj3;
					obj5 = obj;
					num = 8;
					break;
					IL_029e:
					num5 = num2;
					num = 1;
					break;
				}
			}
		}

		public static void InitActorComponent(GameObject actorObject, AnimTransPlayableConfig playableParamConfig, LookAtSettingScrpitableObject lookAtParamConfig)
		{
			int num = 6;
			CharacterPerformGraph characterPerformGraph2 = default;
			CharacterPerformMaster characterPerformMaster2 = default;
			CharacterPerformMaster characterPerformMaster3 = default;
			CharacterPerformGraph characterPerformGraph = default;
			while (true)
			{
				CharacterPerformMaster characterPerformMaster;
				switch (num)
				{
				case 1:
				{
					CharacterPerformMaster characterPerformMaster4 = StorySceneManager.InitActorComponentCore((GameObject)(actorObject), (AnimTransPlayableConfig)(playableParamConfig), (LookAtSettingScrpitableObject)(lookAtParamConfig), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0);
					CharacterPerformGraph animSystem2 = characterPerformMaster4.animSystem;
					if ((object)animSystem2 == null)
					{
						characterPerformGraph2 = animSystem2;
						characterPerformMaster2 = characterPerformMaster4;
						num = 4;
					}
					else
					{
						characterPerformGraph2 = animSystem2;
						characterPerformMaster2 = characterPerformMaster4;
						num = 2;
					}
					break;
				}
				case 5:
					return;
				case 2:
					characterPerformMaster = characterPerformMaster2;
					((CharacterPerformGraph)(characterPerformGraph2)).SetCinemaAnimStateToJustInit();
					goto IL_00c1;
				case 4:
					characterPerformMaster = characterPerformMaster2;
					goto IL_00c1;
				case 0:
				{
					CharacterPerformGraph animSystem = characterPerformMaster3.animSystem;
					if ((object)animSystem == null)
					{
						characterPerformGraph = animSystem;
						num = 5;
					}
					else
					{
						characterPerformGraph = animSystem;
						num = 3;
					}
					break;
				}
				default:
					if (!(UnityEngine.Object)(actorObject) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 3:
					{
						((CharacterPerformGraph)(characterPerformGraph)).SetReactiveAnimStateToJustInit();
						return;
					}
					IL_00c1:
					characterPerformMaster3 = characterPerformMaster;
					num = 0;
					break;
				}
			}
		}

		public static void InitActorComponent(GameObject actorObject, int characterID, AnimTransPlayableConfig playableParamConfig, LookAtSettingScrpitableObject lookAtParamConfig)
		{
			int num = 4;
			CharacterPerformMaster characterPerformMaster4 = default;
			CharacterPerformGraph characterPerformGraph = default;
			CharacterPerformMaster characterPerformMaster2 = default;
			CharacterPerformGraph characterPerformGraph2 = default;
			while (true)
			{
				CharacterPerformMaster characterPerformMaster;
				switch (num)
				{
				case 3:
				{
					CharacterPerformGraph animSystem2 = characterPerformMaster4.animSystem;
					if ((object)animSystem2 == null)
					{
						characterPerformGraph = animSystem2;
						num = 0;
					}
					else
					{
						characterPerformGraph = animSystem2;
						num = 2;
					}
					break;
				}
				case 1:
					characterPerformMaster = characterPerformMaster2;
					goto IL_00c5;
				case 0:
					return;
				case 6:
				{
					CharacterPerformMaster characterPerformMaster3 = StorySceneManager.InitActorComponentCore((GameObject)(actorObject), (AnimTransPlayableConfig)(playableParamConfig), (LookAtSettingScrpitableObject)(lookAtParamConfig), (((byte)(1))) != 0, (((byte)(0))) != 0);
					characterPerformMaster3.CharacterID = characterID;
					CharacterPerformGraph animSystem = characterPerformMaster3.animSystem;
					if ((object)animSystem == null)
					{
						characterPerformGraph2 = animSystem;
						characterPerformMaster2 = characterPerformMaster3;
						num = 1;
					}
					else
					{
						characterPerformGraph2 = animSystem;
						characterPerformMaster2 = characterPerformMaster3;
						num = 5;
					}
					break;
				}
				case 5:
					characterPerformMaster = characterPerformMaster2;
					((CharacterPerformGraph)(characterPerformGraph2)).SetCinemaAnimStateToJustInit();
					goto IL_00c5;
				default:
					if (!(UnityEngine.Object)(actorObject) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					return;
				case 2:
					{
						((CharacterPerformGraph)(characterPerformGraph)).SetReactiveAnimStateToJustInit();
						return;
					}
					IL_00c5:
					characterPerformMaster4 = characterPerformMaster;
					num = 3;
					break;
				}
			}
		}

		private unsafe static CharacterPerformMaster InitActorComponentCore(GameObject actorObject, AnimTransPlayableConfig playableParamConfig, LookAtSettingScrpitableObject lookAtParamConfig, bool applyRootMotion, bool applyRootMotionControl)
		{
			int num = 7;
			string text = default;
			LookAtManager lookAtManager = default;
			CharacterPerformMaster characterPerformMaster = default;
			CharacterPerformGraph characterPerformGraph = default;
			AnimTransPlayableConfig animTransPlayableConfig2 = default;
			CharacterFaceBinding characterFaceBinding = default;
			while (true)
			{
				AnimTransPlayableConfig animTransPlayableConfig3;
				switch (num)
				{
				case 13:
					StoryDebug.LogWarning((string)(StoryFlowStringUtility.Concat((string)("[CharacterBinding] 面部绑定未判定，面部动画图、口型与眨眼不按本次装配更新："), (string)(((UnityEngine.Object)(actorObject)).name), (string)("（"), (string)(text), (string)("）"))), (((byte)(1))) != 0);
					goto IL_0315;
				case 12:
					lookAtManager = ((GameObject)(actorObject)).GetOrAddComponent<LookAtManager>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if ((UnityEngine.Object)(lookAtParamConfig) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_020e;
				case 0:
					if ((UnityEngine.Object)(lookAtManager.lookAtSetting) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_00aa;
				case 15:
					s_defaultLookAtSetting = ScriptableObject.CreateInstance<LookAtSettingScrpitableObject>();
					((UnityEngine.Object)(s_defaultLookAtSetting)).hideFlags = (HideFlags)(61);
					goto IL_0092;
				case 9:
					((CharacterPerformMaster)(characterPerformMaster)).InitMasterAnimSys();
					goto IL_0413;
				case 6:
					characterPerformMaster = ((GameObject)(actorObject)).GetOrAddComponent<CharacterPerformMaster>((((byte)(1))) != 0);
					characterPerformMaster.animSystem = characterPerformGraph;
					characterPerformMaster.currentMode = (MasterMode)ExprUtility.Multiply((-1691519837), (0));
					characterPerformMaster.useAutoTransTime = (byte)(0) != 0;
					characterPerformMaster.useAutoMirror = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((Behaviour)(characterPerformMaster)).enabled = (((byte)(1))) != 0;
					((CharacterPerformMaster)(characterPerformMaster)).ApplyRootMotionControl = ((applyRootMotionControl ? ((byte)1) : ((byte)0))) != 0;
					if (characterPerformMaster.MasterCurrentPlayMode == MasterPlayMode.None)
					{
						num = 4;
						break;
					}
					goto IL_03fb;
				case 10:
					lookAtManager.lookAtSetting = s_defaultLookAtSetting;
					goto IL_00aa;
				default:
				{
					((GameObject)(actorObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					Animator animator = ((GameObject)(actorObject)).GetOrAddComponent<Animator>((((byte)(1))) != 0);
					((Animator)(animator)).applyRootMotion = ((applyRootMotion ? ((byte)1) : ((byte)0))) != 0;
					((Animator)(animator)).cullingMode = (AnimatorCullingMode)(0);
					characterPerformGraph = ((GameObject)(actorObject)).GetOrAddComponent<CharacterPerformGraph>((((byte)(1))) != 0);
					((Behaviour)(characterPerformGraph)).enabled = (((byte)(1))) != 0;
					if (!(UnityEngine.Object)(playableParamConfig) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					animTransPlayableConfig3 = playableParamConfig;
					goto IL_043a;
				}
				case 11:
					lookAtManager.lookAtSetting = lookAtParamConfig;
					goto IL_020e;
				case 3:
					animTransPlayableConfig3 = StoryFlowConfigManager.GetAnimTransPlayableConfig();
					goto IL_043a;
				case 8:
					if ((UnityEngine.Object)(s_defaultLookAtSetting) == (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					goto IL_0092;
				case 1:
				{
					AnimTransPlayableConfig animTransPlayableConfig = animTransPlayableConfig2;
					CharacterFaceBinding.TryResolve((GameObject)(actorObject), (AnimTransPlayableConfig)(animTransPlayableConfig), out *(CharacterFaceBinding*)((UIntPtr)(&characterFaceBinding)), out *(string*)((UIntPtr)(&text)));
					((CharacterPerformGraph)(characterPerformGraph)).ApplyConfig((CharacterFaceBinding)(characterFaceBinding));
					num = ((characterFaceBinding != null) ? 5 : 13);
					break;
				}
				case 5:
					StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("[CharacterBinding] "), (string)(((UnityEngine.Object)(actorObject)).name), (string)(" version="), (string)(((CharacterFaceBinding)(characterFaceBinding)).Version.ToString()), (string)(" config="), (string)(((UnityEngine.Object)(((CharacterFaceBinding)(characterFaceBinding)).Config)).name), (string)(" composition="), (string)(((UnityEngine.Object)(((CharacterFaceBinding)(characterFaceBinding)).Composition)).name), (string)(" profile="), (string)(((UnityEngine.Object)(((CharacterFaceBinding)(characterFaceBinding)).Profile)).name))), (((byte)(1))) != 0);
					goto IL_0315;
				case 4:
					characterPerformMaster.MasterCurrentPlayMode = (MasterPlayMode)3;
					goto IL_03fb;
				case 2:
					if (!((CharacterPerformGraph)(characterPerformGraph)).FullGraphIsValid())
					{
						num = 9;
						break;
					}
					goto IL_0413;
				case 14:
					{
						((LookAtManager)(lookAtManager)).Init();
						((CharacterPerformGraph)(characterPerformGraph)).LookAtManagerInst = (LookAtManager)(lookAtManager);
						LipSyncManager lipSyncManager = ((GameObject)(actorObject)).GetOrAddComponent<LipSyncManager>((((byte)(1))) != 0);
						((LipSyncManager)(lipSyncManager)).BeginSession((CharacterFaceBinding)(characterFaceBinding));
						((CharacterPerformGraph)(characterPerformGraph)).LipSyncManagerInst = (LipSyncManager)(lipSyncManager);
						EyeBlinkManager eyeBlinkManager = ((GameObject)(actorObject)).GetOrAddComponent<EyeBlinkManager>((((byte)(1))) != 0);
						eyeBlinkManager.animMaster = characterPerformMaster;
						((EyeBlinkManager)(eyeBlinkManager)).Init();
						characterPerformMaster.blinkManager = eyeBlinkManager;
						((GameObject)(actorObject)).GetOrAddComponent<HandheldManage>((((byte)(1))) != 0).animMaster = characterPerformMaster;
						StoryFlowActorLifecycle.Wake((LogicPerformGraphBase)(characterPerformGraph));
						return characterPerformMaster;
					}
					IL_0092:
					num = 10;
					break;
					IL_00aa:
					num = 14;
					break;
					IL_0315:
					num = 6;
					break;
					IL_043a:
					animTransPlayableConfig2 = animTransPlayableConfig3;
					num = 1;
					break;
					IL_020e:
					num = 0;
					break;
					IL_03fb:
					num = 2;
					break;
					IL_0413:
					num = 12;
					break;
				}
			}
		}

		public static void UnInitActorComponent(GameObject actorObject)
		{
			StoryFlowActorLifecycle.EndSession((GameObject)(actorObject));
		}

		private void CatchInitPose(int slotIndex, bool loadHistroyInitPose)
		{
			int num = 31;
			Transform transform2 = default;
			StationTemplatePostureType stationTemplatePostureType = default;
			Transform transform5 = default;
			Transform transform3 = default;
			Transform transform4 = default;
			Transform transform = default;
			GameObject gameObject = default;
			CharacterPerformMaster characterPerformMaster = default;
			while (true)
			{
				switch (num)
				{
				case 26:
					if ((UnityEngine.Object)(actorSlots[slotIndex].actor) != (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					return;
				case 32:
					transform2 = ((Transform)(((GameObject)(actorSlots[slotIndex].slot)).transform)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)ExprUtility.Multiply((-1698596379), (-1555418321))]));
					goto IL_0933;
				case 14:
					if (stationTemplatePostureType != (StationTemplatePostureType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						return;
					}
					num = 2;
					break;
				case 9:
					transform5 = ((Transform)(((GameObject)(actorSlots[slotIndex].slot)).transform)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(11)]));
					goto IL_0559;
				case 34:
					transform2 = ((Transform)(((GameObject)(actorSlots[slotIndex].actor)).transform)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(11)]));
					if ((UnityEngine.Object)(transform2) == (UnityEngine.Object)(null))
					{
						num = 32;
						break;
					}
					goto IL_0933;
				case 6:
					if ((UnityEngine.Object)(transform3) != (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					goto IL_0202;
				case 17:
					transform5 = ((Transform)(((GameObject)(actorSlots[slotIndex].actor)).transform)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(11)]));
					transform4 = ((Transform)(((GameObject)(actorSlots[slotIndex].actor)).transform)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(12)]));
					if ((UnityEngine.Object)(transform5) == (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_0559;
				case 38:
					transform = ((Transform)(((GameObject)(actorSlots[slotIndex].slot)).transform)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(12)]));
					goto IL_0689;
				case 23:
					transform = ((Transform)(((GameObject)(actorSlots[slotIndex].actor)).transform)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)ExprUtility.Multiply((-1698596379), (-1555418321))]));
					if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						num = 22;
						break;
					}
					goto IL_0689;
				case 37:
					if (slotIndex < actorSlots.Count)
					{
						num = 26;
						break;
					}
					return;
				case 16:
					((UnityEngine.Object)(actorSlots[slotIndex].initBoneTree)).name = (string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(11)]);
					return;
				case 29:
					transform3 = ((Transform)(((GameObject)(actorSlots[slotIndex].slot)).transform)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(12)]));
					goto IL_04a8;
				case 19:
					transform = ((Transform)(((GameObject)(actorSlots[slotIndex].actor)).transform)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(12)]));
					if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						num = 38;
						break;
					}
					goto IL_0689;
				case 25:
					if ((UnityEngine.Object)(transform4))
					{
						num = 3;
						break;
					}
					goto IL_0695;
				case 15:
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(((UnityEngine.Component)(transform4)).gameObject), (((byte)(0))) != 0);
					goto IL_0202;
				case 10:
					if (actorSlots != null)
					{
						num = 24;
						break;
					}
					return;
				case 7:
					gameObject = ((CharacterPerformMaster)(characterPerformMaster)).CatchPose((StationTemplatePostureType)((int)stationTemplatePostureType), (AnimationClip)(null), (1913848805), (Func<GameObject, GameObject>)(new Func<GameObject, GameObject>(CatchInitPoseTree)));
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 18;
						break;
					}
					goto IL_03c0;
				case 11:
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						num = (loadHistroyInitPose ? 5 : 33);
						break;
					}
					goto IL_0777;
				case 0:
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(((UnityEngine.Component)(transform5)).gameObject), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_06a1;
				case 4:
					if ((UnityEngine.Object)(transform4) != (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					goto IL_0202;
				case 35:
					if ((UnityEngine.Object)(transform5) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_06a1;
				case 20:
					num = ((stationTemplatePostureType == (StationTemplatePostureType)(1)) ? 34 : 17);
					break;
				case 21:
					gameObject = null;
					characterPerformMaster = ((GameObject)(actorSlots[slotIndex].actor)).GetComponent<CharacterPerformMaster>();
					if ((UnityEngine.Object)(characterPerformMaster) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_03c0;
				case 2:
					((UnityEngine.Object)(actorSlots[slotIndex].initBoneTree)).name = (string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(12)]);
					return;
				case 36:
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(((UnityEngine.Component)(transform2)).gameObject), (((byte)(0))) != 0);
					goto IL_0202;
				case 1:
					transform3 = ((Transform)(((GameObject)(actorSlots[slotIndex].actor)).transform)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(12)]));
					if ((UnityEngine.Object)(transform3) == (UnityEngine.Object)(null))
					{
						num = 29;
						break;
					}
					goto IL_04a8;
				default:
					if (stationTemplate != null)
					{
						num = 10;
						break;
					}
					return;
				case 28:
					if (stationTemplatePostureType == (StationTemplatePostureType)(1))
					{
						num = 19;
						break;
					}
					goto IL_0689;
				case 13:
					if (!(UnityEngine.Object)(actorSlots[slotIndex].initBoneTree) != (UnityEngine.Object)(null))
					{
						return;
					}
					num = ((stationTemplatePostureType == StationTemplatePostureType.Stand) ? 16 : 14);
					break;
				case 5:
					actorSlots[slotIndex].initBoneTree = ((UnityEngine.Component)(transform)).gameObject;
					return;
				case 33:
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(((UnityEngine.Component)(transform)).gameObject), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0777;
				case 27:
					transform = null;
					num = ((stationTemplatePostureType != StationTemplatePostureType.Stand) ? 28 : 23);
					break;
				case 3:
					transform4 = ((Transform)(((GameObject)(actorSlots[slotIndex].slot)).transform)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(12)]));
					goto IL_0695;
				case 24:
					if (slotIndex >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 37;
						break;
					}
					return;
				case 8:
					stationTemplatePostureType = StorySceneToolsKit.GetActorPostureByStationTemplateType((StationTemplateType)((int)stationTemplate.type));
					num = ((stationTemplatePostureType != StationTemplatePostureType.Stand) ? 20 : 1);
					break;
				case 12:
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(((UnityEngine.Component)(transform3)).gameObject), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0202;
				case 30:
					if ((UnityEngine.Object)(transform2) != (UnityEngine.Object)(null))
					{
						num = 36;
						break;
					}
					goto IL_0202;
				case 18:
					actorSlots[slotIndex].initBoneTree = gameObject;
					goto IL_03c0;
				case 22:
					{
						transform = ((Transform)(((GameObject)(actorSlots[slotIndex].slot)).transform)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(11)]));
						goto IL_0689;
					}
					IL_0933:
					num = 30;
					break;
					IL_0695:
					num = 35;
					break;
					IL_04a8:
					num = 6;
					break;
					IL_0559:
					num = 25;
					break;
					IL_0689:
					num = 11;
					break;
					IL_06a1:
					num = 4;
					break;
					IL_0777:
					num = 21;
					break;
					IL_0202:
					num = 27;
					break;
					IL_03c0:
					num = 13;
					break;
				}
			}
		}

		private void CatchInitPoseFromPerBuild(int slotIndex, bool loadHistoryInitPose)
		{
			int num = 7;
			Transform transform = default;
			GameObject gameObject = default;
			Transform transform2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_01da;
				case 4:
					if (actorSlots != null)
					{
						num = 3;
						break;
					}
					return;
				case 2:
					gameObject = null;
					transform2 = ((Transform)(((GameObject)(actorSlots[slotIndex].actor)).transform)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)13]));
					if ((UnityEngine.Object)(transform2) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_022c;
				case 0:
					transform = ((Transform)(((GameObject)(actorSlots[slotIndex].slot)).transform)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)13]));
					num = (loadHistoryInitPose ? 9 : 12);
					break;
				case 8:
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(((UnityEngine.Component)(transform)).gameObject), (((byte)(0))) != 0);
					goto IL_01da;
				case 11:
					gameObject = UnityEngine.Object.Instantiate((GameObject)(((UnityEngine.Component)(transform2)).gameObject));
					((UnityEngine.Object)(gameObject)).name = (string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)13]);
					goto IL_022c;
				case 13:
					actorSlots[slotIndex].initBoneTree = ((UnityEngine.Component)(transform)).gameObject;
					return;
				case 9:
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					goto IL_01da;
				case 6:
					if ((UnityEngine.Object)(actorSlots[slotIndex].actor) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				case 5:
					actorSlots[slotIndex].initBoneTree = gameObject;
					return;
				case 3:
					if (slotIndex < ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 1;
					break;
				default:
					if (stationTemplate == null)
					{
						return;
					}
					num = 4;
					break;
				case 10:
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					return;
				case 1:
					{
						if (slotIndex < actorSlots.Count)
						{
							num = 6;
							break;
						}
						return;
					}
					IL_01da:
					num = 2;
					break;
					IL_022c:
					num = 10;
					break;
				}
			}
		}

		public GameObject CatchInitPoseTree(GameObject actor)
		{
			int num = 3;
			HandheldGripper handheldGripper = default;
			HandheldGripper[] array2 = default;
			int num2 = default;
			Transform transform = default;
			GameObject gameObject = default;
			MonoBehaviour[] array = default;
			MonoBehaviour monoBehaviour = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					handheldGripper = array2[num2];
					if (!(UnityEngine.Object)(handheldGripper) == (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					goto IL_017b;
				default:
					transform = ((Transform)(((GameObject)(actor)).transform)).Find((string)("Root"));
					gameObject = null;
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						num = 10;
						continue;
					}
					break;
				case 10:
					gameObject = UnityEngine.Object.Instantiate((GameObject)(((UnityEngine.Component)(transform)).gameObject));
					array2 = ((GameObject)(gameObject)).GetComponentsInChildren<HandheldGripper>();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00e2;
				case 8:
					num2 += 1;
					goto IL_00e2;
				case 1:
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(((UnityEngine.Component)(((Transform)(((GameObject)(((UnityEngine.Component)(handheldGripper)).gameObject)).transform)).parent)).gameObject), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_017b;
				case 6:
					array = ((GameObject)(gameObject)).GetComponentsInChildren<MonoBehaviour>();
					num2 = 0;
					goto IL_016f;
				case 4:
					num = ((num2 < array2.Length) ? 2 : 6);
					continue;
				case 7:
					num2 += 1;
					goto IL_016f;
				case 9:
					monoBehaviour = array[num2];
					if (!(UnityEngine.Object)(monoBehaviour) == (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					goto IL_0058;
				case 0:
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(monoBehaviour), (((byte)(0))) != 0);
					goto IL_0058;
				case 5:
					{
						if (num2 < array.Length)
						{
							num = 9;
							continue;
						}
						break;
					}
					IL_00e2:
					num = 4;
					continue;
					IL_0058:
					num = 7;
					continue;
					IL_017b:
					num = 8;
					continue;
					IL_016f:
					num = 5;
					continue;
				}
				break;
			}
			return gameObject;
		}

		private void ReleaseInitPose(int slotIndex)
		{
					goto __obf_state_114_default;
			__obf_state_114_0:
				if (actorSlots.Count <= slotIndex)
				{
					return;
				}
				goto __obf_state_114_1;
			__obf_state_114_1:
				if ((UnityEngine.Object)(actorSlots[slotIndex].initBoneTree) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_114_4;
			__obf_state_114_default:
				if (actorSlots != null)
				{
					goto __obf_state_114_0;
				}
				return;
			__obf_state_114_4:
				if ((UnityEngine.Object)(actorSlots[slotIndex].actor) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_114_3;
			__obf_state_114_3:
				((Transform)(((GameObject)(actorSlots[slotIndex].initBoneTree)).transform)).parent = (Transform)(((GameObject)(actorSlots[slotIndex].slot)).transform);
				((Transform)(((GameObject)(actorSlots[slotIndex].initBoneTree)).transform)).localPosition = (Vector3.zero);
				((Transform)(((GameObject)(actorSlots[slotIndex].initBoneTree)).transform)).localRotation = (Quaternion.identity);
				((Transform)(((GameObject)(actorSlots[slotIndex].initBoneTree)).transform)).localScale = (Vector3.one);
				return;


		}

		private void TakeBackInitPose(int slotIndex)
		{
					goto __obf_state_115_default;
			__obf_state_115_2:
				if ((UnityEngine.Object)(actorSlots[slotIndex].actor) != (UnityEngine.Object)(null))
				{
					goto __obf_state_115_0;
				}
				return;
			__obf_state_115_1:
				if ((UnityEngine.Object)(actorSlots[slotIndex].initBoneTree) != (UnityEngine.Object)(null))
				{
					goto __obf_state_115_2;
				}
				return;
			__obf_state_115_3:
				if (actorSlots.Count > slotIndex)
				{
					goto __obf_state_115_1;
				}
				return;
			__obf_state_115_default:
				if (actorSlots != null)
				{
					goto __obf_state_115_3;
				}
				return;
			__obf_state_115_0:
				((Transform)(((GameObject)(actorSlots[slotIndex].initBoneTree)).transform)).parent = (Transform)(((GameObject)(actorSlots[slotIndex].actor)).transform);
				((Transform)(((GameObject)(actorSlots[slotIndex].initBoneTree)).transform)).localPosition = (Vector3.zero);
				((Transform)(((GameObject)(actorSlots[slotIndex].initBoneTree)).transform)).localRotation = (Quaternion.identity);
				((Transform)(((GameObject)(actorSlots[slotIndex].initBoneTree)).transform)).localScale = (Vector3.one);
				return;


		}

		private HangingWithRelevantObjects GetDynamicHangingOnActor(HangingInfoStringOffsetByName hangingInfo, int slotIndex)
		{
					goto __obf_state_116_default;
			__obf_state_116_1:
				if ((UnityEngine.Object)(actorSlots[slotIndex].actor) == (UnityEngine.Object)(null))
				{
					goto IL_0062;
				}
				goto __obf_state_116_0;
			__obf_state_116_default:
				if (actorSlots[slotIndex] != null)
				{
					goto __obf_state_116_1;
				}
				goto IL_0062;
			__obf_state_116_0:
				{
					return ((StorySceneManager)(this)).GetOrCreateHangingOnBoneRoot((HangingInfoStringOffsetByName)(hangingInfo), (slotIndex), (HangingTargetType)(ExprUtility.Multiply((-1691519837), (0))), (Transform)(((GameObject)(actorSlots[slotIndex].actor)).transform), (List<Transform>)(null), (Dictionary<string, Transform>)(actorSlots[slotIndex].boneCacheMap), (List<string>)(new List<string>
					{
						StationTemplateDataCollector.namingConvention[(NamingConventionTypes)ExprUtility.Multiply((-1698596379), (-1555418321))],
						StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(12)]
					}), (Func<string, string>)(new Func<string, string>(StoryFlowConfigManager.GetBoneNameMapping)));
				}
			IL_0062:
				return null;


		}

		private HangingWithRelevantObjects GetDynamicHangingOnInitPose(HangingInfoStringOffsetByName hangingInfo, int slotIndex)
		{
					goto __obf_state_117_default;
			__obf_state_117_default:
				if (actorSlots[slotIndex] != null)
				{
					goto __obf_state_117_2;
				}
				goto IL_001a;
			__obf_state_117_2:
				if (!(UnityEngine.Object)(actorSlots[slotIndex].initBoneTree) == (UnityEngine.Object)(null))
				{
					goto __obf_state_117_1;
				}
				goto IL_001a;
			__obf_state_117_1:
				{
					return ((StorySceneManager)(this)).GetOrCreateHangingOnBoneRoot((HangingInfoStringOffsetByName)(hangingInfo), (slotIndex), (HangingTargetType)(1), (Transform)(((GameObject)(actorSlots[slotIndex].initBoneTree)).transform), (List<Transform>)(actorSlots[slotIndex].initPoseHanging), (Dictionary<string, Transform>)(actorSlots[slotIndex].initBoneCacheMap), (List<string>)(new List<string>()), (Func<string, string>)(null));
				}
			IL_001a:
				return null;


		}

		private HangingWithRelevantObjects GetOrCreateHangingOnBoneRoot(HangingInfoStringOffsetByName hangingInfo, int slotIndex, HangingTargetType hangingTargetType, Transform boneSearchRoot, List<Transform> hangingCache, Dictionary<string, Transform> boneCache, List<string> forbiddenSubTreeNames, Func<string, string> resolveBoneName)
		{
			int num = 14;
			Transform transform2 = default;
			string text = default;
			object obj2 = default;
			Transform transform = default;
			Transform value = default;
			<>c__DisplayClass105_0 obj = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				case 3:
					if (!string.IsNullOrEmpty(hangingInfo.baseObjName))
					{
						num = ((resolveBoneName == null) ? 6 : 10);
						break;
					}
					goto IL_01ed;
				case 4:
					return new HangingWithRelevantObjects
					{
						hangings = transform2,
						relevantObjects = new List<GameObject> { ((UnityEngine.Component)(transform2)).gameObject }
					};
				case 12:
					text = (string)obj2;
					if (!string.IsNullOrEmpty(text))
					{
						num = 8;
						break;
					}
					goto IL_01ed;
				case 1:
					transform = ((Transform)(value)).Find((string)(obj.targetHangingName));
					if (!(UnityEngine.Object)(transform))
					{
						num = 9;
						break;
					}
					goto IL_004f;
				default:
				{
					obj = new <>c__DisplayClass105_0();
					HangingBindContext hangingBindContext = new HangingBindContext
					{
						hangingTargetType = hangingTargetType,
						targetIndex = slotIndex
					};
					obj.targetHangingName = StoryFlowCameraTools.GetHangingStructuredName((HangingBindContext)(hangingBindContext), (string)(hangingInfo.baseObjName), (string)(hangingInfo.offset), (((byte)(1))) != 0);
					if (!string.IsNullOrEmpty(obj.targetHangingName))
					{
						if (hangingCache != null)
						{
							num = 11;
							break;
						}
						goto IL_01b2;
					}
					return null;
				}
				case 10:
					text2 = resolveBoneName(hangingInfo.baseObjName);
					goto IL_0341;
				case 11:
					transform2 = ((IEnumerable<Transform>)(hangingCache)).FirstOrDefault((Func<Transform, bool>)(new Func<Transform, bool>(obj.<GetOrCreateHangingOnBoneRoot>b__0)));
					if ((UnityEngine.Object)(transform2) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_01b2;
				case 7:
					boneCache.Add(hangingInfo.baseObjName, value);
					goto IL_01ed;
				case 2:
					if (!(UnityEngine.Object)(value) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return null;
				case 6:
					text2 = hangingInfo.baseObjName;
					goto IL_0341;
				case 13:
					boneCache.TryGetValue(hangingInfo.baseObjName, out value);
					if ((UnityEngine.Object)(value) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_01ed;
				case 0:
					hangingCache.Add(transform);
					goto IL_004f;
				case 8:
					value = StorySceneManager.FindChildInTransform((Transform)(boneSearchRoot), (string)(text), (List<string>)(forbiddenSubTreeNames));
					if ((UnityEngine.Object)(value) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_01ed;
				case 9:
				{
					GameObject gameObject = new GameObject(obj.targetHangingName);
					((Transform)(((GameObject)(gameObject)).transform)).parent = (Transform)(value);
					((Transform)(((GameObject)(gameObject)).transform)).localPosition = (new Vector3(Convert.ToSingle(hangingInfo.offset), 1913848805, 1913848805));
					((Transform)(((GameObject)(gameObject)).transform)).localRotation = (Quaternion.identity);
					((Transform)(((GameObject)(gameObject)).transform)).localScale = (Vector3.one);
					transform = ((GameObject)(gameObject)).transform;
					if (hangingCache != null)
					{
						num = 0;
						break;
					}
					goto IL_004f;
				}
				case 5:
					{
						return new HangingWithRelevantObjects
						{
							hangings = transform,
							relevantObjects = new List<GameObject> { ((UnityEngine.Component)(transform)).gameObject }
						};
					}
					IL_01ed:
					num = 2;
					break;
					IL_01b2:
					num = 13;
					break;
					IL_004f:
					num = 5;
					break;
					IL_0341:
					obj2 = text2;
					num = 12;
					break;
				}
			}
		}

		private HangingWithRelevantObjects GetHangingWithPerformType(HangingInfoStringOffsetByName hangingInfo, int slotIndex, HangingPerformType hangingPerform)
		{
			int num;
			switch (hangingPerform)
			{
			case HangingPerformType.StaticReferInitPose:
				num = 2;
				goto IL_0008;
			case HangingPerformType.StaticReferCurrentPose:
				num = 1;
				goto IL_0008;
			case HangingPerformType.Dynamic:
				num = 0;
				goto IL_0008;
			default:
				{
					return null;
				}
				IL_0008:
				return num switch
				{
					2 => ((StorySceneManager)(this)).GetDynamicHangingOnInitPose((HangingInfoStringOffsetByName)(hangingInfo), (slotIndex)), 
					1 => ((StorySceneManager)(this)).GetDynamicHangingOnActor((HangingInfoStringOffsetByName)(hangingInfo), (slotIndex)), 
					_ => ((StorySceneManager)(this)).GetDynamicHangingOnActor((HangingInfoStringOffsetByName)(hangingInfo), (slotIndex)), 
				};
			}
		}

		private HangingWithRelevantObjects GenerateTargetGroup(string targetGroupName, LogicCameraGroupInfo logicCameraGroupInfo, HangingPerformType hangingPerform)
		{
			int num = 6;
			List<TargetGroupHangingInfoStringOffsetByName> list2 = default;
			List<GameObject> list = default;
			int num2 = default;
			HangingWithRelevantObjects hangingWithRelevantObjects = default;
			int num3 = default;
			CinemachineTargetGroup cinemachineTargetGroup = default;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				default:
					list2 = StoryFlowCameraTools.AnalysisTargetGroupName((string)(targetGroupName));
					list = new List<GameObject>();
					num2 = 0;
					goto IL_01fe;
				case 0:
					list2[num2].slotIndex = logicCameraGroupInfo.targetSlotIndex[list2[num2].slotIndex];
					num2 += 1;
					goto IL_01fe;
				case 3:
					hangingWithRelevantObjects = ((StorySceneManager)(this)).GetHangingWithPerformType((HangingInfoStringOffsetByName)(new HangingInfoStringOffsetByName
					{
						baseObjName = list2[num3].baseObjName,
						offset = list2[num3].offset,
						type = list2[num3].type
					}), (list2[num3].slotIndex), (HangingPerformType)((int)hangingPerform));
					if (hangingWithRelevantObjects == null)
					{
						hangingWithRelevantObjects = new HangingWithRelevantObjects();
					}
					num = 5;
					break;
				case 9:
					hangingWithRelevantObjects.hangings = ((GameObject)(actorSlots[list2[num3].slotIndex].slot)).transform;
					goto IL_00b7;
				case 2:
					num = ((num3 >= list2.Count) ? 7 : 3);
					break;
				case 1:
					((CinemachineTargetGroup)(cinemachineTargetGroup)).AddMember((Transform)(hangingWithRelevantObjects.hangings), (1908845755), (1913848805));
					list.Add(((UnityEngine.Component)(hangingWithRelevantObjects.hangings)).gameObject);
					num3 = ExprUtility.Add((num3), (1));
					goto IL_01cd;
				case 5:
					if ((UnityEngine.Object)(hangingWithRelevantObjects.hangings) == (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_00b7;
				case 4:
					gameObject = new GameObject(StoryFlowCameraTools.GetUniqueGameObjectName((string)(targetGroupName), (Transform)(((GameObject)(((StorySceneManager)(this)).GetTargetGroup())).transform)));
					cinemachineTargetGroup = ((GameObject)(gameObject)).AddComponent<CinemachineTargetGroup>();
					list.Add(gameObject);
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01cd;
				case 8:
					num = ((num2 >= list2.Count) ? 4 : 0);
					break;
				case 7:
					{
						((Transform)(((GameObject)(gameObject)).transform)).parent = (Transform)(((GameObject)(((StorySceneManager)(this)).GetTargetGroup())).transform);
						((CinemachineTargetGroup)(cinemachineTargetGroup)).DoUpdate();
						return new HangingWithRelevantObjects
						{
							hangings = ((UnityEngine.Component)(cinemachineTargetGroup)).transform,
							relevantObjects = list
						};
					}
					IL_00b7:
					num = 1;
					break;
					IL_01fe:
					num = 8;
					break;
					IL_01cd:
					num = 2;
					break;
				}
			}
		}

		public HangingWithRelevantObjects GetHangingTarget(HangingInfoStringOffsetByName hangingInfo, LogicCameraGroupInfo logicCameraGroupInfo, Transform belongingSubCameraGroup, HangingPerformType hangingPerform)
		{
			int num = 1;
			Transform transform2 = default;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					transform2 = ((Transform)(belongingSubCameraGroup)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)5]));
					if ((UnityEngine.Object)(transform2) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					return ((StorySceneManager)(this)).GetHangingWithPerformType((HangingInfoStringOffsetByName)(hangingInfo), (logicCameraGroupInfo.targetSlotIndex[0]), (HangingPerformType)((int)hangingPerform));
				case 4:
					transform = ((Transform)(transform2)).Find((string)(hangingInfo.baseObjName));
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					break;
				default:
					switch (hangingInfo.type)
					{
					case HangingType.TargetGroup:
						num = 6;
						break;
					case HangingType.FixedPoint:
						num = 2;
						break;
					case HangingType.ActorBaseHanging:
						num = 3;
						break;
					default:
						return null;
					}
					continue;
				case 0:
					return new HangingWithRelevantObjects
					{
						hangings = transform,
						relevantObjects = new List<GameObject> { ((UnityEngine.Component)(transform)).gameObject }
					};
				case 2:
					if ((UnityEngine.Object)(belongingSubCameraGroup) != (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					break;
				case 6:
					return ((StorySceneManager)(this)).GenerateTargetGroup((string)(hangingInfo.baseObjName), (LogicCameraGroupInfo)(logicCameraGroupInfo), (HangingPerformType)((int)hangingPerform));
				}
				break;
			}
			return null;
		}

		private void SyncCameraState(bool manualRender = false)
		{
			ICinemachineCamera cinemachineCamera = default;
					goto __obf_state_118_default;
			__obf_state_118_2:
				if ((UnityEngine.Object)(brain) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_118_4;
			__obf_state_118_0:
				if (((CinemachineBrain)(brain)).IsLive((ICinemachineCamera)(cinemachineCamera), (((byte)(0))) != 0))
				{
					goto __obf_state_118_3;
				}
				return;
			__obf_state_118_3:
				if (!(UnityEngine.Object)(((ICinemachineCamera)(cinemachineCamera)).VirtualCameraGameObject) == (UnityEngine.Object)(null))
				{
					goto __obf_state_118_6;
				}
				return;
			__obf_state_118_6:
				if (((GameObject)(((ICinemachineCamera)(cinemachineCamera)).VirtualCameraGameObject)).activeInHierarchy)
				{
					goto __obf_state_118_5;
				}
				return;
			__obf_state_118_4:
				cinemachineCamera = ((CinemachineBrain)(brain)).ActiveVirtualCamera;
				if (cinemachineCamera != null)
				{
					goto __obf_state_118_0;
				}
				return;
			__obf_state_118_default:
				if (!(UnityEngine.Object)(mainCamera) == (UnityEngine.Object)(null))
				{
					goto __obf_state_118_2;
				}
				return;
			__obf_state_118_5:
				((Transform)(((UnityEngine.Component)(mainCamera)).transform)).position = (((Transform)(((UnityEngine.Component)(brain)).transform)).position);
				((Transform)(((UnityEngine.Component)(mainCamera)).transform)).rotation = (((Transform)(((UnityEngine.Component)(brain)).transform)).rotation);
				((Transform)(((UnityEngine.Component)(mainCamera)).transform)).localScale = (((Transform)(((UnityEngine.Component)(brain)).transform)).localScale);
				((Camera)(mainCamera)).fieldOfView = (((CinemachineBrain)(brain)).CurrentCameraState.Lens.FieldOfView);
				((Camera)(mainCamera)).orthographicSize = (((CinemachineBrain)(brain)).CurrentCameraState.Lens.OrthographicSize);
				((Camera)(mainCamera)).nearClipPlane = (((CinemachineBrain)(brain)).CurrentCameraState.Lens.NearClipPlane);
				((Camera)(mainCamera)).farClipPlane = (((CinemachineBrain)(brain)).CurrentCameraState.Lens.FarClipPlane);
				((Camera)(mainCamera)).lensShift = (((CinemachineBrain)(brain)).CurrentCameraState.Lens.LensShift);
				((Camera)(mainCamera)).gateFit = (Camera.GateFitMode)((int)((CinemachineBrain)(brain)).CurrentCameraState.Lens.GateFit);
				return;


		}

		public static Transform FindChildInTransform(Transform parent, string child, List<string> forbiddens)
		{
			int num2 = default;
					goto __obf_state_119_default;
			__obf_state_119_default:
				if (forbiddens.Contains(((UnityEngine.Object)(((UnityEngine.Component)(parent)).gameObject)).name))
				{
					return null;
				}
				goto __obf_state_119_2;
			__obf_state_119_7:
				num2 += 1;
				goto IL_0116;
			__obf_state_119_2:
				if (!(((UnityEngine.Object)(((UnityEngine.Component)(parent)).gameObject)).name == child))
				{
					goto __obf_state_119_5;
				}
				return parent;
			__obf_state_119_4:
				{
					Transform transform = StorySceneManager.FindChildInTransform((Transform)(((Transform)(parent)).GetChild((num2))), (string)(child), (List<string>)(forbiddens));
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						return transform;
					}
					goto IL_010b;
				}
			__obf_state_119_3:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0116;
			__obf_state_119_6:
				if (!forbiddens.Contains(((UnityEngine.Object)(((Transform)(parent)).GetChild((num2)))).name))
				{
					goto __obf_state_119_4;
				}
				goto IL_010b;
			__obf_state_119_5:
				{
					Transform transform = ((Transform)(parent)).Find((string)(child));
					if (!(UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						goto __obf_state_119_3;
					}
					return transform;
				}
			__obf_state_119_1:
				{
					if (num2 < ((Transform)(parent)).childCount)
					{
						goto __obf_state_119_6;
					}
					return null;
				}
			IL_010b:
				goto __obf_state_119_7;
			IL_0116:
				goto __obf_state_119_1;


		}

		private void ShowSlotUI()
		{
		}

		public Transform GetLookAtBodyTarget(int slotIndex, LookAtDataCollector.LookAtBodyTarget lookAtBodyTarget)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (slotIndex < actorSlots.Count)
					{
						num = 2;
						continue;
					}
					break;
				default:
					if (actorSlots != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					if ((UnityEngine.Object)(actorSlots[slotIndex].actor) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					return StorySceneManager.FindChildInTransform((Transform)(((GameObject)(actorSlots[slotIndex].actor)).transform), (string)(LookAtDataCollector.lookAtBodyBoneName[lookAtBodyTarget]), (List<string>)(new List<string>
					{
						StationTemplateDataCollector.namingConvention[(NamingConventionTypes)ExprUtility.Multiply((-1698596379), (-1555418321))],
						StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(12)]
					}));
				case 3:
					if (slotIndex >= 0)
					{
						num = 4;
						continue;
					}
					break;
				}
				break;
			}
			return null;
		}

		public Camera GetMainCamera()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(mainCamera) == (UnityEngine.Object)(null))
					{
						return null;
					}
					break;
				case 1:
					return mainCamera;
				}
				num = 1;
			}
		}

		public CinemachineBrain GetCinemachineBrain()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(brain) == (UnityEngine.Object)(null))
					{
						return null;
					}
					break;
				case 1:
					return brain;
				}
				num = 1;
			}
		}

		public GameObject GetCameraGroup()
		{
			Transform transform = default;
			GameObject gameObject = default;
					goto __obf_state_120_default;
			__obf_state_120_4:
				transform = ((Transform)(((GameObject)(stationTemplate.stationTemplate)).transform)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(1)]));
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_120_1;
				}
				goto IL_00fa;
			__obf_state_120_1:
				return ((UnityEngine.Component)(transform)).gameObject;
			__obf_state_120_0:
				gameObject = ((StorySceneManager)(this)).GetStationTemplate();
				if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_120_5;
				}
				return null;
			__obf_state_120_5:
				return ((UnityEngine.Component)(((Transform)(((GameObject)(gameObject)).transform)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(1)])))).gameObject;
			__obf_state_120_2:
				if ((UnityEngine.Object)(stationTemplate.stationTemplate) != (UnityEngine.Object)(null))
				{
					goto __obf_state_120_4;
				}
				goto IL_00fa;
			__obf_state_120_default:
				{
					if (stationTemplate != null)
					{
						goto __obf_state_120_2;
					}
					goto IL_00fa;
				}
			IL_00fa:
				goto __obf_state_120_0;


		}

		public GameObject GetActorGroup()
		{
			GameObject gameObject = default;
			Transform transform = default;
					goto __obf_state_121_default;
			__obf_state_121_4:
				gameObject = ((StorySceneManager)(this)).GetStationTemplate();
				if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_121_5;
				}
				return null;
			__obf_state_121_3:
				transform = ((Transform)(((GameObject)(stationTemplate.stationTemplate)).transform)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)ExprUtility.Multiply((-1691519837), (0))]));
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_121_2;
				}
				goto IL_0126;
			__obf_state_121_default:
				if (stationTemplate != null)
				{
					goto __obf_state_121_0;
				}
				goto IL_0126;
			__obf_state_121_0:
				if ((UnityEngine.Object)(stationTemplate.stationTemplate) != (UnityEngine.Object)(null))
				{
					goto __obf_state_121_3;
				}
				goto IL_0126;
			__obf_state_121_5:
				return ((UnityEngine.Component)(((Transform)(((GameObject)(gameObject)).transform)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(0)])))).gameObject;
			__obf_state_121_2:
				{
					return ((UnityEngine.Component)(transform)).gameObject;
				}
			IL_0126:
				goto __obf_state_121_4;


		}

		public GameObject GetHangingGroup()
		{
			GameObject gameObject = default;
			Transform transform = default;
					goto __obf_state_122_default;
			__obf_state_122_3:
				if ((UnityEngine.Object)(stationTemplate.stationTemplate) != (UnityEngine.Object)(null))
				{
					goto __obf_state_122_2;
				}
				goto IL_00dd;
			__obf_state_122_1:
				gameObject = ((StorySceneManager)(this)).GetStationTemplate();
				if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_122_0;
				}
				return null;
			__obf_state_122_default:
				if (stationTemplate != null)
				{
					goto __obf_state_122_3;
				}
				goto IL_00dd;
			__obf_state_122_2:
				transform = ((Transform)(((GameObject)(stationTemplate.stationTemplate)).transform)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)2]));
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_122_4;
				}
				goto IL_00dd;
			__obf_state_122_4:
				return ((UnityEngine.Component)(transform)).gameObject;
			__obf_state_122_0:
				{
					return ((UnityEngine.Component)(((Transform)(((GameObject)(gameObject)).transform)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)2])))).gameObject;
				}
			IL_00dd:
				goto __obf_state_122_1;


		}

		public GameObject GetCloneCameraGroup()
		{
			GameObject gameObject = default;
			Transform transform = default;
					goto __obf_state_123_default;
			__obf_state_123_0:
				return ((UnityEngine.Component)(((Transform)(((GameObject)(gameObject)).transform)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)3])))).gameObject;
			__obf_state_123_3:
				return ((UnityEngine.Component)(transform)).gameObject;
			__obf_state_123_2:
				transform = ((Transform)(((GameObject)(stationTemplate.stationTemplate)).transform)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)3]));
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_123_3;
				}
				goto IL_010f;
			__obf_state_123_1:
				if ((UnityEngine.Object)(stationTemplate.stationTemplate) != (UnityEngine.Object)(null))
				{
					goto __obf_state_123_2;
				}
				goto IL_010f;
			__obf_state_123_5:
				gameObject = ((StorySceneManager)(this)).GetStationTemplate();
				if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_123_0;
				}
				return null;
			__obf_state_123_default:
				{
					if (stationTemplate != null)
					{
						goto __obf_state_123_1;
					}
					goto IL_010f;
				}
			IL_010f:
				goto __obf_state_123_5;


		}

		public GameObject GetTargetGroup()
		{
			GameObject gameObject = default;
			Transform transform = default;
					goto __obf_state_124_default;
			__obf_state_124_2:
				gameObject = ((StorySceneManager)(this)).GetStationTemplate();
				if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_124_4;
				}
				return null;
			__obf_state_124_3:
				transform = ((Transform)(((GameObject)(stationTemplate.stationTemplate)).transform)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(4)]));
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_124_5;
				}
				goto IL_00b3;
			__obf_state_124_default:
				if (stationTemplate != null)
				{
					goto __obf_state_124_0;
				}
				goto IL_00b3;
			__obf_state_124_4:
				return ((UnityEngine.Component)(((Transform)(((GameObject)(gameObject)).transform)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(4)])))).gameObject;
			__obf_state_124_5:
				return ((UnityEngine.Component)(transform)).gameObject;
			__obf_state_124_0:
				{
					if ((UnityEngine.Object)(stationTemplate.stationTemplate) != (UnityEngine.Object)(null))
					{
						goto __obf_state_124_3;
					}
					goto IL_00b3;
				}
			IL_00b3:
				goto __obf_state_124_2;


		}

		public GameObject GetInactiveHolder()
		{
			int num = 0;
			Transform transform = default;
			object obj2 = default;
			GameObject gameObject = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					transform = (Transform)obj2;
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return null;
				case 2:
					obj = ((Transform)(((GameObject)(gameObject)).transform)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)8]));
					goto IL_008f;
				default:
					gameObject = ((StorySceneManager)(this)).GetStationTemplate();
					if (!(UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						obj = null;
						goto IL_008f;
					}
					num = 2;
					break;
				case 3:
					{
						return ((UnityEngine.Component)(transform)).gameObject;
					}
					IL_008f:
					obj2 = obj;
					num = 1;
					break;
				}
			}
		}

		public GameObject GetStationTemplate()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if ((UnityEngine.Object)(((Transform)(((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).GetChild((num2)))).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(0)]))) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					goto IL_018c;
				case 3:
					if (((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).childCount > 0)
					{
						num = 1;
						continue;
					}
					break;
				case 7:
					return stationTemplate.stationTemplate;
				default:
					if (stationTemplate != null)
					{
						num = 2;
						continue;
					}
					goto IL_0119;
				case 1:
					num2 = 0;
					goto IL_0124;
				case 0:
					return ((UnityEngine.Component)(((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).GetChild((num2)))).gameObject;
				case 6:
					if (num2 < ((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).childCount)
					{
						num = 5;
						continue;
					}
					break;
				case 2:
					if ((UnityEngine.Object)(stationTemplate.stationTemplate) != (UnityEngine.Object)(null))
					{
						num = 7;
						continue;
					}
					goto IL_0119;
				case 9:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0124;
				case 4:
					{
						if ((UnityEngine.Object)(((Transform)(((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).GetChild((num2)))).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(1)]))) != (UnityEngine.Object)(null))
						{
							num = 0;
							continue;
						}
						goto IL_018c;
					}
					IL_018c:
					num = 9;
					continue;
					IL_0124:
					num = 6;
					continue;
					IL_0119:
					num = 3;
					continue;
				}
				break;
			}
			return null;
		}

		public int GetActorIndexByGameObject(GameObject actor)
		{
			int num2 = default;
			int result = default;
					goto __obf_state_125_default;
			__obf_state_125_2:
				if (num2 < actorSlots.Count)
				{
					goto __obf_state_125_3;
				}
				return result;
			__obf_state_125_4:
				result = -1;
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00c6;
			__obf_state_125_3:
				if (!(UnityEngine.Object)(actorSlots[num2].actor) == (UnityEngine.Object)(null))
				{
					goto __obf_state_125_5;
				}
				goto IL_00d1;
			__obf_state_125_5:
				if ((object)actor == actorSlots[num2].actor)
				{
					return num2;
				}
				goto IL_00d1;
			__obf_state_125_6:
				if (actorSlots.Count == 0)
				{
					goto IL_009b;
				}
				goto __obf_state_125_4;
			__obf_state_125_0:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00c6;
			__obf_state_125_default:
				{
					if (actorSlots != null)
					{
						goto __obf_state_125_6;
					}
					goto IL_009b;
				}
			IL_00d1:
				goto __obf_state_125_0;
			IL_009b:
				return -1;
			IL_00c6:
				goto __obf_state_125_2;


		}

		public void SetStationTemplateID(int templateID, bool triggerCutsceneChange, SwitchStationTemplateMode switchMode = SwitchStationTemplateMode.FillEmptySlot)
		{
			int num = 2;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (stationTemplate.ID == templateID)
					{
						return;
					}
					goto IL_0041;
				case 5:
				{
					StationTemplateType stationTemplateType = StoryFlowConfigManager.GetStationTemplateTypeByID((templateID));
					((StorySceneManager)(this)).SetStationTemplateIDLogic((templateID), (GameObject)(gameObject), (StationTemplateType)((int)stationTemplateType), ((triggerCutsceneChange ? ((byte)1) : ((byte)0))) != 0, (SwitchStationTemplateMode)((int)switchMode));
					return;
				}
				default:
					if (stationTemplate != null)
					{
						num = 3;
						break;
					}
					goto IL_0041;
				case 3:
					if ((UnityEngine.Object)(stationTemplate.stationTemplate) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0041;
				case 1:
					gameObject = StorySceneManager.LoadStationTemplatePrefab((templateID));
					num = ((!(UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null)) ? 4 : 5);
					break;
				case 4:
					{
						StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("templateID "), (string)(templateID.ToString()), (string)(" is NOT Valid"))), (((byte)(1))) != 0);
						return;
					}
					IL_0041:
					num = 1;
					break;
				}
			}
		}

		public void SetStationTemplateIDLogic(int templateID, GameObject stationTemplatePrefab, StationTemplateType type, bool triggerCutsceneChange, SwitchStationTemplateMode switchMode = SwitchStationTemplateMode.FillEmptySlot)
		{
			GameObject gameObject = default;
			GameObject gameObject2 = default;
			while (true)
			{
				GameObject gameObject3;
				switch (num)
				{
				case 1:
					gameObject = gameObject2;
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return;
				default:
					num = ((UnityEngine.Object)(stationTemplatePrefab) == (UnityEngine.Object)(null) ? 3 : 4);
					break;
				case 5:
					gameObject3 = StorySceneManager.CreateTemplateSkeleton((GameObject)(stationTemplatePrefab));
					goto IL_0138;
				case 0:
					gameObject3 = UnityEngine.Object.Instantiate((GameObject)(stationTemplatePrefab));
					goto IL_0138;
				case 4:
					num = (Application.isPlaying ? 5 : 0);
					break;
				case 2:
					((UnityEngine.Object)(gameObject)).name = (string)(((UnityEngine.Object)(stationTemplatePrefab)).name);
					((StorySceneManager)(this)).SignUpStationTemplate((GameObject)(gameObject), (templateID), (StationTemplateType)((int)type), ((triggerCutsceneChange ? ((byte)1) : ((byte)0))) != 0, (SwitchStationTemplateMode)((int)switchMode));
					if ((UnityEngine.Object)(brain) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					return;
				case 6:
					((StorySceneManager)(this)).InitCameraBrain();
					((StorySceneManager)(this)).ReleaseCameraBrainAbnormalState();
					return;
				case 3:
					{
						StoryDebug.LogWarning((string)("StationTemplatePrefab is null"), (((byte)(1))) != 0);
						return;
					}
					IL_0138:
					gameObject2 = gameObject3;
					num = 1;
					break;
				}
			}
		}

		public void SetLastCutsceneEndCamPosition(Vector3 pos, Quaternion rot, float Fov, float nearClipPlane, float farClipPlane)
		{
			StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("SetLastCutsceneEndCamPosition "), (string)(pos.ToString()), (string)(" "), (string)(rot.ToString()), (string)(" "), (string)(Fov.ToString()))), (((byte)(0))) != 0);
			prevCutsceneEndCamPosition = pos;
			prevCutsceneEndCamRotation = rot;
			prevCutsceneEndCamFOV = Fov;
			prevCutsceneEndCamNearClipPlane = nearClipPlane;
			prevCutsceneEndCamFarClipPlane = farClipPlane;
		}

		public void SetCharacterSlots(List<ActorSlotSignUpInfo> actorsInfoList, bool prepareBlendToPlayable, bool triggerCutsceneChange)
		{
			((StorySceneManager)(this)).SetCharacterSlots((List<ActorSlotSignUpInfo>)(actorsInfoList), ((prepareBlendToPlayable ? ((byte)1) : ((byte)0))) != 0, ((triggerCutsceneChange ? ((byte)1) : ((byte)0))) != 0, (CharacterSlotUpdateMode)(0));
		}

		public void SetCharacterSlots(List<ActorSlotSignUpInfo> actorsInfoList, bool prepareBlendToPlayable, bool triggerCutsceneChange, CharacterSlotUpdateMode updateMode)
		{
			int num = ((actorsInfoList == null) ? 1 : 7);
			int num3 = default;
			int num2 = default;
			List<int> list = default;
			object obj = default;
					goto __obf_state_126_7;
			__obf_state_126_8:
				if (actorsInfoList[num3] != null)
				{
					goto __obf_state_126_6;
				}
				goto IL_01f6;
			__obf_state_126_14:
				num2 += 1;
				goto IL_025c;
			__obf_state_126_15:
				if (actorsInfoList[num3].slotIndex >= 0)
				{
					goto __obf_state_126_11;
				}
				goto IL_01f6;
			__obf_state_126_3:
				num2 = 0;
				goto IL_025c;
			__obf_state_126_16:
				StoryDebug.LogWarning((string)(StoryFlowStringUtility.Concat((string)("ActorIndex "), (string)(actorsInfoList[num3].slotIndex.ToString()), (string)(" Not Vaild"))), (((byte)(1))) != 0);
				goto IL_0201;
			__obf_state_126_5:
				list = (List<int>)obj;
				num3 = 0;
				goto IL_020c;
			__obf_state_126_11:
				((StorySceneManager)(this)).SwitchActor((actorsInfoList[num3].slotIndex), (GameObject)(actorsInfoList[num3].go), (actorsInfoList[num3].CharacterID), (AnimTransPlayableConfig)(actorsInfoList[num3].cfg), (LookAtSettingScrpitableObject)(actorsInfoList[num3].lookAtCfg), ((prepareBlendToPlayable ? ((byte)1) : ((byte)0))) != 0, ((triggerCutsceneChange ? ((byte)1) : ((byte)0))) != 0, ((actorsInfoList[num3].isSignBoard ? ((byte)1) : ((byte)0))) != 0);
				if (list != null)
				{
					goto __obf_state_126_12;
				}
				goto IL_0201;
			__obf_state_126_4:
				if (num3 >= actorsInfoList.Count)
				{
					if (list != null)
					{
						goto __obf_state_126_3;
					}
					goto IL_02e3;
				}
				goto __obf_state_126_8;
			__obf_state_126_7:
				obj = ((updateMode == (CharacterSlotUpdateMode)ExprUtility.Xor((-2097817526), (-2097817525))) ? null : new List<int>());
				goto __obf_state_126_5;
			__obf_state_126_10:
				num3 += 1;
				goto IL_020c;
			__obf_state_126_12:
				list.Add(actorsInfoList[num3].slotIndex);
				goto IL_0201;
			__obf_state_126_0:
				((StorySceneManager)(this)).ClearSlot((num2));
				goto IL_0073;
			__obf_state_126_default:
				StoryDebug.Log((string)("actorInfoList is null"), (((byte)(1))) != 0);
				return;
			__obf_state_126_2:
				if (!list.Contains(num2))
				{
					goto __obf_state_126_0;
				}
				goto IL_0073;
			__obf_state_126_6:
				if (actorsInfoList[num3].slotIndex < actorSlots.Count)
				{
					goto __obf_state_126_15;
				}
				goto IL_01f6;
			__obf_state_126_13:
				if (num2 < actorSlots.Count)
				{
					goto __obf_state_126_2;
				}
				goto IL_02e3;
			__obf_state_126_9:
				{
					((StorySceneManager)(this)).Update();
					return;
				}
			IL_020c:
				goto __obf_state_126_4;
			IL_0073:
				goto __obf_state_126_14;
			IL_0201:
				goto __obf_state_126_10;
			IL_01f6:
				goto __obf_state_126_16;
			IL_025c:
				goto __obf_state_126_13;
			IL_02e3:
				goto __obf_state_126_9;


		}

		public void SetCharacterSlot(ActorSlotSignUpInfo actorInfo, bool prepareBlendToPlayable, bool triggerCutsceneChange)
		{
			int num;
			if (actorInfo != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0070;
			IL_0070:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					((StorySceneManager)(this)).SwitchActor((actorInfo.slotIndex), (GameObject)(actorInfo.go), (actorInfo.CharacterID), (AnimTransPlayableConfig)(actorInfo.cfg), (LookAtSettingScrpitableObject)(actorInfo.lookAtCfg), ((prepareBlendToPlayable ? ((byte)1) : ((byte)0))) != 0, ((triggerCutsceneChange ? ((byte)1) : ((byte)0))) != 0, ((actorInfo.isSignBoard ? ((byte)1) : ((byte)0))) != 0);
					return;
				default:
					if (actorInfo.slotIndex < actorSlots.Count)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					if (actorInfo.slotIndex >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					StoryDebug.LogWarning((string)(StoryFlowStringUtility.Concat((string)("ActorIndex "), (string)(actorInfo.slotIndex.ToString()), (string)(" Not Vaild"))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
				break;
			}
			goto IL_0070;
		}

		private bool CheckTemplateChanged()
		{
			int num = 4;
			Quaternion quaternion = default;
			Vector3 vector = default;
			Vector3 vector3 = default;
			bool flag = default;
			Quaternion quaternion2 = default;
			while (true)
			{
				Quaternion quaternion3;
				Vector3 vector2;
				switch (num)
				{
				case 14:
					if (!(UnityEngine.Object)(stationTemplate.stationTemplate) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0055;
				case 13:
					flag = (byte)(1) != 0;
					goto IL_0229;
				case 5:
					if ((double)MathF.Abs(Quaternion.Angle((quaternion), (historyStationTemplateRotation))) > -2036782205)
					{
						goto IL_00ff;
					}
					num = 6;
					break;
				case 8:
					vector = vector3;
					if (stationTemplate != null)
					{
						num = 14;
						break;
					}
					goto IL_0055;
				case 1:
					quaternion3 = ((Transform)(((GameObject)(stationTemplate.stationTemplate)).transform)).rotation;
					goto IL_02bc;
				case 9:
					StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("IsTemplateFirstCam |"), (string)(" stationTemplateID : "), (stationTemplate.ID), (string)(" historyStationTemplateID : "), (historyStationTemplateID), (string)(" stationTemplatePosition : "), (vector), (string)(" historyStationTemplatePosition : "), (historyStationTemplatePosition))), (((byte)(1))) != 0);
					goto IL_0283;
				case 12:
					flag = (byte)(1) != 0;
					StoryDebug.Log((string)("CheckTemplateChanged  stationTemplate == null"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return flag;
				case 2:
					if (stationTemplate.ID == historyStationTemplateID)
					{
						num = 10;
						break;
					}
					goto IL_00ff;
				case 3:
					if (!(UnityEngine.Object)(stationTemplate.stationTemplate) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_010a;
				case 7:
					vector2 = ((Transform)(((GameObject)(stationTemplate.stationTemplate)).transform)).position;
					goto IL_02af;
				default:
					if (stationTemplate != null)
					{
						num = 3;
						break;
					}
					goto IL_010a;
				case 10:
					if (!((double)Vector3.Distance((vector), (historyStationTemplatePosition)) > -2036782205))
					{
						num = 5;
						break;
					}
					goto IL_00ff;
				case 6:
					flag = (byte)(0) != 0;
					goto IL_0229;
				case 11:
					quaternion = quaternion2;
					num = ((stationTemplate != null) ? 2 : 12);
					break;
				case 0:
					{
						historyStationTemplateID = stationTemplate.ID;
						historyStationTemplateType = stationTemplate.type;
						historyStationTemplatePosition = vector;
						historyStationTemplateRotation = quaternion;
						return flag;
					}
					IL_00ff:
					num = 13;
					break;
					IL_02bc:
					quaternion2 = quaternion3;
					num = 11;
					break;
					IL_0229:
					if (flag)
					{
						num = 9;
						break;
					}
					goto IL_0283;
					IL_0055:
					quaternion3 = Quaternion.identity;
					goto IL_02bc;
					IL_010a:
					vector2 = Vector3.zero;
					goto IL_02af;
					IL_02af:
					vector3 = vector2;
					num = 8;
					break;
					IL_0283:
					num = 0;
					break;
				}
			}
		}

		public void ForceSyncTemplateHistory()
		{
					goto __obf_state_127_default;
			__obf_state_127_1:
				if ((UnityEngine.Object)(stationTemplate.stationTemplate) != (UnityEngine.Object)(null))
				{
					goto __obf_state_127_0;
				}
				return;
			__obf_state_127_default:
				if (stationTemplate != null)
				{
					goto __obf_state_127_1;
				}
				return;
			__obf_state_127_0:
				StoryDebug.Log((string)("ForceSyncTemplateHistory"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				historyStationTemplateID = stationTemplate.ID;
				historyStationTemplateType = stationTemplate.type;
				historyStationTemplatePosition = ((Transform)(((GameObject)(stationTemplate.stationTemplate)).transform)).position;
				historyStationTemplateRotation = ((Transform)(((GameObject)(stationTemplate.stationTemplate)).transform)).rotation;
				return;


		}

		public void SetSingleCamera(CameraIDTransParam camParam, string targetTag, bool filterWeakLensChanges, float nearClipPlane, float farClipPlane, int? storyId = null)
		{
			int num = 2;
			CameraRefTransParam cameraRefTransParam = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					((CameraSwitchSystem)(cameraSwitchSystem)).ChangeSingleCamera((CameraRefTransParam)(cameraRefTransParam), (string)(targetTag), ((filterWeakLensChanges ? ((byte)1) : ((byte)0))) != 0, (nearClipPlane), (farClipPlane), (storyId));
					((StorySceneManager)(this)).SyncCameraState((((byte)(1))) != 0);
					return;
				case 10:
					filterWeakLensChanges = (byte)(0) != 0;
					goto IL_01f5;
				case 1:
					cameraRefTransParam = ((StorySceneManager)(this)).TransCameraIDAndTargetTagToCameraRefParam((CameraIDTransParam)(camParam), (string)(targetTag), (((byte)(1))) != 0);
					num = ((cameraRefTransParam == null) ? 5 : 6);
					continue;
				case 3:
					StoryDebug.Log((string)("CameraA2C SetCameraID -> SetBlendPrevCutsceneCamCamera"), (((byte)(1))) != 0);
					((StorySceneManager)(this)).readyTransCameraAToC = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					((StorySceneManager)(this)).SetBlendPrevCutsceneCamCamera((CameraIDTransParam)(camParam), (string)(targetTag), (storyId));
					return;
				case 5:
					StoryDebug.LogWarning((string)("Camera Info Wrong"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 6:
					if (((StorySceneManager)(this)).CheckTemplateChanged())
					{
						num = 11;
						continue;
					}
					goto IL_0218;
				case 0:
					if (cameraRefTransParam.cameraPerformConfig.lookAtPerform == (HangingPerformType)2)
					{
						goto IL_0046;
					}
					goto IL_01f5;
				case 11:
					cameraRefTransParam.cameraPerformConfig.cameraSwitchPerform.blendTime = 1913848805;
					cameraRefTransParam.cameraPerformConfig.cameraSwitchPerform.blendStyle = (CinemachineBlendDefinition.Style)(0);
					goto IL_0218;
				case 9:
					if ((UnityEngine.Object)(cameraSwitchSystem) != (UnityEngine.Object)(null))
					{
						num = 8;
						continue;
					}
					return;
				case 4:
					if (!((StorySceneManager)(this)).CheckCameraTargetValid((string)(targetTag)))
					{
						return;
					}
					num = 1;
					continue;
				case 8:
					{
						if (cameraRefTransParam.cameraPerformConfig.followPerform != (HangingPerformType)2)
						{
							num = 0;
							continue;
						}
						goto IL_0046;
					}
					IL_0046:
					num = 10;
					continue;
					IL_01f5:
					num = 7;
					continue;
					IL_0218:
					num = 9;
					continue;
				}
				StoryDebug.Log((string)("SetSingleCamera"), (((byte)(1))) != 0);
				if (!((StorySceneManager)(this)).readyTransCameraAToC)
				{
					if (camParam == null)
					{
						return;
					}
					num = 4;
				}
				else
				{
					num = 3;
				}
			}
		}

		public void SetBlendPrevCutsceneCamCamera(CameraIDTransParam camParam, string targetTag, int? storyId = null)
		{
			int num = 5;
			CameraRefTransParam cameraRefTransParam = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((StorySceneManager)(this)).ForceSyncTemplateHistory();
					((CameraSwitchSystem)(cameraSwitchSystem)).ChangeAbsCamera((CameraSwitchPerformConfig)(new CameraSwitchPerformConfig
					{
						blendStyle = (CinemachineBlendDefinition.Style)ExprUtility.Multiply((-1691519837), (0)),
						blendTime = 1913848805,
						custromBlendCurve = null
					}), (prevCutsceneEndCamPosition), (prevCutsceneEndCamRotation), (prevCutsceneEndCamFOV), (prevCutsceneEndCamNearClipPlane), (prevCutsceneEndCamFarClipPlane));
					((StorySceneManager)(this)).SyncCameraState((((byte)(1))) != 0);
					((CameraSwitchSystem)(cameraSwitchSystem)).ChangeSingleCameraWithAbsCamBefore((CameraRefTransParam)(cameraRefTransParam), (string)(targetTag), (prevCutsceneEndCamPosition), (prevCutsceneEndCamRotation), (prevCutsceneEndCamFOV), (prevCutsceneEndCamNearClipPlane), (prevCutsceneEndCamFarClipPlane), (storyId));
					((StorySceneManager)(this)).SyncCameraState((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 1:
					cameraRefTransParam = ((StorySceneManager)(this)).TransCameraIDAndTargetTagToCameraRefParam((CameraIDTransParam)(camParam), (string)(targetTag), (((byte)(0))) != 0);
					num = ((cameraRefTransParam != null) ? 0 : 4);
					break;
				case 0:
					if ((UnityEngine.Object)(cameraSwitchSystem) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 2:
					if (((StorySceneManager)(this)).CheckCameraTargetValid((string)(targetTag)))
					{
						num = 1;
						break;
					}
					return;
				default:
					StoryDebug.Log((string)("SetBlendPrevCutsceneCamCamera"), (((byte)(1))) != 0);
					if (camParam != null)
					{
						num = 2;
						break;
					}
					return;
				case 4:
					StoryDebug.LogWarning((string)("Camera Info Wrong"), (((byte)(1))) != 0);
					return;
				}
			}
		}

		public void SetAnimatedCamera(CameraSwitchPerformConfig cameraSwitchPerform, SimplePerformConfigMeta animCameraConfig, float nearClipPlane, float farClipPlane)
		{
					goto __obf_state_128_default;
			__obf_state_128_default:
				if ((UnityEngine.Object)(cameraSwitchSystem) != (UnityEngine.Object)(null))
				{
					goto __obf_state_128_2;
				}
				return;
			__obf_state_128_2:
				if (((StorySceneManager)(this)).CheckTemplateChanged())
				{
					goto __obf_state_128_3;
				}
				goto IL_0055;
			__obf_state_128_0:
				((CameraSwitchSystem)(cameraSwitchSystem)).ChangeAnimatedCamera((CameraSwitchPerformConfig)(cameraSwitchPerform), (SimplePerformConfigMeta)(animCameraConfig), (nearClipPlane), (farClipPlane));
				((StorySceneManager)(this)).SyncCameraState((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				return;
			__obf_state_128_3:
				{
					cameraSwitchPerform.blendTime = 1913848805;
					cameraSwitchPerform.blendStyle = (CinemachineBlendDefinition.Style)(0);
					goto IL_0055;
				}
			IL_0055:
				goto __obf_state_128_0;


		}

		public void SetAbsCamera(CameraSwitchPerformConfig cameraSwitchPerform, Vector3 absCamWorldPos, Vector3 absCamWorldRot, float absCamFOV, float nearClipPlane, float farClipPlane)
		{
					goto __obf_state_129_default;
			__obf_state_129_1:
				if (((StorySceneManager)(this)).CheckTemplateChanged())
				{
					goto __obf_state_129_3;
				}
				goto IL_0035;
			__obf_state_129_default:
				if ((UnityEngine.Object)(cameraSwitchSystem) == (UnityEngine.Object)(null) || cameraSwitchPerform == null)
				{
					return;
				}
				goto __obf_state_129_1;
			__obf_state_129_3:
				cameraSwitchPerform.blendTime = 1913848805;
				cameraSwitchPerform.blendStyle = (CinemachineBlendDefinition.Style)(0);
				goto IL_0035;
			__obf_state_129_2:
				{
					((CameraSwitchSystem)(cameraSwitchSystem)).ChangeAbsCamera((CameraSwitchPerformConfig)(cameraSwitchPerform), (absCamWorldPos), (absCamWorldRot), (absCamFOV), (nearClipPlane), (farClipPlane));
					((StorySceneManager)(this)).SyncCameraState((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
			IL_0035:
				goto __obf_state_129_2;


		}

		public void SetAbsCamera(CameraSwitchPerformConfig cameraSwitchPerform, Vector3 absCamWorldPos, Quaternion absCamWorldRot, float absCamFOV, float nearClipPlane, float farClipPlane)
		{
					goto __obf_state_130_default;
			__obf_state_130_2:
				if (((StorySceneManager)(this)).CheckTemplateChanged())
				{
					goto __obf_state_130_3;
				}
				goto IL_0036;
			__obf_state_130_3:
				cameraSwitchPerform.blendTime = 1913848805;
				cameraSwitchPerform.blendStyle = (CinemachineBlendDefinition.Style)(0);
				goto IL_0036;
			__obf_state_130_default:
				if ((UnityEngine.Object)(cameraSwitchSystem) == (UnityEngine.Object)(null) || cameraSwitchPerform == null)
				{
					return;
				}
				goto __obf_state_130_2;
			__obf_state_130_1:
				{
					((CameraSwitchSystem)(cameraSwitchSystem)).ChangeAbsCamera((CameraSwitchPerformConfig)(cameraSwitchPerform), (absCamWorldPos), (absCamWorldRot), (absCamFOV), (nearClipPlane), (farClipPlane));
					((StorySceneManager)(this)).SyncCameraState((((byte)(1))) != 0);
					return;
				}
			IL_0036:
				goto __obf_state_130_1;


		}

		public void SetCameraGroup(CameraGroupIDTransParam camGroupParam, string targetTag, bool filterWeakLensChanges, float nearClipPlane, float farClipPlane, int? storyId = null)
		{
			if (camGroupParam == null)
			{
				return;
			}
			int num = 6;
			CameraGroupRefTransParam cameraGroupRefTransParam = default;
			int num2 = default;
			CameraRefTransParam cameraRefTransParam = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((CameraSwitchSystem)(cameraSwitchSystem)).ChangeBlendListCamera((CameraGroupRefTransParam)(cameraGroupRefTransParam), (string)(targetTag), ((filterWeakLensChanges ? ((byte)1) : ((byte)0))) != 0, (nearClipPlane), (farClipPlane), (storyId));
					((StorySceneManager)(this)).SyncCameraState((((byte)(1))) != 0);
					return;
				case 8:
					if (cameraGroupRefTransParam.camGroup.Count > 0)
					{
						num = 4;
						continue;
					}
					return;
				case 0:
					if (camGroupParam.camGroup[num2] == null)
					{
						return;
					}
					num = 1;
					continue;
				case 9:
					if ((UnityEngine.Object)(cameraSwitchSystem) != (UnityEngine.Object)(null))
					{
						num = 8;
						continue;
					}
					return;
				case 3:
					if (((StorySceneManager)(this)).CheckTemplateChanged())
					{
						num = 5;
						continue;
					}
					break;
				case 10:
					cameraGroupRefTransParam.camGroup.Add(cameraRefTransParam);
					num = 2;
					continue;
				case 7:
					num = ((num2 < camGroupParam.camGroup.Count) ? 0 : 9);
					continue;
				case 1:
					if (!((StorySceneManager)(this)).CheckCameraTargetValid((string)(targetTag)))
					{
						return;
					}
					num = 12;
					continue;
				default:
					cameraGroupRefTransParam = new CameraGroupRefTransParam();
					cameraGroupRefTransParam.camGroup = new List<CameraRefTransParam>();
					cameraGroupRefTransParam.camGroupTransInPerform = camGroupParam.camGroupTransInPerform;
					num2 = 0;
					goto IL_0271;
				case 5:
					cameraRefTransParam.cameraPerformConfig.cameraSwitchPerform.blendTime = 1913848805;
					cameraRefTransParam.cameraPerformConfig.cameraSwitchPerform.blendStyle = (CinemachineBlendDefinition.Style)ExprUtility.Multiply((-1691519837), (0));
					break;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0271;
				case 11:
					StoryDebug.LogWarning((string)("Camera Info Wrong"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 12:
					{
						cameraRefTransParam = ((StorySceneManager)(this)).TransCameraIDAndTargetTagToCameraRefParam((CameraIDTransParam)(camGroupParam.camGroup[num2]), (string)(targetTag), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						if (cameraRefTransParam != null)
						{
							if (num2 == 0)
							{
								num = 3;
								continue;
							}
							break;
						}
						num = 11;
						continue;
					}
					IL_0271:
					num = 7;
					continue;
				}
				num = 10;
			}
		}

		public void FreezeAllCharacterAnimTrans()
		{
			int num = 3;
			ActorSlotInfo current = default;
			CharacterPerformMaster characterPerformMaster = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((StorySceneManager)(this)).canFreezeAllCharacterAnimTrans)
					{
						return;
					}
					num = 2;
					break;
				case 2:
					if (actorSlots != null)
					{
						num = 1;
						break;
					}
					return;
				case 1:
					if (actorSlots.Count != 0)
					{
						num = 0;
						break;
					}
					return;
				case 0:
				{
					List<ActorSlotInfo>.Enumerator enumerator = actorSlots.GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 0;
										continue;
									}
									break;
								case 4:
									characterPerformMaster.FreezeAnimTrans = (byte)(1) != 0;
									break;
								case 0:
									if (!(UnityEngine.Object)(current.actor) == (UnityEngine.Object)(null))
									{
										num = 3;
										continue;
									}
									break;
								case 2:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								case 3:
									characterPerformMaster = ((GameObject)(current.actor)).GetComponent<CharacterPerformMaster>();
									if (!(UnityEngine.Object)(characterPerformMaster) == (UnityEngine.Object)(null))
									{
										num = 4;
										continue;
									}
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

		public void UnFreezeAllCharacterAnimTrans()
		{
			int num = 1;
			ActorSlotInfo current = default;
			CharacterPerformMaster characterPerformMaster = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (actorSlots != null)
					{
						num = 0;
						break;
					}
					return;
				case 0:
					if (actorSlots.Count == 0)
					{
						return;
					}
					num = 2;
					break;
				case 2:
				{
					List<ActorSlotInfo>.Enumerator enumerator = actorSlots.GetEnumerator();
					try
					{
						while (true)
						{
							num = 4;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 3;
										continue;
									}
									break;
								case 0:
									characterPerformMaster.FreezeAnimTrans = (byte)(0) != 0;
									break;
								case 3:
									if (!(UnityEngine.Object)(current.actor) == (UnityEngine.Object)(null))
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									characterPerformMaster = ((GameObject)(current.actor)).GetComponent<CharacterPerformMaster>();
									if (!(UnityEngine.Object)(characterPerformMaster) == (UnityEngine.Object)(null))
									{
										num = 0;
										continue;
									}
									break;
								case 4:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return;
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

		public void SetCameraRef(Camera cam)
		{
			mainCamera = cam;
			((StorySceneManager)(this)).InitMainCamParam();
		}

		public void SetStationTemplateOriginalTransform(Transform inTransform)
		{
			((StorySceneManager)(this)).SetStationTemplateOriginalTransform((((Transform)(inTransform)).position), (((Transform)(inTransform)).rotation));
		}

		public void SetStationTemplateOriginalTransform(Vector3 position, Quaternion rotation)
		{
					goto __obf_state_131_default;
			__obf_state_131_2:
				((StorySceneManager)(this)).HoldCameraStateBeforClear();
				((StorySceneManager)(this)).GenerateRuntimeGroups();
				((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).position = (position);
				((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).rotation = (rotation);
				return;
			__obf_state_131_default:
				if (Mathf.Approximately((Vector3.Distance((((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).position), (position))), (1913848805)))
				{
					goto __obf_state_131_1;
				}
				goto IL_0075;
			__obf_state_131_1:
				{
					if (!Mathf.Approximately((MathF.Abs(Quaternion.Angle((((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).rotation), (rotation)))), (1913848805)))
					{
						goto IL_0075;
					}
					return;
				}
			IL_0075:
				goto __obf_state_131_2;


		}

		public List<string> GetTargetSlotsList()
		{
			int num = 0;
			List<LogicCameraGroupInfo> list = default;
			Func<LogicCameraGroupInfo, string> func = default;
			while (true)
			{
				List<LogicCameraGroupInfo> list2;
				Func<LogicCameraGroupInfo, string> func2;
				switch (num)
				{
				default:
					if (logicCameraGroups != null)
					{
						num = 3;
						break;
					}
					return null;
				case 1:
					list2 = list;
					func2 = (<>c.<>9__142_0 = (LogicCameraGroupInfo x) => x.targetSlotsTag);
					goto IL_006f;
				case 3:
					list2 = logicCameraGroups;
					func2 = <>c.<>9__142_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 1;
						break;
					}
					goto IL_006f;
				case 2:
					{
						return ((IEnumerable<string>)(((IEnumerable<LogicCameraGroupInfo>)(list)).Select((Func<LogicCameraGroupInfo, string>)(func)))).ToList();
					}
					IL_006f:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public static List<LogicCameraGroupInfo> GetTargetSlotsListV3(int templateID = 10000)
		{
			int num = 0;
			StationTemplateType stationTemplateType = default;
			while (true)
			{
				switch (num)
				{
				default:
					stationTemplateType = StoryFlowConfigManager.GetStationTemplateTypeByID((templateID));
					num = ((stationTemplateType == (StationTemplateType)(21)) ? 2 : 1);
					break;
				case 2:
					StoryDebug.LogWarning((string)(StoryFlowStringUtility.Concat((string)("templateID="), (templateID), (string)(" NOT found in GetTargetSlotsListV2"))), (((byte)(1))) != 0);
					return null;
				case 1:
					return StorySceneManager.BuildCameraGroupTable((templateID), (StorySceneToolsKit.GetSlotCountByStationTemplateType((StationTemplateType)((int)stationTemplateType))));
				}
			}
		}

		public void Clear()
		{
			int num = 4;
			int num2 = default;
			int num3 = default;
			PostprocessTemplateInfo current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((num2 < actorSlots.Count) ? 6 : 2);
					break;
				case 6:
					((StorySceneManager)(this)).CleanUpActorInSlotSoft((num2), (((byte)(1))) != 0, (((byte)(0))) != 0, (((byte)(0))) != 0);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_013d;
				case 1:
					num = ((num3 < ((Transform)(((UnityEngine.Component)(this)).transform)).childCount) ? 7 : 3);
					break;
				case 7:
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(((UnityEngine.Component)(((Transform)(((UnityEngine.Component)(this)).transform)).GetChild((num3)))).gameObject), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num3 += 1;
					goto IL_0131;
				case 3:
					if (postprocessTemplates != null)
					{
						num = 5;
						break;
					}
					return;
				case 2:
					((StorySceneManager)(this)).HoldCameraStateBeforClear();
					((StorySceneManager)(this)).CleanUpRuntimeDataRelevantToStationTemplate();
					num3 = 0;
					goto IL_0131;
				default:
					num2 = 0;
					goto IL_013d;
				case 5:
					{
						List<PostprocessTemplateInfo>.Enumerator enumerator = postprocessTemplates.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0212:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 0:
										StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(current.templateInstance), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_01b8;
									default:
										current = enumerator.Current;
										if ((UnityEngine.Object)(current.templateInstance) != (UnityEngine.Object)(null))
										{
											num = 0;
											continue;
										}
										break;
									}
									goto IL_0212;
									continue;
									end_IL_01b8:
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
						postprocessTemplates.Clear();
						return;
					}
					IL_0131:
					num = 1;
					break;
					IL_013d:
					num = 0;
					break;
				}
			}
		}

		public void ClearSlot(int slotIndex)
		{
					goto __obf_state_132_default;
			__obf_state_132_1:
				if (slotIndex >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_132_0;
				}
				return;
			__obf_state_132_default:
				if (slotIndex < actorSlots.Count)
				{
					goto __obf_state_132_1;
				}
				return;
			__obf_state_132_0:
				((StorySceneManager)(this)).CleanUpActorInSlotSoft((slotIndex), (((byte)(1))) != 0, (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				return;


		}

		public void ClearSlotHard(int slotIndex)
		{
					goto __obf_state_133_default;
			__obf_state_133_1:
				((StorySceneManager)(this)).CleanUpActorInSlotSoft((slotIndex), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(1))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				return;
			__obf_state_133_0:
				if (slotIndex >= 0)
				{
					goto __obf_state_133_1;
				}
				return;
			__obf_state_133_default:
				if (slotIndex < actorSlots.Count)
				{
					goto __obf_state_133_0;
				}
				return;


		}

		public void ClearTemplates()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((num2 < actorSlots.Count) ? 3 : 2);
					break;
				default:
					num2 = 0;
					goto IL_0095;
				case 3:
					((StorySceneManager)(this)).CleanUpActorInSlotSoft((num2), (((byte)(0))) != 0, (((byte)(0))) != 0, (((byte)(0))) != 0);
					num2 += 1;
					goto IL_0095;
				case 2:
					{
						((StorySceneManager)(this)).CleanUpRuntimeDataRelevantToStationTemplate();
						return;
					}
					IL_0095:
					num = 0;
					break;
				}
			}
		}

		public void CompletelyClear()
		{
			int num = 5;
			int num2 = default;
			int num3 = default;
			PostprocessTemplateInfo current = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((StorySceneManager)(this)).CleanUpActorInSlotSoft((num2), (((byte)(0))) != 0, (((byte)(1))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num2 += 1;
					goto IL_019d;
				case 0:
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(((UnityEngine.Component)(((Transform)(((UnityEngine.Component)(this)).transform)).GetChild((num3)))).gameObject), (((byte)(0))) != 0);
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0146;
				case 7:
					((StorySceneManager)(this)).CleanUpRuntimeDataRelevantToStationTemplate();
					if (cloneCameraBuffer != null)
					{
						num = 1;
						break;
					}
					goto IL_013a;
				case 3:
					if (postprocessTemplates != null)
					{
						num = 9;
						break;
					}
					return;
				case 1:
					cloneCameraBuffer.Clear();
					goto IL_013a;
				case 8:
					num = ((num2 >= actorSlots.Count) ? 7 : 4);
					break;
				default:
					if ((UnityEngine.Object)(cameraSwitchSystem) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_01ed;
				case 10:
					num2 = 0;
					goto IL_019d;
				case 11:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0146;
				case 6:
					((CameraSwitchSystem)(cameraSwitchSystem)).ResetCameraStoryId();
					goto IL_01ed;
				case 2:
					num = ((num3 >= ((Transform)(((UnityEngine.Component)(this)).transform)).childCount) ? 3 : 0);
					break;
				case 9:
					{
						List<PostprocessTemplateInfo>.Enumerator enumerator = postprocessTemplates.GetEnumerator();
						try
						{
							while (true)
							{
								IL_029c:
								num = 0;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if ((UnityEngine.Object)(current.templateInstance) != (UnityEngine.Object)(null))
										{
											num = 2;
											continue;
										}
										break;
									case 2:
										StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(current.templateInstance), (((byte)(0))) != 0);
										break;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_0237;
									}
									goto IL_029c;
									continue;
									end_IL_0237:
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
						postprocessTemplates.Clear();
						return;
					}
					IL_019d:
					num = 8;
					break;
					IL_013a:
					num = 11;
					break;
					IL_01ed:
					num = 10;
					break;
					IL_0146:
					num = 2;
					break;
				}
			}
		}

		private void OnDrawGizmos()
		{
		}
	}
}
