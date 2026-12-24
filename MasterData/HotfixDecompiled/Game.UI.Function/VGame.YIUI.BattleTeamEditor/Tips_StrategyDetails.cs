namespace VGame.YIUI.BattleTeamEditor
{
	public sealed class Tips_StrategyDetails : Tips_StrategyDetailsBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass24_0
		{
			public int slotIdx;

			public Tips_StrategyDetails <>4__this;

			internal void <BindTacticSlotListeners>b__0(DragItem dItem)
			{
				((Tips_StrategyDetails)(<>4__this)).OnReleaseInTacticSlot((DragItem)(dItem), (slotIdx));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CloseAnime>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Tips_StrategyDetails <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Tips_StrategyDetails tips_StrategyDetails = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016c;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							((Behaviour)(((Tips_StrategyDetailsBase)(tips_StrategyDetails)).u_ComTips_StrategyDetailsAnimator)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
							eTTask = ((ETTask)(((Animator)(((Tips_StrategyDetailsBase)(tips_StrategyDetails)).u_ComTips_StrategyDetailsAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("Hide"))), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_016c;
						default:
							if ((UnityEngine.Object)(((Tips_StrategyDetailsBase)(tips_StrategyDetails)).u_ComTips_StrategyDetailsAnimator) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 1;
							continue;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((Behaviour)(((Tips_StrategyDetailsBase)(tips_StrategyDetails)).u_ComTips_StrategyDetailsAnimator)).enabled = (((byte)(0))) != 0;
								break;
							}
							IL_016c:
							num2 = 2;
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
		private struct <CreateTacticSlotItemAsync>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DragItemSlot slotItem;

			public Tips_StrategyDetails <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Tips_StrategyDetails tips_StrategyDetails = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 4);
					ETTask<Item_Tactic> eTTask = default;
					Item_Tactic item_Tactic = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask<Item_Tactic>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0093;
						case 1:
							UnityEngine.Object.Destroy((UnityEngine.Object)(item_Tactic.OwnerGameObject));
							break;
						case 3:
							if ((UnityEngine.Object)(tips_StrategyDetails.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 7;
							continue;
						case 6:
							num2 = ((!(UnityEngine.Object)(slotItem.curItem) != (UnityEngine.Object)(null)) ? 0 : 1);
							continue;
						case 7:
							if ((UnityEngine.Object)(slotItem) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 6;
							continue;
						case 5:
							item_Tactic = ((ETTask<Item_Tactic>)(eTTask)).GetResult();
							if (item_Tactic == null)
							{
								break;
							}
							num2 = 3;
							continue;
						default:
							eTTask = ((ETTask<Item_Tactic>)(YIUIFactory.InstantiateAsync<Item_Tactic>((RectTransform)((RectTransform)((UnityEngine.Component)(slotItem)).transform)))).GetAwaiter();
							if (!((ETTask<Item_Tactic>)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0093;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							{
								DragItem dragItem = ((GameObject)(item_Tactic.OwnerGameObject)).AddComponent<DragItem>();
								dragItem.StartDragSound = 30068;
								dragItem.Group = slotItem.Group;
								dragItem.MoveX = (byte)(0) != 0;
								dragItem.DrageArea = ((GameObject)(tips_StrategyDetails.OwnerGameObject)).transform as RectTransform;
								((Item_Tactic)(item_Tactic)).BindTipsDrag((DragItem)(dragItem));
								((DragItemSlot)(slotItem)).SetItemInSlot((DragItem)(dragItem));
								break;
							}
							IL_0093:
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
		private struct <EnsureTacticSlotItemsAsync>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Tips_StrategyDetails <>4__this;

			private object <>u__1;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__tasks>5__2;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Tips_StrategyDetails tips_StrategyDetails = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 2);
					ETTask eTTask = default;
					List<ETTask> list = default;
					DragItemSlot dragItemSlot = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							if (((Tips_StrategyDetails)(tips_StrategyDetails)).HasAllSlotItems())
							{
								goto end_IL_0034;
							}
							num2 = 7;
							continue;
						case 3:
							if (ET.Singleton<TimerComponent>.Instance == null)
							{
								goto end_IL_0034;
							}
							num2 = 9;
							continue;
						case 6:
							num2 = (tips_StrategyDetails._creatingSlotItems ? 1 : 0);
							continue;
						case 9:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0144;
						default:
							if (num == ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								break;
							}
							goto IL_0096;
						case 7:
							tips_StrategyDetails._creatingSlotItems = (byte)(1) != 0;
							break;
						case 8:
							((ETTask)(eTTask)).GetResult();
							goto IL_0096;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							if ((UnityEngine.Object)(tips_StrategyDetails.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								goto end_IL_0034;
							}
							num2 = 3;
							continue;
						case 2:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0144;
							}
							IL_0096:
							num2 = 6;
							continue;
							IL_0144:
							num2 = 8;
							continue;
						}
						try
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num != (1))
									{
										goto IL_022a;
									}
									break;
								case 0:
									<__tasks>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
									break;
								}
								break;
								IL_022a:
								num2 = 0;
							}
							try
							{
								num2 = 7;
								while (true)
								{
									switch (num2)
									{
									case 5:
										if (!(UnityEngine.Object)(dragItemSlot.curItem) != (UnityEngine.Object)(null))
										{
											num2 = 11;
											break;
										}
										goto IL_030f;
									case 8:
										((ETTask)(eTTask)).GetResult();
										goto end_IL_024f;
									case 3:
										dragItemSlot = tips_StrategyDetails._tacticSlot[num3];
										if (!(UnityEngine.Object)(dragItemSlot) == (UnityEngine.Object)(null))
										{
											num2 = 5;
											break;
										}
										goto IL_030f;
									case 6:
										num2 = ((num3 < tips_StrategyDetails._tacticSlot.Count) ? 3 : 9);
										break;
									case 11:
										list.Add(((Tips_StrategyDetails)(tips_StrategyDetails)).CreateTacticSlotItemAsync((DragItemSlot)(dragItemSlot)));
										goto IL_030f;
									default:
										num2 = ((num == (1)) ? 2 : 10);
										break;
									case 0:
										num = (<>1__state = 1);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
										return;
									case 9:
										if (list.Count > ExprUtility.Multiply((-1691519837), (0)))
										{
											num2 = 1;
											break;
										}
										goto end_IL_024f;
									case 10:
										num3 = 0;
										goto IL_03d2;
									case 1:
										eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 0;
											break;
										}
										goto IL_0393;
									case 2:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_0393;
									case 4:
										{
											num3 += ExprUtility.Xor((-2097817526), (-2097817525));
											goto IL_03d2;
										}
										IL_0393:
										num2 = 8;
										break;
										IL_03d2:
										num2 = 6;
										break;
										IL_030f:
										num2 = 4;
										break;
									}
									continue;
									end_IL_024f:
									break;
								}
							}
							finally
							{
								num2 = 1;
								while (true)
								{
									switch (num2)
									{
									default:
										if (num < 0)
										{
											goto IL_04a3;
										}
										break;
									case 0:
										((IDisposable)<__tasks>5__2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
									break;
									IL_04a3:
									num2 = 0;
								}
							}
							switch (0)
							{
							default:
								<__tasks>5__2 = default;
								break;
							}
						}
						finally
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num < 0)
									{
										goto IL_0526;
									}
									break;
								case 1:
									tips_StrategyDetails._creatingSlotItems = (byte)(0) != 0;
									break;
								}
								break;
								IL_0526:
								num2 = 1;
							}
						}
						break;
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
		private struct <Init>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Tips_StrategyDetails <>4__this;

			public int teamId;

			public BoardData boardData;

			public BattleBuildConf battleConf;

			public TeamSaveData saveData;

			public Action<Item_Tactic> onItemRefresh;

			private int <version>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Tips_StrategyDetails tips_StrategyDetails = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							if ((UnityEngine.Object)(tips_StrategyDetails.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 1;
							continue;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0058;
						default:
							<version>5__2 = (tips_StrategyDetails._initVersion += 1);
							tips_StrategyDetails._teamId = teamId;
							tips_StrategyDetails._curBoardData = boardData;
							tips_StrategyDetails._curBattleConf = battleConf;
							tips_StrategyDetails._curSaveData = saveData;
							tips_StrategyDetails._onItemRefresh = onItemRefresh;
							tips_StrategyDetails._tacticSlot.Clear();
							tips_StrategyDetails._tacticSlot.Add(((Tips_StrategyDetailsBase)(tips_StrategyDetails)).u_ComSlot1DragItemSlot);
							tips_StrategyDetails._tacticSlot.Add(((Tips_StrategyDetailsBase)(tips_StrategyDetails)).u_ComSlot2DragItemSlot);
							tips_StrategyDetails._tacticSlot.Add(((Tips_StrategyDetailsBase)(tips_StrategyDetails)).u_ComSlot3DragItemSlot);
							tips_StrategyDetails._tacticSlot.Add(((Tips_StrategyDetailsBase)(tips_StrategyDetails)).u_ComSlot4DragItemSlot);
							eTTask = ((ETTask)(((Tips_StrategyDetails)(tips_StrategyDetails)).EnsureTacticSlotItemsAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0058;
						case 3:
							((ETTask)(eTTask)).GetResult();
							if (<version>5__2 != tips_StrategyDetails._initVersion)
							{
								break;
							}
							num2 = 4;
							continue;
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((Tips_StrategyDetails)(tips_StrategyDetails)).BindTacticSlotListeners();
								break;
							}
							IL_0058:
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
		private struct <ReturnTipsHomeNextFrame>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int version;

			public Tips_StrategyDetails <>4__this;

			public DragItem item;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Tips_StrategyDetails tips_StrategyDetails = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 10);
					RectTransform rectTransform = default;
					object obj2 = default;
					Item_Tactic item_Tactic = default;
					ETTask eTTask = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 9:
							rectTransform = (RectTransform)obj2;
							if (item_Tactic != null)
							{
								num2 = 0;
								continue;
							}
							break;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0174;
						case 6:
							if (!((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).activeSelf)
							{
								num2 = 12;
								continue;
							}
							goto IL_00e1;
						case 12:
							((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							goto IL_00e1;
						default:
							if (ET.Singleton<TimerComponent>.Instance == null)
							{
								break;
							}
							num2 = 8;
							continue;
						case 0:
							if (!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
							{
								num2 = 6;
								continue;
							}
							break;
						case 5:
							obj = ((Item_TacticBase)(item_Tactic)).u_ComTips_PreStrategy_InfoRectTransform;
							goto IL_02a0;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 11:
							if ((UnityEngine.Object)(item) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 2;
							continue;
						case 3:
							((ETTask)(eTTask)).GetResult();
							if (version == tips_StrategyDetails._tipsRestoreVersion)
							{
								num2 = 11;
								continue;
							}
							break;
						case 2:
							item_Tactic = YIUIFactory.GetOrCreateCommon<Item_Tactic>((GameObject)(((UnityEngine.Component)(item)).gameObject));
							if (item_Tactic == null)
							{
								obj = null;
								goto IL_02a0;
							}
							num2 = 5;
							continue;
						case 8:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0174;
						case 7:
							{
								((Item_Tactic)(item_Tactic)).CloseTips();
								break;
							}
							IL_0174:
							num2 = 3;
							continue;
							IL_00e1:
							num2 = 7;
							continue;
							IL_02a0:
							obj2 = obj;
							num2 = 9;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ShowAnime>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Tips_StrategyDetails <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Tips_StrategyDetails tips_StrategyDetails = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if ((UnityEngine.Object)(((Tips_StrategyDetailsBase)(tips_StrategyDetails)).u_ComTips_StrategyDetailsAnimator) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 1;
							continue;
						case 1:
							((Behaviour)(((Tips_StrategyDetailsBase)(tips_StrategyDetails)).u_ComTips_StrategyDetailsAnimator)).enabled = (((byte)(1))) != 0;
							eTTask = ((ETTask)(((Animator)(((Tips_StrategyDetailsBase)(tips_StrategyDetails)).u_ComTips_StrategyDetailsAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("Show"))), (1913848805), (1908845755), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0169;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0169;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((Behaviour)(((Tips_StrategyDetailsBase)(tips_StrategyDetails)).u_ComTips_StrategyDetailsAnimator)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
								break;
							}
							IL_0169:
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

		private const int Play_ui_battle_move_card_drag = 30068;

		private int _teamId;

		private BoardData _curBoardData;

		private TeamSaveData _curSaveData;

		private BattleBuildConf _curBattleConf;

		private readonly List<DragItemSlot> _tacticSlot = new List<DragItemSlot>(4);

		private Action<Item_Tactic> _onItemRefresh;

		private int _initVersion;

		private bool _creatingSlotItems;

		private DragItem _draggingItem;

		private int _tipsRestoreVersion;

		public System.Action OnTacticOrderChanged;

		internal bool ExpandFeatureTipsRight { get; set; }

		protected override void Initialize()
		{
						goto __obf_state_965_default;
			__obf_state_965_default:
				if ((UnityEngine.Object)(((Tips_StrategyDetailsBase)(this)).u_ComTips_StrategyDetailsAnimator) != (UnityEngine.Object)(null))
				{
					goto __obf_state_965_2;
				}
				goto IL_0034;
			__obf_state_965_2:
				((Behaviour)(((Tips_StrategyDetailsBase)(this)).u_ComTips_StrategyDetailsAnimator)).enabled = (((byte)(0))) != 0;
				goto IL_0034;
			__obf_state_965_1:
				{
					((GameObject)(OwnerGameObject)).SetActive((((byte)(0))) != 0);
					return;
				}
			IL_0034:
				goto __obf_state_965_1;


		}

		protected override void OnEnable()
		{
			DragItem draggingItem = default;
						goto __obf_state_966_default;
			__obf_state_966_1:
				_draggingItem = null;
				if ((UnityEngine.Object)(draggingItem.curSlot) != (UnityEngine.Object)(null))
				{
					goto __obf_state_966_0;
				}
				return;
			__obf_state_966_0:
				((DragItemSlot)(draggingItem.curSlot)).ItemReturnToSlot();
				return;
			__obf_state_966_default:
				draggingItem = _draggingItem;
				if (!(UnityEngine.Object)(draggingItem) == (UnityEngine.Object)(null))
				{
					goto __obf_state_966_1;
				}
				return;


		}

		protected override void OnDisable()
		{
			int num = 0;
			DragItem draggingItem = default;
			Item_Tactic item_Tactic2 = default;
			RectTransform rectTransform = default;
			object obj = default;
			DragItem dragItem = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 10:
				{
					Item_Tactic item_Tactic = YIUIFactory.GetOrCreateCommon<Item_Tactic>((GameObject)(((UnityEngine.Component)(draggingItem)).gameObject));
					if (item_Tactic == null)
					{
						item_Tactic2 = item_Tactic;
						num = 8;
					}
					else
					{
						item_Tactic2 = item_Tactic;
						num = 4;
					}
					continue;
				}
				case 4:
					obj2 = ((Item_TacticBase)(item_Tactic2)).u_ComTips_PreStrategy_InfoRectTransform;
					goto IL_0177;
				case 3:
					((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_012a;
				case 8:
					obj2 = null;
					goto IL_0177;
				case 1:
					if (((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).activeSelf)
					{
						num = 3;
						continue;
					}
					goto IL_012a;
				case 9:
					num = 2;
					continue;
				case 5:
					rectTransform = (RectTransform)obj;
					if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					goto IL_012a;
				case 2:
					if ((UnityEngine.Object)(draggingItem) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 10;
					continue;
				case 6:
					((DragItem)(dragItem)).CancelPointerGesture();
					goto case 9;
				case 7:
					{
						((ETTask)(((Tips_StrategyDetails)(this)).ReturnTipsHomeNextFrame((DragItem)(draggingItem), (_tipsRestoreVersion += 1)))).Coroutine();
						return;
					}
					IL_0177:
					obj = obj2;
					num = 5;
					continue;
					IL_012a:
					num = 7;
					continue;
				}
				draggingItem = _draggingItem;
				DragItem draggingItem2 = _draggingItem;
				if ((object)draggingItem2 == null)
				{
					dragItem = draggingItem2;
					num = 9;
				}
				else
				{
					dragItem = draggingItem2;
					num = 6;
				}
			}
		}

		protected override void OnDestroy()
		{
			OnTacticOrderChanged = null;
			_onItemRefresh = null;
			_creatingSlotItems = (byte)(0) != 0;
			_initVersion += ExprUtility.Xor((-2097817526), (-2097817525));
			_draggingItem = null;
			_tipsRestoreVersion += ExprUtility.Xor((-2097817526), (-2097817525));
			_tacticSlot.Clear();
		}

		[AsyncStateMachine(typeof(<Init>d__20))]
		public unsafe ETTask Init(BoardData boardData, BattleBuildConf battleConf, TeamSaveData saveData, int teamId, Action<Item_Tactic> onItemRefresh = null)
		{
			<Init>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.boardData = boardData;
			obj.battleConf = battleConf;
			obj.saveData = saveData;
			obj.teamId = teamId;
			obj.onItemRefresh = onItemRefresh;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnsureTacticSlotItemsAsync>d__21))]
		private unsafe ETTask EnsureTacticSlotItemsAsync()
		{
			<EnsureTacticSlotItemsAsync>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private bool HasAllSlotItems()
		{
			int num = 5;
			DragItemSlot dragItemSlot = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					dragItemSlot = _tacticSlot[num2];
					if ((UnityEngine.Object)(dragItemSlot) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_005a;
				case 2:
					return (byte)(0) != 0;
				case 3:
					if ((UnityEngine.Object)(dragItemSlot.curItem) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_005a;
				case 4:
					num2 += 1;
					goto IL_0076;
				case 0:
					num = ((num2 < _tacticSlot.Count) ? 6 : 1);
					break;
				default:
					num2 = 0;
					goto IL_0076;
				case 1:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0076:
					num = 0;
					break;
					IL_005a:
					num = 4;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<CreateTacticSlotItemAsync>d__23))]
		private unsafe ETTask CreateTacticSlotItemAsync(DragItemSlot slotItem)
		{
			<CreateTacticSlotItemAsync>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.slotItem = slotItem;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void BindTacticSlotListeners()
		{
			int num = 4;
			<>c__DisplayClass24_0 obj = default;
			DragItemSlot dragItemSlot = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					obj = new <>c__DisplayClass24_0();
					obj.<>4__this = this;
					dragItemSlot = _tacticSlot[num2];
					if (!(UnityEngine.Object)(dragItemSlot) == (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					goto IL_0050;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				default:
					num2 = 0;
					break;
				case 1:
					((UnityEventBase)(((DragItem)(dragItemSlot.curItem)).OnPointUp)).RemoveAllListeners();
					((UnityEvent<DragItem>)(((DragItem)(dragItemSlot.curItem)).OnPointUp)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(OnPointUp)));
					((UnityEventBase)(((DragItem)(dragItemSlot.curItem)).OnPointDown)).RemoveAllListeners();
					((UnityEvent<DragItem>)(((DragItem)(dragItemSlot.curItem)).OnPointDown)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(OnPointDown)));
					goto IL_0050;
				case 2:
					obj.slotIdx = num2;
					((UnityEventBase)(((DragItemSlot)(dragItemSlot)).OnItemReleaseInRange)).RemoveAllListeners();
					((UnityEvent<DragItem>)(((DragItemSlot)(dragItemSlot)).OnItemReleaseInRange)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(obj.<BindTacticSlotListeners>b__0)));
					if ((UnityEngine.Object)(dragItemSlot.curItem) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					goto IL_0050;
				case 0:
					{
						if (num2 < _tacticSlot.Count)
						{
							num = 3;
							continue;
						}
						return;
					}
					IL_0050:
					num = 5;
					continue;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<ShowAnime>d__25))]
		public unsafe ETTask ShowAnime()
		{
			<ShowAnime>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<CloseAnime>d__26))]
		public unsafe ETTask CloseAnime()
		{
			<CloseAnime>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void FreshDate()
		{
			int num = 4;
			Item_Tactic item_Tactic = default;
			int num2 = default;
			DragItemSlot dragItemSlot = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					((Tips_StrategyDetails)(this)).BindConfTactic((Item_Tactic)(item_Tactic), (num2));
					goto IL_006b;
				default:
					num2 = 0;
					goto IL_002e;
				case 3:
					num2 += 1;
					goto IL_002e;
				case 0:
					dragItemSlot = _tacticSlot[num2];
					obj = dragItemSlot?.curItem;
					num = 5;
					break;
				case 6:
					item_Tactic = YIUIFactory.GetOrCreateCommon<Item_Tactic>((GameObject)(((UnityEngine.Component)(dragItemSlot.curItem)).gameObject));
					num = ((_teamId == 0) ? 7 : 1);
					break;
				case 2:
					if (num2 >= _tacticSlot.Count)
					{
						return;
					}
					num = 0;
					break;
				case 1:
					((Tips_StrategyDetails)(this)).BindTeamTactic((Item_Tactic)(item_Tactic), (num2));
					goto IL_006b;
				case 5:
					{
						if (!(UnityEngine.Object)(obj) == (UnityEngine.Object)(null))
						{
							num = 6;
							break;
						}
						goto IL_006b;
					}
					IL_006b:
					num = 3;
					break;
					IL_002e:
					num = 2;
					break;
				}
			}
		}

		public void EnableDragTips(bool enable)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Tips_StrategyDetailsBase)(this)).u_ComTxt_SubTitleTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((GameObject)(((UnityEngine.Component)(((Tips_StrategyDetailsBase)(this)).u_ComTxt_SubTitleTextMeshProUGUI)).gameObject)).SetActive(((enable ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		public void EnableSplitLine(bool enable)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((GameObject)(((UnityEngine.Component)(((Tips_StrategyDetailsBase)(this)).u_ComImg_LineRectTransform)).gameObject)).SetActive(((enable ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				if ((UnityEngine.Object)(((Tips_StrategyDetailsBase)(this)).u_ComImg_LineRectTransform) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public DragItemSlot[] GetTacticSlots()
		{
			DragItemSlot[] array = new DragItemSlot[ExprUtility.Add((2018297415), (-2018297411))];
			array[ExprUtility.Multiply((-1691519837), (0))] = ((Tips_StrategyDetailsBase)(this)).u_ComSlot1DragItemSlot;
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((Tips_StrategyDetailsBase)(this)).u_ComSlot2DragItemSlot;
			array[2] = ((Tips_StrategyDetailsBase)(this)).u_ComSlot3DragItemSlot;
			array[3] = ((Tips_StrategyDetailsBase)(this)).u_ComSlot4DragItemSlot;
			return array;
		}

		private unsafe void BindTeamTactic(Item_Tactic spt, int i)
		{
			int num = 10;
			BattleWorldSnapshot battleWorldSnapshot = default;
			BattleWorldTeam battleWorldTeam = default;
			Action<Item_Tactic> action2 = default;
			Action<Item_Tactic> action = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((236866791));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					num = ((!YIUI_BattleTeamEditorComponentSystem.TryGetTeam((BattleWorldSnapshot)(battleWorldSnapshot), (_teamId), out battleWorldTeam)) ? 13 : 11);
					break;
				}
				case 2:
					num = ((battleWorldTeam.TacticCount > i) ? 0 : 12);
					break;
				case 1:
					((GameObject)(spt.OwnerGameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_01f6;
				case 14:
					action2(spt);
					return;
				case 12:
					((GameObject)(spt.OwnerGameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 6:
					return;
				case 5:
				{
					((Item_Tactic)(spt)).SetData((((BattleWorldSnapshot)(battleWorldSnapshot)).TacticInfoAt((ExprUtility.Add((battleWorldTeam.TacticStart), (i))))), (BattleBuildConf)(_curBattleConf));
					Action<Item_Tactic> onItemRefresh = _onItemRefresh;
					if (onItemRefresh == null)
					{
						action = onItemRefresh;
						num = 6;
					}
					else
					{
						action = onItemRefresh;
						num = 3;
					}
					break;
				}
				case 13:
					((GameObject)(spt.OwnerGameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 11:
					num = ((i < 3) ? 2 : 15);
					break;
				case 8:
					if (!((GameObject)(spt.OwnerGameObject)).activeSelf)
					{
						num = 1;
						break;
					}
					goto IL_01f6;
				case 3:
					action(spt);
					return;
				case 0:
					if (!((GameObject)(spt.OwnerGameObject)).activeSelf)
					{
						num = 4;
						break;
					}
					goto IL_01c4;
				case 9:
					return;
				case 7:
				{
					((Item_Tactic)(spt)).SetData((((BattleWorldSnapshot)(battleWorldSnapshot)).TacticInfoAt((battleWorldTeam.BackUpTacticStart))), (BattleBuildConf)(_curBattleConf));
					Action<Item_Tactic> onItemRefresh2 = _onItemRefresh;
					if (onItemRefresh2 == null)
					{
						action2 = onItemRefresh2;
						num = 9;
					}
					else
					{
						action2 = onItemRefresh2;
						num = 14;
					}
					break;
				}
				case 4:
					((GameObject)(spt.OwnerGameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_01c4;
				case 15:
					num = ((battleWorldTeam.BackUpTacticCount > 0) ? 8 : 16);
					break;
				case 16:
					{
						((GameObject)(spt.OwnerGameObject)).SetActive((((byte)(0))) != 0);
						return;
					}
					IL_01c4:
					num = 5;
					break;
					IL_01f6:
					num = 7;
					break;
				}
			}
		}

		private void BindConfTactic(Item_Tactic spt, int i)
		{
			int num = 10;
			Action<Item_Tactic> action = default;
			Action<Item_Tactic> action2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return;
				case 13:
					num = ((_curBattleConf.BackUpTactic.Count <= 0) ? 0 : 3);
					break;
				case 9:
					((GameObject)(spt.OwnerGameObject)).SetActive((((byte)(1))) != 0);
					goto IL_027a;
				case 1:
					action(spt);
					return;
				case 3:
					if (!((GameObject)(spt.OwnerGameObject)).activeSelf)
					{
						num = 8;
						break;
					}
					goto IL_00c3;
				case 4:
					((GameObject)(spt.OwnerGameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 8:
					((GameObject)(spt.OwnerGameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_00c3;
				case 7:
					if (!((GameObject)(spt.OwnerGameObject)).activeSelf)
					{
						num = 9;
						break;
					}
					goto IL_027a;
				case 14:
				{
					((Item_Tactic)(spt)).SetData((_curBattleConf.Tactic[i]), (BattleBuildConf)(_curBattleConf));
					Action<Item_Tactic> onItemRefresh2 = _onItemRefresh;
					if (onItemRefresh2 == null)
					{
						action2 = onItemRefresh2;
						num = 15;
					}
					else
					{
						action2 = onItemRefresh2;
						num = 6;
					}
					break;
				}
				default:
					num = ((_curBattleConf != null) ? 2 : 4);
					break;
				case 16:
					((GameObject)(spt.OwnerGameObject)).SetActive((((byte)(0))) != 0);
					Log.Error((string)("策略卡总数错误"));
					return;
				case 2:
					num = ((i >= 3) ? 13 : 11);
					break;
				case 11:
					num = ((_curBattleConf.Tactic.Count <= i) ? 16 : 7);
					break;
				case 6:
					action2(spt);
					return;
				case 12:
				{
					((Item_Tactic)(spt)).SetData((_curBattleConf.BackUpTactic[0]), (BattleBuildConf)(_curBattleConf));
					Action<Item_Tactic> onItemRefresh = _onItemRefresh;
					if (onItemRefresh == null)
					{
						action = onItemRefresh;
						num = 5;
					}
					else
					{
						action = onItemRefresh;
						num = 1;
					}
					break;
				}
				case 15:
					return;
				case 0:
					{
						((GameObject)(spt.OwnerGameObject)).SetActive((((byte)(0))) != 0);
						Log.Error((string)("策略卡总数错误"));
						return;
					}
					IL_027a:
					num = 14;
					break;
					IL_00c3:
					num = 12;
					break;
				}
			}
		}

		private void OnPointDown(DragItem item)
		{
			_draggingItem = item;
			Item_Tactic item_Tactic = YIUIFactory.GetOrCreateCommon<Item_Tactic>((GameObject)(((UnityEngine.Component)(item)).gameObject));
			((Item_Tactic)(item_Tactic)).SetData((item_Tactic.tacticData), (BattleBuildConf)(_curBattleConf));
			((Item_Tactic)(item_Tactic)).ShowTips((((byte)(1))) != 0, ((((Tips_StrategyDetails)(this)).ExpandFeatureTipsRight ? ((byte)1) : ((byte)0))) != 0);
		}

		[AsyncStateMachine(typeof(<ReturnTipsHomeNextFrame>d__34))]
		private unsafe ETTask ReturnTipsHomeNextFrame(DragItem item, int version)
		{
			<ReturnTipsHomeNextFrame>d__34 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.item = item;
			obj.version = version;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnPointUp(DragItem item)
		{
						goto __obf_state_967_default;
			__obf_state_967_0:
				_draggingItem = null;
				goto IL_001a;
			__obf_state_967_default:
				if ((UnityEngine.Object)(_draggingItem) == (UnityEngine.Object)(item))
				{
					goto __obf_state_967_0;
				}
				goto IL_001a;
			__obf_state_967_1:
				{
					((Item_Tactic)(YIUIFactory.GetOrCreateCommon<Item_Tactic>((GameObject)(((UnityEngine.Component)(item)).gameObject)))).OnTipsPointUp();
					return;
				}
			IL_001a:
				goto __obf_state_967_1;


		}

		private unsafe void OnReleaseInTacticSlot(DragItem item, int idx)
		{
			switch (0)
			{
			default:
			{
				((DragItemSlot)(_tacticSlot[idx])).SetItemInSlot((DragItem)(item));
				List<int> list = default;
				VGame.Core.Pool.PooledObject<List<int>> pooledObject = VGame.Core.Pool.ListPool<int>.Get(out list);
				try
				{
					int num = 16;
					DragItemSlot dragItemSlot2 = default;
					Scene scene = default;
					int num2 = default;
					TacticInfo tacticInfo = default;
					bool flag = default;
					System.Action action = default;
					BattleWorldSnapshot battleWorldSnapshot2 = default;
					BattleWorldTeam battleWorldTeam = default;
					DragItem curItem = default;
					object obj2 = default;
					int num5 = default;
					int num4 = default;
					int num3 = default;
					while (true)
					{
						object obj;
						switch (num)
						{
						case 24:
						{
							TeamSaveData curSaveData = _curSaveData;
							int selectBoardIdx = _curSaveData.selectBoardIdx;
							List<int> list3 = list;
							TraceRt.ViewEnter((0x44326F15 ^ 1326432023));
							((TeamSaveData)(curSaveData)).FreshTacticList((selectBoardIdx), (List<int>)(list3));
							TraceRt.ViewExit();
							return;
						}
						case 13:
							obj = dragItemSlot2.curItem;
							break;
						case 9:
						{
							Scene scene5 = scene;
							int teamId2 = _teamId;
							int num8 = ExprUtility.Multiply((-1691519837), (0));
							int num9 = num2;
							TacticInfo tacticInfo3 = tacticInfo;
							bool flag3 = flag;
							TraceRt.ViewEnter((54953690));
							BattleAPI.SetTactic((Scene)(scene5), (teamId2), (((byte)num8)) != 0, (num9), (tacticInfo3), ((flag3 ? ((byte)1) : ((byte)0))) != 0);
							TraceRt.ViewExit();
							goto IL_05b5;
						}
						case 14:
						{
							_curBoardData.TacticList.Clear();
							_curBoardData.TacticList.AddRange(list);
							BoardData curBoardData = _curBoardData;
							TraceRt.ViewEnter((39505900));
							((BoardData)(curBoardData)).FreashSaveData();
							TraceRt.ViewExit();
							System.Action onTacticOrderChanged = OnTacticOrderChanged;
							if (onTacticOrderChanged == null)
							{
								action = onTacticOrderChanged;
								num = 19;
							}
							else
							{
								action = onTacticOrderChanged;
								num = 17;
							}
							continue;
						}
						case 32:
						{
							Scene scene3 = scene;
							BattleWorldSnapshot battleWorldSnapshot3 = battleWorldSnapshot2;
							BattleWorldTeam battleWorldTeam2 = battleWorldTeam;
							List<int> list2 = list;
							TraceRt.ViewEnter((102298928));
							BattleAPI.PostMidfieldTacticOrder((Scene)(scene3), (BattleWorldSnapshot)(battleWorldSnapshot3), (battleWorldTeam2), (List<int>)(list2));
							TraceRt.ViewExit();
							return;
						}
						case 22:
							obj = null;
							break;
						case 23:
							curItem = _tacticSlot[num2].curItem;
							if (!(UnityEngine.Object)(curItem) == (UnityEngine.Object)(null))
							{
								num = 3;
								continue;
							}
							goto IL_05b5;
						case 7:
							if (!(UnityEngine.Object)(obj2) == (UnityEngine.Object)(null))
							{
								num = 4;
								continue;
							}
							goto IL_035b;
						case 6:
							num2 += 1;
							goto IL_0336;
						case 25:
						{
							Item_Tactic item_Tactic2 = YIUIFactory.GetOrCreateCommon<Item_Tactic>((GameObject)(((UnityEngine.Component)(_tacticSlot[num5].curItem)).gameObject));
							list.Add(item_Tactic2.tacticData.idx);
							num5 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0406;
						}
						case 0:
							if (num4 < 0)
							{
								return;
							}
							num = 18;
							continue;
						case 2:
							if (battleWorldTeam.BackUpTacticCount > 0)
							{
								num = 1;
								continue;
							}
							goto IL_05b5;
						case 20:
							num = ((num5 < 3) ? 25 : 33);
							continue;
						case 11:
						{
							DragItemSlot dragItemSlot = _tacticSlot[num3];
							if ((object)dragItemSlot == null)
							{
								dragItemSlot2 = dragItemSlot;
								num = 22;
							}
							else
							{
								dragItemSlot2 = dragItemSlot;
								num = 13;
							}
							continue;
						}
						case 19:
							return;
						case 5:
							num = (((BattleWorldSnapshot)(battleWorldSnapshot2)).InBattle ? 32 : 26);
							continue;
						case 33:
							num = ((_curBoardData == null) ? 30 : 14);
							continue;
						case 26:
							num4 = -1;
							num3 = 0;
							goto IL_0693;
						case 31:
							if (battleWorldTeam.BackUpTacticCount > 0)
							{
								num4 = num3;
							}
							goto IL_035b;
						case 12:
							num4 = num3;
							goto IL_035b;
						case 28:
							if (num2 < battleWorldTeam.TacticCount)
							{
								num = 9;
								continue;
							}
							goto IL_05b5;
						case 17:
							action();
							return;
						case 29:
							num3 += 1;
							goto IL_0693;
						case 4:
							num = ((num3 < 3) ? 27 : 31);
							continue;
						case 21:
							if (_teamId == 0)
							{
								return;
							}
							num = 10;
							continue;
						default:
							num5 = 0;
							goto IL_0406;
						case 27:
							if (num3 < battleWorldTeam.TacticCount)
							{
								num = 12;
								continue;
							}
							goto IL_035b;
						case 1:
						{
							Scene scene4 = scene;
							int teamId = _teamId;
							int num6 = 1;
							int num7 = 0;
							TacticInfo tacticInfo2 = tacticInfo;
							bool flag2 = flag;
							TraceRt.ViewEnter((ExprUtility.Xor((1626130210), (1834195515))));
							BattleAPI.SetTactic((Scene)(scene4), (teamId), (((byte)num6)) != 0, (num7), (tacticInfo2), ((flag2 ? ((byte)1) : ((byte)0))) != 0);
							TraceRt.ViewExit();
							goto IL_05b5;
						}
						case 30:
							num = ((_curSaveData == null) ? 21 : 24);
							continue;
						case 8:
							if (num2 >= _tacticSlot.Count)
							{
								return;
							}
							num = 23;
							continue;
						case 15:
							num = ((num3 < _tacticSlot.Count) ? 11 : 0);
							continue;
						case 3:
						{
							Item_Tactic item_Tactic = YIUIFactory.GetOrCreateCommon<Item_Tactic>((GameObject)(((UnityEngine.Component)(curItem)).gameObject));
							tacticInfo = new TacticInfo
							{
								type = item_Tactic.tacticData.type,
								idx = item_Tactic.tacticData.idx
							};
							flag = num2 == num4;
							num = ((num2 < 3) ? 28 : 2);
							continue;
						}
						case 10:
						{
							scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
							Scene scene2 = scene;
							TraceRt.ViewEnter((84955888));
							BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene2));
							TraceRt.ViewExit();
							battleWorldSnapshot2 = battleWorldSnapshot;
							if (!YIUI_BattleTeamEditorComponentSystem.TryGetTeam((BattleWorldSnapshot)(battleWorldSnapshot2), (_teamId), out battleWorldTeam))
							{
								return;
							}
							num = 5;
							continue;
						}
						case 18:
							{
								num2 = 0;
								goto IL_0336;
							}
							IL_05b5:
							num = 6;
							continue;
							IL_0406:
							num = 20;
							continue;
							IL_0336:
							num = 8;
							continue;
							IL_0693:
							num = 15;
							continue;
							IL_035b:
							num = 29;
							continue;
						}
						obj2 = obj;
						num = 7;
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
	}
}
