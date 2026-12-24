namespace Slate.ActionClips
{
	[Name("黑屏长字幕UI")]
	[Attachable(new System.Type[] { typeof(UITrack) })]
	public class OpenLongSubtitleClip : ActionClip, IStoryAwakePreload, IResCollector, IPrepareAbleClip
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEnterAsync>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public OpenLongSubtitleClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				OpenLongSubtitleClip openLongSubtitleClip = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 13 : 3);
					ETTask eTTask = default;
					Action p = default;
					EventDispatcherComponent eventDispatcherComponent2 = default;
					ET.Scene scene = default;
					while (true)
					{
						switch (num2)
						{
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ab;
						case 6:
							p = openLongSubtitleClip.OnBgFadeOutStart;
							goto IL_02a0;
						default:
							if (ET.Singleton<ET.EventSystem>.Instance != null && YIUIComponent.ClientScene != null)
							{
								num2 = 8;
								continue;
							}
							break;
						case 12:
							((EventDispatcherComponent)(eventDispatcherComponent2)).RegisterEvent((Action<Evt_OnUIClose>)(new Action<Evt_OnUIClose>(openLongSubtitleClip.OnTriggerEvent)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							goto case 4;
						case 11:
							((Slate.IDirector)(((Slate.ActionClip)(openLongSubtitleClip)).root)).Pause();
							goto IL_0186;
						case 10:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
						case 9:
							num2 = 1;
							continue;
						case 7:
						{
							((ETTask)(eTTask)).GetResult();
							openLongSubtitleClip.OpenedUI = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							ET.Scene clientScene3 = YIUIComponent.ClientScene;
							if (clientScene3 == null)
							{
								scene = clientScene3;
								num2 = 4;
							}
							else
							{
								scene = clientScene3;
								num2 = 5;
							}
							continue;
						}
						case 2:
						{
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							ET.Scene clientScene2 = YIUIComponent.ClientScene;
							Evt_ShowUIPanel<LongSubtitlesData, Action> evt_ShowUIPanel = new Evt_ShowUIPanel<LongSubtitlesData, Action>
							{
								PanelName = "LongSubtitlesPanel",
								p1 = openLongSubtitleClip.PanelParam,
								p2 = p
							};
							TraceRt.ViewEnter((163574194));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem2)).PublishAsync((ET.Scene)(clientScene2), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_00ab;
						}
						case 8:
							if (!openLongSubtitleClip.useTimelineLogic)
							{
								num2 = 11;
								continue;
							}
							goto IL_0186;
						case 0:
							p = null;
							if (!openLongSubtitleClip.useTimelineLogic)
							{
								num2 = 6;
								continue;
							}
							goto IL_02a0;
						case 5:
						{
							EventDispatcherComponent eventDispatcherComponent = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
							if (eventDispatcherComponent == null)
							{
								eventDispatcherComponent2 = eventDispatcherComponent;
								num2 = 9;
							}
							else
							{
								eventDispatcherComponent2 = eventDispatcherComponent;
								num2 = 12;
							}
							continue;
						}
						case 1:
							{
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								ET.Scene clientScene = YIUIComponent.ClientScene;
								Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
								{
									PanelName = openLongSubtitleClip.closeUIAfterOpen
								};
								TraceRt.ViewEnter((243150192));
								((ET.EventSystem)(eventSystem)).Publish((ET.Scene)(clientScene), (evt_CloseUIPanel));
								TraceRt.ViewExit();
								break;
							}
							IL_00ab:
							num2 = 7;
							continue;
							IL_02a0:
							num2 = 2;
							continue;
							IL_0186:
							num2 = 0;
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
		private struct <Prepare>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public OpenLongSubtitleClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				OpenLongSubtitleClip openLongSubtitleClip = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							if (ET.Singleton<ET.EventSystem>.Instance != null && YIUIComponent.ClientScene != null)
							{
								num2 = 4;
								continue;
							}
							break;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b1;
						case 4:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							ET.Scene clientScene = YIUIComponent.ClientScene;
							Evt_ShowUIPanel<LongSubtitlesData, bool> evt_ShowUIPanel = new Evt_ShowUIPanel<LongSubtitlesData, bool>
							{
								PanelName = "LongSubtitlesPanel",
								p1 = openLongSubtitleClip.PanelParam,
								p2 = (((!(openLongSubtitleClip.PanelParam.ImgBgFadeIn <= 1913848805)) ? 1 : 0) == 0)
							};
							TraceRt.ViewEnter((ExprUtility.Add((1744811378), (-1231375785))));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((ET.Scene)(clientScene), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00b1;
						}
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00b1:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <StoryAwakePreLoad>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public OpenLongSubtitleClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				OpenLongSubtitleClip openLongSubtitleClip = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((LongSubtitlesData)(openLongSubtitleClip.PanelParam)).LoadSpriteAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_004d;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004d;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_004d:
							num2 = 1;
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

		public LongSubtitlesData PanelParam = new LongSubtitlesData();

		public bool useTimelineLogic;

		public bool continueCutsceneOnFade;

		public string closeUIAfterOpen = "";

		private bool isInited;

		private IStoryAwakePreload _cutsceneAwakePreloadImplementation;

		private bool OpenedUI;

		public override string info
		{
			get
			{
				int num = 0;
				string text = default;
				object obj = default;
				while (true)
				{
					string text2;
					switch (num)
					{
					case 3:
						text2 = ZString.Format((string)("黑屏长字幕 打开后关闭 {0}"), (string)(closeUIAfterOpen));
						goto IL_0093;
					case 1:
						text = (string)obj;
						if (useTimelineLogic)
						{
							num = 2;
							break;
						}
						return text;
					default:
						if (!string.IsNullOrEmpty(closeUIAfterOpen))
						{
							num = 3;
							break;
						}
						text2 = "黑屏长字幕";
						goto IL_0093;
					case 2:
						{
							return ZString.Format((string)("{0} {1:0.#}s"), (string)(text), (((LongSubtitlesData)(PanelParam)).GetTotalDuration()));
						}
						IL_0093:
						obj = text2;
						num = 1;
						break;
					}
				}
			}
		}

		public override float length
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((Slate.ActionClip)(this)).length;
					case 0:
						return ((LongSubtitlesData)(PanelParam)).GetTotalDuration();
					}
					num = (useTimelineLogic ? 0 : 2);
				}
			}
		}

		public bool NeedStoryAwakePreLoad => (byte)(1) != 0;

		[AsyncStateMachine(typeof(<StoryAwakePreLoad>d__13))]
		public unsafe ETTask StoryAwakePreLoad()
		{
			<StoryAwakePreLoad>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(OpenLongSubtitleClip.<StoryAwakePreLoad>d__13*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<Prepare>d__14))]
		public unsafe ETTask Prepare()
		{
			<Prepare>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(OpenLongSubtitleClip.<Prepare>d__14*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEnterAsync>d__15))]
		protected unsafe override ETTask OnEnterAsync()
		{
			<OnEnterAsync>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(OpenLongSubtitleClip.<OnEnterAsync>d__15*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnRootDestroyed()
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 5;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 1;
					}
					break;
				}
				case 4:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					ET.Scene clientScene = YIUIComponent.ClientScene;
					Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
					{
						PanelName = "LongSubtitlesPanel"
					};
					TraceRt.ViewEnter((69194288));
					ETTask eTTask = ((ET.EventSystem)(eventSystem)).PublishAsync((ET.Scene)(clientScene), (evt_CloseUIPanel));
					TraceRt.ViewExit();
					((ETTask)(eTTask)).Coroutine();
					OpenedUI = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_00e0;
				}
				case 5:
					return;
				case 3:
					if (ET.Singleton<ET.EventSystem>.Instance != null && YIUIComponent.ClientScene != null)
					{
						num = 4;
						break;
					}
					goto IL_00e0;
				default:
					((Slate.ActionClip)(this)).OnRootDisabled();
					if (OpenedUI)
					{
						num = 3;
						break;
					}
					goto IL_00e0;
				case 1:
					{
						((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_OnUIClose>)(new Action<Evt_OnUIClose>(OnTriggerEvent)));
						return;
					}
					IL_00e0:
					if (YIUIComponent.ClientScene != null)
					{
						num = 2;
						break;
					}
					return;
				}
			}
		}

		private void OnTriggerEvent(Evt_OnUIClose evt)
		{
			int num = 6;
			ET.Scene scene = default;
			object obj2 = default;
			object obj4 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					((Slate.IDirector)(((Slate.ActionClip)(this)).root)).Resume();
					return;
				case 4:
					obj = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					goto IL_0108;
				case 1:
					((EventDispatcherComponent)(obj2)).UnRegisterEvent((Action<Evt_OnUIClose>)(new Action<Evt_OnUIClose>(OnTriggerEvent)));
					goto case 3;
				case 3:
					num = 8;
					break;
				case 7:
					obj = null;
					goto IL_0108;
				case 5:
				{
					object obj3 = obj4;
					if (obj3 == null)
					{
						obj2 = obj3;
						num = 3;
					}
					else
					{
						obj2 = obj3;
						num = 1;
					}
					break;
				}
				case 2:
				{
					OpenedUI = (byte)(0) != 0;
					ET.Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 7;
					}
					else
					{
						scene = clientScene;
						num = 4;
					}
					break;
				}
				default:
					if (!(evt.PanelName != "LongSubtitlesPanel"))
					{
						num = 2;
						break;
					}
					return;
				case 8:
					{
						if (!useTimelineLogic)
						{
							num = 0;
							break;
						}
						return;
					}
					IL_0108:
					obj4 = obj;
					num = 5;
					break;
				}
			}
		}

		protected override void OnAfterValidate()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (isInited)
					{
						return;
					}
					break;
				case 1:
					((LongSubtitlesData)(PanelParam)).OnInit();
					isInited = (byte)(1) != 0;
					return;
				}
				num = 1;
			}
		}

		protected override void OnCreate()
		{
			useTimelineLogic = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		private void OnBgFadeOutStart()
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (continueCutsceneOnFade)
					{
						num = 2;
						break;
					}
					return;
				case 1:
					return;
				case 2:
				{
					((Slate.IDirector)(((Slate.ActionClip)(this)).root)).Resume();
					OpenedUI = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 1;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 3;
					}
					break;
				}
				case 3:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_OnUIClose>)(new Action<Evt_OnUIClose>(OnTriggerEvent)));
					return;
				}
			}
		}

		public void GatherResources(List<string> lstRes)
		{
			lstRes.Add("VGameUI/LongSubtitles/Prefabs/LongSubtitlesPanel.prefab");
		}
	}
}
