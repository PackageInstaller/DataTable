namespace VGame.YIUI.ReflectionCardBagSelect
{
	[PanelEvent]
	public sealed class ReflectionCardBagSelectPanel : ReflectionCardBagSelectPanelBase, IYIUIBack, IYIUIOpen<ReflectionCardBagSelectParam>, IYIUIOpen, IYIUIOpen<ReflectionCardBagPanelMode>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Predicate<ReflectionBagCardData> <>9__63_0;

			internal bool <FindGuideBagIndex>b__63_0(ReflectionBagCardData c)
			{
				return ((c == null) ? 0 : 1) switch
				{
					0 => (byte)(0) != 0, 
					_ => c.ChessID > 0, 
				};
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass46_0
		{
			public int chessID;

			internal bool <FindBagCard>b__0(ReflectionBagCardData x)
			{
				return ((x != null) ? 0 : 1) switch
				{
					1 => (byte)(0) != 0, 
					_ => x.ChessID == chessID, 
				};
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass50_0
		{
			public int curBagID;

			public HashSet<int> selectedIds;

			public int remainCurrent;

			public int remainOther;

			public ReflectionCardBagSelectPanel <>4__this;

			public Action<ReflectionBagData> <>9__2;

			internal void <RefreshBagsAsync>b__0(ReflectionBagData data, Item_ReflectionCardBlueBagGroup item, int index)
			{
				int num = 1;
				Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup12 = default;
				ReflectionBagData reflectionBagData13 = default;
				int num23 = default;
				object obj12 = default;
				bool flag = default;
				object obj11 = default;
				int num21 = default;
				ReflectionBagData reflectionBagData11 = default;
				Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup11 = default;
				Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup4 = default;
				ReflectionBagData reflectionBagData4 = default;
				int num10 = default;
				object obj4 = default;
				int num9 = default;
				Action<ReflectionBagCardData> action16 = default;
				Action<ReflectionBagCardData, RectTransform> action15 = default;
				Action<int> action14 = default;
				Action<ReflectionBagData> action13 = default;
				<>c__DisplayClass50_1 obj7 = default;
				Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup9 = default;
				ReflectionBagData reflectionBagData9 = default;
				int num19 = default;
				Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup6 = default;
				ReflectionBagData reflectionBagData6 = default;
				int num13 = default;
				object obj6 = default;
				int num14 = default;
				Action<ReflectionBagData> action12 = default;
				Action<int> action10 = default;
				Action<ReflectionBagCardData, RectTransform> action8 = default;
				Action<ReflectionBagCardData> action6 = default;
				int num8 = default;
				object obj3 = default;
				int num6 = default;
				ReflectionBagData reflectionBagData3 = default;
				Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup3 = default;
				Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup = default;
				ReflectionBagData reflectionBagData = default;
				int num2 = default;
				object obj = default;
				int num3 = default;
				Action<ReflectionBagCardData> action = default;
				Action<ReflectionBagCardData, RectTransform> action2 = default;
				Action<int> action3 = default;
				Action<ReflectionBagData> action4 = default;
				int num4 = default;
				while (true)
				{
					Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup7;
					ReflectionBagData reflectionBagData7;
					int num15;
					object obj8;
					int num16;
					Action<ReflectionBagCardData> action21;
					Action<ReflectionBagCardData, RectTransform> action22;
					Action<int> action23;
					Action<ReflectionBagData> action24;
					int num17;
					Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup2;
					ReflectionBagData reflectionBagData2;
					int num5;
					object obj2;
					int num7;
					Action<ReflectionBagCardData> action5;
					Action<ReflectionBagCardData, RectTransform> action7;
					Action<int> action9;
					Action<ReflectionBagData> action11;
					Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup10;
					ReflectionBagData reflectionBagData10;
					int num20;
					object obj10;
					int num22;
					Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup8;
					ReflectionBagData reflectionBagData8;
					int num18;
					object obj9;
					Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup5;
					ReflectionBagData reflectionBagData5;
					int num11;
					object obj5;
					int num12;
					Action<ReflectionBagCardData> action17;
					Action<ReflectionBagCardData, RectTransform> action18;
					Action<int> action19;
					Action<ReflectionBagData> action20;
					switch (num)
					{
					case 11:
					{
						Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup13 = item_ReflectionCardBlueBagGroup12;
						ReflectionBagData reflectionBagData14 = reflectionBagData13;
						int num24 = num23;
						object obj13 = obj12;
						if (!flag)
						{
							obj11 = obj13;
							num21 = num24;
							reflectionBagData11 = reflectionBagData14;
							item_ReflectionCardBlueBagGroup11 = item_ReflectionCardBlueBagGroup13;
							num = 4;
						}
						else
						{
							obj11 = obj13;
							num21 = num24;
							reflectionBagData11 = reflectionBagData14;
							item_ReflectionCardBlueBagGroup11 = item_ReflectionCardBlueBagGroup13;
							num = 8;
						}
						break;
					}
					case 0:
						item_ReflectionCardBlueBagGroup7 = item_ReflectionCardBlueBagGroup4;
						reflectionBagData7 = reflectionBagData4;
						num15 = num10;
						obj8 = obj4;
						num16 = num9;
						action21 = action16;
						action22 = action15;
						action23 = action14;
						action24 = action13;
						num17 = 0;
						goto IL_0301;
					case 7:
						item_ReflectionCardBlueBagGroup7 = item_ReflectionCardBlueBagGroup4;
						reflectionBagData7 = reflectionBagData4;
						num15 = num10;
						obj8 = obj4;
						num16 = num9;
						action21 = action16;
						action22 = action15;
						action23 = action14;
						action24 = action13;
						num17 = (((HashSet<int>)(<>4__this._pendingBagUnlockAnimations)).Contains((obj7.data.BagID)) ? 1 : 0);
						goto IL_0301;
					case 9:
						item_ReflectionCardBlueBagGroup2 = item_ReflectionCardBlueBagGroup4;
						reflectionBagData2 = reflectionBagData4;
						num5 = num10;
						obj2 = obj4;
						num7 = num9;
						action5 = action16;
						action7 = action15;
						action9 = action14;
						action11 = action13;
						if (!<>4__this._transitioning)
						{
							action13 = action11;
							action14 = action9;
							action15 = action7;
							action16 = action5;
							num9 = num7;
							obj4 = obj2;
							num10 = num5;
							reflectionBagData4 = reflectionBagData2;
							item_ReflectionCardBlueBagGroup4 = item_ReflectionCardBlueBagGroup2;
							num = 7;
							break;
						}
						goto IL_02e4;
					case 8:
						item_ReflectionCardBlueBagGroup10 = item_ReflectionCardBlueBagGroup11;
						reflectionBagData10 = reflectionBagData11;
						num20 = num21;
						obj10 = obj11;
						num22 = remainCurrent;
						goto IL_025b;
					case 10:
						item_ReflectionCardBlueBagGroup8 = item_ReflectionCardBlueBagGroup9;
						reflectionBagData8 = reflectionBagData9;
						num18 = num19;
						obj9 = selectedIds;
						goto IL_0222;
					default:
					{
						obj7 = new <>c__DisplayClass50_1();
						obj7.CS$<>8__locals1 = this;
						obj7.data = data;
						flag = obj7.data.BagID == curBagID;
						ReflectionBagData reflectionBagData12 = obj7.data;
						if (!flag)
						{
							num19 = index;
							reflectionBagData9 = reflectionBagData12;
							item_ReflectionCardBlueBagGroup9 = item;
							num = 5;
						}
						else
						{
							num19 = index;
							reflectionBagData9 = reflectionBagData12;
							item_ReflectionCardBlueBagGroup9 = item;
							num = 10;
						}
						break;
					}
					case 4:
						item_ReflectionCardBlueBagGroup10 = item_ReflectionCardBlueBagGroup11;
						reflectionBagData10 = reflectionBagData11;
						num20 = num21;
						obj10 = obj11;
						num22 = remainOther;
						goto IL_025b;
					case 5:
						item_ReflectionCardBlueBagGroup8 = item_ReflectionCardBlueBagGroup9;
						reflectionBagData8 = reflectionBagData9;
						num18 = num19;
						obj9 = null;
						goto IL_0222;
					case 2:
						item_ReflectionCardBlueBagGroup5 = item_ReflectionCardBlueBagGroup6;
						reflectionBagData5 = reflectionBagData6;
						num11 = num13;
						obj5 = obj6;
						num12 = num14;
						action17 = obj7.<RefreshBagsAsync>b__1;
						action18 = <>4__this.OnCardPress;
						action19 = <>4__this.OnItemClick;
						action20 = <>9__2;
						if (action20 == null)
						{
							action12 = action20;
							action10 = action19;
							action8 = action18;
							action6 = action17;
							num8 = num12;
							obj3 = obj5;
							num6 = num11;
							reflectionBagData3 = reflectionBagData5;
							item_ReflectionCardBlueBagGroup3 = item_ReflectionCardBlueBagGroup5;
							num = 6;
							break;
						}
						goto IL_028d;
					case 6:
						item_ReflectionCardBlueBagGroup5 = item_ReflectionCardBlueBagGroup3;
						reflectionBagData5 = reflectionBagData3;
						num11 = num6;
						obj5 = obj3;
						num12 = num8;
						action17 = action6;
						action18 = action8;
						action19 = action10;
						action20 = (<>9__2 = (ReflectionBagData _) =>
						{
							((ReflectionCardBagSelectPanel)(<>4__this)).RefreshPageItems();
						});
						goto IL_028d;
					case 3:
						item_ReflectionCardBlueBagGroup2 = item_ReflectionCardBlueBagGroup3;
						reflectionBagData2 = reflectionBagData3;
						num5 = num6;
						obj2 = obj3;
						num7 = num8;
						action5 = action6;
						action7 = action8;
						action9 = action10;
						action11 = action12;
						if (((UIBase)(<>4__this)).ActiveSelf)
						{
							action13 = action11;
							action14 = action9;
							action15 = action7;
							action16 = action5;
							num9 = num7;
							obj4 = obj2;
							num10 = num5;
							reflectionBagData4 = reflectionBagData2;
							item_ReflectionCardBlueBagGroup4 = item_ReflectionCardBlueBagGroup2;
							num = 9;
							break;
						}
						goto IL_02e4;
					case 12:
						{
							((Item_ReflectionCardBlueBagGroup)(item_ReflectionCardBlueBagGroup)).SetData((ReflectionBagData)(reflectionBagData), (num2), (HashSet<int>)(obj), (num3), (Action<ReflectionBagCardData>)(action), (Action<ReflectionBagCardData, RectTransform>)(action2), (Action<int>)(action3), (Action<ReflectionBagData>)(action4), (((byte)num4)) != 0);
							return;
						}
						IL_02e4:
						action13 = action11;
						action14 = action9;
						action15 = action7;
						action16 = action5;
						num9 = num7;
						obj4 = obj2;
						num10 = num5;
						reflectionBagData4 = reflectionBagData2;
						item_ReflectionCardBlueBagGroup4 = item_ReflectionCardBlueBagGroup2;
						num = 0;
						break;
						IL_028d:
						action12 = action20;
						action10 = action19;
						action8 = action18;
						action6 = action17;
						num8 = num12;
						obj3 = obj5;
						num6 = num11;
						reflectionBagData3 = reflectionBagData5;
						item_ReflectionCardBlueBagGroup3 = item_ReflectionCardBlueBagGroup5;
						num = 3;
						break;
						IL_0301:
						num4 = num17;
						action4 = action24;
						action3 = action23;
						action2 = action22;
						action = action21;
						num3 = num16;
						obj = obj8;
						num2 = num15;
						reflectionBagData = reflectionBagData7;
						item_ReflectionCardBlueBagGroup = item_ReflectionCardBlueBagGroup7;
						num = 12;
						break;
						IL_0222:
						obj12 = obj9;
						num23 = num18;
						reflectionBagData13 = reflectionBagData8;
						item_ReflectionCardBlueBagGroup12 = item_ReflectionCardBlueBagGroup8;
						num = 11;
						break;
						IL_025b:
						num14 = num22;
						obj6 = obj10;
						num13 = num20;
						reflectionBagData6 = reflectionBagData10;
						item_ReflectionCardBlueBagGroup6 = item_ReflectionCardBlueBagGroup10;
						num = 2;
						break;
					}
				}
			}

			internal void <RefreshBagsAsync>b__2(ReflectionBagData _)
			{
				((ReflectionCardBagSelectPanel)(<>4__this)).RefreshPageItems();
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass50_1
		{
			public ReflectionBagData data;

			public <>c__DisplayClass50_0 CS$<>8__locals1;

			internal void <RefreshBagsAsync>b__1(ReflectionBagCardData card)
			{
				((ReflectionCardBagSelectPanel)(CS$<>8__locals1.<>4__this)).OnCardClick((data.BagID), (ReflectionBagCardData)(card));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass57_0
		{
			public ReflectionBagCardData card;

			internal bool <OnCardClick>b__0(ReflectionBagCardData x)
			{
				return x.ChessID == card.ChessID;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass74_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<onClickUnlock>b__0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Func<ETTask> closeAction;

				public <>c__DisplayClass74_0 <>4__this;

				public MessageBoxStyle style;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass74_0 obj = <>4__this;
					try
					{
						int num2 = ((num == 0) ? 1 : 3);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00ab;
							default:
								eTTask = ((ETTask)(closeAction())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_00ab;
							case 0:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									((ReflectionCardBagSelectPanel)(obj.<>4__this)).MsgCallBack((obj.id), (MessageBoxStyle)((int)style));
									break;
								}
								IL_00ab:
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

			public ReflectionCardBagSelectPanel <>4__this;

			public int id;

			[AsyncStateMachine(typeof(<<onClickUnlock>b__0>d))]
			internal unsafe ETTask <onClickUnlock>b__0(MessageBoxStyle style, Func<ETTask> closeAction)
			{
				<<onClickUnlock>b__0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.style = style;
				obj.closeAction = closeAction;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass76_0
		{
			public int unlockSession;

			public ReflectionCardBagSelectPanel <>4__this;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__87 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ReflectionCardBagSelectPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ReflectionCardBagSelectPanel reflectionCardBagSelectPanel = <>4__this;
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
							goto IL_00df;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((ReflectionCardBagSelectPanel)(reflectionCardBagSelectPanel)).PlayPanelTween((((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00df;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00df:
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
		private struct <OnOpen>d__80 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ReflectionCardBagSelectPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ReflectionCardBagSelectPanel reflectionCardBagSelectPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 4 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0063;
						case 6:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00d5;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d5;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							((ETTask)(eTTask)).GetResult();
							reflectionCardBagSelectPanel._onComplete = null;
							reflectionCardBagSelectPanel._curMode = (ReflectionCardBagPanelMode)(1);
							reflectionCardBagSelectPanel._transitioning = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							((ReflectionCardBagSelectPanel)(reflectionCardBagSelectPanel)).RefreshUI();
							eTTask = ((ETTask)(((ReflectionCardBagSelectPanel)(reflectionCardBagSelectPanel)).WaitBagsMatchedAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0063;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 6);
							continue;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00d5:
							num2 = 7;
							continue;
							IL_0063:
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
		private struct <OnOpen>d__81 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ReflectionCardBagSelectPanel <>4__this;

			public ReflectionCardBagPanelMode mode;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ReflectionCardBagSelectPanel reflectionCardBagSelectPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 4 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_011c;
						case 6:
							((ETTask)(eTTask)).GetResult();
							reflectionCardBagSelectPanel._curMode = mode;
							reflectionCardBagSelectPanel._transitioning = (byte)(1) != 0;
							((ReflectionCardBagSelectPanel)(reflectionCardBagSelectPanel)).RefreshUI();
							eTTask = ((ETTask)(((ReflectionCardBagSelectPanel)(reflectionCardBagSelectPanel)).WaitBagsMatchedAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0130;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 5);
							continue;
						case 7:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0130;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011c;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0130:
							num2 = 0;
							continue;
							IL_011c:
							num2 = 6;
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <OnOpen>d__82 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ReflectionCardBagSelectPanel <>4__this;

			public ReflectionCardBagSelectParam param;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ReflectionCardBagSelectPanel reflectionCardBagSelectPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 10 : 7);
					ETTask eTTask = default;
					ReflectionCardBagSelectPanel reflectionCardBagSelectPanel3 = default;
					ReflectionCardBagSelectParam reflectionCardBagSelectParam = default;
					ReflectionCardBagSelectPanel reflectionCardBagSelectPanel4 = default;
					object onComplete = default;
					while (true)
					{
						ReflectionCardBagSelectPanel reflectionCardBagSelectPanel2;
						object obj;
						switch (num2)
						{
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008a;
						case 3:
							reflectionCardBagSelectPanel2 = reflectionCardBagSelectPanel3;
							obj = null;
							goto IL_0294;
						case 0:
							reflectionCardBagSelectPanel2 = reflectionCardBagSelectPanel3;
							obj = reflectionCardBagSelectParam.OnComplete;
							goto IL_0294;
						case 9:
						{
							((ETTask)(eTTask)).GetResult();
							ReflectionCardBagSelectParam reflectionCardBagSelectParam2 = param;
							if (reflectionCardBagSelectParam2 == null)
							{
								reflectionCardBagSelectParam = reflectionCardBagSelectParam2;
								reflectionCardBagSelectPanel3 = reflectionCardBagSelectPanel;
								num2 = 3;
							}
							else
							{
								reflectionCardBagSelectParam = reflectionCardBagSelectParam2;
								reflectionCardBagSelectPanel3 = reflectionCardBagSelectPanel;
								num2 = 0;
							}
							continue;
						}
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_008a;
						case 1:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							reflectionCardBagSelectPanel4._onComplete = (Action<ReflectionBagData, List<ReflectionBagCardData>>)onComplete;
							reflectionCardBagSelectPanel._curMode = (ReflectionCardBagPanelMode)ExprUtility.Xor((-2097817526), (-2097817525));
							reflectionCardBagSelectPanel._transitioning = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							((ReflectionCardBagSelectPanel)(reflectionCardBagSelectPanel)).RefreshUI();
							eTTask = ((ETTask)(((ReflectionCardBagSelectPanel)(reflectionCardBagSelectPanel)).WaitBagsMatchedAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00b5;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b5;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 6 : 5);
							continue;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_008a:
							num2 = 9;
							continue;
							IL_00b5:
							num2 = 4;
							continue;
							IL_0294:
							onComplete = obj;
							reflectionCardBagSelectPanel4 = reflectionCardBagSelectPanel2;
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
		private struct <OnOpenTween>d__83 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ReflectionCardBagSelectPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ReflectionCardBagSelectPanel reflectionCardBagSelectPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0143;
						default:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Xor((280587258), (280567275))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							eTTask = ((ETTask)(((ReflectionCardBagSelectPanel)(reflectionCardBagSelectPanel)).PlayPanelTween((((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0143;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0143:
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
		private struct <PlayPanelTween>d__88 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ReflectionCardBagSelectPanel <>4__this;

			public bool show;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <tasks>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ReflectionCardBagSelectPanel reflectionCardBagSelectPanel = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<tasks>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2;
						if (num != 0)
						{
							num2 = 5;
							List<ETTask> list7 = default;
							UIAnimationAdapter uIAnimationAdapter6 = default;
							List<ETTask> list4 = default;
							UIAnimationAdapter uIAnimationAdapter3 = default;
							object obj = default;
							UIAnimationAdapter uIAnimationAdapter2 = default;
							List<ETTask> list3 = default;
							object obj2 = default;
							UIAnimationAdapter uIAnimationAdapter7 = default;
							List<ETTask> list8 = default;
							while (true)
							{
								List<ETTask> list6;
								UIAnimationAdapter uIAnimationAdapter5;
								string text2;
								List<ETTask> list2;
								UIAnimationAdapter uIAnimationAdapter;
								string text;
								switch (num2)
								{
								case 6:
									list6 = list7;
									uIAnimationAdapter5 = uIAnimationAdapter6;
									text2 = "UI_RubbingBg_Hide";
									goto IL_01c9;
								case 2:
								{
									list4.Add(((UIAnimationAdapter)(uIAnimationAdapter3)).Play((string)(obj), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0));
									List<ETTask> list9 = list;
									UIAnimationAdapter uIAnimationAdapter8 = ((ReflectionCardBagSelectPanelBase)(reflectionCardBagSelectPanel)).u_ComRubbingBgUIAnimationAdapter;
									if (!show)
									{
										uIAnimationAdapter6 = uIAnimationAdapter8;
										list7 = list9;
										num2 = 6;
									}
									else
									{
										uIAnimationAdapter6 = uIAnimationAdapter8;
										list7 = list9;
										num2 = 4;
									}
									continue;
								}
								case 4:
									list6 = list7;
									uIAnimationAdapter5 = uIAnimationAdapter6;
									text2 = "UI_RubbingBg_Show";
									goto IL_01c9;
								default:
								{
									List<ETTask> list5 = list;
									UIAnimationAdapter uIAnimationAdapter4 = ((ReflectionCardBagSelectPanelBase)(reflectionCardBagSelectPanel)).u_ComReflectionCardBagSelectPanelUIAnimationAdapter;
									if (!show)
									{
										uIAnimationAdapter2 = uIAnimationAdapter4;
										list3 = list5;
										num2 = 0;
									}
									else
									{
										uIAnimationAdapter2 = uIAnimationAdapter4;
										list3 = list5;
										num2 = 1;
									}
									continue;
								}
								case 1:
									list2 = list3;
									uIAnimationAdapter = uIAnimationAdapter2;
									text = "UI_ReflectionCardBagSelectPanel_Show";
									goto IL_0197;
								case 0:
									list2 = list3;
									uIAnimationAdapter = uIAnimationAdapter2;
									text = "UI_ReflectionCardBagSelectPanel_Hide";
									goto IL_0197;
								case 3:
									break;
									IL_0197:
									obj = text;
									uIAnimationAdapter3 = uIAnimationAdapter;
									list4 = list2;
									num2 = 2;
									continue;
									IL_01c9:
									obj2 = text2;
									uIAnimationAdapter7 = uIAnimationAdapter5;
									list8 = list6;
									num2 = 3;
									continue;
								}
								break;
							}
							list8.Add(((UIAnimationAdapter)(uIAnimationAdapter7)).Play((string)(obj2), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0));
							IEnumerator<Item_ReflectionCardBlueBagGroup> enumerator = reflectionCardBagSelectPanel._bagItems.GetEnumerator();
							try
							{
								Item_ReflectionCardBlueBagGroup current = default;
								Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup2 = default;
								List<ETTask> list11 = default;
								List<ETTask> list12 = default;
								Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup3 = default;
								int num4 = default;
								while (true)
								{
									IL_032e:
									num2 = 6;
									while (true)
									{
										List<ETTask> list10;
										Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup;
										int num3;
										switch (num2)
										{
										default:
											current = enumerator.Current;
											if (current != null)
											{
												num2 = 3;
												continue;
											}
											break;
										case 6:
											if (!enumerator.MoveNext())
											{
												goto end_IL_0257;
											}
											num2 = 0;
											continue;
										case 2:
										{
											List<ETTask> list13 = list;
											Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup4 = current;
											if (!show)
											{
												item_ReflectionCardBlueBagGroup2 = item_ReflectionCardBlueBagGroup4;
												list11 = list13;
												num2 = 1;
											}
											else
											{
												item_ReflectionCardBlueBagGroup2 = item_ReflectionCardBlueBagGroup4;
												list11 = list13;
												num2 = 4;
											}
											continue;
										}
										case 7:
											list12.Add(((UIBase)(item_ReflectionCardBlueBagGroup3)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(num4), (ExprUtility.Multiply((-1691519837), (0)))));
											break;
										case 1:
											list10 = list11;
											item_ReflectionCardBlueBagGroup = item_ReflectionCardBlueBagGroup2;
											num3 = 1;
											goto IL_0381;
										case 5:
											if (((GameObject)(current.OwnerGameObject)).activeSelf)
											{
												num2 = 2;
												continue;
											}
											break;
										case 4:
											list10 = list11;
											item_ReflectionCardBlueBagGroup = item_ReflectionCardBlueBagGroup2;
											num3 = 0;
											goto IL_0381;
										case 3:
											{
												if ((UnityEngine.Object)(current.OwnerGameObject) != (UnityEngine.Object)(null))
												{
													num2 = 5;
													continue;
												}
												break;
											}
											IL_0381:
											num4 = num3;
											item_ReflectionCardBlueBagGroup3 = item_ReflectionCardBlueBagGroup;
											list12 = list10;
											num2 = 7;
											continue;
										}
										goto IL_032e;
										continue;
										end_IL_0257:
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
									if (num < 0)
									{
										enumerator?.Dispose();
									}
									break;
								}
							}
							num2 = 1;
						}
						else
						{
							num2 = 0;
						}
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0458;
							default:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_0458;
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0458:
								num2 = 2;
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
								((IDisposable)<tasks>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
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
					<tasks>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<tasks>5__2 = default;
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
		private struct <RefreshBagsAsync>d__50 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ReflectionCardBagSelectPanel <>4__this;

			private int <serial>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ReflectionCardBagSelectPanel reflectionCardBagSelectPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 12);
					<>c__DisplayClass50_0 obj5 = default;
					<>c__DisplayClass50_0 obj8 = default;
					<>c__DisplayClass50_0 obj2 = default;
					YIUIAsyncMatchResult yIUIAsyncMatchResult = default;
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					<>c__DisplayClass50_0 obj3 = default;
					int remainOther = default;
					<>c__DisplayClass50_0 obj6 = default;
					int remainCurrent = default;
					while (true)
					{
						<>c__DisplayClass50_0 obj4;
						int num4;
						<>c__DisplayClass50_0 obj;
						int num3;
						switch (num2)
						{
						case 5:
							((ReflectionCardBagSelectPanel)(reflectionCardBagSelectPanel)).RestorePendingBagUnlockPresentation();
							goto IL_02b8;
						case 2:
							obj4 = obj5;
							num4 = reflectionCardBagSelectPanel.expendMemoryCardMaxNum;
							goto IL_0388;
						case 11:
							((ReflectionCardBagSelectPanel)(reflectionCardBagSelectPanel)).PlayPendingBagUnlockAnimations();
							goto IL_02b8;
						default:
						{
							obj8 = new <>c__DisplayClass50_0();
							obj8.<>4__this = <>4__this;
							<serial>5__2 = (reflectionCardBagSelectPanel._bagSerial += ExprUtility.Xor((-2097817526), (-2097817525)));
							reflectionCardBagSelectPanel._bagsMatching = (byte)(1) != 0;
							obj8.curBagID = reflectionCardBagSelectPanel.bagID;
							obj8.selectedIds = ReflectionCardBagSelectPanel.GetSelectedChessIds((List<ReflectionBagCardData>)(reflectionCardBagSelectPanel.select_CardDatas));
							<>c__DisplayClass50_0 obj9 = obj8;
							if (!((ReflectionCardBagSelectPanel)(reflectionCardBagSelectPanel)).IsViewOnly)
							{
								obj2 = obj9;
								num2 = 9;
							}
							else
							{
								obj2 = obj9;
								num2 = 0;
							}
							continue;
						}
						case 3:
							reflectionCardBagSelectPanel._bagsMatching = (byte)(0) != 0;
							num2 = ((yIUIAsyncMatchResult != YIUIAsyncMatchResult.Committed) ? 5 : 15);
							continue;
						case 12:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b4;
						case 6:
							yIUIAsyncMatchResult = ((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
							if (<serial>5__2 != reflectionCardBagSelectPanel._bagSerial)
							{
								break;
							}
							num2 = 3;
							continue;
						case 0:
							obj = obj2;
							num3 = ExprUtility.Multiply((1818923289), (1456587991));
							goto IL_035c;
						case 14:
							obj3.remainOther = remainOther;
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<ReflectionBagData>)(reflectionCardBagSelectPanel.item_ReflectionCardBagDatas), (PooledUIElementCollection<Item_ReflectionCardBlueBagGroup>)(reflectionCardBagSelectPanel._bagItems), (Action<ReflectionBagData, Item_ReflectionCardBlueBagGroup, int>)(new Action<ReflectionBagData, Item_ReflectionCardBlueBagGroup, int>(obj8.<RefreshBagsAsync>b__0)), (RectTransform)(((ReflectionCardBagSelectPanelBase)(reflectionCardBagSelectPanel)).u_ComContentRectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_01b4;
						case 4:
						{
							obj6.remainCurrent = remainCurrent;
							<>c__DisplayClass50_0 obj7 = obj8;
							if (!((ReflectionCardBagSelectPanel)(reflectionCardBagSelectPanel)).IsViewOnly)
							{
								obj5 = obj7;
								num2 = 2;
							}
							else
							{
								obj5 = obj7;
								num2 = 10;
							}
							continue;
						}
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							obj4 = obj5;
							num4 = ExprUtility.Multiply((1818923289), (1456587991));
							goto IL_0388;
						case 13:
							reflectionCardBagSelectPanel._scrollInitPending = (byte)(0) != 0;
							((ReflectionCardBagSelectPanel)(reflectionCardBagSelectPanel)).InitializeBagScroll((null));
							goto IL_01e7;
						case 15:
							if (reflectionCardBagSelectPanel._scrollInitPending)
							{
								num2 = 13;
								continue;
							}
							goto IL_01e7;
						case 9:
							obj = obj2;
							num3 = reflectionCardBagSelectPanel.expendMemoryCardMaxNum - reflectionCardBagSelectPanel.expendMemoryCardNum;
							goto IL_035c;
						case 7:
							{
								((ReflectionCardBagSelectPanel)(reflectionCardBagSelectPanel)).NotifyBagsWaiters();
								break;
							}
							IL_0388:
							remainOther = num4;
							obj3 = obj4;
							num2 = 14;
							continue;
							IL_01e7:
							num2 = 11;
							continue;
							IL_02b8:
							num2 = 7;
							continue;
							IL_035c:
							remainCurrent = num3;
							obj6 = obj;
							num2 = 4;
							continue;
							IL_01b4:
							num2 = 6;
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
		private struct <RequestNetworkAsync>d__39 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ReflectionCardBagSelectPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ReflectionCardBagSelectPanel reflectionCardBagSelectPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 3);
					NetworkResult<ZoneChessBagInfoResp> networkResult = default;
					ETTask<NetworkResult<ZoneChessBagInfoResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							networkResult = ((ETTask<NetworkResult<ZoneChessBagInfoResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneChessBagInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 1 : 5);
							continue;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							Log.Error((string)("[ReflectionCardBagSelectPanel][Network]请求心得卡背包数据失败"));
							break;
						case 3:
							eTTask = (ETTask<NetworkResult<ZoneChessBagInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c0;
						default:
						{
							ZoneChessBagInfoReq zoneChessBagInfoReq = new ZoneChessBagInfoReq();
							eTTask = ((ETTask<NetworkResult<ZoneChessBagInfoResp>>)(((NetworkComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<NetworkComponent>())).SendAsync<ZoneChessBagInfoResp>(((uint)(51425281)), (IMsg)(zoneChessBagInfoReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneChessBagInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00c0;
						}
						case 5:
							{
								((ReflectionCardBagSelectPanel)(reflectionCardBagSelectPanel)).RefreshBagDataList((ZoneChessBagInfo)(((ZoneChessBagInfoResp)(((NetworkResult<ZoneChessBagInfoResp>*)((nint)(&networkResult)))->Data)).Info));
								break;
							}
							IL_00c0:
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
		private struct <SendUnlockMsg>d__76 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ReflectionCardBagSelectPanel <>4__this;

			public int id;

			private <>c__DisplayClass76_0 <>8__1;

			private NetworkComponent <network>5__2;

			private ReflectionBagData <unlockedBag>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ReflectionCardBagSelectPanel reflectionCardBagSelectPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						1 => 24, 
						0 => 5, 
						2 => 9, 
						_ => 16, 
					};
					NetworkResult<ZoneChessBagUnlockResp> networkResult2 = default;
					int num3 = default;
					NetworkResult<ZoneChessBagInfoResp> networkResult = default;
					ZoneChessBagInfoResp zoneChessBagInfoResp = default;
					ETTask<NetworkResult<ZoneChessBagInfoResp>> eTTask3 = default;
					ETTask eTTask = default;
					ETTask<NetworkResult<ZoneChessBagUnlockResp>> eTTask2 = default;
					ReflectionBagData reflectionBagData = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 1:
							if ((UnityEngine.Object)(reflectionCardBagSelectPanel.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 3;
							continue;
						case 3:
							num2 = (((NetworkResult<ZoneChessBagUnlockResp>*)((nint)(&networkResult2)))->IsCompleteSuccess ? 25 : 12);
							continue;
						case 14:
							<unlockedBag>5__3 = reflectionCardBagSelectPanel.item_ReflectionCardBagDatas[num3];
							if (((NetworkResult<ZoneChessBagInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 7;
								continue;
							}
							goto IL_05cc;
						case 7:
						{
							ZoneChessBagInfoResp zoneChessBagInfoResp2 = ((NetworkResult<ZoneChessBagInfoResp>*)((nint)(&networkResult)))->Data;
							if (zoneChessBagInfoResp2 == null)
							{
								zoneChessBagInfoResp = zoneChessBagInfoResp2;
								num2 = 20;
							}
							else
							{
								zoneChessBagInfoResp = zoneChessBagInfoResp2;
								num2 = 6;
							}
							continue;
						}
						case 15:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask3, ref this);
							return;
						case 13:
							eTTask = ((ETTask)(Item_ReflectionCardBlueBag.WaitForUnlockPopupCloseAsync((Func<bool>)(new Func<bool>(IsUnlockSessionCurrent))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_05f0;
						case 5:
							eTTask2 = (ETTask<NetworkResult<ZoneChessBagUnlockResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0116;
						case 19:
							networkResult = ((ETTask<NetworkResult<ZoneChessBagInfoResp>>)(eTTask3)).GetResult();
							if (<>8__1.unlockSession == reflectionCardBagSelectPanel._bagUnlockSession)
							{
								num2 = 8;
								continue;
							}
							break;
						case 4:
						{
							List<ReflectionBagData> list2 = new List<ReflectionBagData> { reflectionBagData };
							((ReflectionCardBagSelectPanel)(reflectionCardBagSelectPanel)).FillEmptySlots((List<ReflectionBagData>)(list2));
							((ReflectionCardBagSelectPanel)(reflectionCardBagSelectPanel)).GetBagCardMessageList((List<ReflectionBagData>)(list2));
							<unlockedBag>5__3 = reflectionBagData;
							goto IL_05cc;
						}
						case 27:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 23:
							num3 = ((ReflectionCardBagSelectPanel)(reflectionCardBagSelectPanel)).FindBagIndex((id));
							if (num3 < 0)
							{
								break;
							}
							num2 = 10;
							continue;
						case 26:
							if (obj2 != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_05cc;
						case 12:
						{
							int num4 = ExprUtility.Multiply((-1691519837), (0));
							int num5 = 0;
							TraceRt.ViewEnter((ExprUtility.Multiply((2047679873), (390616519))));
							UIHelper.ShowTips((string)("解锁心得卡背包失败"), (TipsMode)(num4), (num5));
							TraceRt.ViewExit();
							break;
						}
						case 21:
							networkResult2 = ((ETTask<NetworkResult<ZoneChessBagUnlockResp>>)(eTTask2)).GetResult();
							if (<>8__1.unlockSession != reflectionCardBagSelectPanel._bagUnlockSession)
							{
								break;
							}
							num2 = 1;
							continue;
						case 10:
							if (reflectionCardBagSelectPanel.item_ReflectionCardBagDatas[num3].State == 2)
							{
								num2 = 14;
								continue;
							}
							break;
						case 22:
							if (reflectionCardBagSelectPanel.item_ReflectionCardBagDatas[num3].State == 2)
							{
								num2 = 17;
								continue;
							}
							break;
						case 6:
							obj = ((ZoneChessBagInfoResp)(zoneChessBagInfoResp)).Info;
							goto IL_072e;
						case 2:
						{
							List<ReflectionBagData> list = ServerDataConverter.GetReflectionBagDataList((RepeatedField<ZoneChessBagBagInfo>)(((ZoneChessBagInfo)(((ZoneChessBagInfoResp)(((NetworkResult<ZoneChessBagInfoResp>*)((nint)(&networkResult)))->Data)).Info)).BagList), (5));
							reflectionBagData = ((ReflectionCardBagSelectPanel)(reflectionCardBagSelectPanel)).FindUnlockedBag((List<ReflectionBagData>)(list), (id));
							if (reflectionBagData != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_05cc;
						}
						case 20:
							obj = null;
							goto IL_072e;
						case 8:
							if ((UnityEngine.Object)(reflectionCardBagSelectPanel.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 23;
							continue;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_05f0;
						case 25:
							eTTask3 = ((ETTask<NetworkResult<ZoneChessBagInfoResp>>)(((NetworkComponent)(<network>5__2)).SendAsync<ZoneChessBagInfoResp>(((uint)(51425281)), (IMsg)(new ZoneChessBagInfoReq()), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneChessBagInfoResp>>)(eTTask3)).IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_06d9;
						case 11:
							((ETTask)(eTTask)).GetResult();
							if (IsUnlockSessionCurrent2())
							{
								num2 = 18;
								continue;
							}
							break;
						case 18:
							num3 = ((ReflectionCardBagSelectPanel)(reflectionCardBagSelectPanel)).FindBagIndex((id));
							if (num3 >= 0)
							{
								num2 = 22;
								continue;
							}
							break;
						case 24:
							eTTask3 = (ETTask<NetworkResult<ZoneChessBagInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_06d9;
						default:
						{
							<>8__1 = new <>c__DisplayClass76_0();
							<>8__1.<>4__this = <>4__this;
							<>8__1.unlockSession = reflectionCardBagSelectPanel._bagUnlockSession;
							ZoneChessBagUnlockReq zoneChessBagUnlockReq = new ZoneChessBagUnlockReq();
							((ZoneChessBagUnlockReq)(zoneChessBagUnlockReq)).BagSlot = (id);
							<network>5__2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<NetworkComponent>();
							eTTask2 = ((ETTask<NetworkResult<ZoneChessBagUnlockResp>>)(((NetworkComponent)(<network>5__2)).SendAsync<ZoneChessBagUnlockResp>(((uint)(51425282)), (IMsg)(zoneChessBagUnlockReq), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneChessBagUnlockResp>>)(eTTask2)).IsCompleted)
							{
								num2 = 27;
								continue;
							}
							goto IL_0116;
						}
						case 0:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 17:
							{
								<unlockedBag>5__3.State = ExprUtility.Multiply((-1691519837), (0));
								reflectionCardBagSelectPanel.item_ReflectionCardBagDatas[num3] = <unlockedBag>5__3;
								((ReflectionCardBagSelectPanel)(reflectionCardBagSelectPanel)).SortGrowthRoadBagList((List<ReflectionBagData>)(reflectionCardBagSelectPanel.item_ReflectionCardBagDatas));
								((HashSet<int>)(reflectionCardBagSelectPanel._pendingBagUnlockAnimations)).Add((id));
								((ReflectionCardBagSelectPanel)(reflectionCardBagSelectPanel)).RefreshBags();
								break;
							}
							IL_0116:
							num2 = 21;
							continue;
							IL_06d9:
							num2 = 19;
							continue;
							IL_072e:
							obj2 = obj;
							num2 = 26;
							continue;
							IL_05f0:
							num2 = 11;
							continue;
							IL_05cc:
							num2 = 13;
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
					<>8__1 = null;
					<network>5__2 = null;
					<unlockedBag>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>8__1 = null;
				<network>5__2 = null;
				<unlockedBag>5__3 = null;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
				bool IsUnlockSessionCurrent()
				{
					int num6 = 0;
					while (true)
					{
						switch (num6)
						{
						default:
							num6 = ((((<>c__DisplayClass76_0)(object)this).unlockSession == ((<>c__DisplayClass76_0)(object)this).<>4__this._bagUnlockSession) ? 2 : 1);
							break;
						case 2:
							return (UnityEngine.Object)(((<>c__DisplayClass76_0)(object)this).<>4__this.OwnerGameObject) != (UnityEngine.Object)(null);
						case 1:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
					}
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

		private List<ReflectionBagData> item_ReflectionCardBagDatas = new List<ReflectionBagData>();

		private const int MaxChessCount = 5;

		public List<ReflectionBagCardData> select_CardDatas = new List<ReflectionBagCardData>();

		private int bagID;

		public int expendMemoryCardNum;

		public int expendMemoryCardMaxNum;

		private Action<ReflectionBagData, List<ReflectionBagCardData>> _onComplete;

		private PooledUIElementCollection<Item_ReflectionCardBlueBagGroup> _bagItems;

		private PooledUIElementCollection<Item_PageItem> _pageItems;

		private int _bagSerial;

		private bool _bagsMatching;

		private bool _scrollInitPending;

		private readonly HashSet<int> _pendingBagUnlockAnimations = new HashSet<int>();

		private int _bagUnlockSession;

		private readonly List<ETTask> _bagsWaiters = new List<ETTask>();

		private int _curBagIndex = -1;

		private int _previewBagIndex = -1;

		private bool _transitioning;

		private bool _initializingScroll;

		private ScrollRect _scrollRect;

		private readonly int _TitleTextId = 300106;

		private readonly int _WarningTextId = 301009;

		private readonly int _CardHelpTextId = 300800;

		private readonly int _RecordHelpTextId = 300801;

		private readonly int unLockCardBagID = 0x4CDB31F7 ^ 1289725923;

		private int unLockTipsTextID = 300563;

		private const int Play_ui_system_common_get_pop_expansion = 30036;

		private const int Play_ui_system_common_confirm = 30008;

		private const int Play_ui_common_cancel = 30009;

		private const int Play_ui_system_midspace_enter = 30225;

		private const int Play_ui_battle_common_tapping_middle = 30077;

		private const string UnlockBagNotEnoughTips = "解锁所需资源不足";

		private const string SelectCardTitle = "请选择要继承的心得卡";

		private const string ViewBagTitle = "中继空间";

		private ReflectionCardBagPanelMode _curMode = (ReflectionCardBagPanelMode)(1);

		private unsafe bool IsScrolling
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((UnityEngine.Object)(_scrollRect) != (UnityEngine.Object)(null) ? 3 : 1);
						break;
					case 0:
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 4:
						return DOTween.IsTweening((((ReflectionCardBagSelectPanelBase)(this)).u_ComContentRectTransform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					case 3:
					{
						Vector2 vector = ((ScrollRect)(_scrollRect)).velocity;
						num = ((((Vector2*)((nint)(&vector)))->sqrMagnitude > 1908845755) ? 0 : 4);
						break;
					}
					case 1:
						return (byte)(0) != 0;
					}
				}
			}
		}

		private bool IsViewOnly => _curMode == (ReflectionCardBagPanelMode)ExprUtility.Multiply((-1691519837), (0));

		[AsyncStateMachine(typeof(<RequestNetworkAsync>d__39))]
		public unsafe override ETTask RequestNetworkAsync()
		{
			<RequestNetworkAsync>d__39 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshBagDataList(ZoneChessBagInfo info)
		{
			item_ReflectionCardBagDatas = ServerDataConverter.GetReflectionBagDataList((RepeatedField<ZoneChessBagBagInfo>)(((ZoneChessBagInfo)(info)).BagList), (5));
			((ReflectionCardBagSelectPanel)(this)).FillEmptySlots((List<ReflectionBagData>)(item_ReflectionCardBagDatas));
			((ReflectionCardBagSelectPanel)(this)).GetBagCardMessageList((List<ReflectionBagData>)(item_ReflectionCardBagDatas));
		}

		private void SortGrowthRoadBagList(List<ReflectionBagData> bagList)
		{
			ReflectionBagSortUtil.Sort((List<ReflectionBagData>)(bagList));
		}

		private void FillEmptySlots(List<ReflectionBagData> bagList)
		{
			int num = 0;
			int num2 = default;
			ReflectionBagData reflectionBagData = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += 1;
					goto IL_006f;
				case 2:
					reflectionBagData = bagList[num2];
					if (reflectionBagData.ChessInfoList == null)
					{
						num = 6;
						break;
					}
					goto IL_0035;
				case 4:
					reflectionBagData.ChessInfoList.Add(new ReflectionBagCardData
					{
						ChessID = ExprUtility.Multiply((-1691519837), (0))
					});
					goto IL_0035;
				case 6:
					reflectionBagData.ChessInfoList = new List<ReflectionBagCardData>();
					goto IL_0035;
				case 5:
					if (num2 < bagList.Count)
					{
						num = 2;
						break;
					}
					return;
				default:
					num2 = 0;
					goto IL_006f;
				case 1:
					{
						num = ((reflectionBagData.ChessInfoList.Count >= 5) ? 3 : 4);
						break;
					}
					IL_006f:
					num = 5;
					break;
					IL_0035:
					num = 1;
					break;
				}
			}
		}

		private void GetBagCardMessageList(List<ReflectionBagData> filteredList)
		{
			int num = 1;
			List<ReflectionBagCardData> chessInfoList = default;
			int num2 = default;
			ReflectionBagCardData current = default;
			cfg.Board.CChess cChess = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					chessInfoList = filteredList[num2].ChessInfoList;
					if (chessInfoList != null)
					{
						num = 0;
						break;
					}
					goto IL_01a8;
				default:
					num2 = 0;
					goto IL_0186;
				case 0:
					{
						List<ReflectionBagCardData>.Enumerator enumerator = chessInfoList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00d9:
								num = 4;
								while (true)
								{
									switch (num)
									{
									case 5:
										Log.Error((string)($"[ReflectionCardBagSelectPanel] 找不到心得卡配置 ChessID:{current.ChessID}"));
										break;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 1;
											continue;
										}
										break;
									case 4:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_006d;
									case 3:
										cChess = ItemHelper.GetChessCfgByItemID((current.ChessID));
										num = ((cChess == null) ? 5 : 2);
										continue;
									case 2:
										((ReflectionBagCardData)(current)).SetData((cfg.Board.CChess)(cChess));
										break;
									case 1:
										if (current.ChessID > 0)
										{
											num = 3;
											continue;
										}
										break;
									}
									goto IL_00d9;
									continue;
									end_IL_006d:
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
						goto IL_01a8;
					}
					IL_0186:
					num = 1;
					goto IL_0175;
					IL_01a8:
					num = 0;
					goto IL_0175;
					IL_0175:
					switch (num)
					{
					case 1:
						goto IL_01b1;
					}
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0186;
					IL_01b1:
					if (num2 < filteredList.Count)
					{
						num = 2;
						break;
					}
					return;
				}
			}
		}

		private void RefreshCommissionTips()
		{
			CultivationViewUtil.RefreshMatchCommissionTips((RectTransform)(((ReflectionCardBagSelectPanelBase)(this)).u_ComCommissionTipsRectTransform));
		}

		private void RefreshUI()
		{
			int num = 2;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			List<ReflectionBagData> list = default;
			ReflectionBagData current = default;
			int num5 = default;
			(int, List<ReflectionBagCardData>) tuple = default;
			int num11 = default;
			ReflectionCardBagSelectPanel reflectionCardBagSelectPanel2 = default;
			int num3 = default;
			ReflectionCardBagSelectPanel reflectionCardBagSelectPanel5 = default;
			int num18 = default;
			int num20 = default;
			ReflectionCardBagSelectPanel reflectionCardBagSelectPanel6 = default;
			int curBagIndex = default;
			int num16 = default;
			ReflectionCardBagSelectPanel reflectionCardBagSelectPanel3 = default;
			int num15 = default;
			int num8 = default;
			bool flag = default;
			int num9 = default;
			HashSet<int> hashSet = default;
			ReflectionBagCardData current2 = default;
			ReflectionBagCardData reflectionBagCardData = default;
			object obj2 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI4;
				string text;
				switch (num)
				{
				case 0:
					((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
					((ReflectionCardBagSelectPanel)(this)).SortGrowthRoadBagList((List<ReflectionBagData>)(item_ReflectionCardBagDatas));
					if (_curMode == (ReflectionCardBagPanelMode)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 3;
						break;
					}
					goto IL_03cd;
				case 4:
					textMeshProUGUI4 = textMeshProUGUI3;
					text = "中继空间";
					goto IL_012d;
				case 1:
					textMeshProUGUI4 = textMeshProUGUI3;
					text = "请选择要继承的心得卡";
					goto IL_012d;
				default:
				{
					((GameObject)(((UnityEngine.Component)(((ReflectionCardBagSelectPanelBase)(this)).u_ComPanel_BottomBarRectTransform)).gameObject)).SetActive((((_curMode == (ReflectionCardBagPanelMode)(1)) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((ReflectionCardBagSelectPanelBase)(this)).u_ComNode_RecordRatingRectTransform)).gameObject)).SetActive(((((((ReflectionCardBagSelectPanel)(this)).IsViewOnly ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					TextMeshProUGUI textMeshProUGUI2 = ((ReflectionCardBagSelectPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI;
					if (!((ReflectionCardBagSelectPanel)(this)).IsViewOnly)
					{
						textMeshProUGUI3 = textMeshProUGUI2;
						num = 1;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI2;
						num = 4;
					}
					break;
				}
				case 3:
					{
						list = new List<ReflectionBagData>();
						List<ReflectionBagData>.Enumerator enumerator = item_ReflectionCardBagDatas.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0196:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0159;
										}
										num = 2;
										continue;
									default:
										current = enumerator.Current;
										if (current.State == 0)
										{
											num = 0;
											continue;
										}
										break;
									case 0:
										list.Add(current);
										break;
									}
									goto IL_0196;
									continue;
									end_IL_0159:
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
						num = 4;
						goto IL_01eb;
					}
					IL_01eb:
					while (true)
					{
						int num6;
						int num14;
						int num17;
						ReflectionCardBagSelectPanel reflectionCardBagSelectPanel4;
						int num19;
						int num21;
						int num22;
						int num2;
						ReflectionCardBagSelectPanel reflectionCardBagSelectPanel;
						int num4;
						switch (num)
						{
						case 8:
							num6 = num5;
							if (tuple.Item2 != null)
							{
								num5 = num6;
								num = 14;
								continue;
							}
							goto IL_04a5;
						case 2:
							tuple = ((ScenarioComponent)(((Entity)(YIUIComponent.ClientScene)).ScenarioComp())).GetStartupChessBag();
							_curBagIndex = ((ReflectionCardBagSelectPanel)(this)).FindBagIndex((tuple.Item1));
							num14 = ((((_curBagIndex < 0) ? 1 : 0) == 0) ? 1 : 0);
							if (num14 == 0)
							{
								num11 = num14;
								num = 7;
								continue;
							}
							goto IL_0449;
						case 0:
						{
							int num10 = num11;
							if (_curBagIndex < 0)
							{
								reflectionCardBagSelectPanel2 = this;
								num3 = num10;
								num = 13;
							}
							else
							{
								reflectionCardBagSelectPanel2 = this;
								num3 = num10;
								num = 3;
							}
							continue;
						}
						case 7:
						{
							int num23 = num11;
							if (item_ReflectionCardBagDatas.Count <= 0)
							{
								reflectionCardBagSelectPanel5 = this;
								num18 = num23;
								num = 5;
							}
							else
							{
								reflectionCardBagSelectPanel5 = this;
								num18 = num23;
								num = 9;
							}
							continue;
						}
						case 9:
							num17 = num18;
							reflectionCardBagSelectPanel4 = reflectionCardBagSelectPanel5;
							num19 = 0;
							goto IL_0437;
						case 14:
							num21 = num5;
							num22 = ((tuple.Item2.Count > 0) ? 1 : 0);
							goto IL_04b3;
						case 15:
							num21 = num5;
							num22 = 0;
							goto IL_04b3;
						case 11:
							num14 = num20;
							reflectionCardBagSelectPanel6._curBagIndex = curBagIndex;
							goto IL_0449;
						case 5:
							num17 = num18;
							reflectionCardBagSelectPanel4 = reflectionCardBagSelectPanel5;
							num19 = -1;
							goto IL_0437;
						case 6:
							num6 = num16;
							reflectionCardBagSelectPanel3.bagID = num15;
							_previewBagIndex = _curBagIndex;
							((ReflectionCardBagSelectPanel)(this)).GetStartupMemoryCard();
							select_CardDatas = new List<ReflectionBagCardData>();
							if (num6 == 0)
							{
								num5 = num6;
								num = 8;
								continue;
							}
							goto IL_04a5;
						case 3:
							num2 = num3;
							reflectionCardBagSelectPanel = reflectionCardBagSelectPanel2;
							num4 = item_ReflectionCardBagDatas[_curBagIndex].BagID;
							goto IL_0477;
						case 10:
						{
							int num7 = num8;
							flag = (byte)num9 != 0;
							hashSet = new HashSet<int>();
							if (num7 != 0)
							{
								num = 12;
								continue;
							}
							goto IL_06ae;
						}
						case 12:
							if (tuple.Item2 != null)
							{
								num = 1;
								continue;
							}
							goto IL_06ae;
						case 13:
							num2 = num3;
							reflectionCardBagSelectPanel = reflectionCardBagSelectPanel2;
							num4 = -1;
							goto IL_0477;
						case 1:
							{
								List<ReflectionBagCardData>.Enumerator enumerator2 = tuple.Item2.GetEnumerator();
								try
								{
									while (true)
									{
										IL_055c:
										num = 1;
										while (true)
										{
											object obj3;
											switch (num)
											{
											default:
												current2 = enumerator2.Current;
												if (current2 == null)
												{
													obj3 = null;
													goto IL_05b6;
												}
												num = 2;
												continue;
											case 1:
												if (enumerator2.MoveNext())
												{
													num = 4;
													continue;
												}
												goto end_IL_04d9;
											case 3:
												flag = (byte)(1) != 0;
												break;
											case 6:
												reflectionBagCardData = (ReflectionBagCardData)obj2;
												if (reflectionBagCardData != null)
												{
													num = 0;
													continue;
												}
												goto IL_0546;
											case 2:
												obj3 = ((ReflectionCardBagSelectPanel)(this)).FindBagCard((_curBagIndex), (current2.ChessID));
												goto IL_05b6;
											case 5:
												select_CardDatas.Add(reflectionBagCardData);
												break;
											case 0:
												{
													if (((HashSet<int>)(hashSet)).Add((reflectionBagCardData.ChessID)))
													{
														num = 5;
														continue;
													}
													goto IL_0546;
												}
												IL_05b6:
												obj2 = obj3;
												num = 6;
												continue;
												IL_0546:
												num = 3;
												continue;
											}
											goto IL_055c;
											continue;
											end_IL_04d9:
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
								goto IL_06ae;
							}
							IL_04a5:
							num5 = num6;
							num = 15;
							continue;
							IL_06ae:
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									((ReflectionCardBagSelectPanel)(this)).RecalcExpend();
									if (expendMemoryCardNum > expendMemoryCardMaxNum)
									{
										num = 3;
										break;
									}
									goto IL_0696;
								case 1:
								{
									int num12 = ExprUtility.Multiply((-1691519837), (0));
									int num13 = ExprUtility.Multiply((-1691519837), (0));
									TraceRt.ViewEnter((350725875));
									UIHelper.ShowTips((string)("原选择的心得卡已失效或评分不足，请重新选择"), (TipsMode)(num12), (num13));
									TraceRt.ViewExit();
									return;
								}
								case 3:
									select_CardDatas.Clear();
									((ReflectionCardBagSelectPanel)(this)).RecalcExpend();
									flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									goto IL_0696;
								case 2:
									{
										_scrollInitPending = (byte)(1) != 0;
										((ReflectionCardBagSelectPanel)(this)).RefreshBags();
										((ReflectionCardBagSelectPanel)(this)).RefreshPageItems();
										((ReflectionCardBagSelectPanel)(this)).RefreshRatingText();
										((ReflectionCardBagSelectPanel)(this)).RefreshCommissionTips();
										if (flag)
										{
											num = 1;
											break;
										}
										return;
									}
									IL_0696:
									num = 2;
									break;
								}
							}
							IL_0449:
							num11 = num14;
							num = 0;
							continue;
							IL_0477:
							num15 = num4;
							reflectionCardBagSelectPanel3 = reflectionCardBagSelectPanel;
							num16 = num2;
							num = 6;
							continue;
							IL_04b3:
							num9 = num22;
							num8 = num21;
							num = 10;
							continue;
							IL_0437:
							curBagIndex = num19;
							reflectionCardBagSelectPanel6 = reflectionCardBagSelectPanel4;
							num20 = num17;
							num = 11;
							continue;
						}
						break;
					}
					item_ReflectionCardBagDatas = list;
					goto IL_03cd;
					IL_03cd:
					num = 2;
					goto IL_01eb;
					IL_012d:
					obj = text;
					textMeshProUGUI = textMeshProUGUI4;
					num = 0;
					break;
				}
			}
		}

		private ReflectionBagCardData FindBagCard(int index, int chessID)
		{
			int num = 2;
			<>c__DisplayClass46_0 obj2 = default;
			ReflectionBagCardData reflectionBagCardData = default;
			List<ReflectionBagCardData> list = default;
			object obj = default;
			while (true)
			{
				object obj3;
				switch (num)
				{
				case 6:
					if (ItemHelper.GetChessCfgByItemID((obj2.chessID)) == null)
					{
						goto IL_00c0;
					}
					return reflectionBagCardData;
				case 1:
					if (reflectionBagCardData.Cost >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 6;
						break;
					}
					goto IL_00c0;
				case 5:
					if (obj2.chessID > 0)
					{
						num = 4;
						break;
					}
					goto IL_0124;
				case 7:
					if (index < item_ReflectionCardBagDatas.Count)
					{
						num = 5;
						break;
					}
					goto IL_0124;
				case 3:
					obj3 = list.Find(obj2.<FindBagCard>b__0);
					goto IL_013e;
				case 0:
					obj3 = null;
					goto IL_013e;
				default:
					obj2 = new <>c__DisplayClass46_0();
					obj2.chessID = chessID;
					if (index >= 0)
					{
						num = 7;
						break;
					}
					goto IL_0124;
				case 4:
				{
					List<ReflectionBagCardData> chessInfoList = item_ReflectionCardBagDatas[index].ChessInfoList;
					if (chessInfoList == null)
					{
						list = chessInfoList;
						num = 0;
					}
					else
					{
						list = chessInfoList;
						num = 3;
					}
					break;
				}
				case 8:
					{
						reflectionBagCardData = (ReflectionBagCardData)obj;
						if (reflectionBagCardData != null)
						{
							num = 1;
							break;
						}
						goto IL_00c0;
					}
					IL_0124:
					return null;
					IL_013e:
					obj = obj3;
					num = 8;
					break;
					IL_00c0:
					return null;
				}
			}
		}

		private void RecalcExpend()
		{
			switch (0)
			{
			default:
			{
				expendMemoryCardNum = ExprUtility.Multiply((-1691519837), (0));
				List<ReflectionBagCardData>.Enumerator enumerator = select_CardDatas.GetEnumerator();
				try
				{
					ReflectionBagCardData current = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 1;
									continue;
								}
								break;
							case 1:
								expendMemoryCardNum += current.Cost;
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return;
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

		private int FindBagIndex(int findBagID)
		{
			int num2 = default;
						goto __obf_state_296_default;
			__obf_state_296_default:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0097;
			__obf_state_296_2:
				if (item_ReflectionCardBagDatas[num2].BagID != findBagID)
				{
					goto __obf_state_296_1;
				}
				return num2;
			__obf_state_296_0:
				if (num2 < item_ReflectionCardBagDatas.Count)
				{
					goto __obf_state_296_2;
				}
				return -1;
			__obf_state_296_1:
				{
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0097;
				}
			IL_0097:
				goto __obf_state_296_0;


		}

		private void RefreshBags()
		{
			((ETTask)(((ReflectionCardBagSelectPanel)(this)).RefreshBagsAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<RefreshBagsAsync>d__50))]
		private unsafe ETTask RefreshBagsAsync()
		{
			<RefreshBagsAsync>d__50 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void PlayPendingBagUnlockAnimations()
		{
			int num2 = default;
			Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup = default;
			ReflectionBagData reflectionBagData = default;
						goto __obf_state_297_default;
			__obf_state_297_6:
				if (!_transitioning)
				{
					goto __obf_state_297_5;
				}
				goto IL_012d;
			__obf_state_297_1:
				_curBagIndex = ((ReflectionCardBagSelectPanel)(this)).FindBagIndex((bagID));
				_previewBagIndex = num2;
				((ReflectionCardBagSelectPanel)(this)).InitializeBagScroll((num2));
				((ReflectionCardBagSelectPanel)(this)).RefreshPageItems();
				goto IL_0059;
			__obf_state_297_9:
				item_ReflectionCardBlueBagGroup = ((PooledUIElementCollection<Item_ReflectionCardBlueBagGroup>)(_bagItems))[(num2)];
				reflectionBagData = ((Item_ReflectionCardBlueBagGroup)(item_ReflectionCardBlueBagGroup)).ItemData;
				if (reflectionBagData != null)
				{
					goto __obf_state_297_4;
				}
				goto IL_00c0;
			__obf_state_297_11:
				if (((HashSet<int>)(_pendingBagUnlockAnimations)).Remove((reflectionBagData.BagID)))
				{
					goto __obf_state_297_2;
				}
				goto IL_00c0;
			__obf_state_297_default:
				if (((HashSet<int>)(_pendingBagUnlockAnimations)).Count == 0)
				{
					return;
				}
				goto __obf_state_297_0;
			__obf_state_297_12:
				((ETTask)(((Item_ReflectionCardBlueBagGroup)(item_ReflectionCardBlueBagGroup)).PlayBagUnlockAnimationAsync((reflectionBagData.BagID)))).Coroutine();
				goto IL_00c0;
			__obf_state_297_7:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_00b5;
			__obf_state_297_5:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00b5;
			__obf_state_297_0:
				if (((UIBase)(this)).ActiveSelf)
				{
					goto __obf_state_297_6;
				}
				goto IL_012d;
			__obf_state_297_3:
				if (num2 < ((PooledUIElementCollection<Item_ReflectionCardBlueBagGroup>)(_bagItems)).Count)
				{
					goto __obf_state_297_9;
				}
				goto IL_012d;
			__obf_state_297_8:
				if (!reflectionBagData.IsPrivilegeBag)
				{
					goto __obf_state_297_11;
				}
				goto IL_00c0;
			__obf_state_297_4:
				if (reflectionBagData.State == 0)
				{
					goto __obf_state_297_8;
				}
				goto IL_00c0;
			__obf_state_297_2:
				if (num2 == ((ReflectionCardBagSelectPanel)(this)).FindBagIndex((reflectionBagData.BagID)))
				{
					goto __obf_state_297_1;
				}
				goto IL_0059;
			__obf_state_297_13:
				{
					((ReflectionCardBagSelectPanel)(this)).RestorePendingBagUnlockPresentation();
					return;
				}
			IL_012d:
				goto __obf_state_297_13;
			IL_00c0:
				goto __obf_state_297_7;
			IL_00b5:
				goto __obf_state_297_3;
			IL_0059:
				goto __obf_state_297_12;


		}

		private void RestorePendingBagUnlockPresentation()
		{
			int num = 0;
			Item_ReflectionCardBlueBagGroup current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((HashSet<int>)(_pendingBagUnlockAnimations)).Count == 0)
					{
						return;
					}
					break;
				case 1:
				{
					using (IEnumerator<Item_ReflectionCardBlueBagGroup> enumerator = _bagItems.GetEnumerator())
					{
						while (true)
						{
							IL_0096:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (((HashSet<int>)(_pendingBagUnlockAnimations)).Remove((((Item_ReflectionCardBlueBagGroup)(current)).ItemData.BagID)))
									{
										num = 3;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									if (((Item_ReflectionCardBlueBagGroup)(current)).ItemData != null)
									{
										num = 0;
										continue;
									}
									break;
								case 2:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0052;
									}
									num = 1;
									continue;
								case 3:
									((Item_ReflectionCardBlueBagGroup)(current)).ResetBagUnlockPresentation();
									if (((HashSet<int>)(_pendingBagUnlockAnimations)).Count == 0)
									{
										return;
									}
									break;
								}
								goto IL_0096;
								continue;
								end_IL_0052:
								break;
							}
							break;
						}
					}
					switch (0)
					{
					}
					((HashSet<int>)(_pendingBagUnlockAnimations)).Clear();
					return;
				}
				}
				num = 1;
			}
		}

		private ETTask WaitBagsMatchedAsync()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!_bagsMatching) ? 1 : 2);
					break;
				case 1:
					return ETTask.CompletedTask;
				case 2:
				{
					ETTask eTTask = ETTask.Create((((byte)(1))) != 0);
					_bagsWaiters.Add(eTTask);
					return eTTask;
				}
				}
			}
		}

		private void NotifyBagsWaiters()
		{
			int num = 1;
			ETTask[] array2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_bagsWaiters.Count == 0)
					{
						return;
					}
					num = 0;
					continue;
				case 2:
					((ETTask)(array2[num2])).SetResult();
					num2 += 1;
					break;
				case 3:
					if (num2 < array2.Length)
					{
						num = 2;
						continue;
					}
					return;
				case 0:
				{
					ETTask[] array = _bagsWaiters.ToArray();
					_bagsWaiters.Clear();
					array2 = array;
					num2 = 0;
					break;
				}
				}
				num = 3;
			}
		}

		private void OnBagPreview(int index, RectTransform rect)
		{
						goto __obf_state_298_default;
			__obf_state_298_3:
				if (index != _previewBagIndex)
				{
					goto __obf_state_298_5;
				}
				goto IL_003c;
			__obf_state_298_4:
				if (index < ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_298_1;
			__obf_state_298_5:
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30136), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
				goto IL_003c;
			__obf_state_298_1:
				if (index >= item_ReflectionCardBagDatas.Count)
				{
					return;
				}
				goto __obf_state_298_3;
			__obf_state_298_default:
				if (!_initializingScroll)
				{
					goto __obf_state_298_4;
				}
				return;
			__obf_state_298_2:
				{
					_previewBagIndex = index;
					((ReflectionCardBagSelectPanel)(this)).RefreshPageItems();
					return;
				}
			IL_003c:
				goto __obf_state_298_2;


		}

		private void OnItemClick(int sourceBagID)
		{
			int num = 4;
			ReflectionBagData reflectionBagData = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					((ReflectionCardBagSelectPanel)(this)).onClickUnlock((reflectionBagData.BagID));
					return;
				default:
					num2 = ((ReflectionCardBagSelectPanel)(this)).FindBagIndex((sourceBagID));
					reflectionBagData = item_ReflectionCardBagDatas[num2];
					if (reflectionBagData.State == 2)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					num = ((((CChessBagConf)(((TbChessBagConf)(((Tables)(CfgManager.tables)).TbChessBagConf)).GetOrDefault((reflectionBagData.BagID)))).BagUnlockPrice == 0) ? 5 : 0);
					continue;
				case 3:
				{
					string text = ((cfg.common.Text)(((TbText)(((Tables)(CfgManager.tables)).TbText)).GetOrDefault((unLockCardBagID)))).Zh;
					int num5 = 0;
					int num6 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((254292526));
					UIHelper.ShowTips((string)(text), (TipsMode)(num5), (num6));
					TraceRt.ViewExit();
					return;
				}
				case 5:
				{
					int num3 = 0;
					int num4 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((ExprUtility.Multiply((1908316837), (211872714))));
					UIHelper.ShowTips((string)("需要激活教练考核的中继空间特权才可使用此中继空间"), (TipsMode)(num3), (num4));
					TraceRt.ViewExit();
					return;
				}
				case 2:
					if (item_ReflectionCardBagDatas[num2 - (1)].State == 2)
					{
						num = 3;
						continue;
					}
					break;
				case 0:
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						continue;
					}
					break;
				}
				num = 6;
			}
		}

		private void OnCardClick(int sourceBagID, ReflectionBagCardData card)
		{
			int num = 8;
			ReflectionBagCardData reflectionBagCardData = default;
			<>c__DisplayClass57_0 obj = default;
			int num2 = default;
			int num4 = default;
			bool flag = default;
			int num3 = default;
			int num7 = default;
			while (true)
			{
				int num5;
				int num10;
				switch (num)
				{
				case 18:
					if (reflectionBagCardData != obj.card)
					{
						return;
					}
					num = 13;
					break;
				case 6:
					num2 = num4;
					if (num2 >= 0)
					{
						num = 16;
						break;
					}
					if (!flag)
					{
						num = 17;
						break;
					}
					num5 = expendMemoryCardMaxNum;
					goto IL_042d;
				case 11:
					if (select_CardDatas.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 10;
						break;
					}
					goto IL_0109;
				case 7:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Xor((-440005752), (-439997305))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					num3 = ((ReflectionCardBagSelectPanel)(this)).FindBagIndex((sourceBagID));
					reflectionBagCardData = ((ReflectionCardBagSelectPanel)(this)).FindBagCard((num3), (obj.card.ChessID));
					if (reflectionBagCardData != null)
					{
						num = 18;
						break;
					}
					return;
				case 10:
				{
					int num8 = ExprUtility.Multiply((-1691519837), (0));
					int num9 = 0;
					TraceRt.ViewEnter((ExprUtility.Multiply((-218666791), (-1366859433))));
					UIHelper.ShowTips((string)("切换背包，之前选择作废"), (TipsMode)(num8), (num9));
					TraceRt.ViewExit();
					goto IL_0109;
				}
				case 14:
					DungeonNewbieGuide.FireComplete((string)("u_EventClick_ExpCard"));
					return;
				default:
					obj = new <>c__DisplayClass57_0();
					obj.card = card;
					if (_transitioning)
					{
						return;
					}
					num = 15;
					break;
				case 1:
					((ReflectionCardBagSelectPanel)(this)).RecalcExpend();
					((ReflectionCardBagSelectPanel)(this)).RefreshBags();
					((ReflectionCardBagSelectPanel)(this)).RefreshRatingText();
					if (_previewBagIndex != num3)
					{
						num = 5;
						break;
					}
					goto IL_01e6;
				case 13:
					flag = ((sourceBagID == bagID) ? 1 : 0) == 0;
					if (flag)
					{
						num10 = -1;
						goto IL_041f;
					}
					num = 3;
					break;
				case 17:
					num5 = ExprUtility.Subtract((expendMemoryCardMaxNum), (expendMemoryCardNum));
					goto IL_042d;
				case 0:
				{
					string text = Lang.GetText((_WarningTextId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					int num11 = 0;
					int num12 = 0;
					TraceRt.ViewEnter((419233533));
					UIHelper.ShowTips((string)(text), (TipsMode)(num11), (num12));
					TraceRt.ViewExit();
					return;
				}
				case 12:
					select_CardDatas.Add(reflectionBagCardData);
					goto IL_0068;
				case 3:
					num10 = select_CardDatas.FindIndex(obj.<OnCardClick>b__0);
					goto IL_041f;
				case 2:
				{
					int num6 = num7;
					if (obj.card.Cost > num6)
					{
						num = 0;
						break;
					}
					if (flag)
					{
						num = 11;
						break;
					}
					goto IL_03c0;
				}
				case 9:
					if (select_CardDatas.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 14;
						break;
					}
					return;
				case 5:
					((ReflectionCardBagSelectPanel)(this)).MoveToBag((num3));
					goto IL_01e6;
				case 15:
					if (((ReflectionCardBagSelectPanel)(this)).IsViewOnly)
					{
						return;
					}
					num = 7;
					break;
				case 4:
					select_CardDatas.Clear();
					bagID = sourceBagID;
					_curBagIndex = num3;
					goto IL_03c0;
				case 16:
					{
						select_CardDatas.RemoveAt(num2);
						goto IL_0068;
					}
					IL_042d:
					num7 = num5;
					num = 2;
					break;
					IL_03c0:
					num = 12;
					break;
					IL_0068:
					num = 1;
					break;
					IL_041f:
					num4 = num10;
					num = 6;
					break;
					IL_0109:
					num = 4;
					break;
					IL_01e6:
					num = 9;
					break;
				}
			}
		}

		private void OnCardPress(ReflectionBagCardData card, RectTransform cardRect)
		{
						goto __obf_state_299_default;
			__obf_state_299_default:
				if (!_transitioning)
				{
					goto __obf_state_299_1;
				}
				return;
			__obf_state_299_4:
				if (card.ChessID > 0)
				{
					goto __obf_state_299_2;
				}
				return;
			__obf_state_299_2:
				if (!(UnityEngine.Object)(cardRect) == (UnityEngine.Object)(null))
				{
					goto __obf_state_299_3;
				}
				return;
			__obf_state_299_1:
				if (!((ReflectionCardBagSelectPanel)(this)).IsScrolling && card != null)
				{
					goto __obf_state_299_4;
				}
				return;
			__obf_state_299_3:
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30077), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
				Item_ReflectionCardBlueBagGroup.ShowCardTips((ReflectionBagCardData)(card), (RectTransform)(cardRect));
				return;


		}

		private void RefreshPageItems()
		{
			((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<ReflectionBagData>)(item_ReflectionCardBagDatas), (PooledUIElementCollection<Item_PageItem>)(_pageItems), (Action<ReflectionBagData, Item_PageItem, int>)(new Action<ReflectionBagData, Item_PageItem, int>(SetPageItemData)), (RectTransform)(((ReflectionCardBagSelectPanelBase)(this)).u_ComSlot_PageYIUIMatchUIElementSlot.rectTransform), (default)))).Coroutine();
		}

		private void SetPageItemData(ReflectionBagData data, Item_PageItem item, int idx)
		{
			((Item_PageItem)(item)).SetData((((idx == _previewBagIndex) ? ((byte)1) : ((byte)0))) != 0);
		}

		private void RefreshRatingText()
		{
			((TMP_Text)(((ReflectionCardBagSelectPanelBase)(this)).u_ComTxt_RaringNumTextMeshProUGUI)).text = (string)(ZString.Format((string)("( {0}/{1} )"), (expendMemoryCardNum), (expendMemoryCardMaxNum)));
		}

		protected override void Initialize()
		{
			_bagItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_ReflectionCardBlueBagGroup>((UIBase)(this));
			_pageItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_PageItem>((UIBase)(this));
			CScrollViewOneCenter cScrollViewOneCenter = ((ReflectionCardBagSelectPanelBase)(this)).u_ComScrollView_CardsCScrollViewOneCenter;
			_scrollRect = ((UnityEngine.Component)(cScrollViewOneCenter)).GetComponent<ScrollRect>();
			cScrollViewOneCenter.centerScale = 1908845755;
			cScrollViewOneCenter.otherScale = 1908845755;
			((CScrollViewOneCenter)(cScrollViewOneCenter)).scrollCallback += (Action<int, RectTransform>)(new Action<int, RectTransform>(OnBagPreview));
			((Btn_Common_Big)(((ReflectionCardBagSelectPanelBase)(this)).u_UIBtn_Common_Big)).SetBtnAction((UnityAction)(new UnityAction(OnClickBtnBig)));
			((Panel_Back)(((ReflectionCardBagSelectPanelBase)(this)).u_UIPanel_Back)).SetClickBack((System.Action)(new System.Action(OnEventBackBtnClickAction)));
			((Panel_Back)(((ReflectionCardBagSelectPanelBase)(this)).u_UIPanel_Back)).SetClickHome((System.Action)(new System.Action(OnEventHomeBtnClickAction)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private int FindGuideBagIndex()
		{
			int num = 9;
			int num2 = default;
			List<ReflectionBagCardData> list3 = default;
			Predicate<ReflectionBagCardData> match = default;
			List<ReflectionBagCardData> list = default;
			ReflectionBagData reflectionBagData = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				List<ReflectionBagCardData> list2;
				Predicate<ReflectionBagCardData> predicate;
				switch (num)
				{
				case 6:
					obj = null;
					goto IL_0160;
				default:
					num2 = 0;
					goto IL_0087;
				case 4:
					num = ((num2 < item_ReflectionCardBagDatas.Count) ? 0 : 7);
					break;
				case 10:
					list2 = list3;
					predicate = <>c.<>9__63_0;
					if (predicate == null)
					{
						match = predicate;
						list = list2;
						num = 1;
						break;
					}
					goto IL_017c;
				case 0:
				{
					ReflectionBagData reflectionBagData2 = item_ReflectionCardBagDatas[num2];
					if (reflectionBagData2 == null)
					{
						reflectionBagData = reflectionBagData2;
						num = 6;
					}
					else
					{
						reflectionBagData = reflectionBagData2;
						num = 5;
					}
					break;
				}
				case 11:
					list3 = (List<ReflectionBagCardData>)obj2;
					if (list3 != null)
					{
						num = 10;
						break;
					}
					goto IL_00f8;
				case 1:
					list2 = list;
					predicate = (<>c.<>9__63_0 = (ReflectionBagCardData c) => ((c == null) ? 0 : 1) switch
					{
						0 => (byte)(0) != 0, 
						_ => c.ChessID > 0, 
					});
					goto IL_017c;
				case 5:
					obj = reflectionBagData.ChessInfoList;
					goto IL_0160;
				case 7:
					if (item_ReflectionCardBagDatas.Count > 0)
					{
						num = 3;
						break;
					}
					return -1;
				case 2:
					if (list.Exists(match))
					{
						return num2;
					}
					goto IL_00f8;
				case 8:
					num2 += 1;
					goto IL_0087;
				case 3:
					{
						return 0;
					}
					IL_0087:
					num = 4;
					break;
					IL_017c:
					match = predicate;
					list = list2;
					num = 2;
					break;
					IL_00f8:
					num = 8;
					break;
					IL_0160:
					obj2 = obj;
					num = 11;
					break;
				}
			}
		}

		private void ScrollToGuideBag()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!DungeonNewbieGuide.IsSpaceGuideRunning)
					{
						return;
					}
					num = 2;
					break;
				case 1:
					if (num2 != ((CScrollViewOneCenter)(((ReflectionCardBagSelectPanelBase)(this)).u_ComScrollView_CardsCScrollViewOneCenter)).CurCenterChildIndex)
					{
						num = 0;
						break;
					}
					return;
				case 2:
					num2 = ((ReflectionCardBagSelectPanel)(this)).FindGuideBagIndex();
					if (num2 >= 0)
					{
						num = 1;
						break;
					}
					return;
				case 0:
				{
					CScrollViewOneCenter cScrollViewOneCenter = ((ReflectionCardBagSelectPanelBase)(this)).u_ComScrollView_CardsCScrollViewOneCenter;
					float smoothTime = cScrollViewOneCenter.smoothTime;
					try
					{
						switch (0)
						{
						}
						cScrollViewOneCenter.smoothTime = 1913848805;
						((ReflectionCardBagSelectPanel)(this)).MoveToBag((num2));
						return;
					}
					finally
					{
						switch (0)
						{
						default:
							cScrollViewOneCenter.smoothTime = smoothTime;
							break;
						}
					}
				}
				}
			}
		}

		private void OnFindGuideTarget(Evt_NewbieGuideFindTargetUI evt)
		{
			Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup = default;
			int num2 = default;
						goto __obf_state_300_default;
			__obf_state_300_2:
				if (((GameObject)(item_ReflectionCardBlueBagGroup.OwnerGameObject)).activeInHierarchy)
				{
					goto __obf_state_300_8;
				}
				return;
			__obf_state_300_7:
				if (num2 >= ((PooledUIElementCollection<Item_ReflectionCardBlueBagGroup>)(_bagItems)).Count)
				{
					return;
				}
				goto __obf_state_300_1;
			__obf_state_300_9:
				if (evt.Type != (EGuideSpecialTargetType)(0x32E514F2 ^ 853639355))
				{
					return;
				}
				goto __obf_state_300_4;
			__obf_state_300_1:
				item_ReflectionCardBlueBagGroup = ((PooledUIElementCollection<Item_ReflectionCardBlueBagGroup>)(_bagItems))[(num2)];
				if (item_ReflectionCardBlueBagGroup != null)
				{
					goto __obf_state_300_5;
				}
				return;
			__obf_state_300_8:
				evt.Result = item_ReflectionCardBlueBagGroup.OwnerRectTransform;
				return;
			__obf_state_300_5:
				if ((UnityEngine.Object)(item_ReflectionCardBlueBagGroup.OwnerGameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_300_2;
				}
				return;
			__obf_state_300_4:
				if (!(UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null))
				{
					goto __obf_state_300_0;
				}
				return;
			__obf_state_300_0:
				if (((GameObject)(OwnerGameObject)).activeInHierarchy)
				{
					goto __obf_state_300_3;
				}
				return;
			__obf_state_300_3:
				num2 = ((ReflectionCardBagSelectPanel)(this)).FindGuideBagIndex();
				if (num2 >= 0)
				{
					goto __obf_state_300_7;
				}
				return;
			__obf_state_300_default:
				if (!(UnityEngine.Object)(evt.Result) != (UnityEngine.Object)(null))
				{
					goto __obf_state_300_9;
				}
				return;


		}

		private void InitializeBagScroll(int? previewIndex = null)
		{
			int num = 0;
			CScrollViewOneCenter cScrollViewOneCenter = default;
			ReflectionCardBagSelectPanel reflectionCardBagSelectPanel3 = default;
			int? num4 = default;
			ReflectionCardBagSelectPanel reflectionCardBagSelectPanel = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					cScrollViewOneCenter = ((ReflectionCardBagSelectPanelBase)(this)).u_ComScrollView_CardsCScrollViewOneCenter;
					bool flag = (cScrollViewOneCenter.canDrag = item_ReflectionCardBagDatas.Count > ExprUtility.Multiply((-1691519837), (0)));
					((Behaviour)(_scrollRect)).enabled = ((flag ? ((byte)1) : ((byte)0))) != 0;
					((ReflectionCardBagSelectPanel)(this)).StopBagScroll();
					if (!flag)
					{
						return;
					}
					break;
				}
				case 1:
				{
					Canvas.ForceUpdateCanvases();
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((ReflectionCardBagSelectPanelBase)(this)).u_ComContentRectTransform));
					float smoothTime = cScrollViewOneCenter.smoothTime;
					_initializingScroll = (byte)(1) != 0;
					try
					{
						num = 3;
						while (true)
						{
							ReflectionCardBagSelectPanel reflectionCardBagSelectPanel2;
							int num3;
							switch (num)
							{
							case 1:
								reflectionCardBagSelectPanel2 = reflectionCardBagSelectPanel3;
								num3 = num4.GetValueOrDefault();
								goto IL_0130;
							case 0:
								reflectionCardBagSelectPanel2 = reflectionCardBagSelectPanel3;
								num3 = _curBagIndex;
								goto IL_0130;
							case 2:
								{
									((ReflectionCardBagSelectPanel)(reflectionCardBagSelectPanel)).MoveToBag((num2));
									return;
								}
								IL_0130:
								num2 = num3;
								reflectionCardBagSelectPanel = reflectionCardBagSelectPanel2;
								num = 2;
								continue;
							}
							cScrollViewOneCenter.smoothTime = 1913848805;
							((CScrollViewOneCenter)(cScrollViewOneCenter)).ManualStart();
							num4 = previewIndex;
							if (!num4.HasValue)
							{
								reflectionCardBagSelectPanel3 = this;
								num = 0;
							}
							else
							{
								reflectionCardBagSelectPanel3 = this;
								num = 1;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							cScrollViewOneCenter.smoothTime = smoothTime;
							_initializingScroll = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						}
					}
				}
				}
				num = 1;
			}
		}

		private void MoveToBag(int index)
		{
			int num = 7;
			CScrollViewOneCenter cScrollViewOneCenter = default;
			int num3 = default;
			int num2 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((CScrollViewOneCenter)(cScrollViewOneCenter)).ScrollToPrev();
					num3 -= 1;
					goto IL_0102;
				case 6:
					if (num3 <= index)
					{
						return;
					}
					num = 4;
					break;
				case 1:
					if (index >= item_ReflectionCardBagDatas.Count)
					{
						return;
					}
					num = 2;
					break;
				case 5:
					num2 = num4;
					goto IL_0083;
				case 2:
					cScrollViewOneCenter = ((ReflectionCardBagSelectPanelBase)(this)).u_ComScrollView_CardsCScrollViewOneCenter;
					num4 = ((CScrollViewOneCenter)(cScrollViewOneCenter)).CurCenterChildIndex;
					if (num4 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 5;
						break;
					}
					return;
				case 0:
					((CScrollViewOneCenter)(cScrollViewOneCenter)).ScrollToNext();
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0083;
				case 3:
					num3 = num4;
					goto IL_0102;
				default:
					if (index < 0)
					{
						return;
					}
					num = 1;
					break;
				case 8:
					{
						num = ((num2 >= index) ? 3 : 0);
						break;
					}
					IL_0102:
					num = 6;
					break;
					IL_0083:
					num = 8;
					break;
				}
			}
		}

		private void StopBagScroll()
		{
						goto __obf_state_301_default;
			__obf_state_301_2:
				if ((UnityEngine.Object)(((ReflectionCardBagSelectPanelBase)(this)).u_ComContentRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_301_1;
				}
				return;
			__obf_state_301_default:
				if ((UnityEngine.Object)(_scrollRect) != (UnityEngine.Object)(null))
				{
					goto __obf_state_301_0;
				}
				goto IL_0048;
			__obf_state_301_1:
				((UnityEngine.Component)(((ReflectionCardBagSelectPanelBase)(this)).u_ComContentRectTransform)).DOKill((((byte)(0))) != 0);
				return;
			__obf_state_301_0:
				{
					((ScrollRect)(_scrollRect)).StopMovement();
					goto IL_0048;
				}
			IL_0048:
				goto __obf_state_301_2;


		}

		protected override void OnDestroy()
		{
			int num = 3;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = 1;
					continue;
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)));
					goto case 2;
				case 1:
					((ReflectionCardBagSelectPanel)(this)).StopBagScroll();
					_bagsMatching = (byte)(0) != 0;
					((ReflectionCardBagSelectPanel)(this)).NotifyBagsWaiters();
					return;
				}
				((CScrollViewOneCenter)(((ReflectionCardBagSelectPanelBase)(this)).u_ComScrollView_CardsCScrollViewOneCenter)).scrollCallback -= (Action<int, RectTransform>)(new Action<int, RectTransform>(OnBagPreview));
				EventDispatcherComponent eventDispatcherComponent2 = YIUIComponent.EventDispatcher;
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 2;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 0;
				}
			}
		}

		private void GetStartupMemoryCard()
		{
			int num = 1;
			List<MemoryCardBriefData> list = default;
			MemoryCardBriefData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					expendMemoryCardMaxNum = 0;
					list = ((ScenarioComponent)(((Entity)(YIUIComponent.ClientScene)).ScenarioComp())).GetStartupMemoryCards();
					if (list != null)
					{
						break;
					}
					return;
				case 0:
				{
					List<MemoryCardBriefData>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									expendMemoryCardMaxNum = ExprUtility.Add((expendMemoryCardMaxNum), (((MemoryCardBriefData)(current)).Point));
									break;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									return;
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
				num = 0;
			}
		}

		public static bool HasDuplicateChessCards(List<ReflectionBagCardData> chessCards)
		{
			int num;
			if (chessCards != null)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_001e;
			IL_001e:
			num = 1;
			goto IL_0009;
			IL_0009:
			ReflectionBagCardData current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
				{
					HashSet<int> hashSet = new HashSet<int>();
					List<ReflectionBagCardData>.Enumerator enumerator = chessCards.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00bd:
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 1;
										continue;
									}
									break;
								case 3:
									if (!((HashSet<int>)(hashSet)).Add((current.ChessID)))
									{
										num = 2;
										continue;
									}
									break;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 4;
										continue;
									}
									goto end_IL_008a;
								case 2:
									return (byte)(1) != 0;
								case 1:
									if (current.ChessID > ExprUtility.Multiply((-1691519837), (0)))
									{
										num = 3;
										continue;
									}
									break;
								}
								goto IL_00bd;
								continue;
								end_IL_008a:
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
					return 0 switch
					{
						_ => (byte)(0) != 0, 
					};
				}
				}
				if (chessCards.Count > ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					num = 0;
					continue;
				}
				break;
			}
			goto IL_001e;
		}

		public static HashSet<int> GetSelectedChessIds(List<ReflectionBagCardData> chessCards)
		{
			int num = 1;
			HashSet<int> hashSet = default;
			ReflectionBagCardData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					hashSet = new HashSet<int>();
					if (chessCards == null)
					{
						return hashSet;
					}
					break;
				case 0:
				{
					List<ReflectionBagCardData>.Enumerator enumerator = chessCards.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 3:
									if (current.ChessID > 0)
									{
										num = 2;
										continue;
									}
									break;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									return hashSet;
								case 2:
									((HashSet<int>)(hashSet)).Add((current.ChessID));
									break;
								default:
									current = enumerator.Current;
									if (current != null)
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
				num = 0;
			}
		}

		private void OnClickBtnBig()
		{
			int num = 5;
			ReflectionBagCardData current = default;
			ReflectionBagCardData reflectionBagCardData = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					int num6 = ExprUtility.Multiply((-1691519837), (0));
					int num7 = 0;
					TraceRt.ViewEnter((455485888));
					UIHelper.ShowTips((string)("没有可选择的中继空间"), (TipsMode)(num6), (num7));
					TraceRt.ViewExit();
					return;
				}
				case 6:
					if (select_CardDatas.Count > 5)
					{
						goto IL_0101;
					}
					num = 4;
					break;
				case 3:
					if (((ReflectionCardBagSelectPanel)(this)).IsScrolling)
					{
						return;
					}
					num = 0;
					break;
				case 8:
					if (!ReflectionCardBagSelectPanel.HasDuplicateChessCards((List<ReflectionBagCardData>)(select_CardDatas)))
					{
						num = 6;
						break;
					}
					goto IL_0101;
				case 7:
				{
					int num8 = ExprUtility.Multiply((-1691519837), (0));
					int num9 = 0;
					TraceRt.ViewEnter((ExprUtility.Multiply((238747299), (-1111425389))));
					UIHelper.ShowTips((string)("选择的心得卡有重复或数量异常，请重新选择"), (TipsMode)(num8), (num9));
					TraceRt.ViewExit();
					return;
				}
				case 1:
					if (((ReflectionCardBagSelectPanel)(this)).FindBagIndex((bagID)) == _curBagIndex)
					{
						num = 8;
						break;
					}
					goto IL_018f;
				default:
					if (!_transitioning)
					{
						num = 3;
						break;
					}
					return;
				case 0:
					if (_curBagIndex >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						break;
					}
					goto IL_018f;
				case 4:
					{
						List<ReflectionBagCardData> list = new List<ReflectionBagCardData>();
						List<ReflectionBagCardData>.Enumerator enumerator = select_CardDatas.GetEnumerator();
						try
						{
							while (true)
							{
								IL_029a:
								num = 5;
								while (true)
								{
									object obj;
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 2;
											continue;
										}
										obj = null;
										break;
									case 0:
									{
										int num2 = 0;
										int num3 = 0;
										TraceRt.ViewEnter((429772521));
										UIHelper.ShowTips((string)("心得卡不属于当前中继空间，请重新选择"), (TipsMode)(num2), (num3));
										TraceRt.ViewExit();
										return;
									}
									case 6:
										reflectionBagCardData = (ReflectionBagCardData)obj2;
										if (reflectionBagCardData != null)
										{
											num = 4;
											continue;
										}
										goto IL_0234;
									case 5:
										if (enumerator.MoveNext())
										{
											num = 3;
											continue;
										}
										goto end_IL_01f3;
									case 2:
										obj = ((ReflectionCardBagSelectPanel)(this)).FindBagCard((_curBagIndex), (current.ChessID));
										break;
									case 4:
										if (reflectionBagCardData == current)
										{
											num = 1;
											continue;
										}
										goto IL_0234;
									case 1:
										goto IL_02f3;
										IL_0234:
										num = 0;
										continue;
									}
									obj2 = obj;
									num = 6;
									continue;
									IL_02f3:
									list.Add(reflectionBagCardData);
									goto IL_029a;
									continue;
									end_IL_01f3:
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
						num = 4;
						while (true)
						{
							switch (num)
							{
							case 0:
							{
								Action<ReflectionBagData, List<ReflectionBagCardData>> onComplete = _onComplete;
								_onComplete = null;
								onComplete(item_ReflectionCardBagDatas[_curBagIndex], list);
								goto IL_03e2;
							}
							case 3:
								if (_onComplete != null)
								{
									num = 0;
									break;
								}
								goto IL_03e2;
							default:
								((ReflectionCardBagSelectPanel)(this)).GetStartupMemoryCard();
								((ReflectionCardBagSelectPanel)(this)).RecalcExpend();
								((ReflectionCardBagSelectPanel)(this)).RefreshBags();
								((ReflectionCardBagSelectPanel)(this)).RefreshRatingText();
								num = ((expendMemoryCardNum <= expendMemoryCardMaxNum) ? 3 : 2);
								break;
							case 1:
								((ETTask)(((BasePanel)(this)).CloseAsync((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
								return;
							case 2:
								{
									string text = Lang.GetText((_WarningTextId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
									int num4 = ExprUtility.Multiply((-1691519837), (0));
									int num5 = 0;
									TraceRt.ViewEnter((182112319));
									UIHelper.ShowTips((string)(text), (TipsMode)(num4), (num5));
									TraceRt.ViewExit();
									return;
								}
								IL_03e2:
								num = 1;
								break;
							}
						}
					}
					IL_0101:
					num = 7;
					break;
					IL_018f:
					num = 2;
					break;
				}
			}
		}

		private void onClickUnlock(int id)
		{
			int num = 1;
			<>c__DisplayClass74_0 obj = default;
			CChessBagConf cChessBagConf = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass74_0();
					obj.<>4__this = this;
					obj.id = id;
					cChessBagConf = ((TbChessBagConf)(((Tables)(CfgManager.tables)).TbChessBagConf)).GetOrDefault((obj.id));
					if (cChessBagConf == null)
					{
						return;
					}
					break;
				case 0:
				{
					string text = ((cfg.common.Text)(((TbText)(((Tables)(CfgManager.tables)).TbText)).GetOrDefault((unLockTipsTextID)))).Zh;
					List<NeedGoodsItemData> list = new List<NeedGoodsItemData>
					{
						new NeedGoodsItemData
						{
							ItemId = ((CChessBagConf)(cChessBagConf)).BagUnlockItemId,
							NeedCount = ((CChessBagConf)(cChessBagConf)).BagUnlockPrice
						}
					};
					NeedGoodsPopupHelper.ShowNeedGoodsPopup((string)(text), (IReadOnlyList<NeedGoodsItemData>)(list), (Func<MessageBoxStyle, Func<ETTask>, ETTask>)(new Func<MessageBoxStyle, Func<ETTask>, ETTask>(obj.<onClickUnlock>b__0)), (string)("提示"), (string)("确 认"), (string)("取 消"), (CommonPopupState)(ExprUtility.Xor((-2097817526), (-2097817525))));
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((1952092215 ^ 0x745AE563), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					return;
				}
				}
				num = 0;
			}
		}

		private void MsgCallBack(int id, MessageBoxStyle style)
		{
			int num = 6;
			CChessBagConf cChessBagConf = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Xor((-380937662), (-380948613))), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
					return;
				case 4:
					if (style == (MessageBoxStyle)2)
					{
						num = 3;
						break;
					}
					return;
				case 0:
				{
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((147027037));
					UIHelper.ShowTips((string)("解锁所需资源不足"), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				default:
					num = ((style == (MessageBoxStyle)(1)) ? 1 : 4);
					break;
				case 1:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30008), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
					cChessBagConf = ((TbChessBagConf)(((Tables)(CfgManager.tables)).TbChessBagConf)).GetOrDefault((id));
					if (cChessBagConf == null)
					{
						return;
					}
					num = 2;
					break;
				case 5:
					((ETTask)(((ReflectionCardBagSelectPanel)(this)).SendUnlockMsg((id)))).Coroutine();
					return;
				case 2:
					num = ((((((BackpackComponent)(((Entity)(YIUIComponent.ClientScene)).BackpackComp())).GetBagItemCountByItemID((((CChessBagConf)(cChessBagConf)).BagUnlockItemId)) < ((CChessBagConf)(cChessBagConf)).BagUnlockPrice) ? 1 : 0) != 0) ? 0 : 5);
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<SendUnlockMsg>d__76))]
		private unsafe ETTask SendUnlockMsg(int id)
		{
			<SendUnlockMsg>d__76 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.id = id;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private ReflectionBagData FindUnlockedBag(List<ReflectionBagData> bags, int id)
		{
			switch (0)
			{
			default:
			{
				List<ReflectionBagData>.Enumerator enumerator = bags.GetEnumerator();
				try
				{
					ReflectionBagData current = default;
					while (true)
					{
						IL_0045:
						int num = 4;
						while (true)
						{
							switch (num)
							{
							case 4:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0029;
								}
								num = 2;
								continue;
							default:
								current = enumerator.Current;
								if (current.BagID == id)
								{
									num = 1;
									continue;
								}
								break;
							case 1:
								if (current.State == 0)
								{
									num = 3;
									continue;
								}
								break;
							case 3:
								if (!current.IsPrivilegeBag)
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								return current;
							}
							goto IL_0045;
							continue;
							end_IL_0029:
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
				return null;
			}
			}
		}

		private void OnEventBackBtnClickAction()
		{
			((ETTask)(((BasePanel)(this)).CloseAsync((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}

		private void OnEventHomeBtnClickAction()
		{
			Scene clientScene = YIUIComponent.ClientScene;
			TraceRt.ViewEnter((65508993));
			ETTask eTTask = SystemDomainChangeHelper.GotoLobbyAsync((Scene)(clientScene), (string)(""));
			TraceRt.ViewExit();
			((ETTask)(eTTask)).Coroutine();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__80))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__80 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__81))]
		public unsafe ETTask<bool> OnOpen(ReflectionCardBagPanelMode mode)
		{
			<OnOpen>d__81 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.mode = mode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__82))]
		public unsafe ETTask<bool> OnOpen(ReflectionCardBagSelectParam param)
		{
			<OnOpen>d__82 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.param = param;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__83))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__83 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenEnd()
		{
			((ReflectionCardBagSelectPanel)(this)).InitializeBagScroll((null));
			((ReflectionCardBagSelectPanel)(this)).ScrollToGuideBag();
			_transitioning = (byte)(0) != 0;
			((BasePanel)(this)).OnOpenTweenEnd();
		}

		protected override void OnClose()
		{
			_bagUnlockSession += 1;
			((ReflectionCardBagSelectPanel)(this)).RestorePendingBagUnlockPresentation();
			((BaseWindow)(this)).OnClose();
		}

		protected override void OnCloseTweenStart()
		{
			((BasePanel)(this)).OnCloseTweenStart();
			_transitioning = (byte)(1) != 0;
			((ReflectionCardBagSelectPanel)(this)).StopBagScroll();
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__87))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__87 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayPanelTween>d__88))]
		private unsafe ETTask PlayPanelTween(bool show)
		{
			<PlayPanelTween>d__88 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.show = show;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			((ReflectionCardBagSelectPanelBase)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
			lstRes.RemoveAll(string.IsNullOrEmpty);
			lstRes.Remove(ReflectionCardBagSelectPanelBase.Item_SelectCard);
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_ReflectionCardBlueBagGroup.prefab");
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_ReflectionCardBlueBag.prefab");
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_ExpCard_Vary_Slot.prefab");
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_ExpCard_Vary.prefab");
		}

		public void DoBackClose(PanelInfo info)
		{
		}

		public void DoBackAdd(PanelInfo info)
		{
		}

		public void DoBackHome(PanelInfo info)
		{
		}

		protected override void OnEventBtnCardHelpAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, Panel_SmallTipsPanelData>((Panel_SmallTipsPanelData)(new Panel_SmallTipsPanelData
			{
				target = (((UnityEngine.Component)(((ReflectionCardBagSelectPanelBase)(this)).u_ComBtn_CardHelpUIButton)).transform as RectTransform),
				title = Lang.GetText((_TitleTextId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0),
				desc = Lang.GetText((_CardHelpTextId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0),
				corner = (TipsAlignCorner)(1),
				dir = (TipsAlignDir)(4)
			}), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}

		protected override void OnEventBtnRecordHelpAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, Panel_SmallTipsPanelData>((Panel_SmallTipsPanelData)(new Panel_SmallTipsPanelData
			{
				target = (((UnityEngine.Component)(((ReflectionCardBagSelectPanelBase)(this)).u_ComBtn_RecordHelpUIButton)).transform as RectTransform),
				desc = Lang.GetText((_RecordHelpTextId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0),
				corner = (TipsAlignCorner)(1),
				dir = (TipsAlignDir)(4)
			}), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}
	}
}
