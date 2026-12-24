namespace VGame.YIUI.Common
{
	public sealed class Item_ReflectionCardBlueBag : Item_ReflectionCardBlueBagBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass18_0
		{
			public Item_ReflectionCardBlueBag <>4__this;

			public ETCancellationToken animation;

			public ETTask cardListAnimation;

			public Func<ETTask> playCardListAsync;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayUnlockAnimationAsync>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_ReflectionCardBlueBag <>4__this;

			public Func<ETTask> playCardListAsync;

			public int bagID;

			private <>c__DisplayClass18_0 <>8__1;

			private UnityEngine.Animation <legacy>5__2;

			private UnityEngine.AnimationState <state>5__3;

			private WrapMode <wrapMode>5__4;

			private EventDispatcherComponent <dispatcher>5__5;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_ReflectionCardBlueBag item_ReflectionCardBlueBag = <>4__this;
				try
				{
					int num2 = 2;
					ref <PlayUnlockAnimationAsync>d__18 reference5 = default;
					ref <PlayUnlockAnimationAsync>d__18 reference6 = default;
					object obj4 = default;
					ref <PlayUnlockAnimationAsync>d__18 reference3 = default;
					ref <PlayUnlockAnimationAsync>d__18 reference = default;
					object obj = default;
					UIAnimationAdapter uIAnimationAdapter = default;
					ETTask eTTask = default;
					EventDispatcherComponent eventDispatcherComponent = default;
					EventDispatcherComponent eventDispatcherComponent4 = default;
					while (true)
					{
						ref <PlayUnlockAnimationAsync>d__18 reference4;
						object obj3;
						ref <PlayUnlockAnimationAsync>d__18 reference2;
						object obj2;
						switch (num2)
						{
						case 12:
							if (!(UnityEngine.Object)(item_ReflectionCardBlueBag.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								num2 = 13;
								continue;
							}
							goto end_IL_0032;
						case 11:
							if (item_ReflectionCardBlueBag._unlockAnimation == null)
							{
								num2 = 12;
								continue;
							}
							goto end_IL_0032;
						case 3:
							reference4 = ref reference5;
							obj3 = null;
							goto IL_0291;
						case 7:
							<>8__1 = new <>c__DisplayClass18_0();
							<>8__1.<>4__this = <>4__this;
							<>8__1.playCardListAsync = playCardListAsync;
							if (item_ReflectionCardBlueBag._bagID == bagID)
							{
								num2 = 11;
								continue;
							}
							goto end_IL_0032;
						case 6:
							reference6.<legacy>5__2 = (UnityEngine.Animation)obj4;
							if (!(UnityEngine.Object)(<legacy>5__2) != (UnityEngine.Object)(null))
							{
								reference3 = ref this;
								num2 = 8;
							}
							else
							{
								reference3 = ref this;
								num2 = 4;
							}
							continue;
						case 9:
							reference.<state>5__3 = (UnityEngine.AnimationState)obj;
							if ((TrackedReference)(<state>5__3) == (TrackedReference)(null))
							{
								goto end_IL_0032;
							}
							num2 = 10;
							continue;
						default:
							if ((uint)num > (uint)2)
							{
								num2 = 0;
								continue;
							}
							goto IL_02ce;
						case 0:
							if (num != 3)
							{
								num2 = 7;
								continue;
							}
							num2 = 1;
							break;
						case 1:
							uIAnimationAdapter = ((Item_ReflectionCardBlueBagBase)(item_ReflectionCardBlueBag)).u_ComItem_ReflectionCardBlueBagUIAnimationAdapter;
							if (!(UnityEngine.Object)(uIAnimationAdapter) != (UnityEngine.Object)(null))
							{
								reference5 = ref this;
								num2 = 3;
							}
							else
							{
								reference5 = ref this;
								num2 = 5;
							}
							continue;
						case 8:
							reference2 = ref reference3;
							obj2 = null;
							goto IL_02bd;
						case 5:
							reference4 = ref reference5;
							obj3 = ((UnityEngine.Component)(uIAnimationAdapter)).GetComponent<UnityEngine.Animation>();
							goto IL_0291;
						case 10:
							<>8__1.animation = new ETCancellationToken();
							<wrapMode>5__4 = ((UnityEngine.AnimationState)(<state>5__3)).wrapMode;
							<dispatcher>5__5 = YIUIComponent.EventDispatcher;
							<>8__1.cardListAnimation = null;
							item_ReflectionCardBlueBag._unlockAnimation = <>8__1.animation;
							goto IL_02ce;
						case 4:
							reference2 = ref reference3;
							obj2 = ((UnityEngine.Animation)(<legacy>5__2))[(string)("UI_Item_ReflectionCardBlueBag_UnLock")];
							goto IL_02bd;
						case 13:
							{
								if (!((GameObject)(item_ReflectionCardBlueBag.OwnerGameObject)).activeInHierarchy)
								{
									goto end_IL_0032;
								}
								num2 = 1;
								continue;
							}
							IL_02bd:
							obj = obj2;
							reference = ref reference2;
							num2 = 9;
							continue;
							IL_0291:
							obj4 = obj3;
							reference6 = ref reference4;
							num2 = 6;
							continue;
							IL_02ce:
							try
							{
								num2 = num switch
								{
									0 => 17, 
									1 => 10, 
									2 => 5, 
									_ => 22, 
								};
								while (true)
								{
									switch (num2)
									{
									case 23:
										((ETTask)(eTTask)).GetResult();
										break;
									case 21:
										((ETTask)(eTTask)).GetResult();
										goto IL_0511;
									case 19:
										((UnityEngine.AnimationState)(<state>5__3)).wrapMode = (WrapMode)(8);
										eTTask = ((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter)).Play((string)("UI_Item_ReflectionCardBlueBag_UnLock"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 0;
											continue;
										}
										goto IL_04dc;
									case 14:
										num = (<>1__state = 2);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
										return;
									case 16:
										if ((UnityEngine.Object)(<legacy>5__2) != (UnityEngine.Object)(null))
										{
											num2 = 20;
											continue;
										}
										goto IL_04f9;
									case 8:
										if (item_ReflectionCardBlueBag._unlockAnimation == <>8__1.animation)
										{
											num2 = 16;
											continue;
										}
										goto IL_04f9;
									case 9:
										((ETTask)(eTTask)).GetResult();
										((UnityEngine.AnimationState)(<state>5__3)).time = (1913848805);
										((UnityEngine.Animation)(<legacy>5__2)).Sample();
										goto IL_0511;
									default:
									{
										EventDispatcherComponent eventDispatcherComponent2 = <dispatcher>5__5;
										if (eventDispatcherComponent2 == null)
										{
											eventDispatcherComponent = eventDispatcherComponent2;
											num2 = 3;
										}
										else
										{
											eventDispatcherComponent = eventDispatcherComponent2;
											num2 = 1;
										}
										continue;
									}
									case 10:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_08d0;
									case 17:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_04dc;
									case 1:
										((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_UIAnimFrame>)(new Action<Evt_UIAnimFrame>(OnUIAnimFrame)), (((byte)(0))) != 0);
										goto case 3;
									case 2:
										if (((UnityEngine.AnimationState)(<state>5__3)).normalizedTime < 1908845755)
										{
											num2 = 13;
											continue;
										}
										goto IL_04f9;
									case 20:
										if (((UnityEngine.Animation)(<legacy>5__2)).IsPlaying((string)("UI_Item_ReflectionCardBlueBag_UnLock")))
										{
											num2 = 2;
											continue;
										}
										goto IL_04f9;
									case 12:
										num = (<>1__state = 1);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
										return;
									case 15:
										((UIAnimationAdapter)(uIAnimationAdapter)).Stop((string)("UI_Item_ReflectionCardBlueBag_Loop"));
										item_ReflectionCardBlueBag._unlockSiblingIndex = ((Transform)(item_ReflectionCardBlueBag.OwnerRectTransform)).GetSiblingIndex();
										((Transform)(item_ReflectionCardBlueBag.OwnerRectTransform)).SetAsLastSibling();
										((GameObject)(((UnityEngine.Component)(((Item_ReflectionCardBlueBagBase)(item_ReflectionCardBlueBag)).u_ComNode_ReflectionCardRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
										((GameObject)(((UnityEngine.Component)(((Item_ReflectionCardBlueBagBase)(item_ReflectionCardBlueBag)).u_ComCostRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
										((Item_ReflectionCardBlueBagBase)(item_ReflectionCardBlueBag)).ApplyStateShowStatus((Item_ReflectionCardBlueBagBase.EShowStatus)(2));
										if ((UnityEngine.Object)(((Item_ReflectionCardBlueBagBase)(item_ReflectionCardBlueBag)).u_ComBg_BottomRectTransform) != (UnityEngine.Object)(null))
										{
											num2 = 6;
											continue;
										}
										goto IL_0505;
									case 18:
										eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(<>8__1.animation)))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 14;
											continue;
										}
										goto IL_08dc;
									case 3:
										num2 = 15;
										continue;
									case 5:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_08dc;
									case 7:
										if (item_ReflectionCardBlueBag._unlockAnimation == <>8__1.animation)
										{
											num2 = 11;
											continue;
										}
										break;
									case 0:
										num = (<>1__state = 0);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
										return;
									case 11:
										if ((UnityEngine.Object)(<legacy>5__2) != (UnityEngine.Object)(null))
										{
											num2 = 4;
											continue;
										}
										break;
									case 13:
										eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(<>8__1.animation)))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 12;
											continue;
										}
										goto IL_08d0;
									case 4:
										if (((UnityEngine.AnimationState)(<state>5__3)).normalizedTime >= 1908845755)
										{
											num2 = 18;
											continue;
										}
										break;
									case 6:
										{
											item_ReflectionCardBlueBag._unlockShrinkBackgroundWasActive = ((GameObject)(((UnityEngine.Component)(((Item_ReflectionCardBlueBagBase)(item_ReflectionCardBlueBag)).u_ComBg_BottomRectTransform)).gameObject)).activeSelf;
											((GameObject)(((UnityEngine.Component)(((Item_ReflectionCardBlueBagBase)(item_ReflectionCardBlueBag)).u_ComBg_BottomRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
											goto IL_0505;
										}
										IL_0511:
										num2 = 8;
										continue;
										IL_08dc:
										num2 = 23;
										continue;
										IL_04f9:
										num2 = 7;
										continue;
										IL_0505:
										num2 = 19;
										continue;
										IL_08d0:
										num2 = 21;
										continue;
										IL_04dc:
										num2 = 9;
										continue;
									}
									break;
								}
							}
							finally
							{
								num2 = 7;
								while (true)
								{
									switch (num2)
									{
									case 0:
										((Item_ReflectionCardBlueBag)(item_ReflectionCardBlueBag)).FinishUnlockAnimation();
										goto end_IL_0910;
									default:
										if (num < ExprUtility.Multiply((-1691519837), (0)))
										{
											num2 = 6;
											break;
										}
										goto end_IL_0910;
									case 1:
										num2 = 4;
										break;
									case 3:
										((EventDispatcherComponent)(eventDispatcherComponent4)).UnRegisterEvent((Action<Evt_UIAnimFrame>)(new Action<Evt_UIAnimFrame>(OnUIAnimFrame)));
										goto case 1;
									case 5:
										if (item_ReflectionCardBlueBag._unlockAnimation == <>8__1.animation)
										{
											num2 = 0;
											break;
										}
										goto end_IL_0910;
									case 2:
										((UnityEngine.AnimationState)(<state>5__3)).wrapMode = (WrapMode)((int)<wrapMode>5__4);
										goto IL_09ef;
									case 4:
										if ((UnityEngine.Object)(<legacy>5__2) != (UnityEngine.Object)(null))
										{
											num2 = 2;
											break;
										}
										goto IL_09ef;
									case 6:
										{
											EventDispatcherComponent eventDispatcherComponent3 = <dispatcher>5__5;
											if (eventDispatcherComponent3 == null)
											{
												eventDispatcherComponent4 = eventDispatcherComponent3;
												num2 = 1;
											}
											else
											{
												eventDispatcherComponent4 = eventDispatcherComponent3;
												num2 = 3;
											}
											break;
										}
										IL_09ef:
										num2 = 5;
										break;
									}
									continue;
									end_IL_0910:
									break;
								}
							}
							num2 = 0;
							break;
						}
						while (true)
						{
							switch (num2)
							{
							case 2:
								eTTask = ((ETTask)(<>8__1.cardListAnimation)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_0b09;
							case 4:
								((ETTask)(eTTask)).GetResult();
								break;
							default:
								if (<>8__1.cardListAnimation != null)
								{
									num2 = 2;
									continue;
								}
								break;
							case 3:
								num = (<>1__state = 3);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 1:
								{
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0b09;
								}
								IL_0b09:
								num2 = 4;
								continue;
							}
							break;
						}
						break;
						continue;
						end_IL_0032:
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
					<>8__1 = null;
					<legacy>5__2 = null;
					<state>5__3 = null;
					<dispatcher>5__5 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				<legacy>5__2 = null;
				<state>5__3 = null;
				<dispatcher>5__5 = null;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
				void OnUIAnimFrame(Evt_UIAnimFrame evt)
				{
										goto __obf_state_1272_default;
					__obf_state_1272_0:
						((<>c__DisplayClass18_0)(object)this).cardListAnimation = ((<>c__DisplayClass18_0)(object)this).playCardListAsync();
						return;
					__obf_state_1272_2:
						if (((<>c__DisplayClass18_0)(object)this).<>4__this._unlockAnimation != ((<>c__DisplayClass18_0)(object)this).animation)
						{
							return;
						}
						goto __obf_state_1272_3;
					__obf_state_1272_default:
						if (!(evt.EventName == "ReflectionBagUnlockShowCardList"))
						{
							return;
						}
						goto __obf_state_1272_2;
					__obf_state_1272_3:
						if (((<>c__DisplayClass18_0)(object)this).cardListAnimation != null)
						{
							return;
						}
						goto __obf_state_1272_0;


				}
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
		private struct <WaitForUnlockPopupCloseAsync>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Func<bool> isSessionCurrent;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 3 : 12);
					ETTask eTTask = default;
					PanelMgr panelMgr = default;
					int num3 = default;
					while (true)
					{
						int num4;
						switch (num2)
						{
						case 14:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_0186;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_02c3;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0186;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02c3;
						case 8:
							((ETTask)(eTTask)).GetResult();
							goto IL_012d;
						case 10:
						{
							PanelMgr panelMgr2 = YIUIFramework.Singleton<PanelMgr>.Inst;
							if (panelMgr2 == null)
							{
								panelMgr = panelMgr2;
								num2 = 2;
							}
							else
							{
								panelMgr = panelMgr2;
								num2 = 0;
							}
							continue;
						}
						case 0:
							num4 = (((PanelMgr)(panelMgr)).HasOpened((string)("CommonPopupPanel"), (((byte)(1))) != 0) ? 1 : 0);
							break;
						case 2:
							num4 = ExprUtility.Multiply((-1691519837), (0));
							break;
						case 5:
							if (num3 != 0)
							{
								num2 = 4;
								continue;
							}
							goto IL_0143;
						case 9:
							if (isSessionCurrent())
							{
								num2 = 14;
								continue;
							}
							goto end_IL_002c;
						default:
							if (num == (1))
							{
								num2 = 1;
								continue;
							}
							goto IL_012d;
						case 11:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_002c;
						case 6:
							if (isSessionCurrent())
							{
								num2 = 10;
								continue;
							}
							goto IL_0143;
						case 13:
							{
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_0186:
							num2 = 11;
							continue;
							IL_0143:
							num2 = 9;
							continue;
							IL_02c3:
							num2 = 8;
							continue;
							IL_012d:
							num2 = 6;
							continue;
						}
						num3 = num4;
						num2 = 5;
						continue;
						end_IL_002c:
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

		internal const string BagUnlockAffiliatedAnimation = "UI_CardListt_Show";

		private const string ShowCardListFrameEvent = "ReflectionBagUnlockShowCardList";

		private int unlockCost;

		private int _bagID = -1;

		private const string UnlockAnimationName = "UI_Item_ReflectionCardBlueBag_UnLock";

		private const string LoopAnimationName = "UI_Item_ReflectionCardBlueBag_Loop";

		private EShowStatus _showStatus = (EShowStatus)3;

		private ETCancellationToken _unlockAnimation;

		private int _unlockSiblingIndex = -1;

		private bool _unlockShrinkBackgroundWasActive;

		private System.Action _onAddCardClick;

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_ReflectionCardBlueBagBase)(this)).u_ComPanel_AddCardUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickAddCard)));
			((Item_ReflectionCardBlueBagBase)(this)).u_ComPanel_AddCardUIButton.btnAudioId = 9999;
		}

		protected override void OnDestroy()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_ReflectionCardBlueBagBase)(this)).u_ComPanel_AddCardUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickAddCard)));
			_onAddCardClick = null;
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((Item_ReflectionCardBlueBag)(this)).RefreshLoopAnimation();
		}

		protected override void OnDisable()
		{
			int num = 1;
			UIAnimationAdapter uIAnimationAdapter = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 3:
					((UIAnimationAdapter)(uIAnimationAdapter)).Stop((string)("UI_Item_ReflectionCardBlueBag_Loop"));
					goto case 0;
				case 2:
					((Item_ReflectionCardBlueBag)(this)).FinishUnlockAnimation();
					return;
				}
				UIAnimationAdapter uIAnimationAdapter2 = ((Item_ReflectionCardBlueBagBase)(this)).u_ComItem_ReflectionCardBlueBagUIAnimationAdapter;
				if ((object)uIAnimationAdapter2 == null)
				{
					uIAnimationAdapter = uIAnimationAdapter2;
					num = 0;
				}
				else
				{
					uIAnimationAdapter = uIAnimationAdapter2;
					num = 3;
				}
			}
		}

		[AsyncStateMachine(typeof(<WaitForUnlockPopupCloseAsync>d__16))]
		internal unsafe static ETTask WaitForUnlockPopupCloseAsync(Func<bool> isSessionCurrent)
		{
			<WaitForUnlockPopupCloseAsync>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.isSessionCurrent = isSessionCurrent;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SetData(ReflectionBagData bag)
		{
			int num = 3;
			GameObject gameObject3 = default;
			CItemConf cItemConf = default;
			EShowStatus eShowStatus = default;
			int num3 = default;
			CChessBagConf cChessBagConf = default;
			GameObject gameObject = default;
			int num2 = default;
			while (true)
			{
				GameObject gameObject4;
				int num4;
				switch (num)
				{
				case 11:
					gameObject4 = gameObject3;
					num4 = (((bag.IsPrivilegeBag ? 1 : 0) == 0) ? 1 : 0);
					goto IL_02de;
				case 5:
					gameObject4 = gameObject3;
					num4 = 0;
					goto IL_02de;
				case 2:
					((Item_ReflectionCardBlueBag)(this)).FinishUnlockAnimation();
					goto IL_0107;
				case 8:
					((ETTask)(((Image)(((Item_ReflectionCardBlueBagBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((CItemConf)(cItemConf)).ItemIconName), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					goto IL_007d;
				case 6:
				{
					eShowStatus = (EShowStatus)num3;
					GameObject gameObject2 = ((UnityEngine.Component)(((Item_ReflectionCardBlueBagBase)(this)).u_ComCostRectTransform)).gameObject;
					if (eShowStatus == (EShowStatus)2)
					{
						gameObject3 = gameObject2;
						num = 11;
					}
					else
					{
						gameObject3 = gameObject2;
						num = 5;
					}
					break;
				}
				case 7:
					((TMP_Text)(((Item_ReflectionCardBlueBagBase)(this)).u_ComTxt_CostTextMeshProUGUI)).SetText((string)(ZString.Format((string)("x{0} 解锁"), (unlockCost))), (((byte)(1))) != 0);
					goto IL_01fc;
				case 10:
					if (!bag.IsPrivilegeBag)
					{
						return;
					}
					goto IL_01f1;
				case 1:
					_bagID = -1;
					((Item_ReflectionCardBlueBag)(this)).SetPresentationState((Item_ReflectionCardBlueBagBase.EShowStatus)(3));
					return;
				case 12:
					if (bag.State == 0)
					{
						num = 10;
						break;
					}
					goto IL_01f1;
				case 14:
					num3 = ((bag.State != 0) ? 2 : 3);
					num = 6;
					break;
				case 15:
					cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((((CChessBagConf)(cChessBagConf)).BagUnlockItemId));
					if (cItemConf != null)
					{
						num = 8;
						break;
					}
					goto IL_007d;
				case 13:
					_bagID = bag.BagID;
					cChessBagConf = ((TbChessBagConf)(((Tables)(CfgManager.tables)).TbChessBagConf)).GetOrDefault((bag.BagID));
					if (cChessBagConf != null)
					{
						num = 15;
						break;
					}
					goto IL_01fc;
				case 4:
					unlockCost = ((CChessBagConf)(cChessBagConf)).BagUnlockPrice;
					if (!bag.IsPrivilegeBag)
					{
						num = 7;
						break;
					}
					goto IL_01fc;
				case 9:
					if (bag.BagID == _bagID)
					{
						num = 12;
						break;
					}
					goto IL_01f1;
				default:
					if (_unlockAnimation == null)
					{
						goto IL_0107;
					}
					if (bag != null)
					{
						num = 9;
						break;
					}
					goto IL_01f1;
				case 0:
					{
						((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
						((Item_ReflectionCardBlueBag)(this)).SetPresentationState((Item_ReflectionCardBlueBagBase.EShowStatus)((int)eShowStatus));
						return;
					}
					IL_01fc:
					num = 14;
					break;
					IL_02de:
					num2 = num4;
					gameObject = gameObject4;
					num = 0;
					break;
					IL_0107:
					num = ((bag == null) ? 1 : 13);
					break;
					IL_007d:
					num = 4;
					break;
					IL_01f1:
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayUnlockAnimationAsync>d__18))]
		public unsafe ETTask PlayUnlockAnimationAsync(int bagID, Func<ETTask> playCardListAsync)
		{
			<PlayUnlockAnimationAsync>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.bagID = bagID;
			obj.playCardListAsync = playCardListAsync;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		internal static void ResetBagUnlockAffiliatedAnimation(UIAnimationAdapter adapter, UIAlphaController alphaController, float alpha)
		{
			int num;
			if ((object)adapter != null)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0032;
			IL_0032:
			if ((object)alphaController != null)
			{
				num = 0;
				goto IL_0008;
			}
			return;
			IL_0008:
			switch (num)
			{
			case 0:
				((UIAlphaController)(alphaController)).SetAlpha((alpha));
				return;
			}
			((UIAnimationAdapter)(adapter)).StopAll();
			goto IL_0032;
		}

		public void SetAddCard(System.Action onAddCardClick)
		{
			((Item_ReflectionCardBlueBag)(this)).FinishUnlockAnimation();
			_bagID = -1;
			_onAddCardClick = onAddCardClick;
			((Item_ReflectionCardBlueBag)(this)).SetPresentationState((Item_ReflectionCardBlueBagBase.EShowStatus)(0));
		}

		private void SetPresentationState(EShowStatus showStatus)
		{
			_showStatus = showStatus;
			((GameObject)(((UnityEngine.Component)(((Item_ReflectionCardBlueBagBase)(this)).u_ComNode_ReflectionCardRectTransform)).gameObject)).SetActive((((((showStatus == (EShowStatus)3) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
			((Item_ReflectionCardBlueBagBase)(this)).ApplyStateShowStatus((Item_ReflectionCardBlueBagBase.EShowStatus)((int)showStatus));
			((Item_ReflectionCardBlueBag)(this)).RefreshLoopAnimation();
		}

		private void RefreshLoopAnimation()
		{
			UnityEngine.Animation animation = default;
			UIAnimationAdapter uIAnimationAdapter = default;
						goto __obf_state_1273_default;
			__obf_state_1273_3:
				if (!((UnityEngine.Animation)(animation)).IsPlaying((string)("UI_Item_ReflectionCardBlueBag_Loop")))
				{
					goto __obf_state_1273_2;
				}
				return;
			__obf_state_1273_8:
				if (_unlockAnimation == null)
				{
					goto __obf_state_1273_7;
				}
				goto IL_0035;
			__obf_state_1273_7:
				if (!((GameObject)(((UnityEngine.Component)(uIAnimationAdapter)).gameObject)).activeInHierarchy)
				{
					goto IL_0035;
				}
				goto __obf_state_1273_0;
			__obf_state_1273_4:
				if (_showStatus != (EShowStatus)2)
				{
					goto __obf_state_1273_1;
				}
				goto IL_0054;
			__obf_state_1273_2:
				((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter)).Play((string)("UI_Item_ReflectionCardBlueBag_Loop"), (((byte)(0))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
				return;
			__obf_state_1273_1:
				if (_showStatus != EShowStatus.AddCard)
				{
					goto IL_0035;
				}
				goto IL_0054;
			__obf_state_1273_6:
				((UIAnimationAdapter)(uIAnimationAdapter)).Stop((string)("UI_Item_ReflectionCardBlueBag_Loop"));
				return;
			__obf_state_1273_default:
				uIAnimationAdapter = ((Item_ReflectionCardBlueBagBase)(this)).u_ComItem_ReflectionCardBlueBagUIAnimationAdapter;
				if (!(UnityEngine.Object)(uIAnimationAdapter) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1273_4;
				}
				return;
			__obf_state_1273_0:
				{
					animation = ((UnityEngine.Component)(uIAnimationAdapter)).GetComponent<UnityEngine.Animation>();
					if ((UnityEngine.Object)(animation) != (UnityEngine.Object)(null))
					{
						goto __obf_state_1273_3;
					}
					return;
				}
			IL_0035:
				goto __obf_state_1273_6;
			IL_0054:
				goto __obf_state_1273_8;


		}

		private void FinishUnlockAnimation()
		{
			int num = 4;
			ETCancellationToken unlockAnimation = default;
			AnimationClip animationClip = default;
			UIAnimationAdapter uIAnimationAdapter = default;
			object obj = default;
			UnityEngine.Animation animation = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
					unlockAnimation = _unlockAnimation;
					if (unlockAnimation == null)
					{
						return;
					}
					num = 11;
					break;
				case 2:
					((AnimationClip)(animationClip)).SampleAnimation((GameObject)(((UnityEngine.Component)(uIAnimationAdapter)).gameObject), (1913848805));
					goto IL_0279;
				case 11:
					_unlockAnimation = null;
					((ETCancellationToken)(unlockAnimation)).Cancel();
					uIAnimationAdapter = ((Item_ReflectionCardBlueBagBase)(this)).u_ComItem_ReflectionCardBlueBagUIAnimationAdapter;
					if ((UnityEngine.Object)(OwnerGameObject) != (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_0279;
				case 6:
					animationClip = (AnimationClip)obj;
					if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0279;
				case 12:
					((UIAnimationAdapter)(uIAnimationAdapter)).Stop((string)("UI_Item_ReflectionCardBlueBag_UnLock"));
					animation = ((UnityEngine.Component)(uIAnimationAdapter)).GetComponent<UnityEngine.Animation>();
					if ((UnityEngine.Object)(animation) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					obj2 = null;
					goto IL_0294;
				case 8:
					((GameObject)(((UnityEngine.Component)(((Item_ReflectionCardBlueBagBase)(this)).u_ComCostRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_ReflectionCardBlueBagBase)(this)).u_ComNode_ReflectionCardRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((Item_ReflectionCardBlueBagBase)(this)).ApplyStateShowStatus((Item_ReflectionCardBlueBagBase.EShowStatus)(3));
					if ((UnityEngine.Object)(((Item_ReflectionCardBlueBagBase)(this)).u_ComBg_BottomRectTransform) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_0229;
				case 7:
					obj2 = ((UnityEngine.Animation)(animation)).GetClip((string)("UI_Item_ReflectionCardBlueBag_UnLock"));
					goto IL_0294;
				case 5:
					((Transform)(OwnerRectTransform)).SetSiblingIndex((_unlockSiblingIndex));
					goto IL_0080;
				case 9:
					((GameObject)(((UnityEngine.Component)(((Item_ReflectionCardBlueBagBase)(this)).u_ComBg_BottomRectTransform)).gameObject)).SetActive(((_unlockShrinkBackgroundWasActive ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0229;
				case 1:
					if ((UnityEngine.Object)(OwnerRectTransform) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0080;
				case 10:
					if ((UnityEngine.Object)(uIAnimationAdapter) != (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_0279;
				case 0:
					if (_unlockSiblingIndex >= 0)
					{
						num = 1;
						break;
					}
					goto IL_0080;
				case 3:
					{
						_unlockSiblingIndex = -1;
						return;
					}
					IL_0279:
					num = 0;
					break;
					IL_0080:
					num = 3;
					break;
					IL_0229:
					num = 12;
					break;
					IL_0294:
					obj = obj2;
					num = 6;
					break;
				}
			}
		}

		private void OnClickAddCard()
		{
			int num = 1;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					action();
					return;
				}
				System.Action onAddCardClick = _onAddCardClick;
				if (onAddCardClick == null)
				{
					action = onAddCardClick;
					num = 0;
				}
				else
				{
					action = onAddCardClick;
					num = 2;
				}
			}
		}
	}
}
