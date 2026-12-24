namespace VGame.YIUI.BoardEditorPanel
{
	public sealed class StrategyDetailsTips : StrategyDetailsTipsBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass18_0
		{
			public DragItemSlot slotItem;

			public StrategyDetailsTips <>4__this;

			internal void <Init>b__0(DragItem item)
			{
				((StrategyDetailsTips)(<>4__this)).PreviewTacticSwap((DragItem)(item), (DragItemSlot)(slotItem));
			}

			internal void <Init>b__1(DragItem item)
			{
				((StrategyDetailsTips)(<>4__this)).PreviewTacticSwap((DragItem)(item), (DragItemSlot)(slotItem));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CloseAnime>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StrategyDetailsTips <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StrategyDetailsTips strategyDetailsTips = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							((Behaviour)(((StrategyDetailsTipsBase)(strategyDetailsTips)).u_ComStrategyDetailsTipsAnimator)).enabled = (((byte)(1))) != 0;
							eTTask = ((ETTask)(((Animator)(((StrategyDetailsTipsBase)(strategyDetailsTips)).u_ComStrategyDetailsTipsAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("Hide"))), (1913848805), (1908845755), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0115;
						default:
							strategyDetailsTips._tacticInputEnabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							((StrategyDetailsTips)(strategyDetailsTips)).CancelTacticDrag();
							if (strategyDetailsTips._tacticRefreshPending)
							{
								num2 = 2;
								continue;
							}
							goto IL_015c;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0115;
						case 2:
							((StrategyDetailsTips)(strategyDetailsTips)).FreshTacticList();
							goto IL_015c;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								((Behaviour)(((StrategyDetailsTipsBase)(strategyDetailsTips)).u_ComStrategyDetailsTipsAnimator)).enabled = (((byte)(0))) != 0;
								break;
							}
							IL_0115:
							num2 = 4;
							continue;
							IL_015c:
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
		private struct <ResumeTacticInputAfterEnable>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StrategyDetailsTips <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StrategyDetailsTips strategyDetailsTips = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 6 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0118;
						case 7:
							((ETTask)(eTTask)).GetResult();
							if ((UnityEngine.Object)(strategyDetailsTips.OwnerGameObject) != (UnityEngine.Object)(null))
							{
								num2 = 1;
								continue;
							}
							break;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							((StrategyDetailsTips)(strategyDetailsTips)).ResumeTacticInput();
							break;
						case 2:
							if ((UnityEngine.Object)(strategyDetailsTips._tacticDragOwner) != (UnityEngine.Object)(null))
							{
								num2 = 0;
								continue;
							}
							break;
						case 4:
							if (!strategyDetailsTips._tacticInputEnabled)
							{
								num2 = 2;
								continue;
							}
							break;
						case 1:
							if (((GameObject)(strategyDetailsTips.OwnerGameObject)).activeInHierarchy)
							{
								num2 = 4;
								continue;
							}
							break;
						case 6:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0118;
							}
							IL_0118:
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
		private struct <ShowAnime>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StrategyDetailsTips <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StrategyDetailsTips strategyDetailsTips = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((StrategyDetailsTips)(strategyDetailsTips)).ResumeTacticInput();
							((Behaviour)(((StrategyDetailsTipsBase)(strategyDetailsTips)).u_ComStrategyDetailsTipsAnimator)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
							eTTask = ((ETTask)(((Animator)(((StrategyDetailsTipsBase)(strategyDetailsTips)).u_ComStrategyDetailsTipsAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("Show"))), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_012f;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012f;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								((Behaviour)(((StrategyDetailsTipsBase)(strategyDetailsTips)).u_ComStrategyDetailsTipsAnimator)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
								break;
							}
							IL_012f:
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

		protected int teamId;

		protected BoardData curBoardData;

		protected TeamSaveData curSaveData;

		protected BattleBuildConf curBattleConf;

		protected TeamPresetComponent presetSys;

		protected BoardViewItem curBoardView;

		protected List<DragItemSlot> tacticSlot = new List<DragItemSlot>();

		private Action<Item_Tactic> _onItemRefresh;

		private DragItem _tacticDragOwner;

		private bool _tacticInputEnabled = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		private bool _tacticOrderChanged;

		private bool _tacticRefreshPending;

		public System.Action OnTacticOrderChanged;

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					_tacticInputEnabled = (byte)(1) != 0;
					return;
				default:
					num = ((UnityEngine.Object)(_tacticDragOwner) == (UnityEngine.Object)(null) ? 1 : 0);
					break;
				case 0:
					((ETTask)(((StrategyDetailsTips)(this)).ResumeTacticInputAfterEnable())).Coroutine();
					return;
				}
			}
		}

		protected override void OnDisable()
		{
			DragItem dragItem = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((DragItem)(dragItem)).CancelPointerGesture();
					return;
				}
				_tacticInputEnabled = (byte)(0) != 0;
				DragItem tacticDragOwner = _tacticDragOwner;
				if ((object)tacticDragOwner == null)
				{
					dragItem = tacticDragOwner;
					num = 2;
				}
				else
				{
					dragItem = tacticDragOwner;
					num = 1;
				}
			}
		}

		protected override void OnDestroy()
		{
		}

		public void Init(BoardData boardData, BattleBuildConf battleConf, TeamSaveData saveData, int team, Action<Item_Tactic> onItemRefresh = null, BoardViewItem boradView = null)
		{
			switch (0)
			{
			default:
			{
				((StrategyDetailsTips)(this)).CancelTacticDrag();
				presetSys = ((Entity)(YIUIComponent.ClientScene)).GetComponent<TeamPresetComponent>();
				teamId = team;
				curBoardData = boardData;
				curBattleConf = battleConf;
				curSaveData = saveData;
				_onItemRefresh = onItemRefresh;
				curBoardView = boradView;
				tacticSlot.Clear();
				tacticSlot.Add(((StrategyDetailsTipsBase)(this)).u_ComSlot1DragItemSlot);
				tacticSlot.Add(((StrategyDetailsTipsBase)(this)).u_ComSlot2DragItemSlot);
				tacticSlot.Add(((StrategyDetailsTipsBase)(this)).u_ComSlot3DragItemSlot);
				tacticSlot.Add(((StrategyDetailsTipsBase)(this)).u_ComSlot4DragItemSlot);
				List<DragItemSlot>.Enumerator enumerator = tacticSlot.GetEnumerator();
				int num;
				try
				{
					<>c__DisplayClass18_0 obj = default;
					while (true)
					{
						IL_0250:
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								obj = new <>c__DisplayClass18_0();
								obj.<>4__this = this;
								obj.slotItem = enumerator.Current;
								if ((UnityEngine.Object)(obj.slotItem.curItem) == (UnityEngine.Object)(null))
								{
									num = 3;
									continue;
								}
								goto IL_0130;
							case 2:
								break;
							case 3:
							{
								Item_Tactic item_Tactic = YIUIFactory.Instantiate<Item_Tactic>((RectTransform)((RectTransform)((UnityEngine.Component)(obj.slotItem)).transform));
								DragItem dragItem = ((GameObject)(item_Tactic.OwnerGameObject)).AddComponent<DragItem>();
								dragItem.StartDragSound = 30068;
								dragItem.Group = obj.slotItem.Group;
								dragItem.MoveX = (byte)(0) != 0;
								((DragItem)(dragItem)).CanBeginPointerGesture = (Func<bool>)((Func<bool>)(() =>
								{
									int num2 = 2;
									while (true)
									{
										switch (num2)
										{
										default:
											num2 = (_tacticInputEnabled ? 1 : 0);
											break;
										case 1:
											return (UnityEngine.Object)(_tacticDragOwner) == (UnityEngine.Object)(null);
										case 0:
											return (byte)(0) != 0;
										}
									}
								}));
								dragItem.DrageArea = ((GameObject)(OwnerGameObject)).transform as RectTransform;
								((Item_Tactic)(item_Tactic)).BindTipsDrag((DragItem)(dragItem));
								((DragItemSlot)(obj.slotItem)).SetItemInSlot((DragItem)(dragItem));
								goto IL_0130;
							}
							case 0:
								{
									if (!enumerator.MoveNext())
									{
										goto end_IL_00e1;
									}
									num = 1;
									continue;
								}
								IL_0130:
								num = 2;
								continue;
							}
							((UnityEventBase)(((DragItemSlot)(obj.slotItem)).OnItemMoveInRange)).RemoveAllListeners();
							((UnityEvent<DragItem>)(((DragItemSlot)(obj.slotItem)).OnItemMoveInRange)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(obj.<Init>b__0)));
							((UnityEventBase)(((DragItemSlot)(obj.slotItem)).OnItemReleaseInRange)).RemoveAllListeners();
							((UnityEvent<DragItem>)(((DragItemSlot)(obj.slotItem)).OnItemReleaseInRange)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(obj.<Init>b__1)));
							((UnityEventBase)(((DragItem)(obj.slotItem.curItem)).OnPointUp)).RemoveAllListeners();
							((UnityEvent<DragItem>)(((DragItem)(obj.slotItem.curItem)).OnPointUp)).AddListener((UnityAction<DragItem>)((UnityAction<DragItem>)((DragItem Ditem) =>
							{
								((StrategyDetailsTips)(this)).OnPointUp((DragItem)(Ditem));
							})));
							((UnityEventBase)(((DragItem)(obj.slotItem.curItem)).OnPointDown)).RemoveAllListeners();
							((UnityEvent<DragItem>)(((DragItem)(obj.slotItem.curItem)).OnPointDown)).AddListener((UnityAction<DragItem>)((UnityAction<DragItem>)((DragItem Ditem) =>
							{
								((StrategyDetailsTips)(this)).OnPointDown((DragItem)(Ditem));
							})));
							goto IL_0250;
							continue;
							end_IL_00e1:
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
				num = 2;
								goto __obf_state_923_0;
				__obf_state_923_default:
					if (_tacticRefreshPending)
					{
						goto __obf_state_923_0;
					}
					goto IL_039d;
				__obf_state_923_0:
					((StrategyDetailsTips)(this)).FreshTacticList();
					goto IL_039d;
				__obf_state_923_1:
					{
						_tacticInputEnabled = (byte)(1) != 0;
						return;
					}
				IL_039d:
					goto __obf_state_923_1;


			}
			}
		}

		[AsyncStateMachine(typeof(<ShowAnime>d__19))]
		public unsafe ETTask ShowAnime()
		{
			<ShowAnime>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ResumeTacticInputAfterEnable>d__20))]
		private unsafe ETTask ResumeTacticInputAfterEnable()
		{
			<ResumeTacticInputAfterEnable>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ResumeTacticInput()
		{
						goto __obf_state_924_default;
			__obf_state_924_default:
				((StrategyDetailsTips)(this)).CancelTacticDrag();
				if (_tacticRefreshPending)
				{
					goto __obf_state_924_2;
				}
				goto IL_001a;
			__obf_state_924_2:
				((StrategyDetailsTips)(this)).FreshTacticList();
				goto IL_001a;
			__obf_state_924_0:
				{
					_tacticInputEnabled = (byte)(1) != 0;
					return;
				}
			IL_001a:
				goto __obf_state_924_0;


		}

		[AsyncStateMachine(typeof(<CloseAnime>d__22))]
		public unsafe ETTask CloseAnime()
		{
			<CloseAnime>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private bool TryLiveTeam(out BattleWorldSnapshot snapshot, out BattleWorldTeam worldTeam)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 1:
					num2 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((teamId));
					num = ((num2 >= 0) ? 3 : 4);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					if (teamId == 0)
					{
						goto IL_008c;
					}
					num = 1;
					break;
				default:
				{
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((440483026));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					snapshot = battleWorldSnapshot;
					worldTeam = default;
					if (snapshot != null)
					{
						num = 5;
						break;
					}
					goto IL_008c;
				}
				case 3:
					{
						worldTeam = ((BattleWorldSnapshot)(snapshot)).TeamAt((num2));
						return (byte)(1) != 0;
					}
					IL_008c:
					num = 0;
					break;
				}
			}
		}

		public void FreshDate()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					_tacticRefreshPending = (byte)(1) != 0;
					return;
				default:
					((StrategyDetailsTips)(this)).FreshCharacterList();
					num = ((UnityEngine.Object)(_tacticDragOwner) != (UnityEngine.Object)(null) ? 2 : 1);
					break;
				case 1:
					((StrategyDetailsTips)(this)).FreshTacticList();
					return;
				}
			}
		}

		private unsafe void FreshTacticList()
		{
			int num = 8;
			Item_Tactic item_Tactic = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			BattleWorldTeam battleWorldTeam = default;
			int num3 = default;
			Action<Item_Tactic> action2 = default;
			Action<Item_Tactic> action = default;
			bool flag = default;
			int num2 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 30:
					((GameObject)(item_Tactic.OwnerGameObject)).SetActive((((byte)(1))) != 0);
					goto IL_0218;
				case 0:
				{
					((Item_Tactic)(item_Tactic)).SetData((((BattleWorldSnapshot)(battleWorldSnapshot)).TacticInfoAt((battleWorldTeam.TacticStart + num3))), (BattleBuildConf)(curBattleConf));
					Action<Item_Tactic> onItemRefresh2 = _onItemRefresh;
					if (onItemRefresh2 == null)
					{
						action2 = onItemRefresh2;
						num = 24;
					}
					else
					{
						action2 = onItemRefresh2;
						num = 26;
					}
					break;
				}
				case 14:
					if (!((GameObject)(item_Tactic.OwnerGameObject)).activeSelf)
					{
						num = 5;
						break;
					}
					goto IL_05f1;
				case 28:
					if (num3 >= 3)
					{
						if (battleWorldSnapshot != null)
						{
							num = 10;
							break;
						}
						goto IL_05cf;
					}
					if (battleWorldSnapshot != null)
					{
						num = 18;
						break;
					}
					goto IL_0262;
				case 6:
					((Item_Tactic)(item_Tactic)).SetData((curBattleConf.BackUpTactic[0]), (BattleBuildConf)(curBattleConf));
					goto case 17;
				case 26:
					action2(item_Tactic);
					goto case 17;
				case 37:
					((GameObject)(item_Tactic.OwnerGameObject)).SetActive((((byte)(1))) != 0);
					goto IL_05fd;
				case 17:
				case 24:
					num = 15;
					break;
				case 15:
					num3 += 1;
					goto IL_031c;
				case 1:
					if (curBattleConf != null)
					{
						num = 25;
						break;
					}
					goto case 17;
				case 33:
					action(item_Tactic);
					goto case 17;
				case 18:
					if (num3 < battleWorldTeam.TacticCount)
					{
						num = 34;
						break;
					}
					goto IL_0262;
				case 27:
					((GameObject)(item_Tactic.OwnerGameObject)).SetActive((((byte)(0))) != 0);
					goto case 17;
				case 5:
					((GameObject)(item_Tactic.OwnerGameObject)).SetActive((((byte)(1))) != 0);
					goto IL_05f1;
				case 7:
					((Item_Tactic)(item_Tactic)).SetData((curBattleConf.Tactic[num3]), (BattleBuildConf)(curBattleConf));
					goto case 17;
				case 10:
					if (battleWorldTeam.BackUpTacticCount > 0)
					{
						num = 22;
						break;
					}
					goto IL_05cf;
				case 2:
					((GameObject)(item_Tactic.OwnerGameObject)).SetActive((((byte)(0))) != 0);
					goto case 17;
				case 19:
					if (!((GameObject)(item_Tactic.OwnerGameObject)).activeSelf)
					{
						num = 30;
						break;
					}
					goto IL_0218;
				case 12:
					((GameObject)(item_Tactic.OwnerGameObject)).SetActive((((byte)(0))) != 0);
					Log.Error((string)("策略卡总数错误"));
					goto case 17;
				default:
					_tacticRefreshPending = (byte)(0) != 0;
					if (teamId != 0)
					{
						num = 31;
						break;
					}
					goto IL_020c;
				case 25:
					num = ((curBattleConf.Tactic.Count <= num3) ? 12 : 19);
					break;
				case 29:
					num = ((curBattleConf.BackUpTactic.Count <= 0) ? 13 : 14);
					break;
				case 13:
					((GameObject)(item_Tactic.OwnerGameObject)).SetActive((((byte)(0))) != 0);
					Log.Error((string)("策略卡总数错误"));
					goto case 17;
				case 31:
					if (curBoardData == null)
					{
						num = 21;
						break;
					}
					goto IL_020c;
				case 21:
					num4 = ((curSaveData == null) ? 1 : 0);
					goto IL_0651;
				case 9:
					((GameObject)(item_Tactic.OwnerGameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_0645;
				case 4:
					num4 = 0;
					goto IL_0651;
				case 3:
					item_Tactic = YIUIFactory.GetOrCreateCommon<Item_Tactic>((GameObject)(((UnityEngine.Component)(tacticSlot[num3].curItem)).gameObject));
					num = ((!flag) ? 16 : 28);
					break;
				case 11:
					if (curBattleConf != null)
					{
						num = 29;
						break;
					}
					goto case 17;
				case 36:
				{
					((Item_Tactic)(item_Tactic)).SetData((((BattleWorldSnapshot)(battleWorldSnapshot)).TacticInfoAt((battleWorldTeam.BackUpTacticStart))), (BattleBuildConf)(curBattleConf));
					Action<Item_Tactic> onItemRefresh = _onItemRefresh;
					if (onItemRefresh == null)
					{
						action = onItemRefresh;
						num = 17;
					}
					else
					{
						action = onItemRefresh;
						num = 33;
					}
					break;
				}
				case 35:
					flag = ((StrategyDetailsTips)(this)).TryLiveTeam(out battleWorldSnapshot, out battleWorldTeam);
					goto IL_0459;
				case 34:
					if (!((GameObject)(item_Tactic.OwnerGameObject)).activeSelf)
					{
						num = 37;
						break;
					}
					goto IL_05fd;
				case 16:
					num = ((num3 < 3) ? 1 : 11);
					break;
				case 20:
					num3 = 0;
					goto IL_031c;
				case 32:
					if (num3 < tacticSlot.Count)
					{
						num = 3;
						break;
					}
					return;
				case 22:
					if (!((GameObject)(item_Tactic.OwnerGameObject)).activeSelf)
					{
						num = 9;
						break;
					}
					goto IL_0645;
				case 23:
					{
						flag = (byte)num2 != 0;
						battleWorldSnapshot = null;
						battleWorldTeam = default;
						if (flag)
						{
							num = 35;
							break;
						}
						goto IL_0459;
					}
					IL_05cf:
					num = 27;
					break;
					IL_0459:
					num = 20;
					break;
					IL_031c:
					num = 32;
					break;
					IL_05fd:
					num = 0;
					break;
					IL_0645:
					num = 36;
					break;
					IL_0651:
					num2 = num4;
					num = 23;
					break;
					IL_0218:
					num = 7;
					break;
					IL_0262:
					num = 2;
					break;
					IL_020c:
					num = 4;
					break;
					IL_05f1:
					num = 6;
					break;
				}
			}
		}

		private void OnPointDown(DragItem item)
		{
			_tacticDragOwner = item;
			Item_Tactic item_Tactic = YIUIFactory.GetOrCreateCommon<Item_Tactic>((GameObject)(((UnityEngine.Component)(item)).gameObject));
			((Item_Tactic)(item_Tactic)).SetData((item_Tactic.tacticData), (BattleBuildConf)(curBattleConf));
			((Item_Tactic)(item_Tactic)).ShowTips((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0);
		}

		private void OnPointUp(DragItem item)
		{
						goto __obf_state_925_default;
			__obf_state_925_0:
				_tacticOrderChanged = (byte)(0) != 0;
				((StrategyDetailsTips)(this)).SaveTacticOrder();
				goto IL_0057;
			__obf_state_925_4:
				if (_tacticRefreshPending)
				{
					goto __obf_state_925_3;
				}
				return;
			__obf_state_925_3:
				((StrategyDetailsTips)(this)).FreshTacticList();
				return;
			__obf_state_925_default:
				if ((UnityEngine.Object)(_tacticDragOwner) != (UnityEngine.Object)(item))
				{
					return;
				}
				goto __obf_state_925_2;
			__obf_state_925_2:
				{
					_tacticDragOwner = null;
					((Item_Tactic)(YIUIFactory.GetOrCreateCommon<Item_Tactic>((GameObject)(((UnityEngine.Component)(item)).gameObject)))).OnTipsPointUp();
					if (_tacticOrderChanged)
					{
						goto __obf_state_925_0;
					}
					goto IL_0057;
				}
			IL_0057:
				goto __obf_state_925_4;


		}

		private void CancelTacticDrag()
		{
			int num = 1;
			DragItem tacticDragOwner = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					_tacticOrderChanged = (byte)(0) != 0;
					_tacticRefreshPending = (byte)(1) != 0;
					goto IL_002e;
				case 3:
					_tacticDragOwner = null;
					((DragItem)(tacticDragOwner)).CancelPointerGesture();
					((DragItemSlot)(tacticDragOwner.curSlot)).ItemReturnToSlot();
					if (_tacticOrderChanged)
					{
						num = 0;
						break;
					}
					goto IL_002e;
				default:
					tacticDragOwner = _tacticDragOwner;
					if ((UnityEngine.Object)(tacticDragOwner) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_002e;
				case 2:
					{
						List<DragItemSlot>.Enumerator enumerator = tacticSlot.GetEnumerator();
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
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 0;
										continue;
									}
									break;
								}
								((Item_Tactic)(YIUIFactory.GetOrCreateCommon<Item_Tactic>((GameObject)(((UnityEngine.Component)(enumerator.Current.curItem)).gameObject)))).CloseTips();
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
					IL_002e:
					num = 2;
					break;
				}
			}
		}

		private void PreviewTacticSwap(DragItem item, DragItemSlot slot)
		{
						goto __obf_state_926_default;
			__obf_state_926_1:
				if (((GameObject)(((UnityEngine.Component)(slot.curItem)).gameObject)).activeSelf)
				{
					goto __obf_state_926_3;
				}
				return;
			__obf_state_926_2:
				if (slot.bCanReleaseItem)
				{
					goto __obf_state_926_1;
				}
				return;
			__obf_state_926_default:
				if (!(UnityEngine.Object)(_tacticDragOwner) != (UnityEngine.Object)(item))
				{
					goto __obf_state_926_2;
				}
				return;
			__obf_state_926_3:
				{
					Transform transform = ((UnityEngine.Component)(item)).transform;
					Transform transform2 = ((Transform)(transform)).parent;
					Vector3 vector = ((Transform)(transform)).position;
					((DragItemSlot)(slot)).SetItemInSlot((DragItem)(item));
					((Transform)(transform)).SetParent((Transform)(transform2), (((byte)(0))) != 0);
					((Transform)(transform)).position = (vector);
					_tacticOrderChanged = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				}


		}

		private unsafe void SaveTacticOrder()
		{
			switch (0)
			{
			default:
			{
				List<int> list = default;
				VGame.Core.Pool.PooledObject<List<int>> pooledObject = VGame.Core.Pool.ListPool<int>.Get(out list);
				try
				{
					int num = 2;
					int num2 = default;
					int num4 = default;
					Item_Tactic item_Tactic2 = default;
					System.Action action = default;
					int num8 = default;
					int num9 = default;
					int num20 = default;
					int num18 = default;
					int num16 = default;
					Scene scene2 = default;
					bool flag = default;
					int num14 = default;
					Item_Tactic item_Tactic = default;
					BattleWorldSnapshot battleWorldSnapshot2 = default;
					BattleWorldTeam battleWorldTeam2 = default;
					int num13 = default;
					int num12 = default;
					int num15 = default;
					int num5 = default;
					int num6 = default;
					while (true)
					{
						int num19;
						int num7;
						int num3;
						int num10;
						int num11;
						switch (num)
						{
						case 23:
							num2 = 0;
							goto IL_051d;
						case 15:
						{
							Item_Tactic item_Tactic3 = YIUIFactory.GetOrCreateCommon<Item_Tactic>((GameObject)(((UnityEngine.Component)(((StrategyDetailsTipsBase)(this)).u_ComSlot4DragItemSlot.curItem)).gameObject));
							curBattleConf.BackUpTactic[ExprUtility.Multiply((-1691519837), (0))] = item_Tactic3.tacticData;
							goto IL_04ec;
						}
						default:
							num4 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_04a6;
						case 33:
							curBattleConf.Tactic[num4] = item_Tactic2.tacticData;
							goto IL_00c5;
						case 31:
							num4 += 1;
							goto IL_04a6;
						case 1:
							if (curBattleConf.BackUpTactic.Count > ExprUtility.Multiply((-1691519837), (0)))
							{
								num = 15;
								break;
							}
							goto IL_04ec;
						case 0:
							num = ((curBoardData != null) ? 1 : 22);
							break;
						case 16:
							num19 = 0;
							goto IL_06d6;
						case 3:
							action();
							return;
						case 28:
						{
							curBoardData.TacticList.Clear();
							curBoardData.TacticList.AddRange(list);
							BoardData boardData = curBoardData;
							TraceRt.ViewEnter((ExprUtility.Add((-431019856), (922468903))));
							((BoardData)(boardData)).FreashSaveData();
							TraceRt.ViewExit();
							System.Action onTacticOrderChanged = OnTacticOrderChanged;
							if (onTacticOrderChanged == null)
							{
								action = onTacticOrderChanged;
								num = 11;
							}
							else
							{
								action = onTacticOrderChanged;
								num = 3;
							}
							break;
						}
						case 7:
							if (num2 >= tacticSlot.Count)
							{
								return;
							}
							num = 32;
							break;
						case 30:
						{
							bool flag2 = ((num8 < 3) ? 1 : 0) == 0;
							if (!flag2)
							{
								num9 = (flag2 ? 1 : 0);
								num = 18;
							}
							else
							{
								num9 = (flag2 ? 1 : 0);
								num = 6;
							}
							break;
						}
						case 8:
							if (num20 < num18)
							{
								num16 = num8;
							}
							num = 24;
							break;
						case 4:
						{
							TeamSaveData teamSaveData = curSaveData;
							int selectBoardIdx = curSaveData.selectBoardIdx;
							List<int> list3 = list;
							TraceRt.ViewEnter((483339230));
							((TeamSaveData)(teamSaveData)).FreshTacticList((selectBoardIdx), (List<int>)(list3));
							TraceRt.ViewExit();
							return;
						}
						case 19:
						{
							Scene scene3 = scene2;
							int num21 = teamId;
							bool flag3 = flag;
							int num22 = num14;
							TacticInfo tacticInfo = new TacticInfo
							{
								type = item_Tactic.tacticData.type,
								idx = item_Tactic.tacticData.idx
							};
							bool flag4 = num2 == num16;
							TraceRt.ViewEnter((143783208));
							BattleAPI.SetTactic((Scene)(scene3), (num21), ((flag3 ? ((byte)1) : ((byte)0))) != 0, (num22), (tacticInfo), ((flag4 ? ((byte)1) : ((byte)0))) != 0);
							TraceRt.ViewExit();
							goto IL_01c8;
						}
						case 27:
							if (((StrategyDetailsTips)(this)).TryLiveTeam(out battleWorldSnapshot2, out battleWorldTeam2))
							{
								num = 29;
								break;
							}
							return;
						case 29:
							scene2 = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
							num = (((BattleWorldSnapshot)(battleWorldSnapshot2)).InBattle ? 9 : 14);
							break;
						case 5:
							num = ((num8 < tacticSlot.Count) ? 30 : 23);
							break;
						case 11:
							return;
						case 12:
						{
							int num17 = num13;
							num18 = num12;
							if (num17 == 0)
							{
								num19 = num8;
								goto IL_06d6;
							}
							num = 16;
							break;
						}
						case 13:
							num7 = 0;
							goto IL_06f2;
						case 21:
							item_Tactic2 = YIUIFactory.GetOrCreateCommon<Item_Tactic>((GameObject)(((UnityEngine.Component)(tacticSlot[num4].curItem)).gameObject));
							list.Add(item_Tactic2.tacticData.idx);
							if (curBoardData != null)
							{
								num = 33;
								break;
							}
							goto IL_00c5;
						case 14:
							num16 = -1;
							num8 = 0;
							goto IL_04d4;
						case 20:
							num = ((num4 >= 3) ? 0 : 21);
							break;
						case 26:
							num3 = battleWorldTeam2.TacticCount;
							goto IL_06e4;
						case 24:
							num8 = ExprUtility.Add((num8), (1));
							goto IL_04d4;
						case 17:
							num14 = num15;
							if (num14 < num5)
							{
								num = 19;
								break;
							}
							goto IL_01c8;
						case 22:
							num = ((curSaveData == null) ? 27 : 4);
							break;
						case 6:
							num10 = num9;
							num11 = battleWorldTeam2.BackUpTacticCount;
							goto IL_06c6;
						case 18:
							num10 = num9;
							num11 = battleWorldTeam2.TacticCount;
							goto IL_06c6;
						case 25:
							num5 = num6;
							if (!flag)
							{
								num7 = num2;
								goto IL_06f2;
							}
							num = 13;
							break;
						case 10:
							num2 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_051d;
						case 32:
							item_Tactic = YIUIFactory.GetOrCreateCommon<Item_Tactic>((GameObject)(((UnityEngine.Component)(tacticSlot[num2].curItem)).gameObject));
							flag = ((num2 < 3) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
							if (flag)
							{
								num3 = battleWorldTeam2.BackUpTacticCount;
								goto IL_06e4;
							}
							num = 26;
							break;
						case 9:
							{
								Scene scene = scene2;
								BattleWorldSnapshot battleWorldSnapshot = battleWorldSnapshot2;
								BattleWorldTeam battleWorldTeam = battleWorldTeam2;
								List<int> list2 = list;
								TraceRt.ViewEnter((180656818));
								BattleAPI.PostMidfieldTacticOrder((Scene)(scene), (BattleWorldSnapshot)(battleWorldSnapshot), (battleWorldTeam), (List<int>)(list2));
								TraceRt.ViewExit();
								return;
							}
							IL_051d:
							num = 7;
							break;
							IL_06c6:
							num12 = num11;
							num13 = num10;
							num = 12;
							break;
							IL_00c5:
							num = 31;
							break;
							IL_06e4:
							num6 = num3;
							num = 25;
							break;
							IL_04a6:
							num = 20;
							break;
							IL_04d4:
							num = 5;
							break;
							IL_06f2:
							num15 = num7;
							num = 17;
							break;
							IL_06d6:
							num20 = num19;
							num = 8;
							break;
							IL_04ec:
							num = 28;
							break;
							IL_01c8:
							num = 10;
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public void EnableDragTips(bool enable)
		{
			((GameObject)(((UnityEngine.Component)(((StrategyDetailsTipsBase)(this)).u_ComTxt_SubTitleTextMeshProUGUI)).gameObject)).SetActive(((enable ? ((byte)1) : ((byte)0))) != 0);
		}

		public void EnableSplitLine(bool enable)
		{
			((GameObject)(((UnityEngine.Component)(((StrategyDetailsTipsBase)(this)).u_ComImg_LineRectTransform)).gameObject)).SetActive(((enable ? ((byte)1) : ((byte)0))) != 0);
		}

		public unsafe void FreshCharacterList()
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, ChessSaveInfo> dictionary = default;
				VGame.Core.Pool.PooledObject<Dictionary<int, ChessSaveInfo>> pooledObject = VGame.Core.Pool.DictionaryPool<int, ChessSaveInfo>.Get(out dictionary);
				try
				{
					int num = 2;
					int num4 = default;
					DragItemGroup dragItemGroup = default;
					int num3 = default;
					int num2 = default;
					TeamAttrBuildReult teamAttrBuildReult = default;
					while (true)
					{
						switch (num)
						{
						case 9:
							num = ((num4 < ((Transform)(((StrategyDetailsTipsBase)(this)).u_ComIdxRootRectTransform)).childCount) ? 5 : 8);
							continue;
						default:
						{
							BoardData boardData = curBoardData;
							Dictionary<int, ChessSaveInfo> dictionary2 = dictionary;
							TraceRt.ViewEnter((96480643));
							((BoardData)(boardData)).GetAllCharacterList((Dictionary<int, ChessSaveInfo>)(dictionary2));
							TraceRt.ViewExit();
							num4 = dictionary.Count;
							goto IL_043f;
						}
						case 5:
							((GameObject)(((UnityEngine.Component)(((Transform)(((StrategyDetailsTipsBase)(this)).u_ComIdxRootRectTransform)).GetChild((num4)))).gameObject)).SetActive((((byte)(0))) != 0);
							num4 += 1;
							goto IL_043f;
						case 8:
						{
							dragItemGroup = ((UnityEngine.Component)(((StrategyDetailsTipsBase)(this)).u_ComIdxRootRectTransform)).GetComponent<DragItemGroup>();
							num3 = ExprUtility.Multiply((-1691519837), (0));
							num2 = 0;
							TeamPresetComponent teamPresetComponent = presetSys;
							BattleBuildConf battleBuildConf = curBattleConf;
							TraceRt.ViewEnter((224446567));
							TeamAttrBuildReult teamAttrBuildReult2 = BattleAPI.GetAttrData((TeamPresetComponent)(teamPresetComponent), (BattleBuildConf)(battleBuildConf));
							TraceRt.ViewExit();
							teamAttrBuildReult = teamAttrBuildReult2;
							goto IL_0463;
						}
						case 0:
							num3 += 1;
							goto IL_0463;
						case 6:
							if (num2 >= dictionary.Count)
							{
								return;
							}
							num = 7;
							continue;
						case 1:
						{
							GameObject gameObject = UnityEngine.Object.Instantiate((GameObject)(((UnityEngine.Component)(((StrategyDetailsTipsBase)(this)).u_ComMemberSlotRectTransform)).gameObject), (Transform)(((StrategyDetailsTipsBase)(this)).u_ComIdxRootRectTransform));
							((Transform)(((GameObject)(gameObject)).transform)).SetAsLastSibling();
							DragItemSlot dragItemSlot2 = ((UnityEngine.Component)(((GameObject)(gameObject)).transform)).GetOrAddComponent<DragItemSlot>();
							Item_ChatererSeqCard item_ChatererSeqCard = YIUIFactory.Instantiate<Item_ChatererSeqCard>((RectTransform)(((GameObject)(gameObject)).transform as RectTransform));
							GameObject ownerGameObject = item_ChatererSeqCard.OwnerGameObject;
							((Transform)(((GameObject)(ownerGameObject)).transform)).SetAsLastSibling();
							DragItem dragItem = ((UnityEngine.Component)(((GameObject)(ownerGameObject)).transform)).GetOrAddComponent<DragItem>();
							dragItem.bCanDrag = (byte)(1) != 0;
							dragItem.StartDragSound = 30073;
							dragItem.MoveX = (byte)(0) != 0;
							dragItem.MoveY = (byte)(1) != 0;
							dragItem.curSlot = dragItemSlot2;
							dragItem.Group = dragItemGroup;
							dragItem.DrageArea = ((StrategyDetailsTipsBase)(this)).u_ComIdxRootRectTransform;
							dragItem.extraObj = item_ChatererSeqCard;
							((UnityEventBase)(((DragItem)(dragItem)).OnPointUp)).RemoveAllListeners();
							((UnityEvent<DragItem>)(((DragItem)(dragItem)).OnPointUp)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(OnTeamMemberPointUp)));
							dragItemSlot2.curItem = dragItem;
							dragItemSlot2.Group = dragItemGroup;
							dragItemSlot2.SlotArea = ((UnityEngine.Component)(dragItemSlot2)).transform as RectTransform;
							dragItemSlot2.ItemSlot = ((GameObject)(gameObject)).transform as RectTransform;
							dragItemSlot2.ViewPort = ((UnityEngine.Component)(dragItemGroup)).transform as RectTransform;
							((UnityEventBase)(((DragItemSlot)(dragItemSlot2)).OnItemMoveInRange)).RemoveAllListeners();
							((UnityEventBase)(((DragItemSlot)(dragItemSlot2)).OnItemReleaseInRange)).RemoveAllListeners();
							((UnityEvent<DragItem>)(((DragItemSlot)(dragItemSlot2)).OnItemMoveInRange)).AddListener((UnityAction<DragItem>)((UnityAction<DragItem>)((DragItem Ditem) =>
							{
								((StrategyDetailsTips)(this)).OnTeamMemberMoveInRange((DragItem)(Ditem), (DragItemSlot)(dragItemSlot2));
							})));
							((UnityEvent<DragItem>)(((DragItemSlot)(dragItemSlot2)).OnItemReleaseInRange)).AddListener((UnityAction<DragItem>)((UnityAction<DragItem>)((DragItem Ditem) =>
							{
								((StrategyDetailsTips)(this)).OnTeamMemberMoveInRange((DragItem)(Ditem), (DragItemSlot)(dragItemSlot2));
							})));
							break;
						}
						case 7:
							if (dictionary.ContainsKey(num3))
							{
								num = 3;
								continue;
							}
							goto IL_0457;
						case 3:
							if (num2 >= ((Transform)(((StrategyDetailsTipsBase)(this)).u_ComIdxRootRectTransform)).childCount)
							{
								num = 1;
								continue;
							}
							break;
						case 4:
							{
								DragItemSlot dragItemSlot = ((UnityEngine.Component)(((Transform)(((StrategyDetailsTipsBase)(this)).u_ComIdxRootRectTransform)).GetChild((num2)))).GetComponent<DragItemSlot>();
								((GameObject)(((UnityEngine.Component)(dragItemSlot)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								((Item_ChatererSeqCard)(dragItemSlot.curItem.extraObj as Item_ChatererSeqCard)).SetInfo((num3), (dictionary[num3]), (TeamSaveData)(curBoardData.parent), (teamAttrBuildReult));
								num2 += 1;
								goto IL_0457;
							}
							IL_043f:
							num = 9;
							continue;
							IL_0457:
							num = 0;
							continue;
							IL_0463:
							num = 6;
							continue;
						}
						num = 4;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private unsafe void OnTeamMemberPointUp(DragItem dragItem)
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, int> dictionary = default;
				VGame.Core.Pool.PooledObject<Dictionary<int, int>> pooledObject = VGame.Core.Pool.DictionaryPool<int, int>.Get(out dictionary);
				try
				{
					int num = 6;
					int num2 = default;
					DragItemSlot dragItemSlot = default;
					while (true)
					{
						switch (num)
						{
						case 3:
						{
							TeamSaveData teamSaveData = curSaveData;
							int selectBoardIdx = curSaveData.selectBoardIdx;
							Dictionary<int, int> dictionary2 = dictionary;
							TraceRt.ViewEnter((388216034));
							((TeamSaveData)(teamSaveData)).FreshTeamIdx((selectBoardIdx), (Dictionary<int, int>)(dictionary2));
							TraceRt.ViewExit();
							return;
						}
						case 1:
							num = ((curSaveData != null) ? 3 : 4);
							break;
						default:
							num2 = 0;
							goto IL_00ac;
						case 0:
							dragItemSlot = ((UnityEngine.Component)(((Transform)(((StrategyDetailsTipsBase)(this)).u_ComIdxRootRectTransform)).GetChild((num2)))).GetComponent<DragItemSlot>();
							if (((GameObject)(((UnityEngine.Component)(dragItemSlot)).gameObject)).activeSelf)
							{
								num = 2;
								break;
							}
							goto IL_0159;
						case 2:
						{
							int id = (dragItemSlot.curItem.extraObj as Item_ChatererSeqCard).Chess.id;
							dictionary[id] = num2 + ExprUtility.Xor((-2097817526), (-2097817525));
							num2 += 1;
							goto IL_00ac;
						}
						case 5:
							if (num2 < ((Transform)(((StrategyDetailsTipsBase)(this)).u_ComIdxRootRectTransform)).childCount)
							{
								num = 0;
								break;
							}
							goto IL_0159;
						case 4:
							{
								((BoardViewItem)(curBoardView)).FreshCharacterChessIdx((Dictionary<int, int>)(dictionary));
								return;
							}
							IL_0159:
							num = 1;
							break;
							IL_00ac:
							num = 5;
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private void OnTeamMemberMoveInRange(DragItem item, DragItemSlot slot)
		{
			int num = ((Transform)(((UnityEngine.Component)(item.curSlot)).transform)).GetSiblingIndex();
			int num2 = ((Transform)(((UnityEngine.Component)(slot)).transform)).GetSiblingIndex();
			((Transform)(((UnityEngine.Component)(item.curSlot)).transform)).SetSiblingIndex((num2));
			((Transform)(((UnityEngine.Component)(slot)).transform)).SetSiblingIndex((num));
		}
	}
}
