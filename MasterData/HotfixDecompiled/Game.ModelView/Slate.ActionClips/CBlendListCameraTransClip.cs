namespace Slate.ActionClips
{
	[Name("运镜序列镜头配置")]
	[Attachable(new System.Type[] { typeof(CCameraTransTrack) })]
	[Category("C类编辑器")]
	public class CBlendListCameraTransClip : CCameraClipParent, IPrepareAbleClip, ICutscenePreload
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<LogicCameraGroupInfo, string> <>9__1_0;

			public static Func<LogicCameraGroupInfo, string> <>9__1_1;

			internal string <TargetTagConfig>b__1_0(LogicCameraGroupInfo x)
			{
				return x.targetSlotsTag;
			}

			internal string <TargetTagConfig>b__1_1(LogicCameraGroupInfo x)
			{
				return x.targetSlotsTag;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CBlendListCameraTransClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CBlendListCameraTransClip cBlendListCameraTransClip = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((Slate.ActionClip)(cBlendListCameraTransClip)).OnEnter();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_009c;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009c;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_009c:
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		[UnityEngine.Header("镜头过渡")]
		[SerializeField]
		public float lensCutBlendTime;

		[SerializeField]
		public CinemachineBlendDefinition.Style lensCutBlendType;

		[SerializeField]
		public AnimationCurve lensCutCustomBlendCurve;

		[UnityEngine.Header("运镜组合")]
		[SerializeField]
		public List<BlendListItemIDPerform> cameraPerformConfigsList = new List<BlendListItemIDPerform>();

		[UnityEngine.Header("相机截面")]
		[SerializeField]
		public float nearClipPlane = 755033775;

		[SerializeField]
		public float farClipPlane = 474423589;

		[UnityEngine.Header("其他")]
		[SerializeField]
		public bool filterWeakLensChanges;

		private GameObject performer;

		private CameraSwitchSystem cameraSwitchSystem;

		public override string info => "运镜序列";

		private IEnumerable TargetTagConfig()
		{
			int num = 11;
			List<LogicCameraGroupInfo> list3 = default;
			CCameraTransTrack cCameraTransTrack = default;
			Func<LogicCameraGroupInfo, string> func3 = default;
			Func<LogicCameraGroupInfo, string> func = default;
			List<LogicCameraGroupInfo> list = default;
			while (true)
			{
				List<LogicCameraGroupInfo> list4;
				Func<LogicCameraGroupInfo, string> func4;
				List<LogicCameraGroupInfo> list2;
				Func<LogicCameraGroupInfo, string> func2;
				switch (num)
				{
				case 1:
					return ((StorySceneManager)(StationTemplateManager.instance)).GetTargetSlotsList();
				case 4:
					list4 = list3;
					func4 = (<>c.<>9__1_0 = (LogicCameraGroupInfo x) => x.targetSlotsTag);
					goto IL_01bf;
				case 2:
					list4 = StationTemplateManager.GetTargetSlotsListV3((cCameraTransTrack.CamTemplateID));
					func4 = <>c.<>9__1_0;
					if (func4 == null)
					{
						func3 = func4;
						list3 = list4;
						num = 4;
						break;
					}
					goto IL_01bf;
				case 8:
					if (cCameraTransTrack.CamTemplateID != 0)
					{
						num = 2;
						break;
					}
					goto IL_01a7;
				case 0:
					if (StationTemplateManager.instance.logicCameraGroups.Count > 0)
					{
						num = 1;
						break;
					}
					goto IL_00b4;
				case 10:
					if (StationTemplateManager.instance.logicCameraGroups != null)
					{
						num = 0;
						break;
					}
					goto IL_00b4;
				case 5:
					return ((IEnumerable<LogicCameraGroupInfo>)(list3)).Select((Func<LogicCameraGroupInfo, string>)(func3));
				case 9:
					if ((UnityEngine.Object)(StationTemplateManager.instance) != (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_00b4;
				default:
					cCameraTransTrack = ((Slate.ActionClip)(this)).parent as CCameraTransTrack;
					if ((UnityEngine.Object)(cCameraTransTrack) != (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_01a7;
				case 6:
					list2 = StationTemplateManager.GetTargetSlotsListV3((10000));
					func2 = <>c.<>9__1_1;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 7;
						break;
					}
					goto IL_01db;
				case 7:
					list2 = list;
					func2 = (<>c.<>9__1_1 = (LogicCameraGroupInfo x) => x.targetSlotsTag);
					goto IL_01db;
				case 3:
					{
						return ((IEnumerable<LogicCameraGroupInfo>)(list)).Select((Func<LogicCameraGroupInfo, string>)(func));
					}
					IL_01bf:
					func3 = func4;
					list3 = list4;
					num = 5;
					break;
					IL_01db:
					func = func2;
					list = list2;
					num = 3;
					break;
					IL_01a7:
					num = 9;
					break;
					IL_00b4:
					num = 6;
					break;
				}
			}
		}

		public string GetTargetTag()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return TargetTag;
				}
				if (TargetTag != null)
				{
					num = 1;
					continue;
				}
				return null;
			}
		}

		[AsyncStateMachine(typeof(<Prepare>d__14))]
		public unsafe ETTask Prepare()
		{
			<Prepare>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CBlendListCameraTransClip.<Prepare>d__14*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void GetDependencies(List<string> lstRes)
		{
			int num = 1;
			CCameraTransTrack cCameraTransTrack = default;
			while (true)
			{
				switch (num)
				{
				default:
					cCameraTransTrack = ((UnityEngine.Component)(this)).GetComponent<CCameraTransTrack>();
					if ((UnityEngine.Object)(cCameraTransTrack) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					StationTemplateManager.AddCameraGroupDependency((cCameraTransTrack.CamTemplateID), (string)(((CBlendListCameraTransClip)(this)).GetTargetTag()), (List<string>)(lstRes));
					return;
				}
				num = 0;
			}
		}

		protected override void OnEnter()
		{
			CCameraTransTrack cCameraTransTrack = default;
						goto __obf_state_599_default;
			__obf_state_599_3:
				cCameraTransTrack = ((Slate.ActionClip)(this)).parent as CCameraTransTrack;
				if ((UnityEngine.Object)(cCameraTransTrack) != (UnityEngine.Object)(null))
				{
					goto __obf_state_599_2;
				}
				goto IL_004b;
			__obf_state_599_4:
				{
					CameraSwitchPerformConfig cameraSwitchPerformConfig = new CameraSwitchPerformConfig();
					cameraSwitchPerformConfig.blendTime = lensCutBlendTime;
					cameraSwitchPerformConfig.blendStyle = lensCutBlendType;
					cameraSwitchPerformConfig.custromBlendCurve = lensCutCustomBlendCurve;
					CameraGroupIDTransParam cameraGroupIDTransParam = new CameraGroupIDTransParam();
					cameraGroupIDTransParam.camGroup = StoryFlowCameraTools.TransBlendListItemIDListToCameraIDTransParamList((List<BlendListItemIDPerform>)(cameraPerformConfigsList));
					cameraGroupIDTransParam.camGroupTransInPerform = cameraSwitchPerformConfig;
					((StorySceneManager)(StationTemplateManager.instance)).SetCameraGroup((CameraGroupIDTransParam)(cameraGroupIDTransParam), (string)(((CBlendListCameraTransClip)(this)).GetTargetTag()), ((filterWeakLensChanges ? ((byte)1) : ((byte)0))) != 0, (nearClipPlane), (farClipPlane), (null));
					return;
				}
			__obf_state_599_default:
				if ((UnityEngine.Object)(StationTemplateManager.instance) != (UnityEngine.Object)(null))
				{
					goto __obf_state_599_3;
				}
				return;
			__obf_state_599_2:
				((CCameraTransTrack)(cCameraTransTrack)).InitStationTemplateOriginalTransform((string)(CamPickerName));
				goto IL_004b;
			__obf_state_599_1:
				{
					cameraSwitchSystem = StationTemplateManager.instance.cameraSwitchSystem;
					if ((UnityEngine.Object)(cameraSwitchSystem) != (UnityEngine.Object)(null))
					{
						goto __obf_state_599_4;
					}
					return;
				}
			IL_004b:
				goto __obf_state_599_1;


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
