namespace Slate.ActionClips
{
	[Name("全屏视频UI")]
	[Attachable(new System.Type[] { typeof(UITrack) })]
	public class FullScreenVideoClip : ActionClip, IResCollector, IDialogueChoiceStep, IDialogueStep
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEnterAsync>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public FullScreenVideoClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				FullScreenVideoClip fullScreenVideoClip = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
						{
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							ET.Scene clientScene2 = YIUIComponent.ClientScene;
							Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
							{
								PanelName = fullScreenVideoClip.closeUIAfterOpen
							};
							TraceRt.ViewEnter((413720955));
							((ET.EventSystem)(eventSystem2)).Publish((ET.Scene)(clientScene2), (evt_CloseUIPanel));
							TraceRt.ViewExit();
							break;
						}
						case 6:
							if (fullScreenVideoClip.PanelParam != null)
							{
								num2 = 2;
								continue;
							}
							break;
						case 3:
						{
							fullScreenVideoClip._detachedFromCutscene = (byte)(0) != 0;
							fullScreenVideoClip._choiceEvtDispatched = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							fullScreenVideoClip._choiceSelected = (byte)(0) != 0;
							VideoEventObserver p = (fullScreenVideoClip._observer = new VideoEventObserver
							{
								OnVideoPrepareComplete = fullScreenVideoClip.OnVideoPrepared,
								OnVideoFinish = fullScreenVideoClip.OnVideoFinish
							});
							((FullScreenVideoClip)(fullScreenVideoClip)).RegisterEvent();
							((FullScreenVideoClip)(fullScreenVideoClip)).TryRegisterChoicePausePoint();
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							ET.Scene clientScene = YIUIComponent.ClientScene;
							Evt_ShowUIPanel<string, VideoEventObserver, VideoFadeData, VideoSetting> evt_ShowUIPanel = new Evt_ShowUIPanel<string, VideoEventObserver, VideoFadeData, VideoSetting>
							{
								PanelName = "FullScreenVideoPanel",
								p1 = fullScreenVideoClip.PanelParam.VideoUrl,
								p2 = p,
								p3 = ((FullScreenVideoData)(fullScreenVideoClip.PanelParam)).GetFadeData(),
								p4 = ((FullScreenVideoData)(fullScreenVideoClip.PanelParam)).GetVideoSetting()
							};
							TraceRt.ViewEnter((185773741));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((ET.Scene)(clientScene), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_02bc;
						}
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							if (!string.IsNullOrEmpty(fullScreenVideoClip.PanelParam.VideoUrl))
							{
								num2 = 3;
								continue;
							}
							break;
						case 7:
							((ETTask)(eTTask)).GetResult();
							if (!string.IsNullOrEmpty(fullScreenVideoClip.closeUIAfterOpen))
							{
								num2 = 1;
								continue;
							}
							break;
						default:
							if (ET.Singleton<ET.EventSystem>.Instance == null || YIUIComponent.ClientScene == null)
							{
								break;
							}
							num2 = 6;
							continue;
						case 4:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_02bc;
							}
							IL_02bc:
							num2 = 7;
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
		private struct <OnVideoFinish>d__60 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public FullScreenVideoClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				FullScreenVideoClip fullScreenVideoClip = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							fullScreenVideoClip._detachedFromCutscene = (byte)(0) != 0;
							((FullScreenVideoClip)(fullScreenVideoClip)).ClosePanel();
							goto end_IL_0034;
						case 5:
							if (fullScreenVideoClip.PanelParam.LoopAndShowChoice)
							{
								goto IL_0108;
							}
							goto end_IL_0034;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							break;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								fullScreenVideoClip._observer = null;
								((FullScreenVideoClip)(fullScreenVideoClip)).UnRegisterEvent();
								if (!fullScreenVideoClip._detachedFromCutscene)
								{
									num2 = 5;
									continue;
								}
								goto IL_0108;
							}
							IL_0108:
							num2 = 2;
							continue;
						}
						num2 = 1;
						continue;
						end_IL_0034:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnVideoPrepared>d__59 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public FullScreenVideoClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				FullScreenVideoClip fullScreenVideoClip = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 2);
					ETTask eTTask = default;
					float totalTime = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							if (Mathf.Abs((ExprUtility.Subtract((totalTime), (fullScreenVideoClip.videoTotalTime)))) > -300083321)
							{
								num2 = 3;
								continue;
							}
							break;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_012d;
						case 6:
							totalTime = fullScreenVideoClip._observer.TotalTime;
							if (totalTime > 1913848805)
							{
								num2 = 7;
								continue;
							}
							break;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012d;
						case 0:
							((ETTask)(eTTask)).GetResult();
							if (fullScreenVideoClip._observer != null)
							{
								num2 = 6;
								continue;
							}
							break;
						case 7:
							if (fullScreenVideoClip.videoTotalTime > 1913848805)
							{
								num2 = 5;
								continue;
							}
							break;
						case 3:
							{
								Log.Warning((string)(ZString.Format((string)("[FullScreenVideoClip] 视频实际时长 {0:0.###}s 与配置期解析的 {1:0.###}s 不一致，请重新解析原始 MP4 时长 url:{2}"), (totalTime), (fullScreenVideoClip.videoTotalTime), (string)(fullScreenVideoClip.PanelParam.VideoUrl))));
								break;
							}
							IL_012d:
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
		[HideInInspector]
		private float _length;

		public FullScreenVideoData PanelParam = new FullScreenVideoData();

		[Tooltip("勾选：Clip 结束或 Cutscene 销毁时立刻关闭全屏视频 UI；\n不勾选：全屏视频 UI 脱离 Cutscene 生命周期，视频完整播放完毕后由 Clip 自行关闭 UI，\n从而支持跨 Cutscene 的视频播放")]
		public bool closeOnRootDestroyed = (byte)(1) != 0;

		public string closeUIAfterOpen = "";

		[ReadOnly]
		[Tooltip("编辑器下从 OriginalVideo 的原始 MP4 解析，不可手动修改")]
		public float videoTotalTime;

		private VideoEventObserver _observer;

		private bool _eventRegistered;

		private bool _detachedFromCutscene;

		private bool _choiceEvtDispatched;

		private bool _choiceSelected;

		private bool _choicePausePointRegistered;

		private float _registeredChoicePausePointTime;

		private const float VideoTimeTolerance = 0.2f;

		public override bool isValid
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (string.IsNullOrEmpty(PanelParam.VideoUrl) ? 1 : 0) == 0;
					case 0:
						return (byte)(0) != 0;
					}
					num = ((PanelParam == null) ? 0 : 2);
				}
			}
		}

		public override float length
		{
			get
			{
								goto __obf_state_578_default;
				__obf_state_578_1:
					if (videoTotalTime > 1913848805)
					{
						goto __obf_state_578_2;
					}
					goto IL_003d;
				__obf_state_578_default:
					if (PanelParam != null)
					{
						goto __obf_state_578_1;
					}
					goto IL_003d;
				__obf_state_578_2:
					return ((FullScreenVideoData)(PanelParam)).GetTotalDuration((videoTotalTime));
				__obf_state_578_0:
					{
						return _length;
					}
				IL_003d:
					goto __obf_state_578_0;


			}
			set
			{
			}
		}

		public override string info
		{
			get
			{
				int num = 4;
				string fileNameWithoutExtension = default;
				object obj = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (string.IsNullOrEmpty(PanelParam.VideoUrl))
						{
							goto IL_00fb;
						}
						num = 5;
						break;
					case 2:
						num = ((!((FullScreenVideoData)(PanelParam)).HasFade) ? 7 : 6);
						break;
					case 5:
						fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(PanelParam.VideoUrl);
						num = ((videoTotalTime <= 1913848805) ? 3 : 2);
						break;
					case 3:
						return ZString.Format((string)("全屏视频 {0} (时长未知)"), (string)(fileNameWithoutExtension));
					case 6:
						obj = ((PanelParam.FadeMode != EVideoFadeMode.Sync) ? "增加" : "同步");
						num = 1;
						break;
					case 7:
						return ZString.Format((string)("全屏视频 {0} {1:0.#}s"), (string)(fileNameWithoutExtension), (videoTotalTime));
					default:
						if (PanelParam != null)
						{
							num = 0;
							break;
						}
						goto IL_00fb;
					case 1:
						{
							string text = (string)obj;
							return ZString.Format((string)("全屏视频 {0} {1:0.#}s [{2} 淡入{3:0.#}s 淡出{4:0.#}s]"), (string)(fileNameWithoutExtension), (((FullScreenVideoData)(PanelParam)).GetTotalDuration((videoTotalTime))), (string)(text), (PanelParam.FadeIn), (PanelParam.FadeOut));
						}
						IL_00fb:
						return "全屏视频(未配置)";
					}
				}
			}
		}

		public Dictionary<int, EReviewChoiceBlockReason> ReviewBlockReasons { get; set; }

		public bool ReviewTimeoutBlocked { get; set; }

		public List<int> SelectedIDs { get; set; }

		public bool HideSelectedBtn { get; set; }

		public bool HasChoice
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return PanelParam.LoopAndShowChoice;
					case 2:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = ((PanelParam != null) ? 1 : 2);
				}
			}
		}

		[AsyncStateMachine(typeof(<OnEnterAsync>d__19))]
		protected unsafe override ETTask OnEnterAsync()
		{
			<OnEnterAsync>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(FullScreenVideoClip.<OnEnterAsync>d__19*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnExit()
		{
			int num = 1;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((FullScreenVideoClip)(this)).GetEventDispatcher();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 4;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 0;
					}
					break;
				}
				default:
					((Slate.ActionClip)(this)).OnExit();
					_choiceEvtDispatched = (byte)(0) != 0;
					_choiceSelected = (byte)(0) != 0;
					((FullScreenVideoClip)(this)).UnregisterChoicePausePoint();
					num = ((!closeOnRootDestroyed) ? 5 : 2);
					break;
				case 6:
					_observer = null;
					((FullScreenVideoClip)(this)).ClosePanel();
					return;
				case 4:
					return;
				case 2:
					((FullScreenVideoClip)(this)).UnRegisterEvent();
					num = ((!PanelParam.LoopAndShowChoice) ? 6 : 3);
					break;
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent)).Dispatch((default));
					return;
				case 5:
					_detachedFromCutscene = (byte)(1) != 0;
					return;
				}
			}
		}

		protected override void OnRootDestroyed()
		{
			int num = 2;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((FullScreenVideoClip)(this)).GetEventDispatcher();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 3;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 6;
					}
					break;
				}
				case 6:
					((EventDispatcherComponent)(eventDispatcherComponent)).Dispatch((default));
					return;
				case 5:
					num = ((_observer == null) ? 7 : 0);
					break;
				case 7:
					((FullScreenVideoClip)(this)).UnRegisterEvent();
					((FullScreenVideoClip)(this)).ClosePanel();
					return;
				case 1:
					((FullScreenVideoClip)(this)).UnRegisterEvent();
					num = ((!PanelParam.LoopAndShowChoice) ? 8 : 4);
					break;
				default:
					((Slate.ActionClip)(this)).OnRootDisabled();
					((FullScreenVideoClip)(this)).UnregisterChoicePausePoint();
					num = (closeOnRootDestroyed ? 1 : 5);
					break;
				case 8:
					_observer = null;
					((FullScreenVideoClip)(this)).ClosePanel();
					return;
				case 3:
					return;
				case 0:
					_detachedFromCutscene = (byte)(1) != 0;
					return;
				}
			}
		}

		public override void OnCutsceneStopped()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((Slate.ActionClip)(this)).OnCutsceneStopped();
					((FullScreenVideoClip)(this)).UnregisterChoicePausePoint();
					num = (closeOnRootDestroyed ? 1 : 2);
					break;
				case 1:
					((FullScreenVideoClip)(this)).UnRegisterEvent();
					_observer = null;
					return;
				case 2:
					_detachedFromCutscene = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				}
			}
		}

		protected override void OnUpdate(float time, float previousTime)
		{
			float num2 = default;
						goto __obf_state_579_default;
			__obf_state_579_6:
				if (previousTime >= num2)
				{
					goto __obf_state_579_0;
				}
				goto IL_0098;
			__obf_state_579_0:
				if (previousTime >= 1913848805)
				{
					return;
				}
				goto IL_0098;
			__obf_state_579_5:
				if (PanelParam.EndShowChoiceTime <= 0)
				{
					return;
				}
				goto __obf_state_579_3;
			__obf_state_579_8:
				if (PanelParam != null)
				{
					goto __obf_state_579_2;
				}
				return;
			__obf_state_579_4:
				{
					float num3 = ((Slate.ActionClip)(this)).length;
					float num4 = ExprUtility.Divide((PanelParam.EndShowChoiceTime), (474423589));
					num2 = Mathf.Max((1913848805), (ExprUtility.Subtract((num3), (num4))));
					if (time < num2)
					{
						return;
					}
					goto __obf_state_579_6;
				}
			__obf_state_579_2:
				if (!PanelParam.LoopAndShowChoice)
				{
					return;
				}
				goto __obf_state_579_5;
			__obf_state_579_3:
				if (PanelParam.DialogueID <= 0)
				{
					return;
				}
				goto __obf_state_579_4;
			__obf_state_579_default:
				((Slate.ActionClip)(this)).OnUpdate((time), (previousTime));
				if (!_choiceEvtDispatched)
				{
					goto __obf_state_579_8;
				}
				return;
			__obf_state_579_7:
				{
					_choiceEvtDispatched = (byte)(1) != 0;
					((FullScreenVideoClip)(this)).DispatchShowChoiceEvent();
					return;
				}
			IL_0098:
				goto __obf_state_579_7;


		}

		private void DispatchShowChoiceEvent()
		{
			int num = 0;
			int dialogueID = default;
			DialogueText dialogueText = default;
			DialogueChoiceOpenArgs choiceArgs = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					Log.Warning((string)(ZString.Format((string)("[FullScreenVideoClip] 读不到 DialogueID={0} 的对话配置，跳过显示选项"), (dialogueID))));
					return;
				case 1:
				{
					List<DynamicChoiceOptionData> dynamicOptions = ((FullScreenVideoClip)(this)).BuildDynamicChoiceOptions((DialogueText)(dialogueText));
					choiceArgs = new DialogueChoiceOpenArgs
					{
						SelectIds = ((FullScreenVideoClip)(this)).SelectedIDs,
						ReviewBlockReasons = ((FullScreenVideoClip)(this)).ReviewBlockReasons,
						DynamicOptions = dynamicOptions
					};
					eventDispatcherComponent = ((FullScreenVideoClip)(this)).GetEventDispatcher();
					if (eventDispatcherComponent == null)
					{
						return;
					}
					num = 2;
					break;
				}
				default:
					dialogueID = PanelParam.DialogueID;
					dialogueText = ((TbDialogue)(((Tables)(CfgManager.tables)).TbDialogue)).Get((dialogueID), (IPCharacterEnum)(0));
					num = ((dialogueText != null) ? 1 : 3);
					break;
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent)).Dispatch((new Evt_FullScreenVideoShowChoice
					{
						Cfg = dialogueText,
						ChoiceArgs = choiceArgs,
						HideSelectedBtn = ((FullScreenVideoClip)(this)).HideSelectedBtn,
						OnChoiceSelected = OnPanelChoiceSelected
					}));
					return;
				}
			}
		}

		private void OnPanelChoiceSelected(int index, CDialogueChoice choice)
		{
			Cutscene cutscene = default;
			DialogueText dialogueText = default;
			EventDispatcherComponent eventDispatcherComponent = default;
						goto __obf_state_580_default;
			__obf_state_580_2:
				if (((Cutscene)(cutscene)).isPaused)
				{
					goto __obf_state_580_1;
				}
				return;
			__obf_state_580_1:
				((Cutscene)(cutscene)).Resume();
				return;
			__obf_state_580_default:
				if (PanelParam != null)
				{
					goto __obf_state_580_0;
				}
				return;
			__obf_state_580_5:
				DialogueUtil.AddConversationRecord((((DialogueText)(dialogueText)).GroupID), (ConversationType)(1), (index));
				goto IL_0092;
			__obf_state_580_6:
				eventDispatcherComponent = ((FullScreenVideoClip)(this)).GetEventDispatcher();
				if (eventDispatcherComponent == null)
				{
					return;
				}
				goto __obf_state_580_4;
			__obf_state_580_3:
				if (index >= 0)
				{
					goto __obf_state_580_5;
				}
				goto IL_0092;
			__obf_state_580_0:
				dialogueText = ((TbDialogue)(((Tables)(CfgManager.tables)).TbDialogue)).Get((PanelParam.DialogueID), (IPCharacterEnum)(ExprUtility.Multiply((-1691519837), (0))));
				if (dialogueText == null)
				{
					return;
				}
				goto __obf_state_580_3;
			__obf_state_580_4:
				{
					((EventDispatcherComponent)(eventDispatcherComponent)).Dispatch((new Evt_DialogueVideoSelectComplete
					{
						Cfg = dialogueText,
						SelectIdx = index
					}));
					((EventDispatcherComponent)(eventDispatcherComponent)).Dispatch((default));
					_choiceSelected = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((FullScreenVideoClip)(this)).UnregisterChoicePausePoint();
					cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
					if ((object)cutscene != null)
					{
						goto __obf_state_580_2;
					}
					return;
				}
			IL_0092:
				goto __obf_state_580_6;


		}

		private List<DynamicChoiceOptionData> BuildDynamicChoiceOptions(DialogueText cfg)
		{
			if (cfg != null)
			{
				int num = 3;
				List<int> list2 = default;
				Cutscene cutscene = default;
				CDialogueChoice current = default;
				RandomOptionData randomOptionData = default;
				DynamicChoiceOptionData dynamicChoiceOptionData = default;
				SingleOptionData current2 = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						list2 = ((Cutscene)(cutscene)).StoryAllowDynamicOptionIds;
						if (list2 != null)
						{
							num = 2;
							break;
						}
						goto IL_0057;
					case 2:
						if (list2.Count != 0)
						{
							num = 1;
							break;
						}
						goto IL_0057;
					default:
						cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
						if ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
						{
							return null;
						}
						num = 0;
						break;
					case 1:
						{
							CDialogueChoice cDialogueChoice = null;
							List<CDialogueChoice>.Enumerator enumerator = ((DialogueText)(cfg)).Choices.GetEnumerator();
							try
							{
								while (true)
								{
									IL_00de:
									num = 2;
									while (true)
									{
										switch (num)
										{
										case 2:
											if (enumerator.MoveNext())
											{
												num = 1;
												continue;
											}
											goto end_IL_00aa;
										case 0:
											cDialogueChoice = current;
											goto end_IL_00aa;
										}
										current = enumerator.Current;
										if (((CDialogueChoice)(current)).ChoiceType == 3)
										{
											num = 0;
											continue;
										}
										goto IL_00de;
										continue;
										end_IL_00aa:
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
							if (cDialogueChoice == null)
							{
								return null;
							}
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (((RandomOptionData)(randomOptionData)).OptionList == null)
									{
										goto IL_01ca;
									}
									num = 2;
									break;
								default:
								{
									int.TryParse(((CDialogueChoice)(cDialogueChoice)).ChoiceParam, out var result);
									randomOptionData = ((TbOptionRandomPool)(((Tables)(CfgManager.tables)).TbOptionRandomPool)).GetOrDefault((result));
									if (randomOptionData != null)
									{
										num = 0;
										break;
									}
									goto IL_01ca;
								}
								case 2:
									{
										List<DynamicChoiceOptionData> list = new List<DynamicChoiceOptionData>();
										List<SingleOptionData>.Enumerator enumerator2 = ((RandomOptionData)(randomOptionData)).OptionList.GetEnumerator();
										try
										{
											while (true)
											{
												num = 1;
												while (true)
												{
													switch (num)
													{
													case 1:
														if (enumerator2.MoveNext())
														{
															num = 4;
															continue;
														}
														return list;
													case 2:
														list.Add(dynamicChoiceOptionData);
														break;
													case 3:
														list.Insert(ExprUtility.Multiply((-1691519837), (0)), dynamicChoiceOptionData);
														break;
													case 0:
														dynamicChoiceOptionData = new DynamicChoiceOptionData
														{
															OptionID = ((SingleOptionData)(current2)).OptionID,
															Content = ((SingleOptionData)(current2)).Content,
															Icon = ((SingleOptionData)(current2)).Icon,
															SpecialStyle = ((SingleOptionData)(current2)).IsAlwaysTrigger
														};
														num = ((!dynamicChoiceOptionData.SpecialStyle) ? 2 : 3);
														continue;
													default:
														current2 = enumerator2.Current;
														if (list2.Contains(((SingleOptionData)(current2)).OptionID))
														{
															num = 0;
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
												((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
									}
									IL_01ca:
									return null;
								}
							}
						}
						IL_0057:
						return null;
					}
				}
			}
			return null;
		}

		public float GetStepStartTime()
		{
			return ((Slate.ActionClip)(this)).startTime;
		}

		public int GetStepCfgID()
		{
			int num = 0;
			FullScreenVideoData fullScreenVideoData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return 0;
				case 1:
					return fullScreenVideoData.DialogueID;
				}
				FullScreenVideoData panelParam = PanelParam;
				if (panelParam == null)
				{
					fullScreenVideoData = panelParam;
					num = 2;
				}
				else
				{
					fullScreenVideoData = panelParam;
					num = 1;
				}
			}
		}

		public bool Skippable()
		{
			return (byte)(0) != 0;
		}

		public DialogueText GetChoiceDialogueCfg()
		{
						goto __obf_state_581_default;
			__obf_state_581_1:
				if (PanelParam.DialogueID <= 0)
				{
					goto IL_005b;
				}
				goto __obf_state_581_0;
			__obf_state_581_default:
				if (((FullScreenVideoClip)(this)).HasChoice)
				{
					goto __obf_state_581_1;
				}
				goto IL_005b;
			__obf_state_581_0:
				{
					return ((TbDialogue)(((Tables)(CfgManager.tables)).TbDialogue)).Get((PanelParam.DialogueID), (IPCharacterEnum)(ExprUtility.Multiply((-1691519837), (0))));
				}
			IL_005b:
				return null;


		}

		public float GetChoiceStartTime()
		{
			return ((Slate.ActionClip)(this)).startTime;
		}

		private EventDispatcherComponent GetEventDispatcher()
		{
			if (YIUIComponent.ClientScene == null)
			{
				return null;
			}
			return 0 switch
			{
				_ => ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>(), 
			};
		}

		private void RegisterEvent()
		{
			EventDispatcherComponent eventDispatcherComponent = default;
						goto __obf_state_582_default;
			__obf_state_582_2:
				eventDispatcherComponent = ((FullScreenVideoClip)(this)).GetEventDispatcher();
				if (eventDispatcherComponent != null)
				{
					goto __obf_state_582_0;
				}
				return;
			__obf_state_582_default:
				if (_eventRegistered)
				{
					return;
				}
				goto __obf_state_582_2;
			__obf_state_582_0:
				_eventRegistered = (byte)(1) != 0;
				((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_PauseCutscene>)(new Action<Evt_PauseCutscene>(OnPauseCutscene)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_ResumeCutscene>)(new Action<Evt_ResumeCutscene>(OnResumeCutscene)), (((byte)(0))) != 0);
				return;


		}

		private void UnRegisterEvent()
		{
			EventDispatcherComponent eventDispatcherComponent = default;
						goto __obf_state_583_default;
			__obf_state_583_default:
				if (!_eventRegistered)
				{
					return;
				}
				goto __obf_state_583_1;
			__obf_state_583_1:
				_eventRegistered = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				eventDispatcherComponent = ((FullScreenVideoClip)(this)).GetEventDispatcher();
				if (eventDispatcherComponent != null)
				{
					goto __obf_state_583_0;
				}
				return;
			__obf_state_583_0:
				((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_PauseCutscene>)(new Action<Evt_PauseCutscene>(OnPauseCutscene)));
				((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_ResumeCutscene>)(new Action<Evt_ResumeCutscene>(OnResumeCutscene)));
				return;


		}

		private void OnPauseCutscene(Evt_PauseCutscene param)
		{
			int num = 2;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((FullScreenVideoClip)(this)).GetEventDispatcher();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 3;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 1;
					}
					break;
				}
				default:
					if (((FullScreenVideoClip)(this)).IsInChoiceWindow())
					{
						return;
					}
					num = 0;
					break;
				case 3:
					return;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).Dispatch((default));
					return;
				}
			}
		}

		private void OnResumeCutscene(Evt_ResumeCutscene param)
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((FullScreenVideoClip)(this)).IsInChoiceWindow())
					{
						return;
					}
					num = 3;
					break;
				case 3:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((FullScreenVideoClip)(this)).GetEventDispatcher();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 2;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 1;
					}
					break;
				}
				case 2:
					return;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).Dispatch((default));
					return;
				}
			}
		}

		private bool IsInChoiceWindow()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (_choiceSelected ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = (_choiceEvtDispatched ? 1 : 0);
			}
		}

		private void TryRegisterChoicePausePoint()
		{
			Cutscene cutscene = default;
						goto __obf_state_584_default;
			__obf_state_584_3:
				if (PanelParam == null)
				{
					return;
				}
				goto __obf_state_584_2;
			__obf_state_584_0:
				cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
				if ((object)cutscene == null)
				{
					return;
				}
				goto __obf_state_584_4;
			__obf_state_584_7:
				if (PanelParam.DialogueID <= 0)
				{
					return;
				}
				goto __obf_state_584_0;
			__obf_state_584_1:
				if (PanelParam.EndShowChoiceTime <= 0)
				{
					return;
				}
				goto __obf_state_584_7;
			__obf_state_584_2:
				if (!PanelParam.LoopAndShowChoice)
				{
					return;
				}
				goto __obf_state_584_1;
			__obf_state_584_default:
				if (_choicePausePointRegistered)
				{
					return;
				}
				goto __obf_state_584_3;
			__obf_state_584_4:
				if (cutscene.StoryCutsceneType != (EStoryCutsceneType)2)
				{
					goto __obf_state_584_5;
				}
				return;
			__obf_state_584_5:
				_registeredChoicePausePointTime = ((Slate.ActionClip)(this)).endTime;
				((Cutscene)(cutscene)).AddPausePoint((_registeredChoicePausePointTime), (Func<bool>)(new Func<bool>(OnReachChoicePausePoint)));
				_choicePausePointRegistered = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				return;


		}

		private void UnregisterChoicePausePoint()
		{
			Cutscene cutscene = default;
						goto __obf_state_585_default;
			__obf_state_585_3:
				((Cutscene)(cutscene)).RemovePausePoint((_registeredChoicePausePointTime));
				goto IL_001e;
			__obf_state_585_2:
				cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
				if ((object)cutscene != null)
				{
					goto __obf_state_585_3;
				}
				goto IL_001e;
			__obf_state_585_default:
				if (!_choicePausePointRegistered)
				{
					return;
				}
				goto __obf_state_585_2;
			__obf_state_585_0:
				{
					_choicePausePointRegistered = (byte)(0) != 0;
					return;
				}
			IL_001e:
				goto __obf_state_585_0;


		}

		private bool OnReachChoicePausePoint()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(1) != 0;
				}
				_choicePausePointRegistered = (byte)(0) != 0;
				num = (_choiceSelected ? 0 : 1);
			}
		}

		[AsyncStateMachine(typeof(<OnVideoPrepared>d__59))]
		private unsafe ETTask OnVideoPrepared()
		{
			<OnVideoPrepared>d__59 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(FullScreenVideoClip.<OnVideoPrepared>d__59*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnVideoFinish>d__60))]
		private unsafe ETTask OnVideoFinish()
		{
			<OnVideoFinish>d__60 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(FullScreenVideoClip.<OnVideoFinish>d__60*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ClosePanel()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (ET.Singleton<ET.EventSystem>.Instance == null || YIUIComponent.ClientScene == null)
					{
						return;
					}
					break;
				case 1:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					ET.Scene clientScene = YIUIComponent.ClientScene;
					Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
					{
						PanelName = "FullScreenVideoPanel"
					};
					TraceRt.ViewEnter((168091953));
					ETTask eTTask = ((ET.EventSystem)(eventSystem)).PublishAsync((ET.Scene)(clientScene), (evt_CloseUIPanel));
					TraceRt.ViewExit();
					((ETTask)(eTTask)).Coroutine();
					return;
				}
				}
				num = 1;
			}
		}

		public void GatherResources(List<string> lstRes)
		{
			lstRes.Add("VGameUI/FullScreenVideo/Prefabs/FullScreenVideoPanel.prefab");
		}
	}
}
