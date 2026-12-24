namespace Slate.ActionClips
{
	[Name("看向配置")]
	[Attachable(new System.Type[] { typeof(CLookAtTransTrack) })]
	[Category("C类编辑器")]
	public class CLookAtTransClip : ActorActionClip, IPrepareAbleClip
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<LogicCameraGroupInfo, string> <>9__4_0;

			public static Func<string, bool> <>9__4_1;

			public static Func<string, bool> <>9__4_2;

			public static Func<LogicCameraGroupInfo, string> <>9__4_3;

			public static Func<string, bool> <>9__4_4;

			internal string <TargetTagConfig>b__4_0(LogicCameraGroupInfo x)
			{
				return x.targetSlotsTag;
			}

			internal bool <TargetTagConfig>b__4_1(string x)
			{
				return x.Length == (1);
			}

			internal bool <TargetTagConfig>b__4_2(string x)
			{
				return x.Length == (1);
			}

			internal string <TargetTagConfig>b__4_3(LogicCameraGroupInfo x)
			{
				return x.targetSlotsTag;
			}

			internal bool <TargetTagConfig>b__4_4(string x)
			{
				return x.Length == (1);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass45_0
		{
			public GameObject actor;

			internal bool <CheckActorIsUnderStationTemplateControl>b__0(ActorSlotInfo slot)
			{
				return (object)slot.actor == actor;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__43 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CLookAtTransClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CLookAtTransClip cLookAtTransClip = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((Slate.ActionClip)(cLookAtTransClip)).OnEnter();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0064;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0064;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0064:
							num2 = 3;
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

		[UnityEngine.Header("Look Target")]
		[Tooltip("Root 根骨骼前向朝向，Head 动画中头部前向朝向")]
		public FLookAnimator.EReferenceType referenceType;

		public LookAtDataCollector.LookAtTargetType lookAtTargetType;

		public string TargetTag = "";

		public bool writeBodyTargetManually;

		public string manuallyTargetTag = "";

		public LookAtDataCollector.LookAtBodyTarget bodyTarget;

		public string lookAtTargetTag = "";

		[UnityEngine.Header("Reference Pose Follow 参考姿态跟随")]
		[Tooltip("仅 Root 模式且有看向目标时生效。触发时立即捕获参考姿态（头部局部朝向、看向起点），开启后逐帧缓慢跟随当前动画，修正动作切换后残留的参考偏差；关闭则保持触发时的参考")]
		public bool referencePoseFollow = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[Tooltip("向当前动画姿态靠拢的速率(1/秒，帧率无关)；越小越接近固定参考、保留的头部动画越多")]
		[SliderSuffix(0.05f, 2f, SliderSuffixAttribute.SuffixMode.FromMinToMax, "")]
		public float referencePoseFollowSpeed = 1908845755;

		[Tooltip("跟随速度自触发起按衰减时长线性降到 0，此后参考固定；每次触发重新计时。关闭则全程恒速跟随")]
		public bool referencePoseFollowDecay = (byte)(1) != 0;

		[Tooltip("跟随速度从设定值线性降到 0 所需时间(秒)")]
		[SliderSuffix(0.1f, 10f, SliderSuffixAttribute.SuffixMode.FromMinToMax, "")]
		public float referencePoseFollowDecayDuration = -875652431;

		[UnityEngine.Header("Body Look Parameter 头部看向参数")]
		[Tooltip("1为完全扭转朝向目标，0为不扭转保持原动画")]
		[SliderSuffix(0f, 1f, SliderSuffixAttribute.SuffixMode.FromMinToMax, "")]
		public float bodyLookAtStrenth = 1671585825;

		[Tooltip("角色身体（包含头部）转向目标的时间，0为自动计算平滑转动时间，>0以设置手动平滑转动时间")]
		[SliderSuffix(0f, 2f, SliderSuffixAttribute.SuffixMode.FromMinToMax, "")]
		public float bodyRotateDuration;

		[Tooltip("转头时的缓动函数类型，CubicEaseInOut较快，SmoothStepEaseInOut更平滑")]
		public FLookAnimator.EEasingType bodyRotateSmoothType;

		[Tooltip("当物体在角色身体正前方多少度以内才看向目标")]
		[SliderSuffix(0f, 180f, SliderSuffixAttribute.SuffixMode.FromMinToMax, "")]
		public float bodyLookRange = -688691314;

		[Tooltip("脊柱旋转时肩臂骨骼的反向补偿权重，0=不补偿(手臂随脊柱转)，1=完全补偿(手臂保持原动画)。不同 Clip 可配不同值，切换时按下方过渡时长平滑过渡")]
		[SliderSuffix(0f, 1f, SliderSuffixAttribute.SuffixMode.FromMinToMax, "")]
		public float compensationWeight;

		[Tooltip("从一个 Clip 的补偿权重过渡到当前 Clip 的补偿权重所需时间(秒)，0=立即切换无过渡")]
		[SliderSuffix(0f, 3f, SliderSuffixAttribute.SuffixMode.FromMinToMax, "")]
		public float compensationWeightBlendTime = 1908845755;

		[UnityEngine.Header("Eye Look Parameter 眼睛看向参数")]
		[Tooltip("0为保持原动画，1为扭转头部完全朝向目标")]
		[SliderSuffix(0f, 1f, SliderSuffixAttribute.SuffixMode.FromMinToMax, "")]
		public float eyesLookAtStrenth = 1908845755;

		[Tooltip("多长时间过渡到当前强度，除非初始化需要快速提高强度，否则请勿调整")]
		[SliderSuffix(0f, 1f, SliderSuffixAttribute.SuffixMode.FromMinToMax, "")]
		public float eyeWeightBlendTime = 1671585825;

		[Tooltip("当物体移动时，眼睛跟随目标速度")]
		[SliderSuffix(0f, 1f, SliderSuffixAttribute.SuffixMode.FromMinToMax, "")]
		public float eyesRotateSpeed = 2016692562;

		[Tooltip("当物体在角色头部正前方多少度以内才看向目标")]
		[SliderSuffix(0f, 180f, SliderSuffixAttribute.SuffixMode.FromMinToMax, "")]
		public float eyesLookRange = -688691314;

		[UnityEngine.Header("Eye Random Parameter 眼动参数")]
		[SliderSuffix(0f, 1f, SliderSuffixAttribute.SuffixMode.FromMinToMax, "")]
		[Tooltip("闪动功能开启量")]
		public float eyesRandomMoveAmount = 1908845755;

		[Tooltip("触发眼部闪动的频率")]
		[SliderSuffix(0f, 1f, SliderSuffixAttribute.SuffixMode.FromMinToMax, "")]
		public float eyesRandomMoveSpeed = 2016692562;

		[Tooltip("眼部闪动在上下方向与左右方向的最大幅度")]
		public Vector2 eyesRandomScaleVH = new Vector2(1671585825, 1671585825);

		[Tooltip("不明确时选择default")]
		public FEyesAnimator.FERandomMovementType eyesRandomMoveType;

		private GameObject performer;

		private LookAtManager _aimSystem;

		private CharacterPerformMaster _animMaster;

		private bool _entered;

		private bool IsReferencePoseFollowApplicable
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return (uint)lookAtTargetType > (uint)ExprUtility.Multiply((-1691519837), (0));
					case 0:
						return (byte)(0) != 0;
					}
					num = ((referenceType == FLookAnimator.EReferenceType.Root) ? 1 : 0);
				}
			}
		}

		private bool ShowReferencePoseFollowOptions
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return referencePoseFollow;
					case 0:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = (((CLookAtTransClip)(this)).IsReferencePoseFollowApplicable ? 1 : 0);
				}
			}
		}

		private bool ShowReferencePoseFollowDecayDuration
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return referencePoseFollowDecay;
					case 2:
						return (byte)(0) != 0;
					}
					num = (((CLookAtTransClip)(this)).ShowReferencePoseFollowOptions ? 1 : 2);
				}
			}
		}

		public override string info
		{
			get
			{
				int num = 4;
				object obj = default;
				string text = default;
				while (true)
				{
					switch (num)
					{
					default:
						obj = ((referenceType == FLookAnimator.EReferenceType.Root) ? "Root" : "Head");
						num = 6;
						break;
					case 1:
						num = (string.IsNullOrEmpty(lookAtTargetTag) ? 5 : 0);
						break;
					case 0:
						return ZString.Concat((string)("GameObject: "), (string)(lookAtTargetTag), (string)(" [ref: "), (string)(text), (string)("]"));
					case 2:
						return ZString.Concat((string)("Camera [ref: "), (string)(text), (string)("]"));
					case 5:
						return ZString.Concat((string)("GameObjectTag: Null [ref: "), (string)(text), (string)("]"));
					case 3:
						return ZString.Concat((string)("Actor "), (string)(((CLookAtTransClip)(this)).GetTargetTag()), (string)(": "), (string)(bodyTarget.ToString()), (string)(" [ref: "), (string)(text), (string)("]"));
					case 6:
						text = (string)obj;
						switch (lookAtTargetType)
						{
						case LookAtDataCollector.LookAtTargetType.GameObject:
							num = 1;
							break;
						case LookAtDataCollector.LookAtTargetType.None:
							return "None";
						case LookAtDataCollector.LookAtTargetType.Camera:
							num = 2;
							break;
						case LookAtDataCollector.LookAtTargetType.ActorBody:
							num = 3;
							break;
						default:
							return "看向配置";
						}
						break;
					}
				}
			}
		}

		public override bool isValid => (byte)(1) != 0;

		private IEnumerable LookAtRefModeOptions()
		{
			ValueDropdownItem[] array = new ValueDropdownItem[2];
			array[0] = new ValueDropdownItem("以[角色前向朝向]为基准计算", (FLookAnimator.EReferenceType)ExprUtility.Multiply((-1691519837), (0)));
			array[1] = new ValueDropdownItem("以[当前头部朝向]为基准计算", (FLookAnimator.EReferenceType)(1));
			return array;
		}

		private IEnumerable TargetTagConfig()
		{
			int num = 6;
			List<LogicCameraGroupInfo> list6 = default;
			Func<LogicCameraGroupInfo, string> func9 = default;
			Func<string, bool> func10 = default;
			IEnumerable<string> enumerable4 = default;
			Func<LogicCameraGroupInfo, string> func7 = default;
			List<LogicCameraGroupInfo> list4 = default;
			Func<string, bool> func = default;
			IEnumerable<string> enumerable = default;
			List<string> list2 = default;
			Func<string, bool> func3 = default;
			int num2 = default;
			while (true)
			{
				IEnumerable<string> enumerable3;
				Func<string, bool> func5;
				List<LogicCameraGroupInfo> list5;
				Func<LogicCameraGroupInfo, string> func8;
				List<LogicCameraGroupInfo> list3;
				Func<LogicCameraGroupInfo, string> func6;
				IEnumerable<string> enumerable2;
				Func<string, bool> func4;
				List<string> list;
				Func<string, bool> func2;
				switch (num)
				{
				case 16:
					enumerable3 = ((IEnumerable<LogicCameraGroupInfo>)(list6)).Select((Func<LogicCameraGroupInfo, string>)(func9));
					func5 = <>c.<>9__4_1;
					if (func5 == null)
					{
						func10 = func5;
						enumerable4 = enumerable3;
						num = 13;
						break;
					}
					goto IL_0282;
				case 12:
					list5 = list6;
					func8 = (<>c.<>9__4_0 = (LogicCameraGroupInfo x) => x.targetSlotsTag);
					goto IL_0266;
				case 0:
					return ((IEnumerable<string>)(enumerable4)).Where((Func<string, bool>)(func10));
				case 15:
					list3 = StationTemplateManager.GetTargetSlotsListV3((10000));
					func6 = <>c.<>9__4_3;
					if (func6 == null)
					{
						func7 = func6;
						list4 = list3;
						num = 8;
						break;
					}
					goto IL_02be;
				case 9:
					enumerable2 = ((IEnumerable<LogicCameraGroupInfo>)(list4)).Select((Func<LogicCameraGroupInfo, string>)(func7));
					func4 = <>c.<>9__4_4;
					if (func4 == null)
					{
						func = func4;
						enumerable = enumerable2;
						num = 7;
						break;
					}
					goto IL_02dc;
				case 4:
					if ((UnityEngine.Object)(StationTemplateManager.instance) != (UnityEngine.Object)(null))
					{
						num = 14;
						break;
					}
					goto IL_013b;
				case 5:
					return ((IEnumerable<string>)(list2)).Where((Func<string, bool>)(func3));
				default:
					num2 = ((CLookAtTransClip)(this)).GetCamTemplateIDFromCameraTrack();
					num = ((num2 != 0) ? 11 : 4);
					break;
				case 14:
					if (StationTemplateManager.instance.logicCameraGroups != null)
					{
						num = 2;
						break;
					}
					goto IL_013b;
				case 11:
					list5 = StationTemplateManager.GetTargetSlotsListV3((num2));
					func8 = <>c.<>9__4_0;
					if (func8 == null)
					{
						func9 = func8;
						list6 = list5;
						num = 12;
						break;
					}
					goto IL_0266;
				case 8:
					list3 = list4;
					func6 = (<>c.<>9__4_3 = (LogicCameraGroupInfo x) => x.targetSlotsTag);
					goto IL_02be;
				case 7:
					enumerable2 = enumerable;
					func4 = (<>c.<>9__4_4 = (string x) => x.Length == (1));
					goto IL_02dc;
				case 2:
					if (StationTemplateManager.instance.logicCameraGroups.Count > 0)
					{
						num = 10;
						break;
					}
					goto IL_013b;
				case 13:
					enumerable3 = enumerable4;
					func5 = (<>c.<>9__4_1 = (string x) => x.Length == (1));
					goto IL_0282;
				case 10:
					list = ((StorySceneManager)(StationTemplateManager.instance)).GetTargetSlotsList();
					func2 = <>c.<>9__4_2;
					if (func2 == null)
					{
						func3 = func2;
						list2 = list;
						num = 1;
						break;
					}
					goto IL_02a0;
				case 1:
					list = list2;
					func2 = (<>c.<>9__4_2 = (string x) => x.Length == (1));
					goto IL_02a0;
				case 3:
					{
						return ((IEnumerable<string>)(enumerable)).Where((Func<string, bool>)(func));
					}
					IL_02dc:
					func = func4;
					enumerable = enumerable2;
					num = 3;
					break;
					IL_02a0:
					func3 = func2;
					list2 = list;
					num = 5;
					break;
					IL_0282:
					func10 = func5;
					enumerable4 = enumerable3;
					num = 0;
					break;
					IL_02be:
					func7 = func6;
					list4 = list3;
					num = 9;
					break;
					IL_0266:
					func9 = func8;
					list6 = list5;
					num = 16;
					break;
					IL_013b:
					num = 15;
					break;
				}
			}
		}

		private int GetCamTemplateIDFromCameraTrack()
		{
			int num = 4;
			int num2 = default;
			List<CutsceneTrack> list = default;
			DirectorGroup directorGroup = default;
			Cutscene cutscene = default;
			int num3 = default;
			CCameraTransTrack cCameraTransTrack = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00c2;
				case 5:
					list = ((CutsceneGroup)(directorGroup)).tracks;
					if (list != null)
					{
						num = 10;
						break;
					}
					goto IL_00b6;
				default:
					cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
					if (!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_00e9;
				case 10:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0063;
				case 9:
					if (cCameraTransTrack.CamTemplateID != 0)
					{
						num = 12;
						break;
					}
					goto IL_00f5;
				case 0:
					if (cutscene.groups != null)
					{
						num = 14;
						break;
					}
					goto IL_00e9;
				case 12:
					return cCameraTransTrack.CamTemplateID;
				case 2:
					if (num3 >= list.Count)
					{
						goto IL_00b6;
					}
					num = 11;
					break;
				case 1:
					directorGroup = cutscene.groups[num2] as DirectorGroup;
					if ((object)directorGroup != null)
					{
						num = 5;
						break;
					}
					goto IL_00b6;
				case 13:
					return 0;
				case 8:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0063;
				case 11:
					cCameraTransTrack = list[num3] as CCameraTransTrack;
					if ((object)cCameraTransTrack != null)
					{
						num = 9;
						break;
					}
					goto IL_00f5;
				case 7:
					num = ((num2 >= cutscene.groups.Count) ? 6 : 1);
					break;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00c2;
				case 6:
					{
						return ExprUtility.Multiply((-1691519837), (0));
					}
					IL_0063:
					num = 2;
					break;
					IL_00e9:
					num = 13;
					break;
					IL_00c2:
					num = 7;
					break;
					IL_00b6:
					num = 3;
					break;
					IL_00f5:
					num = 8;
					break;
				}
			}
		}

		public string GetTargetTag()
		{
						goto __obf_state_650_default;
			__obf_state_650_0:
				if (!string.IsNullOrEmpty(manuallyTargetTag))
				{
					goto __obf_state_650_2;
				}
				goto IL_0071;
			__obf_state_650_4:
				if (TargetTag != null)
				{
					goto __obf_state_650_1;
				}
				return null;
			__obf_state_650_2:
				return manuallyTargetTag.ToUpper();
			__obf_state_650_default:
				if (writeBodyTargetManually)
				{
					goto __obf_state_650_0;
				}
				goto IL_0071;
			__obf_state_650_1:
				{
					return TargetTag;
				}
			IL_0071:
				goto __obf_state_650_4;


		}

		[AsyncStateMachine(typeof(<Prepare>d__43))]
		public unsafe ETTask Prepare()
		{
			<Prepare>d__43 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CLookAtTransClip.<Prepare>d__43*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEnter()
		{
			int num = 3;
			Transform s_lookAtTarget = default;
			StoryFlowLookAtGameObjectMessage storyFlowLookAtGameObjectMessage = default;
			object obj5 = default;
			LookAtParams lookAtParams = default;
			ref LookAtParams reference3 = default;
			int num5 = default;
			StoryFlowLookAtGameObjectMessage[] array = default;
			int num2 = default;
			int num3 = default;
			ActorSlotInfo actorSlotInfo = default;
			object obj6 = default;
			EyeBlinkManager eyeBlinkManager = default;
			CinemachineBrain cinemachineBrain = default;
			object obj = default;
			ref LookAtParams reference = default;
			int s_referencePoseFollow = default;
			while (true)
			{
				object obj4;
				object obj3;
				object obj2;
				ref LookAtParams reference2;
				int num4;
				switch (num)
				{
				case 25:
					s_lookAtTarget = ((GameObject)(((UnityEngine.Component)(storyFlowLookAtGameObjectMessage)).gameObject)).transform;
					goto IL_01a0;
				case 26:
					if (!((GameObject)(performer)).activeSelf)
					{
						return;
					}
					num = 37;
					break;
				case 2:
					num = (string.IsNullOrEmpty(lookAtTargetTag) ? 20 : 31);
					break;
				case 1:
					obj4 = obj5;
					StoryDebug.LogWarning((string)("CLookAtTransClip: 相机看向目标解析失败，Brain 与主相机均为空"), (((byte)(0))) != 0);
					goto IL_078a;
				case 32:
					if ((UnityEngine.Object)(_animMaster) == (UnityEngine.Object)(null))
					{
						num = 23;
						break;
					}
					goto IL_0123;
				case 20:
					s_lookAtTarget = null;
					goto IL_01a0;
				case 5:
					if (StationTemplateManager.HasInstance())
					{
						num = 8;
						break;
					}
					obj3 = null;
					goto IL_0760;
				case 27:
					if ((UnityEngine.Object)(_animMaster) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 26;
					break;
				case 17:
					StoryDebug.Log((string)("ClookatransClip set once!"), (((byte)(0))) != 0);
					lookAtParams = new LookAtParams
					{
						s_referenceType = referenceType,
						s_lookAtTarget = s_lookAtTarget,
						s_bodyLookAtStrenth = bodyLookAtStrenth,
						s_bodyRotateDuration = bodyRotateDuration,
						s_bodyRotateSmoothType = bodyRotateSmoothType,
						s_eyesLookAtStrenth = eyesLookAtStrenth,
						s_eyesRotateSpeed = eyesRotateSpeed,
						s_eyesRandomMoveAmount = eyesRandomMoveAmount,
						s_eyesRandomMoveSpeed = eyesRandomMoveSpeed,
						s_eyesRandomScaleVH = eyesRandomScaleVH,
						s_eyesRandomMoveType = eyesRandomMoveType,
						s_bodyLookRange = bodyLookRange,
						s_eyesLookRange = eyesLookRange,
						s_eyesFollowBlendTime = eyeWeightBlendTime,
						s_compensationWeight = compensationWeight,
						s_compensationWeightBlendTime = compensationWeightBlendTime
					};
					if (((CLookAtTransClip)(this)).IsReferencePoseFollowApplicable)
					{
						reference3 = ref lookAtParams;
						num = 29;
					}
					else
					{
						reference3 = ref lookAtParams;
						num = 10;
					}
					break;
				default:
					if (_entered)
					{
						return;
					}
					num = 6;
					break;
				case 19:
					if (num5 < array.Length)
					{
						num = 33;
						break;
					}
					goto IL_01a0;
				case 30:
					if (num2 == num3)
					{
						num = 16;
						break;
					}
					goto IL_01a0;
				case 9:
					obj2 = ((UnityEngine.Component)(Camera.main)).transform;
					goto IL_076e;
				case 22:
					actorSlotInfo = StationTemplateManager.instance.actorSlots.Find((ActorSlotInfo slot) => (object)slot.actor == performer);
					if (actorSlotInfo != null)
					{
						num = 40;
						break;
					}
					goto IL_01a0;
				case 38:
					if (((CLookAtTransClip)(this)).CheckActorIsUnderStationTemplateControl((GameObject)(performer)))
					{
						num = 7;
						break;
					}
					goto IL_01a0;
				case 16:
					if (bodyTarget == LookAtDataCollector.LookAtBodyTarget.Head)
					{
						goto IL_01a0;
					}
					goto IL_046e;
				case 21:
					if ((UnityEngine.Object)(_aimSystem) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 27;
					break;
				case 0:
					s_lookAtTarget = null;
					switch (lookAtTargetType)
					{
					default:
						s_lookAtTarget = null;
						break;
					case LookAtDataCollector.LookAtTargetType.None:
						break;
					case LookAtDataCollector.LookAtTargetType.ActorBody:
						num = 38;
						goto end_IL_0009;
					case LookAtDataCollector.LookAtTargetType.Camera:
						num = 5;
						goto end_IL_0009;
					case LookAtDataCollector.LookAtTargetType.GameObject:
						num = 2;
						goto end_IL_0009;
					}
					goto IL_01a0;
				case 34:
					obj4 = obj6;
					if ((UnityEngine.Object)(obj4) == (UnityEngine.Object)(null))
					{
						obj5 = obj4;
						num = 1;
						break;
					}
					goto IL_078a;
				case 33:
					storyFlowLookAtGameObjectMessage = array[num5];
					if ((UnityEngine.Object)(((UnityEngine.Component)(storyFlowLookAtGameObjectMessage)).gameObject) != (UnityEngine.Object)(null))
					{
						num = 18;
						break;
					}
					goto IL_06af;
				case 7:
					if (StationTemplateManager.HasInstance())
					{
						num = 14;
						break;
					}
					goto IL_01a0;
				case 35:
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0150;
				case 15:
					((EyeBlinkManager)(eyeBlinkManager)).TryProceduralBlink((ProceduralBlinkTrigger)(2));
					goto IL_066d;
				case 37:
					eyeBlinkManager = ((GameObject)(performer)).GetComponent<EyeBlinkManager>();
					if ((UnityEngine.Object)(eyeBlinkManager) != (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					goto IL_066d;
				case 40:
					num3 = StationTemplateManager.instance.actorSlots.IndexOf(actorSlotInfo);
					num2 = StorySceneToolsKit.GetSlotIndexByStringName((string)(((CLookAtTransClip)(this)).GetTargetTag()));
					if (num2 == num3)
					{
						num = 30;
						break;
					}
					goto IL_046e;
				case 36:
					s_lookAtTarget = (Transform)obj5;
					goto IL_01a0;
				case 18:
					if (!string.IsNullOrEmpty(storyFlowLookAtGameObjectMessage.CEditorLookAtTag))
					{
						num = 4;
						break;
					}
					goto IL_06af;
				case 8:
					obj3 = ((StorySceneManager)(StationTemplateManager.instance)).GetCinemachineBrain();
					goto IL_0760;
				case 24:
					if ((UnityEngine.Object)(Camera.main) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					obj2 = null;
					goto IL_076e;
				case 28:
					_aimSystem = ((GameObject)(performer)).GetComponent<LookAtManager>();
					goto IL_0536;
				case 39:
					obj2 = ((UnityEngine.Component)(cinemachineBrain)).transform;
					goto IL_076e;
				case 11:
					cinemachineBrain = (CinemachineBrain)obj;
					num = ((UnityEngine.Object)(cinemachineBrain) != (UnityEngine.Object)(null) ? 39 : 24);
					break;
				case 31:
					array = UnityEngine.Object.FindObjectsOfType<StoryFlowLookAtGameObjectMessage>();
					num5 = 0;
					goto IL_0150;
				case 4:
					if (storyFlowLookAtGameObjectMessage.CEditorLookAtTag == lookAtTargetTag)
					{
						num = 25;
						break;
					}
					goto IL_06af;
				case 23:
					_animMaster = ((GameObject)(performer)).GetComponent<CharacterPerformMaster>();
					goto IL_0123;
				case 10:
					reference2 = ref reference3;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_07b4;
				case 14:
					if (!string.IsNullOrEmpty(((CLookAtTransClip)(this)).GetTargetTag()))
					{
						num = 22;
						break;
					}
					goto IL_01a0;
				case 29:
					reference2 = ref reference3;
					num4 = (referencePoseFollow ? 1 : 0);
					goto IL_07b4;
				case 12:
					s_lookAtTarget = ((StorySceneManager)(StationTemplateManager.instance)).GetLookAtBodyTarget((num2), (LookAtDataCollector.LookAtBodyTarget)((int)bodyTarget));
					goto IL_01a0;
				case 6:
					performer = ((Slate.ActionClip)(this)).GetActor();
					if ((UnityEngine.Object)(_aimSystem) == (UnityEngine.Object)(null))
					{
						num = 28;
						break;
					}
					goto IL_0536;
				case 13:
					{
						reference.s_referencePoseFollow = (byte)s_referencePoseFollow != 0;
						lookAtParams.s_referencePoseFollowSpeed = referencePoseFollowSpeed;
						lookAtParams.s_referencePoseFollowDecay = referencePoseFollowDecay;
						lookAtParams.s_referencePoseFollowDecayDuration = referencePoseFollowDecayDuration;
						LookAtParams lookAtParams2 = lookAtParams;
						((LookAtManager)(_aimSystem)).UpdateParams((lookAtParams2));
						_entered = (byte)(1) != 0;
						return;
					}
					IL_07b4:
					s_referencePoseFollow = num4;
					reference = ref reference2;
					num = 13;
					break;
					IL_0536:
					num = 32;
					break;
					IL_0123:
					num = 21;
					break;
					IL_078a:
					obj5 = obj4;
					num = 36;
					break;
					IL_066d:
					num = 0;
					break;
					IL_0150:
					num = 19;
					break;
					IL_06af:
					num = 35;
					break;
					IL_01a0:
					num = 17;
					break;
					IL_0760:
					obj = obj3;
					num = 11;
					break;
					IL_046e:
					num = 12;
					break;
					IL_076e:
					obj6 = obj2;
					num = 34;
					break;
					end_IL_0009:
					break;
				}
			}
		}

		private bool CheckActorIsUnderStationTemplateControl(GameObject actor)
		{
			<>c__DisplayClass45_0 obj = default;
						goto __obf_state_651_default;
			__obf_state_651_2:
				if (StationTemplateManager.instance.actorSlots.Find(obj.<CheckActorIsUnderStationTemplateControl>b__0) != null)
				{
					goto __obf_state_651_3;
				}
				goto IL_001e;
			__obf_state_651_3:
				return (byte)(1) != 0;
			__obf_state_651_default:
				obj = new <>c__DisplayClass45_0();
				obj.actor = actor;
				if (StationTemplateManager.HasInstance())
				{
					goto __obf_state_651_2;
				}
				goto IL_001e;
			__obf_state_651_1:
				{
					return (byte)(0) != 0;
				}
			IL_001e:
				goto __obf_state_651_1;


		}

		protected override void OnUpdate(float time, float previousTime)
		{
		}

		protected override void OnExit()
		{
			_entered = (byte)(0) != 0;
		}

		protected override void OnReverseEnter()
		{
		}

		protected override void OnReverse()
		{
			_entered = (byte)(0) != 0;
		}
	}
}
