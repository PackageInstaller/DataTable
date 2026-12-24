namespace VGame.YIUI.CultivationMain
{
	public sealed class CultivationMainWatchView : CultivationMainWatchViewBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <MatchWatchItems>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationMainWatchView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationMainWatchView cultivationMainWatchView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 0);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							if (((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult() != YIUIAsyncMatchResult.Committed)
							{
								break;
							}
							num2 = 2;
							continue;
						default:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<Item_WatchViewList_CellData>)(cultivationMainWatchView._watchItemDataList), (PooledUIElementCollection<Item_WatchViewList_Cell>)(cultivationMainWatchView._watchItemList), (Action<Item_WatchViewList_CellData, Item_WatchViewList_Cell, int>)(new Action<Item_WatchViewList_CellData, Item_WatchViewList_Cell, int>(cultivationMainWatchView.SetWatchItemDataAction)), (RectTransform)(((CultivationMainWatchViewBase)(cultivationMainWatchView)).u_ComContainer_CharacterSelectRectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00a7;
						case 3:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a7;
						case 2:
							{
								((CultivationMainWatchView)(cultivationMainWatchView)).RefreshEnterState();
								break;
							}
							IL_00a7:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationMainWatchView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationMainWatchView cultivationMainWatchView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0056;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0056;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((Animator)(((CultivationMainWatchViewBase)(cultivationMainWatchView)).u_ComCultivationMainWatchViewAnimator)).Play((UIAnimNameDefine.HideHash));
								break;
							}
							IL_0056:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationMainWatchView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationMainWatchView cultivationMainWatchView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00bb;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00bb;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((CultivationMainWatchView)(cultivationMainWatchView)).Update();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00bb:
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpenTween>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationMainWatchView <>4__this;

			private int <openTweenVersion>5__2;

			private IInteractionBlockScope <block>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationMainWatchView cultivationMainWatchView = <>4__this;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						<openTweenVersion>5__2 = cultivationMainWatchView._openTweenVersion;
						<block>5__3 = InteractionBlock.Acquire();
					}
					try
					{
						int num2 = ((num == 0) ? 4 : 6);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 7:
								cultivationMainWatchView._pendingGuideBlock = <block>5__3;
								<block>5__3 = null;
								goto end_IL_007a;
							case 0:
								Log.LogInfo((string)("[新手引导] 42正常触发"));
								((NewbieGuideComponent)(((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp())).TryStartWatchSurveyGuide2();
								if (((CultivationScheduleComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp())).GetHasAssistCharacterFlag())
								{
									num2 = 5;
									break;
								}
								goto end_IL_007a;
							case 1:
								Log.LogInfo((string)("[新手引导] 41尚未上报成功,但UI表现已到42触发时机"));
								cultivationMainWatchView._delayTriggerGuide = (byte)(1) != 0;
								if (cultivationMainWatchView._pendingGuideBlock == null)
								{
									num2 = 7;
									break;
								}
								goto end_IL_007a;
							case 3:
								((ETTask)(eTTask)).GetResult();
								if (<openTweenVersion>5__2 == cultivationMainWatchView._openTweenVersion)
								{
									num2 = 8;
									break;
								}
								goto end_IL_007a;
							case 5:
								((NewbieGuideComponent)(((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp())).TryPROTOCOL_MERCENARY();
								goto end_IL_007a;
							default:
								eTTask = ((ETTask)(((Animator)(((CultivationMainWatchViewBase)(cultivationMainWatchView)).u_ComCultivationMainWatchViewAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									break;
								}
								goto IL_0150;
							case 2:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 8:
								num2 = ((GuideTriggerService.RunningGuideId == 2000141) ? 1 : 0);
								break;
							case 4:
								{
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0150;
								}
								IL_0150:
								num2 = 3;
								break;
							}
							continue;
							end_IL_007a:
							break;
						}
					}
					finally
					{
						int num2 = 1;
						IInteractionBlockScope interactionBlockScope = default;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									num2 = 3;
									continue;
								}
								break;
							case 3:
							{
								IInteractionBlockScope interactionBlockScope2 = <block>5__3;
								if (interactionBlockScope2 == null)
								{
									interactionBlockScope = interactionBlockScope2;
									num2 = 0;
								}
								else
								{
									interactionBlockScope = interactionBlockScope2;
									num2 = 2;
								}
								continue;
							}
							case 0:
								break;
							case 2:
								interactionBlockScope.Dispose();
								break;
							}
							break;
						}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<block>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<block>5__3 = null;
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

		private bool _delayTriggerGuide;

		private IInteractionBlockScope _pendingGuideBlock;

		private int _openTweenVersion;

		private const int UnselectedFlag = -1;

		private int _selectPosition = -1;

		private readonly Dictionary<int, List<CharAuraOutlineController>> _outlineControllers = new Dictionary<int, List<CharAuraOutlineController>>();

		private List<Item_WatchViewList_CellData> _watchItemDataList = new List<Item_WatchViewList_CellData>();

		private PooledUIElementCollection<Item_WatchViewList_Cell> _watchItemList;

		protected override void Initialize()
		{
			((CultivationMainWatchView)(this)).InitOutlineControllers();
			_watchItemList = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_WatchViewList_Cell>((UIBase)(this));
			((Btn_Common_Big)(((CultivationMainWatchViewBase)(this)).u_UIBtn_ConfirmWatch)).SetBtnName((string)("确认选择"));
			((Btn_Common_Small)(((CultivationMainWatchViewBase)(this)).u_UIBtn_RetunReady)).SetBtnName((string)("返回"));
			((Btn_Common_Small)(((CultivationMainWatchViewBase)(this)).u_UIBtn_RetunReady)).SetBtnAudio((30027));
			((Btn_Common_Big)(((CultivationMainWatchViewBase)(this)).u_UIBtn_ConfirmWatch)).SetBtnAudio((ExprUtility.Multiply((-1048512837), (-636274648))));
			((Btn_Common_Big)(((CultivationMainWatchViewBase)(this)).u_UIBtn_ConfirmWatch)).SetBtnAction((UnityAction)(new UnityAction(OnConfirmWatchAction)));
			((Btn_Common_Small)(((CultivationMainWatchViewBase)(this)).u_UIBtn_RetunReady)).SetBtnAction((UnityAction)(new UnityAction(OnReturnReadyAction)));
		}

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationCharacterPositionChanged>)(new Action<Evt_CultivationCharacterPositionChanged>(OnCharacterPositionChanged)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationCharacterFormChanged>)(new Action<Evt_CultivationCharacterFormChanged>(OnCharacterFormChanged)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_NewbieGuideFinished>)(new Action<Evt_NewbieGuideFinished>(OnNewbieGuideFinished)), (((byte)(0))) != 0);
		}

		protected override void OnDisable()
		{
			((CultivationMainWatchView)(this)).ClearOpenTweenState();
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationCharacterPositionChanged>)(new Action<Evt_CultivationCharacterPositionChanged>(OnCharacterPositionChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationCharacterFormChanged>)(new Action<Evt_CultivationCharacterFormChanged>(OnCharacterFormChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_NewbieGuideFinished>)(new Action<Evt_NewbieGuideFinished>(OnNewbieGuideFinished)));
			((CultivationMainWatchView)(this)).SetOutlineControllerEnable((-1), (((byte)(0))) != 0);
		}

		protected override void OnDestroy()
		{
			((CultivationMainWatchView)(this)).ClearOpenTweenState();
			((CultivationMainWatchView)(this)).SetOutlineControllerEnable((-1), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((CultivationMainWatchView)(this)).DestroyOutlineControllers();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__4))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__8))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ClearOpenTweenState()
		{
			int num = 1;
			IInteractionBlockScope interactionBlockScope = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					interactionBlockScope.Dispose();
					goto case 0;
				case 0:
					num = 2;
					continue;
				case 2:
					_pendingGuideBlock = null;
					((Animator)(((CultivationMainWatchViewBase)(this)).u_ComCultivationMainWatchViewAnimator)).CancelCurrentAnimation();
					return;
				}
				_openTweenVersion = ExprUtility.Add((_openTweenVersion), (1));
				_delayTriggerGuide = (byte)(0) != 0;
				IInteractionBlockScope pendingGuideBlock = _pendingGuideBlock;
				if (pendingGuideBlock == null)
				{
					interactionBlockScope = pendingGuideBlock;
					num = 0;
				}
				else
				{
					interactionBlockScope = pendingGuideBlock;
					num = 3;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__10))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnConfirmWatchAction()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((CultivationMainWatchView)(this)).HasAnySelection())
					{
						return;
					}
					break;
				case 0:
				{
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
					{
						Key = "GuideCompleteKey_SelectWatchCharacterComfirm"
					}));
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					Evt_TriggerCultivationSignal evt_TriggerCultivationSignal = new Evt_TriggerCultivationSignal
					{
						signal = (AudioSignal)(100024)
					};
					TraceRt.ViewEnter((100619086));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_TriggerCultivationSignal));
					TraceRt.ViewExit();
					CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					((CultivationScheduleComponent)(((CultivationComponent)(cultivationComponent)).ScheduleComp())).SetSelectingWatchingCharacter((((byte)(0))) != 0);
					((CultivationComponent)(cultivationComponent)).TransferToNextStage((cfg.Cultivation.EScheduleStageType)(ExprUtility.Multiply((-875938825), (1760768908))));
					return;
				}
				}
				num = 0;
			}
		}

		private void OnReturnReadyAction()
		{
			((CultivationScheduleComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp())).SetSelectingWatchingCharacter((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((ETTask<CultivationMainView>)(((BaseView)(this)).OpenViewAsync<CultivationMainView>())).Coroutine();
		}

		private void InitOutlineControllers()
		{
			switch (0)
			{
			default:
			{
				_outlineControllers.Clear();
				CultivationScriptComponent cultivationScriptComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp();
				YIUI_CultivationMainComponent yIUI_CultivationMainComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_CultivationMainComponent>();
				using IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacters((Func<CultivationCharacterData, bool>)(null)).GetEnumerator();
				int position = default;
				List<CharAuraOutlineController> value = default;
				CharAuraOutlineController[] array = default;
				GameObject gameObject = default;
				while (true)
				{
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 3:
							if (!_outlineControllers.TryGetValue(position, out value))
							{
								num = 2;
								continue;
							}
							goto IL_00db;
						case 0:
							array = ((GameObject)(gameObject)).GetComponentsInChildren<CharAuraOutlineController>();
							if (!((IList<CharAuraOutlineController>)(array)).IsNullOrEmpty())
							{
								num = 3;
								continue;
							}
							break;
						case 2:
							value = (_outlineControllers[position] = new List<CharAuraOutlineController>());
							goto IL_00db;
						case 1:
							if (enumerator.MoveNext())
							{
								num = 5;
								continue;
							}
							return;
						default:
							position = enumerator.Current.Position;
							gameObject = ((YIUI_CultivationMainComponent)(yIUI_CultivationMainComponent)).GetCharacterModelByPosition((position));
							if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
							{
								num = 0;
								continue;
							}
							break;
						case 4:
							{
								value.AddRange(array);
								break;
							}
							IL_00db:
							num = 4;
							continue;
						}
						break;
					}
				}
			}
			}
		}

		private void SetOutlineControllerEnable(int selectPosition, bool enable)
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, List<CharAuraOutlineController>>.Enumerator enumerator = _outlineControllers.GetEnumerator();
				try
				{
					List<CharAuraOutlineController> list3 = default;
					int num5 = default;
					List<CharAuraOutlineController> list5 = default;
					CharAuraOutlineController current = default;
					CharAuraOutlineController charAuraOutlineController3 = default;
					CharAuraOutlineController charAuraOutlineController = default;
					int num6 = default;
					while (true)
					{
						switch (0)
						{
						}
						if (!enumerator.MoveNext())
						{
							return;
						}
						int num = 2;
						while (true)
						{
							List<CharAuraOutlineController> list4;
							int num4;
							switch (num)
							{
							case 0:
								list4 = list3;
								num4 = 1;
								goto IL_00a7;
							case 1:
								list4 = list3;
								num4 = ((selectPosition == -1) ? 1 : 0);
								goto IL_00a7;
							default:
								var (num3, list2) = enumerator.Current;
								if (selectPosition != num3)
								{
									list3 = list2;
									num = 1;
								}
								else
								{
									list3 = list2;
									num = 0;
								}
								continue;
							case 3:
								break;
								IL_00a7:
								num5 = num4;
								list5 = list4;
								num = 3;
								continue;
							}
							break;
						}
						List<CharAuraOutlineController> list6 = list5;
						bool flag = (byte)num5 != 0;
						List<CharAuraOutlineController>.Enumerator enumerator2 = list6.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0146:
								num = 5;
								while (true)
								{
									CharAuraOutlineController charAuraOutlineController4;
									int num7;
									switch (num)
									{
									default:
										current = enumerator2.Current;
										if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
										{
											num = 1;
											continue;
										}
										break;
									case 2:
										charAuraOutlineController4 = charAuraOutlineController3;
										num7 = ExprUtility.Multiply((-1691519837), (0));
										goto IL_01a8;
									case 0:
										charAuraOutlineController4 = charAuraOutlineController3;
										num7 = (((UICharacterOutlineBinder)(((CultivationMainWatchViewBase)(this)).u_ComCharacterOutlineBinderUICharacterOutlineBinder)).ApplyConfigTo((CharAuraOutlineController)(current)) ? 1 : 0);
										goto IL_01a8;
									case 5:
										if (!enumerator2.MoveNext())
										{
											goto end_IL_00cd;
										}
										num = 3;
										continue;
									case 1:
									{
										CharAuraOutlineController charAuraOutlineController2 = current;
										if (ExprUtility.And((flag ? 1 : 0), (enable ? 1 : 0)) != 0)
										{
											charAuraOutlineController3 = charAuraOutlineController2;
											num = 0;
										}
										else
										{
											charAuraOutlineController3 = charAuraOutlineController2;
											num = 2;
										}
										continue;
									}
									case 4:
										{
											((Behaviour)(charAuraOutlineController)).enabled = (((byte)num6)) != 0;
											break;
										}
										IL_01a8:
										num6 = num7;
										charAuraOutlineController = charAuraOutlineController4;
										num = 4;
										continue;
									}
									goto IL_0146;
									continue;
									end_IL_00cd:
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

		private void DestroyOutlineControllers()
		{
			switch (0)
			{
			}
			Dictionary<int, List<CharAuraOutlineController>>.Enumerator enumerator = _outlineControllers.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0072:
					int num = 0;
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
							goto end_IL_0032;
						}
						enumerator.Current.Deconstruct(out var _, out var value);
						value.Clear();
						goto IL_0072;
						continue;
						end_IL_0032:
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
			_outlineControllers.Clear();
		}

		public void Update()
		{
			((CultivationMainWatchView)(this)).BuildWatchItemDataList();
			((CultivationMainWatchView)(this)).UpdateConfirmButtonState();
			((CultivationMainWatchView)(this)).RefreshReturnBtnVisible();
		}

		private void RefreshReturnBtnVisible()
		{
			((UIBase)(((CultivationMainWatchViewBase)(this)).u_UIBtn_RetunReady)).SetActive(((CultivationHudUnlockUtil.MainWatchViewReturnVisible() ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((CultivationMainWatchViewBase)(this)).u_ComLineRectTransform)).gameObject)).SetActive(((CultivationHudUnlockUtil.MainWatchViewReturnVisible() ? ((byte)1) : ((byte)0))) != 0);
		}

		private void BuildWatchItemDataList()
		{
			int num = 0;
			CultivationScheduleComponent cultivationScheduleComponent = default;
			(int, bool) tuple2 = default;
			Cfg.Commoneffect.GainMercenaryBeforeStart gainMercenaryBeforeStart = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_watchItemDataList == null)
					{
						num = 1;
						break;
					}
					goto IL_0026;
				case 1:
					_watchItemDataList = new List<Item_WatchViewList_CellData>();
					goto IL_0026;
				case 2:
					{
						_watchItemDataList.Clear();
						CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
						CultivationScriptComponent cultivationScriptComponent = ((CultivationComponent)(cultivationComponent)).ScriptComp();
						using (IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(cultivationScriptComponent)).GetDayCharacters().GetEnumerator())
						{
							while (true)
							{
								IL_00f7:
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
										goto end_IL_008f;
									}
									CultivationCharacterData current = enumerator.Current;
									Item_WatchViewList_CellData item_WatchViewList_CellData = new Item_WatchViewList_CellData();
									item_WatchViewList_CellData.CellType = (EItem_WatchViewList_CellType)ExprUtility.Xor((-2097817526), (-2097817525));
									item_WatchViewList_CellData.CharacterData = current;
									_watchItemDataList.Add(item_WatchViewList_CellData);
									goto IL_00f7;
									continue;
									end_IL_008f:
									break;
								}
								break;
							}
						}
						num = 1;
						while (true)
						{
							CultivationScheduleComponent cultivationScheduleComponent2;
							switch (num)
							{
							case 5:
							{
								cultivationScheduleComponent2 = cultivationScheduleComponent;
								Item_WatchViewList_CellData item_WatchViewList_CellData2 = new Item_WatchViewList_CellData
								{
									CellType = (EItem_WatchViewList_CellType)2
								};
								(item_WatchViewList_CellData2.Days, _) = tuple2;
								_watchItemDataList.Add(item_WatchViewList_CellData2);
								goto IL_0241;
							}
							case 0:
							{
								Item_WatchViewList_CellData item_WatchViewList_CellData3 = new Item_WatchViewList_CellData();
								item_WatchViewList_CellData3.CellType = (EItem_WatchViewList_CellType)3;
								item_WatchViewList_CellData3.MercenaryName = Lang.GetText((((Cfg.Commoneffect.GainMercenaryBeforeStart)(gainMercenaryBeforeStart)).GoOutTextID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								_watchItemDataList.Add(item_WatchViewList_CellData3);
								goto IL_01f8;
							}
							default:
								cultivationScheduleComponent2 = ((CultivationComponent)(cultivationComponent)).ScheduleComp();
								tuple2 = ((CultivationScriptComponent)(cultivationScriptComponent)).GetSingleInquiryInfo();
								if (tuple2.Item2)
								{
									cultivationScheduleComponent = cultivationScheduleComponent2;
									num = 5;
									break;
								}
								goto IL_0241;
							case 4:
								if (((CultivationScheduleComponent)(cultivationScheduleComponent)).GetHasAssistCharacterFlag())
								{
									num = 3;
									break;
								}
								goto IL_01f8;
							case 3:
								gainMercenaryBeforeStart = ((CultivationScriptComponent)(cultivationScriptComponent)).GetGainMercenaryEffect();
								if (gainMercenaryBeforeStart != null)
								{
									num = 0;
									break;
								}
								goto IL_01f8;
							case 2:
								{
									((ETTask)(((CultivationMainWatchView)(this)).MatchWatchItems())).Coroutine();
									return;
								}
								IL_01f8:
								num = 2;
								break;
								IL_0241:
								cultivationScheduleComponent = cultivationScheduleComponent2;
								num = 4;
								break;
							}
						}
					}
					IL_0026:
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<MatchWatchItems>d__24))]
		private unsafe ETTask MatchWatchItems()
		{
			<MatchWatchItems>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshEnterState()
		{
			int num = 6;
			CultivationScheduleComponent cultivationScheduleComponent = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((!((CultivationScheduleComponent)(cultivationScheduleComponent)).DoRequestAssist()) ? 0 : 5);
					break;
				case 0:
					num = ((((CultivationScheduleComponent)(cultivationScheduleComponent)).GetScheduleWatchingCharacterIP() != cfg.ip_character.IPCharacterEnum.None) ? 2 : 1);
					break;
				case 2:
					((CultivationMainWatchView)(this)).SelectWatchItemAction((EItem_WatchViewList_CellType)(1), (cfg.ip_character.IPCharacterEnum)((int)((CultivationScheduleComponent)(cultivationScheduleComponent)).GetScheduleWatchingCharacterIP()));
					return;
				case 3:
					((CultivationMainWatchView)(this)).SelectWatchItemAction((EItem_WatchViewList_CellType)(2), (cfg.ip_character.IPCharacterEnum)(ExprUtility.Multiply((-1691519837), (0))));
					return;
				default:
					cultivationScheduleComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp();
					num = ((!((CultivationScheduleComponent)(cultivationScheduleComponent)).DoInvestigate()) ? 4 : 3);
					break;
				case 5:
					((CultivationMainWatchView)(this)).SelectWatchItemAction((EItem_WatchViewList_CellType)(3), (cfg.ip_character.IPCharacterEnum)(0));
					return;
				case 1:
					((CultivationMainWatchView)(this)).SelectWatchItemAction((EItem_WatchViewList_CellType)(0), (cfg.ip_character.IPCharacterEnum)(0));
					return;
				}
			}
		}

		private void SetWatchItemDataAction(Item_WatchViewList_CellData data, Item_WatchViewList_Cell item, int index)
		{
			((Item_WatchViewList_Cell)(item)).SetData((Item_WatchViewList_CellData)(data));
			((Item_WatchViewList_Cell)(item)).SetOnSelectCallback((Action<EItem_WatchViewList_CellType, cfg.ip_character.IPCharacterEnum>)(new Action<EItem_WatchViewList_CellType, cfg.ip_character.IPCharacterEnum>(SelectWatchItemAction)));
		}

		private void SelectWatchItemAction(EItem_WatchViewList_CellType type, cfg.ip_character.IPCharacterEnum ip)
		{
			int num = 3;
			CultivationScheduleComponent cultivationScheduleComponent = default;
			CultivationCharacterData cultivationCharacterData = default;
			CultivationMainWatchView cultivationMainWatchView2 = default;
			CultivationMainWatchView cultivationMainWatchView = default;
			int selectPosition = default;
			while (true)
			{
				CultivationMainWatchView cultivationMainWatchView3;
				int num2;
				switch (num)
				{
				default:
				{
					CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					cultivationScheduleComponent = ((CultivationComponent)(cultivationComponent)).ScheduleComp();
					cultivationCharacterData = ((CultivationScriptComponent)(((CultivationComponent)(cultivationComponent)).ScriptComp())).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)ip));
					if (cultivationCharacterData == null)
					{
						cultivationMainWatchView2 = this;
						num = 1;
					}
					else
					{
						cultivationMainWatchView2 = this;
						num = 0;
					}
					break;
				}
				case 0:
					cultivationMainWatchView3 = cultivationMainWatchView2;
					num2 = cultivationCharacterData.Position;
					goto IL_0084;
				case 1:
					cultivationMainWatchView3 = cultivationMainWatchView2;
					num2 = -1;
					goto IL_0084;
				case 2:
					{
						cultivationMainWatchView._selectPosition = selectPosition;
						((CultivationScheduleComponent)(cultivationScheduleComponent)).SetScheduleWatchingCharacterIP((cfg.ip_character.IPCharacterEnum)((int)ip));
						((CultivationScheduleComponent)(cultivationScheduleComponent)).SetInvestigateFlag((((type == (EItem_WatchViewList_CellType)2) ? ((byte)1) : ((byte)0))) != 0);
						((CultivationScheduleComponent)(cultivationScheduleComponent)).SetRequestAssistFlag((((type == (EItem_WatchViewList_CellType)3) ? ((byte)1) : ((byte)0))) != 0);
						using (IEnumerator<Item_WatchViewList_Cell> enumerator = _watchItemList.GetEnumerator())
						{
							while (true)
							{
								IL_0106:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00e2;
										}
										num = 0;
										continue;
									}
									((Item_WatchViewList_Cell)(enumerator.Current)).UpdateSelect((EItem_WatchViewList_CellType)((int)type), (cfg.ip_character.IPCharacterEnum)((int)ip));
									goto IL_0106;
									continue;
									end_IL_00e2:
									break;
								}
								break;
							}
						}
						switch (0)
						{
						}
						((CultivationMainWatchView)(this)).UpdateConfirmButtonState();
						return;
					}
					IL_0084:
					selectPosition = num2;
					cultivationMainWatchView = cultivationMainWatchView3;
					num = 2;
					break;
				}
			}
		}

		private void UpdateConfirmButtonState()
		{
			int num = 3;
			Btn_Common_Big btn_Common_Big3 = default;
			Btn_Common_Big btn_Common_Big = default;
			int num2 = default;
			while (true)
			{
				Btn_Common_Big btn_Common_Big2;
				int num3;
				switch (num)
				{
				case 0:
					btn_Common_Big2 = btn_Common_Big3;
					num3 = 0;
					goto IL_006a;
				case 1:
					btn_Common_Big2 = btn_Common_Big3;
					num3 = 2;
					goto IL_006a;
				case 2:
					{
						((Btn_Common_Big)(btn_Common_Big)).SetBtnState((Btn_Common_Big.EBtn_Cultivation_BigState)(num2));
						return;
					}
					IL_006a:
					num2 = num3;
					btn_Common_Big = btn_Common_Big2;
					num = 2;
					continue;
				}
				bool flag = ((CultivationMainWatchView)(this)).HasAnySelection();
				Btn_Common_Big btn_Common_Big4 = ((CultivationMainWatchViewBase)(this)).u_UIBtn_ConfirmWatch;
				if (!flag)
				{
					btn_Common_Big3 = btn_Common_Big4;
					num = 1;
				}
				else
				{
					btn_Common_Big3 = btn_Common_Big4;
					num = 0;
				}
			}
		}

		private bool HasAnySelection()
		{
			CultivationScheduleComponent cultivationScheduleComponent = default;
						goto __obf_state_793_default;
			__obf_state_793_0:
				return ((CultivationScheduleComponent)(cultivationScheduleComponent)).DoRequestAssist();
			__obf_state_793_default:
				{
					CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					cultivationScheduleComponent = ((CultivationComponent)(cultivationComponent)).ScheduleComp();
					if (((CultivationScriptComponent)(((CultivationComponent)(cultivationComponent)).ScriptComp())).GetScheduleWatchingCharacter() == null)
					{
						goto __obf_state_793_3;
					}
					goto IL_0084;
				}
			__obf_state_793_3:
				if (!((CultivationScheduleComponent)(cultivationScheduleComponent)).DoInvestigate())
				{
					goto __obf_state_793_0;
				}
				goto IL_0084;
			__obf_state_793_2:
				{
					return (byte)(1) != 0;
				}
			IL_0084:
				goto __obf_state_793_2;


		}

		private void OnCharacterPositionChanged(Evt_CultivationCharacterPositionChanged evt)
		{
			((CultivationMainWatchView)(this)).Update();
		}

		private void OnCharacterFormChanged(Evt_CultivationCharacterFormChanged evt)
		{
			((CultivationMainWatchView)(this)).Update();
		}

		private void OnNewbieGuideFinished(Evt_NewbieGuideFinished evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (evt.GuideId == 2000141)
					{
						num = 1;
						break;
					}
					return;
				default:
					if (_delayTriggerGuide)
					{
						num = 2;
						break;
					}
					return;
				case 1:
				{
					IInteractionBlockScope pendingGuideBlock = _pendingGuideBlock;
					_delayTriggerGuide = (byte)(0) != 0;
					_pendingGuideBlock = null;
					try
					{
						switch (0)
						{
						}
						Log.LogInfo((string)("[新手引导] 42延迟触发"));
						((NewbieGuideComponent)(((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp())).TryStartWatchSurveyGuide2();
						return;
					}
					finally
					{
						pendingGuideBlock?.Dispose();
					}
				}
				}
			}
		}
	}
}
