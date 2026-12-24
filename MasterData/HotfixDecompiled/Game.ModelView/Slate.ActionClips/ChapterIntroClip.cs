namespace Slate.ActionClips
{
	[Name("章节简介UI")]
	[Attachable(new System.Type[] { typeof(UITrack) })]
	public class ChapterIntroClip : ActionClip, IResCollector
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEnterAsync>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ChapterIntroClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ChapterIntroClip chapterIntroClip = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					EventDispatcherComponent eventDispatcherComponent = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
							if (eventDispatcherComponent == null)
							{
								break;
							}
							num2 = 5;
							continue;
						default:
							if (ET.Singleton<ET.EventSystem>.Instance == null || YIUIComponent.ClientScene == null)
							{
								break;
							}
							num2 = 1;
							continue;
						case 5:
						{
							((Slate.IDirector)(((Slate.ActionClip)(chapterIntroClip)).root)).Pause();
							((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_OnUIClose>)(new Action<Evt_OnUIClose>(chapterIntroClip.OnUICloseEvent)), (((byte)(0))) != 0);
							CultivationChapterData p = new CultivationChapterData(chapterIntroClip.chapterNum, chapterIntroClip.text1ID, chapterIntroClip.text2ID, chapterIntroClip.text3ID, chapterIntroClip.noteID, chapterIntroClip.chapterStyle, chapterIntroClip.showBlur);
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							ET.Scene clientScene2 = YIUIComponent.ClientScene;
							Evt_ShowUIPanel<CultivationChapterData> evt_ShowUIPanel = new Evt_ShowUIPanel<CultivationChapterData>
							{
								PanelName = "CultivationChapterPanel",
								p1 = p
							};
							TraceRt.ViewEnter((0x41924F9D ^ 1588948951));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem2)).PublishAsync((ET.Scene)(clientScene2), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0066;
						}
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0066;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								ET.Scene clientScene = YIUIComponent.ClientScene;
								Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
								{
									PanelName = chapterIntroClip.closeUIAfterOpen
								};
								TraceRt.ViewEnter((380838040));
								((ET.EventSystem)(eventSystem)).Publish((ET.Scene)(clientScene), (evt_CloseUIPanel));
								TraceRt.ViewExit();
								chapterIntroClip._hasEnter = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0066:
							num2 = 4;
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
					<>1__state = -2;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PreLoad>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private unsafe void MoveNext()
			{
				try
				{
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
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

		public bool needPreLoad = (byte)(1) != 0;

		public CultivationChapterStyle chapterStyle;

		public bool showBlur;

		public int text1ID;

		public int text2ID;

		[PreViewTextIDField]
		public int text3ID;

		public int chapterNum = 1;

		public int noteID;

		public string closeUIAfterOpen = "";

		private bool _initFlag;

		private bool _hasEnter;

		private static readonly string PanelDefine = "VGameUI/CultivationChapter/Prefabs/CultivationChapterPanel.prefab";

		private static readonly string ConditionItemDefine = "VGameUI/CultivationChapter/Prefabs/DependentRes/Items/ConditionItem.prefab";

		public bool NeedCutsceneAwakePreLoad => needPreLoad;

		public override string info
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (!string.IsNullOrEmpty(closeUIAfterOpen))
						{
							break;
						}
						return "章节简介";
					case 1:
						return ZString.Format((string)("章节简介 打开后关闭 {0}"), (string)(closeUIAfterOpen));
					}
					num = 1;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnEnterAsync>d__15))]
		protected unsafe override ETTask OnEnterAsync()
		{
			<OnEnterAsync>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ChapterIntroClip.<OnEnterAsync>d__15*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnRootDestroyed()
		{
						goto __obf_state_576_default;
			__obf_state_576_0:
				if (ET.Singleton<ET.EventSystem>.Instance != null && YIUIComponent.ClientScene != null)
				{
					goto __obf_state_576_1;
				}
				goto IL_0047;
			__obf_state_576_4:
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_OnUIClose>)(new Action<Evt_OnUIClose>(OnUICloseEvent)));
				goto IL_008a;
			__obf_state_576_1:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					ET.Scene clientScene = YIUIComponent.ClientScene;
					Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
					{
						PanelName = "CultivationChapterPanel"
					};
					TraceRt.ViewEnter((369947434));
					ETTask eTTask = ((ET.EventSystem)(eventSystem)).PublishAsync((ET.Scene)(clientScene), (evt_CloseUIPanel));
					TraceRt.ViewExit();
					((ETTask)(eTTask)).Coroutine();
					goto IL_0047;
				}
			__obf_state_576_default:
				((Slate.ActionClip)(this)).OnRootDisabled();
				if (_hasEnter)
				{
					goto __obf_state_576_0;
				}
				goto IL_0047;
			__obf_state_576_3:
				{
					_hasEnter = (byte)(0) != 0;
					return;
				}
			IL_008a:
				goto __obf_state_576_3;
			IL_0047:
				if (YIUIComponent.ClientScene != null)
				{
					goto __obf_state_576_4;
				}
				goto IL_008a;


		}

		private void OnUICloseEvent(Evt_OnUIClose evt)
		{
			int num = 3;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (evt.PanelName != "CultivationChapterPanel")
					{
						return;
					}
					num = 4;
					break;
				case 1:
					num = 2;
					break;
				case 4:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 1;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 0;
					}
					break;
				}
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_OnUIClose>)(new Action<Evt_OnUIClose>(OnUICloseEvent)));
					goto case 1;
				case 2:
					((Slate.IDirector)(((Slate.ActionClip)(this)).root)).Resume();
					_hasEnter = (byte)(0) != 0;
					return;
				}
			}
		}

		protected override void OnAfterValidate()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_initFlag)
					{
						return;
					}
					break;
				case 0:
					_initFlag = (byte)(1) != 0;
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<PreLoad>d__19))]
		public unsafe ETTask PreLoad()
		{
			<PreLoad>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ChapterIntroClip.<PreLoad>d__19*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void GatherResources(List<string> lstRes)
		{
						goto __obf_state_577_default;
			__obf_state_577_3:
				if (!lstRes.Contains(ConditionItemDefine))
				{
					goto __obf_state_577_1;
				}
				return;
			__obf_state_577_0:
				lstRes.Add(PanelDefine);
				goto IL_004a;
			__obf_state_577_1:
				lstRes.Add(ConditionItemDefine);
				return;
			__obf_state_577_default:
				{
					if (!lstRes.Contains(PanelDefine))
					{
						goto __obf_state_577_0;
					}
					goto IL_004a;
				}
			IL_004a:
				goto __obf_state_577_3;


		}
	}
}
