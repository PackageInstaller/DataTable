namespace VGame.YIUI.Dorm
{
	public sealed class Item_UnlockReward : Item_UnlockRewardBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass23_0
		{
			public Item_UnlockReward <>4__this;

			public List<ItemMsg> awardItems;

			public List<StyleRewardInfo> styleRewards;

			internal ETTask <ShowClaimPopups>b__0()
			{
				return ((Item_UnlockReward)(<>4__this)).ShowItemPopup((IList<ItemMsg>)(awardItems));
			}

			internal ETTask <ShowClaimPopups>b__1()
			{
				return ((Item_UnlockReward)(<>4__this)).ShowStylePopup((List<StyleRewardInfo>)(styleRewards));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GetReward>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_UnlockReward <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_UnlockReward item_UnlockReward = <>4__this;
				try
				{
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 1:
							Item_UnlockReward.DeferAwardListRefresh = (((byte)(1))) != 0;
							break;
						default:
							if ((uint)num > (uint)(1))
							{
								goto IL_0063;
							}
							break;
						}
						break;
						IL_0063:
						num2 = 1;
					}
					try
					{
						num2 = ((num != 0) ? 4 : 8);
						EventDispatcherComponent eventDispatcherComponent = default;
						ETTask eTTask = default;
						ETTask<ZoneVtuberFavorRewardResp> eTTask2 = default;
						Item_UnlockReward item_UnlockReward3 = default;
						ZoneVtuberFavorRewardResp zoneVtuberFavorRewardResp = default;
						AwardNotify awardNotify = default;
						Item_UnlockReward item_UnlockReward4 = default;
						object obj2 = default;
						List<StyleRewardInfo> list = default;
						List<ItemMsg> list2 = default;
						while (true)
						{
							Item_UnlockReward item_UnlockReward2;
							object obj;
							switch (num2)
							{
							default:
								num2 = ((num == (1)) ? 14 : 0);
								continue;
							case 9:
							{
								EventDispatcherComponent eventDispatcherComponent2 = YIUIComponent.EventDispatcher;
								if (eventDispatcherComponent2 == null)
								{
									eventDispatcherComponent = eventDispatcherComponent2;
									num2 = 10;
								}
								else
								{
									eventDispatcherComponent = eventDispatcherComponent2;
									num2 = 11;
								}
								continue;
							}
							case 11:
								((EventDispatcherComponent)(eventDispatcherComponent)).Dispatch((new DisplayEvent((DisplayEventType)3, new int[1])));
								goto case 10;
							case 5:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 8:
								eTTask2 = (ETTask<ZoneVtuberFavorRewardResp>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_013c;
							case 6:
								item_UnlockReward2 = item_UnlockReward3;
								obj = null;
								goto IL_035a;
							case 7:
							{
								AwardNotify awardNotify2 = ((ZoneVtuberFavorRewardResp)(zoneVtuberFavorRewardResp)).AwardNofity;
								if (awardNotify2 == null)
								{
									awardNotify = awardNotify2;
									item_UnlockReward3 = item_UnlockReward;
									num2 = 6;
								}
								else
								{
									awardNotify = awardNotify2;
									item_UnlockReward3 = item_UnlockReward;
									num2 = 13;
								}
								continue;
							}
							case 3:
								zoneVtuberFavorRewardResp = ((ETTask<ZoneVtuberFavorRewardResp>)(eTTask2)).GetResult();
								if (zoneVtuberFavorRewardResp == null)
								{
									break;
								}
								num2 = 9;
								continue;
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask2;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
								return;
							case 10:
								num2 = 7;
								continue;
							case 14:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00d7;
							case 12:
								((Item_UnlockReward)(item_UnlockReward4)).SplitAwardNotify((IList<ItemMsg>)(obj2), out list, out list2);
								eTTask = ((ETTask)(((Item_UnlockReward)(item_UnlockReward)).ShowClaimPopups((List<StyleRewardInfo>)(list), (List<ItemMsg>)(list2)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 5;
									continue;
								}
								goto IL_00d7;
							case 13:
								item_UnlockReward2 = item_UnlockReward3;
								obj = ((AwardNotify)(awardNotify)).AwardItem;
								goto IL_035a;
							case 0:
								eTTask2 = ((ETTask<ZoneVtuberFavorRewardResp>)(((DormitoryComponent)(((Entity)(YIUIComponent.ClientScene)).DormitoryComp())).RequestDormCharacterFavorReward(((int)item_UnlockReward._characterIP)))).GetAwaiter();
								if (!((ETTask<ZoneVtuberFavorRewardResp>)(eTTask2)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_013c;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_00d7:
								num2 = 2;
								continue;
								IL_035a:
								obj2 = obj;
								item_UnlockReward4 = item_UnlockReward2;
								num2 = 12;
								continue;
								IL_013c:
								num2 = 3;
								continue;
							}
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
							case 0:
								Item_UnlockReward.DeferAwardListRefresh = (((byte)(0))) != 0;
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
		private struct <OnEventOnClickAction>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_UnlockReward <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_UnlockReward item_UnlockReward = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
							{
								Key = "clickDormFavorClaim"
							}));
							eTTask = ((ETTask)(((Item_UnlockReward)(item_UnlockReward)).GetReward())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00f8;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f8;
						case 0:
							if (item_UnlockReward._rewardStatus == (EnumComRewardStatus)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 2;
								continue;
							}
							break;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if (item_UnlockReward._data != null)
							{
								num2 = 0;
								continue;
							}
							break;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00f8:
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
		private struct <PlayHideAnimation>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_UnlockReward <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_UnlockReward item_UnlockReward = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Item_UnlockRewardBase)(item_UnlockReward)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_UnlockReward_Hide"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0110;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0110;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0110:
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
		private struct <PlayShowAnimation>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_UnlockReward <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_UnlockReward item_UnlockReward = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Item_UnlockRewardBase)(item_UnlockReward)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_UnlockReward_Show"), (((byte)(1))) != 0, (0), (((byte)(1))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00a8;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a8;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00a8:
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
		private struct <ShowClaimPopups>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_UnlockReward <>4__this;

			public List<ItemMsg> awardItems;

			public List<StyleRewardInfo> styleRewards;

			private List<Func<ETTask>> <steps>5__2;

			private int <i>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 0 : 1);
					ETTask eTTask = default;
					<>c__DisplayClass23_0 obj = default;
					DormPanel dormPanel2 = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							<steps>5__2.Add(obj.<ShowClaimPopups>b__0);
							goto IL_02cb;
						default:
							obj = new <>c__DisplayClass23_0();
							obj.<>4__this = <>4__this;
							obj.awardItems = awardItems;
							obj.styleRewards = styleRewards;
							<steps>5__2 = new List<Func<ETTask>>(2);
							if (obj.awardItems.Count > 0)
							{
								num2 = 8;
								continue;
							}
							goto IL_02cb;
						case 12:
							num2 = ((<i>5__3 < <steps>5__2.Count) ? 2 : 9);
							continue;
						case 4:
							((DormPanel)(dormPanel2)).RefreshAwardListAfterClaim();
							break;
						case 3:
							if (obj.styleRewards.Count > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 6;
								continue;
							}
							goto IL_006d;
						case 10:
							<i>5__3 = 0;
							goto IL_0127;
						case 11:
							break;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_029a;
						case 6:
							<steps>5__2.Add(obj.<ShowClaimPopups>b__1);
							goto IL_006d;
						case 2:
							eTTask = ((ETTask)(<steps>5__2[<i>5__3]())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_029a;
						case 5:
						{
							((ETTask)(eTTask)).GetResult();
							int num3 = <i>5__3;
							<i>5__3 = ExprUtility.Add((num3), (1));
							goto IL_0127;
						}
						case 9:
							{
								DormPanel dormPanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<DormPanel>();
								if (dormPanel == null)
								{
									dormPanel2 = dormPanel;
									num2 = 11;
								}
								else
								{
									dormPanel2 = dormPanel;
									num2 = 4;
								}
								continue;
							}
							IL_02cb:
							num2 = 3;
							continue;
							IL_029a:
							num2 = 5;
							continue;
							IL_0127:
							num2 = 12;
							continue;
							IL_006d:
							num2 = 10;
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
					<steps>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<steps>5__2 = null;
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
		private struct <ShowItemPopup>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public IList<ItemMsg> awardItems;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (!ItemRewardHelper.ShowAwardNotifyUI((IEnumerable<ItemMsg>)(awardItems), (string)("获得强化")))
							{
								break;
							}
							num2 = 1;
							continue;
						case 1:
							eTTask = ((ETTask)(Item_UnlockReward.WaitUntilPanelClosed<ReceiveRewardTipsPanel>())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0112;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0112;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0112:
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
		private struct <ShowStylePopup>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_UnlockReward <>4__this;

			public List<StyleRewardInfo> styleRewards;

			private ETTask <closeTcs>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_UnlockReward item_UnlockReward = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 7 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a0;
						case 5:
							<closeTcs>5__2 = ETTask.Create((((byte)(1))) != 0);
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<UnlockPopUpPanel, RewardData>((new RewardData
							{
								CharacterIP = item_UnlockReward._characterIP,
								StyleRewards = styleRewards,
								CloseTcs = <closeTcs>5__2
							}), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0075;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(<closeTcs>5__2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00a0;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0075;
						case 6:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num == (1)) ? 0 : 5);
							continue;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00a0:
							num2 = 3;
							continue;
							IL_0075:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<closeTcs>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<closeTcs>5__2 = null;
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
		private struct <WaitUntilPanelClosed>d__26<T> : IAsyncStateMachine where T : BasePanel
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private int <elapsed>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				try
				{
					ETTask awaiter;
					if (num != 0)
					{
						if (num != ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							<elapsed>5__2 = 0;
							goto IL_00fa;
						}
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_01cd;
					}
					awaiter = (ETTask)<>u__1;
					<>u__1 = null;
					num = (<>1__state = -1);
					goto IL_00ce;
					IL_01cd:
					((ETTask)(awaiter)).GetResult();
					goto IL_01d8;
					IL_00fa:
					if (!YIUIFramework.Singleton<PanelMgr>.Inst.HasOpened<T>((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0) && <elapsed>5__2 < 5000)
					{
						awaiter = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((100), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
						if (!((ETTask)(awaiter)).IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00ce;
					}
					if (YIUIFramework.Singleton<PanelMgr>.Inst.HasOpened<T>((byte)(1) != 0))
					{
						goto IL_01d8;
					}
					goto end_IL_0007;
					IL_00ce:
					((ETTask)(awaiter)).GetResult();
					<elapsed>5__2 += ExprUtility.Add((-2060908889), (2060908989));
					goto IL_00fa;
					IL_01d8:
					if (YIUIFramework.Singleton<PanelMgr>.Inst.HasOpened<T>((byte)(1) != 0))
					{
						awaiter = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
						if (!((ETTask)(awaiter)).IsCompleted)
						{
							num = (<>1__state = 1);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_01cd;
					}
					end_IL_0007:;
				}
				catch (Exception ex)
				{
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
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

		private cfg.ip_character.IPCharacterEnum _characterIP;

		private cfg.ip_character.CFavorLevelReward _data;

		private EnumComRewardStatus _rewardStatus;

		private Dictionary<int, FavorRewardShowData> _favorRewardShows;

		private const string ShowAnim = "UI_Item_UnlockReward_Show";

		private const string HideAnim = "UI_Item_UnlockReward_Hide";

		private const int RewardPopupOpenTimeoutMs = 5000;

		private const string ItemRewardPopupTitle = "获得强化";

		public static bool DeferAwardListRefresh { get; private set; }

		protected override void Initialize()
		{
		}

		protected override void OnEnable()
		{
		}

		[AsyncStateMachine(typeof(<PlayShowAnimation>d__14))]
		public unsafe ETTask PlayShowAnimation()
		{
			<PlayShowAnimation>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayHideAnimation>d__15))]
		public unsafe ETTask PlayHideAnimation()
		{
			<PlayHideAnimation>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void UpdateData(cfg.ip_character.IPCharacterEnum characterIP, cfg.ip_character.CFavorLevelReward data, Dictionary<int, EnumComRewardStatus> favorRewardStatuses, Dictionary<int, FavorRewardShowData> favorRewardShows)
		{
			if (data == null)
			{
				return;
			}
			int num = 2;
			FavorRewardShowData favorRewardShowData = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((TMP_Text)(((Item_UnlockRewardBase)(this)).u_ComTxt_InfoTextMeshProUGUI)).text = (string)(favorRewardShowData.ItemName);
					((Item_CommonItem_1)(((Item_UnlockRewardBase)(this)).u_UIItem_CommonItem_1)).UpdateDormFavorData((favorRewardShowData.ItemId), (favorRewardShowData.Count), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0);
					((Item_CommonItem_1)(((Item_UnlockRewardBase)(this)).u_UIItem_CommonItem_1)).HideDormRewardMarks();
					goto IL_0141;
				case 1:
					Log.LogError((string)("[Item_UnlockReward] 好感奖励配置未下发 level:{0}"), (((cfg.ip_character.CFavorLevelReward)(data)).LevelID));
					goto IL_0141;
				case 0:
					{
						((Item_UnlockRewardBase)(this)).ApplyStateUnlockrewards((Item_UnlockRewardBase.EUnlockrewards)((int)((Item_UnlockReward)(this)).GetAwardState((((cfg.ip_character.CFavorLevelReward)(data)).RewardID))));
						return;
					}
					IL_0141:
					num = 0;
					continue;
				}
				_characterIP = characterIP;
				_data = data;
				_favorRewardShows = favorRewardShows;
				_rewardStatus = Item_UnlockReward.GetRewardStatus((((cfg.ip_character.CFavorLevelReward)(data)).LevelID), (Dictionary<int, EnumComRewardStatus>)(favorRewardStatuses));
				((TMP_Text)(((Item_UnlockRewardBase)(this)).u_ComTxt_LvNumTextMeshProUGUI)).text = (string)(((cfg.ip_character.CFavorLevelReward)(data)).LevelID.ToString());
				favorRewardShowData = ((Item_UnlockReward)(this)).GetRewardShow((((cfg.ip_character.CFavorLevelReward)(data)).LevelID));
				num = ((favorRewardShowData != null) ? 3 : 1);
			}
		}

		private FavorRewardShowData GetRewardShow(int levelId)
		{
			FavorRewardShowData value = default;
						goto __obf_state_702_default;
			__obf_state_702_2:
				if (_favorRewardShows.TryGetValue(levelId, out value) && value != null)
				{
					goto __obf_state_702_0;
				}
				goto IL_001a;
			__obf_state_702_0:
				if (value.ItemId <= 0)
				{
					goto IL_001a;
				}
				return value;
			__obf_state_702_default:
				{
					if (_favorRewardShows != null)
					{
						goto __obf_state_702_2;
					}
					goto IL_001a;
				}
			IL_001a:
				return null;


		}

		private static EnumComRewardStatus GetRewardStatus(int levelId, Dictionary<int, EnumComRewardStatus> favorRewardStatuses)
		{
			int num;
			if (favorRewardStatuses != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0034;
			IL_0034:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				Log.LogError((string)("[Item_UnlockReward] 领取状态未下发"));
				return (EnumComRewardStatus)ExprUtility.Multiply((-1691519837), (0));
			}
			if (favorRewardStatuses.TryGetValue(levelId, out var value))
			{
				return value;
			}
			goto IL_0034;
		}

		private EUnlockrewards GetAwardState(int rewardId)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (EUnlockrewards)ExprUtility.Multiply((-1691519837), (0));
				case 3:
					return (EUnlockrewards)ExprUtility.Xor((-2097817526), (-2097817525));
				case 1:
					num = (Item_UnlockReward.IsStyleReward((rewardId)) ? 3 : 2);
					continue;
				}
				switch (_rewardStatus)
				{
				case EnumComRewardStatus.ERewardStatusLocked:
					return (EUnlockrewards)3;
				case EnumComRewardStatus.ERewardStatusCanGet:
					return (EUnlockrewards)2;
				case EnumComRewardStatus.ERewardStatusAlreadyGet:
					num = 1;
					break;
				default:
					return (EUnlockrewards)3;
				}
			}
		}

		private static bool IsStyleReward(int rewardId)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((rewardId > ExprUtility.Add((-1045339887), (1047349901))) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 0:
					return (byte)(0) != 0;
				}
				num = ((rewardId >= 2010001) ? 1 : 0);
			}
		}

		[AsyncStateMachine(typeof(<OnEventOnClickAction>d__21))]
		protected unsafe override ETTask OnEventOnClickAction()
		{
			<OnEventOnClickAction>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GetReward>d__22))]
		private unsafe ETTask GetReward()
		{
			<GetReward>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowClaimPopups>d__23))]
		private unsafe ETTask ShowClaimPopups(List<StyleRewardInfo> styleRewards, List<ItemMsg> awardItems)
		{
			<ShowClaimPopups>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.styleRewards = styleRewards;
			obj.awardItems = awardItems;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowItemPopup>d__24))]
		private unsafe ETTask ShowItemPopup(IList<ItemMsg> awardItems)
		{
			<ShowItemPopup>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.awardItems = awardItems;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowStylePopup>d__25))]
		private unsafe ETTask ShowStylePopup(List<StyleRewardInfo> styleRewards)
		{
			<ShowStylePopup>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.styleRewards = styleRewards;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<WaitUntilPanelClosed>d__26<>))]
		private unsafe static ETTask WaitUntilPanelClosed<T>() where T : BasePanel
		{
			<WaitUntilPanelClosed>d__26<T> stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&stateMachine.<>t__builder)))->Task;
		}

		private void SplitAwardNotify(IList<ItemMsg> awardItems, out List<StyleRewardInfo> styleRewards, out List<ItemMsg> itemRewards)
		{
			int num = 8;
			Dictionary<int, StyleRewardInfo> dictionary = default;
			int num2 = default;
			StyleRewardInfo value = default;
			ItemMsg itemMsg = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (awardItems.Count == 0)
					{
						return;
					}
					num = 7;
					continue;
				case 7:
					dictionary = ((Item_UnlockReward)(this)).BuildStyleItemMap();
					num2 = 0;
					goto IL_0080;
				case 4:
					styleRewards.Add(value);
					goto IL_00a2;
				case 5:
					num2 += 1;
					goto IL_0080;
				case 3:
					itemMsg = awardItems[num2];
					if (itemMsg != null)
					{
						num = 1;
						continue;
					}
					goto IL_00a2;
				case 6:
					itemRewards.Add(itemMsg);
					goto IL_00a2;
				case 0:
					if (num2 < awardItems.Count)
					{
						num = 3;
						continue;
					}
					return;
				case 1:
					{
						num = ((!dictionary.TryGetValue(((ItemMsg)(itemMsg)).Id, out value)) ? 6 : 4);
						continue;
					}
					IL_0080:
					num = 0;
					continue;
					IL_00a2:
					num = 5;
					continue;
				}
				styleRewards = new List<StyleRewardInfo>();
				itemRewards = new List<ItemMsg>();
				if (awardItems == null)
				{
					return;
				}
				num = 2;
			}
		}

		private unsafe Dictionary<int, StyleRewardInfo> BuildStyleItemMap()
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, StyleRewardInfo> dictionary = new Dictionary<int, StyleRewardInfo>();
				List<cfg.ip_character.CFavorLevelReward>.Enumerator enumerator = ((cfg.ip_character.TbCharacterFavorRewardList)(((Tables)(CfgManager.tables)).TbCharacterFavorRewardList)).DataList.GetEnumerator();
				try
				{
					int itemId = default;
					StyleRewardInfo value = default;
					FavorRewardShowData favorRewardShowData = default;
					cfg.ip_character.CFavorLevelReward current = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (Item_UnlockReward.TryGetStyleRewardInfo((itemId), out value))
								{
									num = 4;
									continue;
								}
								break;
							case 7:
								if (!dictionary.ContainsKey(itemId))
								{
									num = 2;
									continue;
								}
								break;
							case 3:
								favorRewardShowData = ((Item_UnlockReward)(this)).GetRewardShow((((cfg.ip_character.CFavorLevelReward)(current)).LevelID));
								if (favorRewardShowData != null)
								{
									num = 6;
									continue;
								}
								break;
							case 6:
								itemId = favorRewardShowData.ItemId;
								if (itemId != 0)
								{
									num = 7;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (((cfg.ip_character.CFavorLevelReward)(current)).IPID == _characterIP)
								{
									num = 5;
									continue;
								}
								break;
							case 4:
								dictionary[itemId] = value;
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return dictionary;
							case 5:
								if (Item_UnlockReward.IsStyleReward((((cfg.ip_character.CFavorLevelReward)(current)).RewardID)))
								{
									num = 3;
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
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private static bool TryGetStyleRewardInfo(int itemId, out StyleRewardInfo style)
		{
			int num = 0;
			List<int> list = default;
			object obj2 = default;
			CItemConf cItemConf = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					list = (List<int>)obj2;
					if (list != null)
					{
						num = 1;
						continue;
					}
					goto IL_00a6;
				case 4:
					obj = ((CItemConf)(cItemConf)).ReferenceId;
					goto IL_00ce;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					if (list.Count >= 2)
					{
						num = 5;
						continue;
					}
					goto IL_00a6;
				case 3:
					obj = null;
					goto IL_00ce;
				case 5:
					{
						style = new StyleRewardInfo
						{
							ItemID = itemId,
							VTypeID = list[ExprUtility.Multiply((-1691519837), (0))],
							StyleID = list[ExprUtility.Xor((-2097817526), (-2097817525))]
						};
						return (byte)(1) != 0;
					}
					IL_00ce:
					obj2 = obj;
					num = 2;
					continue;
					IL_00a6:
					num = 6;
					continue;
				}
				style = default;
				CItemConf cItemConf2 = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((itemId));
				if (cItemConf2 == null)
				{
					cItemConf = cItemConf2;
					num = 3;
				}
				else
				{
					cItemConf = cItemConf2;
					num = 4;
				}
			}
		}
	}
}
