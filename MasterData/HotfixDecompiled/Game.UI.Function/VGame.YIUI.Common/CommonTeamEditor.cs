namespace VGame.YIUI.Common
{
	public sealed class CommonTeamEditor : CommonTeamEditorBase, IBattleTeamEditorNodes, IYIUIUpdate
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <HideExplosivePointListAsync>d__125 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CommonTeamEditor <>4__this;

			public int version;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <_>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CommonTeamEditor commonTeamEditor = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<_>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 1 : 7);
						ETTask eTTask = default;
						Action<bool> action = default;
						while (true)
						{
							switch (num2)
							{
							case 4:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 12:
							{
								Action<bool> onExplosivePointListVisibleChanged = commonTeamEditor.OnExplosivePointListVisibleChanged;
								if (onExplosivePointListVisibleChanged == null)
								{
									action = onExplosivePointListVisibleChanged;
									num2 = 8;
								}
								else
								{
									action = onExplosivePointListVisibleChanged;
									num2 = 16;
								}
								continue;
							}
							case 8:
								break;
							case 3:
								if ((UnityEngine.Object)(((CommonTeamEditorBase)(commonTeamEditor)).u_ComList_ExplosivePoint_ExpandRectTransform) != (UnityEngine.Object)(null))
								{
									num2 = 5;
									continue;
								}
								goto IL_0348;
							case 9:
								((ETTask)(eTTask)).GetResult();
								goto IL_0136;
							case 2:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 4;
									continue;
								}
								goto IL_00c9;
							case 7:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00c9;
							case 10:
								if (!commonTeamEditor._explosivePointListVisible)
								{
									num2 = 13;
									continue;
								}
								break;
							case 15:
								list.Add(((YIUILoopScroll<ExplosivePointItemData, Item_ExplosivePoint>)(commonTeamEditor._explosivePointScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Xor((-2097817526), (-2097817525))), (((byte)(0))) != 0));
								goto IL_0173;
							case 5:
								((GameObject)(((UnityEngine.Component)(((CommonTeamEditorBase)(commonTeamEditor)).u_ComList_ExplosivePoint_ExpandRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
								goto IL_0348;
							default:
								if ((UnityEngine.Object)(((CommonTeamEditorBase)(commonTeamEditor)).u_ComList_ExplosivePoint_ExpandUIAnimationAdapter) != (UnityEngine.Object)(null))
								{
									num2 = 14;
									continue;
								}
								goto IL_014a;
							case 14:
								list.Add(((UIAnimationAdapter)(((CommonTeamEditorBase)(commonTeamEditor)).u_ComList_ExplosivePoint_ExpandUIAnimationAdapter)).PlayByCustomAnimEvent((string)("ClickHide")));
								goto IL_014a;
							case 13:
								if (!(UnityEngine.Object)(commonTeamEditor.OwnerGameObject) == (UnityEngine.Object)(null))
								{
									num2 = 3;
									continue;
								}
								break;
							case 11:
								if (list.Count > ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 2;
									continue;
								}
								goto IL_0136;
							case 0:
								if (commonTeamEditor._explosivePointScroll != null)
								{
									num2 = 15;
									continue;
								}
								goto IL_0173;
							case 6:
								if (version == commonTeamEditor._explosivePointListAnimVersion)
								{
									num2 = 10;
									continue;
								}
								break;
							case 16:
								{
									action((byte)(0) != 0);
									break;
								}
								IL_00c9:
								num2 = 9;
								continue;
								IL_0136:
								num2 = 6;
								continue;
								IL_014a:
								num2 = 0;
								continue;
								IL_0173:
								num2 = 11;
								continue;
								IL_0348:
								num2 = 12;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 0:
								((IDisposable)<_>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							default:
								if (num < 0)
								{
									num2 = 0;
									continue;
								}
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<_>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<_>5__2 = default;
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
		private struct <OnEventBtn_TacticalAdjustmentAction>d__114 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public CommonTeamEditor <>4__this;

			private void MoveNext()
			{
				switch (0)
				{
				}
				CommonTeamEditor commonTeamEditor = <>4__this;
				try
				{
					int num = 0;
					System.Action action = default;
					while (true)
					{
						switch (num)
						{
						default:
						{
							System.Action onTacticalAdjustmentClicked = commonTeamEditor.OnTacticalAdjustmentClicked;
							if (onTacticalAdjustmentClicked == null)
							{
								action = onTacticalAdjustmentClicked;
								num = 2;
							}
							else
							{
								action = onTacticalAdjustmentClicked;
								num = 1;
							}
							continue;
						}
						case 1:
							action();
							break;
						case 2:
							break;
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
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayTacticalCountdownHideAsync>d__96 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Animator animator;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 3 : 4);
					ETTask eTTask = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ca;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							((Behaviour)(animator)).enabled = (((byte)(1))) != 0;
							num3 = ((Animator)(animator)).GetLayerIndex((string)("HideLayer"));
							if (num3 < 0)
							{
								break;
							}
							num2 = 5;
							continue;
						case 5:
							((Animator)(animator)).SetLayerWeight((num3), (1908845755));
							eTTask = ((ETTask)(((Animator)(animator)).PlayAndWaitAnimation((Animator.StringToHash((string)("Countdown_Hide"))), (1913848805), (1908845755), (num3), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_01ca;
						default:
							if ((UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 1;
							continue;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01ca:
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

		private const int ExplosivePointRoundCount = 3;

		private const string ExplosivePointClickShowEvent = "ClickShow";

		private const string ExplosivePointClickHideEvent = "ClickHide";

		private const int Play_ui_battle_explopoint_detail = 30161;

		private BattleTeamEditorPanelController _controller;

		private DragItemSlot[] _myTeamSlots;

		private bool _strategyDetailsVisible;

		private bool _strategyDetailsIsMine;

		private bool _explosivePointListVisible;

		private int _explosivePointListAnimVersion;

		private YIUILoopScroll<ExplosivePointItemData, Item_ExplosivePoint> _explosivePointScroll;

		private readonly List<ExplosivePointItemData> _explosivePointItems = new List<ExplosivePointItemData>(3);

		public System.Action OnHelpClicked;

		public System.Action OnMyTeamDetailClicked;

		public System.Action OnEnemyTeamDetailClicked;

		public System.Action OnTacticalAdjustmentClicked;

		public System.Action OnCloseRequested;

		public System.Action OnDataChanged;

		public Action<bool> OnStrategyDetailsRequested;

		public System.Action OnStrategyDetailsClosed;

		public Action<bool> OnExplosivePointListVisibleChanged;

		public BattleTeamEditorPanelController Controller => _controller;

		public bool StrategyDetailsVisible => _strategyDetailsVisible;

		public bool StrategyDetailsIsMine => _strategyDetailsIsMine;

		public Item_Role_Big MyBigRole => ((CommonTeamEditorBase)(this)).u_UIItem_Role_Big_1;

		public Item_Role_Small MySmallRole2 => ((CommonTeamEditorBase)(this)).u_UIItem_Role_Small_2;

		public Item_Role_Small MySmallRole3 => ((CommonTeamEditorBase)(this)).u_UIItem_Role_Small_1;

		public Item_Role_Big EnemyBigRole => ((CommonTeamEditorBase)(this)).u_UIItem_Role_Big_2;

		public Item_Role_Small EnemySmallRole2 => ((CommonTeamEditorBase)(this)).u_UIItem_Role_Small_4;

		public Item_Role_Small EnemySmallRole3 => ((CommonTeamEditorBase)(this)).u_UIItem_Role_Small_3;

		public Item_StrategySet MyStrategy => ((CommonTeamEditorBase)(this)).u_UIItem_StrategySet_1;

		public Item_StrategySet EnemyStrategy => ((CommonTeamEditorBase)(this)).u_UIItem_StrategySet_2;

		public Tips_StrategyDetails MyStrategyDetailsTips => ((CommonTeamEditorBase)(this)).u_UITips_StrategyDetails_1;

		public Tips_StrategyDetails EnemyStrategyDetailsTips => ((CommonTeamEditorBase)(this)).u_UITips_StrategyDetails_2;

		Item_Role_Big IBattleTeamEditorNodes.MyBigRole => ((CommonTeamEditor)(this)).MyBigRole;

		Item_Role_Small IBattleTeamEditorNodes.MySmallRole2 => ((CommonTeamEditor)(this)).MySmallRole2;

		Item_Role_Small IBattleTeamEditorNodes.MySmallRole3 => ((CommonTeamEditor)(this)).MySmallRole3;

		Item_Role_Big IBattleTeamEditorNodes.EnemyBigRole => ((CommonTeamEditor)(this)).EnemyBigRole;

		Item_Role_Small IBattleTeamEditorNodes.EnemySmallRole2 => ((CommonTeamEditor)(this)).EnemySmallRole2;

		Item_Role_Small IBattleTeamEditorNodes.EnemySmallRole3 => ((CommonTeamEditor)(this)).EnemySmallRole3;

		Item_StrategySet IBattleTeamEditorNodes.MyStrategy => ((CommonTeamEditor)(this)).MyStrategy;

		Item_StrategySet IBattleTeamEditorNodes.EnemyStrategy => ((CommonTeamEditor)(this)).EnemyStrategy;

		DragItemGroup IBattleTeamEditorNodes.TeamDragGroup => ((CommonTeamEditorBase)(this)).u_ComRT_TeamDragItemGroup;

		DragItemSlot[] IBattleTeamEditorNodes.MyTeamSlots => _myTeamSlots;

		Animator IBattleTeamEditorNodes.CountdownAnimator => ((CommonTeamEditorBase)(this)).u_ComBtn_TacticalAdjustmentAnimator;

		TextMeshProUGUI IBattleTeamEditorNodes.CountdownText => ((CommonTeamEditorBase)(this)).u_ComTxt_TimeTextMeshProUGUI;

		RectTransform IBattleTeamEditorNodes.MyDetailWidget => ((CommonTeamEditorBase)(this)).u_ComLeftDetailWidgetRectTransform;

		RectTransform IBattleTeamEditorNodes.EnemyNotObtained => ((CommonTeamEditorBase)(this)).u_ComW_NotObtainedRectTransform;

		RectTransform IBattleTeamEditorNodes.EnemyDetailWidget => ((CommonTeamEditorBase)(this)).u_ComRightDetailWidgetRectTransform;

		StrategyDetailsTips IBattleTeamEditorNodes.StrategyDetailsTips => null;

		RectTransform IBattleTeamEditorNodes.MyStrategyDetailsRoot => ((CommonTeamEditorBase)(this)).u_ComMyStrategyWidgetRectTransform;

		RectTransform IBattleTeamEditorNodes.EnemyStrategyDetailsRoot => ((CommonTeamEditorBase)(this)).u_ComEnemyStrategyWidgetRectTransform;

		RectTransform IBattleTeamEditorNodes.StrategyDetailsCloseButton => ((CommonTeamEditorBase)(this)).u_ComBtn_StrategyDetailsRectTransform;

		TextMeshProUGUI IBattleTeamEditorNodes.RoundNumText => ((CommonTeamEditorBase)(this)).u_ComTxt_Round_NumTextMeshProUGUI;

		TextMeshProUGUI IBattleTeamEditorNodes.ExplosiveNameText => ((CommonTeamEditorBase)(this)).u_ComTxt_ExplosivePoint_1TextMeshProUGUI;

		Image IBattleTeamEditorNodes.ExplosiveIcon => ((CommonTeamEditorBase)(this)).u_ComImg_Explosive_IconImage;

		TextMeshProUGUI IBattleTeamEditorNodes.ExplosiveDetailText => ((CommonTeamEditorBase)(this)).u_ComTxt_Explosive_DetailTextMeshProUGUI;

		UIStateBinder IBattleTeamEditorNodes.ExplosiveTitleStateBinder => ((CommonTeamEditorBase)(this)).u_ComTitleUIStateBinder;

		public static void MuteTacticalCountdownLayer(Animator animator)
		{
			int num2 = default;
						goto __obf_state_1210_default;
			__obf_state_1210_0:
				((Behaviour)(animator)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
				num2 = ((Animator)(animator)).GetLayerIndex((string)("HideLayer"));
				if (num2 >= 0)
				{
					goto __obf_state_1210_1;
				}
				return;
			__obf_state_1210_1:
				((Animator)(animator)).SetLayerWeight((num2), (1913848805));
				return;
			__obf_state_1210_default:
				if (!(UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1210_0;
				}
				return;


		}

		[AsyncStateMachine(typeof(<PlayTacticalCountdownHideAsync>d__96))]
		public unsafe static ETTask PlayTacticalCountdownHideAsync(Animator animator)
		{
			<PlayTacticalCountdownHideAsync>d__96 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.animator = animator;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void Initialize()
		{
						goto __obf_state_1211_default;
			__obf_state_1211_default:
				CommonTeamEditor.MuteTacticalCountdownLayer((Animator)(((CommonTeamEditorBase)(this)).u_ComBtn_TacticalAdjustmentAnimator));
				if ((UnityEngine.Object)(((CommonTeamEditorBase)(this)).u_ComStrategyDetailsTipsRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1211_0;
				}
				goto IL_017d;
			__obf_state_1211_0:
				((GameObject)(((UnityEngine.Component)(((CommonTeamEditorBase)(this)).u_ComStrategyDetailsTipsRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				goto IL_017d;
			__obf_state_1211_3:
				_explosivePointScroll = new YIUILoopScroll<ExplosivePointItemData, Item_ExplosivePoint>(((CommonTeamEditorBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect, RenderExplosivePointItem);
				goto IL_002a;
			__obf_state_1211_4:
				{
					DragItemSlot[] array = new DragItemSlot[3];
					array[0] = ((CommonTeamEditorBase)(this)).u_ComLeft_Slot_1DragItemSlot;
					array[1] = ((CommonTeamEditorBase)(this)).u_ComLeft_Slot_2DragItemSlot;
					array[2] = ((CommonTeamEditorBase)(this)).u_ComLeft_Slot_3DragItemSlot;
					_myTeamSlots = array;
					((Tips_StrategyDetails)(((CommonTeamEditor)(this)).MyStrategyDetailsTips)).ExpandFeatureTipsRight = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					((CommonTeamEditor)(this)).HideStrategyDetails();
					if ((UnityEngine.Object)(((CommonTeamEditorBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect) != (UnityEngine.Object)(null))
					{
						goto __obf_state_1211_3;
					}
					goto IL_002a;
				}
			__obf_state_1211_2:
				{
					((CommonTeamEditor)(this)).SetExplosivePointListVisible((((byte)(0))) != 0, (((byte)(0))) != 0);
					((UIClickOutsideMask)(((CommonTeamEditorBase)(this)).u_ComList_ExplosivePoint_ExpandUIClickOutsideMask)).AddExtraPassRect((RectTransform)(((CommonTeamEditor)(this)).MyStrategyDetailsTips.OwnerRectTransform));
					((UIClickOutsideMask)(((CommonTeamEditorBase)(this)).u_ComList_ExplosivePoint_ExpandUIClickOutsideMask)).AddExtraPassRect((RectTransform)(((CommonTeamEditor)(this)).EnemyStrategyDetailsTips.OwnerRectTransform));
					((UIClickOutsideMask)(((CommonTeamEditorBase)(this)).u_ComList_ExplosivePoint_ExpandUIClickOutsideMask)).StartClickOutside((System.Action)(new System.Action(OnClickDarkBackground)));
					return;
				}
			IL_017d:
				goto __obf_state_1211_4;
			IL_002a:
				goto __obf_state_1211_2;


		}

		public void Bind(IBattleTeamEditorDataSource dataSource)
		{
			int num = 5;
			BattleTeamEditorPanelController battleTeamEditorPanelController = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					_controller = new BattleTeamEditorPanelController(this, dataSource);
					((BattleTeamEditorPanelController)(_controller)).OnCloseRequested = (System.Action)((System.Action)(() =>
					{
						int num2 = 2;
						System.Action action = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								return;
							default:
							{
								System.Action onCloseRequested = OnCloseRequested;
								if (onCloseRequested == null)
								{
									action = onCloseRequested;
									num2 = 1;
								}
								else
								{
									action = onCloseRequested;
									num2 = 0;
								}
								break;
							}
							case 0:
								action();
								return;
							}
						}
					}));
					((BattleTeamEditorPanelController)(_controller)).OnDataChanged = (System.Action)((System.Action)(() =>
					{
						int num2 = 2;
						System.Action action = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								return;
							default:
							{
								System.Action onDataChanged = OnDataChanged;
								if (onDataChanged == null)
								{
									action = onDataChanged;
									num2 = 0;
								}
								else
								{
									action = onDataChanged;
									num2 = 1;
								}
								break;
							}
							case 1:
								action();
								return;
							}
						}
					}));
					((BattleTeamEditorPanelController)(_controller)).OnStrategyDetailsRequested = (Action<bool>)(new Action<bool>(OnStrategyButtonClicked));
					if ((UnityEngine.Object)(OwnerGameObject) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 2:
					((BattleTeamEditorPanelController)(_controller)).OnEnable();
					return;
				case 3:
					num = 0;
					break;
				case 4:
					((BattleTeamEditorPanelController)(battleTeamEditorPanelController)).Dispose();
					goto case 3;
				case 1:
					if (((GameObject)(OwnerGameObject)).activeInHierarchy)
					{
						num = 2;
						break;
					}
					return;
				default:
				{
					BattleTeamEditorPanelController controller = _controller;
					if (controller == null)
					{
						battleTeamEditorPanelController = controller;
						num = 3;
					}
					else
					{
						battleTeamEditorPanelController = controller;
						num = 4;
					}
					break;
				}
				}
			}
		}

		public void Open(BattleTeamEditorPageData pageData)
		{
			int num = 6;
			UIStateBinder uIStateBinder4 = default;
			UIStateBinder uIStateBinder3 = default;
			BattleTeamEditorPanelController battleTeamEditorPanelController = default;
			UIStateBinder uIStateBinder = default;
			int num2 = default;
			while (true)
			{
				UIStateBinder uIStateBinder5;
				int num3;
				switch (num)
				{
				case 7:
					uIStateBinder5 = uIStateBinder4;
					num3 = pageData.TacticalAdjustState;
					goto IL_0139;
				case 3:
					num = 2;
					continue;
				case 5:
				{
					UIStateBinder uIStateBinder2 = uIStateBinder3;
					if (pageData == null)
					{
						uIStateBinder4 = uIStateBinder2;
						num = 0;
					}
					else
					{
						uIStateBinder4 = uIStateBinder2;
						num = 7;
					}
					continue;
				}
				case 2:
				{
					((CommonTeamEditor)(this)).RefreshStarLevelList((BattleTeamEditorPageData)(pageData));
					UIStateBinder uIStateBinder6 = ((CommonTeamEditorBase)(this)).u_ComBtn_TacticalAdjustmentUIStateBinder;
					if ((object)uIStateBinder6 == null)
					{
						uIStateBinder3 = uIStateBinder6;
						num = 1;
					}
					else
					{
						uIStateBinder3 = uIStateBinder6;
						num = 5;
					}
					continue;
				}
				case 4:
					((BattleTeamEditorPanelController)(battleTeamEditorPanelController)).OnOpen((BattleTeamEditorPageData)(pageData));
					goto case 3;
				case 0:
					uIStateBinder5 = uIStateBinder4;
					num3 = 0;
					goto IL_0139;
				case 1:
					return;
				case 8:
					{
						((UIStateBinder)(uIStateBinder)).ApplyState((num2));
						return;
					}
					IL_0139:
					num2 = num3;
					uIStateBinder = uIStateBinder5;
					num = 8;
					continue;
				}
				CommonTeamEditor.MuteTacticalCountdownLayer((Animator)(((CommonTeamEditorBase)(this)).u_ComBtn_TacticalAdjustmentAnimator));
				((CommonTeamEditor)(this)).HideStrategyDetails();
				((CommonTeamEditor)(this)).SetExplosivePointListVisible((((byte)(0))) != 0, (((byte)(0))) != 0);
				BattleTeamEditorPanelController controller = _controller;
				if (controller == null)
				{
					battleTeamEditorPanelController = controller;
					num = 3;
				}
				else
				{
					battleTeamEditorPanelController = controller;
					num = 4;
				}
			}
		}

		public ETTask PlayBattleHideAsync()
		{
			int num = 4;
			Item_Role_Big item_Role_Big = default;
			int num10 = default;
			ETTask[] array19 = default;
			ETTask[] array17 = default;
			ETTask[] array21 = default;
			ETTask[] array23 = default;
			int num12 = default;
			Item_Role_Small item_Role_Small3 = default;
			ETTask[] array13 = default;
			ETTask[] array15 = default;
			int num8 = default;
			ETTask[] array28 = default;
			ETTask[] array27 = default;
			int num15 = default;
			object obj8 = default;
			Item_Role_Small item_Role_Small7 = default;
			int num4 = default;
			ETTask[] array7 = default;
			ETTask[] array5 = default;
			ETTask[] array38 = default;
			ETTask[] array37 = default;
			int num21 = default;
			object obj11 = default;
			Item_Role_Big item_Role_Big3 = default;
			int num17 = default;
			ETTask[] array32 = default;
			ETTask[] array30 = default;
			ETTask[] array40 = default;
			ETTask[] array41 = default;
			int num22 = default;
			object obj12 = default;
			Item_Role_Small item_Role_Small4 = default;
			int num6 = default;
			ETTask[] array11 = default;
			ETTask[] array9 = default;
			ETTask[] array34 = default;
			ETTask[] array35 = default;
			int num18 = default;
			object obj10 = default;
			ETTask[] array25 = default;
			ETTask[] array26 = default;
			int num13 = default;
			object obj7 = default;
			Item_Role_Small item_Role_Small = default;
			ETTask[] array2 = default;
			ETTask[] array3 = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				ETTask[] array20;
				ETTask[] array22;
				int num11;
				object obj6;
				ETTask[] array12;
				ETTask[] array14;
				int num7;
				object obj4;
				ETTask[] array29;
				ETTask[] array31;
				int num16;
				object obj9;
				ETTask[] array4;
				ETTask[] array6;
				int num3;
				object obj2;
				ETTask[] array16;
				ETTask[] array18;
				int num9;
				object obj5;
				ETTask[] array8;
				ETTask[] array10;
				int num5;
				object obj3;
				switch (num)
				{
				default:
				{
					ETTask[] array42 = new ETTask[7];
					array42[ExprUtility.Multiply((-1691519837), (0))] = ((UIAnimationAdapter)(((CommonTeamEditorBase)(this)).u_ComUIAnimationAdapter)).PlayByCustomAnimEvent((string)("Hide_ZD"));
					int num24 = 1;
					Item_Role_Big item_Role_Big2 = ((CommonTeamEditor)(this)).MyBigRole;
					if (item_Role_Big2 == null)
					{
						item_Role_Big = item_Role_Big2;
						num10 = num24;
						array19 = array42;
						array17 = array42;
						num = 3;
					}
					else
					{
						item_Role_Big = item_Role_Big2;
						num10 = num24;
						array19 = array42;
						array17 = array42;
						num = 12;
					}
					break;
				}
				case 16:
					array20 = array21;
					array22 = array23;
					num11 = num12;
					obj6 = ((Item_Role_SmallBase)(item_Role_Small3)).u_ComUIAnimationAdapter;
					goto IL_03bc;
				case 2:
					array12 = array13;
					array14 = array15;
					num7 = num8;
					obj4 = null;
					goto IL_03f5;
				case 14:
				{
					ETTask[] array36 = array28;
					array27[num15] = HideRole((UIAnimationAdapter)(obj8), (5));
					int num20 = 4;
					Item_Role_Small item_Role_Small6 = ((CommonTeamEditor)(this)).EnemySmallRole2;
					if (item_Role_Small6 == null)
					{
						item_Role_Small7 = item_Role_Small6;
						num4 = num20;
						array7 = array36;
						array5 = array36;
						num = 8;
					}
					else
					{
						item_Role_Small7 = item_Role_Small6;
						num4 = num20;
						array7 = array36;
						array5 = array36;
						num = 5;
					}
					break;
				}
				case 17:
				{
					ETTask[] array43 = array38;
					array37[num21] = HideRole((UIAnimationAdapter)(obj11), (0));
					int num25 = 2;
					Item_Role_Big item_Role_Big4 = ((CommonTeamEditor)(this)).EnemyBigRole;
					if (item_Role_Big4 == null)
					{
						item_Role_Big3 = item_Role_Big4;
						num17 = num25;
						array32 = array43;
						array30 = array43;
						num = 11;
					}
					else
					{
						item_Role_Big3 = item_Role_Big4;
						num17 = num25;
						array32 = array43;
						array30 = array43;
						num = 7;
					}
					break;
				}
				case 7:
					array29 = array30;
					array31 = array32;
					num16 = num17;
					obj9 = ((Item_Role_BigBase)(item_Role_Big3)).u_ComUIAnimationAdapter;
					goto IL_0311;
				case 5:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = ((Item_Role_SmallBase)(item_Role_Small7)).u_ComUIAnimationAdapter;
					goto IL_0383;
				case 13:
				{
					ETTask[] array39 = array40;
					array41[num22] = HideRole((UIAnimationAdapter)(obj12), (0));
					int num23 = 3;
					Item_Role_Small item_Role_Small8 = ((CommonTeamEditor)(this)).MySmallRole2;
					if (item_Role_Small8 == null)
					{
						item_Role_Small4 = item_Role_Small8;
						num6 = num23;
						array11 = array39;
						array9 = array39;
						num = 9;
					}
					else
					{
						item_Role_Small4 = item_Role_Small8;
						num6 = num23;
						array11 = array39;
						array9 = array39;
						num = 6;
					}
					break;
				}
				case 12:
					array16 = array17;
					array18 = array19;
					num9 = num10;
					obj5 = ((Item_Role_BigBase)(item_Role_Big)).u_ComUIAnimationAdapter;
					goto IL_02d8;
				case 18:
				{
					ETTask[] array33 = array34;
					array35[num18] = HideRole((UIAnimationAdapter)(obj10), (5));
					int num19 = 5;
					Item_Role_Small item_Role_Small5 = ((CommonTeamEditor)(this)).MySmallRole3;
					if (item_Role_Small5 == null)
					{
						item_Role_Small3 = item_Role_Small5;
						num12 = num19;
						array23 = array33;
						array21 = array33;
						num = 15;
					}
					else
					{
						item_Role_Small3 = item_Role_Small5;
						num12 = num19;
						array23 = array33;
						array21 = array33;
						num = 16;
					}
					break;
				}
				case 11:
					array29 = array30;
					array31 = array32;
					num16 = num17;
					obj9 = null;
					goto IL_0311;
				case 6:
					array8 = array9;
					array10 = array11;
					num5 = num6;
					obj3 = ((Item_Role_SmallBase)(item_Role_Small4)).u_ComUIAnimationAdapter;
					goto IL_034a;
				case 1:
				{
					ETTask[] array24 = array25;
					array26[num13] = HideRole((UIAnimationAdapter)(obj7), (10));
					int num14 = 6;
					Item_Role_Small item_Role_Small2 = ((CommonTeamEditor)(this)).EnemySmallRole3;
					if (item_Role_Small2 == null)
					{
						item_Role_Small = item_Role_Small2;
						num8 = num14;
						array15 = array24;
						array13 = array24;
						num = 2;
					}
					else
					{
						item_Role_Small = item_Role_Small2;
						num8 = num14;
						array15 = array24;
						array13 = array24;
						num = 10;
					}
					break;
				}
				case 15:
					array20 = array21;
					array22 = array23;
					num11 = num12;
					obj6 = null;
					goto IL_03bc;
				case 3:
					array16 = array17;
					array18 = array19;
					num9 = num10;
					obj5 = null;
					goto IL_02d8;
				case 10:
					array12 = array13;
					array14 = array15;
					num7 = num8;
					obj4 = ((Item_Role_SmallBase)(item_Role_Small)).u_ComUIAnimationAdapter;
					goto IL_03f5;
				case 9:
					array8 = array9;
					array10 = array11;
					num5 = num6;
					obj3 = null;
					goto IL_034a;
				case 8:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = null;
					goto IL_0383;
				case 0:
					{
						ETTask[] array = array2;
						array3[num2] = HideRole((UIAnimationAdapter)(obj), (ExprUtility.Add((-201418147), (201418157))));
						return ETTaskHelper.WaitAll((array));
					}
					IL_03f5:
					obj = obj4;
					num2 = num7;
					array3 = array14;
					array2 = array12;
					num = 0;
					break;
					IL_034a:
					obj8 = obj3;
					num15 = num5;
					array27 = array10;
					array28 = array8;
					num = 14;
					break;
					IL_03bc:
					obj7 = obj6;
					num13 = num11;
					array26 = array22;
					array25 = array20;
					num = 1;
					break;
					IL_02d8:
					obj11 = obj5;
					num21 = num9;
					array37 = array18;
					array38 = array16;
					num = 17;
					break;
					IL_0383:
					obj10 = obj2;
					num18 = num3;
					array35 = array6;
					array34 = array4;
					num = 18;
					break;
					IL_0311:
					obj12 = obj9;
					num22 = num16;
					array41 = array31;
					array40 = array29;
					num = 13;
					break;
				}
			}
		}

		public void Refresh(BattleTeamEditorPageData pageData)
		{
			int num = 1;
			BattleTeamEditorPanelController battleTeamEditorPanelController = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((CommonTeamEditor)(this)).RefreshExplosivePointList();
					return;
				case 4:
					((BattleTeamEditorPanelController)(battleTeamEditorPanelController)).Refresh((BattleTeamEditorPageData)(pageData));
					goto case 2;
				case 2:
					num = 3;
					continue;
				case 3:
					((CommonTeamEditor)(this)).RefreshStarLevelList((BattleTeamEditorPageData)(pageData));
					if (_explosivePointListVisible)
					{
						num = 0;
						continue;
					}
					return;
				}
				BattleTeamEditorPanelController controller = _controller;
				if (controller == null)
				{
					battleTeamEditorPanelController = controller;
					num = 2;
				}
				else
				{
					battleTeamEditorPanelController = controller;
					num = 4;
				}
			}
		}

		protected override void OnEnable()
		{
			int num = 2;
			BattleTeamEditorPanelController battleTeamEditorPanelController2 = default;
			BattleTeamEditorPanelController battleTeamEditorPanelController = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((BattleTeamEditorPanelController)(battleTeamEditorPanelController2)).OnEnable();
					goto case 1;
				case 1:
					num = 4;
					continue;
				case 4:
				{
					BattleTeamEditorPanelController controller = _controller;
					if (controller == null)
					{
						battleTeamEditorPanelController = controller;
						num = 0;
					}
					else
					{
						battleTeamEditorPanelController = controller;
						num = 5;
					}
					continue;
				}
				case 0:
					return;
				case 5:
					((BattleTeamEditorPanelController)(battleTeamEditorPanelController)).ReplayPendingRoleShow();
					return;
				}
				CommonTeamEditor.MuteTacticalCountdownLayer((Animator)(((CommonTeamEditorBase)(this)).u_ComBtn_TacticalAdjustmentAnimator));
				BattleTeamEditorPanelController controller2 = _controller;
				if (controller2 == null)
				{
					battleTeamEditorPanelController2 = controller2;
					num = 1;
				}
				else
				{
					battleTeamEditorPanelController2 = controller2;
					num = 3;
				}
			}
		}

		protected override void OnDisable()
		{
			int num = 2;
			BattleTeamEditorPanelController battleTeamEditorPanelController = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((BattleTeamEditorPanelController)(battleTeamEditorPanelController)).OnDisable();
					return;
				}
				BattleTeamEditorPanelController controller = _controller;
				if (controller == null)
				{
					battleTeamEditorPanelController = controller;
					num = 1;
				}
				else
				{
					battleTeamEditorPanelController = controller;
					num = 0;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 2;
			BattleTeamEditorPanelController battleTeamEditorPanelController = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 3:
					((BattleTeamEditorPanelController)(battleTeamEditorPanelController)).Dispose();
					goto case 0;
				case 1:
					_controller = null;
					_myTeamSlots = null;
					_explosivePointScroll = null;
					_explosivePointItems.Clear();
					OnExplosivePointListVisibleChanged = null;
					return;
				}
				BattleTeamEditorPanelController controller = _controller;
				if (controller == null)
				{
					battleTeamEditorPanelController = controller;
					num = 0;
				}
				else
				{
					battleTeamEditorPanelController = controller;
					num = 3;
				}
			}
		}

		public void OnUpdate()
		{
			int num = 1;
			BattleTeamEditorPanelController battleTeamEditorPanelController = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((BattleTeamEditorPanelController)(battleTeamEditorPanelController)).Update();
					return;
				}
				BattleTeamEditorPanelController controller = _controller;
				if (controller == null)
				{
					battleTeamEditorPanelController = controller;
					num = 2;
				}
				else
				{
					battleTeamEditorPanelController = controller;
					num = 0;
				}
			}
		}

		public void ShowStrategyDetails(bool isMine)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((CommonTeamEditor)(this)).ApplyEnemyStrategyReadOnlyVisual();
					CommonTeamEditor.SetTipsActive((Tips_StrategyDetails)(((CommonTeamEditor)(this)).EnemyStrategyDetailsTips), (((byte)(1))) != 0);
					goto IL_0109;
				case 4:
					((GameObject)(((UnityEngine.Component)(((CommonTeamEditorBase)(this)).u_ComBtn_StrategyDetailsRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					return;
				case 1:
					if ((UnityEngine.Object)(((CommonTeamEditorBase)(this)).u_ComBtn_StrategyDetailsRectTransform) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 3:
					CommonTeamEditor.SetTipsActive((Tips_StrategyDetails)(((CommonTeamEditor)(this)).MyStrategyDetailsTips), (((byte)(1))) != 0);
					goto IL_0109;
				default:
					{
						_strategyDetailsVisible = (byte)(1) != 0;
						_strategyDetailsIsMine = isMine;
						num = ((!isMine) ? 0 : 3);
						break;
					}
					IL_0109:
					num = 1;
					break;
				}
			}
		}

		private void ApplyEnemyStrategyReadOnlyVisual()
		{
			DragItemSlot[] array = default;
			int num2 = default;
			DragItemSlot dragItemSlot = default;
						goto __obf_state_1212_default;
			__obf_state_1212_default:
				((Tips_StrategyDetails)(((CommonTeamEditor)(this)).EnemyStrategyDetailsTips)).EnableSplitLine((((byte)(0))) != 0);
				array = ((Tips_StrategyDetails)(((CommonTeamEditor)(this)).EnemyStrategyDetailsTips)).GetTacticSlots();
				num2 = 0;
				goto IL_0098;
			__obf_state_1212_2:
				if (num2 >= array.Length)
				{
					return;
				}
				goto __obf_state_1212_4;
			__obf_state_1212_5:
				((Item_Tactic)(YIUIFactory.GetOrCreateCommon<Item_Tactic>((GameObject)(((UnityEngine.Component)(dragItemSlot.curItem)).gameObject)))).EnableRightDragTag((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				goto IL_0036;
			__obf_state_1212_3:
				if (!(UnityEngine.Object)(dragItemSlot.curItem) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1212_5;
				}
				goto IL_0036;
			__obf_state_1212_0:
				num2 += 1;
				goto IL_0098;
			__obf_state_1212_4:
				{
					dragItemSlot = array[num2];
					if (!(UnityEngine.Object)(dragItemSlot) == (UnityEngine.Object)(null))
					{
						goto __obf_state_1212_3;
					}
					goto IL_0036;
				}
			IL_0098:
				goto __obf_state_1212_2;
			IL_0036:
				goto __obf_state_1212_0;


		}

		public void HideStrategyDetails()
		{
			int num = 3;
			int num3 = default;
			System.Action action = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 4:
					num2 = num3;
					((GameObject)(((UnityEngine.Component)(((CommonTeamEditorBase)(this)).u_ComBtn_StrategyDetailsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_0113;
				case 2:
				{
					System.Action onStrategyDetailsClosed = OnStrategyDetailsClosed;
					if (onStrategyDetailsClosed == null)
					{
						action = onStrategyDetailsClosed;
						num = 5;
					}
					else
					{
						action = onStrategyDetailsClosed;
						num = 1;
					}
					break;
				}
				case 1:
					action();
					return;
				case 5:
					return;
				case 0:
					if (num3 != 0)
					{
						num = 2;
						break;
					}
					return;
				default:
					{
						num2 = (_strategyDetailsVisible ? 1 : 0);
						_strategyDetailsVisible = (byte)(0) != 0;
						CommonTeamEditor.SetTipsActive((Tips_StrategyDetails)(((CommonTeamEditor)(this)).MyStrategyDetailsTips), (((byte)(0))) != 0);
						CommonTeamEditor.SetTipsActive((Tips_StrategyDetails)(((CommonTeamEditor)(this)).EnemyStrategyDetailsTips), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						if ((UnityEngine.Object)(((CommonTeamEditorBase)(this)).u_ComBtn_StrategyDetailsRectTransform) != (UnityEngine.Object)(null))
						{
							num3 = num2;
							num = 4;
							break;
						}
						goto IL_0113;
					}
					IL_0113:
					num3 = num2;
					num = 0;
					break;
				}
			}
		}

		private void OnStrategyButtonClicked(bool isMine)
		{
			int num = 7;
			Tips_StrategyDetails tips_StrategyDetails = default;
			Action<bool> action = default;
			while (true)
			{
				switch (num)
				{
				default:
					tips_StrategyDetails = ((CommonTeamEditor)(this)).MyStrategyDetailsTips;
					if (!isMine)
					{
						num = 4;
						break;
					}
					goto IL_006c;
				case 5:
				{
					Action<bool> onStrategyDetailsRequested = OnStrategyDetailsRequested;
					if (onStrategyDetailsRequested == null)
					{
						action = onStrategyDetailsRequested;
						num = 2;
					}
					else
					{
						action = onStrategyDetailsRequested;
						num = 1;
					}
					break;
				}
				case 4:
					tips_StrategyDetails = ((CommonTeamEditor)(this)).EnemyStrategyDetailsTips;
					goto IL_006c;
				case 3:
					num = ((!((GameObject)(tips_StrategyDetails.OwnerGameObject)).activeInHierarchy) ? 5 : 0);
					break;
				case 8:
					if (!((GameObject)(((CommonTeamEditor)(this)).EnemyStrategyDetailsTips.OwnerGameObject)).activeInHierarchy)
					{
						num = 6;
						break;
					}
					return;
				case 0:
					CommonTeamEditor.SetTipsActive((Tips_StrategyDetails)(tips_StrategyDetails), (((byte)(0))) != 0);
					if (((GameObject)(((CommonTeamEditor)(this)).MyStrategyDetailsTips.OwnerGameObject)).activeInHierarchy)
					{
						return;
					}
					num = 8;
					break;
				case 2:
					return;
				case 6:
					((CommonTeamEditor)(this)).HideStrategyDetails();
					return;
				case 1:
					{
						action(isMine);
						return;
					}
					IL_006c:
					num = 3;
					break;
				}
			}
		}

		private static void SetTipsActive(Tips_StrategyDetails tips, bool active)
		{
			object obj = tips?.OwnerGameObject;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(obj) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((GameObject)(tips.OwnerGameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}

		private void RefreshStarLevelList(BattleTeamEditorPageData pageData)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((CommonTeamEditorBase)(this)).Item_StarLevelList == null)
					{
						return;
					}
					break;
				case 1:
					((CommonTeamEditor)(this)).ApplyStarLevel((ExprUtility.Multiply((-1691519837), (0))), (CommonTeamEditor.ResolveTotalStar((BattleTeamEditorPageData)(pageData), (((byte)(1))) != 0)));
					((CommonTeamEditor)(this)).ApplyStarLevel((1), (CommonTeamEditor.ResolveTotalStar((BattleTeamEditorPageData)(pageData), (((byte)(0))) != 0)));
					return;
				}
				num = 1;
			}
		}

		private void ApplyStarLevel(int index, int totalStar)
		{
			object obj = default;
			Item_StarLevel item_StarLevel = default;
						goto __obf_state_1213_default;
			__obf_state_1213_default:
				if (index < 0)
				{
					return;
				}
				goto __obf_state_1213_4;
			__obf_state_1213_2:
				if ((UnityEngine.Object)(obj) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1213_3;
			__obf_state_1213_4:
				if (index >= ((CommonTeamEditorBase)(this)).Item_StarLevelList.Count)
				{
					return;
				}
				goto __obf_state_1213_1;
			__obf_state_1213_1:
				item_StarLevel = ((CommonTeamEditorBase)(this)).Item_StarLevelList[index];
				obj = item_StarLevel?.OwnerGameObject;
				goto __obf_state_1213_2;
			__obf_state_1213_3:
				((GameObject)(item_StarLevel.OwnerGameObject)).SetActive((((byte)(1))) != 0);
				((Item_StarLevel)(item_StarLevel)).SetStarNum((totalStar));
				return;


		}

		private static int ResolveTotalStar(BattleTeamEditorPageData pageData, bool isMine)
		{
			int num = 10;
			BattleBuildConf battleBuildConf3 = default;
			BattleBuildConf battleBuildConf = default;
			int num4 = default;
			int num5 = default;
			object obj2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			Scene scene = default;
			int num2 = default;
			while (true)
			{
				BattleBuildConf battleBuildConf2;
				object obj;
				int num3;
				switch (num)
				{
				default:
					battleBuildConf3 = null;
					if (pageData == null)
					{
						goto IL_00b7;
					}
					if (!isMine)
					{
						num = 0;
						break;
					}
					battleBuildConf2 = pageData.MyBattleConf;
					goto IL_01d9;
				case 5:
					return battleBuildConf3.TotalStar;
				case 1:
					return ExprUtility.Multiply((-1691519837), (0));
				case 6:
					battleBuildConf3 = battleBuildConf;
					goto IL_00b7;
				case 7:
					obj = null;
					goto IL_0203;
				case 11:
					return 0;
				case 9:
					num4 = num5;
					num = ((num4 == 0) ? 1 : 13);
					break;
				case 4:
				{
					object obj3 = obj2;
					TraceRt.ViewEnter((498640293));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(obj3));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot == null)
					{
						num = 3;
					}
					else
					{
						num = (isMine ? 2 : 8);
					}
					break;
				}
				case 12:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 7;
					}
					else
					{
						scene = clientScene;
						num = 15;
					}
					break;
				}
				case 8:
					num3 = ((BattleWorldSnapshot)(battleWorldSnapshot)).OpponentTeamId;
					goto IL_0211;
				case 0:
					battleBuildConf2 = pageData.EnemyBattleConf;
					goto IL_01d9;
				case 13:
					num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamIndexOf((num4));
					num = ((num2 >= ExprUtility.Multiply((-1691519837), (0))) ? 14 : 11);
					break;
				case 15:
					obj = ((Scene)(scene)).CurrentScene();
					goto IL_0203;
				case 3:
					return 0;
				case 2:
					num3 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId;
					goto IL_0211;
				case 14:
					{
						return ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num2)).TotalStar;
					}
					IL_01d9:
					battleBuildConf = battleBuildConf2;
					num = 6;
					break;
					IL_0211:
					num5 = num3;
					num = 9;
					break;
					IL_0203:
					obj2 = obj;
					num = 4;
					break;
					IL_00b7:
					num = ((battleBuildConf3 != null) ? 5 : 12);
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnEventBtn_TacticalAdjustmentAction>d__114))]
		protected override void OnEventBtn_TacticalAdjustmentAction()
		{
			<OnEventBtn_TacticalAdjustmentAction>d__114 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		protected override void OnEventBtn_HelpAction()
		{
			int num = 0;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					action();
					return;
				}
				System.Action onHelpClicked = OnHelpClicked;
				if (onHelpClicked == null)
				{
					action = onHelpClicked;
					num = 1;
				}
				else
				{
					action = onHelpClicked;
					num = 2;
				}
			}
		}

		protected override void OnEventBtn_MyTeamDetailAction()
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
				System.Action onMyTeamDetailClicked = OnMyTeamDetailClicked;
				if (onMyTeamDetailClicked == null)
				{
					action = onMyTeamDetailClicked;
					num = 0;
				}
				else
				{
					action = onMyTeamDetailClicked;
					num = 2;
				}
			}
		}

		protected override void OnEventBtn_EnemyTeamDetailAction()
		{
			int num = 2;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					action();
					return;
				}
				System.Action onEnemyTeamDetailClicked = OnEnemyTeamDetailClicked;
				if (onEnemyTeamDetailClicked == null)
				{
					action = onEnemyTeamDetailClicked;
					num = 0;
				}
				else
				{
					action = onEnemyTeamDetailClicked;
					num = 1;
				}
			}
		}

		protected override void OnEventBtn_StrategyDetailsAction()
		{
			((CommonTeamEditor)(this)).OnClickDarkBackground();
		}

		private void OnClickDarkBackground()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CommonTeamEditor)(this)).SetExplosivePointListVisible((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
					return;
				}
				((CommonTeamEditor)(this)).HideStrategyDetails();
				if (_explosivePointListVisible)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected override void OnEventBtn_ExpandAction()
		{
			((CommonTeamEditor)(this)).SetExplosivePointListVisible((((byte)(1))) != 0, (((byte)(1))) != 0);
		}

		protected override void OnEventBtn_PutAwayAction()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_explosivePointListVisible)
					{
						return;
					}
					break;
				case 1:
					((CommonTeamEditor)(this)).SetExplosivePointListVisible((((byte)(0))) != 0, (((byte)(1))) != 0);
					return;
				}
				num = 1;
			}
		}

		public void HideExplosivePointListImmediate()
		{
			((CommonTeamEditor)(this)).SetExplosivePointListVisible((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private void SetExplosivePointListVisible(bool visible, bool playAnim = false)
		{
			int num = 15;
			bool flag = default;
			Action<bool> action2 = default;
			int num2 = default;
			Action<bool> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (ExprUtility.And((playAnim ? 1 : 0), (flag ? 1 : 0)) != 0)
					{
						num = 13;
						break;
					}
					goto IL_0155;
				case 17:
					if (((GameObject)(((UnityEngine.Component)(((CommonTeamEditorBase)(this)).u_ComList_ExplosivePoint_ExpandRectTransform)).gameObject)).activeInHierarchy)
					{
						num = 12;
						break;
					}
					goto IL_0155;
				case 6:
					num = 1;
					break;
				case 7:
					((CommonTeamEditor)(this)).RefreshExplosivePointList();
					if (playAnim)
					{
						num = 4;
						break;
					}
					goto IL_02db;
				case 2:
					return;
				case 10:
				{
					Action<bool> onExplosivePointListVisibleChanged = OnExplosivePointListVisibleChanged;
					if (onExplosivePointListVisibleChanged == null)
					{
						action2 = onExplosivePointListVisibleChanged;
						num = 6;
					}
					else
					{
						action2 = onExplosivePointListVisibleChanged;
						num = 5;
					}
					break;
				}
				case 8:
					if ((UnityEngine.Object)(((CommonTeamEditorBase)(this)).u_ComList_ExplosivePoint_ExpandRectTransform) != (UnityEngine.Object)(null))
					{
						num = 14;
						break;
					}
					goto IL_011b;
				case 9:
					((GameObject)(((UnityEngine.Component)(((CommonTeamEditorBase)(this)).u_ComList_ExplosivePoint_ExpandRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_02d0;
				case 5:
					action2((byte)(1) != 0);
					goto case 6;
				case 1:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((0x22D051BA ^ 584066155), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					return;
				case 4:
					((CommonTeamEditor)(this)).PlayExplosivePointShow();
					goto IL_02db;
				default:
					flag = ((_explosivePointListVisible == visible) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					_explosivePointListVisible = visible;
					num2 = (_explosivePointListAnimVersion += 1);
					num = ((!visible) ? 0 : 8);
					break;
				case 11:
				{
					Action<bool> onExplosivePointListVisibleChanged2 = OnExplosivePointListVisibleChanged;
					if (onExplosivePointListVisibleChanged2 == null)
					{
						action = onExplosivePointListVisibleChanged2;
						num = 2;
					}
					else
					{
						action = onExplosivePointListVisibleChanged2;
						num = 3;
					}
					break;
				}
				case 12:
					((ETTask)(((CommonTeamEditor)(this)).HideExplosivePointListAsync((num2)))).Coroutine();
					return;
				case 13:
					if ((UnityEngine.Object)(((CommonTeamEditorBase)(this)).u_ComList_ExplosivePoint_ExpandRectTransform) != (UnityEngine.Object)(null))
					{
						num = 17;
						break;
					}
					goto IL_0155;
				case 14:
					((GameObject)(((UnityEngine.Component)(((CommonTeamEditorBase)(this)).u_ComList_ExplosivePoint_ExpandRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					goto IL_011b;
				case 16:
					if ((UnityEngine.Object)(((CommonTeamEditorBase)(this)).u_ComList_ExplosivePoint_ExpandRectTransform) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_02d0;
				case 3:
					{
						action((byte)(0) != 0);
						return;
					}
					IL_0155:
					num = 16;
					break;
					IL_02db:
					num = 10;
					break;
					IL_02d0:
					num = 11;
					break;
					IL_011b:
					num = 7;
					break;
				}
			}
		}

		private void PlayExplosivePointShow()
		{
			int num = 3;
			UIAnimationAdapter uIAnimationAdapter2 = default;
			YIUILoopScroll<ExplosivePointItemData, Item_ExplosivePoint> yIUILoopScroll = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter2)).PlayByCustomAnimEvent((string)("ClickShow")))).Coroutine();
					goto case 5;
				case 5:
					num = 0;
					break;
				case 0:
				{
					YIUILoopScroll<ExplosivePointItemData, Item_ExplosivePoint> explosivePointScroll = _explosivePointScroll;
					if (explosivePointScroll == null)
					{
						yIUILoopScroll = explosivePointScroll;
						num = 2;
					}
					else
					{
						yIUILoopScroll = explosivePointScroll;
						num = 1;
					}
					break;
				}
				default:
				{
					UIAnimationAdapter uIAnimationAdapter = ((CommonTeamEditorBase)(this)).u_ComList_ExplosivePoint_ExpandUIAnimationAdapter;
					if ((object)uIAnimationAdapter == null)
					{
						uIAnimationAdapter2 = uIAnimationAdapter;
						num = 5;
					}
					else
					{
						uIAnimationAdapter2 = uIAnimationAdapter;
						num = 4;
					}
					break;
				}
				case 2:
					return;
				case 1:
					((ETTask)(((YIUILoopScroll<ExplosivePointItemData, Item_ExplosivePoint>)(yIUILoopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<HideExplosivePointListAsync>d__125))]
		private unsafe ETTask HideExplosivePointListAsync(int version)
		{
			<HideExplosivePointListAsync>d__125 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.version = version;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshExplosivePointList()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					if ((UnityEngine.Object)(((CommonTeamEditorBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((UnityEngine.Component)(((CommonTeamEditorBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect)).transform as RectTransform));
					((YIUILoopScroll<ExplosivePointItemData, Item_ExplosivePoint>)(_explosivePointScroll)).SetDataRefresh((IList<ExplosivePointItemData>)(_explosivePointItems));
					return;
				}
				CommonTeamEditor.CollectExplosivePoints((List<ExplosivePointItemData>)(_explosivePointItems), (CommonTeamEditor.ResolveOfficialRound()));
				if (_explosivePointScroll == null)
				{
					return;
				}
				num = 1;
			}
		}

		private static void RenderExplosivePointItem(int index, ExplosivePointItemData data, Item_ExplosivePoint item, bool select)
		{
			((Item_ExplosivePoint)(item)).SetData((ExplosivePointItemData)(data));
		}

		private static int ResolveOfficialRound()
		{
			int num = 6;
			YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
			YIUIComponent yIUIComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					return yIUI_BattleTeamEditorComponent.NextRound;
				case 4:
					obj = null;
					goto IL_00c5;
				case 1:
					obj = ((YIUIComponent)(yIUIComponent)).GetUIComponent<YIUI_BattleTeamEditorComponent>();
					goto IL_00c5;
				case 2:
					return 1;
				case 7:
					yIUI_BattleTeamEditorComponent = (YIUI_BattleTeamEditorComponent)obj2;
					num = ((yIUI_BattleTeamEditorComponent == null) ? 2 : 3);
					continue;
				case 3:
					num = ((yIUI_BattleTeamEditorComponent.NextRound <= 0) ? 0 : 5);
					continue;
				case 0:
					{
						return ((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent)).GetNextRound();
					}
					IL_00c5:
					obj2 = obj;
					num = 7;
					continue;
				}
				YIUIComponent instance = YIUIComponent.Instance;
				if (instance == null)
				{
					yIUIComponent = instance;
					num = 4;
				}
				else
				{
					yIUIComponent = instance;
					num = 1;
				}
			}
		}

		private static void CollectExplosivePoints(List<ExplosivePointItemData> result, int officialRound)
		{
			int num = 6;
			bool flag2 = default;
			int num5 = default;
			DungeonComponent dungeonComponent = default;
			Scene clientScene = default;
			int num2 = default;
			bool flag3 = default;
			int num3 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			GameScene gameScene = default;
			Scene scene = default;
			CultivationComponent cultivationComponent2 = default;
			Scene scene3 = default;
			DungeonComponent dungeonComponent2 = default;
			bool flag = default;
			int num9 = default;
			object obj2 = default;
			object obj = default;
			while (true)
			{
				int num4;
				int num7;
				object obj4;
				int num8;
				object obj3;
				switch (num)
				{
				case 7:
					num4 = 0;
					goto IL_03ca;
				case 20:
					flag2 = (byte)num5 != 0;
					dungeonComponent = ((Entity)(clientScene)).DungeonComp();
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01f2;
				case 8:
					flag3 = (byte)num3 != 0;
					goto IL_0103;
				case 21:
					num7 = 0;
					break;
				case 19:
					num7 = 1;
					break;
				case 14:
					num7 = (((((BattleWorldSnapshot)(battleWorldSnapshot)).InBattle ? 1 : 0) == 0) ? 1 : 0);
					break;
				case 4:
					gameScene = ((TbGameScene)(((Tables)(CfgManager.tables)).TbGameScene)).GetOrDefault(((int)((Entity)(scene)).Id));
					num = ((gameScene == null) ? 7 : 3);
					continue;
				case 12:
					if (num2 > 3)
					{
						return;
					}
					num = 17;
					continue;
				case 0:
				{
					Scene scene4 = ((Entity)(cultivationComponent2)).ClientScene();
					if (scene4 == null)
					{
						scene3 = scene4;
						num = 10;
					}
					else
					{
						scene3 = scene4;
						num = 9;
					}
					continue;
				}
				case 9:
					obj4 = ((Entity)(scene3)).GetComponent<DungeonComponent>();
					goto IL_03ae;
				case 16:
					num8 = ((((DungeonComponent)(dungeonComponent2)).GetDungeonType() == (EDungeonType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0);
					goto IL_03bc;
				case 10:
					obj4 = null;
					goto IL_03ae;
				case 3:
					num4 = ((((GameScene)(gameScene)).SceneType == (ESceneType)(4)) ? 1 : 0);
					goto IL_03ca;
				case 5:
				{
					Scene scene2 = scene;
					TraceRt.ViewEnter((138431343));
					obj3 = BattleWorldView.Read((Scene)(scene2));
					TraceRt.ViewExit();
					goto IL_03d8;
				}
				case 15:
					obj4 = null;
					goto IL_03ae;
				case 18:
				{
					CultivationComponent cultivationComponent = ((Entity)(clientScene)).CultivationComp();
					if (cultivationComponent == null)
					{
						cultivationComponent2 = cultivationComponent;
						num = 15;
					}
					else
					{
						cultivationComponent2 = cultivationComponent;
						num = 0;
					}
					continue;
				}
				case 13:
					flag = (byte)num9 != 0;
					scene = ((Scene)(clientScene)).CurrentScene();
					flag3 = (byte)(0) != 0;
					if (scene != null)
					{
						num = 4;
						continue;
					}
					goto IL_0103;
				case 11:
					num8 = 0;
					goto IL_03bc;
				case 1:
					dungeonComponent2 = (DungeonComponent)obj2;
					num = ((dungeonComponent2 != null) ? 16 : 11);
					continue;
				case 17:
				{
					int num6 = CommonTeamEditor.ResolveFeatureId((num2), ((flag2 ? ((byte)1) : ((byte)0))) != 0, (DungeonComponent)(dungeonComponent2), (DungeonComponent)(dungeonComponent), ((flag3 ? ((byte)1) : ((byte)0))) != 0, (BattleWorldSnapshot)(battleWorldSnapshot));
					result.Add(new ExplosivePointItemData
					{
						Round = num2,
						FeatureId = num6,
						OfficialRound = officialRound,
						HasIntel = CommonTeamEditor.HasExplosiveIntel(((flag ? ((byte)1) : ((byte)0))) != 0, (DungeonComponent)(dungeonComponent2), (DungeonComponent)(dungeonComponent), ((flag3 ? ((byte)1) : ((byte)0))) != 0, (BattleWorldSnapshot)(battleWorldSnapshot), (num2), (officialRound), (num6))
					});
					num2 += 1;
					goto IL_01f2;
				}
				case 2:
					battleWorldSnapshot = (BattleWorldSnapshot)obj;
					if (flag)
					{
						num = ((battleWorldSnapshot != null) ? 14 : 19);
					}
					else
					{
						num = 21;
					}
					continue;
				default:
					{
						result.Clear();
						clientScene = YIUIComponent.ClientScene;
						if (clientScene != null)
						{
							num = 18;
							continue;
						}
						return;
					}
					IL_03ca:
					num3 = num4;
					num = 8;
					continue;
					IL_01f2:
					num = 12;
					continue;
					IL_0103:
					if (flag3)
					{
						num = 5;
						continue;
					}
					obj3 = null;
					goto IL_03d8;
					IL_03bc:
					num9 = num8;
					num = 13;
					continue;
					IL_03ae:
					obj2 = obj4;
					num = 1;
					continue;
					IL_03d8:
					obj = obj3;
					num = 2;
					continue;
				}
				num5 = num7;
				num = 20;
			}
		}

		private static int ResolveFeatureId(int round, bool cultivationOutOfBattle, DungeonComponent cultivationDungeon, DungeonComponent dungeonComp, bool inBattleScene, BattleWorldSnapshot snapshot)
		{
			return ((!cultivationOutOfBattle) ? ((inBattleScene && snapshot != null) ? 0 : ((dungeonComp != null) ? 2 : 3)) : 1) switch
			{
				3 => 0, 
				0 => ((BattleWorldSnapshot)(snapshot)).SceneRoundFeature((round - (1))), 
				2 => ((DungeonComponent)(dungeonComp)).GetRoundFeature((round)), 
				_ => ((DungeonComponent)(cultivationDungeon)).GetRoundFeature((round)), 
			};
		}

		private static bool HasExplosiveIntel(bool useCultivationIntel, DungeonComponent cultivationDungeon, DungeonComponent dungeonComp, bool inBattleScene, BattleWorldSnapshot snapshot, int round, int officialRound, int featureId)
		{
			int num;
			if (featureId != 0)
			{
				if (!inBattleScene || snapshot == null)
				{
					goto IL_0080;
				}
				num = 2;
			}
			else
			{
				num = 3;
			}
			goto IL_000b;
			IL_0080:
			if (!useCultivationIntel)
			{
				goto IL_00af;
			}
			if (snapshot != null)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_0134;
			IL_0134:
			num = 9;
			goto IL_000b;
			IL_00af:
			num = ((dungeonComp != null) ? 0 : 1);
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 9:
					return ((DungeonComponent)(cultivationDungeon)).IsExplosionPointVisibleByIntel((round));
				case 7:
					return (byte)(1) != 0;
				case 2:
					break;
				case 1:
					return (byte)(0) != 0;
				case 5:
					goto IL_00d0;
				case 0:
					goto IL_00d8;
				case 6:
					goto end_IL_000b;
				case 4:
					return ((DungeonComponent)(dungeonComp)).IsRoundFeatureUnlock((1)) | inBattleScene;
				default:
					return (byte)(0) != 0;
				case 8:
					return ((DungeonComponent)(dungeonComp)).IsRoundFeatureUnlock((round));
				}
				if (((BattleWorldSnapshot)(snapshot)).InBattle)
				{
					num = 5;
					continue;
				}
				goto IL_0080;
				IL_00d8:
				num = ((round == (1)) ? 4 : 8);
				continue;
				IL_00d0:
				if (round <= officialRound)
				{
					num = 7;
					continue;
				}
				goto IL_0080;
				continue;
				end_IL_000b:
				break;
			}
			if (((BattleWorldSnapshot)(snapshot)).InBattle)
			{
				goto IL_00af;
			}
			goto IL_0134;
		}
	}
}
