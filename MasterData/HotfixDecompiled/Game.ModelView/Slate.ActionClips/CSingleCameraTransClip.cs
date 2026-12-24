namespace Slate.ActionClips
{
	[Name("单一镜头配置")]
	[Attachable(new System.Type[] { typeof(CCameraTransTrack) })]
	[Category("C类编辑器")]
	public class CSingleCameraTransClip : CCameraClipParent, IPrepareAbleClip, ICutscenePreload
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<LogicCameraGroupInfo, string> <>9__2_0;

			public static Func<LogicCameraGroupInfo, string> <>9__2_1;

			public static Func<NoiseSettings, ValueDropdownItem> <>9__42_0;

			internal string <TargetTagConfig>b__2_0(LogicCameraGroupInfo x)
			{
				return x.targetSlotsTag;
			}

			internal string <TargetTagConfig>b__2_1(LogicCameraGroupInfo x)
			{
				return x.targetSlotsTag;
			}

			internal ValueDropdownItem <camShakeTypeConfig>b__42_0(NoiseSettings x)
			{
				int num = 1;
				object text = default;
				while (true)
				{
					string text2;
					switch (num)
					{
					default:
						text2 = ((UnityEngine.Object)(x)).name;
						if (text2 == null)
						{
							text = text2;
							num = 0;
							break;
						}
						goto IL_0044;
					case 0:
						text2 = "";
						goto IL_0044;
					case 2:
						{
							return new ValueDropdownItem((string)text, x);
						}
						IL_0044:
						text = text2;
						num = 2;
						break;
					}
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__56 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CSingleCameraTransClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CSingleCameraTransClip cSingleCameraTransClip = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((Slate.ActionClip)(cSingleCameraTransClip)).OnEnter();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_009c;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009c;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_009c:
							num2 = 2;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[SerializeField]
		public string TargetTag = "";

		[SerializeField]
		[Tooltip("如果为true，则会重定向到第一个角色组")]
		public bool RebindWithFirstActor;

		[ReadOnly]
		public Texture2D SelectedCameraIcon;

		[SerializeField]
		[ReadOnly]
		public int CamID;

		[SerializeField]
		[ReadOnly]
		public string SelectedCameraDetail;

		[SerializeField]
		[ReadOnly]
		public string SelectedCameraFileName;

		[SerializeField]
		[HideInInspector]
		public string SelectedCameraIconPath;

		[UnityEngine.Header("镜头过渡")]
		[SerializeField]
		public float lensCutBlendTime;

		[SerializeField]
		public CinemachineBlendDefinition.Style lensCutBlendType;

		[SerializeField]
		public AnimationCurve lensCutCustomBlendCurve;

		[SerializeField]
		[Tooltip("过渡路径类型")]
		public CinemachineVirtualCameraBase.BlendHint blendHint;

		[UnityEngine.Header("镜头跟随")]
		[SerializeField]
		public HangingPerformType followPerform;

		[UnityEngine.Header("镜头看向")]
		[SerializeField]
		public HangingPerformType lookAtPerform;

		[SerializeField]
		public bool customLookAtTarget;

		[SerializeField]
		public float customLookATargetDistance = 1908845755;

		[UnityEngine.Header("镜头参数偏移")]
		[SerializeField]
		public float FOVOffset;

		[SerializeField]
		public float screenRotateOffset;

		[SerializeField]
		public float screenHorizontalOffset;

		[SerializeField]
		public float screenVerticalOffset;

		[SerializeField]
		public float circleAngleOffset;

		[SerializeField]
		public float pitchOffset;

		[SerializeField]
		public float distanceOffset;

		[SerializeField]
		public Vector3 cameraPositionOffset = Vector3.zero;

		[UnityEngine.Header("运镜")]
		[SerializeField]
		public bool useCamMove;

		[SerializeField]
		public CinemachineBlendDefinition.Style camMoveBlendStyle = (CinemachineBlendDefinition.Style)(1);

		[SerializeField]
		public AnimationCurve camMoveCustromBlendCurve;

		[SerializeField]
		public float camMoveTime = 1908845755;

		[SerializeField]
		public bool camMoveReverse;

		[SerializeField]
		public CamMovementType camMoveType;

		[SerializeField]
		public float camMoveZoomDistance;

		[SerializeField]
		public float camMovePanHorizontal;

		[SerializeField]
		public float camMovePanVertical;

		[SerializeField]
		public float camMovePanRoll;

		[SerializeField]
		public float camMoveTrackHorizontal;

		[SerializeField]
		public float camMoveTrackVertical;

		[SerializeField]
		public float camMoveCircleAngle;

		[SerializeField]
		public float camHitchcock;

		[UnityEngine.Header("镜头抖动")]
		[SerializeField]
		public bool useCamShake;

		[SerializeField]
		public NoiseSettings camShakeType;

		[SerializeField]
		public float camShakeAmpli = 1657413863;

		[SerializeField]
		public float camShakeFreq = 1908845755;

		[UnityEngine.Header("自动化俯仰")]
		[SerializeField]
		public bool autoPatch;

		[SerializeField]
		public float minHeight = 290790375;

		[SerializeField]
		public float maxHeight = 960791609;

		[SerializeField]
		public float minPatchOffset;

		[SerializeField]
		public float maxPatchOffset = 1657413863;

		[UnityEngine.Header("相机截面")]
		[SerializeField]
		public float nearClipPlane = 755033775;

		[SerializeField]
		public float farClipPlane = 474423589;

		[UnityEngine.Header("其他")]
		[SerializeField]
		public bool filterWeakLensChanges;

		public override string info
		{
			get
			{
				int num = 1;
				CEditorCameraAsset cEditorCameraAsset = default;
				while (true)
				{
					switch (num)
					{
					default:
						cEditorCameraAsset = ((TbCEditorCameraAsset)(((Tables)(CfgManager.tables)).TbCEditorCameraAsset)).GetOrDefault((CamID));
						if (cEditorCameraAsset != null)
						{
							break;
						}
						return "单一镜头配置";
					case 0:
						return ((CEditorCameraAsset)(cEditorCameraAsset)).Detail;
					}
					num = 0;
				}
			}
		}

		private IEnumerable TargetTagConfig()
		{
			int num = 4;
			CCameraTransTrack cCameraTransTrack = default;
			Func<LogicCameraGroupInfo, string> func2 = default;
			List<LogicCameraGroupInfo> list2 = default;
			Func<LogicCameraGroupInfo, string> func = default;
			List<LogicCameraGroupInfo> list = default;
			while (true)
			{
				List<LogicCameraGroupInfo> list4;
				Func<LogicCameraGroupInfo, string> func4;
				List<LogicCameraGroupInfo> list3;
				Func<LogicCameraGroupInfo, string> func3;
				switch (num)
				{
				case 10:
					return ((StorySceneManager)(StationTemplateManager.instance)).GetTargetSlotsList();
				case 9:
					if (StationTemplateManager.instance.logicCameraGroups != null)
					{
						num = 3;
						break;
					}
					goto IL_0136;
				case 0:
					list4 = StationTemplateManager.GetTargetSlotsListV3((cCameraTransTrack.CamTemplateID));
					func4 = <>c.<>9__2_0;
					if (func4 == null)
					{
						func2 = func4;
						list2 = list4;
						num = 5;
						break;
					}
					goto IL_01ce;
				default:
					cCameraTransTrack = ((Slate.ActionClip)(this)).parent as CCameraTransTrack;
					if ((UnityEngine.Object)(cCameraTransTrack) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_018c;
				case 7:
					if ((UnityEngine.Object)(StationTemplateManager.instance) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_0136;
				case 2:
					if (cCameraTransTrack.CamTemplateID != 0)
					{
						num = 0;
						break;
					}
					goto IL_018c;
				case 5:
					list4 = list2;
					func4 = (<>c.<>9__2_0 = (LogicCameraGroupInfo x) => x.targetSlotsTag);
					goto IL_01ce;
				case 8:
					list3 = StationTemplateManager.GetTargetSlotsListV3((10000));
					func3 = <>c.<>9__2_1;
					if (func3 == null)
					{
						func = func3;
						list = list3;
						num = 6;
						break;
					}
					goto IL_01ea;
				case 3:
					if (StationTemplateManager.instance.logicCameraGroups.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 10;
						break;
					}
					goto IL_0136;
				case 6:
					list3 = list;
					func3 = (<>c.<>9__2_1 = (LogicCameraGroupInfo x) => x.targetSlotsTag);
					goto IL_01ea;
				case 1:
					return ((IEnumerable<LogicCameraGroupInfo>)(list2)).Select((Func<LogicCameraGroupInfo, string>)(func2));
				case 11:
					{
						return ((IEnumerable<LogicCameraGroupInfo>)(list)).Select((Func<LogicCameraGroupInfo, string>)(func));
					}
					IL_0136:
					num = 8;
					break;
					IL_01ea:
					func = func3;
					list = list3;
					num = 11;
					break;
					IL_01ce:
					func2 = func4;
					list2 = list4;
					num = 1;
					break;
					IL_018c:
					num = 7;
					break;
				}
			}
		}

		public string GetTargetTag()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (TargetTag != null)
					{
						num = 1;
						break;
					}
					return null;
				case 3:
					return ((CSingleCameraTransClip)(this)).RebindTargetTag();
				default:
					num = ((!RebindWithFirstActor) ? 0 : 3);
					break;
				case 1:
					return TargetTag;
				}
			}
		}

		private string RebindTargetTag()
		{
			int num = 0;
			Cutscene cutscene2 = default;
			Cutscene cutscene = default;
			DialogueActorGroup dialogueActorGroup = default;
			int num2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
					obj = ((Slate.ActionClip)(this)).root as Cutscene;
					if (obj == null)
					{
						cutscene2 = (Cutscene)obj;
						num = 3;
						continue;
					}
					goto IL_0083;
				case 2:
					cutscene = cutscene2;
					if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					obj = ((UnityEngine.Component)(this)).GetComponentInParent<Cutscene>((((byte)(1))) != 0);
					goto IL_0083;
				case 1:
					{
						List<CutsceneGroup>.Enumerator enumerator = cutscene.groups.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0115:
								num = 6;
								while (true)
								{
									switch (num)
									{
									case 7:
										num = (dialogueActorGroup.UseCultivationPosition ? 11 : 3);
										continue;
									case 2:
										return "B";
									case 9:
										if (((Slate.ActionClip)(this)).root == null)
										{
											num = 4;
											continue;
										}
										goto IL_0169;
									case 0:
										return "C";
									case 8:
										return "A";
									case 10:
										if (dialogueActorGroup.UseCultivationPosition)
										{
											num = 9;
											continue;
										}
										goto IL_0169;
									case 3:
										num2 = dialogueActorGroup.SlotID;
										goto IL_0136;
									case 5:
										return "D";
									case 12:
										switch (num2 - (1))
										{
										case 0:
											num = 8;
											continue;
										case 3:
											num = 5;
											continue;
										case 2:
											num = 0;
											continue;
										case 1:
											num = 2;
											continue;
										}
										goto end_IL_00a6;
									case 11:
										num2 = dialogueActorGroup.CultivationPosition + ExprUtility.Xor((-2097817526), (-2097817525));
										goto IL_0136;
									case 6:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_00a6;
									case 4:
										{
											return null;
										}
										IL_0169:
										num = 7;
										continue;
										IL_0136:
										num = 12;
										continue;
									}
									dialogueActorGroup = enumerator.Current as DialogueActorGroup;
									if ((object)dialogueActorGroup != null)
									{
										num = 10;
										continue;
									}
									goto IL_0115;
									continue;
									end_IL_00a6:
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
					IL_0083:
					cutscene2 = (Cutscene)obj;
					num = 2;
					continue;
				}
				break;
			}
			return null;
		}

		private IEnumerable camShakeTypeConfig()
		{
			int num = 0;
			Func<NoiseSettings, ValueDropdownItem> func = default;
			List<NoiseSettings> list = default;
			while (true)
			{
				List<NoiseSettings> list2;
				Func<NoiseSettings, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = new List<NoiseSettings>();
					func2 = <>c.<>9__42_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 1;
						break;
					}
					goto IL_0056;
				case 1:
					list2 = list;
					func2 = (<>c.<>9__42_0 = (NoiseSettings x) =>
					{
						int num2 = 1;
						object text = default;
						while (true)
						{
							string text2;
							switch (num2)
							{
							default:
								text2 = ((UnityEngine.Object)(x)).name;
								if (text2 == null)
								{
									text = text2;
									num2 = 0;
									break;
								}
								goto IL_0044;
							case 0:
								text2 = "";
								goto IL_0044;
							case 2:
								{
									return new ValueDropdownItem((string)text, x);
								}
								IL_0044:
								text = text2;
								num2 = 2;
								break;
							}
						}
					});
					goto IL_0056;
				case 2:
					{
						return ((IEnumerable<NoiseSettings>)(list)).Select((Func<NoiseSettings, ValueDropdownItem>)(func));
					}
					IL_0056:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		private bool showCamShakeType()
		{
			return useCamShake;
		}

		[AsyncStateMachine(typeof(<Prepare>d__56))]
		public unsafe ETTask Prepare()
		{
			<Prepare>d__56 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CSingleCameraTransClip.<Prepare>d__56*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void GetDependencies(List<string> lstRes)
		{
			int num = 0;
			CCameraTransTrack cCameraTransTrack = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					StationTemplateManager.AddCameraGroupDependency((cCameraTransTrack.CamTemplateID), (string)(((CSingleCameraTransClip)(this)).GetTargetTag()), (List<string>)(lstRes));
					return;
				}
				cCameraTransTrack = ((UnityEngine.Component)(this)).GetComponent<CCameraTransTrack>();
				if ((UnityEngine.Object)(cCameraTransTrack) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected override void OnEnter()
		{
			int num = 27;
			float num3 = default;
			float num5 = default;
			float num7 = default;
			float num9 = default;
			float num11 = default;
			float num13 = default;
			float num15 = default;
			int num17 = default;
			CameraPerformConfig cameraPerformConfig = default;
			float num59 = default;
			float num58 = default;
			float num57 = default;
			float num56 = default;
			float num55 = default;
			float num54 = default;
			float num53 = default;
			int num52 = default;
			CameraGroupIDTransParam cameraGroupIDTransParam = default;
			float num19 = default;
			float num21 = default;
			float num23 = default;
			float num25 = default;
			float num27 = default;
			float num29 = default;
			float num31 = default;
			int num33 = default;
			float num36 = default;
			float num37 = default;
			float num38 = default;
			float num39 = default;
			float num40 = default;
			float num41 = default;
			float num42 = default;
			int num43 = default;
			object obj3 = default;
			CameraPerformConfig cameraPerformConfig2 = default;
			Graph graph = default;
			Story story = default;
			CCameraTransTrack cCameraTransTrack = default;
			StoryInfo storyInfo = default;
			int? num34 = default;
			Cutscene cutscene3 = default;
			Cutscene cutscene2 = default;
			float num91 = default;
			float num90 = default;
			float num89 = default;
			float num88 = default;
			float num87 = default;
			float num86 = default;
			float num85 = default;
			int num84 = default;
			object obj7 = default;
			float num60 = default;
			float num61 = default;
			float num62 = default;
			float num63 = default;
			float num64 = default;
			float num65 = default;
			float num66 = default;
			int num67 = default;
			object obj4 = default;
			int? num35 = default;
			while (true)
			{
				int? num100;
				float num2;
				float num4;
				float num6;
				float num8;
				float num10;
				float num12;
				float num14;
				int num16;
				object obj;
				float num44;
				float num45;
				float num46;
				float num47;
				float num48;
				float num49;
				float num50;
				int num51;
				float num18;
				float num20;
				float num22;
				float num24;
				float num26;
				float num28;
				float num30;
				int num32;
				object obj2;
				float num92;
				float num93;
				float num94;
				float num95;
				float num96;
				float num97;
				float num98;
				int num99;
				object obj6;
				float num76;
				float num77;
				float num78;
				float num79;
				float num80;
				float num81;
				float num82;
				int num83;
				float num68;
				float num69;
				float num70;
				float num71;
				float num72;
				float num73;
				float num74;
				int num75;
				object obj5;
				switch (num)
				{
				case 21:
					num100 = null;
					goto IL_0b35;
				case 36:
					num2 = num3;
					num4 = num5;
					num6 = num7;
					num8 = num9;
					num10 = num11;
					num12 = num13;
					num14 = num15;
					num16 = num17;
					obj = null;
					goto IL_0c09;
				case 15:
				{
					cameraPerformConfig.followHangingOffset.x += camMoveTrackHorizontal;
					cameraPerformConfig.lookAtHangingOffset.x += camMoveTrackHorizontal;
					cameraPerformConfig.followHangingOffset.y += camMoveTrackVertical;
					ref float y = ref cameraPerformConfig.lookAtHangingOffset.y;
					y = ExprUtility.Add((y), (camMoveTrackVertical));
					cameraPerformConfig.cameraControllerData.cameraPositionOffset.x += camMoveTrackHorizontal;
					cameraPerformConfig.cameraControllerData.cameraPositionOffset.y += camMoveTrackVertical;
					goto IL_04da;
				}
				case 13:
					num100 = null;
					goto IL_0b35;
				case 38:
					num44 = num59;
					num45 = num58;
					num46 = num57;
					num47 = num56;
					num48 = num55;
					num49 = num54;
					num50 = num53;
					num51 = num52;
					if (!(UnityEngine.Object)(camShakeType) != (UnityEngine.Object)(null))
					{
						goto IL_0c43;
					}
					num52 = num51;
					num53 = num50;
					num54 = num49;
					num55 = num48;
					num56 = num47;
					num57 = num46;
					num58 = num45;
					num59 = num44;
					num = 16;
					break;
				case 33:
					cameraGroupIDTransParam = new CameraGroupIDTransParam();
					cameraGroupIDTransParam.camGroup = new List<CameraIDTransParam>();
					cameraGroupIDTransParam.camGroupTransInPerform = new CameraSwitchPerformConfig();
					cameraGroupIDTransParam.camGroupTransInPerform.blendStyle = lensCutBlendType;
					cameraGroupIDTransParam.camGroupTransInPerform.custromBlendCurve = lensCutCustomBlendCurve;
					cameraGroupIDTransParam.camGroupTransInPerform.blendTime = lensCutBlendTime;
					num = (camMoveReverse ? 1 : 25);
					break;
				case 34:
					num18 = num19;
					num20 = num21;
					num22 = num23;
					num24 = num25;
					num26 = num27;
					num28 = num29;
					num30 = num31;
					num32 = num33;
					obj2 = camShakeType;
					goto IL_0b97;
				case 24:
				{
					CameraControllerData cameraControllerData = StoryFlowCameraTools.MakeCameraControllerData((num36), (num37), (num38), (num39), (num40), (num41), (num42), (CinemachineVirtualCameraBase.BlendHint)(num43), (NoiseSettings)(obj3), (camShakeAmpli), (camShakeFreq), ((customLookAtTarget ? ((byte)1) : ((byte)0))) != 0, (customLookATargetDistance), (cameraPositionOffset));
					CameraSwitchPerformConfig cameraSwitchPerformConfig = StoryFlowCameraTools.MakeCameraSwitchPerformConfig((CinemachineBlendDefinition.Style)((int)camMoveBlendStyle), (AnimationCurve)(camMoveCustromBlendCurve), (1913848805));
					CameraAutoPerformConfig cameraAutoPerformConfig = StoryFlowCameraTools.MakeCameraAutoPerformConfig(((autoPatch ? ((byte)1) : ((byte)0))) != 0, (minHeight), (maxHeight), (minPatchOffset), (maxPatchOffset));
					cameraPerformConfig2 = StoryFlowCameraTools.MakeCameraPerformConfig((CameraControllerData)(cameraControllerData), (CameraSwitchPerformConfig)(cameraSwitchPerformConfig), (CameraAutoPerformConfig)(cameraAutoPerformConfig), (HangingPerformType)((int)followPerform), (HangingPerformType)((int)lookAtPerform), (cameraPositionOffset), (cameraPositionOffset), (1913848805), (((byte)(0))) != 0);
					num44 = FOVOffset;
					num45 = screenRotateOffset;
					num46 = screenHorizontalOffset;
					num47 = screenVerticalOffset;
					num48 = circleAngleOffset;
					num49 = pitchOffset;
					num50 = distanceOffset;
					num51 = (int)blendHint;
					if (useCamShake)
					{
						num52 = num51;
						num53 = num50;
						num54 = num49;
						num55 = num48;
						num56 = num47;
						num57 = num46;
						num58 = num45;
						num59 = num44;
						num = 38;
						break;
					}
					goto IL_0c43;
				}
				case 2:
					num18 = num19;
					num20 = num21;
					num22 = num23;
					num24 = num25;
					num26 = num27;
					num28 = num29;
					num30 = num31;
					num32 = num33;
					obj2 = null;
					goto IL_0b97;
				case 11:
					num2 = num3;
					num4 = num5;
					num6 = num7;
					num8 = num9;
					num10 = num11;
					num12 = num13;
					num14 = num15;
					num16 = num17;
					obj = camShakeType;
					goto IL_0c09;
				case 20:
				{
					Story story2 = ((Graph)(graph)).Agent<Story>();
					if (story2 == null)
					{
						story = story2;
						num = 0;
					}
					else
					{
						story = story2;
						num = 35;
					}
					break;
				}
				case 0:
					num100 = null;
					goto IL_0b35;
				case 1:
					cameraPerformConfig2.cameraSwitchPerform.blendTime = camMoveTime;
					cameraGroupIDTransParam.camGroup.Add(new CameraIDTransParam
					{
						camID = CamID,
						cameraPerformConfig = cameraPerformConfig
					});
					cameraGroupIDTransParam.camGroup.Add(new CameraIDTransParam
					{
						camID = CamID,
						cameraPerformConfig = cameraPerformConfig2
					});
					goto IL_0243;
				case 26:
					((CCameraTransTrack)(cCameraTransTrack)).InitStationTemplateOriginalTransform((string)(CamPickerName));
					goto IL_0385;
				case 3:
				{
					cameraPerformConfig.followHangingOffset.z += camMoveZoomDistance;
					cameraPerformConfig.lookAtHangingOffset.z += camMoveZoomDistance;
					ref float z2 = ref cameraPerformConfig.cameraControllerData.cameraPositionOffset.z;
					z2 = ExprUtility.Add((z2), (camMoveZoomDistance));
					goto IL_04da;
				}
				case 35:
				{
					StoryInfo storyInfo2 = ((Story)(story)).StoryInfo;
					if (storyInfo2 == null)
					{
						storyInfo = storyInfo2;
						num = 13;
					}
					else
					{
						storyInfo = storyInfo2;
						num = 30;
					}
					break;
				}
				case 31:
					((StorySceneManager)(StationTemplateManager.instance)).SetCameraGroup((CameraGroupIDTransParam)(cameraGroupIDTransParam), (string)(((CSingleCameraTransClip)(this)).GetTargetTag()), ((filterWeakLensChanges ? ((byte)1) : ((byte)0))) != 0, (nearClipPlane), (farClipPlane), (num34));
					return;
				case 25:
					cameraPerformConfig.cameraSwitchPerform.blendTime = camMoveTime;
					cameraGroupIDTransParam.camGroup.Add(new CameraIDTransParam
					{
						camID = CamID,
						cameraPerformConfig = cameraPerformConfig2
					});
					cameraGroupIDTransParam.camGroup.Add(new CameraIDTransParam
					{
						camID = CamID,
						cameraPerformConfig = cameraPerformConfig
					});
					goto IL_0243;
				case 30:
					num100 = storyInfo.id;
					goto IL_0b35;
				case 12:
				{
					CameraControllerData cameraControllerData5 = cameraPerformConfig.cameraControllerData;
					cameraControllerData5.screenHorizontalOffset = ExprUtility.Add((cameraControllerData5.screenHorizontalOffset), (camMovePanHorizontal));
					CameraControllerData cameraControllerData6 = cameraPerformConfig.cameraControllerData;
					cameraControllerData6.screenVerticalOffset = ExprUtility.Add((cameraControllerData6.screenVerticalOffset), (camMovePanVertical));
					CameraControllerData cameraControllerData7 = cameraPerformConfig.cameraControllerData;
					cameraControllerData7.screenRotateOffset = ExprUtility.Add((cameraControllerData7.screenRotateOffset), (camMovePanRoll));
					goto IL_04da;
				}
				case 9:
					num92 = num3;
					num93 = num5;
					num94 = num7;
					num95 = num9;
					num96 = num11;
					num97 = num13;
					num98 = num15;
					num99 = num17;
					if (!(UnityEngine.Object)(camShakeType) != (UnityEngine.Object)(null))
					{
						goto IL_0bd1;
					}
					num17 = num99;
					num15 = num98;
					num13 = num97;
					num11 = num96;
					num9 = num95;
					num7 = num94;
					num5 = num93;
					num3 = num92;
					num = 11;
					break;
				case 6:
				{
					Graph sourceGraph = cutscene3.sourceGraph;
					if (sourceGraph == null)
					{
						graph = sourceGraph;
						num = 21;
					}
					else
					{
						graph = sourceGraph;
						num = 20;
					}
					break;
				}
				case 19:
					num100 = null;
					goto IL_0b35;
				case 8:
					obj6 = ((Slate.ActionClip)(this)).root as Cutscene;
					if (obj6 == null)
					{
						cutscene2 = (Cutscene)obj6;
						num = 10;
						break;
					}
					goto IL_0ab7;
				case 22:
				{
					cameraPerformConfig.followHangingOffset.z -= camMoveZoomDistance;
					ref float z = ref cameraPerformConfig.lookAtHangingOffset.z;
					z = ExprUtility.Subtract((z), (camMoveZoomDistance));
					cameraPerformConfig.cameraControllerData.cameraPositionOffset.z -= camMoveZoomDistance;
					goto IL_04da;
				}
				case 32:
				{
					CameraControllerData cameraControllerData4 = StoryFlowCameraTools.MakeCameraControllerData((num91), (num90), (num89), (num88), (num87), (num86), (num85), (CinemachineVirtualCameraBase.BlendHint)(num84), (NoiseSettings)(obj7), (camShakeAmpli), (camShakeFreq), ((customLookAtTarget ? ((byte)1) : ((byte)0))) != 0, (customLookATargetDistance), (cameraPositionOffset));
					CameraSwitchPerformConfig cameraSwitchPerformConfig3 = StoryFlowCameraTools.MakeCameraSwitchPerformConfig((CinemachineBlendDefinition.Style)((int)lensCutBlendType), (AnimationCurve)(lensCutCustomBlendCurve), (lensCutBlendTime));
					CameraAutoPerformConfig cameraAutoPerformConfig3 = StoryFlowCameraTools.MakeCameraAutoPerformConfig(((autoPatch ? ((byte)1) : ((byte)0))) != 0, (minHeight), (maxHeight), (minPatchOffset), (maxPatchOffset));
					CameraPerformConfig cameraPerformConfig3 = StoryFlowCameraTools.MakeCameraPerformConfig((CameraControllerData)(cameraControllerData4), (CameraSwitchPerformConfig)(cameraSwitchPerformConfig3), (CameraAutoPerformConfig)(cameraAutoPerformConfig3), (HangingPerformType)((int)followPerform), (HangingPerformType)((int)lookAtPerform), (cameraPositionOffset), (cameraPositionOffset), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((StorySceneManager)(StationTemplateManager.instance)).SetSingleCamera((CameraIDTransParam)(new CameraIDTransParam
					{
						camID = CamID,
						cameraPerformConfig = cameraPerformConfig3
					}), (string)(((CSingleCameraTransClip)(this)).GetTargetTag()), ((filterWeakLensChanges ? ((byte)1) : ((byte)0))) != 0, (nearClipPlane), (farClipPlane), (num34));
					return;
				}
				case 14:
				{
					CameraControllerData cameraControllerData3 = cameraPerformConfig.cameraControllerData;
					cameraControllerData3.circleAngleOffset = ExprUtility.Add((cameraControllerData3.circleAngleOffset), (camMoveCircleAngle));
					cameraPerformConfig.cameraControllerData.blendHint = (CinemachineVirtualCameraBase.BlendHint)2;
					cameraPerformConfig2.cameraControllerData.blendHint = (CinemachineVirtualCameraBase.BlendHint)2;
					goto IL_04da;
				}
				case 7:
					num92 = FOVOffset;
					num93 = screenRotateOffset;
					num94 = screenHorizontalOffset;
					num95 = screenVerticalOffset;
					num96 = circleAngleOffset;
					num97 = pitchOffset;
					num98 = distanceOffset;
					num99 = (int)blendHint;
					if (useCamShake)
					{
						num17 = num99;
						num15 = num98;
						num13 = num97;
						num11 = num96;
						num9 = num95;
						num7 = num94;
						num5 = num93;
						num3 = num92;
						num = 9;
						break;
					}
					goto IL_0bd1;
				case 5:
					cameraPerformConfig.cameraControllerData.FOVOffset += camHitchcock;
					goto IL_04da;
				case 29:
					num76 = FOVOffset;
					num77 = screenRotateOffset;
					num78 = screenHorizontalOffset;
					num79 = screenVerticalOffset;
					num80 = circleAngleOffset;
					num81 = pitchOffset;
					num82 = distanceOffset;
					num83 = (int)blendHint;
					if (useCamShake)
					{
						num33 = num83;
						num31 = num82;
						num29 = num81;
						num27 = num80;
						num25 = num79;
						num23 = num78;
						num21 = num77;
						num19 = num76;
						num = 17;
						break;
					}
					goto IL_0b5f;
				case 16:
					num68 = num59;
					num69 = num58;
					num70 = num57;
					num71 = num56;
					num72 = num55;
					num73 = num54;
					num74 = num53;
					num75 = num52;
					obj5 = camShakeType;
					goto IL_0c7b;
				case 10:
					obj6 = ((UnityEngine.Component)(this)).GetComponentInParent<Cutscene>((((byte)(1))) != 0);
					goto IL_0ab7;
				case 17:
					num76 = num19;
					num77 = num21;
					num78 = num23;
					num79 = num25;
					num80 = num27;
					num81 = num29;
					num82 = num31;
					num83 = num33;
					if (!(UnityEngine.Object)(camShakeType) != (UnityEngine.Object)(null))
					{
						goto IL_0b5f;
					}
					num33 = num83;
					num31 = num82;
					num29 = num81;
					num27 = num80;
					num25 = num79;
					num23 = num78;
					num21 = num77;
					num19 = num76;
					num = 34;
					break;
				case 4:
					num68 = num59;
					num69 = num58;
					num70 = num57;
					num71 = num56;
					num72 = num55;
					num73 = num54;
					num74 = num53;
					num75 = num52;
					obj5 = null;
					goto IL_0c7b;
				case 28:
				{
					CameraControllerData cameraControllerData2 = StoryFlowCameraTools.MakeCameraControllerData((num60), (num61), (num62), (num63), (num64), (num65), (num66), (CinemachineVirtualCameraBase.BlendHint)(num67), (NoiseSettings)(obj4), (camShakeAmpli), (camShakeFreq), ((customLookAtTarget ? ((byte)1) : ((byte)0))) != 0, (customLookATargetDistance), (cameraPositionOffset));
					CameraSwitchPerformConfig cameraSwitchPerformConfig2 = StoryFlowCameraTools.MakeCameraSwitchPerformConfig((CinemachineBlendDefinition.Style)((int)camMoveBlendStyle), (AnimationCurve)(camMoveCustromBlendCurve), (1913848805));
					CameraAutoPerformConfig cameraAutoPerformConfig2 = StoryFlowCameraTools.MakeCameraAutoPerformConfig(((autoPatch ? ((byte)1) : ((byte)0))) != 0, (minHeight), (maxHeight), (minPatchOffset), (maxPatchOffset));
					cameraPerformConfig = StoryFlowCameraTools.MakeCameraPerformConfig((CameraControllerData)(cameraControllerData2), (CameraSwitchPerformConfig)(cameraSwitchPerformConfig2), (CameraAutoPerformConfig)(cameraAutoPerformConfig2), (HangingPerformType)((int)followPerform), (HangingPerformType)((int)lookAtPerform), (cameraPositionOffset), (cameraPositionOffset), (1913848805), (((byte)(0))) != 0);
					switch (camMoveType)
					{
					case CamMovementType.ZoomOut:
						num = 3;
						goto end_IL_0009;
					case CamMovementType.Pan:
						num = 12;
						goto end_IL_0009;
					case CamMovementType.Circle:
						num = 14;
						goto end_IL_0009;
					case CamMovementType.Hitchcock:
						num = 5;
						goto end_IL_0009;
					case CamMovementType.Track:
						num = 15;
						goto end_IL_0009;
					case CamMovementType.ZoomIn:
						num = 22;
						goto end_IL_0009;
					}
					goto IL_04da;
				}
				case 37:
					num34 = num35;
					num = ((!useCamMove) ? 29 : 7);
					break;
				default:
					if ((UnityEngine.Object)(StationTemplateManager.instance) != (UnityEngine.Object)(null))
					{
						num = 23;
						break;
					}
					return;
				case 18:
				{
					Cutscene cutscene = cutscene2;
					if ((object)cutscene == null)
					{
						cutscene3 = cutscene;
						num = 19;
					}
					else
					{
						cutscene3 = cutscene;
						num = 6;
					}
					break;
				}
				case 23:
					{
						cCameraTransTrack = ((Slate.ActionClip)(this)).parent as CCameraTransTrack;
						if ((UnityEngine.Object)(cCameraTransTrack) != (UnityEngine.Object)(null))
						{
							num = 26;
							break;
						}
						goto IL_0385;
					}
					IL_04da:
					num = 33;
					break;
					IL_0c7b:
					obj4 = obj5;
					num67 = num75;
					num66 = num74;
					num65 = num73;
					num64 = num72;
					num63 = num71;
					num62 = num70;
					num61 = num69;
					num60 = num68;
					num = 28;
					break;
					IL_0b97:
					obj7 = obj2;
					num84 = num32;
					num85 = num30;
					num86 = num28;
					num87 = num26;
					num88 = num24;
					num89 = num22;
					num90 = num20;
					num91 = num18;
					num = 32;
					break;
					IL_0b5f:
					num33 = num83;
					num31 = num82;
					num29 = num81;
					num27 = num80;
					num25 = num79;
					num23 = num78;
					num21 = num77;
					num19 = num76;
					num = 2;
					break;
					IL_0c09:
					obj3 = obj;
					num43 = num16;
					num42 = num14;
					num41 = num12;
					num40 = num10;
					num39 = num8;
					num38 = num6;
					num37 = num4;
					num36 = num2;
					num = 24;
					break;
					IL_0ab7:
					cutscene2 = (Cutscene)obj6;
					num = 18;
					break;
					IL_0bd1:
					num17 = num99;
					num15 = num98;
					num13 = num97;
					num11 = num96;
					num9 = num95;
					num7 = num94;
					num5 = num93;
					num3 = num92;
					num = 36;
					break;
					IL_0c43:
					num52 = num51;
					num53 = num50;
					num54 = num49;
					num55 = num48;
					num56 = num47;
					num57 = num46;
					num58 = num45;
					num59 = num44;
					num = 4;
					break;
					IL_0b35:
					num35 = num100;
					num = 37;
					break;
					IL_0385:
					num = 8;
					break;
					IL_0243:
					num = 31;
					break;
					end_IL_0009:
					break;
				}
			}
		}

		protected override void OnUpdate(float time, float previousTime)
		{
		}

		protected override void OnExit()
		{
		}

		protected override void OnReverseEnter()
		{
		}

		protected override void OnReverse()
		{
		}
	}
}
