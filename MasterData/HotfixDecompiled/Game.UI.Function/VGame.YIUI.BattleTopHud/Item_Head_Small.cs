namespace VGame.YIUI.BattleTopHud
{
	public sealed class Item_Head_Small : Item_Head_SmallBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <HideGuardWidget>d__42 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_Head_Small <>4__this;

			public ETCancellationToken token;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_Head_Small item_Head_Small = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							((Animator)(((Item_Head_SmallBase)(item_Head_Small)).u_ComItem_Head_SmallAnimator)).Play((GuardWidgetHideHash), (0), (1913848805));
							eTTask = ((ETTask)(((Animator)(((Item_Head_SmallBase)(item_Head_Small)).u_ComItem_Head_SmallAnimator)).PlayAndWaitAnimationEnd((GuardWidgetHideHash), (1913848805), (1908845755), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00da;
						case 5:
							((ETTask)(eTTask)).GetResult();
							if (((ETCancellationToken)(token)).IsCancel())
							{
								break;
							}
							num2 = 4;
							continue;
						default:
							if (!((GameObject)(((UnityEngine.Component)(((Item_Head_SmallBase)(item_Head_Small)).u_ComGuard_WidgetRectTransform)).gameObject)).activeSelf)
							{
								break;
							}
							num2 = 1;
							continue;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00da;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							{
								((GameObject)(((UnityEngine.Component)(((Item_Head_SmallBase)(item_Head_Small)).u_ComGuard_WidgetRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
								break;
							}
							IL_00da:
							num2 = 5;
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
		private struct <RefreshGuard>d__39 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public Evt_UnitGuardChange argv;

			public Item_Head_Small <>4__this;

			private ETCancellationToken <token>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_Head_Small item_Head_Small = <>4__this;
				try
				{
					int num2 = num switch
					{
						2 => 10, 
						1 => 21, 
						3 => 23, 
						0 => 11, 
						_ => 15, 
					};
					BattleWorldSnapshot battleWorldSnapshot2 = default;
					int num8 = default;
					int num4 = default;
					int num6 = default;
					int num9 = default;
					int num7 = default;
					ETTask awaiter = default;
					while (true)
					{
						int num3;
						switch (num2)
						{
						case 7:
						{
							BattleWorldUnit battleWorldUnit = ((BattleWorldSnapshot)(battleWorldSnapshot2)).UnitAt((num8));
							num4 = ((FP*)((nint)(&battleWorldUnit.Guard)))->AsInt();
							num6 = ((FP*)((nint)(&battleWorldUnit.GuardMax)))->AsInt();
							num9 = ((BattleWorldSnapshot)(battleWorldSnapshot2)).TeamIndexOf((item_Head_Small.teamID));
							num2 = ((num9 >= ExprUtility.Multiply((-1691519837), (0))) ? 9 : 25);
							continue;
						}
						case 1:
							num2 = ((num7 != 0) ? 12 : 4);
							continue;
						case 10:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0490;
						case 3:
							num8 = ((BattleWorldSnapshot)(battleWorldSnapshot2)).UnitIndexOf((argv.UnitId));
							if (num8 < ExprUtility.Multiply((-1691519837), (0)))
							{
								break;
							}
							num2 = 7;
							continue;
						default:
							if (argv.Guard_Max == argv.Guard)
							{
								break;
							}
							num2 = 24;
							continue;
						case 0:
							num = (<>1__state = 2);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 5:
							((ETTask)(awaiter)).GetResult();
							break;
						case 23:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0484;
						case 9:
							num3 = (((BattleWorldSnapshot)(battleWorldSnapshot2)).TeamAt((num9)).InInit ? 1 : 0);
							goto IL_065a;
						case 4:
							num2 = ((num6 > 0) ? 14 : 17);
							continue;
						case 24:
							if (argv.OldGuard != argv.Guard)
							{
								num2 = 19;
								continue;
							}
							break;
						case 18:
							num = (<>1__state = 3);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 12:
							item_Head_Small.curGuard = num4;
							awaiter = ((ETTask)(((Item_Head_Small)(item_Head_Small)).HideGuardWidget((ETCancellationToken)(((Item_Head_Small)(item_Head_Small)).ResetGuardHideToken())))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 20;
								continue;
							}
							goto IL_04b7;
						case 2:
							awaiter = ((ETTask)(((Item_Head_Small)(item_Head_Small)).HideGuardWidget((ETCancellationToken)(<token>5__2)))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 18;
								continue;
							}
							goto IL_0484;
						case 14:
						{
							float num5 = Mathf.Clamp01(((float)num4 / (float)num6));
							((Item_Head_Small)(item_Head_Small)).ShowGuardWidget();
							((Image)(((Item_Head_SmallBase)(item_Head_Small)).u_ComImg_GuardImage)).fillAmount = (num5);
							item_Head_Small.curGuard = num4;
							<token>5__2 = ((Item_Head_Small)(item_Head_Small)).ResetGuardHideToken();
							awaiter = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((item_Head_Small.hideTime), (ETCancellationToken)(<token>5__2), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0490;
						}
						case 20:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 17:
							item_Head_Small.curGuard = num4;
							awaiter = ((ETTask)(((Item_Head_Small)(item_Head_Small)).HideGuardWidget((ETCancellationToken)(((Item_Head_Small)(item_Head_Small)).ResetGuardHideToken())))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 22;
								continue;
							}
							goto IL_025c;
						case 22:
							num = (<>1__state = 1);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 8:
							((ETTask)(awaiter)).GetResult();
							break;
						case 21:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_025c;
						case 19:
						{
							Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
							TraceRt.ViewEnter((39064050));
							BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
							TraceRt.ViewExit();
							battleWorldSnapshot2 = battleWorldSnapshot;
							if (battleWorldSnapshot2 != null)
							{
								num2 = 6;
								continue;
							}
							break;
						}
						case 11:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_04b7;
						case 6:
							if (argv.UnitId != 0)
							{
								num2 = 3;
								continue;
							}
							break;
						case 25:
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_065a;
						case 13:
							((ETTask)(awaiter)).GetResult();
							if (((ETCancellationToken)(<token>5__2)).IsCancel())
							{
								break;
							}
							num2 = 2;
							continue;
						case 16:
							{
								((ETTask)(awaiter)).GetResult();
								break;
							}
							IL_0484:
							num2 = 16;
							continue;
							IL_025c:
							num2 = 8;
							continue;
							IL_04b7:
							num2 = 5;
							continue;
							IL_0490:
							num2 = 13;
							continue;
							IL_065a:
							num7 = num3;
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
					Exception exception = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<token>5__2 = null;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<token>5__2 = null;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private bool _bEmpty = (byte)(1) != 0;

		private int curLogicId;

		private int teamID;

		private TeamColor _teamColor;

		private int curGuard;

		private long _jumpTextUnitId;

		private ETCancellationToken _guardHideToken;

		private bool _forbidOnStage;

		private EBuffUIViewType _forbidUIViewType;

		private static readonly Dictionary<long, EBuffUIViewType> ForbidViewByUnit = new Dictionary<long, EBuffUIViewType>();

		private static readonly int HintHash = Animator.StringToHash((string)("Small"));

		private static readonly int BlueReleaseHash = Animator.StringToHash((string)("Blue_Release"));

		private static readonly int RedReleaseHash = Animator.StringToHash((string)("Red_Release"));

		private static readonly int BlueGuardWidgetShowHash = Animator.StringToHash((string)("Blue_Guard_Widget_Show"));

		private static readonly int RedGuardWidgetShowHash = Animator.StringToHash((string)("Red_Guard_Widget_Show"));

		private static readonly int GuardWidgetHideHash = Animator.StringToHash((string)("Guard_Widget_Hide"));

		private static readonly int NumberHintHash = Animator.StringToHash((string)("UI_Item_Number_Hint"));

		private const int DefaultValueMax = 100;

		private bool lastManaFull;

		private int lastManaMax = 100;

		private int hideTime = 2000;

		public bool ForbidOnStage => _forbidOnStage;

		public EBuffUIViewType ForbidUIViewType => _forbidUIViewType;

		protected override void Initialize()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UnitGuardChange>)(new Action<Evt_UnitGuardChange>(OnUnitGuardChange)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_TokenNumChange>)(new Action<Evt_TokenNumChange>(OnTokenNumChange)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_ManaChange>)(new Action<Evt_ManaChange>(OnManaChange)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UnitForceBackStageChange>)(new Action<Evt_UnitForceBackStageChange>(OnUnitForceBackStageChange)), (((byte)(0))) != 0);
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((GameObject)(((UnityEngine.Component)(((Item_Head_SmallBase)(this)).u_ComGuard_WidgetRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((Item_Head_Small)(this)).SetSealActive(((_forbidOnStage ? ((byte)1) : ((byte)0))) != 0);
		}

		protected override void OnDisable()
		{
			((GameObject)(((UnityEngine.Component)(((Item_Head_SmallBase)(this)).u_ComGuard_WidgetRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
		}

		protected override void OnDestroy()
		{
			int num = 13;
			ETCancellationToken eTCancellationToken = default;
			EventDispatcherComponent eventDispatcherComponent6 = default;
			EventDispatcherComponent eventDispatcherComponent3 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			EventDispatcherComponent eventDispatcherComponent4 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num = 5;
					break;
				default:
				{
					ETCancellationToken guardHideToken = _guardHideToken;
					if (guardHideToken == null)
					{
						eTCancellationToken = guardHideToken;
						num = 9;
					}
					else
					{
						eTCancellationToken = guardHideToken;
						num = 11;
					}
					break;
				}
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent6)).UnRegisterEvent((Action<Evt_TokenNumChange>)(new Action<Evt_TokenNumChange>(OnTokenNumChange)));
					goto case 14;
				case 8:
					((EventDispatcherComponent)(eventDispatcherComponent3)).UnRegisterEvent((Action<Evt_UnitGuardChange>)(new Action<Evt_UnitGuardChange>(OnUnitGuardChange)));
					goto case 0;
				case 12:
					return;
				case 0:
					num = 1;
					break;
				case 9:
					num = 4;
					break;
				case 5:
				{
					EventDispatcherComponent eventDispatcherComponent8 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent8 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent8;
						num = 12;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent8;
						num = 10;
					}
					break;
				}
				case 14:
					num = 6;
					break;
				case 6:
				{
					EventDispatcherComponent eventDispatcherComponent7 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent7 == null)
					{
						eventDispatcherComponent4 = eventDispatcherComponent7;
						num = 7;
					}
					else
					{
						eventDispatcherComponent4 = eventDispatcherComponent7;
						num = 3;
					}
					break;
				}
				case 1:
				{
					EventDispatcherComponent eventDispatcherComponent5 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent5 == null)
					{
						eventDispatcherComponent6 = eventDispatcherComponent5;
						num = 14;
					}
					else
					{
						eventDispatcherComponent6 = eventDispatcherComponent5;
						num = 2;
					}
					break;
				}
				case 3:
					((EventDispatcherComponent)(eventDispatcherComponent4)).UnRegisterEvent((Action<Evt_ManaChange>)(new Action<Evt_ManaChange>(OnManaChange)));
					goto case 7;
				case 4:
				{
					_guardHideToken = null;
					((Item_Head_Small)(this)).UnbindJumpTextMount((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent3 = eventDispatcherComponent2;
						num = 0;
					}
					else
					{
						eventDispatcherComponent3 = eventDispatcherComponent2;
						num = 8;
					}
					break;
				}
				case 11:
					((ETCancellationToken)(eTCancellationToken)).Cancel();
					goto case 9;
				case 10:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_UnitForceBackStageChange>)(new Action<Evt_UnitForceBackStageChange>(OnUnitForceBackStageChange)));
					return;
				}
			}
		}

		public void SetIsEmpty(bool bEmpty)
		{
						goto __obf_state_939_default;
			__obf_state_939_1:
				((Item_Head_Small)(this)).SetForbidOnStage((((byte)(0))) != 0, (EBuffUIViewType)(0));
				return;
			__obf_state_939_0:
				((GameObject)(((UnityEngine.Component)(((Item_Head_SmallBase)(this)).u_ComTxt_PrgTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
				if (_bEmpty)
				{
					goto __obf_state_939_1;
				}
				return;
			__obf_state_939_default:
				_bEmpty = bEmpty;
				((UIStateBinder)(((Item_Head_SmallBase)(this)).u_ComItem_Head_SmallUIStateBinder_1)).ApplyState(((bEmpty ? ((byte)1) : ((byte)0))) != 0);
				if (_bEmpty)
				{
					goto __obf_state_939_2;
				}
				goto IL_0044;
			__obf_state_939_2:
				{
					((UIStateBinder)(((Item_Head_SmallBase)(this)).u_ComItem_Head_SmallUIStateBinder_2)).ApplyState((2));
					((Item_Head_Small)(this)).UnbindJumpTextMount((((byte)(1))) != 0);
					goto IL_0044;
				}
			IL_0044:
				goto __obf_state_939_0;


		}

		public void SetData(BattleWorldSnapshot snapshot, int teamId, int logicId, TeamColor teamColor)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					teamID = teamId;
					_teamColor = teamColor;
					if (_bEmpty || snapshot == null || logicId == 0)
					{
						return;
					}
					break;
				case 0:
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_SetUnitHeadPos
					{
						characterId = logicId,
						Pos = ((Transform)(OwnerRectTransform)).position
					}));
					((UIStateBinder)(((Item_Head_SmallBase)(this)).u_ComItem_Head_SmallUIStateBinder_2)).ApplyState(((int)_teamColor));
					((Item_Head_Small)(this)).FreshAllData((BattleWorldSnapshot)(snapshot), (logicId));
					((Item_Head_Small)(this)).BindJumpTextMount((logicId));
					return;
				}
				num = 0;
			}
		}

		private void BindJumpTextMount(int logicId)
		{
			int num;
			if (logicId != 0)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_00ae;
			IL_00ae:
			num = 2;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!(UnityEngine.Object)(((Item_Head_SmallBase)(this)).u_ComNode_JumpTextRectTransform))
					{
						return;
					}
					num = 3;
					continue;
				case 2:
					((Item_Head_Small)(this)).UnbindJumpTextMount((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if (logicId != 0)
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					HeadJumpTextMount.Set((logicId), (RectTransform)(((Item_Head_SmallBase)(this)).u_ComNode_JumpTextRectTransform));
					return;
				case 3:
					_jumpTextUnitId = logicId;
					HeadJumpTextMount.Set((logicId), (RectTransform)(((Item_Head_SmallBase)(this)).u_ComNode_JumpTextRectTransform));
					return;
				}
				if (logicId != _jumpTextUnitId)
				{
					break;
				}
				num = 1;
			}
			goto IL_00ae;
		}

		private void UnbindJumpTextMount(bool detachChildren)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_jumpTextUnitId == 0L && !detachChildren)
					{
						return;
					}
					break;
				case 1:
					HeadJumpTextMount.Remove((_jumpTextUnitId), (RectTransform)(((Item_Head_SmallBase)(this)).u_ComNode_JumpTextRectTransform), ((detachChildren ? ((byte)1) : ((byte)0))) != 0);
					_jumpTextUnitId = ExprUtility.Multiply((-1691519837), (0));
					return;
				}
				num = 1;
			}
		}

		public void SetForbidOnStage(bool forbidOnStage, EBuffUIViewType uiViewType)
		{
			int num = 3;
			Item_Head_Small item_Head_Small3 = default;
			Item_Head_Small item_Head_Small = default;
			int forbidUIViewType = default;
			while (true)
			{
				Item_Head_Small item_Head_Small2;
				int num2;
				switch (num)
				{
				case 0:
					item_Head_Small2 = item_Head_Small3;
					num2 = (int)uiViewType;
					goto IL_0060;
				case 1:
					item_Head_Small2 = item_Head_Small3;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0060;
				case 2:
					{
						item_Head_Small._forbidUIViewType = (EBuffUIViewType)forbidUIViewType;
						((Item_Head_Small)(this)).SetSealActive(((forbidOnStage ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0060:
					forbidUIViewType = num2;
					item_Head_Small = item_Head_Small2;
					num = 2;
					continue;
				}
				_forbidOnStage = forbidOnStage;
				if (!forbidOnStage)
				{
					item_Head_Small3 = this;
					num = 1;
				}
				else
				{
					item_Head_Small3 = this;
					num = 0;
				}
			}
		}

		private void SetSealActive(bool active)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Item_Head_SmallBase)(this)).u_ComNode_SealRectTransform) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((GameObject)(((UnityEngine.Component)(((Item_Head_SmallBase)(this)).u_ComNode_SealRectTransform)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		public void OnUnitForceBackStageChange(Evt_UnitForceBackStageChange argv)
		{
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 0:
					ForbidViewByUnit.Remove(argv.UnitId);
					goto IL_00b0;
				default:
					if (argv.UnitId == 0)
					{
						return;
					}
					num = 5;
					break;
				case 1:
					if (_bEmpty)
					{
						return;
					}
					num = 4;
					break;
				case 2:
					ForbidViewByUnit[argv.UnitId] = argv.UIViewType;
					goto IL_00b0;
				case 5:
					num = ((argv.NewValue > 0) ? 2 : 0);
					break;
				case 4:
					if (curLogicId != argv.UnitId)
					{
						return;
					}
					num = 3;
					break;
				case 3:
					{
						((Item_Head_Small)(this)).SetForbidOnStage((((argv.NewValue > ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0, (EBuffUIViewType)((int)argv.UIViewType));
						return;
					}
					IL_00b0:
					num = 1;
					break;
				}
			}
		}

		private unsafe void SyncForbidOnStage(BattleWorldSnapshot snapshot, int logicId)
		{
			int num = ((snapshot != null && logicId != 0) ? 2 : 5);
			int num4 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 0:
					num3 = 0;
					goto IL_013b;
				case 4:
					num = ((num4 == 0) ? 6 : 3);
					break;
				case 2:
					num2 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((logicId));
					num = ((num2 >= 0) ? 1 : 0);
					break;
				default:
					((Item_Head_Small)(this)).SetForbidOnStage((((byte)(0))) != 0, (EBuffUIViewType)(ExprUtility.Multiply((-1691519837), (0))));
					return;
				case 1:
				{
					FP forceBackStage = ((BattleWorldSnapshot)(snapshot)).UnitAt((num2)).ForceBackStage;
					num3 = ((((FP*)((nint)(&forceBackStage)))->AsInt() > 0) ? 1 : 0);
					goto IL_013b;
				}
				case 6:
					ForbidViewByUnit.Remove(logicId);
					((Item_Head_Small)(this)).SetForbidOnStage((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EBuffUIViewType)(0));
					return;
				case 3:
					{
						ForbidViewByUnit.TryGetValue(logicId, out var value);
						((Item_Head_Small)(this)).SetForbidOnStage((((byte)(1))) != 0, (EBuffUIViewType)((int)value));
						return;
					}
					IL_013b:
					num4 = num3;
					num = 4;
					break;
				}
			}
		}

		public void OnUnitGuardChange(Evt_UnitGuardChange argv)
		{
						goto __obf_state_940_default;
			__obf_state_940_1:
				if (curLogicId != 0)
				{
					goto __obf_state_940_3;
				}
				return;
			__obf_state_940_default:
				if (_bEmpty)
				{
					return;
				}
				goto __obf_state_940_1;
			__obf_state_940_0:
				((Item_Head_Small)(this)).RefreshGuard((argv));
				return;
			__obf_state_940_3:
				if (curLogicId == argv.UnitId)
				{
					goto __obf_state_940_0;
				}
				return;


		}

		[AsyncStateMachine(typeof(<RefreshGuard>d__39))]
		public void RefreshGuard(Evt_UnitGuardChange argv)
		{
			<RefreshGuard>d__39 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.argv = argv;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		private ETCancellationToken ResetGuardHideToken()
		{
			int num = 2;
			ETCancellationToken eTCancellationToken = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((ETCancellationToken)(eTCancellationToken)).Cancel();
					goto case 1;
				case 1:
					num = 3;
					continue;
				case 3:
					_guardHideToken = new ETCancellationToken();
					return _guardHideToken;
				}
				ETCancellationToken guardHideToken = _guardHideToken;
				if (guardHideToken == null)
				{
					eTCancellationToken = guardHideToken;
					num = 1;
				}
				else
				{
					eTCancellationToken = guardHideToken;
					num = 0;
				}
			}
		}

		private unsafe void ShowGuardWidget()
		{
			int num = 3;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num3 = ((_teamColor != TeamColor.Blue) ? RedGuardWidgetShowHash : BlueGuardWidgetShowHash);
					num = 0;
					continue;
				case 2:
				{
					AnimatorStateInfo animatorStateInfo = ((Animator)(((Item_Head_SmallBase)(this)).u_ComItem_Head_SmallAnimator)).GetCurrentAnimatorStateInfo((0));
					if (((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->shortNameHash == GuardWidgetHideHash)
					{
						num = 1;
						continue;
					}
					return;
				}
				case 0:
				{
					int num2 = num3;
					((Animator)(((Item_Head_SmallBase)(this)).u_ComItem_Head_SmallAnimator)).Play((num2), (0), (1913848805));
					return;
				}
				}
				GameObject gameObject = ((UnityEngine.Component)(((Item_Head_SmallBase)(this)).u_ComGuard_WidgetRectTransform)).gameObject;
				bool flag = ((GameObject)(gameObject)).activeSelf;
				((GameObject)(gameObject)).SetActive((((byte)(1))) != 0);
				if (!flag)
				{
					return;
				}
				num = 2;
			}
		}

		[AsyncStateMachine(typeof(<HideGuardWidget>d__42))]
		private unsafe ETTask HideGuardWidget(ETCancellationToken token)
		{
			<HideGuardWidget>d__42 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.token = token;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void OnTeamMemberStateChange(Evt_TeamMemberStateChange argv)
		{
		}

		public unsafe void FreshAllData(BattleWorldSnapshot snapshot, int logicId)
		{
			if (snapshot == null || logicId == 0)
			{
				return;
			}
			int num = 8;
			int num5 = default;
			int num2 = default;
			CCharacterStyle cCharacterStyle = default;
			BattleWorldUnit battleWorldUnit = default;
			int num6 = default;
			int style = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				int num7;
				switch (num)
				{
				default:
					num5 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((logicId));
					if (num5 < 0)
					{
						return;
					}
					num = 10;
					break;
				case 1:
					if (num2 >= ((CCharacterStyle)(cCharacterStyle)).StyleToken.Count)
					{
						goto IL_004c;
					}
					num = 6;
					break;
				case 9:
					curLogicId = logicId;
					lastManaMax = 100;
					((ETTask)(((Image)(((Item_Head_SmallBase)(this)).u_ComImg_HeadImage)).SetCharacterIconByID((battleWorldUnit.ConfigId), (((byte)(0))) != 0, (((byte)(1))) != 0, (ECharacterIconSize)(0)))).Coroutine();
					((ETTask)(((Image)(((Item_Head_SmallBase)(this)).u_ComImg_Head_GreyImage)).SetCharacterIconByID((battleWorldUnit.ConfigId), (((byte)(0))) != 0, (((byte)(1))) != 0, (ECharacterIconSize)(0)))).Coroutine();
					goto IL_0138;
				case 3:
					num7 = ((BattleWorldSnapshot)(snapshot)).TeamAt((num6)).NumericStart;
					goto IL_0341;
				case 4:
					cCharacterStyle = ((TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).Get((battleWorldUnit.ConfigId), (style));
					if (cCharacterStyle == null)
					{
						return;
					}
					num = 5;
					break;
				case 7:
					((Item_Head_Small)(this)).SyncForbidOnStage((BattleWorldSnapshot)(snapshot), (logicId));
					BattleTopHudHelper.GetAttackTokenState((EAttackResult)((int)BattleTopHudHelper.HighestAttack(in *(BattleWorldUnit*)((UIntPtr)(&battleWorldUnit)))));
					num6 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((teamID));
					if (num6 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						break;
					}
					num7 = -1;
					goto IL_0341;
				case 10:
					battleWorldUnit = ((BattleWorldSnapshot)(snapshot)).UnitAt((num5));
					if (logicId != curLogicId)
					{
						num = 9;
						break;
					}
					goto IL_0138;
				case 2:
					num3 = num4;
					style = battleWorldUnit.Style;
					if (style != -1)
					{
						num = 4;
						break;
					}
					goto IL_004c;
				case 6:
				{
					CToken cToken = ((ETokenType)((int)((CCharacterStyle)(cCharacterStyle)).StyleToken[num2])).GetTokenCfg((ExprUtility.Multiply((-1691519837), (0))));
					FP fP = ((BattleWorldSnapshot)(snapshot)).Numeric((battleWorldUnit.NumericStart), (cfg.numeric.ENumericId)((int)((CToken)(cToken)).HoldNum));
					((FP*)((nint)(&fP)))->AsInt();
					fP = ((BattleWorldSnapshot)(snapshot)).Numeric((num3), (cfg.numeric.ENumericId)((int)((CToken)(cToken)).HoldNum));
					((FP*)((nint)(&fP)))->AsInt();
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0144;
				}
				case 5:
					num2 = 0;
					goto IL_0144;
				case 0:
					{
						((Item_Head_Small)(this)).OnManaChange((new Evt_ManaChange
						{
							EntityId = logicId,
							value_Max = battleWorldUnit.ManaMax,
							OldValue = battleWorldUnit.Mana,
							value = battleWorldUnit.Mana,
							ImmediatelyChange = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
						}));
						return;
					}
					IL_0144:
					num = 1;
					break;
					IL_0138:
					num = 7;
					break;
					IL_004c:
					num = 0;
					break;
					IL_0341:
					num4 = num7;
					num = 2;
					break;
				}
			}
		}

		public void OnTokenNumChange(Evt_TokenNumChange argv)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (curLogicId != 0)
					{
						break;
					}
					return;
				case 0:
					_ = curLogicId;
					_ = argv.OwnerId;
					return;
				}
				num = 0;
			}
		}

		private static string BuildManaText(int curPercent, int max)
		{
			int num2 = default;
			string text2 = default;
			string text = default;
						goto __obf_state_941_default;
			__obf_state_941_1:
				if (num2 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_941_0;
				}
				goto IL_0029;
			__obf_state_941_3:
				return ZString.Concat((string)(text2), (string)("%"));
			__obf_state_941_default:
				{
					int num3 = ExprUtility.Multiply((max), (100)) / (100);
					text2 = curPercent.ToString();
					text = num3.ToString();
					num2 = text.Length - text2.Length;
					if (max > 100)
					{
						goto __obf_state_941_1;
					}
					goto IL_0029;
				}
			__obf_state_941_0:
				{
					return ZString.Concat((string)("<alpha=#4D>"), (string)(text.Substring(0, num2)), (string)("<alpha=#FF>"), (string)(text2), (string)("%"));
				}
			IL_0029:
				goto __obf_state_941_3;


		}

		public unsafe void OnManaChange(Evt_ManaChange argv)
		{
			int num = 15;
			int num5 = default;
			int num9 = default;
			bool flag = default;
			int num20 = default;
			int num8 = default;
			bool flag2 = default;
			int num14 = default;
			int num15 = default;
			int num23 = default;
			int num3 = default;
			int num18 = default;
			int num11 = default;
			FP fP2 = default;
			int num30 = default;
			int num31 = default;
			int num25 = default;
			int num24 = default;
			while (true)
			{
				int num4;
				int num6;
				int num19;
				int num16;
				int num27;
				int num28;
				int num2;
				int num17;
				FP fP3;
				switch (num)
				{
				case 6:
					num4 = num5;
					num6 = RedReleaseHash;
					goto IL_050c;
				case 11:
					num19 = num9;
					if (flag)
					{
						num20 = num19;
						num = 20;
						break;
					}
					goto IL_051c;
				case 7:
					num16 = num8;
					lastManaFull = flag2;
					goto IL_0538;
				case 17:
					num27 = num14;
					num28 = ((argv.value) >= (argv.value_Max) ? 1 : 0);
					goto IL_049a;
				case 25:
					if (num15 != 0)
					{
						num = 10;
						break;
					}
					return;
				case 3:
				{
					int num22 = num23;
					lastManaMax = num3;
					if (!(argv.value_Max) == (FP.Zero))
					{
						num18 = num22;
						num = 5;
					}
					else
					{
						num18 = num22;
						num = 9;
					}
					break;
				}
				case 19:
					num16 = num20;
					lastManaFull = flag2;
					goto IL_0538;
				case 24:
				{
					int num10 = num11;
					FP fP = fP2;
					float num12 = ((FP*)((nint)(&fP)))->AsFloat();
					((Image)(((Item_Head_SmallBase)(this)).u_ComImg_HeadImage)).fillAmount = (Mathf.Lerp((1850035114), (1002192880), (num12)));
					int num13 = Mathf.RoundToInt((ExprUtility.Multiply((((FP*)((nint)(&argv.value)))->AsFloat()), (-1148162845)) / -1148162845));
					((GameObject)(((UnityEngine.Component)(((Item_Head_SmallBase)(this)).u_ComTxt_PrgTextMeshProUGUI)).gameObject)).SetActive((((byte)(1))) != 0);
					((TMP_Text)(((Item_Head_SmallBase)(this)).u_ComTxt_PrgTextMeshProUGUI)).SetText((string)(Item_Head_Small.BuildManaText((num13), (num3))), (((byte)(1))) != 0);
					if ((argv.value_Max) != (FP.Zero))
					{
						num14 = num10;
						num = 17;
					}
					else
					{
						num14 = num10;
						num = 23;
					}
					break;
				}
				case 10:
					((Animator)(((Item_Head_SmallBase)(this)).u_ComItem_Head_SmallAnimator)).Play((NumberHintHash), (ExprUtility.Multiply((-1691519837), (0))), (1913848805));
					return;
				case 23:
					num27 = num14;
					num28 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_049a;
				case 21:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0444;
				case 4:
				{
					int num29 = num30;
					flag2 = (byte)num31 != 0;
					((GameObject)(((UnityEngine.Component)(((Item_Head_SmallBase)(this)).u_ComImg_FrameRectTransform)).gameObject)).SetActive(((flag2 ? ((byte)1) : ((byte)0))) != 0);
					if (!argv.ImmediatelyChange)
					{
						num8 = num29;
						num = 12;
					}
					else
					{
						num8 = num29;
						num = 7;
					}
					break;
				}
				case 0:
					if (curLogicId == argv.EntityId)
					{
						num = 14;
						break;
					}
					return;
				default:
					if (!_bEmpty)
					{
						num = 18;
						break;
					}
					return;
				case 9:
					num17 = num18;
					fP3 = FP.Zero;
					goto IL_046e;
				case 1:
					if (num3 != lastManaMax)
					{
						num = 2;
						break;
					}
					goto IL_0090;
				case 16:
				{
					num19 = num25;
					int num26 = num24;
					((Animator)(((Item_Head_SmallBase)(this)).u_ComItem_Head_SmallAnimator)).Play((num26), (0), (1913848805));
					goto IL_051c;
				}
				case 18:
					if (curLogicId != 0)
					{
						num = 0;
						break;
					}
					return;
				case 22:
					num19 = num9;
					((Animator)(((Item_Head_SmallBase)(this)).u_ComItem_Head_SmallAnimator)).Play((HintHash), (0), (1913848805));
					goto IL_051c;
				case 8:
				{
					int num21 = num20;
					if (_teamColor != TeamColor.Blue)
					{
						num5 = num21;
						num = 6;
					}
					else
					{
						num5 = num21;
						num = 13;
					}
					break;
				}
				case 20:
					num19 = num20;
					if (!flag2)
					{
						num20 = num19;
						num = 8;
						break;
					}
					goto IL_051c;
				case 14:
					num3 = ((FP*)((nint)(&argv.value_Max)))->AsInt();
					if (!argv.ImmediatelyChange)
					{
						num = 1;
						break;
					}
					goto IL_0090;
				case 5:
					num17 = num18;
					fP3 = (argv.value) / (argv.value_Max);
					goto IL_046e;
				case 12:
				{
					int num7 = num8;
					flag = lastManaFull;
					if (ExprUtility.And((((flag ? 1 : 0) == 0) ? 1 : 0), (flag2 ? 1 : 0)) != 0)
					{
						num9 = num7;
						num = 22;
					}
					else
					{
						num9 = num7;
						num = 11;
					}
					break;
				}
				case 13:
					num4 = num5;
					num6 = BlueReleaseHash;
					goto IL_050c;
				case 2:
					{
						num2 = ((num3 > 100) ? 1 : 0);
						goto IL_0444;
					}
					IL_0538:
					num15 = num16;
					num = 25;
					break;
					IL_050c:
					num24 = num6;
					num25 = num4;
					num = 16;
					break;
					IL_051c:
					num20 = num19;
					num = 19;
					break;
					IL_0090:
					num = 21;
					break;
					IL_046e:
					fP2 = fP3;
					num11 = num17;
					num = 24;
					break;
					IL_049a:
					num31 = num28;
					num30 = num27;
					num = 4;
					break;
					IL_0444:
					num23 = num2;
					num = 3;
					break;
				}
			}
		}
	}
}
