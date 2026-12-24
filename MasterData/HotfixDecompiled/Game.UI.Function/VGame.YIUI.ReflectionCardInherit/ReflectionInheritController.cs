namespace VGame.YIUI.ReflectionCardInherit
{
	public sealed class ReflectionInheritController : IDisposable
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass102_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<Confirm>b__0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Func<ETTask> close;

				public <>c__DisplayClass102_0 <>4__this;

				public MessageBoxStyle style;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass102_0 obj = <>4__this;
					try
					{
						switch (0)
						{
						default:
							_ = 1;
							try
							{
								int num2 = ((num != 0) ? 10 : 0);
								ETTask eTTask = default;
								while (true)
								{
									switch (num2)
									{
									case 2:
										((ETTask)(eTTask)).GetResult();
										goto end_IL_0060;
									default:
										num2 = ((num != (1)) ? 4 : 7);
										break;
									case 7:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_013f;
									case 4:
										eTTask = ((ETTask)(close())).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 8;
											break;
										}
										goto IL_01bd;
									case 3:
										((ETTask)(eTTask)).GetResult();
										if (obj.<>4__this._disposed)
										{
											goto end_IL_0060;
										}
										num2 = 5;
										break;
									case 1:
										eTTask = ((ETTask)(obj.accepted())).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 6;
											break;
										}
										goto IL_013f;
									case 8:
										num = (<>1__state = 0);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
										return;
									case 0:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_01bd;
									case 6:
										num = (<>1__state = 1);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
										return;
									case 9:
										((ReflectionInheritController)(obj.<>4__this)).EndModal();
										goto end_IL_0060;
									case 5:
										{
											num2 = ((style != (MessageBoxStyle)(1)) ? 9 : 1);
											break;
										}
										IL_01bd:
										num2 = 3;
										break;
										IL_013f:
										num2 = 2;
										break;
									}
									continue;
									end_IL_0060:
									break;
								}
							}
							catch (Exception ex)
							{
								switch (0)
								{
								default:
								{
									Exception ex2 = ex;
									Log.Error((string)(ZString.Format((string)("[CultivationInherit][Confirm] 确认弹窗回调异常 Style={0} Exception={1}"), (MessageBoxStyle)((int)style), (Exception)(ex2))));
									((ReflectionInheritController)(obj.<>4__this)).EndModal();
									break;
								}
								}
							}
							break;
						}
					}
					catch (Exception ex3)
					{
						switch (0)
						{
						}
						Exception ex4 = ex3;
						<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
						((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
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

			public ReflectionInheritController <>4__this;

			public Func<ETTask> accepted;

			[AsyncStateMachine(typeof(<<Confirm>b__0>d))]
			internal unsafe ETTask <Confirm>b__0(MessageBoxStyle style, Func<ETTask> close)
			{
				<<Confirm>b__0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.style = style;
				obj.close = close;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass104_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<ShowCommissionAgain>b__0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Func<ETTask> close;

				public MessageBoxStyle style;

				public <>c__DisplayClass104_0 <>4__this;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass104_0 obj = <>4__this;
					try
					{
						int num2 = num switch
						{
							1 => 6, 
							2 => 11, 
							0 => 0, 
							_ => 9, 
						};
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 4:
								num = (<>1__state = 2);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_018a;
							default:
								eTTask = ((ETTask)(close())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_018a;
							case 11:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00f6;
							case 6:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0102;
							case 5:
								((ETTask)(eTTask)).GetResult();
								break;
							case 10:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 3:
								eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HomePanel<SelectInstancePanel>((((byte)(1))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 10;
									continue;
								}
								goto IL_0102;
							case 8:
								eTTask = ((ETTask)(DungeonPrepFlow.Enter((obj.scriptID), (((byte)(1))) != 0, (((byte)(1))) != 0, (DungeonGuideFlow)(null), (CommissionAgainLineup)(obj.<>4__this._againLineup)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 4;
									continue;
								}
								goto IL_00f6;
							case 7:
								((ETTask)(eTTask)).GetResult();
								num2 = ((style == (MessageBoxStyle)(1)) ? 8 : 3);
								continue;
							case 1:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_018a:
								num2 = 7;
								continue;
								IL_0102:
								num2 = 5;
								continue;
								IL_00f6:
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

			public int scriptID;

			public ReflectionInheritController <>4__this;

			[AsyncStateMachine(typeof(<<ShowCommissionAgain>b__0>d))]
			internal unsafe ETTask <ShowCommissionAgain>b__0(MessageBoxStyle style, Func<ETTask> close)
			{
				<<ShowCommissionAgain>b__0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.style = style;
				obj.close = close;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass108_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<Unlock>b__0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Func<ETTask> closeAction;

				public <>c__DisplayClass108_0 <>4__this;

				public MessageBoxStyle style;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass108_0 obj = <>4__this;
					try
					{
						int num2 = ((num != 0) ? 2 : 3);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 5:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 1:
								((ETTask)(((ReflectionInheritController)(obj.<>4__this)).UnlockConfirmed((obj.bagID), (((byte)(1))) != 0))).Coroutine();
								break;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00ed;
							case 0:
								num2 = ((style != (MessageBoxStyle)ExprUtility.Xor((-2097817526), (-2097817525))) ? 4 : 1);
								continue;
							case 4:
								((ReflectionInheritController)(obj.<>4__this)).EndModal();
								break;
							default:
								eTTask = ((ETTask)(closeAction())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 5;
									continue;
								}
								goto IL_00ed;
							case 6:
								{
									((ETTask)(eTTask)).GetResult();
									if (!obj.<>4__this._disposed)
									{
										num2 = 0;
										continue;
									}
									break;
								}
								IL_00ed:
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

			public ReflectionInheritController <>4__this;

			public int bagID;

			[AsyncStateMachine(typeof(<<Unlock>b__0>d))]
			internal unsafe ETTask <Unlock>b__0(MessageBoxStyle style, Func<ETTask> closeAction)
			{
				<<Unlock>b__0>d obj = default;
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
		private sealed class <>c__DisplayClass120_0
		{
			public ReflectionInheritBagData baselineBag;

			internal bool <MatchesCurrentBaseline>b__0(ReflectionInheritBagData x)
			{
				return x.BagID == baselineBag.BagID;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass55_0
		{
			public Dictionary<int, int> configOrder;

			internal int <SortSessionBags>b__0(ReflectionInheritBagData left, ReflectionInheritBagData right)
			{
				return ReflectionBagSortUtil.Compare((left.BagID), ((left.Unlocked ? ((byte)1) : ((byte)0))) != 0, ((left.IsPrivilegeBag ? ((byte)1) : ((byte)0))) != 0, (right.BagID), ((right.Unlocked ? ((byte)1) : ((byte)0))) != 0, ((right.IsPrivilegeBag ? ((byte)1) : ((byte)0))) != 0, (Dictionary<int, int>)(configOrder));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass82_0
		{
			public string entryID;

			public Predicate<ReflectionInheritEntryData> <>9__1;

			public Predicate<ReflectionInheritEntryData> <>9__2;

			internal bool <FindEntry>b__0(ReflectionInheritEntryData x)
			{
				return x.EntryID == entryID;
			}

			internal bool <FindEntry>b__1(ReflectionInheritEntryData x)
			{
				return x.EntryID == entryID;
			}

			internal bool <FindEntry>b__2(ReflectionInheritEntryData x)
			{
				return x.EntryID == entryID;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass93_0
		{
			public ReflectionInheritBagData bag;

			internal bool <RefreshUnlockedBag>b__0(ReflectionInheritBagData x)
			{
				return x.BagID == bag.BagID;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Submit>d__103 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ReflectionInheritController <>4__this;

			public bool giveUp;

			private List<CultivateInheritResultData> <results>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ReflectionInheritController reflectionInheritController = <>4__this;
				try
				{
					switch (0)
					{
					default:
						_ = 1;
						try
						{
							int num2 = ((num == 0) ? 23 : 21);
							object obj15 = default;
							int num35 = default;
							int num37 = default;
							int num39 = default;
							List<CultivateInheritResultData> list = default;
							int num8 = default;
							int num6 = default;
							int num4 = default;
							object obj2 = default;
							ref <Submit>d__103 reference3 = default;
							ref <Submit>d__103 reference = default;
							object obj11 = default;
							ETTask eTTask2 = default;
							object obj5 = default;
							int num20 = default;
							int num19 = default;
							int num18 = default;
							int num17 = default;
							ETTask<bool> eTTask = default;
							object obj16 = default;
							int num42 = default;
							int num41 = default;
							int num40 = default;
							object obj4 = default;
							int num11 = default;
							int num13 = default;
							List<CultivateInheritResultData> list3 = default;
							CultivationInheritSourceData cultivationInheritSourceData = default;
							int num24 = default;
							int num22 = default;
							object obj7 = default;
							ReflectionInheritController reflectionInheritController3 = default;
							List<CultivateInheritResultData> list5 = default;
							int num29 = default;
							int num27 = default;
							object obj10 = default;
							object obj13 = default;
							int num31 = default;
							int num32 = default;
							int num33 = default;
							ReflectionInheritController reflectionInheritController4 = default;
							object obj8 = default;
							while (true)
							{
								ref <Submit>d__103 reference2;
								object obj12;
								object obj3;
								int num10;
								int num12;
								int num14;
								object obj6;
								int num21;
								int num23;
								int num25;
								object obj9;
								int num26;
								int num28;
								int num30;
								ReflectionInheritController reflectionInheritController2;
								string text;
								object obj;
								int num3;
								int num5;
								int num7;
								int num9;
								switch (num2)
								{
								case 22:
								{
									object obj14 = obj15;
									int num34 = num35;
									int num36 = num37;
									int num38 = num39;
									List<CultivateInheritResultData> list4 = <results>5__2;
									if (list4 == null)
									{
										list = list4;
										num8 = num38;
										num6 = num36;
										num4 = num34;
										obj2 = obj14;
										num2 = 14;
									}
									else
									{
										list = list4;
										num8 = num38;
										num6 = num36;
										num4 = num34;
										obj2 = obj14;
										num2 = 3;
									}
									continue;
								}
								case 27:
									reference2 = ref reference3;
									obj12 = ((ReflectionInheritController)(reflectionInheritController)).BuildResults();
									goto IL_076b;
								case 12:
									reference.<results>5__2 = (List<CultivateInheritResultData>)obj11;
									if (((ReflectionInheritController)(reflectionInheritController)).IsCommission)
									{
										num2 = 5;
										continue;
									}
									goto IL_06d2;
								case 15:
									if (!reflectionInheritController._disposed)
									{
										num2 = 25;
										continue;
									}
									break;
								case 0:
									if (!giveUp)
									{
										num2 = 28;
										continue;
									}
									goto IL_053b;
								case 26:
									eTTask2 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_018c;
								case 34:
									Log.Info((string)(ZString.Format((string)(obj5), (((byte)num20)) != 0, (((byte)num19)) != 0, (num18), (num17), (((ReflectionInheritController)(reflectionInheritController)).UsedCount), (((ReflectionInheritController)(reflectionInheritController)).UsedScore))));
									eTTask = ((ETTask<bool>)(ReflectionCardInheritService.SubmitAsync((CultivationInheritSourceData)(reflectionInheritController._source), (List<CultivateInheritResultData>)(<results>5__2), ((giveUp ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
									if (!((ETTask<bool>)(eTTask)).IsCompleted)
									{
										num2 = 30;
										continue;
									}
									goto IL_02e8;
								case 6:
									Log.Error((string)(ZString.Format((string)(obj16), (((byte)num42)) != 0, (((byte)num41)) != 0, (num40))));
									((ReflectionInheritController)(reflectionInheritController)).EndModal();
									break;
								case 39:
									obj3 = obj4;
									num10 = num11;
									num12 = num13;
									num14 = list3.Count;
									goto IL_0889;
								case 20:
									if (!giveUp)
									{
										reference3 = ref this;
										num2 = 27;
									}
									else
									{
										reference3 = ref this;
										num2 = 38;
									}
									continue;
								default:
									num2 = ((num != (1)) ? 15 : 26);
									continue;
								case 13:
								{
									bool flag6 = giveUp;
									bool flag7 = ((ReflectionInheritController)(reflectionInheritController)).IsCommission;
									CultivationInheritSourceData source = reflectionInheritController._source;
									if (source == null)
									{
										cultivationInheritSourceData = source;
										num24 = (flag7 ? 1 : 0);
										num22 = (flag6 ? 1 : 0);
										obj7 = "[CultivationInherit][Submit] 开始提交 GiveUp={0} IsCommission={1} CommissionScriptID={2} ResultBagCount={3} UsedCount={4} UsedScore={5}";
										num2 = 35;
									}
									else
									{
										cultivationInheritSourceData = source;
										num24 = (flag7 ? 1 : 0);
										num22 = (flag6 ? 1 : 0);
										obj7 = "[CultivationInherit][Submit] 开始提交 GiveUp={0} IsCommission={1} CommissionScriptID={2} ResultBagCount={3} UsedCount={4} UsedScore={5}";
										num2 = 37;
									}
									continue;
								}
								case 7:
									eTTask2 = ((ETTask)(((BasePanel)(reflectionInheritController._panel)).CloseAsync((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
									if (!((ETTask)(eTTask2)).IsCompleted)
									{
										num2 = 19;
										continue;
									}
									goto IL_018c;
								case 2:
									if (!giveUp)
									{
										reflectionInheritController3 = reflectionInheritController;
										num2 = 33;
									}
									else
									{
										reflectionInheritController3 = reflectionInheritController;
										num2 = 17;
									}
									continue;
								case 4:
									if (!reflectionInheritController._busy)
									{
										break;
									}
									num2 = 0;
									continue;
								case 5:
									((ReflectionInheritController)(reflectionInheritController)).KeepCommissionAgainLineup();
									goto IL_06d2;
								case 38:
									reference2 = ref reference3;
									obj12 = null;
									goto IL_076b;
								case 8:
								{
									bool flag4 = giveUp;
									bool flag5 = ((ReflectionInheritController)(reflectionInheritController)).IsCommission;
									List<CultivateInheritResultData> list6 = <results>5__2;
									if (list6 == null)
									{
										list5 = list6;
										num29 = (flag5 ? 1 : 0);
										num27 = (flag4 ? 1 : 0);
										obj10 = "[CultivationInherit][Submit] 提交失败 GiveUp={0} IsCommission={1} ResultBagCount={2}";
										num2 = 10;
									}
									else
									{
										list5 = list6;
										num29 = (flag5 ? 1 : 0);
										num27 = (flag4 ? 1 : 0);
										obj10 = "[CultivationInherit][Submit] 提交失败 GiveUp={0} IsCommission={1} ResultBagCount={2}";
										num2 = 32;
									}
									continue;
								}
								case 29:
									num2 = ((!((ReflectionInheritController)(reflectionInheritController)).IsCommission) ? 7 : 16);
									continue;
								case 19:
									num = (<>1__state = 1);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
									return;
								case 25:
									if (!reflectionInheritController._completed)
									{
										num2 = 4;
										continue;
									}
									break;
								case 37:
									obj6 = obj7;
									num21 = num22;
									num23 = num24;
									num25 = cultivationInheritSourceData.CommissionScriptID;
									goto IL_07a3;
								case 32:
									obj9 = obj10;
									num26 = num27;
									num28 = num29;
									num30 = list5.Count;
									goto IL_0821;
								case 18:
									Log.Info((string)(ZString.Format((string)(obj13), (((byte)num31)) != 0, (((byte)num32)) != 0, (num33))));
									if (!giveUp)
									{
										num2 = 40;
										continue;
									}
									goto IL_071f;
								case 9:
								{
									((ReflectionInheritController)(reflectionInheritController4)).ClearCache((string)(obj8));
									reflectionInheritController._completed = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									bool flag2 = giveUp;
									bool flag3 = ((ReflectionInheritController)(reflectionInheritController)).IsCommission;
									List<CultivateInheritResultData> list2 = <results>5__2;
									if (list2 == null)
									{
										list3 = list2;
										num13 = (flag3 ? 1 : 0);
										num11 = (flag2 ? 1 : 0);
										obj4 = "[CultivationInherit][Submit] 提交成功 GiveUp={0} IsCommission={1} ResultBagCount={2}";
										num2 = 31;
									}
									else
									{
										list3 = list2;
										num13 = (flag3 ? 1 : 0);
										num11 = (flag2 ? 1 : 0);
										obj4 = "[CultivationInherit][Submit] 提交成功 GiveUp={0} IsCommission={1} ResultBagCount={2}";
										num2 = 39;
									}
									continue;
								}
								case 23:
									eTTask = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_02e8;
								case 11:
								{
									bool flag = ((ETTask<bool>)(eTTask)).GetResult();
									if (!reflectionInheritController._disposed)
									{
										num2 = (flag ? 2 : 8);
										continue;
									}
									break;
								}
								case 10:
									obj9 = obj10;
									num26 = num27;
									num28 = num29;
									num30 = 0;
									goto IL_0821;
								case 24:
									Log.Error((string)(ZString.Format((string)("[CultivationInherit][Submit] 提交前点数超限 UsedScore={0} MaxScore={1}"), (((ReflectionInheritController)(reflectionInheritController)).UsedScore), (reflectionInheritController._state.MaxScore))));
									((ReflectionInheritController)(reflectionInheritController)).EndModal();
									break;
								case 33:
									reflectionInheritController2 = reflectionInheritController3;
									text = "完成继承提交成功";
									goto IL_0851;
								case 1:
									((ETTask)(eTTask2)).GetResult();
									goto IL_03c0;
								case 30:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 28:
									if (((ReflectionInheritController)(reflectionInheritController)).ScoreOverflow)
									{
										num2 = 24;
										continue;
									}
									goto IL_053b;
								case 35:
									obj6 = obj7;
									num21 = num22;
									num23 = num24;
									num25 = 0;
									goto IL_07a3;
								case 3:
									obj = obj2;
									num3 = num4;
									num5 = num6;
									num7 = num8;
									num9 = list.Count;
									goto IL_07e3;
								case 40:
								{
									string text2 = YIUIL10N.GetText((300222));
									int num15 = 0;
									int num16 = 0;
									TraceRt.ViewEnter((407339382));
									UIHelper.ShowTips((string)(text2), (TipsMode)(num15), (num16));
									TraceRt.ViewExit();
									goto IL_071f;
								}
								case 16:
									((ReflectionInheritController)(reflectionInheritController)).ShowCommissionAgain();
									goto IL_03c0;
								case 17:
									reflectionInheritController2 = reflectionInheritController3;
									text = "放弃继承提交成功";
									goto IL_0851;
								case 31:
									obj3 = obj4;
									num10 = num11;
									num12 = num13;
									num14 = 0;
									goto IL_0889;
								case 14:
									obj = obj2;
									num3 = num4;
									num5 = num6;
									num7 = num8;
									num9 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_07e3;
								case 36:
									{
										<results>5__2 = null;
										break;
									}
									IL_07e3:
									num17 = num9;
									num18 = num7;
									num19 = num5;
									num20 = num3;
									obj5 = obj;
									num2 = 34;
									continue;
									IL_053b:
									num2 = 20;
									continue;
									IL_03c0:
									num2 = 36;
									continue;
									IL_0851:
									obj8 = text;
									reflectionInheritController4 = reflectionInheritController2;
									num2 = 9;
									continue;
									IL_076b:
									obj11 = obj12;
									reference = ref reference2;
									num2 = 12;
									continue;
									IL_071f:
									num2 = 29;
									continue;
									IL_0821:
									num40 = num30;
									num41 = num28;
									num42 = num26;
									obj16 = obj9;
									num2 = 6;
									continue;
									IL_07a3:
									num39 = num25;
									num37 = num23;
									num35 = num21;
									obj15 = obj6;
									num2 = 22;
									continue;
									IL_0889:
									num33 = num14;
									num32 = num12;
									num31 = num10;
									obj13 = obj3;
									num2 = 18;
									continue;
									IL_06d2:
									num2 = 13;
									continue;
									IL_02e8:
									num2 = 11;
									continue;
									IL_018c:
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
							default:
							{
								Exception ex2 = ex;
								Log.Error((string)(ZString.Format((string)("[CultivationInherit][Submit] 提交流程异常 GiveUp={0} IsCommission={1} Exception={2}"), ((giveUp ? ((byte)1) : ((byte)0))) != 0, ((((ReflectionInheritController)(reflectionInheritController)).IsCommission ? ((byte)1) : ((byte)0))) != 0, (Exception)(ex2))));
								((ReflectionInheritController)(reflectionInheritController)).EndModal();
								break;
							}
							}
						}
						break;
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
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
		private struct <UnlockConfirmed>d__109 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int bagID;

			public ReflectionInheritController <>4__this;

			public bool waitForPopupClose;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ReflectionInheritController reflectionInheritController = <>4__this;
				try
				{
					switch (0)
					{
					default:
						try
						{
							int num2 = ((num != 0) ? 2 : 0);
							CChessBagConf cChessBagConf = default;
							ETTask<bool> eTTask = default;
							while (true)
							{
								switch (num2)
								{
								case 5:
								{
									int num5 = 0;
									int num6 = 0;
									TraceRt.ViewEnter((283664071));
									UIHelper.ShowTips((string)("解锁所需资源不足"), (TipsMode)(num5), (num6));
									TraceRt.ViewExit();
									((ReflectionInheritController)(reflectionInheritController)).EndModal();
									goto end_IL_0057;
								}
								case 7:
									if (((BackpackComponent)(((Entity)(YIUIComponent.ClientScene)).BackpackComp())).GetBagItemCountByItemID((((CChessBagConf)(cChessBagConf)).BagUnlockItemId)) < ((CChessBagConf)(cChessBagConf)).BagUnlockPrice)
									{
										break;
									}
									goto IL_01ec;
								case 0:
									eTTask = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_01f8;
								case 4:
									num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								default:
									cChessBagConf = ((TbChessBagConf)(((Tables)(CfgManager.tables)).TbChessBagConf)).GetOrDefault((bagID));
									if (!((HashSet<int>)(reflectionInheritController._pendingUnlockedBags)).Contains((bagID)))
									{
										if (cChessBagConf != null)
										{
											num2 = 7;
											continue;
										}
										break;
									}
									goto IL_01ec;
								case 1:
								{
									string text = YIUIL10N.GetText((300212));
									int num3 = 0;
									int num4 = 0;
									TraceRt.ViewEnter((434044927));
									UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
									TraceRt.ViewExit();
									goto end_IL_0057;
								}
								case 6:
								{
									bool flag = ((ETTask<bool>)(eTTask)).GetResult();
									if (!reflectionInheritController._disposed && !flag)
									{
										num2 = 1;
										continue;
									}
									goto end_IL_0057;
								}
								case 3:
									{
										eTTask = ((ETTask<bool>)(((ReflectionInheritController)(reflectionInheritController)).UnlockRequest((bagID), ((waitForPopupClose ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
										if (!((ETTask<bool>)(eTTask)).IsCompleted)
										{
											num2 = 4;
											continue;
										}
										goto IL_01f8;
									}
									IL_01f8:
									num2 = 6;
									continue;
									IL_01ec:
									num2 = 3;
									continue;
								}
								num2 = 5;
								continue;
								end_IL_0057:
								break;
							}
						}
						catch (Exception ex)
						{
							switch (0)
							{
							default:
							{
								Exception ex2 = ex;
								Log.Error((string)(ZString.Format((string)("[CultivationInherit][Unlock] 解锁确认流程异常 BagID={0} Exception={1}"), (bagID), (Exception)(ex2))));
								((ReflectionInheritController)(reflectionInheritController)).EndModal();
								break;
							}
							}
						}
						break;
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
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
		private struct <UnlockRequest>d__110 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ReflectionInheritController <>4__this;

			public int bagID;

			public bool waitForPopupClose;

			private bool <refreshed>5__2;

			private bool <merged>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ReflectionInheritController reflectionInheritController = <>4__this;
				bool flag;
				try
				{
					int num2 = num switch
					{
						0 => 17, 
						2 => 22, 
						1 => 27, 
						_ => 31, 
					};
					ETTask<ReflectionInheritUnlockResult> eTTask3 = default;
					ReflectionCardInheritPanel reflectionCardInheritPanel2 = default;
					ref <UnlockRequest>d__110 reference = default;
					ETTask eTTask2 = default;
					ReflectionCardInheritPanel reflectionCardInheritPanel = default;
					ReflectionInheritUnlockResult reflectionInheritUnlockResult = default;
					ETTask<ReflectionBagData> eTTask = default;
					ReflectionBagData reflectionBagData = default;
					ref <UnlockRequest>d__110 reference2 = default;
					int num3 = default;
					object obj = default;
					while (true)
					{
						ref <UnlockRequest>d__110 reference3;
						int num4;
						switch (num2)
						{
						case 16:
							if (<merged>5__3)
							{
								num2 = 35;
								continue;
							}
							goto case 3;
						case 26:
							num2 = (reflectionInheritController._disposed ? 32 : 25);
							continue;
						case 20:
							num = (<>1__state = 1);
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask3, ref this);
							return;
						case 23:
							flag = (byte)(0) != 0;
							break;
						case 11:
							((ReflectionInheritController)(reflectionInheritController)).EndModal();
							if (<merged>5__3)
							{
								num2 = 0;
								continue;
							}
							goto case 14;
						case 9:
						{
							ReflectionCardInheritPanel panel = reflectionInheritController._panel;
							if (panel == null)
							{
								reflectionCardInheritPanel2 = panel;
								num2 = 3;
							}
							else
							{
								reflectionCardInheritPanel2 = panel;
								num2 = 7;
							}
							continue;
						}
						case 18:
							eTTask3 = ((ETTask<ReflectionInheritUnlockResult>)(ReflectionCardInheritService.UnlockBagAsync((bagID)))).GetAwaiter();
							if (!((ETTask<ReflectionInheritUnlockResult>)(eTTask3)).IsCompleted)
							{
								num2 = 20;
								continue;
							}
							goto IL_04b8;
						case 21:
							reference3 = ref reference;
							num4 = 0;
							goto IL_067b;
						case 6:
							((HashSet<int>)(reflectionInheritController._pendingUnlockedBags)).Add((bagID));
							goto IL_0516;
						case 19:
							eTTask2 = ((ETTask)(Item_ReflectionCardBlueBag.WaitForUnlockPopupCloseAsync((Func<bool>)(new Func<bool>(reflectionInheritController.<UnlockRequest>g__IsUnlockSessionCurrent|110_0))))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_03c7;
						case 15:
							num = (<>1__state = 2);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 10:
						{
							ReflectionCardInheritPanel panel2 = reflectionInheritController._panel;
							if (panel2 == null)
							{
								reflectionCardInheritPanel = panel2;
								num2 = 14;
							}
							else
							{
								reflectionCardInheritPanel = panel2;
								num2 = 2;
							}
							continue;
						}
						case 8:
							if (reflectionInheritUnlockResult.Unlocked)
							{
								num2 = 6;
								continue;
							}
							goto IL_0516;
						default:
							num2 = ((!((HashSet<int>)(reflectionInheritController._pendingUnlockedBags)).Contains((bagID))) ? 18 : 33);
							continue;
						case 32:
							flag = (byte)(0) != 0;
							break;
						case 35:
							if (IsUnlockSessionCurrent())
							{
								num2 = 9;
								continue;
							}
							goto case 3;
						case 24:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							if (IsUnlockSessionCurrent())
							{
								num2 = 10;
								continue;
							}
							goto case 14;
						case 1:
							reference3 = ref reference;
							num4 = ((reflectionBagData.State == 0) ? 1 : 0);
							goto IL_067b;
						case 14:
							num2 = 28;
							continue;
						case 27:
							eTTask3 = (ETTask<ReflectionInheritUnlockResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_04b8;
						case 13:
							Log.Info((string)(ZString.Format((string)("[CultivationInherit][Unlock] 解锁请求结束 BagID={0} Refreshed={1} PendingRefresh={2}"), (bagID), ((<refreshed>5__2 ? ((byte)1) : ((byte)0))) != 0, ((((HashSet<int>)(reflectionInheritController._pendingUnlockedBags)).Contains((bagID)) ? ((byte)1) : ((byte)0))) != 0)));
							if (<merged>5__3 & waitForPopupClose)
							{
								num2 = 19;
								continue;
							}
							goto IL_0422;
						case 7:
							((ReflectionCardInheritPanel)(reflectionCardInheritPanel2)).PrepareBagUnlockAnimation((bagID));
							goto case 3;
						case 4:
							((ETTask)(eTTask2)).GetResult();
							goto IL_0422;
						case 29:
							reflectionInheritUnlockResult = ((ETTask<ReflectionInheritUnlockResult>)(eTTask3)).GetResult();
							if (!reflectionInheritController._disposed)
							{
								if (reflectionInheritUnlockResult != null)
								{
									num2 = 8;
									continue;
								}
								goto IL_0516;
							}
							num2 = 23;
							continue;
						case 2:
							((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).PlayBagUnlockAnimation((bagID));
							goto case 14;
						case 33:
							eTTask = ((ETTask<ReflectionBagData>)(ReflectionCardInheritService.ReloadBagAsync((bagID)))).GetAwaiter();
							if (!((ETTask<ReflectionBagData>)(eTTask)).IsCompleted)
							{
								num2 = 24;
								continue;
							}
							goto IL_0645;
						case 5:
							reference2.<refreshed>5__2 = (byte)num3 != 0;
							<merged>5__3 = (byte)(0) != 0;
							if (<refreshed>5__2)
							{
								num2 = 34;
								continue;
							}
							goto IL_019c;
						case 3:
							num2 = 11;
							continue;
						case 30:
							reflectionBagData = ((ETTask<ReflectionBagData>)(eTTask)).GetResult();
							goto IL_02f3;
						case 22:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03c7;
						case 17:
							eTTask = (ETTask<ReflectionBagData>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0645;
						case 12:
							reflectionBagData = (ReflectionBagData)obj;
							goto IL_02f3;
						case 34:
							<merged>5__3 = ((ReflectionInheritController)(reflectionInheritController)).RefreshUnlockedBag((ReflectionInheritBagData)(((ReflectionInheritController)(reflectionInheritController)).CreateBagData((ReflectionBagData)(reflectionBagData))));
							((HashSet<int>)(reflectionInheritController._pendingUnlockedBags)).Remove((bagID));
							goto IL_019c;
						case 25:
							if (reflectionBagData != null)
							{
								reference = ref this;
								num2 = 1;
							}
							else
							{
								reference = ref this;
								num2 = 21;
							}
							continue;
						case 28:
							{
								flag = <refreshed>5__2;
								break;
							}
							IL_03c7:
							num2 = 4;
							continue;
							IL_02f3:
							num2 = 26;
							continue;
							IL_019c:
							num2 = 13;
							continue;
							IL_0516:
							obj = reflectionInheritUnlockResult?.Bag;
							num2 = 12;
							continue;
							IL_0645:
							num2 = 30;
							continue;
							IL_0422:
							num2 = 16;
							continue;
							IL_067b:
							num3 = num4;
							reference2 = ref reference3;
							num2 = 5;
							continue;
							IL_04b8:
							num2 = 29;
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

		private const int CacheVersion = 4;

		private const int Play_ui_system_move_card_drag = 30178;

		private const int Play_ui_system_move_card_put = 30179;

		private ReflectionInheritSessionData _state;

		private readonly ReflectionInheritSessionData _initial;

		private readonly ReflectionCardInheritPanel _panel;

		private readonly CultivationInheritSourceData _source;

		private readonly ulong _playerGID;

		private readonly HashSet<int> _pendingUnlockedBags;

		private string _dragEntryID;

		private int _hoverSlotIndex;

		private bool _hoverPublicList;

		private readonly List<Item_ExpCard_Record_Slot.EDropVisual> _dragBaseVisuals;

		private int _dragSameNameSlotIndex;

		private int _bagID;

		private bool _busy;

		private bool _disposed;

		private bool _completed;

		private bool _isValid;

		private bool _cacheRestored;

		private bool _savedOnApplicationQuit;

		private CommissionAgainLineup _againLineup;

		public bool IsBusy
		{
			get
			{
								goto __obf_state_282_default;
				__obf_state_282_0:
					if (!_disposed)
					{
						goto __obf_state_282_4;
					}
					goto IL_0074;
				__obf_state_282_default:
					if (!_busy)
					{
						goto __obf_state_282_0;
					}
					goto IL_0074;
				__obf_state_282_3:
					return (_isValid ? 1 : 0) == 0;
				__obf_state_282_4:
					if (!_completed)
					{
						goto __obf_state_282_3;
					}
					goto IL_0074;
				__obf_state_282_2:
					{
						return (byte)(1) != 0;
					}
				IL_0074:
					goto __obf_state_282_2;


			}
		}

		public bool IsValid => _isValid;

		public bool IsDragging => _dragEntryID != null;

		public bool IsCommission
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return _source.CommissionScriptID > ExprUtility.Multiply((-1691519837), (0));
					case 1:
						return (byte)(0) != 0;
					}
					num = ((_source != null) ? 2 : 1);
				}
			}
		}

		public bool CacheRestored => _cacheRestored;

		public int CurrentBagID => _bagID;

		public int UsedCount => ((HashSet<long>)(((ReflectionInheritController)(this)).GetConsumedInstanceIDs((ReflectionInheritSessionData)(_state)))).Count;

		public int RemainingCount => _state.MaxCards - ((ReflectionInheritController)(this)).UsedCount;

		public int UsedScore
		{
			get
			{
				switch (0)
				{
				default:
				{
					HashSet<long> hashSet = ((ReflectionInheritController)(this)).GetConsumedInstanceIDs((ReflectionInheritSessionData)(_state));
					int num = 0;
					List<ReflectionInheritEntryData>.Enumerator enumerator = _state.Sources.GetEnumerator();
					try
					{
						ReflectionInheritEntryData current = default;
						while (true)
						{
							int num2 = 0;
							while (true)
							{
								switch (num2)
								{
								default:
									current = enumerator.Current;
									if (current.Card != null)
									{
										num2 = 1;
										continue;
									}
									break;
								case 1:
									if (((HashSet<long>)(hashSet)).Contains((current.Card.ClientInstanceID)))
									{
										num2 = 2;
										continue;
									}
									break;
								case 0:
									if (enumerator.MoveNext())
									{
										num2 = 3;
										continue;
									}
									return num;
								case 2:
									num += current.Card.Score;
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
		}

		public bool HasDiscard
		{
			get
			{
				switch (0)
				{
				default:
				{
					List<ReflectionInheritBagData>.Enumerator enumerator = _state.Bags.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0095:
							int num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0033;
									}
									num = 2;
									continue;
								case 0:
									return (byte)(1) != 0;
								}
								if (enumerator.Current.Discard.Count > 0)
								{
									num = 0;
									continue;
								}
								goto IL_0095;
								continue;
								end_IL_0033:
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
						_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
					};
				}
				}
			}
		}

		public bool ScoreOverflow => ((ReflectionInheritController)(this)).UsedScore > _state.MaxScore;

		public ReflectionInheritController(CultivationInheritSourceData source, IReadOnlyList<ReflectionBagData> bags, ReflectionCardInheritPanel panel)
			: this(source, bags, null, panel)
		{
		}

		public ReflectionInheritController(ReflectionInheritSessionData initial)
			: this(null, null, initial, null)
		{
		}

		private ReflectionInheritController(CultivationInheritSourceData source, IReadOnlyList<ReflectionBagData> bags, ReflectionInheritSessionData initial, ReflectionCardInheritPanel panel)
		{
			int num = 20;
			ReflectionInheritController reflectionInheritController11 = default;
			ulong? num5 = default;
			ReflectionInheritController reflectionInheritController5 = default;
			ReflectionInheritController reflectionInheritController2 = default;
			ReflectionInheritController reflectionInheritController9 = default;
			int bagID = default;
			ReflectionInheritController reflectionInheritController7 = default;
			Scene scene = default;
			ReflectionInheritController reflectionInheritController10 = default;
			long playerGID = default;
			ReflectionInheritController reflectionInheritController3 = default;
			PlayerComponent playerComponent2 = default;
			while (true)
			{
				ReflectionInheritController reflectionInheritController6;
				long num3;
				ReflectionInheritController reflectionInheritController8;
				ulong? num4;
				ReflectionInheritController reflectionInheritController4;
				int num2;
				switch (num)
				{
				case 0:
					reflectionInheritController6 = reflectionInheritController11;
					num3 = (long)((ulong?)num5).GetValueOrDefault();
					goto IL_0404;
				case 8:
					Log.Error((string)("[CultivationInherit][Init] 会话数据为空，Controller 初始化失败"));
					_state = new ReflectionInheritSessionData();
					_initial = new ReflectionInheritSessionData();
					_bagID = -1;
					_isValid = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				case 21:
					_state = ((ReflectionInheritSessionData)(initial)).Clone();
					_initial = ((ReflectionInheritSessionData)(initial)).Clone();
					_isValid = ((ReflectionInheritController)(this)).ValidateSession((ReflectionInheritSessionData)(_state));
					if (_state.Bags.Count <= 0)
					{
						reflectionInheritController5 = this;
						num = 6;
					}
					else
					{
						reflectionInheritController5 = this;
						num = 7;
					}
					continue;
				case 10:
					Log.Error((string)(ZString.Format((string)("[CultivationInherit][Init] 会话完整性校验失败 SourceCount={0} BagCount={1} MaxCards={2} MaxScore={3}"), (_state.Sources.Count), (_state.Bags.Count), (_state.MaxCards), (_state.MaxScore))));
					return;
				case 13:
					reflectionInheritController8 = reflectionInheritController2;
					num4 = null;
					goto IL_03e9;
				case 7:
					reflectionInheritController4 = reflectionInheritController5;
					num2 = _state.Bags[ExprUtility.Multiply((-1691519837), (0))].BagID;
					goto IL_042d;
				case 12:
					reflectionInheritController9._bagID = bagID;
					num = ((!_isValid) ? 10 : 3);
					continue;
				case 4:
				{
					ReflectionInheritController reflectionInheritController12 = reflectionInheritController7;
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						reflectionInheritController2 = reflectionInheritController12;
						num = 13;
					}
					else
					{
						scene = clientScene;
						reflectionInheritController2 = reflectionInheritController12;
						num = 19;
					}
					continue;
				}
				case 6:
					reflectionInheritController4 = reflectionInheritController5;
					num2 = -1;
					goto IL_042d;
				case 5:
					if (_playerGID != 0L)
					{
						num = 11;
						continue;
					}
					goto IL_0293;
				case 2:
					reflectionInheritController10._playerGID = (ulong)playerGID;
					if (panel != null)
					{
						num = 18;
						continue;
					}
					goto IL_01fd;
				case 18:
					initial = ((ReflectionInheritController)(this)).CreateSessionData((CultivationInheritSourceData)(source), (IReadOnlyList<ReflectionBagData>)(bags));
					goto IL_01fd;
				case 14:
					reflectionInheritController8 = reflectionInheritController3;
					num4 = null;
					goto IL_03e9;
				case 3:
					if (!((ReflectionInheritController)(this)).IsCommission)
					{
						num = 15;
						continue;
					}
					goto IL_02d7;
				case 9:
					reflectionInheritController8 = reflectionInheritController3;
					num4 = ((PlayerComponent)(playerComponent2)).GID;
					goto IL_03e9;
				case 1:
					reflectionInheritController6 = reflectionInheritController7;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0404;
				case 17:
					ReflectionCardInheritService.RegisterController((_playerGID), (ReflectionInheritController)(this));
					if (!((ReflectionInheritController)(this)).IsCommission)
					{
						num = 5;
						continue;
					}
					goto IL_0293;
				case 15:
					_cacheRestored = ((ReflectionInheritController)(this)).TryRestoreCache();
					goto IL_02d7;
				case 11:
					Application.quitting += (System.Action)(new System.Action(OnApplicationQuitting));
					goto IL_0293;
				case 19:
				{
					ReflectionInheritController reflectionInheritController = reflectionInheritController2;
					PlayerComponent playerComponent = ((Entity)(scene)).PlayerComp();
					if (playerComponent == null)
					{
						playerComponent2 = playerComponent;
						reflectionInheritController3 = reflectionInheritController;
						num = 14;
					}
					else
					{
						playerComponent2 = playerComponent;
						reflectionInheritController3 = reflectionInheritController;
						num = 9;
					}
					continue;
				}
				case 16:
					{
						Log.Info((string)(ZString.Format((string)("[CultivationInherit][Init] Controller初始化成功 SourceCount={0} BagCount={1} MaxCards={2} MaxScore={3} CommissionScriptID={4} CurrentBagID={5} CacheRestored={6} ScriptID={7}"), (_state.Sources.Count), (_state.Bags.Count), (_state.MaxCards), (_state.MaxScore), (_state.CommissionScriptID), (_bagID), ((_cacheRestored ? ((byte)1) : ((byte)0))) != 0, (_state.ScriptID))));
						return;
					}
					IL_042d:
					bagID = num2;
					reflectionInheritController9 = reflectionInheritController4;
					num = 12;
					continue;
					IL_02d7:
					num = 17;
					continue;
					IL_01fd:
					num = ((initial == null) ? 8 : 21);
					continue;
					IL_03e9:
					num5 = num4;
					reflectionInheritController11 = reflectionInheritController8;
					num = 0;
					continue;
					IL_0293:
					num = 16;
					continue;
					IL_0404:
					playerGID = num3;
					reflectionInheritController10 = reflectionInheritController6;
					num = 2;
					continue;
				}
				_pendingUnlockedBags = new HashSet<int>();
				_hoverSlotIndex = -1;
				_dragBaseVisuals = new List<Item_ExpCard_Record_Slot.EDropVisual>();
				_dragSameNameSlotIndex = -1;
				base..ctor();
				_source = source;
				_panel = panel;
				if (panel != null)
				{
					reflectionInheritController7 = this;
					num = 4;
				}
				else
				{
					reflectionInheritController7 = this;
					num = 1;
				}
			}
		}

		public void Refresh()
		{
			int num = 1;
			ReflectionInheritEntryData current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_panel == null)
					{
						return;
					}
					num = 2;
					break;
				default:
					if (!_disposed)
					{
						num = 0;
						break;
					}
					return;
				case 2:
				{
					List<ReflectionInheritEntryData> list = ((ReflectionInheritController)(this)).Candidates();
					HashSet<string> hashSet = new HashSet<string>();
					List<ReflectionInheritEntryData>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00d7:
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (((ReflectionInheritController)(this)).CanUpgrade((string)(current.EntryID), (_bagID)))
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									((HashSet<string>)(hashSet)).Add((string)(current.EntryID));
									break;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_006e;
								}
								goto IL_00d7;
								continue;
								end_IL_006e:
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
					((ReflectionCardInheritPanel)(_panel)).Render((ReflectionInheritScreenData)(new ReflectionInheritScreenData
					{
						Session = ((ReflectionInheritController)(this)).Snapshot(),
						CurrentBagID = _bagID,
						Candidates = list,
						Discard = ((ReflectionInheritController)(this)).Discard((_bagID)),
						UsedCount = ((ReflectionInheritController)(this)).UsedCount,
						UsedScore = ((ReflectionInheritController)(this)).UsedScore,
						Busy = ((ReflectionInheritController)(this)).IsBusy,
						UpgradeEntries = hashSet
					}));
					return;
				}
				}
			}
		}

		public void SelectBag(int bagID)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((ReflectionInheritController)(this)).IsBusy)
					{
						return;
					}
					break;
				case 1:
				{
					bool flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					List<ReflectionInheritBagData>.Enumerator enumerator = _state.Bags.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0080:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_0064;
								case 1:
									flag = (byte)(1) != 0;
									goto end_IL_0064;
								}
								if (enumerator.Current.BagID == bagID)
								{
									num = 1;
									continue;
								}
								goto IL_0080;
								continue;
								end_IL_0064:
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
					if (flag)
					{
						switch (0)
						{
						}
						int bagID2 = _bagID;
						((ReflectionInheritController)(this)).CancelDrag();
						_bagID = bagID;
						Log.Info((string)(ZString.Format((string)("[CultivationInherit][Bag] 切换背包 PreviousBagID={0} CurrentBagID={1} UsedCount={2} UsedScore={3}"), (bagID2), (_bagID), (((ReflectionInheritController)(this)).UsedCount), (((ReflectionInheritController)(this)).UsedScore))));
						((ReflectionInheritController)(this)).Refresh();
					}
					return;
				}
				}
				num = 1;
			}
		}

		public unsafe void UpdateBagName(int bagID, string name)
		{
			int num = 2;
			<>c__DisplayClass39_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_completed)
					{
						return;
					}
					num = 4;
					continue;
				case 3:
					if (UpdateName((ReflectionInheritSessionData)(_state), ref obj))
					{
						num = 1;
						continue;
					}
					return;
				case 4:
					if (!_isValid)
					{
						return;
					}
					num = 3;
					continue;
				case 1:
					UpdateName((ReflectionInheritSessionData)(_initial), ref obj);
					((ReflectionInheritController)(this)).CancelDrag();
					((ReflectionInheritController)(this)).Refresh();
					return;
				}
				obj.bagID = bagID;
				obj.name = name;
				if (_disposed)
				{
					return;
				}
				num = 0;
			}
		}

		public void ResetAll()
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((ReflectionInheritController)(this)).IsBusy)
					{
						num = 3;
						break;
					}
					return;
				case 0:
					Log.Error((string)(ZString.Format((string)("[CultivationInherit][Reset] 全局重置失败 BeforeUsedCount={0} BeforeUsedScore={1} BeforeHasDiscard={2}"), (num2), (num3), ((flag ? ((byte)1) : ((byte)0))) != 0)));
					return;
				case 3:
					num2 = ((ReflectionInheritController)(this)).UsedCount;
					num3 = ((ReflectionInheritController)(this)).UsedScore;
					flag = ((ReflectionInheritController)(this)).HasDiscard;
					((ReflectionInheritController)(this)).CancelDrag();
					num = (((ReflectionInheritController)(this)).Commit((ReflectionInheritSessionData)(((ReflectionInheritSessionData)(_initial)).Clone())) ? 1 : 0);
					break;
				case 1:
					Log.Info((string)(ZString.Format((string)("[CultivationInherit][Reset] 全局重置成功 BeforeUsedCount={0} BeforeUsedScore={1} BeforeHasDiscard={2} CurrentBagID={3}"), (num2), (num3), ((flag ? ((byte)1) : ((byte)0))) != 0, (_bagID))));
					((ReflectionInheritController)(this)).Refresh();
					return;
				}
			}
		}

		public bool BeginDrag(string entryID, Vector2 screenPosition, Camera eventCamera)
		{
			int num = 20;
			ReflectionInheritEntryData reflectionInheritEntryData = default;
			object obj2 = default;
			object obj = default;
			ReflectionCardInheritPanel reflectionCardInheritPanel = default;
			object obj14 = default;
			object obj13 = default;
			ReflectionInheritArea? reflectionInheritArea6 = default;
			int num9 = default;
			int num8 = default;
			object obj21 = default;
			object obj4 = default;
			object obj6 = default;
			ReflectionInheritArea? reflectionInheritArea2 = default;
			object obj16 = default;
			object obj18 = default;
			ReflectionInheritArea? reflectionInheritArea8 = default;
			object obj10 = default;
			object obj12 = default;
			ReflectionInheritArea? reflectionInheritArea5 = default;
			int num7 = default;
			object obj7 = default;
			object obj8 = default;
			ReflectionInheritArea? reflectionInheritArea3 = default;
			int num3 = default;
			int num4 = default;
			int num5 = default;
			while (true)
			{
				object obj22;
				object obj23;
				ReflectionInheritArea? reflectionInheritArea10;
				object obj19;
				object obj20;
				ReflectionInheritArea? reflectionInheritArea9;
				int num10;
				int num11;
				int num12;
				object obj3;
				object obj5;
				ReflectionInheritArea? reflectionInheritArea;
				int num2;
				switch (num)
				{
				case 2:
					if (reflectionInheritEntryData.Area != ReflectionInheritArea.Candidate)
					{
						num = 1;
						break;
					}
					goto IL_00fa;
				case 15:
					obj22 = obj2;
					obj23 = obj;
					reflectionInheritArea10 = reflectionInheritEntryData.Area;
					goto IL_0350;
				case 0:
					obj22 = obj2;
					obj23 = obj;
					reflectionInheritArea10 = null;
					goto IL_0350;
				case 6:
					((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).ShowDrag((ReflectionInheritEntryData)(reflectionInheritEntryData), (screenPosition), (Camera)(eventCamera));
					goto case 17;
				case 18:
					obj19 = obj14;
					obj20 = obj13;
					reflectionInheritArea9 = reflectionInheritArea6;
					num10 = num9;
					num11 = num8;
					num12 = (reflectionInheritEntryData.Locked ? 1 : 0);
					goto IL_03c0;
				case 4:
					if (!reflectionInheritEntryData.Locked)
					{
						num = 2;
						break;
					}
					goto IL_0105;
				default:
					if (!((ReflectionInheritController)(this)).IsBusy)
					{
						num = 8;
						break;
					}
					goto IL_0272;
				case 14:
					if (obj21 != null)
					{
						num = 4;
						break;
					}
					goto IL_0105;
				case 17:
					num = 9;
					break;
				case 16:
					reflectionInheritEntryData = ((ReflectionInheritController)(this)).Find((string)(entryID));
					obj21 = reflectionInheritEntryData?.Card;
					num = 14;
					break;
				case 8:
					if (!((ReflectionInheritController)(this)).IsDragging)
					{
						num = 16;
						break;
					}
					goto IL_0272;
				case 10:
					obj19 = obj14;
					obj20 = obj13;
					reflectionInheritArea9 = reflectionInheritArea6;
					num10 = num9;
					num11 = num8;
					num12 = 0;
					goto IL_03c0;
				case 5:
					Log.Info((string)(ZString.Format((string)("[CultivationInherit][Drag] 拖拽开始被拒绝 EntryID={0} IsBusy={1} IsDragging={2} CurrentBagID={3}"), (string)(entryID), ((((ReflectionInheritController)(this)).IsBusy ? ((byte)1) : ((byte)0))) != 0, ((((ReflectionInheritController)(this)).IsDragging ? ((byte)1) : ((byte)0))) != 0, (_bagID))));
					return (byte)(0) != 0;
				case 12:
				{
					_dragEntryID = entryID;
					_hoverSlotIndex = -1;
					_hoverPublicList = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Add((1427533557), (-1427503379))), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					((ReflectionInheritController)(this)).BuildDragBaseVisuals((ReflectionInheritEntryData)(reflectionInheritEntryData));
					ReflectionCardInheritPanel panel = _panel;
					if (panel == null)
					{
						reflectionCardInheritPanel = panel;
						num = 17;
					}
					else
					{
						reflectionCardInheritPanel = panel;
						num = 6;
					}
					break;
				}
				case 19:
					obj3 = obj4;
					obj5 = obj6;
					reflectionInheritArea = reflectionInheritArea2;
					num2 = -1;
					goto IL_0383;
				case 11:
				{
					object obj15 = obj16;
					object obj17 = obj18;
					ReflectionInheritArea? reflectionInheritArea7 = reflectionInheritArea8;
					if (reflectionInheritEntryData == null)
					{
						reflectionInheritArea2 = reflectionInheritArea7;
						obj6 = obj17;
						obj4 = obj15;
						num = 19;
					}
					else
					{
						reflectionInheritArea2 = reflectionInheritArea7;
						obj6 = obj17;
						obj4 = obj15;
						num = 13;
					}
					break;
				}
				case 21:
				{
					object obj9 = obj10;
					object obj11 = obj12;
					ReflectionInheritArea? reflectionInheritArea4 = reflectionInheritArea5;
					int num6 = num7;
					int bagID = _bagID;
					if (reflectionInheritEntryData == null)
					{
						num8 = bagID;
						num9 = num6;
						reflectionInheritArea6 = reflectionInheritArea4;
						obj13 = obj11;
						obj14 = obj9;
						num = 10;
					}
					else
					{
						num8 = bagID;
						num9 = num6;
						reflectionInheritArea6 = reflectionInheritArea4;
						obj13 = obj11;
						obj14 = obj9;
						num = 18;
					}
					break;
				}
				case 3:
					Log.Info((string)(ZString.Format((string)(obj7), (string)(obj8), (reflectionInheritArea3), (num3), (num4), (((byte)num5)) != 0)));
					return (byte)(0) != 0;
				case 13:
					obj3 = obj4;
					obj5 = obj6;
					reflectionInheritArea = reflectionInheritArea2;
					num2 = reflectionInheritEntryData.BagID;
					goto IL_0383;
				case 1:
					if (reflectionInheritEntryData.BagID == _bagID)
					{
						goto IL_00fa;
					}
					goto IL_0105;
				case 7:
					if (reflectionInheritEntryData == null)
					{
						obj = entryID;
						obj2 = "[CultivationInherit][Drag] 拖拽来源无效 EntryID={0} Area={1} SourceBagID={2} CurrentBagID={3} Locked={4}";
						num = 0;
					}
					else
					{
						obj = entryID;
						obj2 = "[CultivationInherit][Drag] 拖拽来源无效 EntryID={0} Area={1} SourceBagID={2} CurrentBagID={3} Locked={4}";
						num = 15;
					}
					break;
				case 9:
					{
						Log.Info((string)(ZString.Format((string)("[CultivationInherit][Drag] 拖拽开始 EntryID={0} Area={1} BagID={2} SlotIndex={3} InstanceID={4} ChessID={5} Level={6} SameNameSlotIndex={7}"), (string)(entryID), (ReflectionInheritArea)((int)reflectionInheritEntryData.Area), (reflectionInheritEntryData.BagID), (reflectionInheritEntryData.SlotIndex), (reflectionInheritEntryData.Card.ClientInstanceID), (reflectionInheritEntryData.Card.ChessID), (reflectionInheritEntryData.Card.Level), (_dragSameNameSlotIndex))));
						((ReflectionInheritController)(this)).RefreshDropPreview();
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0272:
					num = 5;
					break;
					IL_00fa:
					num = 12;
					break;
					IL_0105:
					num = 7;
					break;
					IL_0383:
					num7 = num2;
					reflectionInheritArea5 = reflectionInheritArea;
					obj12 = obj5;
					obj10 = obj3;
					num = 21;
					break;
					IL_03c0:
					num5 = num12;
					num4 = num11;
					num3 = num10;
					reflectionInheritArea3 = reflectionInheritArea9;
					obj8 = obj20;
					obj7 = obj19;
					num = 3;
					break;
					IL_0350:
					reflectionInheritArea8 = reflectionInheritArea10;
					obj18 = obj23;
					obj16 = obj22;
					num = 11;
					break;
				}
			}
		}

		public void MoveDrag(Vector2 screenPosition, Camera eventCamera)
		{
			int num = 4;
			ReflectionCardInheritPanel reflectionCardInheritPanel = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!((ReflectionInheritController)(this)).IsBusy)
					{
						num = 3;
						break;
					}
					return;
				default:
					if (((ReflectionInheritController)(this)).IsDragging)
					{
						num = 1;
						break;
					}
					return;
				case 3:
				{
					ReflectionCardInheritPanel panel = _panel;
					if (panel == null)
					{
						reflectionCardInheritPanel = panel;
						num = 2;
					}
					else
					{
						reflectionCardInheritPanel = panel;
						num = 0;
					}
					break;
				}
				case 2:
					return;
				case 0:
					((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).MoveDrag((screenPosition), (Camera)(eventCamera));
					return;
				}
			}
		}

		public unsafe void EndDrag(GameObject hitObject)
		{
			int num = 12;
			ReflectionCardInheritPanel reflectionCardInheritPanel = default;
			int num2 = default;
			bool flag = default;
			ReflectionCardInheritPanel reflectionCardInheritPanel3 = default;
			string dragEntryID = default;
			ReflectionCardInheritPanel reflectionCardInheritPanel2 = default;
			ReflectionInheritDecision reflectionInheritDecision = default;
			ReflectionCardInheritPanel reflectionCardInheritPanel4 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).ResolveDropTarget((_bagID), (GameObject)(hitObject), out num2, out flag);
					goto case 20;
				case 14:
					num = 1;
					break;
				default:
					if (!((ReflectionInheritController)(this)).IsDragging)
					{
						return;
					}
					num = 7;
					break;
				case 18:
					if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 21;
					}
					else
					{
						num = ((!flag) ? 4 : 10);
					}
					break;
				case 11:
				{
					num2 = -1;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					ReflectionCardInheritPanel panel4 = _panel;
					if (panel4 == null)
					{
						reflectionCardInheritPanel = panel4;
						num = 20;
					}
					else
					{
						reflectionCardInheritPanel = panel4;
						num = 2;
					}
					break;
				}
				case 6:
				{
					ReflectionCardInheritPanel panel = _panel;
					if (panel == null)
					{
						reflectionCardInheritPanel3 = panel;
						num = 9;
					}
					else
					{
						reflectionCardInheritPanel3 = panel;
						num = 3;
					}
					break;
				}
				case 7:
					dragEntryID = _dragEntryID;
					_dragEntryID = null;
					_hoverSlotIndex = -1;
					_hoverPublicList = (byte)(0) != 0;
					_dragBaseVisuals.Clear();
					_dragSameNameSlotIndex = -1;
					num = ((!((ReflectionInheritController)(this)).IsBusy) ? 11 : 17);
					break;
				case 13:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
					{
						Key = "GuideCompleteKey_InheritCardEndDrag"
					}));
					return;
				case 8:
				{
					ReflectionCardInheritPanel panel3 = _panel;
					if (panel3 == null)
					{
						reflectionCardInheritPanel2 = panel3;
						num = 14;
					}
					else
					{
						reflectionCardInheritPanel2 = panel3;
						num = 5;
					}
					break;
				}
				case 4:
					reflectionInheritDecision = ((ReflectionInheritController)(this)).Fail((ReflectionInheritError)((int)((ReflectionInheritController)(this)).GetDropOutsideError((string)(dragEntryID))));
					goto IL_00d8;
				case 10:
					reflectionInheritDecision = ((ReflectionInheritController)(this)).ReturnToCandidates((string)(dragEntryID));
					goto IL_00d8;
				case 17:
				{
					ReflectionCardInheritPanel panel2 = _panel;
					if (panel2 == null)
					{
						reflectionCardInheritPanel4 = panel2;
						num = 22;
					}
					else
					{
						reflectionCardInheritPanel4 = panel2;
						num = 16;
					}
					break;
				}
				case 3:
					((ReflectionCardInheritPanel)(reflectionCardInheritPanel3)).ShowError((ReflectionInheritError)((int)reflectionInheritDecision.Error));
					goto case 9;
				case 16:
					((ReflectionCardInheritPanel)(reflectionCardInheritPanel4)).HideDrag();
					return;
				case 21:
					reflectionInheritDecision = ((ReflectionInheritController)(this)).TryDrop((string)(dragEntryID), (_bagID), (num2));
					goto IL_00d8;
				case 9:
					num = 15;
					break;
				case 0:
					if (((ReflectionInheritController)(this)).IsGuideWaitingDragResult())
					{
						num = 19;
						break;
					}
					goto IL_02e8;
				case 5:
					((ReflectionCardInheritPanel)(reflectionCardInheritPanel2)).HideDrag();
					goto case 14;
				case 22:
					return;
				case 19:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideNotifyFailure
					{
						Reason = "拖拽操作无效"
					}));
					goto IL_02e8;
				case 1:
					Log.Info((string)(ZString.Format((string)("[CultivationInherit][Drag] 拖拽结束 EntryID={0} DropSlotIndex={1} PublicList={2} Operation={3} Error={4} UsedCount={5} UsedScore={6}"), (string)(dragEntryID), (num2), ((flag ? ((byte)1) : ((byte)0))) != 0, (ReflectionInheritOperation)((int)reflectionInheritDecision.Operation), (ReflectionInheritError)((int)reflectionInheritDecision.Error), (((ReflectionInheritController)(this)).UsedCount), (((ReflectionInheritController)(this)).UsedScore))));
					((ReflectionInheritController)(this)).Refresh();
					num = ((!((ReflectionInheritDecision)(reflectionInheritDecision)).Success) ? 0 : 13);
					break;
				case 20:
					num = 18;
					break;
				case 15:
					{
						((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Multiply((2094976413), (-238372481))), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
						return;
					}
					IL_02e8:
					num = 6;
					break;
					IL_00d8:
					num = 8;
					break;
				}
			}
		}

		private ReflectionInheritError GetDropOutsideError(string entryID)
		{
			int num = 0;
			ReflectionInheritEntryData reflectionInheritEntryData = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				default:
					reflectionInheritEntryData = ((ReflectionInheritController)(this)).FindEntry((ReflectionInheritSessionData)(_state), (string)(entryID));
					obj = reflectionInheritEntryData?.Card;
					num = 3;
					break;
				case 6:
					if (reflectionInheritEntryData.Card.IsOriginal)
					{
						num = 7;
						break;
					}
					goto IL_00b5;
				case 3:
					num = ((obj != null) ? 8 : 5);
					break;
				case 2:
					return (ReflectionInheritError)(0x7FE0CA88 ^ 2145438343);
				case 8:
					num = ((reflectionInheritEntryData.Area == (ReflectionInheritArea)2) ? 2 : 4);
					break;
				case 7:
					return (ReflectionInheritError)(14);
				case 5:
					return (ReflectionInheritError)ExprUtility.Xor((-2097817526), (-2097817525));
				case 4:
					if (reflectionInheritEntryData.Area == (ReflectionInheritArea)(1))
					{
						num = 6;
						break;
					}
					goto IL_00b5;
				case 1:
					{
						return (ReflectionInheritError)ExprUtility.Add((-201418147), (201418157));
					}
					IL_00b5:
					num = 1;
					break;
				}
			}
		}

		private bool IsGuideWaitingDragResult()
		{
			int num = 8;
			NewbieGuideStyleData newbieGuideStyleData = default;
			object obj2 = default;
			Scene scene = default;
			NewbieGuideComponent newbieGuideComponent2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					newbieGuideStyleData = (NewbieGuideStyleData)obj2;
					num = ((newbieGuideStyleData == null) ? 1 : 9);
					break;
				case 2:
				{
					NewbieGuideComponent newbieGuideComponent = ((Entity)(scene)).NewbieGuideComp();
					if (newbieGuideComponent == null)
					{
						newbieGuideComponent2 = newbieGuideComponent;
						num = 7;
					}
					else
					{
						newbieGuideComponent2 = newbieGuideComponent;
						num = 5;
					}
					break;
				}
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 6;
					}
					else
					{
						scene = clientScene;
						num = 2;
					}
					break;
				}
				case 6:
					obj = null;
					goto IL_0111;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					obj = ((NewbieGuideComponent)(newbieGuideComponent2)).GetCurrentGuideStyleData();
					goto IL_0111;
				case 1:
					return (byte)(0) != 0;
				case 9:
					num = ((!(newbieGuideStyleData.CompleteEventKey == "GuideCompleteKey_InheritCardEndDrag")) ? 3 : 4);
					break;
				case 7:
					obj = null;
					goto IL_0111;
				case 3:
					{
						Log.Info((string)(ZString.Format((string)("[CultivationInherit][Guide] 当前引导步骤不等待拖拽结果，跳过失败上报 GuideID={0} StepID={1} CompleteEventKey={2}"), (newbieGuideStyleData.GuideID), (newbieGuideStyleData.StepID), (string)(newbieGuideStyleData.CompleteEventKey))));
						return (byte)(0) != 0;
					}
					IL_0111:
					obj2 = obj;
					num = 0;
					break;
				}
			}
		}

		public void CancelDrag()
		{
			int num = 2;
			ReflectionCardInheritPanel reflectionCardInheritPanel = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				default:
					if (((ReflectionInheritController)(this)).IsDragging)
					{
						num = 1;
						break;
					}
					return;
				case 1:
				{
					Log.Info((string)(ZString.Format((string)("[CultivationInherit][Drag] 取消拖拽 EntryID={0} HoverSlotIndex={1} PublicList={2}"), (string)(_dragEntryID), (_hoverSlotIndex), ((_hoverPublicList ? ((byte)1) : ((byte)0))) != 0)));
					_dragEntryID = null;
					_hoverSlotIndex = -1;
					_hoverPublicList = (byte)(0) != 0;
					_dragBaseVisuals.Clear();
					_dragSameNameSlotIndex = -1;
					ReflectionCardInheritPanel panel = _panel;
					if (panel == null)
					{
						reflectionCardInheritPanel = panel;
						num = 0;
					}
					else
					{
						reflectionCardInheritPanel = panel;
						num = 3;
					}
					break;
				}
				case 3:
					((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).HideDrag();
					return;
				}
			}
		}

		public void EnterSlotArea(int bagID, int slotIndex)
		{
						goto __obf_state_283_default;
			__obf_state_283_4:
				if (!((ReflectionInheritController)(this)).IsBusy)
				{
					goto __obf_state_283_3;
				}
				return;
			__obf_state_283_default:
				if (((ReflectionInheritController)(this)).IsDragging)
				{
					goto __obf_state_283_4;
				}
				return;
			__obf_state_283_3:
				if (bagID == _bagID)
				{
					goto __obf_state_283_1;
				}
				return;
			__obf_state_283_0:
				if (slotIndex != _dragSameNameSlotIndex)
				{
					return;
				}
				goto IL_00a2;
			__obf_state_283_1:
				if (_dragSameNameSlotIndex >= 0)
				{
					goto __obf_state_283_0;
				}
				goto IL_00a2;
			__obf_state_283_2:
				{
					_hoverSlotIndex = slotIndex;
					_hoverPublicList = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					Log.Info((string)(ZString.Format((string)("[CultivationInherit][DragArea] 进入卡槽 EntryID={0} BagID={1} SlotIndex={2}"), (string)(_dragEntryID), (bagID), (slotIndex))));
					((ReflectionInheritController)(this)).RefreshDropPreview();
					return;
				}
			IL_00a2:
				goto __obf_state_283_2;


		}

		public void ExitSlotArea(int bagID, int slotIndex)
		{
						goto __obf_state_284_default;
			__obf_state_284_default:
				if (!((ReflectionInheritController)(this)).IsDragging)
				{
					return;
				}
				goto __obf_state_284_2;
			__obf_state_284_2:
				if (bagID == _bagID)
				{
					goto __obf_state_284_3;
				}
				return;
			__obf_state_284_3:
				if (_hoverSlotIndex != slotIndex)
				{
					return;
				}
				goto __obf_state_284_0;
			__obf_state_284_0:
				Log.Info((string)(ZString.Format((string)("[CultivationInherit][DragArea] 退出卡槽 EntryID={0} BagID={1} SlotIndex={2}"), (string)(_dragEntryID), (bagID), (slotIndex))));
				_hoverSlotIndex = -1;
				((ReflectionInheritController)(this)).RefreshDropPreview();
				return;


		}

		public void SetHoverPublicList()
		{
						goto __obf_state_285_default;
			__obf_state_285_default:
				if (((ReflectionInheritController)(this)).IsDragging)
				{
					goto __obf_state_285_0;
				}
				return;
			__obf_state_285_0:
				if (((ReflectionInheritController)(this)).IsBusy)
				{
					return;
				}
				goto __obf_state_285_2;
			__obf_state_285_2:
				_hoverSlotIndex = -1;
				_hoverPublicList = (byte)(1) != 0;
				Log.Info((string)(ZString.Format((string)("[CultivationInherit][DragArea] 进入右侧公共列表 EntryID={0}"), (string)(_dragEntryID))));
				((ReflectionInheritController)(this)).RefreshDropPreview();
				return;


		}

		public void ClearHoverPublicList()
		{
						goto __obf_state_286_default;
			__obf_state_286_1:
				if (_hoverPublicList)
				{
					goto __obf_state_286_0;
				}
				return;
			__obf_state_286_default:
				if (((ReflectionInheritController)(this)).IsDragging)
				{
					goto __obf_state_286_1;
				}
				return;
			__obf_state_286_0:
				Log.Info((string)(ZString.Format((string)("[CultivationInherit][DragArea] 退出右侧公共列表 EntryID={0}"), (string)(_dragEntryID))));
				_hoverPublicList = (byte)(0) != 0;
				((ReflectionInheritController)(this)).RefreshDropPreview();
				return;


		}

		private void BuildDragBaseVisuals(ReflectionInheritEntryData source)
		{
			int num = 0;
			int num7 = default;
			ReflectionInheritBagData reflectionInheritBagData = default;
			List<Item_ExpCard_Record_Slot.EDropVisual> list = default;
			int num4 = default;
			List<Item_ExpCard_Record_Slot.EDropVisual> list2 = default;
			int index = default;
			int value = default;
			int num3 = default;
			ReflectionInheritEntryData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					_dragBaseVisuals.Clear();
					_dragSameNameSlotIndex = -1;
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0028;
				case 3:
					_dragBaseVisuals.Add((Item_ExpCard_Record_Slot.EDropVisual)(0));
					num7 += 1;
					goto IL_0028;
				case 1:
					num = ((num7 >= 5) ? 4 : 3);
					break;
				case 4:
					if (source.Area != ReflectionInheritArea.Candidate)
					{
						return;
					}
					num = 2;
					break;
				case 2:
					reflectionInheritBagData = ((ReflectionInheritController)(this)).FindBag((ReflectionInheritSessionData)(_state), (_bagID));
					if (reflectionInheritBagData != null)
					{
						num = 5;
						break;
					}
					return;
				case 5:
					{
						List<ReflectionInheritEntryData>.Enumerator enumerator = reflectionInheritBagData.Slots.GetEnumerator();
						try
						{
							while (true)
							{
								num = 4;
								while (true)
								{
									List<Item_ExpCard_Record_Slot.EDropVisual> list3;
									int num6;
									int num5;
									switch (num)
									{
									case 6:
										list3 = list;
										num6 = num4;
										num5 = ExprUtility.Xor((-2097817526), (-2097817525));
										goto IL_026f;
									case 1:
										list3 = list;
										num6 = num4;
										num5 = 3;
										goto IL_026f;
									case 4:
										if (enumerator.MoveNext())
										{
											num = 7;
											continue;
										}
										return;
									case 3:
										list2[index] = (Item_ExpCard_Record_Slot.EDropVisual)value;
										num3 = ExprUtility.Add((num3), (1));
										goto IL_01d7;
									case 5:
										_dragSameNameSlotIndex = current.SlotIndex;
										num3 = 0;
										goto IL_01d7;
									default:
										current = enumerator.Current;
										if (current.Card != null)
										{
											num = 8;
											continue;
										}
										break;
									case 2:
										if (num3 >= _dragBaseVisuals.Count)
										{
											return;
										}
										num = 0;
										continue;
									case 8:
										if (current.Card.ChessID == source.Card.ChessID)
										{
											num = 5;
											continue;
										}
										break;
									case 0:
										{
											List<Item_ExpCard_Record_Slot.EDropVisual> dragBaseVisuals = _dragBaseVisuals;
											int num2 = num3;
											if (num3 != _dragSameNameSlotIndex)
											{
												num4 = num2;
												list = dragBaseVisuals;
												num = 1;
											}
											else
											{
												num4 = num2;
												list = dragBaseVisuals;
												num = 6;
											}
											continue;
										}
										IL_01d7:
										num = 2;
										continue;
										IL_026f:
										value = num5;
										index = num6;
										list2 = list3;
										num = 3;
										continue;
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
					IL_0028:
					num = 1;
					break;
				}
			}
		}

		private void RefreshDropPreview()
		{
			int num = 2;
			ReflectionCardInheritPanel reflectionCardInheritPanel = default;
			List<Item_ExpCard_Record_Slot.EDropVisual> list = default;
			while (true)
			{
				switch (num)
				{
				case 6:
				{
					ReflectionCardInheritPanel panel = _panel;
					if (panel == null)
					{
						reflectionCardInheritPanel = panel;
						num = 5;
					}
					else
					{
						reflectionCardInheritPanel = panel;
						num = 3;
					}
					break;
				}
				case 1:
					list = new List<Item_ExpCard_Record_Slot.EDropVisual>(_dragBaseVisuals);
					if (_hoverSlotIndex >= 0)
					{
						num = 0;
						break;
					}
					goto IL_0065;
				default:
					if (((ReflectionInheritController)(this)).IsDragging)
					{
						num = 1;
						break;
					}
					return;
				case 0:
					if (_hoverSlotIndex < list.Count)
					{
						num = 4;
						break;
					}
					goto IL_0065;
				case 5:
					return;
				case 4:
					list[_hoverSlotIndex] = (Item_ExpCard_Record_Slot.EDropVisual)2;
					goto IL_0065;
				case 3:
					{
						((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).ShowDropPreview((IReadOnlyList<Item_ExpCard_Record_Slot.EDropVisual>)(list));
						return;
					}
					IL_0065:
					num = 6;
					break;
				}
			}
		}

		public void ShowDetails(string entryID, RectTransform anchor, bool dragging = false)
		{
			int num = 4;
			ReflectionInheritEntryData reflectionInheritEntryData2 = default;
			ReflectionInheritCardData reflectionInheritCardData = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					obj = reflectionInheritEntryData2.Card;
					goto IL_00a0;
				case 2:
					((ReflectionCardInheritPanel)(_panel)).ShowDetails((ReflectionInheritCardData)(reflectionInheritCardData), (RectTransform)(anchor), ((dragging ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 1:
					obj = null;
					goto IL_00a0;
				case 3:
				{
					ReflectionInheritEntryData reflectionInheritEntryData = ((ReflectionInheritController)(this)).Find((string)(entryID));
					if (reflectionInheritEntryData == null)
					{
						reflectionInheritEntryData2 = reflectionInheritEntryData;
						num = 1;
					}
					else
					{
						reflectionInheritEntryData2 = reflectionInheritEntryData;
						num = 0;
					}
					break;
				}
				case 5:
					reflectionInheritCardData = (ReflectionInheritCardData)obj2;
					if (reflectionInheritCardData != null)
					{
						num = 2;
						break;
					}
					return;
				default:
					{
						if (!((ReflectionInheritController)(this)).IsBusy)
						{
							num = 3;
							break;
						}
						return;
					}
					IL_00a0:
					obj2 = obj;
					num = 5;
					break;
				}
			}
		}

		private ReflectionInheritSessionData CreateSessionData(CultivationInheritSourceData source, IReadOnlyList<ReflectionBagData> bags)
		{
			object obj = source?.Rating;
			int num = 4;
			object obj6 = default;
			int num7 = default;
			object obj11 = default;
			int num11 = default;
			int num10 = default;
			Scene clientScene = default;
			CultivationComponent cultivationComponent = default;
			object obj14 = default;
			int num14 = default;
			int num15 = default;
			object obj15 = default;
			object obj9 = default;
			int num9 = default;
			object obj10 = default;
			string key = default;
			CultivationInheritChessData current = default;
			int num3 = default;
			ReflectionInheritCardData reflectionInheritCardData3 = default;
			ReflectionInheritCardData reflectionInheritCardData2 = default;
			long? serverInstanceID = default;
			ReflectionInheritCardData reflectionInheritCardData5 = default;
			object obj2 = default;
			int num4 = default;
			object obj4 = default;
			ReflectionBagData current2 = default;
			ReflectionInheritBagData reflectionInheritBagData = default;
			while (true)
			{
				object obj5;
				int num6;
				object obj7;
				object obj12;
				int num12;
				int num13;
				object obj13;
				switch (num)
				{
				default:
					if (obj != null)
					{
						num = 14;
						break;
					}
					goto IL_0209;
				case 7:
					obj5 = obj6;
					num6 = num7;
					obj7 = source.Rating;
					goto IL_0243;
				case 6:
				{
					bool flag2 = source == null;
					if (source == null)
					{
						num7 = (flag2 ? 1 : 0);
						obj6 = "[CultivationInherit][Init] 继承源数据缺失 SourceNull={0} RatingNull={1} ChessListNull={2} BagsNull={3}";
						num = 2;
					}
					else
					{
						num7 = (flag2 ? 1 : 0);
						obj6 = "[CultivationInherit][Init] 继承源数据缺失 SourceNull={0} RatingNull={1} ChessListNull={2} BagsNull={3}";
						num = 7;
					}
					break;
				}
				case 5:
					Log.Error((string)("[CultivationInherit][Init] 构建失败 cultivationComp为空"));
					return null;
				case 1:
					obj12 = obj11;
					num12 = num11;
					num13 = num10;
					obj13 = source.ChessList;
					goto IL_0279;
				case 14:
					if (source.ChessList != null && bags != null)
					{
						num = 11;
						break;
					}
					goto IL_0209;
				case 8:
					clientScene = YIUIComponent.ClientScene;
					num = ((clientScene != null) ? 10 : 13);
					break;
				case 12:
					Log.Error((string)("[CultivationInherit][Init] 构建失败 账号GID为空"));
					return null;
				case 11:
					Log.Info((string)(ZString.Format((string)("[CultivationInherit][Init] 开始构建会话 SourceCount={0} BagCount={1} MaxCards={2} MaxScore={3} CommissionScriptID={4}"), (source.ChessList.Count), (bags.Count), (source.MaxChessNum), (source.Rating.Score), (source.CommissionScriptID))));
					num = ((_playerGID == 0L) ? 12 : 8);
					break;
				case 10:
					cultivationComponent = ((Entity)(clientScene)).CultivationComp();
					num = ((cultivationComponent == null) ? 5 : 9);
					break;
				case 0:
					Log.Error((string)(ZString.Format((string)(obj14), (((byte)num14)) != 0, (((byte)num15)) != 0, (((obj15 == null) ? ((byte)1) : ((byte)0))) != 0, (((bags == null) ? ((byte)1) : ((byte)0))) != 0)));
					return null;
				case 13:
					Log.Error((string)("[CultivationInherit][Init] 构建失败 ClientScene为空"));
					return null;
				case 15:
					obj12 = obj11;
					num12 = num11;
					num13 = num10;
					obj13 = null;
					goto IL_0279;
				case 3:
				{
					object obj8 = obj9;
					int num8 = num9;
					bool flag = obj10 == null;
					if (source == null)
					{
						num10 = (flag ? 1 : 0);
						num11 = num8;
						obj11 = obj8;
						num = 15;
					}
					else
					{
						num10 = (flag ? 1 : 0);
						num11 = num8;
						obj11 = obj8;
						num = 1;
					}
					break;
				}
				case 2:
					obj5 = obj6;
					num6 = num7;
					obj7 = null;
					goto IL_0243;
				case 9:
					{
						ReflectionInheritSessionData reflectionInheritSessionData = new ReflectionInheritSessionData
						{
							MaxCards = source.MaxChessNum,
							MaxScore = source.Rating.Score,
							RatingNameTextID = source.Rating.NameTextID,
							RatingLevel = source.Rating.Level,
							ScriptID = ((CultivationComponent)(cultivationComponent)).GetScriptID((((byte)(0))) != 0),
							CommissionScriptID = source.CommissionScriptID
						};
						Dictionary<string, int> dictionary = new Dictionary<string, int>();
						List<CultivationInheritChessData>.Enumerator enumerator = source.ChessList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0455:
								num = 1;
								while (true)
								{
									ReflectionInheritCardData reflectionInheritCardData;
									long? num2;
									switch (num)
									{
									case 7:
									{
										key = ZString.Format((string)("{0}:{1}"), (current.ChessID), (current.Level));
										num3 = 0;
										if (dictionary.TryGetValue(key, out var value))
										{
											num3 = value;
										}
										num = 6;
										continue;
									}
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0319;
										}
										num = 0;
										continue;
									default:
										current = enumerator.Current;
										reflectionInheritCardData3 = ((ReflectionInheritController)(this)).CreateCardData((current.ChessID), (current.Level));
										num = ((reflectionInheritCardData3 == null) ? 3 : 7);
										continue;
									case 5:
										goto IL_03c3;
									case 3:
										Log.Error((string)(ZString.Format((string)("[CultivationInherit][Init] 候选卡转换失败 ServerInstanceID={0} ChessID={1} Level={2}"), (current.InstanceID), (current.ChessID), (current.Level))));
										return null;
									case 2:
										reflectionInheritCardData = reflectionInheritCardData2;
										num2 = current.InstanceID;
										break;
									case 6:
									{
										dictionary[key] = num3 + ExprUtility.Xor((-2097817526), (-2097817525));
										reflectionInheritCardData3.ClientInstanceID = ((ReflectionInheritController)(this)).BuildClientInstanceID((_playerGID), (source.CommissionScriptID), (current.ChessID), (current.Level), (num3));
										ReflectionInheritCardData reflectionInheritCardData4 = reflectionInheritCardData3;
										if (current.InstanceID <= 0)
										{
											reflectionInheritCardData2 = reflectionInheritCardData4;
											num = 4;
										}
										else
										{
											reflectionInheritCardData2 = reflectionInheritCardData4;
											num = 2;
										}
										continue;
									}
									case 4:
										reflectionInheritCardData = reflectionInheritCardData2;
										num2 = null;
										break;
									}
									serverInstanceID = num2;
									reflectionInheritCardData5 = reflectionInheritCardData;
									num = 5;
									continue;
									IL_03c3:
									reflectionInheritCardData5.ServerInstanceID = serverInstanceID;
									reflectionInheritSessionData.Sources.Add(new ReflectionInheritEntryData
									{
										EntryID = ZString.Concat((string)("source:"), (reflectionInheritCardData3.ClientInstanceID)),
										Area = (ReflectionInheritArea)(0),
										Card = reflectionInheritCardData3
									});
									goto IL_0455;
									continue;
									end_IL_0319:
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
						default:
						{
							using (IEnumerator<ReflectionBagData> enumerator2 = bags.GetEnumerator())
							{
								while (true)
								{
									IL_0648:
									num = 6;
									while (true)
									{
										object obj3;
										int num5;
										switch (num)
										{
										case 4:
											Log.Error((string)(ZString.Format((string)(obj2), (num4))));
											return null;
										case 6:
											if (!enumerator2.MoveNext())
											{
												goto end_IL_059e;
											}
											num = 0;
											continue;
										case 5:
											obj3 = obj4;
											num5 = current2.BagID;
											break;
										case 2:
											goto IL_060d;
										case 3:
											if (current2 == null)
											{
												obj4 = "[CultivationInherit][Init] 背包转换失败 BagID={0}";
												num = 1;
											}
											else
											{
												obj4 = "[CultivationInherit][Init] 背包转换失败 BagID={0}";
												num = 5;
											}
											continue;
										case 1:
											obj3 = obj4;
											num5 = -1;
											break;
										default:
											current2 = enumerator2.Current;
											reflectionInheritBagData = ((ReflectionInheritController)(this)).CreateBagData((ReflectionBagData)(current2));
											num = ((reflectionInheritBagData == null) ? 3 : 2);
											continue;
										}
										num4 = num5;
										obj2 = obj3;
										num = 4;
										continue;
										IL_060d:
										reflectionInheritSessionData.Bags.Add(reflectionInheritBagData);
										goto IL_0648;
										continue;
										end_IL_059e:
										break;
									}
									break;
								}
							}
							switch (0)
							{
							default:
								((ReflectionInheritController)(this)).SortSessionBags((List<ReflectionInheritBagData>)(reflectionInheritSessionData.Bags));
								return reflectionInheritSessionData;
							}
						}
						}
					}
					IL_0243:
					obj10 = obj7;
					num9 = num6;
					obj9 = obj5;
					num = 3;
					break;
					IL_0279:
					obj15 = obj13;
					num15 = num13;
					num14 = num12;
					obj14 = obj12;
					num = 0;
					break;
					IL_0209:
					num = 6;
					break;
				}
			}
		}

		private void SortSessionBags(List<ReflectionInheritBagData> bags)
		{
			int num = 0;
			<>c__DisplayClass55_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (bags.Count <= ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						return;
					}
					num = 2;
					continue;
				case 2:
					obj.configOrder = ReflectionBagSortUtil.BuildConfigOrder();
					bags.Sort(obj.<SortSessionBags>b__0);
					return;
				}
				obj = new <>c__DisplayClass55_0();
				if (bags == null)
				{
					return;
				}
				num = 1;
			}
		}

		private ReflectionInheritBagData CreateBagData(ReflectionBagData source)
		{
			int num = ((source != null) ? 10 : 8);
			ReflectionInheritBagData reflectionInheritBagData = default;
			int num2 = default;
			ReflectionBagCardData reflectionBagCardData = default;
			object obj = default;
			ReflectionInheritCardData reflectionInheritCardData = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 10:
					reflectionInheritBagData = new ReflectionInheritBagData
					{
						BagID = source.BagID,
						Name = source.BagName,
						Unlocked = (source.State == 0),
						IsPrivilegeBag = source.IsPrivilegeBag
					};
					if (source.ChessInfoList != null)
					{
						num = 15;
						break;
					}
					goto IL_00f6;
				case 14:
					obj2 = source.ChessInfoList[num2];
					goto IL_034d;
				case 2:
					Log.Error((string)(ZString.Format((string)("[CultivationInherit][Init] 背包卡片数量超过容量 BagID={0} CardCount={1} Capacity={2}"), (source.BagID), (source.ChessInfoList.Count), (5))));
					return null;
				case 6:
					Log.Error((string)(ZString.Format((string)("[CultivationInherit][Init] 背包卡转换失败 BagID={0} SlotIndex={1} ChessID={2} Level={3}"), (source.BagID), (num2), (reflectionBagCardData.ChessID), (reflectionBagCardData.Level))));
					return null;
				case 13:
					reflectionBagCardData = (ReflectionBagCardData)obj;
					reflectionInheritCardData = null;
					if (reflectionInheritBagData.Unlocked && reflectionBagCardData != null)
					{
						num = 4;
						break;
					}
					goto IL_0328;
				default:
					Log.Error((string)("[CultivationInherit][Init] 背包源数据为空"));
					return null;
				case 4:
					if (reflectionBagCardData.ChessID > 0)
					{
						num = 7;
						break;
					}
					goto IL_0328;
				case 7:
					reflectionInheritCardData = ((ReflectionInheritController)(this)).CreateCardData((reflectionBagCardData.ChessID), (reflectionBagCardData.Level));
					num = ((reflectionInheritCardData == null) ? 6 : 0);
					break;
				case 3:
					num2 = 0;
					goto IL_0102;
				case 11:
					if (num2 >= source.ChessInfoList.Count)
					{
						goto IL_0162;
					}
					num = 14;
					break;
				case 15:
					if (source.ChessInfoList.Count > 5)
					{
						num = 2;
						break;
					}
					goto IL_00f6;
				case 5:
					num = ((num2 >= 5) ? 9 : 1);
					break;
				case 12:
					reflectionInheritBagData.Slots.Add(new ReflectionInheritEntryData
					{
						EntryID = ZString.Format((string)("slot:{0}:{1}"), (source.BagID), (num2)),
						Area = (ReflectionInheritArea)(1),
						BagID = source.BagID,
						SlotIndex = num2,
						Locked = ((reflectionInheritBagData.Unlocked ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))),
						Card = reflectionInheritCardData
					});
					num2 += 1;
					goto IL_0102;
				case 0:
					reflectionInheritCardData.IsOriginal = (byte)(1) != 0;
					reflectionInheritCardData.OriginBagID = source.BagID;
					reflectionInheritCardData.OriginSlotIndex = num2;
					goto IL_0328;
				case 1:
					if (source.ChessInfoList != null)
					{
						num = 11;
						break;
					}
					goto IL_0162;
				case 9:
					{
						Log.Info((string)(ZString.Format((string)("[CultivationInherit][Init] 背包转换完成 BagID={0} Unlocked={1} SlotCount={2}"), (reflectionInheritBagData.BagID), ((reflectionInheritBagData.Unlocked ? ((byte)1) : ((byte)0))) != 0, (reflectionInheritBagData.Slots.Count))));
						return reflectionInheritBagData;
					}
					IL_00f6:
					num = 3;
					break;
					IL_0328:
					num = 12;
					break;
					IL_0162:
					obj2 = null;
					goto IL_034d;
					IL_0102:
					num = 5;
					break;
					IL_034d:
					obj = obj2;
					num = 13;
					break;
				}
			}
		}

		private ReflectionInheritCardData CreateCardData(int itemID, int level)
		{
			int num = 4;
			ReflectionInheritCardData reflectionInheritCardData = default;
			cfg.Board.CChess cChess = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					reflectionInheritCardData.IconStyle = 3;
					break;
				case 11:
					if (((cfg.Board.CChess)(cChess)).Tags != null)
					{
						num = 3;
						continue;
					}
					break;
				case 10:
					reflectionInheritCardData.IconStyle = 0;
					break;
				default:
					cChess = ItemHelper.GetChessCfgByItemID((itemID));
					num = ((cChess != null) ? 13 : 2);
					continue;
				case 5:
					reflectionInheritCardData.Score = ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).PurpleCardInheritRequiredValue;
					goto IL_005d;
				case 7:
					reflectionInheritCardData.Score = ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).GoldCardInheritRequiredValue;
					goto IL_005d;
				case 3:
					if (((cfg.Board.CChess)(cChess)).Tags.Count > 0)
					{
						num = 6;
						continue;
					}
					break;
				case 9:
					reflectionInheritCardData.Score = ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).BlueCardInheritRequiredValue;
					goto IL_005d;
				case 2:
					Log.Error((string)(ZString.Format((string)("[CultivationInherit][Init] 心得卡配置不存在 itemID={0} Level={1}"), (itemID), (level))));
					return null;
				case 12:
					reflectionInheritCardData.IconStyle = 2;
					break;
				case 1:
					reflectionInheritCardData.IconStyle = 1;
					break;
				case 13:
				{
					reflectionInheritCardData = new ReflectionInheritCardData
					{
						ItemID = itemID,
						ChessID = ((cfg.Board.CChess)(cChess)).Id,
						Level = level,
						OriginalLevel = level,
						Name = ((cfg.Board.CChess)(cChess)).Name,
						Icon = ((cfg.Board.CChess)(cChess)).Icon,
						Rarity = (int)((cfg.Board.CChess)(cChess)).Rarity
					};
					cfg.Board.ERarityType eRarityType = ((cfg.Board.CChess)(cChess)).Rarity;
					switch (eRarityType - (1))
					{
					case cfg.Board.ERarityType.Epic:
						num = 7;
						continue;
					case cfg.Board.ERarityType.Nan:
						num = 8;
						continue;
					case cfg.Board.ERarityType.Normal:
						num = 9;
						continue;
					case cfg.Board.ERarityType.Rare:
						num = 5;
						continue;
					}
					goto IL_005d;
				}
				case 6:
				{
					cfg.Board.EChessTag eChessTag = ((cfg.Board.CChessTag)(((cfg.Board.CChess)(cChess)).Tags[ExprUtility.Multiply((-1691519837), (0))])).Tag;
					switch (eChessTag - ExprUtility.Xor((-2097817526), (-2097817525)))
					{
					case cfg.Board.EChessTag.Block:
						num = 1;
						continue;
					case cfg.Board.EChessTag.Dodge:
						num = 12;
						continue;
					case cfg.Board.EChessTag.AllTag:
						num = 10;
						continue;
					case cfg.Board.EChessTag.Focus:
						num = 0;
						continue;
					}
					break;
				}
				case 8:
					{
						reflectionInheritCardData.Score = ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).GreenCardInheritRequiredValue;
						goto IL_005d;
					}
					IL_005d:
					num = 11;
					continue;
				}
				break;
			}
			return reflectionInheritCardData;
		}

		public ReflectionInheritSessionData Snapshot()
		{
			return ((ReflectionInheritSessionData)(_state)).Clone();
		}

		public bool HasAnyBagFull()
		{
			switch (0)
			{
			default:
			{
				List<ReflectionInheritBagData>.Enumerator enumerator = _state.Bags.GetEnumerator();
				try
				{
					while (true)
					{
						IL_008d:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								return (byte)(1) != 0;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_0033;
							}
							ReflectionInheritBagData current = enumerator.Current;
							if (((ReflectionInheritController)(this)).IsBagFull((ReflectionInheritBagData)(current)))
							{
								num = 2;
								continue;
							}
							goto IL_008d;
							continue;
							end_IL_0033:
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
		}

		private bool IsBagFull(ReflectionInheritBagData bag)
		{
			int num;
			if (bag != null)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_001e;
			IL_001e:
			num = 1;
			goto IL_0009;
			IL_0009:
			ReflectionInheritEntryData current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 0:
				{
					int num2 = 0;
					List<ReflectionInheritEntryData>.Enumerator enumerator = bag.Slots.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00d5:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 3:
									num2 += 1;
									if (current.Card == null)
									{
										num = 1;
										continue;
									}
									break;
								case 1:
									return (byte)(0) != 0;
								default:
									current = enumerator.Current;
									if (!current.Locked)
									{
										num = 3;
										continue;
									}
									break;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_0078;
								}
								goto IL_00d5;
								continue;
								end_IL_0078:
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
						_ => num2 > 0, 
					};
				}
				}
				if (!bag.Unlocked)
				{
					break;
				}
				num = 0;
			}
			goto IL_001e;
		}

		public List<ReflectionInheritEntryData> Candidates()
		{
			switch (0)
			{
			default:
			{
				HashSet<long> hashSet = ((ReflectionInheritController)(this)).GetConsumedInstanceIDs((ReflectionInheritSessionData)(_state));
				List<ReflectionInheritEntryData> list = new List<ReflectionInheritEntryData>();
				List<ReflectionInheritEntryData>.Enumerator enumerator = _state.Sources.GetEnumerator();
				try
				{
					ReflectionInheritEntryData current = default;
					while (true)
					{
						IL_0099:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (current.Card != null)
								{
									num = 1;
									continue;
								}
								break;
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_004f;
								}
								num = 0;
								continue;
							case 3:
								list.Add(current);
								break;
							case 1:
								if (!((HashSet<long>)(hashSet)).Contains((current.Card.ClientInstanceID)))
								{
									num = 3;
									continue;
								}
								break;
							}
							goto IL_0099;
							continue;
							end_IL_004f:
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
					_ => ((ReflectionInheritController)(this)).SortEntries((IEnumerable<ReflectionInheritEntryData>)(list)), 
				};
			}
			}
		}

		public List<ReflectionInheritEntryData> Discard(int bagID)
		{
			int num = 0;
			ReflectionInheritBagData reflectionInheritBagData = default;
			while (true)
			{
				switch (num)
				{
				default:
					reflectionInheritBagData = ((ReflectionInheritController)(this)).FindBag((ReflectionInheritSessionData)(_state), (bagID));
					if (reflectionInheritBagData != null)
					{
						break;
					}
					return new List<ReflectionInheritEntryData>();
				case 1:
					return ((ReflectionInheritController)(this)).SortEntries((IEnumerable<ReflectionInheritEntryData>)(reflectionInheritBagData.Discard));
				}
				num = 1;
			}
		}

		public ReflectionInheritEntryData Find(string entryID)
		{
			int num = 1;
			ReflectionInheritEntryData reflectionInheritEntryData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return null;
				case 2:
					return ((ReflectionInheritEntryData)(reflectionInheritEntryData)).Clone();
				}
				ReflectionInheritEntryData reflectionInheritEntryData2 = ((ReflectionInheritController)(this)).FindEntry((ReflectionInheritSessionData)(_state), (string)(entryID));
				if (reflectionInheritEntryData2 == null)
				{
					reflectionInheritEntryData = reflectionInheritEntryData2;
					num = 0;
				}
				else
				{
					reflectionInheritEntryData = reflectionInheritEntryData2;
					num = 2;
				}
			}
		}

		public bool CanUpgrade(string entryID, int bagID)
		{
			int num = 3;
			object obj = default;
			ReflectionInheritBagData reflectionInheritBagData = default;
			ReflectionInheritEntryData reflectionInheritEntryData = default;
			ReflectionInheritEntryData current = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (obj != null)
					{
						num = 7;
						break;
					}
					goto IL_0078;
				case 4:
					num = ((!((ReflectionInheritController)(this)).AlreadyRecorded((ReflectionInheritBagData)(reflectionInheritBagData), (reflectionInheritEntryData.Card.ChessID))) ? 2 : 5);
					break;
				case 5:
					return (byte)(0) != 0;
				default:
					reflectionInheritEntryData = ((ReflectionInheritController)(this)).FindEntry((ReflectionInheritSessionData)(_state), (string)(entryID));
					reflectionInheritBagData = ((ReflectionInheritController)(this)).FindBag((ReflectionInheritSessionData)(_state), (bagID));
					obj = reflectionInheritEntryData?.Card;
					num = 6;
					break;
				case 0:
					if (reflectionInheritBagData.Unlocked)
					{
						num = 4;
						break;
					}
					goto IL_0078;
				case 1:
					return (byte)(0) != 0;
				case 7:
					if (reflectionInheritEntryData.Area == ReflectionInheritArea.Candidate && reflectionInheritBagData != null)
					{
						num = 0;
						break;
					}
					goto IL_0078;
				case 2:
					{
						List<ReflectionInheritEntryData>.Enumerator enumerator = reflectionInheritBagData.Slots.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0185:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (reflectionInheritEntryData.Card.Level > current.Card.Level)
										{
											num = 6;
											continue;
										}
										break;
									case 6:
										return (byte)(1) != 0;
									case 5:
										if (current.Card.ChessID == reflectionInheritEntryData.Card.ChessID)
										{
											num = 2;
											continue;
										}
										break;
									case 4:
										if (current.Card.IsOriginal)
										{
											num = 0;
											continue;
										}
										break;
									case 0:
										if (!current.Card.UpgradeClientInstanceID.HasValue)
										{
											num = 5;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (current.Card != null)
										{
											num = 4;
											continue;
										}
										break;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 3;
											continue;
										}
										goto end_IL_0126;
									}
									goto IL_0185;
									continue;
									end_IL_0126:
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
							_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
						};
					}
					IL_0078:
					num = 1;
					break;
				}
			}
		}

		private List<ReflectionInheritEntryData> SortEntries(IEnumerable<ReflectionInheritEntryData> entries)
		{
			switch (0)
			{
			default:
			{
				List<ReflectionInheritEntryData> list = new List<ReflectionInheritEntryData>();
				using (IEnumerator<ReflectionInheritEntryData> enumerator = entries.GetEnumerator())
				{
					while (true)
					{
						IL_0047:
						int num = 1;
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
								goto end_IL_002f;
							}
							ReflectionInheritEntryData current = enumerator.Current;
							list.Add(((ReflectionInheritEntryData)(current)).Clone());
							goto IL_0047;
							continue;
							end_IL_002f:
							break;
						}
						break;
					}
				}
				switch (0)
				{
				default:
					list.Sort(CompareEntry);
					return list;
				}
			}
			}
		}

		private int CompareEntry(ReflectionInheritEntryData left, ReflectionInheritEntryData right)
		{
			int num = 16;
			ref int reference3 = default;
			ReflectionInheritCardData reflectionInheritCardData4 = default;
			int num17 = default;
			ReflectionInheritCardData reflectionInheritCardData7 = default;
			ref int reference8 = default;
			ref int reference6 = default;
			ref int reference = default;
			int value = default;
			long? num8 = default;
			ReflectionInheritCardData reflectionInheritCardData8 = default;
			long? num14 = default;
			ReflectionInheritCardData reflectionInheritCardData2 = default;
			long? n = default;
			long? n2 = default;
			int num11 = default;
			ref int reference4 = default;
			int value2 = default;
			int num5 = default;
			ReflectionInheritCardData reflectionInheritCardData6 = default;
			ref int reference9 = default;
			int value3 = default;
			ReflectionInheritCardData reflectionInheritCardData5 = default;
			ReflectionInheritCardData reflectionInheritCardData3 = default;
			ReflectionInheritCardData reflectionInheritCardData = default;
			while (true)
			{
				ref int reference2;
				int num6;
				int num16;
				ref int reference5;
				int num10;
				int num9;
				long? num13;
				long? num15;
				ref int reference7;
				int num12;
				int num7;
				long? num3;
				int num4;
				switch (num)
				{
				case 9:
					reference2 = ref reference3;
					num6 = reflectionInheritCardData4.Rarity;
					goto IL_030a;
				case 28:
				{
					num16 = num17;
					ReflectionInheritCardData card8 = left.Card;
					if (card8 == null)
					{
						reflectionInheritCardData7 = card8;
						reference8 = ref num16;
						num = 4;
					}
					else
					{
						reflectionInheritCardData7 = card8;
						reference8 = ref num16;
						num = 15;
					}
					break;
				}
				case 0:
					reference5 = ref reference6;
					num10 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_03b2;
				case 17:
				{
					int num2 = reference.CompareTo(value);
					if (num2 != 0)
					{
						return num2;
					}
					num = 8;
					break;
				}
				case 6:
				{
					long? num18 = num8;
					ReflectionInheritCardData card6 = right.Card;
					if (card6 == null)
					{
						reflectionInheritCardData8 = card6;
						num14 = num18;
						num = 2;
					}
					else
					{
						reflectionInheritCardData8 = card6;
						num14 = num18;
						num = 5;
					}
					break;
				}
				case 13:
					num9 = reflectionInheritCardData2.Level;
					goto IL_0333;
				case 5:
					num13 = num14;
					num15 = reflectionInheritCardData8.ClientInstanceID;
					goto IL_0406;
				case 3:
					reference2 = ref reference3;
					num6 = 0;
					goto IL_030a;
				case 22:
				{
					int num2 = Nullable.Compare(n, n2);
					if (num2 != 0)
					{
						return num2;
					}
					num = 19;
					break;
				}
				case 23:
				{
					ReflectionInheritCardData card2 = right.Card;
					if (card2 == null)
					{
						reflectionInheritCardData2 = card2;
						num = 1;
					}
					else
					{
						reflectionInheritCardData2 = card2;
						num = 13;
					}
					break;
				}
				case 4:
					reference7 = ref reference8;
					num12 = 0;
					goto IL_035e;
				case 21:
				{
					num16 = num11;
					ReflectionInheritCardData card7 = left.Card;
					if (card7 == null)
					{
						reflectionInheritCardData4 = card7;
						reference3 = ref num16;
						num = 3;
					}
					else
					{
						reflectionInheritCardData4 = card7;
						reference3 = ref num16;
						num = 9;
					}
					break;
				}
				case 10:
				{
					int num2 = reference4.CompareTo(value2);
					if (num2 != 0)
					{
						return num2;
					}
					num = 23;
					break;
				}
				case 2:
					num13 = num14;
					num15 = null;
					goto IL_0406;
				case 7:
				{
					num16 = num5;
					ReflectionInheritCardData card5 = left.Card;
					if (card5 == null)
					{
						reflectionInheritCardData6 = card5;
						reference6 = ref num16;
						num = 0;
					}
					else
					{
						reflectionInheritCardData6 = card5;
						reference6 = ref num16;
						num = 18;
					}
					break;
				}
				case 25:
				{
					int num2 = reference9.CompareTo(value3);
					if (num2 != 0)
					{
						return num2;
					}
					num = 24;
					break;
				}
				case 15:
					reference7 = ref reference8;
					num12 = reflectionInheritCardData7.Level;
					goto IL_035e;
				case 18:
					reference5 = ref reference6;
					num10 = reflectionInheritCardData6.ChessID;
					goto IL_03b2;
				case 26:
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02df;
				default:
				{
					ReflectionInheritCardData card4 = right.Card;
					if (card4 == null)
					{
						reflectionInheritCardData5 = card4;
						num = 26;
					}
					else
					{
						reflectionInheritCardData5 = card4;
						num = 20;
					}
					break;
				}
				case 1:
					num9 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0333;
				case 12:
					num3 = null;
					goto IL_03db;
				case 20:
					num7 = reflectionInheritCardData5.Rarity;
					goto IL_02df;
				case 8:
				{
					ReflectionInheritCardData card3 = right.Card;
					if (card3 == null)
					{
						reflectionInheritCardData3 = card3;
						num = 11;
					}
					else
					{
						reflectionInheritCardData3 = card3;
						num = 27;
					}
					break;
				}
				case 27:
					num4 = reflectionInheritCardData3.ChessID;
					goto IL_0387;
				case 11:
					num4 = 0;
					goto IL_0387;
				case 14:
					num3 = reflectionInheritCardData.ClientInstanceID;
					goto IL_03db;
				case 24:
				{
					ReflectionInheritCardData card = left.Card;
					if (card == null)
					{
						reflectionInheritCardData = card;
						num = 12;
					}
					else
					{
						reflectionInheritCardData = card;
						num = 14;
					}
					break;
				}
				case 19:
					{
						return string.Compare(left.EntryID, right.EntryID, (StringComparison)ExprUtility.Add((2018297415), (-2018297411)));
					}
					IL_0387:
					num5 = num4;
					num = 7;
					break;
					IL_03db:
					num8 = num3;
					num = 6;
					break;
					IL_030a:
					value2 = num6;
					reference4 = ref reference2;
					num = 10;
					break;
					IL_02df:
					num11 = num7;
					num = 21;
					break;
					IL_0406:
					n2 = num15;
					n = num13;
					num = 22;
					break;
					IL_0333:
					num17 = num9;
					num = 28;
					break;
					IL_03b2:
					value3 = num10;
					reference9 = ref reference5;
					num = 25;
					break;
					IL_035e:
					value = num12;
					reference = ref reference7;
					num = 17;
					break;
				}
			}
		}

		private long BuildClientInstanceID(ulong gid, int commissionScriptID, int chessID, int level, int ordinal)
		{
			int num = 1;
			long num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = 1;
					break;
				default:
					num2 = 1939669891;
					num2 = ExprUtility.Xor((num2), ((long)gid)) * (6901114197204196789L * -838253881);
					num2 = (num2 ^ commissionScriptID) * (6901114197204196789L * -838253881);
					num2 = ExprUtility.Xor((num2), (chessID)) * (6901114197204196789L * -838253881);
					num2 = ExprUtility.Multiply((ExprUtility.Xor((num2), (level))), (6901114197204196789L * -838253881));
					num2 = (num2 ^ ordinal) * ExprUtility.Multiply((6901114197204196789L), (-838253881));
					if (num2 < ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						continue;
					}
					goto IL_001a;
				case 2:
					{
						num2 = -num2;
						goto IL_001a;
					}
					IL_001a:
					if (num2 == 0L)
					{
						num = 0;
						continue;
					}
					break;
				}
				break;
			}
			return num2;
		}

		private long? GetConsumption(ReflectionInheritCardData card)
		{
			int num = ((card != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!card.IsOriginal) ? 3 : 0);
					break;
				default:
					return null;
				case 3:
					return card.ClientInstanceID;
				case 0:
					return card.UpgradeClientInstanceID;
				}
			}
		}

		private HashSet<long> GetConsumedInstanceIDs(ReflectionInheritSessionData state)
		{
			switch (0)
			{
			default:
			{
				HashSet<long> hashSet = new HashSet<long>();
				List<ReflectionInheritBagData>.Enumerator enumerator = state.Bags.GetEnumerator();
				try
				{
					long? num2 = default;
					while (true)
					{
						switch (0)
						{
						}
						if (enumerator.MoveNext())
						{
							switch (0)
							{
							}
							List<ReflectionInheritEntryData>.Enumerator enumerator2 = enumerator.Current.Slots.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0083:
									int num = 1;
									while (true)
									{
										switch (num)
										{
										case 1:
											if (!enumerator2.MoveNext())
											{
												goto end_IL_006e;
											}
											num = 2;
											continue;
										case 0:
											((HashSet<long>)(hashSet)).Add((num2.Value));
											break;
										default:
										{
											ReflectionInheritEntryData current = enumerator2.Current;
											num2 = ((ReflectionInheritController)(this)).GetConsumption((ReflectionInheritCardData)(current.Card));
											if (num2.HasValue)
											{
												num = 0;
												continue;
											}
											break;
										}
										}
										goto IL_0083;
										continue;
										end_IL_006e:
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
							continue;
						}
						return hashSet;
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

		private bool AlreadyRecorded(ReflectionInheritBagData bag, int chessID)
		{
			switch (0)
			{
			default:
			{
				List<ReflectionInheritEntryData>.Enumerator enumerator = bag.Slots.GetEnumerator();
				try
				{
					ReflectionInheritEntryData current = default;
					ReflectionInheritCardData reflectionInheritCardData = default;
					int num3 = default;
					while (true)
					{
						IL_00b8:
						int num = 3;
						while (true)
						{
							int num2;
							switch (num)
							{
							case 2:
								if (((ReflectionInheritController)(this)).GetConsumption((ReflectionInheritCardData)(current.Card)).HasValue)
								{
									num = 1;
									continue;
								}
								break;
							case 0:
								num2 = ((reflectionInheritCardData.ChessID == chessID) ? 1 : 0);
								goto IL_0116;
							default:
							{
								current = enumerator.Current;
								ReflectionInheritCardData card = current.Card;
								if (card == null)
								{
									reflectionInheritCardData = card;
									num = 5;
								}
								else
								{
									reflectionInheritCardData = card;
									num = 0;
								}
								continue;
							}
							case 6:
								if (num3 != 0)
								{
									num = 2;
									continue;
								}
								break;
							case 5:
								num2 = 0;
								goto IL_0116;
							case 1:
								return (byte)(1) != 0;
							case 3:
								{
									if (enumerator.MoveNext())
									{
										num = 4;
										continue;
									}
									goto end_IL_0035;
								}
								IL_0116:
								num3 = num2;
								num = 6;
								continue;
							}
							goto IL_00b8;
							continue;
							end_IL_0035:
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
		}

		private ReflectionInheritBagData FindBag(ReflectionInheritSessionData state, int bagID)
		{
			return state.Bags.Find((ReflectionInheritBagData x) => x.BagID == bagID);
		}

		private ReflectionInheritEntryData FindEntry(ReflectionInheritSessionData state, string entryID)
		{
			int num = 1;
			<>c__DisplayClass82_0 obj = default;
			ReflectionInheritEntryData reflectionInheritEntryData4 = default;
			ReflectionInheritBagData current = default;
			Predicate<ReflectionInheritEntryData> match2 = default;
			List<ReflectionInheritEntryData> list2 = default;
			ReflectionInheritEntryData reflectionInheritEntryData3 = default;
			Predicate<ReflectionInheritEntryData> match = default;
			List<ReflectionInheritEntryData> list = default;
			ReflectionInheritEntryData reflectionInheritEntryData2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass82_0();
					obj.entryID = entryID;
					reflectionInheritEntryData4 = state.Sources.Find(obj.<FindEntry>b__0);
					num = ((reflectionInheritEntryData4 == null) ? 2 : 0);
					break;
				case 0:
					if (((HashSet<long>)(((ReflectionInheritController)(this)).GetConsumedInstanceIDs((ReflectionInheritSessionData)(state)))).Contains((reflectionInheritEntryData4.Card.ClientInstanceID)))
					{
						return null;
					}
					return reflectionInheritEntryData4;
				case 2:
				{
					List<ReflectionInheritBagData>.Enumerator enumerator = state.Bags.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00f7:
							num = 6;
							while (true)
							{
								List<ReflectionInheritEntryData> list3;
								Predicate<ReflectionInheritEntryData> predicate;
								ReflectionInheritEntryData reflectionInheritEntryData;
								List<ReflectionInheritEntryData> list4;
								Predicate<ReflectionInheritEntryData> predicate2;
								switch (num)
								{
								case 3:
									list3 = current.Discard;
									predicate = obj.<>9__2;
									if (predicate == null)
									{
										match2 = predicate;
										list2 = list3;
										num = 8;
										continue;
									}
									goto IL_01dc;
								case 5:
									reflectionInheritEntryData = list2.Find(match2);
									break;
								case 2:
									return reflectionInheritEntryData3;
								case 8:
									list3 = list2;
									predicate = (obj.<>9__2 = obj.<FindEntry>b__2);
									goto IL_01dc;
								default:
									current = enumerator.Current;
									list4 = current.Slots;
									predicate2 = obj.<>9__1;
									if (predicate2 == null)
									{
										match = predicate2;
										list = list4;
										num = 0;
										continue;
									}
									goto IL_01ae;
								case 4:
									goto IL_0143;
								case 0:
									list4 = list;
									predicate2 = (obj.<>9__1 = obj.<FindEntry>b__1);
									goto IL_01ae;
								case 6:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_00a2;
								case 7:
									{
										reflectionInheritEntryData = list.Find(match);
										if (reflectionInheritEntryData == null)
										{
											reflectionInheritEntryData2 = reflectionInheritEntryData;
											num = 3;
											continue;
										}
										break;
									}
									IL_01dc:
									match2 = predicate;
									list2 = list3;
									num = 5;
									continue;
									IL_01ae:
									match = predicate2;
									list = list4;
									num = 7;
									continue;
								}
								reflectionInheritEntryData2 = reflectionInheritEntryData;
								num = 4;
								continue;
								IL_0143:
								reflectionInheritEntryData3 = reflectionInheritEntryData2;
								if (reflectionInheritEntryData3 != null)
								{
									num = 2;
									continue;
								}
								goto IL_00f7;
								continue;
								end_IL_00a2:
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
		}

		public ReflectionInheritDecision PreviewDrop(string entryID, int bagID, int slotIndex)
		{
			int num = 5;
			ReflectionInheritBagData reflectionInheritBagData = default;
			ReflectionInheritEntryData reflectionInheritEntryData = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					return ((ReflectionInheritController)(this)).Fail((ReflectionInheritError)(1));
				case 7:
					if (slotIndex >= reflectionInheritBagData.Slots.Count)
					{
						goto IL_0217;
					}
					num = 13;
					break;
				case 0:
					num = reflectionInheritEntryData.Area switch
					{
						ReflectionInheritArea.BagSlot => 15, 
						ReflectionInheritArea.Candidate => 17, 
						ReflectionInheritArea.Discard => 10, 
						_ => 8, 
					};
					break;
				case 10:
					return ((ReflectionInheritController)(this)).PreviewRestore((ReflectionInheritEntryData)(reflectionInheritEntryData), (ReflectionInheritBagData)(reflectionInheritBagData), (slotIndex));
				case 2:
					num = ((obj == null) ? 6 : 11);
					break;
				case 9:
					return ((ReflectionInheritController)(this)).Fail((ReflectionInheritError)(ExprUtility.Add((2018297415), (-2018297411))));
				case 17:
					return ((ReflectionInheritController)(this)).PreviewPlaceCandidate((ReflectionInheritEntryData)(reflectionInheritEntryData), (ReflectionInheritBagData)(reflectionInheritBagData), (slotIndex));
				case 4:
					return ((ReflectionInheritController)(this)).Fail((ReflectionInheritError)(3));
				case 14:
					if (reflectionInheritBagData.Slots[slotIndex].Locked)
					{
						goto IL_00d5;
					}
					num = 12;
					break;
				default:
					reflectionInheritEntryData = ((ReflectionInheritController)(this)).FindEntry((ReflectionInheritSessionData)(_state), (string)(entryID));
					obj = reflectionInheritEntryData?.Card;
					num = 2;
					break;
				case 13:
					if (reflectionInheritBagData.Unlocked)
					{
						num = 14;
						break;
					}
					goto IL_00d5;
				case 12:
					if (reflectionInheritEntryData.Area != ReflectionInheritArea.Candidate)
					{
						num = 16;
						break;
					}
					goto IL_00ca;
				case 1:
					return ((ReflectionInheritController)(this)).Fail((ReflectionInheritError)(2));
				case 11:
					reflectionInheritBagData = ((ReflectionInheritController)(this)).FindBag((ReflectionInheritSessionData)(_state), (bagID));
					if (reflectionInheritBagData != null)
					{
						num = 3;
						break;
					}
					goto IL_0217;
				case 15:
					return ((ReflectionInheritController)(this)).PreviewMove((ReflectionInheritEntryData)(reflectionInheritEntryData), (slotIndex));
				case 16:
					if (reflectionInheritEntryData.BagID != bagID)
					{
						num = 9;
						break;
					}
					goto IL_00ca;
				case 3:
					if (slotIndex >= 0)
					{
						num = 7;
						break;
					}
					goto IL_0217;
				case 8:
					{
						return ((ReflectionInheritController)(this)).Fail((ReflectionInheritError)(ExprUtility.Xor((-2097817526), (-2097817525))));
					}
					IL_00ca:
					num = 0;
					break;
					IL_0217:
					num = 1;
					break;
					IL_00d5:
					num = 4;
					break;
				}
			}
		}

		private ReflectionInheritDecision PreviewMove(ReflectionInheritEntryData source, int slotIndex)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((ReflectionInheritController)(this)).Allow((ReflectionInheritOperation)(ExprUtility.Multiply((-1691519837), (0))), (slotIndex));
				case 2:
					return ((ReflectionInheritController)(this)).Allow((ReflectionInheritOperation)(5), (slotIndex));
				}
				num = ((source.SlotIndex != slotIndex) ? 2 : 1);
			}
		}

		private ReflectionInheritDecision PreviewRestore(ReflectionInheritEntryData source, ReflectionInheritBagData bag, int slotIndex)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((ReflectionInheritController)(this)).Fail((ReflectionInheritError)(5));
				case 3:
					if (((ReflectionInheritController)(this)).RemainingCount <= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						break;
					}
					goto IL_006a;
				default:
					if (bag.Slots[slotIndex].Card == null)
					{
						num = 3;
						break;
					}
					goto IL_006a;
				case 1:
					num = ((((ReflectionInheritController)(this)).FindSameNameSlot((ReflectionInheritBagData)(bag), (source.Card.ChessID)) == null) ? 5 : 4);
					break;
				case 4:
					return ((ReflectionInheritController)(this)).Fail((ReflectionInheritError)(6));
				case 5:
					{
						return ((ReflectionInheritController)(this)).Allow((ReflectionInheritOperation)(4), (slotIndex));
					}
					IL_006a:
					num = 1;
					break;
				}
			}
		}

		private ReflectionInheritDecision PreviewPlaceCandidate(ReflectionInheritEntryData source, ReflectionInheritBagData bag, int slotIndex)
		{
			int num = 0;
			ReflectionInheritEntryData reflectionInheritEntryData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((ReflectionInheritController)(this)).PreviewUpgrade((ReflectionInheritEntryData)(source), (ReflectionInheritEntryData)(reflectionInheritEntryData), (slotIndex));
				case 2:
					return ((ReflectionInheritController)(this)).PreviewFillOrReplace((ReflectionInheritEntryData)(bag.Slots[slotIndex]), (slotIndex));
				}
				reflectionInheritEntryData = ((ReflectionInheritController)(this)).FindSameNameSlot((ReflectionInheritBagData)(bag), (source.Card.ChessID));
				num = ((reflectionInheritEntryData != null) ? 1 : 2);
			}
		}

		private ReflectionInheritDecision PreviewUpgrade(ReflectionInheritEntryData source, ReflectionInheritEntryData same, int slotIndex)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((ReflectionInheritController)(this)).Fail((ReflectionInheritError)(7));
				case 8:
					return ((ReflectionInheritController)(this)).Fail((ReflectionInheritError)(ExprUtility.Multiply((-1698596379), (-1555418321))));
				case 2:
					if (!same.Card.UpgradeClientInstanceID.HasValue)
					{
						num = 3;
						break;
					}
					goto IL_012e;
				case 4:
					num = ((source.Card.Level <= same.Card.Level) ? 0 : 9);
					break;
				case 6:
					return ((ReflectionInheritController)(this)).Fail((ReflectionInheritError)(5));
				default:
					num = ((slotIndex != same.SlotIndex) ? 8 : 4);
					break;
				case 1:
					if (same.Card.IsOriginal)
					{
						num = 2;
						break;
					}
					goto IL_012e;
				case 7:
					return ((ReflectionInheritController)(this)).Fail((ReflectionInheritError)(6));
				case 9:
					num = ((((ReflectionInheritController)(this)).RemainingCount > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 6);
					break;
				case 3:
					{
						return ((ReflectionInheritController)(this)).Allow((ReflectionInheritOperation)(3), (same.SlotIndex));
					}
					IL_012e:
					num = 7;
					break;
				}
			}
		}

		private ReflectionInheritDecision PreviewFillOrReplace(ReflectionInheritEntryData target, int slotIndex)
		{
			int num = 7;
			int num4 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				default:
					num = (((ReflectionInheritController)(this)).GetConsumption((ReflectionInheritCardData)(target.Card)).HasValue ? 1 : 3);
					break;
				case 2:
					num = ((target.Card == null) ? 6 : 5);
					break;
				case 3:
					num2 = 0;
					goto IL_00fd;
				case 0:
					return ((ReflectionInheritController)(this)).Fail((ReflectionInheritError)(5));
				case 4:
				{
					int num3 = num4;
					num = ((((ReflectionInheritController)(this)).RemainingCount + num3 > 0) ? 2 : 0);
					break;
				}
				case 6:
					return ((ReflectionInheritController)(this)).Allow((ReflectionInheritOperation)(1), (slotIndex));
				case 1:
					num2 = 1;
					goto IL_00fd;
				case 5:
					{
						return ((ReflectionInheritController)(this)).Allow((ReflectionInheritOperation)(2), (slotIndex));
					}
					IL_00fd:
					num4 = num2;
					num = 4;
					break;
				}
			}
		}

		private ReflectionInheritEntryData FindSameNameSlot(ReflectionInheritBagData bag, int chessID)
		{
			switch (0)
			{
			default:
			{
				List<ReflectionInheritEntryData>.Enumerator enumerator = bag.Slots.GetEnumerator();
				try
				{
					ReflectionInheritEntryData current = default;
					while (true)
					{
						IL_0089:
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (current.Card.ChessID == chessID)
								{
									num = 0;
									continue;
								}
								break;
							case 3:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_002e;
							default:
								current = enumerator.Current;
								if (current.Card != null)
								{
									num = 2;
									continue;
								}
								break;
							case 0:
								return current;
							}
							goto IL_0089;
							continue;
							end_IL_002e:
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

		public ReflectionInheritDecision TryDrop(string entryID, int bagID, int slotIndex)
		{
			int num = 20;
			int num15 = default;
			ReflectionInheritSessionData reflectionInheritSessionData = default;
			ReflectionInheritEntryData reflectionInheritEntryData = default;
			ReflectionInheritEntryData reflectionInheritEntryData2 = default;
			ReflectionInheritDecision reflectionInheritDecision = default;
			ReflectionInheritCardData reflectionInheritCardData2 = default;
			ReflectionInheritCardData reflectionInheritCardData = default;
			object obj4 = default;
			object obj3 = default;
			int num14 = default;
			int num13 = default;
			int num12 = default;
			int num11 = default;
			int num10 = default;
			ReflectionInheritBagData reflectionInheritBagData3 = default;
			int num23 = default;
			ReflectionInheritBagData reflectionInheritBagData2 = default;
			object obj = default;
			object obj2 = default;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			int num5 = default;
			int num6 = default;
			int num7 = default;
			while (true)
			{
				int num24;
				int num16;
				object obj5;
				object obj6;
				int num17;
				int num18;
				int num19;
				int num20;
				int num21;
				int num22;
				switch (num)
				{
				case 19:
					num = ((num15 != 0) ? 12 : 8);
					break;
				case 0:
					num = ((!((ReflectionInheritController)(this)).Commit((ReflectionInheritSessionData)(reflectionInheritSessionData))) ? 13 : 2);
					break;
				case 6:
				{
					ReflectionInheritCardData card4 = reflectionInheritEntryData.Card;
					reflectionInheritEntryData.Card = reflectionInheritEntryData2.Card;
					reflectionInheritEntryData2.Card = card4;
					goto IL_033b;
				}
				case 10:
					num24 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_04b3;
				case 16:
					num = ((reflectionInheritDecision.Operation == ReflectionInheritOperation.None) ? 1 : 3);
					break;
				case 21:
					num16 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0489;
				case 1:
					Log.Info((string)(ZString.Format((string)("[CultivationInherit][Operation] 拖放无需修改 EntryID={0} BagID={1} SlotIndex={2}"), (string)(entryID), (bagID), (reflectionInheritDecision.TargetSlotIndex))));
					return reflectionInheritDecision;
				case 13:
					Log.Error((string)(ZString.Format((string)("[CultivationInherit][Operation] 拖放草案提交失败 EntryID={0} BagID={1} SlotIndex={2} Operation={3}"), (string)(entryID), (bagID), (reflectionInheritDecision.TargetSlotIndex), (ReflectionInheritOperation)((int)reflectionInheritDecision.Operation))));
					return ((ReflectionInheritController)(this)).Fail((ReflectionInheritError)(13));
				case 8:
				{
					ReflectionInheritCardData card3 = reflectionInheritEntryData.Card;
					if (card3 == null)
					{
						reflectionInheritCardData2 = card3;
						num = 10;
					}
					else
					{
						reflectionInheritCardData2 = card3;
						num = 18;
					}
					break;
				}
				case 22:
				{
					ReflectionInheritCardData card2 = reflectionInheritEntryData.Card;
					if (card2 == null)
					{
						reflectionInheritCardData = card2;
						num = 21;
					}
					else
					{
						reflectionInheritCardData = card2;
						num = 4;
					}
					break;
				}
				case 18:
					num24 = (reflectionInheritCardData2.ReplacedOriginal ? 1 : 0);
					goto IL_04b3;
				case 15:
					obj5 = obj4;
					obj6 = obj3;
					num17 = num14;
					num18 = num13;
					num19 = num12;
					num20 = num11;
					num21 = num10;
					num22 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_04f9;
				case 12:
					num24 = 1;
					goto IL_04b3;
				case 17:
				{
					ReflectionInheritCardData card = reflectionInheritEntryData.Card;
					card.Level = ExprUtility.Add((card.Level), (1));
					reflectionInheritEntryData.Card.UpgradeClientInstanceID = reflectionInheritEntryData2.Card.ClientInstanceID;
					goto IL_033b;
				}
				case 3:
				{
					reflectionInheritSessionData = ((ReflectionInheritSessionData)(_state)).Clone();
					reflectionInheritEntryData2 = ((ReflectionInheritController)(this)).FindEntry((ReflectionInheritSessionData)(reflectionInheritSessionData), (string)(entryID));
					reflectionInheritBagData3 = ((ReflectionInheritController)(this)).FindBag((ReflectionInheritSessionData)(reflectionInheritSessionData), (bagID));
					reflectionInheritEntryData = reflectionInheritBagData3.Slots[reflectionInheritDecision.TargetSlotIndex];
					ReflectionInheritOperation operation2 = reflectionInheritDecision.Operation;
					num = ExprUtility.Subtract(((int)operation2), (3)) switch
					{
						1 => 9, 
						2 => 6, 
						0 => 17, 
						_ => 22, 
					};
					break;
				}
				case 9:
					reflectionInheritBagData3.Discard.Remove(reflectionInheritEntryData2);
					((ReflectionInheritController)(this)).DisplaceOriginalCard((ReflectionInheritBagData)(reflectionInheritBagData3), (ReflectionInheritCardData)(reflectionInheritEntryData.Card));
					reflectionInheritEntryData.Card = ((ReflectionInheritCardData)(reflectionInheritEntryData2.Card)).Clone();
					goto IL_033b;
				case 7:
				{
					bool replacedOriginal = (byte)num23 != 0;
					((ReflectionInheritController)(this)).DisplaceOriginalCard((ReflectionInheritBagData)(reflectionInheritBagData3), (ReflectionInheritCardData)(reflectionInheritEntryData.Card));
					reflectionInheritEntryData.Card = ((ReflectionInheritCardData)(reflectionInheritEntryData2.Card)).Clone();
					reflectionInheritEntryData.Card.Level = 1;
					reflectionInheritEntryData.Card.ReplacedOriginal = replacedOriginal;
					goto IL_033b;
				}
				default:
					reflectionInheritDecision = ((ReflectionInheritController)(this)).PreviewDrop((string)(entryID), (bagID), (slotIndex));
					num = (((ReflectionInheritDecision)(reflectionInheritDecision)).Success ? 16 : 5);
					break;
				case 5:
					Log.Info((string)(ZString.Format((string)("[CultivationInherit][Operation] 拖放校验失败 EntryID={0} BagID={1} SlotIndex={2} Error={3} UsedCount={4} UsedScore={5}"), (string)(entryID), (bagID), (slotIndex), (ReflectionInheritError)((int)reflectionInheritDecision.Error), (((ReflectionInheritController)(this)).UsedCount), (((ReflectionInheritController)(this)).UsedScore))));
					return reflectionInheritDecision;
				case 4:
					num16 = (reflectionInheritCardData.IsOriginal ? 1 : 0);
					goto IL_0489;
				case 14:
					obj5 = obj4;
					obj6 = obj3;
					num17 = num14;
					num18 = num13;
					num19 = num12;
					num20 = num11;
					num21 = num10;
					num22 = reflectionInheritBagData2.Discard.Count;
					goto IL_04f9;
				case 2:
				{
					int targetSlotIndex = reflectionInheritDecision.TargetSlotIndex;
					ReflectionInheritOperation operation = reflectionInheritDecision.Operation;
					int num8 = ((ReflectionInheritController)(this)).UsedCount;
					int num9 = ((ReflectionInheritController)(this)).UsedScore;
					ReflectionInheritBagData reflectionInheritBagData = ((ReflectionInheritController)(this)).FindBag((ReflectionInheritSessionData)(_state), (bagID));
					if (reflectionInheritBagData == null)
					{
						reflectionInheritBagData2 = reflectionInheritBagData;
						num10 = num9;
						num11 = num8;
						num12 = (int)operation;
						num13 = targetSlotIndex;
						num14 = bagID;
						obj3 = entryID;
						obj4 = "[CultivationInherit][Operation] 拖放成功 EntryID={0} BagID={1} SlotIndex={2} Operation={3} UsedCount={4} UsedScore={5} DiscardCount={6}";
						num = 15;
					}
					else
					{
						reflectionInheritBagData2 = reflectionInheritBagData;
						num10 = num9;
						num11 = num8;
						num12 = (int)operation;
						num13 = targetSlotIndex;
						num14 = bagID;
						obj3 = entryID;
						obj4 = "[CultivationInherit][Operation] 拖放成功 EntryID={0} BagID={1} SlotIndex={2} Operation={3} UsedCount={4} UsedScore={5} DiscardCount={6}";
						num = 14;
					}
					break;
				}
				case 11:
					{
						Log.Info((string)(ZString.Format((string)(obj), (string)(obj2), (num2), (num3), (ReflectionInheritOperation)(num4), (num5), (num6), (num7))));
						return reflectionInheritDecision;
					}
					IL_0489:
					num15 = num16;
					num = 19;
					break;
					IL_04f9:
					num7 = num22;
					num6 = num21;
					num5 = num20;
					num4 = num19;
					num3 = num18;
					num2 = num17;
					obj2 = obj6;
					obj = obj5;
					num = 11;
					break;
					IL_04b3:
					num23 = num24;
					num = 7;
					break;
					IL_033b:
					num = 0;
					break;
				}
			}
		}

		public ReflectionInheritDecision ReturnToCandidates(string entryID)
		{
			int num = 9;
			ReflectionInheritEntryData reflectionInheritEntryData2 = default;
			ReflectionInheritOperation reflectionInheritOperation = default;
			ReflectionInheritEntryData reflectionInheritEntryData = default;
			ReflectionInheritSessionData reflectionInheritSessionData = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					if (reflectionInheritEntryData2.Card.IsOriginal)
					{
						num = 7;
						break;
					}
					goto IL_022c;
				case 6:
					Log.Error((string)(ZString.Format((string)("[CultivationInherit][Operation] 撤回草案提交失败 EntryID={0} Operation={1}"), (string)(entryID), (ReflectionInheritOperation)((int)reflectionInheritOperation))));
					return ((ReflectionInheritController)(this)).Fail((ReflectionInheritError)(13));
				case 1:
					reflectionInheritEntryData.Card = null;
					goto IL_026e;
				case 4:
					Log.Info((string)(ZString.Format((string)("[CultivationInherit][Operation] 撤回失败 EntryID={0} Error={1}"), (string)(entryID), (ReflectionInheritError)(ExprUtility.Xor((-2097817526), (-2097817525))))));
					return ((ReflectionInheritController)(this)).Fail((ReflectionInheritError)(1));
				case 7:
					if (!reflectionInheritEntryData2.Card.UpgradeClientInstanceID.HasValue)
					{
						num = 11;
						break;
					}
					goto IL_022c;
				case 3:
					num = ((reflectionInheritEntryData2.Area == ReflectionInheritArea.Candidate) ? 0 : 13);
					break;
				case 11:
					Log.Info((string)(ZString.Format((string)("[CultivationInherit][Operation] 撤回失败 EntryID={0} ChessID={1} Error={2}"), (string)(entryID), (reflectionInheritEntryData2.Card.ChessID), (ReflectionInheritError)(8))));
					return ((ReflectionInheritController)(this)).Fail((ReflectionInheritError)(8));
				case 12:
					reflectionInheritSessionData = ((ReflectionInheritSessionData)(_state)).Clone();
					reflectionInheritEntryData = ((ReflectionInheritController)(this)).FindEntry((ReflectionInheritSessionData)(reflectionInheritSessionData), (string)(entryID));
					reflectionInheritOperation = (ReflectionInheritOperation)6;
					num = ((!reflectionInheritEntryData.Card.IsOriginal) ? 1 : 8);
					break;
				case 0:
					return ((ReflectionInheritController)(this)).Fail((ReflectionInheritError)(12));
				case 8:
					reflectionInheritEntryData.Card.Level = reflectionInheritEntryData.Card.OriginalLevel;
					reflectionInheritEntryData.Card.UpgradeClientInstanceID = null;
					reflectionInheritOperation = (ReflectionInheritOperation)7;
					goto IL_026e;
				case 5:
					num = ((reflectionInheritEntryData2.Area != (ReflectionInheritArea)2) ? 3 : 15);
					break;
				case 2:
					num = ((obj != null) ? 5 : 4);
					break;
				case 15:
					Log.Info((string)(ZString.Format((string)("[CultivationInherit][Operation] 撤回失败 EntryID={0} Area={1} Error={2}"), (string)(entryID), (ReflectionInheritArea)((int)reflectionInheritEntryData2.Area), (ReflectionInheritError)(9))));
					return ((ReflectionInheritController)(this)).Fail((ReflectionInheritError)(9));
				default:
					reflectionInheritEntryData2 = ((ReflectionInheritController)(this)).FindEntry((ReflectionInheritSessionData)(_state), (string)(entryID));
					obj = reflectionInheritEntryData2?.Card;
					num = 2;
					break;
				case 10:
					num = (((ReflectionInheritController)(this)).Commit((ReflectionInheritSessionData)(reflectionInheritSessionData)) ? 14 : 6);
					break;
				case 14:
					{
						Log.Info((string)(ZString.Format((string)("[CultivationInherit][Operation] 撤回成功 EntryID={0} Operation={1} UsedCount={2} UsedScore={3}"), (string)(entryID), (ReflectionInheritOperation)((int)reflectionInheritOperation), (((ReflectionInheritController)(this)).UsedCount), (((ReflectionInheritController)(this)).UsedScore))));
						return ((ReflectionInheritController)(this)).Allow((ReflectionInheritOperation)((int)reflectionInheritOperation), (-1));
					}
					IL_026e:
					num = 10;
					break;
					IL_022c:
					num = 12;
					break;
				}
			}
		}

		private void DisplaceOriginalCard(ReflectionInheritBagData bag, ReflectionInheritCardData card)
		{
			if (card == null)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!card.IsOriginal)
					{
						return;
					}
					break;
				case 1:
				{
					ReflectionInheritCardData reflectionInheritCardData = ((ReflectionInheritCardData)(card)).Clone();
					reflectionInheritCardData.Level = reflectionInheritCardData.OriginalLevel;
					reflectionInheritCardData.UpgradeClientInstanceID = null;
					bag.Discard.Add(new ReflectionInheritEntryData
					{
						EntryID = ZString.Format((string)("discard:{0}:{1}"), (reflectionInheritCardData.OriginBagID), (reflectionInheritCardData.OriginSlotIndex)),
						Area = (ReflectionInheritArea)2,
						BagID = bag.BagID,
						Card = reflectionInheritCardData
					});
					return;
				}
				}
				num = 1;
			}
		}

		public bool RefreshUnlockedBag(ReflectionInheritBagData bag)
		{
			int num = 10;
			int num11 = default;
			<>c__DisplayClass93_0 obj = default;
			object obj4 = default;
			int num7 = default;
			int num9 = default;
			int num2 = default;
			object obj2 = default;
			int num3 = default;
			int num4 = default;
			int num5 = default;
			ReflectionInheritSessionData reflectionInheritSessionData = default;
			while (true)
			{
				object obj3;
				int num6;
				int num8;
				int num10;
				switch (num)
				{
				case 13:
					_initial.Bags[num11] = ((ReflectionInheritBagData)(obj.bag)).Clone();
					goto IL_0095;
				case 5:
					obj3 = obj4;
					num6 = num7;
					num8 = num9;
					num10 = 0;
					goto IL_033e;
				case 8:
					Log.Error((string)(ZString.Format((string)("[CultivationInherit][Unlock] 解锁背包数据校验失败 BagID={0}"), (obj.bag.BagID))));
					return (byte)(0) != 0;
				case 2:
					if (num11 >= _initial.Bags.Count)
					{
						goto IL_0095;
					}
					num = 3;
					break;
				case 7:
					num11 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02f6;
				case 0:
					obj3 = obj4;
					num6 = num7;
					num8 = num9;
					num10 = (_state.Bags[num2].Unlocked ? 1 : 0);
					goto IL_033e;
				case 4:
					Log.Info((string)(ZString.Format((string)(obj2), (num3), (num4), (((byte)num5)) != 0)));
					return (byte)(0) != 0;
				case 12:
					if (_state.Bags[num2].Unlocked)
					{
						goto IL_02ea;
					}
					num = 1;
					break;
				case 11:
					Log.Error((string)("[CultivationInherit][Unlock] 刷新背包失败，背包数据为空"));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					obj = new <>c__DisplayClass93_0();
					obj.bag = bag;
					num = ((obj.bag == null) ? 11 : 15);
					break;
				case 6:
					num11 = ExprUtility.Add((num11), (1));
					goto IL_02f6;
				case 3:
					num = ((_initial.Bags[num11].BagID != obj.bag.BagID) ? 6 : 13);
					break;
				case 14:
				{
					int bagID = obj.bag.BagID;
					int num12 = num2;
					if (num2 >= 0)
					{
						num9 = num12;
						num7 = bagID;
						obj4 = "[CultivationInherit][Unlock] 忽略背包刷新 BagID={0} Index={1} AlreadyUnlocked={2}";
						num = 0;
					}
					else
					{
						num9 = num12;
						num7 = bagID;
						obj4 = "[CultivationInherit][Unlock] 忽略背包刷新 BagID={0} Index={1} AlreadyUnlocked={2}";
						num = 5;
					}
					break;
				}
				case 15:
					num2 = _state.Bags.FindIndex(obj.<RefreshUnlockedBag>b__0);
					if (num2 >= 0)
					{
						num = 12;
						break;
					}
					goto IL_02ea;
				case 1:
					reflectionInheritSessionData = ((ReflectionInheritSessionData)(_state)).Clone();
					reflectionInheritSessionData.Bags[num2] = ((ReflectionInheritBagData)(obj.bag)).Clone();
					((ReflectionInheritController)(this)).SortSessionBags((List<ReflectionInheritBagData>)(reflectionInheritSessionData.Bags));
					num = ((!((ReflectionInheritController)(this)).ValidateSession((ReflectionInheritSessionData)(reflectionInheritSessionData))) ? 8 : 7);
					break;
				case 9:
					{
						((ReflectionInheritController)(this)).SortSessionBags((List<ReflectionInheritBagData>)(_initial.Bags));
						_state = reflectionInheritSessionData;
						Log.Info((string)(ZString.Format((string)("[CultivationInherit][Unlock] 解锁背包合并成功 BagID={0} SlotCount={1}"), (obj.bag.BagID), (obj.bag.Slots.Count))));
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_02f6:
					num = 2;
					break;
					IL_0095:
					num = 9;
					break;
					IL_033e:
					num5 = num10;
					num4 = num8;
					num3 = num6;
					obj2 = obj3;
					num = 4;
					break;
					IL_02ea:
					num = 14;
					break;
				}
			}
		}

		public List<CultivateInheritResultData> BuildResults()
		{
			switch (0)
			{
			default:
			{
				List<CultivateInheritResultData> list = new List<CultivateInheritResultData>();
				List<ReflectionInheritBagData>.Enumerator enumerator = _state.Bags.GetEnumerator();
				try
				{
					ReflectionInheritBagData current = default;
					List<CultivationInheritChessResultData> list2 = default;
					ReflectionInheritBagData reflectionInheritBagData = default;
					int num6 = default;
					ReflectionInheritCardData reflectionInheritCardData4 = default;
					int num14 = default;
					ReflectionInheritCardData reflectionInheritCardData6 = default;
					int num12 = default;
					int num8 = default;
					ReflectionInheritCardData reflectionInheritCardData3 = default;
					bool flag = default;
					int num19 = default;
					int num18 = default;
					int num16 = default;
					int num17 = default;
					int num11 = default;
					ReflectionInheritCardData reflectionInheritCardData5 = default;
					List<CultivationInheritChessResultData> list4 = default;
					CultivationInheritChessResultData cultivationInheritChessResultData2 = default;
					CultivationInheritChessResultData cultivationInheritChessResultData4 = default;
					ReflectionInheritCardData reflectionInheritCardData2 = default;
					List<CultivationInheritChessResultData> list7 = default;
					CultivationInheritChessResultData cultivationInheritChessResultData10 = default;
					CultivationInheritChessResultData cultivationInheritChessResultData9 = default;
					int chessID = default;
					ReflectionInheritEntryData current2 = default;
					ReflectionInheritCardData reflectionInheritCardData = default;
					CultivationInheritChessResultData cultivationInheritChessResultData8 = default;
					CultivationInheritChessResultData cultivationInheritChessResultData6 = default;
					List<CultivationInheritChessResultData> list6 = default;
					int level = default;
					CultivationInheritChessResultData cultivationInheritChessResultData13 = default;
					CultivationInheritChessResultData cultivationInheritChessResultData14 = default;
					List<CultivationInheritChessResultData> list10 = default;
					while (true)
					{
						IL_057d:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								list.Add(new CultivateInheritResultData
								{
									BagID = current.BagID,
									ChessResults = list2
								});
								break;
							case 0:
								{
									if (!enumerator.MoveNext())
									{
										goto end_IL_0542;
									}
									num = 5;
									while (true)
									{
										int num13;
										int num15;
										int num7;
										int num9;
										int num4;
										int num5;
										switch (num)
										{
										case 3:
											reflectionInheritBagData = ((ReflectionInheritController)(this)).FindBag((ReflectionInheritSessionData)(_initial), (current.BagID));
											if (reflectionInheritBagData != null)
											{
												num = 18;
												continue;
											}
											break;
										case 9:
										{
											ReflectionInheritCardData card5 = current.Slots[num6].Card;
											if (card5 == null)
											{
												reflectionInheritCardData4 = card5;
												num = 10;
											}
											else
											{
												reflectionInheritCardData4 = card5;
												num = 17;
											}
											continue;
										}
										case 6:
											num13 = num14;
											num15 = reflectionInheritCardData6.Level;
											goto IL_0374;
										case 8:
										{
											int num20 = num12;
											ReflectionInheritCardData card4 = reflectionInheritBagData.Slots[num6].Card;
											if (card4 == null)
											{
												reflectionInheritCardData6 = card4;
												num14 = num20;
												num = 4;
											}
											else
											{
												reflectionInheritCardData6 = card4;
												num14 = num20;
												num = 6;
											}
											continue;
										}
										case 20:
											num7 = num8;
											num9 = ExprUtility.Multiply((-1691519837), (0));
											goto IL_031a;
										case 15:
											num4 = 0;
											goto IL_0346;
										case 10:
											num5 = 0;
											goto IL_02ec;
										case 14:
										{
											ReflectionInheritCardData card6 = current.Slots[num6].Card;
											if (card6 == null)
											{
												reflectionInheritCardData3 = card6;
												num = 15;
											}
											else
											{
												reflectionInheritCardData3 = card6;
												num = 7;
											}
											continue;
										}
										default:
											current = enumerator.Current;
											if (current.Unlocked)
											{
												num = 3;
												continue;
											}
											break;
										case 18:
											flag = (byte)(0) != 0;
											num6 = 0;
											goto IL_0181;
										case 2:
											if (num19 == num18)
											{
												num = 14;
												continue;
											}
											goto IL_0159;
										case 12:
											flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
											goto IL_0165;
										case 16:
											num6 = ExprUtility.Add((num6), (1));
											goto IL_0181;
										case 11:
											if (num16 != num17)
											{
												goto IL_0159;
											}
											num = 16;
											continue;
										case 4:
											num13 = num14;
											num15 = ExprUtility.Multiply((-1691519837), (0));
											goto IL_0374;
										case 19:
										{
											int num10 = num11;
											ReflectionInheritCardData card3 = reflectionInheritBagData.Slots[num6].Card;
											if (card3 == null)
											{
												reflectionInheritCardData5 = card3;
												num8 = num10;
												num = 20;
											}
											else
											{
												reflectionInheritCardData5 = card3;
												num8 = num10;
												num = 13;
											}
											continue;
										}
										case 13:
											num7 = num8;
											num9 = reflectionInheritCardData5.ChessID;
											goto IL_031a;
										case 0:
											if (num6 < current.Slots.Count)
											{
												num = 9;
												continue;
											}
											goto IL_0165;
										case 17:
											num5 = reflectionInheritCardData4.ChessID;
											goto IL_02ec;
										case 7:
											num4 = reflectionInheritCardData3.Level;
											goto IL_0346;
										case 1:
											{
												list2 = new List<CultivationInheritChessResultData>();
												List<ReflectionInheritEntryData>.Enumerator enumerator2 = current.Slots.GetEnumerator();
												try
												{
													while (true)
													{
														IL_0469:
														num = 1;
														while (true)
														{
															List<CultivationInheritChessResultData> list3;
															CultivationInheritChessResultData cultivationInheritChessResultData;
															CultivationInheritChessResultData cultivationInheritChessResultData3;
															int num2;
															List<CultivationInheritChessResultData> list5;
															CultivationInheritChessResultData cultivationInheritChessResultData5;
															CultivationInheritChessResultData cultivationInheritChessResultData7;
															int num3;
															switch (num)
															{
															case 6:
																goto IL_03cf;
															case 3:
																list3 = list4;
																cultivationInheritChessResultData = cultivationInheritChessResultData2;
																cultivationInheritChessResultData3 = cultivationInheritChessResultData4;
																num2 = reflectionInheritCardData2.Level;
																break;
															case 0:
															{
																List<CultivationInheritChessResultData> list9 = list7;
																CultivationInheritChessResultData cultivationInheritChessResultData12 = cultivationInheritChessResultData10;
																cultivationInheritChessResultData9.ChessID = chessID;
																ReflectionInheritCardData card2 = current2.Card;
																if (card2 == null)
																{
																	reflectionInheritCardData2 = card2;
																	cultivationInheritChessResultData4 = cultivationInheritChessResultData12;
																	cultivationInheritChessResultData2 = cultivationInheritChessResultData12;
																	list4 = list9;
																	num = 7;
																}
																else
																{
																	reflectionInheritCardData2 = card2;
																	cultivationInheritChessResultData4 = cultivationInheritChessResultData12;
																	cultivationInheritChessResultData2 = cultivationInheritChessResultData12;
																	list4 = list9;
																	num = 3;
																}
																continue;
															}
															case 7:
																list3 = list4;
																cultivationInheritChessResultData = cultivationInheritChessResultData2;
																cultivationInheritChessResultData3 = cultivationInheritChessResultData4;
																num2 = 0;
																break;
															default:
															{
																current2 = enumerator2.Current;
																List<CultivationInheritChessResultData> list8 = list2;
																CultivationInheritChessResultData cultivationInheritChessResultData11 = new CultivationInheritChessResultData();
																ReflectionInheritCardData card = current2.Card;
																if (card == null)
																{
																	reflectionInheritCardData = card;
																	cultivationInheritChessResultData8 = cultivationInheritChessResultData11;
																	cultivationInheritChessResultData6 = cultivationInheritChessResultData11;
																	list6 = list8;
																	num = 4;
																}
																else
																{
																	reflectionInheritCardData = card;
																	cultivationInheritChessResultData8 = cultivationInheritChessResultData11;
																	cultivationInheritChessResultData6 = cultivationInheritChessResultData11;
																	list6 = list8;
																	num = 5;
																}
																continue;
															}
															case 5:
																list5 = list6;
																cultivationInheritChessResultData5 = cultivationInheritChessResultData6;
																cultivationInheritChessResultData7 = cultivationInheritChessResultData8;
																num3 = reflectionInheritCardData.ItemID;
																goto IL_04be;
															case 4:
																list5 = list6;
																cultivationInheritChessResultData5 = cultivationInheritChessResultData6;
																cultivationInheritChessResultData7 = cultivationInheritChessResultData8;
																num3 = 0;
																goto IL_04be;
															case 1:
																{
																	if (enumerator2.MoveNext())
																	{
																		num = 2;
																		continue;
																	}
																	goto end_IL_03a1;
																}
																IL_04be:
																chessID = num3;
																cultivationInheritChessResultData9 = cultivationInheritChessResultData7;
																cultivationInheritChessResultData10 = cultivationInheritChessResultData5;
																list7 = list5;
																num = 0;
																continue;
															}
															level = num2;
															cultivationInheritChessResultData13 = cultivationInheritChessResultData3;
															cultivationInheritChessResultData14 = cultivationInheritChessResultData;
															list10 = list3;
															num = 6;
															continue;
															IL_03cf:
															List<CultivationInheritChessResultData> list11 = list10;
															CultivationInheritChessResultData item = cultivationInheritChessResultData14;
															cultivationInheritChessResultData13.Level = level;
															list11.Add(item);
															goto IL_0469;
															continue;
															end_IL_03a1:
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
												goto end_IL_0040;
											}
											IL_0346:
											num12 = num4;
											num = 8;
											continue;
											IL_031a:
											num18 = num9;
											num19 = num7;
											num = 2;
											continue;
											IL_0165:
											if (flag)
											{
												num = 1;
												continue;
											}
											break;
											IL_0159:
											num = 12;
											continue;
											IL_0181:
											num = 0;
											continue;
											IL_0374:
											num17 = num15;
											num16 = num13;
											num = 11;
											continue;
											IL_02ec:
											num11 = num5;
											num = 19;
											continue;
										}
										goto end_IL_0544;
										continue;
										end_IL_0040:
										break;
									}
									goto IL_0574;
								}
								end_IL_0544:
								break;
							}
							goto IL_057d;
							IL_0574:
							num = 1;
							continue;
							end_IL_0542:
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
				default:
					Log.Info((string)(ZString.Format((string)("[CultivationInherit][BuildResults] 构建提交结果 ResultBagCount={0} UsedCount={1} UsedScore={2} HasDiscard={3}"), (list.Count), (((ReflectionInheritController)(this)).UsedCount), (((ReflectionInheritController)(this)).UsedScore), ((((ReflectionInheritController)(this)).HasDiscard ? ((byte)1) : ((byte)0))) != 0)));
					return list;
				}
			}
			}
		}

		private bool Commit(ReflectionInheritSessionData draft)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!((ReflectionInheritController)(this)).ValidateSession((ReflectionInheritSessionData)(draft))) ? 2 : 1);
					break;
				case 2:
					Log.Error((string)("[CultivationInherit][Operation] 草案校验失败，保留操作前方案"));
					return (byte)(0) != 0;
				case 1:
					_state = draft;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		private bool ValidateSession(ReflectionInheritSessionData state)
		{
			int num;
			if (state != null)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_00be;
			IL_00be:
			num = 4;
			goto IL_000c;
			IL_000c:
			int num44 = default;
			object obj59 = default;
			object obj64 = default;
			int num48 = default;
			int num47 = default;
			object obj65 = default;
			int num49 = default;
			int num50 = default;
			object obj66 = default;
			object obj62 = default;
			int num46 = default;
			object obj63 = default;
			object obj13 = default;
			object obj15 = default;
			long? num12 = default;
			object obj23 = default;
			object obj22 = default;
			long? num15 = default;
			ReflectionInheritEntryData current = default;
			object obj19 = default;
			object obj21 = default;
			object obj33 = default;
			object obj3 = default;
			object obj9 = default;
			object obj11 = default;
			long? num8 = default;
			int? num9 = default;
			int? num10 = default;
			long? num5 = default;
			object obj7 = default;
			object obj5 = default;
			ReflectionInheritCardData reflectionInheritCardData2 = default;
			object obj25 = default;
			object obj24 = default;
			object obj17 = default;
			object obj16 = default;
			long? num13 = default;
			ReflectionInheritCardData reflectionInheritCardData = default;
			object obj27 = default;
			object obj29 = default;
			object obj = default;
			object obj2 = default;
			long? num2 = default;
			int num3 = default;
			ReflectionInheritBagData current2 = default;
			object obj56 = default;
			int num41 = default;
			int num42 = default;
			object obj57 = default;
			object obj40 = default;
			object obj55 = default;
			int num40 = default;
			int num31 = default;
			object obj48 = default;
			object obj49 = default;
			int num33 = default;
			int? num32 = default;
			int num35 = default;
			object obj51 = default;
			object obj42 = default;
			int num21 = default;
			int num23 = default;
			List<ReflectionInheritEntryData> list = default;
			int num25 = default;
			object obj45 = default;
			object obj47 = default;
			int num28 = default;
			int num30 = default;
			while (true)
			{
				object obj58;
				int num43;
				object obj60;
				object obj67;
				int num51;
				int num52;
				object obj68;
				switch (num)
				{
				case 8:
					if (state.Bags == null)
					{
						break;
					}
					num = 2;
					continue;
				case 4:
				{
					bool flag2 = state == null;
					if (state == null)
					{
						num44 = (flag2 ? 1 : 0);
						obj59 = "[CultivationInherit][Validate] 会话或核心列表为空 StateNull={0} SourcesNull={1} BagsNull={2}";
						num = 6;
					}
					else
					{
						num44 = (flag2 ? 1 : 0);
						obj59 = "[CultivationInherit][Validate] 会话或核心列表为空 StateNull={0} SourcesNull={1} BagsNull={2}";
						num = 7;
					}
					continue;
				}
				case 6:
					obj58 = obj59;
					num43 = num44;
					obj60 = null;
					goto IL_012c;
				case 0:
					obj67 = obj64;
					num51 = num48;
					num52 = num47;
					obj68 = state.Bags;
					goto IL_0162;
				case 7:
					obj58 = obj59;
					num43 = num44;
					obj60 = state.Sources;
					goto IL_012c;
				default:
					if (state.Sources != null)
					{
						num = 8;
						continue;
					}
					break;
				case 5:
					obj67 = obj64;
					num51 = num48;
					num52 = num47;
					obj68 = null;
					goto IL_0162;
				case 9:
					Log.Error((string)(ZString.Format((string)(obj65), (((byte)num49)) != 0, (((byte)num50)) != 0, (((obj66 == null) ? ((byte)1) : ((byte)0))) != 0)));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
				{
					object obj61 = obj62;
					int num45 = num46;
					bool flag = obj63 == null;
					if (state == null)
					{
						num47 = (flag ? 1 : 0);
						num48 = num45;
						obj64 = obj61;
						num = 5;
					}
					else
					{
						num47 = (flag ? 1 : 0);
						num48 = num45;
						obj64 = obj61;
						num = 0;
					}
					continue;
				}
				case 2:
					{
						Dictionary<long, ReflectionInheritCardData> dictionary = new Dictionary<long, ReflectionInheritCardData>();
						HashSet<string> hashSet = new HashSet<string>();
						List<ReflectionInheritEntryData>.Enumerator enumerator = state.Sources.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0443:
								num = 17;
								while (true)
								{
									object obj35;
									object obj36;
									long? num17;
									int? num18;
									object obj18;
									object obj20;
									long? num14;
									object obj4;
									object obj6;
									long? num4;
									int num6;
									object obj32;
									object obj34;
									switch (num)
									{
									case 0:
										obj35 = obj13;
										obj36 = obj15;
										num17 = num12;
										num18 = null;
										goto IL_05dc;
									case 17:
										if (!enumerator.MoveNext())
										{
											goto end_IL_019b;
										}
										num = 11;
										continue;
									case 9:
										goto IL_0241;
									case 23:
									{
										object obj30 = obj23;
										object obj31 = obj22;
										long? num16 = num15;
										if (current == null)
										{
											num12 = num16;
											obj15 = obj31;
											obj13 = obj30;
											num = 0;
										}
										else
										{
											num12 = num16;
											obj15 = obj31;
											obj13 = obj30;
											num = 20;
										}
										continue;
									}
									case 15:
										obj18 = obj19;
										obj20 = obj21;
										num14 = null;
										goto IL_057e;
									case 24:
										if (current == null)
										{
											obj33 = "[CultivationInherit][Validate] 候选数据缺失或EntryID重复 EntryID={0} InstanceID={1} ChessID={2}";
											num = 4;
										}
										else
										{
											obj33 = "[CultivationInherit][Validate] 候选数据缺失或EntryID重复 EntryID={0} InstanceID={1} ChessID={2}";
											num = 7;
										}
										continue;
									case 18:
										if (!string.IsNullOrEmpty(current.EntryID))
										{
											num = 14;
											continue;
										}
										goto IL_032f;
									case 1:
										if (obj3 != null)
										{
											num = 13;
											continue;
										}
										goto IL_032f;
									case 5:
									{
										object obj8 = obj9;
										object obj10 = obj11;
										long? num7 = num8;
										num9 = num10;
										if (!num9.HasValue)
										{
											num5 = num7;
											obj7 = obj10;
											obj5 = obj8;
											num = 19;
										}
										else
										{
											num5 = num7;
											obj7 = obj10;
											obj5 = obj8;
											num = 22;
										}
										continue;
									}
									case 19:
										obj4 = obj5;
										obj6 = obj7;
										num4 = num5;
										num6 = -1;
										break;
									case 21:
									{
										object obj37 = obj19;
										object obj38 = obj21;
										ReflectionInheritCardData card2 = current.Card;
										if (card2 == null)
										{
											reflectionInheritCardData2 = card2;
											obj25 = obj38;
											obj24 = obj37;
											num = 12;
										}
										else
										{
											reflectionInheritCardData2 = card2;
											obj25 = obj38;
											obj24 = obj37;
											num = 10;
										}
										continue;
									}
									case 16:
										obj35 = obj17;
										obj36 = obj16;
										num17 = num13;
										num18 = null;
										goto IL_05dc;
									case 7:
										obj32 = obj33;
										obj34 = current.EntryID;
										goto IL_052a;
									case 3:
										num = (dictionary.ContainsKey(current.Card.ClientInstanceID) ? 2 : 9);
										continue;
									case 13:
										if (current.Card.ClientInstanceID > 0)
										{
											num = 18;
											continue;
										}
										goto IL_032f;
									case 2:
										Log.Error((string)(ZString.Format((string)("[CultivationInherit][Validate] 候选InstanceID重复 InstanceID={0} EntryID={1}"), (current.Card.ClientInstanceID), (string)(current.EntryID))));
										return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									case 14:
										if (((HashSet<string>)(hashSet)).Add((string)(current.EntryID)))
										{
											num = 3;
											continue;
										}
										goto IL_032f;
									case 8:
										obj35 = obj17;
										obj36 = obj16;
										num17 = num13;
										num18 = reflectionInheritCardData.ChessID;
										goto IL_05dc;
									case 4:
										obj32 = obj33;
										obj34 = null;
										goto IL_052a;
									case 22:
										obj4 = obj5;
										obj6 = obj7;
										num4 = num5;
										num6 = num9.GetValueOrDefault();
										break;
									case 25:
									{
										object obj26 = obj27;
										object obj28 = obj29;
										if (current == null)
										{
											obj21 = obj28;
											obj19 = obj26;
											num = 15;
										}
										else
										{
											obj21 = obj28;
											obj19 = obj26;
											num = 21;
										}
										continue;
									}
									case 12:
										obj18 = obj24;
										obj20 = obj25;
										num14 = null;
										goto IL_057e;
									case 10:
										obj18 = obj24;
										obj20 = obj25;
										num14 = reflectionInheritCardData2.ClientInstanceID;
										goto IL_057e;
									case 20:
									{
										object obj12 = obj13;
										object obj14 = obj15;
										long? num11 = num12;
										ReflectionInheritCardData card = current.Card;
										if (card == null)
										{
											reflectionInheritCardData = card;
											num13 = num11;
											obj16 = obj14;
											obj17 = obj12;
											num = 16;
										}
										else
										{
											reflectionInheritCardData = card;
											num13 = num11;
											obj16 = obj14;
											obj17 = obj12;
											num = 8;
										}
										continue;
									}
									default:
										current = enumerator.Current;
										obj3 = current?.Card;
										num = 1;
										continue;
									case 6:
										{
											Log.Error((string)(ZString.Format((string)(obj), (string)(obj2), (num2), (num3))));
											return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
										}
										IL_057e:
										num15 = num14;
										obj22 = obj20;
										obj23 = obj18;
										num = 23;
										continue;
										IL_05dc:
										num10 = num18;
										num8 = num17;
										obj11 = obj36;
										obj9 = obj35;
										num = 5;
										continue;
										IL_032f:
										num = 24;
										continue;
										IL_052a:
										obj29 = obj34;
										obj27 = obj32;
										num = 25;
										continue;
									}
									num3 = num6;
									num2 = num4;
									obj2 = obj6;
									obj = obj4;
									num = 6;
									continue;
									IL_0241:
									dictionary.Add(current.Card.ClientInstanceID, current.Card);
									goto IL_0443;
									continue;
									end_IL_019b:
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
						default:
						{
							HashSet<long> hashSet2 = new HashSet<long>();
							HashSet<int> hashSet3 = new HashSet<int>();
							List<ReflectionInheritBagData>.Enumerator enumerator2 = state.Bags.GetEnumerator();
							try
							{
								while (true)
								{
									switch (0)
									{
									default:
									{
										if (!enumerator2.MoveNext())
										{
											break;
										}
										num = 2;
										while (true)
										{
											object obj44;
											int num24;
											int? num26;
											object obj39;
											int num19;
											object obj41;
											int num20;
											int num22;
											object obj43;
											object obj52;
											int num36;
											int num37;
											switch (num)
											{
											case 20:
												if (current2.Slots != null)
												{
													num = 16;
													continue;
												}
												goto IL_0866;
											case 1:
												Log.Error((string)(ZString.Format((string)(obj56), (num41), (num42), (((obj57 == null) ? ((byte)1) : ((byte)0))) != 0, (5))));
												return (byte)(0) != 0;
											case 9:
												if (current2 == null)
												{
													obj40 = "[CultivationInherit][Validate] 背包身份重复、列表为空或槽位数量错误 BagID={0} SlotCount={1} DiscardNull={2} Expected={3}";
													num = 10;
												}
												else
												{
													obj40 = "[CultivationInherit][Validate] 背包身份重复、列表为空或槽位数量错误 BagID={0} SlotCount={1} DiscardNull={2} Expected={3}";
													num = 12;
												}
												continue;
											case 8:
											{
												object obj54 = obj55;
												int num39 = num40;
												if (current2 == null)
												{
													num31 = num39;
													obj48 = obj54;
													num = 11;
												}
												else
												{
													num31 = num39;
													obj48 = obj54;
													num = 18;
												}
												continue;
											}
											case 19:
											{
												object obj50 = obj49;
												int num34 = num33;
												num9 = num32;
												if (!num9.HasValue)
												{
													num35 = num34;
													obj51 = obj50;
													num = 5;
												}
												else
												{
													num35 = num34;
													obj51 = obj50;
													num = 13;
												}
												continue;
											}
											case 11:
												obj44 = obj48;
												num24 = num31;
												num26 = null;
												goto IL_0945;
											case 10:
												obj39 = obj40;
												num19 = -1;
												goto IL_08f1;
											case 6:
												obj41 = obj42;
												num20 = num21;
												num22 = num23;
												obj43 = current2.Discard;
												goto IL_09ad;
											case 15:
												if (current2.Slots.Count == 5)
												{
													num = 0;
													continue;
												}
												goto IL_0866;
											case 18:
											{
												object obj53 = obj48;
												int num38 = num31;
												List<ReflectionInheritEntryData> slots = current2.Slots;
												if (slots == null)
												{
													list = slots;
													num25 = num38;
													obj45 = obj53;
													num = 7;
												}
												else
												{
													list = slots;
													num25 = num38;
													obj45 = obj53;
													num = 17;
												}
												continue;
											}
											default:
												current2 = enumerator2.Current;
												if (current2 != null)
												{
													num = 20;
													continue;
												}
												goto IL_0866;
											case 17:
												obj44 = obj45;
												num24 = num25;
												num26 = list.Count;
												goto IL_0945;
											case 5:
												obj52 = obj51;
												num36 = num35;
												num37 = -1;
												goto IL_0977;
											case 13:
												obj52 = obj51;
												num36 = num35;
												num37 = num9.GetValueOrDefault();
												goto IL_0977;
											case 3:
												if (((HashSet<int>)(hashSet3)).Add((current2.BagID)))
												{
													num = 15;
													continue;
												}
												goto IL_0866;
											case 16:
												if (current2.Discard != null)
												{
													num = 3;
													continue;
												}
												goto IL_0866;
											case 4:
											{
												object obj46 = obj47;
												int num27 = num28;
												int num29 = num30;
												if (current2 == null)
												{
													num23 = num29;
													num21 = num27;
													obj42 = obj46;
													num = 14;
												}
												else
												{
													num23 = num29;
													num21 = num27;
													obj42 = obj46;
													num = 6;
												}
												continue;
											}
											case 7:
												obj44 = obj45;
												num24 = num25;
												num26 = null;
												goto IL_0945;
											case 14:
												obj41 = obj42;
												num20 = num21;
												num22 = num23;
												obj43 = null;
												goto IL_09ad;
											case 12:
												obj39 = obj40;
												num19 = current2.BagID;
												goto IL_08f1;
											case 0:
												break;
												IL_0945:
												num32 = num26;
												num33 = num24;
												obj49 = obj44;
												num = 19;
												continue;
												IL_0977:
												num30 = num37;
												num28 = num36;
												obj47 = obj52;
												num = 4;
												continue;
												IL_0866:
												num = 9;
												continue;
												IL_09ad:
												obj57 = obj43;
												num42 = num22;
												num41 = num20;
												obj56 = obj41;
												num = 1;
												continue;
												IL_08f1:
												num40 = num19;
												obj55 = obj39;
												num = 8;
												continue;
											}
											break;
										}
										HashSet<int> hashSet4 = new HashSet<int>();
										HashSet<int> hashSet5 = new HashSet<int>();
										enumerator = current2.Slots.GetEnumerator();
										try
										{
											while (true)
											{
												IL_0a4f:
												num = 1;
												while (true)
												{
													switch (num)
													{
													case 1:
														if (!enumerator.MoveNext())
														{
															goto end_IL_09e6;
														}
														num = 0;
														continue;
													case 2:
														return (byte)(0) != 0;
													}
													ReflectionInheritEntryData current3 = enumerator.Current;
													if (!((ReflectionInheritController)(this)).ValidateBagEntry((ReflectionInheritBagData)(current2), (ReflectionInheritEntryData)(current3), (HashSet<string>)(hashSet), (HashSet<int>)(hashSet5), (HashSet<int>)(hashSet4), (Dictionary<long, ReflectionInheritCardData>)(dictionary), (HashSet<long>)(hashSet2)))
													{
														num = 2;
														continue;
													}
													goto IL_0a4f;
													continue;
													end_IL_09e6:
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
										enumerator = current2.Discard.GetEnumerator();
										try
										{
											while (true)
											{
												IL_0b17:
												num = 0;
												while (true)
												{
													switch (num)
													{
													case 2:
														return (byte)(0) != 0;
													case 0:
														if (enumerator.MoveNext())
														{
															num = 1;
															continue;
														}
														goto end_IL_0ab9;
													}
													ReflectionInheritEntryData current4 = enumerator.Current;
													if (!((ReflectionInheritController)(this)).ValidateBagEntry((ReflectionInheritBagData)(current2), (ReflectionInheritEntryData)(current4), (HashSet<string>)(hashSet), (HashSet<int>)(hashSet5), (HashSet<int>)(hashSet4), (Dictionary<long, ReflectionInheritCardData>)(dictionary), (HashSet<long>)(hashSet2)))
													{
														num = 2;
														continue;
													}
													goto IL_0b17;
													continue;
													end_IL_0ab9:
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
										continue;
									}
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
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									num = ((((HashSet<long>)(hashSet2)).Count <= state.MaxCards) ? 1 : 2);
									break;
								case 1:
									return (byte)(1) != 0;
								case 2:
									Log.Error((string)(ZString.Format((string)("[CultivationInherit][Validate] 消耗数量超过上限 UsedCount={0} MaxCards={1}"), (((HashSet<long>)(hashSet2)).Count), (state.MaxCards))));
									return (byte)(0) != 0;
								}
							}
						}
						}
					}
					IL_012c:
					obj63 = obj60;
					num46 = num43;
					obj62 = obj58;
					num = 1;
					continue;
					IL_0162:
					obj66 = obj68;
					num50 = num52;
					num49 = num51;
					obj65 = obj67;
					num = 9;
					continue;
				}
				break;
			}
			goto IL_00be;
		}

		private bool ValidateBagEntry(ReflectionInheritBagData bag, ReflectionInheritEntryData entry, HashSet<string> entryIDs, HashSet<int> originalSlots, HashSet<int> chessIDs, Dictionary<long, ReflectionInheritCardData> sources, HashSet<long> consumed)
		{
			int num;
			if (entry != null)
			{
				num = 25;
				goto IL_000b;
			}
			goto IL_022a;
			IL_022a:
			num = 3;
			goto IL_000b;
			IL_000b:
			ReflectionInheritCardData card = default;
			long? num5 = default;
			object obj2 = default;
			int num3 = default;
			ReflectionInheritCardData value = default;
			object obj4 = default;
			int num4 = default;
			object obj5 = default;
			while (true)
			{
				object obj;
				int num2;
				object obj3;
				switch (num)
				{
				case 13:
					Log.Error((string)(ZString.Format((string)("[CultivationInherit][Validate] 候选消耗重复或来源不匹配 BagID={0} EntryID={1} ChessID={2} ClientInstanceID={3}"), (bag.BagID), (string)(entry.EntryID), (card.ChessID), (num5.Value))));
					return (byte)(0) != 0;
				case 7:
					obj = obj2;
					num2 = num3;
					obj3 = null;
					goto IL_0430;
				case 23:
					if (card.OriginBagID == bag.BagID)
					{
						num = 12;
						continue;
					}
					goto IL_03de;
				case 16:
					if (!((HashSet<string>)(entryIDs)).Add((string)(entry.EntryID)))
					{
						break;
					}
					num = 2;
					continue;
				case 21:
					if (sources.TryGetValue(num5.Value, out value))
					{
						num = 1;
						continue;
					}
					goto IL_03f4;
				case 24:
					Log.Error((string)(ZString.Format((string)("[CultivationInherit][Validate] 弃卡来源非法 BagID={0} EntryID={1} IsOriginal={2} UpgradeClientInstanceID={3}"), (bag.BagID), (string)(entry.EntryID), ((card.IsOriginal ? ((byte)1) : ((byte)0))) != 0, (card.UpgradeClientInstanceID))));
					return (byte)(0) != 0;
				case 20:
					num5 = ((ReflectionInheritController)(this)).GetConsumption((ReflectionInheritCardData)(card));
					num = (num5.HasValue ? 21 : 14);
					continue;
				case 5:
					Log.Error((string)(ZString.Format((string)(obj4), (num4), (string)(obj5))));
					return (byte)(0) != 0;
				case 22:
					return (byte)(1) != 0;
				case 10:
					return (byte)(1) != 0;
				case 15:
					num = ((entry.Area != (ReflectionInheritArea)2) ? 17 : 11);
					continue;
				case 14:
					return (byte)(1) != 0;
				case 17:
					num = ((!((HashSet<int>)(chessIDs)).Add((card.ChessID))) ? 9 : 20);
					continue;
				case 1:
					if (value.ChessID == card.ChessID)
					{
						num = 4;
						continue;
					}
					goto IL_03f4;
				default:
					if (!string.IsNullOrEmpty(entry.EntryID))
					{
						num = 16;
						continue;
					}
					break;
				case 3:
				{
					int bagID = bag.BagID;
					if (entry == null)
					{
						num3 = bagID;
						obj2 = "[CultivationInherit][Validate] 条目为空或EntryID重复 BagID={0} EntryID={1}";
						num = 7;
					}
					else
					{
						num3 = bagID;
						obj2 = "[CultivationInherit][Validate] 条目为空或EntryID重复 BagID={0} EntryID={1}";
						num = 6;
					}
					continue;
				}
				case 11:
					if (card.IsOriginal)
					{
						num = 0;
						continue;
					}
					goto IL_01e3;
				case 4:
					if (((HashSet<long>)(consumed)).Add((num5.Value)))
					{
						num = 18;
						continue;
					}
					goto IL_03f4;
				case 8:
					if (card.IsOriginal)
					{
						num = 23;
						continue;
					}
					goto IL_0256;
				case 2:
					card = entry.Card;
					num = ((card == null) ? 10 : 8);
					continue;
				case 6:
					obj = obj2;
					num2 = num3;
					obj3 = entry.EntryID;
					goto IL_0430;
				case 12:
					if (((HashSet<int>)(originalSlots)).Add((card.OriginSlotIndex)))
					{
						goto IL_0256;
					}
					goto IL_03de;
				case 9:
					Log.Error((string)(ZString.Format((string)("[CultivationInherit][Validate] 同一背包存在同名卡 BagID={0} ChessID={1} EntryID={2}"), (bag.BagID), (card.ChessID), (string)(entry.EntryID))));
					return (byte)(0) != 0;
				case 19:
					Log.Error((string)(ZString.Format((string)("[CultivationInherit][Validate] 原卡跨包或来源槽重复 BagID={0} OriginBagID={1} OriginSlotIndex={2} ChessID={3}"), (bag.BagID), (card.OriginBagID), (card.OriginSlotIndex), (card.ChessID))));
					return (byte)(0) != 0;
				case 0:
					if (!card.UpgradeClientInstanceID.HasValue)
					{
						num = 22;
						continue;
					}
					goto IL_01e3;
				case 18:
					{
						return (byte)(1) != 0;
					}
					IL_0256:
					num = 15;
					continue;
					IL_01e3:
					num = 24;
					continue;
					IL_03de:
					num = 19;
					continue;
					IL_03f4:
					num = 13;
					continue;
					IL_0430:
					obj5 = obj3;
					num4 = num2;
					obj4 = obj;
					num = 5;
					continue;
				}
				break;
			}
			goto IL_022a;
		}

		private ReflectionInheritDecision Fail(ReflectionInheritError error)
		{
			return new ReflectionInheritDecision
			{
				Error = error
			};
		}

		private ReflectionInheritDecision Allow(ReflectionInheritOperation operation, int slotIndex = -1)
		{
			return new ReflectionInheritDecision
			{
				Operation = operation,
				TargetSlotIndex = slotIndex
			};
		}

		public void Complete()
		{
			int num = 11;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					string text3 = YIUIL10N.GetText((300537));
					int num4 = 0;
					int num5 = 0;
					TraceRt.ViewEnter((0x3A63ECC5 ^ 1029416599));
					UIHelper.ShowTips((string)(text3), (TipsMode)(num4), (num5));
					TraceRt.ViewExit();
					return;
				}
				case 3:
					((ETTask)(((ReflectionInheritController)(this)).Submit((((byte)(0))) != 0))).Coroutine();
					return;
				case 1:
					text = YIUIL10N.GetText((300219));
					if (((ReflectionInheritController)(this)).HasDiscard)
					{
						num = 8;
						break;
					}
					goto IL_0049;
				case 5:
					if (!((ReflectionInheritController)(this)).IsCommission)
					{
						num = 3;
						break;
					}
					goto IL_0160;
				case 10:
					((ReflectionInheritController)(this)).GiveUp();
					return;
				default:
					Log.Info((string)(ZString.Format((string)("[CultivationInherit][Complete] 请求完成继承 IsBusy={0} UsedCount={1} UsedScore={2} MaxScore={3} HasDiscard={4} IsCommission={5}"), ((((ReflectionInheritController)(this)).IsBusy ? ((byte)1) : ((byte)0))) != 0, (((ReflectionInheritController)(this)).UsedCount), (((ReflectionInheritController)(this)).UsedScore), (_state.MaxScore), ((((ReflectionInheritController)(this)).HasDiscard ? ((byte)1) : ((byte)0))) != 0, ((((ReflectionInheritController)(this)).IsCommission ? ((byte)1) : ((byte)0))) != 0)));
					if (!((ReflectionInheritController)(this)).IsBusy)
					{
						num = 9;
						break;
					}
					return;
				case 7:
					if (!((ReflectionInheritController)(this)).BeginModal())
					{
						return;
					}
					num = 12;
					break;
				case 6:
					num = (((ReflectionInheritController)(this)).IsCommission ? 10 : 2);
					break;
				case 9:
					num = (((ReflectionInheritController)(this)).ScoreOverflow ? 13 : 0);
					break;
				case 12:
					if (!((ReflectionInheritController)(this)).HasDiscard)
					{
						num = 5;
						break;
					}
					goto IL_0160;
				case 13:
				{
					string text2 = ZString.Format((string)(YIUIL10N.GetText((300218))), (((ReflectionInheritController)(this)).UsedScore), (((ReflectionInheritController)(this)).Snapshot().MaxScore));
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((523382413));
					UIHelper.ShowTips((string)(text2), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 0:
					num = ((((ReflectionInheritController)(this)).UsedCount == 0) ? 6 : 7);
					break;
				case 8:
					text = ZString.Concat((string)(text), (string)("\n"), (string)(YIUIL10N.GetText((300243))));
					goto IL_0049;
				case 4:
					{
						((ReflectionInheritController)(this)).Confirm((string)(text), (string)(YIUIL10N.GetText((300220))), (Func<ETTask>)((Func<ETTask>)(() => ((ReflectionInheritController)(this)).Submit((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))));
						return;
					}
					IL_0049:
					num = 4;
					break;
					IL_0160:
					num = 1;
					break;
				}
			}
		}

		public void GiveUp()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					Log.Info((string)(ZString.Format((string)("[CultivationInherit][GiveUp] 请求放弃 IsBusy={0} UsedCount={1} UsedScore={2} HasDiscard={3} IsCommission={4}"), ((((ReflectionInheritController)(this)).IsBusy ? ((byte)1) : ((byte)0))) != 0, (((ReflectionInheritController)(this)).UsedCount), (((ReflectionInheritController)(this)).UsedScore), ((((ReflectionInheritController)(this)).HasDiscard ? ((byte)1) : ((byte)0))) != 0, ((((ReflectionInheritController)(this)).IsCommission ? ((byte)1) : ((byte)0))) != 0)));
					if (!((ReflectionInheritController)(this)).BeginModal())
					{
						return;
					}
					break;
				case 0:
					((ReflectionInheritController)(this)).Confirm((string)(YIUIL10N.GetText((300215))), (string)(YIUIL10N.GetText((300216))), (Func<ETTask>)((Func<ETTask>)(() => ((ReflectionInheritController)(this)).Submit((((byte)(1))) != 0))));
					return;
				}
				num = 0;
			}
		}

		private unsafe void Confirm(string text, string ok, Func<ETTask> accepted)
		{
			<>c__DisplayClass102_0 CS$<>8__locals3 = new <>c__DisplayClass102_0();
			CS$<>8__locals3.<>4__this = this;
			CS$<>8__locals3.accepted = accepted;
			PopupData popupData = new PopupData
			{
				Title = YIUIL10N.GetText((300214)),
				ContentText = text,
				OkLabel = ok,
				CancelLabel = YIUIL10N.GetText((300221)),
				PopupState = (CommonPopupState)ExprUtility.Multiply((-1691519837), (0)),
				Style = (MessageBoxStyle)7,
				Callback = [AsyncStateMachine(typeof(<>c__DisplayClass102_0.<<Confirm>b__0>d))] (MessageBoxStyle style, Func<ETTask> close) =>
				{
					<>c__DisplayClass102_0.<<Confirm>b__0>d obj = default;
					obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
					obj.<>4__this = CS$<>8__locals3;
					obj.style = style;
					obj.close = close;
					obj.<>1__state = -1;
					((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
					return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
				}
			};
			TraceRt.ViewEnter((340999499));
			UIHelper.ShowPopup((PopupData)(popupData));
			TraceRt.ViewExit();
		}

		[AsyncStateMachine(typeof(<Submit>d__103))]
		private unsafe ETTask Submit(bool giveUp)
		{
			<Submit>d__103 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.giveUp = giveUp;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe void ShowCommissionAgain()
		{
			<>c__DisplayClass104_0 CS$<>8__locals3 = new <>c__DisplayClass104_0();
			CS$<>8__locals3.<>4__this = this;
			CS$<>8__locals3.scriptID = _source.CommissionScriptID;
			PopupData popupData = new PopupData
			{
				Title = YIUIL10N.GetText((300214)),
				ContentText = "是否再次进行委托",
				OkLabel = "再次委托",
				CancelLabel = "取消",
				PopupState = (CommonPopupState)ExprUtility.Multiply((-1691519837), (0)),
				Style = (MessageBoxStyle)3,
				Callback = [AsyncStateMachine(typeof(<>c__DisplayClass104_0.<<ShowCommissionAgain>b__0>d))] (MessageBoxStyle style, Func<ETTask> close) =>
				{
					<>c__DisplayClass104_0.<<ShowCommissionAgain>b__0>d obj = default;
					obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
					obj.<>4__this = CS$<>8__locals3;
					obj.style = style;
					obj.close = close;
					obj.<>1__state = -1;
					((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
					return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
				}
			};
			TraceRt.ViewEnter((476733662));
			UIHelper.ShowPopup((PopupData)(popupData));
			TraceRt.ViewExit();
		}

		private void KeepCommissionAgainLineup()
		{
			int num5 = default;
			CommissionOccupiedData commissionOccupiedData = default;
			CommissionAgainLineup commissionAgainLineup = default;
			int commissionScriptID = default;
			CommissionSettlementPreviewReward commissionSettlementPreviewReward = default;
			ScenarioComponent scenarioComponent = default;
			int num2 = default;
			int num4 = default;
			int num3 = default;
						goto __obf_state_287_default;
			__obf_state_287_4:
				if (num5 >= ((CommissionOccupiedData)(commissionOccupiedData)).OccupiedAssistCardIds.Count)
				{
					goto IL_014a;
				}
				goto __obf_state_287_11;
			__obf_state_287_11:
				((CommissionAgainLineup)(commissionAgainLineup)).AssistCardIds.Add(((CommissionOccupiedData)(commissionOccupiedData)).OccupiedAssistCardIds[num5]);
				num5 += 1;
				goto IL_0381;
			__obf_state_287_5:
				if (((CommissionOccupiedData)(commissionOccupiedData)).OccupiedCharacterIpIds != null)
				{
					goto __obf_state_287_10;
				}
				goto IL_0168;
			__obf_state_287_1:
				commissionAgainLineup = new CommissionAgainLineup();
				((CommissionAgainLineup)(commissionAgainLineup)).ScriptId = (commissionScriptID);
				commissionSettlementPreviewReward = ((ScenarioComponent)(scenarioComponent)).GetCommissionReward((commissionScriptID));
				if (commissionSettlementPreviewReward != null)
				{
					goto __obf_state_287_18;
				}
				goto IL_0287;
			__obf_state_287_9:
				commissionOccupiedData = ((ScenarioComponent)(scenarioComponent)).GetCommissionOccupied((commissionScriptID));
				if (commissionOccupiedData == null)
				{
					return;
				}
				goto __obf_state_287_1;
			__obf_state_287_2:
				num2 = 0;
				goto IL_021d;
			__obf_state_287_14:
				if (num2 >= ((CommissionOccupiedData)(commissionOccupiedData)).OccupiedMemoryCardIds.Count)
				{
					goto IL_00f9;
				}
				goto __obf_state_287_0;
			__obf_state_287_10:
				num4 = 0;
				goto IL_0229;
			__obf_state_287_17:
				if (num4 >= ((CommissionOccupiedData)(commissionOccupiedData)).OccupiedCharacterIpIds.Count)
				{
					goto IL_0168;
				}
				goto __obf_state_287_7;
			__obf_state_287_default:
				_againLineup = null;
				commissionScriptID = _source.CommissionScriptID;
				scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
				if (scenarioComponent == null)
				{
					return;
				}
				goto __obf_state_287_9;
			__obf_state_287_3:
				num5 = 0;
				goto IL_0381;
			__obf_state_287_18:
				((CommissionAgainLineup)(commissionAgainLineup)).Difficulty = (((CommissionSettlementPreviewReward)(commissionSettlementPreviewReward)).Difficulty);
				goto IL_0287;
			__obf_state_287_15:
				if (num3 >= ((CommissionOccupiedData)(commissionOccupiedData)).OccupiedChessCardIds.Count)
				{
					goto IL_0369;
				}
				goto __obf_state_287_13;
			__obf_state_287_19:
				if (((CommissionOccupiedData)(commissionOccupiedData)).OccupiedAssistCardIds != null)
				{
					goto __obf_state_287_3;
				}
				goto IL_014a;
			__obf_state_287_8:
				if (((CommissionOccupiedData)(commissionOccupiedData)).OccupiedMemoryCardIds != null)
				{
					goto __obf_state_287_2;
				}
				goto IL_00f9;
			__obf_state_287_7:
				((CommissionAgainLineup)(commissionAgainLineup)).CharacterIpIds.Add(((CommissionOccupiedData)(commissionOccupiedData)).OccupiedCharacterIpIds[num4]);
				num4 += 1;
				goto IL_0229;
			__obf_state_287_16:
				((CommissionAgainLineup)(commissionAgainLineup)).ChessBagId = (((CommissionOccupiedData)(commissionOccupiedData)).OccupiedChessBagId);
				if (((CommissionOccupiedData)(commissionOccupiedData)).OccupiedChessCardIds != null)
				{
					goto __obf_state_287_20;
				}
				goto IL_0369;
			__obf_state_287_13:
				((CommissionAgainLineup)(commissionAgainLineup)).ChessCardIds.Add(((CommissionOccupiedData)(commissionOccupiedData)).OccupiedChessCardIds[num3]);
				num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_011d;
			__obf_state_287_20:
				num3 = 0;
				goto IL_011d;
			__obf_state_287_0:
				((CommissionAgainLineup)(commissionAgainLineup)).MemoryCardIds.Add(((CommissionOccupiedData)(commissionOccupiedData)).OccupiedMemoryCardIds[num2]);
				num2 += 1;
				goto IL_021d;
			__obf_state_287_12:
				{
					_againLineup = commissionAgainLineup;
					return;
				}
			IL_011d:
				goto __obf_state_287_15;
			IL_0287:
				goto __obf_state_287_19;
			IL_0369:
				goto __obf_state_287_12;
			IL_014a:
				goto __obf_state_287_8;
			IL_0168:
				goto __obf_state_287_16;
			IL_0229:
				goto __obf_state_287_17;
			IL_00f9:
				goto __obf_state_287_5;
			IL_021d:
				goto __obf_state_287_14;
			IL_0381:
				goto __obf_state_287_4;


		}

		private bool HasLockedPrerequisite(int bagID)
		{
			switch (0)
			{
			default:
			{
				HashSet<int> hashSet = ReflectionInheritController.GetPrivilegeBagIDs();
				List<CChessBagConf>.Enumerator enumerator = ((TbChessBagConf)(((Tables)(CfgManager.tables)).TbChessBagConf)).DataList.GetEnumerator();
				try
				{
					ReflectionInheritBagData reflectionInheritBagData = default;
					CChessBagConf current = default;
					while (true)
					{
						IL_00b7:
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 6:
								reflectionInheritBagData = ((ReflectionInheritController)(this)).FindBag((ReflectionInheritSessionData)(_state), (((CChessBagConf)(current)).ChessBagId));
								if (reflectionInheritBagData != null)
								{
									num = 1;
									continue;
								}
								goto IL_0132;
							case 0:
								return (byte)(0) != 0;
							case 4:
								return (byte)(1) != 0;
							case 3:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0058;
								}
								num = 2;
								continue;
							default:
								current = enumerator.Current;
								num = ((((CChessBagConf)(current)).ChessBagId != bagID) ? 5 : 0);
								continue;
							case 5:
								if (!((HashSet<int>)(hashSet)).Contains((((CChessBagConf)(current)).ChessBagId)))
								{
									num = 6;
									continue;
								}
								break;
							case 1:
								{
									if (reflectionInheritBagData.Unlocked)
									{
										break;
									}
									goto IL_0132;
								}
								IL_0132:
								num = 4;
								continue;
							}
							goto IL_00b7;
							continue;
							end_IL_0058:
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
		}

		private static HashSet<int> GetPrivilegeBagIDs()
		{
			switch (0)
			{
			default:
			{
				List<int> list = new List<int>();
				List<CChessBagConf>.Enumerator enumerator = ((TbChessBagConf)(((Tables)(CfgManager.tables)).TbChessBagConf)).DataList.GetEnumerator();
				try
				{
					CChessBagConf current = default;
					while (true)
					{
						IL_00b1:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (((CChessBagConf)(current)).BagUnlockPrice == 0)
								{
									num = 1;
									continue;
								}
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_0050;
							case 1:
								list.Add(((CChessBagConf)(current)).ChessBagId);
								break;
							}
							goto IL_00b1;
							continue;
							end_IL_0050:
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
				default:
				{
					int num2 = 0;
					List<cfg.Coach.CCoachPrivilege>.Enumerator enumerator2 = ((cfg.Coach.TbCoachPrivilege)(((Tables)(CfgManager.tables)).TbCoachPrivilege)).DataList.GetEnumerator();
					int num;
					try
					{
						while (true)
						{
							IL_0153:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (!enumerator2.MoveNext())
									{
										goto end_IL_013e;
									}
									num = 0;
									continue;
								case 1:
									num2 += 1;
									break;
								default:
									if (((cfg.Coach.CCoachPrivilege)(enumerator2.Current)).PrivilegeEffect is cfg.Coach.InsightCardPrivilegeBagUnlocked)
									{
										num = 1;
										continue;
									}
									break;
								}
								goto IL_0153;
								continue;
								end_IL_013e:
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
					num = 2;
					int num3 = default;
					HashSet<int> hashSet = default;
					while (true)
					{
						switch (num)
						{
						case 3:
							if (num3 >= 0)
							{
								num = 1;
								continue;
							}
							break;
						default:
							hashSet = new HashSet<int>();
							num3 = ExprUtility.Subtract((list.Count), (1));
							goto IL_023d;
						case 0:
							((HashSet<int>)(hashSet)).Add((list[num3]));
							num3 -= 1;
							goto IL_023d;
						case 1:
							{
								if (((HashSet<int>)(hashSet)).Count < num2)
								{
									num = 0;
									continue;
								}
								break;
							}
							IL_023d:
							num = 3;
							continue;
						}
						break;
					}
					return hashSet;
				}
				}
			}
			}
		}

		public void Unlock(int bagID)
		{
			int num = 2;
			<>c__DisplayClass108_0 obj = default;
			CChessBagConf cChessBagConf = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					Log.Error((string)(ZString.Format((string)("[CultivationInherit][Unlock] 解锁配置不存在 BagID={0}"), (obj.bagID))));
					return;
				case 0:
				{
					Log.Info((string)(ZString.Format((string)("[CultivationInherit][Unlock] 前置背包未解锁 BagID={0}"), (obj.bagID))));
					string text = YIUIL10N.GetText((ExprUtility.Xor((1289433591), (1289725923))));
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((11698481));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 1:
					((ETTask)(((ReflectionInheritController)(this)).UnlockConfirmed((obj.bagID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
					return;
				case 5:
					num = ((!((HashSet<int>)(_pendingUnlockedBags)).Contains((obj.bagID))) ? 6 : 1);
					continue;
				case 3:
					if (!((HashSet<int>)(_pendingUnlockedBags)).Contains((obj.bagID)))
					{
						num = 8;
						continue;
					}
					goto IL_01ae;
				case 4:
					if (((ReflectionInheritController)(this)).BeginModal())
					{
						num = 5;
						continue;
					}
					return;
				case 8:
					if (((ReflectionInheritController)(this)).HasLockedPrerequisite((obj.bagID)))
					{
						num = 0;
						continue;
					}
					goto IL_01ae;
				case 7:
					cChessBagConf = ((TbChessBagConf)(((Tables)(CfgManager.tables)).TbChessBagConf)).GetOrDefault((obj.bagID));
					num = ((cChessBagConf != null) ? 3 : 9);
					continue;
				case 6:
					{
						List<NeedGoodsItemData> list = new List<NeedGoodsItemData>
						{
							new NeedGoodsItemData
							{
								ItemId = ((CChessBagConf)(cChessBagConf)).BagUnlockItemId,
								NeedCount = ((CChessBagConf)(cChessBagConf)).BagUnlockPrice
							}
						};
						NeedGoodsPopupHelper.ShowNeedGoodsPopup((string)(YIUIL10N.GetText((300563))), (IReadOnlyList<NeedGoodsItemData>)(list), (Func<MessageBoxStyle, Func<ETTask>, ETTask>)(new Func<MessageBoxStyle, Func<ETTask>, ETTask>(obj.<Unlock>b__0)), (string)("提示"), (string)("确 认"), (string)("取 消"), (CommonPopupState)(1));
						((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((1952092215 ^ 0x745AE563), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
						return;
					}
					IL_01ae:
					num = 4;
					continue;
				}
				obj = new <>c__DisplayClass108_0();
				obj.<>4__this = this;
				obj.bagID = bagID;
				Log.Info((string)(ZString.Format((string)("[CultivationInherit][Unlock] 请求解锁 BagID={0} IsBusy={1} PendingRefresh={2}"), (obj.bagID), ((((ReflectionInheritController)(this)).IsBusy ? ((byte)1) : ((byte)0))) != 0, ((((HashSet<int>)(_pendingUnlockedBags)).Contains((obj.bagID)) ? ((byte)1) : ((byte)0))) != 0)));
				if (!((ReflectionInheritController)(this)).IsBusy)
				{
					num = 7;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<UnlockConfirmed>d__109))]
		private unsafe ETTask UnlockConfirmed(int bagID, bool waitForPopupClose = false)
		{
			<UnlockConfirmed>d__109 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.bagID = bagID;
			obj.waitForPopupClose = waitForPopupClose;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<UnlockRequest>d__110))]
		private unsafe ETTask<bool> UnlockRequest(int bagID, bool waitForPopupClose)
		{
			<UnlockRequest>d__110 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.bagID = bagID;
			obj.waitForPopupClose = waitForPopupClose;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private bool TryRestoreCache()
		{
			int num = 2;
			string text = default;
			ReflectionInheritSessionData reflectionInheritSessionData = default;
			ReflectionInheritController reflectionInheritController3 = default;
			object obj2 = default;
			object obj4 = default;
			string text8 = default;
			Dictionary<string, object> dictionary = default;
			string text6 = default;
			string text4 = default;
			string text3 = default;
			int num7 = default;
			ReflectionInheritController reflectionInheritController6 = default;
			ReflectionInheritController reflectionInheritController7 = default;
			object obj9 = default;
			ReflectionInheritController reflectionInheritController12 = default;
			ReflectionInheritController reflectionInheritController5 = default;
			object obj6 = default;
			object obj8 = default;
			object value = default;
			ReflectionInheritController reflectionInheritController10 = default;
			object obj13 = default;
			object obj14 = default;
			int num5 = default;
			ReflectionInheritController reflectionInheritController9 = default;
			object obj11 = default;
			object obj12 = default;
			int num4 = default;
			ReflectionInheritController reflectionInheritController = default;
			int bagID = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					Log.Info((string)("[CultivationInherit][Cache] 没有可恢复的暂存方案"));
					return (byte)(0) != 0;
				case 3:
				{
					string text2 = PlayerPrefs.GetString((string)(text), (string)(string.Empty));
					if (string.IsNullOrEmpty(text2))
					{
						num = 1;
						break;
					}
					try
					{
						num = 7;
						while (true)
						{
							ReflectionInheritController reflectionInheritController2;
							object obj;
							object obj3;
							int num2;
							ReflectionInheritController reflectionInheritController11;
							int num6;
							ReflectionInheritController reflectionInheritController8;
							object obj10;
							ReflectionInheritController reflectionInheritController4;
							object obj5;
							object obj7;
							int num3;
							switch (num)
							{
							case 25:
								if (!((ReflectionInheritController)(this)).ValidateSession((ReflectionInheritSessionData)(reflectionInheritSessionData)))
								{
									goto IL_0565;
								}
								num = 2;
								break;
							case 0:
								reflectionInheritController2 = reflectionInheritController3;
								obj = obj2;
								obj3 = obj4;
								num2 = text8.Length;
								goto IL_05ec;
							default:
								dictionary = MidasPay.Json.Deserialize((string)(text2)) as Dictionary<string, object>;
								num = ((dictionary != null) ? 5 : 12);
								break;
							case 23:
								text6 = ((ReflectionInheritController)(this)).ReadString((Dictionary<string, object>)(dictionary), (string)("sourceSignature"));
								text8 = ((ReflectionInheritController)(this)).ReadString((Dictionary<string, object>)(dictionary), (string)("baselineSignature"));
								text4 = ((ReflectionInheritController)(this)).BuildSourceSignature((ReflectionInheritSessionData)(_initial));
								text3 = ((ReflectionInheritController)(this)).BuildBaselineSignature((ReflectionInheritSessionData)(_initial));
								num = (string.Equals(text6, text4, (StringComparison)(4)) ? 20 : 15);
								break;
							case 11:
							{
								string text7 = text;
								if (text8 == null)
								{
									obj4 = "服务端背包基线变化 CachedLength={0} CurrentLength={1}";
									obj2 = text7;
									reflectionInheritController3 = this;
									num = 19;
								}
								else
								{
									obj4 = "服务端背包基线变化 CachedLength={0} CurrentLength={1}";
									obj2 = text7;
									reflectionInheritController3 = this;
									num = 0;
								}
								break;
							}
							case 24:
								((ReflectionInheritController)(this)).ClearCacheInternal((string)(text), (string)(ZString.Format((string)("缓存版本不匹配 CacheVersion={0} CurrentVersion={1}"), (num7), (4))));
								return (byte)(0) != 0;
							case 12:
								((ReflectionInheritController)(this)).ClearCacheInternal((string)(text), (string)("缓存根节点不是字典"));
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							case 13:
								reflectionInheritController11 = reflectionInheritController6;
								num6 = -1;
								goto IL_0648;
							case 8:
								reflectionInheritController11 = reflectionInheritController6;
								num6 = reflectionInheritSessionData.Bags[0].BagID;
								goto IL_0648;
							case 17:
								reflectionInheritSessionData = ((ReflectionInheritController)(reflectionInheritController7)).DeserializeSession((obj9));
								if (reflectionInheritSessionData != null)
								{
									num = 25;
									break;
								}
								goto IL_0565;
							case 21:
								reflectionInheritController8 = reflectionInheritController12;
								obj10 = null;
								goto IL_061c;
							case 10:
								reflectionInheritController4 = reflectionInheritController5;
								obj5 = obj6;
								obj7 = obj8;
								num3 = text6.Length;
								goto IL_05b4;
							case 20:
								num = ((!string.Equals(text8, text3, (StringComparison)(4))) ? 11 : 26);
								break;
							case 22:
								((ReflectionInheritController)(this)).ClearCacheInternal((string)(text), (string)("缓存方案的背包结构或原卡集合与最新服务端基线不一致"));
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							case 5:
								num7 = ((ReflectionInheritController)(this)).ReadInt((Dictionary<string, object>)(dictionary), (string)("version"), (-1));
								num = ((num7 != 4) ? 24 : 23);
								break;
							case 1:
								((ReflectionInheritController)(this)).ClearCacheInternal((string)(text), (string)("缓存会话中的候选来源与当前来源不一致"));
								return (byte)(0) != 0;
							case 16:
								num = ((!string.Equals(((ReflectionInheritController)(this)).BuildSourceSignature((ReflectionInheritSessionData)(reflectionInheritSessionData)), text4, (StringComparison)ExprUtility.Add((2018297415), (-2018297411)))) ? 1 : 4);
								break;
							case 6:
								reflectionInheritController8 = reflectionInheritController12;
								obj10 = value;
								goto IL_061c;
							case 2:
								num = (((ReflectionInheritController)(this)).MatchesCurrentBaseline((ReflectionInheritSessionData)(reflectionInheritSessionData), (ReflectionInheritSessionData)(_initial)) ? 16 : 22);
								break;
							case 26:
								if (!dictionary.TryGetValue("state", out value))
								{
									reflectionInheritController12 = this;
									num = 21;
								}
								else
								{
									reflectionInheritController12 = this;
									num = 6;
								}
								break;
							case 9:
								((ReflectionInheritController)(this)).ClearCacheInternal((string)(text), (string)("缓存会话反序列化或完整性校验失败"));
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							case 15:
							{
								string text5 = text;
								if (text6 == null)
								{
									obj8 = "继承来源变化 CachedLength={0} CurrentLength={1}";
									obj6 = text5;
									reflectionInheritController5 = this;
									num = 14;
								}
								else
								{
									obj8 = "继承来源变化 CachedLength={0} CurrentLength={1}";
									obj6 = text5;
									reflectionInheritController5 = this;
									num = 10;
								}
								break;
							}
							case 27:
								((ReflectionInheritController)(reflectionInheritController10)).ClearCacheInternal((string)(obj13), (string)(ZString.Format((string)(obj14), (num5), (text4.Length))));
								return (byte)(0) != 0;
							case 3:
								((ReflectionInheritController)(reflectionInheritController9)).ClearCacheInternal((string)(obj11), (string)(ZString.Format((string)(obj12), (num4), (text3.Length))));
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							case 4:
								((ReflectionInheritController)(this)).SortSessionBags((List<ReflectionInheritBagData>)(reflectionInheritSessionData.Bags));
								_state = reflectionInheritSessionData;
								if (reflectionInheritSessionData.Bags.Count <= 0)
								{
									reflectionInheritController6 = this;
									num = 13;
								}
								else
								{
									reflectionInheritController6 = this;
									num = 8;
								}
								break;
							case 14:
								reflectionInheritController4 = reflectionInheritController5;
								obj5 = obj6;
								obj7 = obj8;
								num3 = 0;
								goto IL_05b4;
							case 19:
								reflectionInheritController2 = reflectionInheritController3;
								obj = obj2;
								obj3 = obj4;
								num2 = 0;
								goto IL_05ec;
							case 18:
								{
									reflectionInheritController._bagID = bagID;
									Log.Info((string)(ZString.Format((string)("[CultivationInherit][Cache] 恢复暂存成功 CurrentBagID={0} UsedCount={1} UsedScore={2} HasDiscard={3} SourceCount={4} BagCount={5}"), (_bagID), (((ReflectionInheritController)(this)).UsedCount), (((ReflectionInheritController)(this)).UsedScore), ((((ReflectionInheritController)(this)).HasDiscard ? ((byte)1) : ((byte)0))) != 0, (_state.Sources.Count), (_state.Bags.Count))));
									return (byte)(1) != 0;
								}
								IL_061c:
								obj9 = obj10;
								reflectionInheritController7 = reflectionInheritController8;
								num = 17;
								break;
								IL_0648:
								bagID = num6;
								reflectionInheritController = reflectionInheritController11;
								num = 18;
								break;
								IL_0565:
								num = 9;
								break;
								IL_05ec:
								num4 = num2;
								obj12 = obj3;
								obj11 = obj;
								reflectionInheritController9 = reflectionInheritController2;
								num = 3;
								break;
								IL_05b4:
								num5 = num3;
								obj14 = obj7;
								obj13 = obj5;
								reflectionInheritController10 = reflectionInheritController4;
								num = 27;
								break;
							}
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
						{
							Exception ex2 = ex;
							Log.Error((string)(ZString.Format((string)("[CultivationInherit][Cache] 读取暂存异常 Key={0} Exception={1}"), (string)(text), (Exception)(ex2))));
							((ReflectionInheritController)(this)).ClearCacheInternal((string)(text), (string)("读取暂存发生异常"));
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						}
					}
				}
				default:
					text = ((ReflectionInheritController)(this)).GetCacheKey();
					num = (string.IsNullOrEmpty(text) ? 0 : 3);
					break;
				}
			}
		}

		private bool SaveCache()
		{
			int num = 2;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!((ReflectionInheritController)(this)).IsCommission)
					{
						num = 4;
						break;
					}
					goto IL_00a3;
				case 4:
					if (_completed)
					{
						goto IL_00a3;
					}
					num = 3;
					break;
				default:
					if (_isValid)
					{
						num = 0;
						break;
					}
					goto IL_00a3;
				case 3:
				{
					string text = ((ReflectionInheritController)(this)).GetCacheKey();
					if (string.IsNullOrEmpty(text))
					{
						num = 1;
						break;
					}
					try
					{
						num = 4;
						while (true)
						{
							switch (num)
							{
							case 3:
								Log.Info((string)("[CultivationInherit][Cache] 心得记录新手引导未完成，跳过暂存"));
								return (byte)(0) != 0;
							case 0:
								text2 = MidasPay.Json.Serialize((new Dictionary<string, object>
								{
									["version"] = 4,
									["sourceSignature"] = ((ReflectionInheritController)(this)).BuildSourceSignature((ReflectionInheritSessionData)(_initial)),
									["baselineSignature"] = ((ReflectionInheritController)(this)).BuildBaselineSignature((ReflectionInheritSessionData)(_initial)),
									["state"] = ((ReflectionInheritController)(this)).SerializeSession((ReflectionInheritSessionData)(_state))
								}));
								num = ((!string.IsNullOrEmpty(text2)) ? 1 : 2);
								break;
							default:
								num = ((!((ReflectionInheritController)(this)).IsInheritGuideCompleted()) ? 3 : 0);
								break;
							case 2:
								Log.Error((string)("[CultivationInherit][Cache] 序列化结果为空，暂存失败"));
								return (byte)(0) != 0;
							case 1:
								PlayerPrefs.SetString((string)(text), (string)(text2));
								PlayerPrefs.Save();
								Log.Info((string)(ZString.Format((string)("[CultivationInherit][Cache] 暂存成功 CurrentBagID={0} UsedCount={1} UsedScore={2} HasDiscard={3} JsonLength={4}"), (_bagID), (((ReflectionInheritController)(this)).UsedCount), (((ReflectionInheritController)(this)).UsedScore), ((((ReflectionInheritController)(this)).HasDiscard ? ((byte)1) : ((byte)0))) != 0, (text2.Length))));
								return (byte)(1) != 0;
							}
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
						{
							Exception ex2 = ex;
							Log.Error((string)(ZString.Format((string)("[CultivationInherit][Cache] 保存暂存异常 Key={0} Exception={1}"), (string)(text), (Exception)(ex2))));
							return (byte)(0) != 0;
						}
						}
					}
				}
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					{
						Log.Info((string)(ZString.Format((string)("[CultivationInherit][Cache] 跳过暂存 IsValid={0} IsCommission={1} Completed={2}"), ((_isValid ? ((byte)1) : ((byte)0))) != 0, ((((ReflectionInheritController)(this)).IsCommission ? ((byte)1) : ((byte)0))) != 0, ((_completed ? ((byte)1) : ((byte)0))) != 0)));
						return (byte)(0) != 0;
					}
					IL_00a3:
					num = 5;
					break;
				}
			}
		}

		private bool IsInheritGuideCompleted()
		{
			int num = 1;
			NewbieGuideComponent newbieGuideComponent = default;
			object obj2 = default;
			Scene scene = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					newbieGuideComponent = (NewbieGuideComponent)obj2;
					num = ((newbieGuideComponent != null) ? 5 : 4);
					continue;
				case 4:
					Log.Error((string)("[CultivationInherit][Cache] NewbieGuideComponent为空，无法判定心得记录引导状态，按已完成处理"));
					return (byte)(1) != 0;
				case 2:
					obj = ((Entity)(scene)).NewbieGuideComp();
					goto IL_0091;
				case 3:
					obj = null;
					goto IL_0091;
				case 5:
					{
						return ((NewbieGuideComponent)(newbieGuideComponent)).IsGuideCompleted((2200001));
					}
					IL_0091:
					obj2 = obj;
					num = 0;
					continue;
				}
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 3;
				}
				else
				{
					scene = clientScene;
					num = 2;
				}
			}
		}

		private void ClearCache(string reason)
		{
						goto __obf_state_288_default;
			__obf_state_288_default:
				if (((ReflectionInheritController)(this)).IsCommission)
				{
					return;
				}
				goto __obf_state_288_0;
			__obf_state_288_0:
				if (_playerGID == 0L)
				{
					return;
				}
				goto __obf_state_288_2;
			__obf_state_288_2:
				ReflectionCardInheritService.CompleteInherit((_playerGID), (string)(reason));
				return;


		}

		internal void MarkCompleted(string reason)
		{
			_completed = (byte)(1) != 0;
			_busy = (byte)(0) != 0;
			((ReflectionInheritController)(this)).CancelDrag();
			Log.Info((string)(ZString.Format((string)("[CultivationInherit][Complete] 会话标记结束 GID={0} Reason={1}"), (_playerGID), (string)(reason))));
			((ReflectionInheritController)(this)).Refresh();
		}

		private void ClearCacheInternal(string key, string reason)
		{
			PlayerPrefs.DeleteKey((string)(key));
			PlayerPrefs.Save();
			Log.Info((string)(ZString.Format((string)("[CultivationInherit][Cache] 清除暂存 Reason={0} Key={1}"), (string)(reason), (string)(key))));
		}

		private string GetCacheKey()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((_playerGID == 0L) ? 2 : 1);
					break;
				case 2:
					Log.Info((string)("[CultivationInherit][Cache] 无账号身份，跳过暂存读写"));
					return null;
				case 1:
					return ReflectionCardInheritService.GetCacheKey((_playerGID));
				}
			}
		}

		private unsafe string BuildSourceSignature(ReflectionInheritSessionData state)
		{
			switch (0)
			{
			default:
			{
				Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
				try
				{
					switch (0)
					{
					default:
					{
						((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((state.MaxCards));
						((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)(124))));
						((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((state.MaxScore));
						((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)ExprUtility.Multiply((1524651679), (868063748)))));
						((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((state.ScriptID));
						((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)(124))));
						((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((state.RatingLevel));
						((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)(124))));
						((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((state.RatingNameTextID));
						((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)(124))));
						((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((state.CommissionScriptID));
						List<ReflectionInheritEntryData> list = new List<ReflectionInheritEntryData>(state.Sources);
						list.Sort(CompareSourceInstance);
						List<ReflectionInheritEntryData>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							ref Utf16ValueStringBuilder reference7 = default;
							int num5 = default;
							ReflectionInheritEntryData current = default;
							ReflectionInheritCardData reflectionInheritCardData2 = default;
							ref Utf16ValueStringBuilder reference6 = default;
							ref Utf16ValueStringBuilder reference3 = default;
							int num3 = default;
							ReflectionInheritCardData reflectionInheritCardData = default;
							ref Utf16ValueStringBuilder reference4 = default;
							ref Utf16ValueStringBuilder reference8 = default;
							long num6 = default;
							ReflectionInheritCardData reflectionInheritCardData4 = default;
							ref Utf16ValueStringBuilder reference9 = default;
							ref Utf16ValueStringBuilder reference14 = default;
							int num10 = default;
							ReflectionInheritCardData reflectionInheritCardData5 = default;
							ref Utf16ValueStringBuilder reference12 = default;
							ref Utf16ValueStringBuilder reference2 = default;
							ReflectionInheritCardData reflectionInheritCardData3 = default;
							int num11 = default;
							ref Utf16ValueStringBuilder reference15 = default;
							while (true)
							{
								IL_0316:
								int num = 10;
								while (true)
								{
									ref Utf16ValueStringBuilder reference13;
									int num9;
									ref Utf16ValueStringBuilder reference;
									long num2;
									ref Utf16ValueStringBuilder reference11;
									int num8;
									ref Utf16ValueStringBuilder reference10;
									int num7;
									ref Utf16ValueStringBuilder reference5;
									int num4;
									switch (num)
									{
									case 4:
									{
										((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference7)))->Append((num5));
										((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)(44))));
										ReflectionInheritCardData card3 = current.Card;
										if (card3 == null)
										{
											reflectionInheritCardData2 = card3;
											reference6 = ref utf16ValueStringBuilder;
											num = 2;
										}
										else
										{
											reflectionInheritCardData2 = card3;
											reference6 = ref utf16ValueStringBuilder;
											num = 3;
										}
										continue;
									}
									case 14:
										goto IL_01e4;
									case 11:
									{
										((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference3)))->Append((num3));
										((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)(44))));
										ReflectionInheritCardData card = current.Card;
										if (card == null)
										{
											reflectionInheritCardData = card;
											reference4 = ref utf16ValueStringBuilder;
											num = 15;
										}
										else
										{
											reflectionInheritCardData = card;
											reference4 = ref utf16ValueStringBuilder;
											num = 1;
										}
										continue;
									}
									case 13:
									{
										((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference8)))->Append((num6));
										((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)(44))));
										ReflectionInheritCardData card4 = current.Card;
										if (card4 == null)
										{
											reflectionInheritCardData4 = card4;
											reference9 = ref utf16ValueStringBuilder;
											num = 8;
										}
										else
										{
											reflectionInheritCardData4 = card4;
											reference9 = ref utf16ValueStringBuilder;
											num = 9;
										}
										continue;
									}
									case 7:
									{
										((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference14)))->Append((num10));
										((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)(44))));
										ReflectionInheritCardData card5 = current.Card;
										if (card5 == null)
										{
											reflectionInheritCardData5 = card5;
											reference12 = ref utf16ValueStringBuilder;
											num = 0;
										}
										else
										{
											reflectionInheritCardData5 = card5;
											reference12 = ref utf16ValueStringBuilder;
											num = 6;
										}
										continue;
									}
									case 9:
										reference13 = ref reference9;
										num9 = reflectionInheritCardData4.ChessID;
										goto IL_03ff;
									case 8:
										reference13 = ref reference9;
										num9 = ExprUtility.Multiply((-1691519837), (0));
										goto IL_03ff;
									case 5:
										reference = ref reference2;
										num2 = reflectionInheritCardData3.ClientInstanceID;
										goto IL_03cf;
									case 0:
										reference11 = ref reference12;
										num8 = 0;
										goto IL_042f;
									case 1:
										reference10 = ref reference4;
										num7 = reflectionInheritCardData.Rarity;
										goto IL_045f;
									case 6:
										reference11 = ref reference12;
										num8 = reflectionInheritCardData5.OriginalLevel;
										goto IL_042f;
									case 15:
										reference10 = ref reference4;
										num7 = ExprUtility.Multiply((-1691519837), (0));
										goto IL_045f;
									default:
									{
										current = enumerator.Current;
										((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)(0x7D30D9B4 ^ 2100353423))));
										ReflectionInheritCardData card2 = current.Card;
										if (card2 == null)
										{
											reflectionInheritCardData3 = card2;
											reference2 = ref utf16ValueStringBuilder;
											num = 16;
										}
										else
										{
											reflectionInheritCardData3 = card2;
											reference2 = ref utf16ValueStringBuilder;
											num = 5;
										}
										continue;
									}
									case 3:
										reference5 = ref reference6;
										num4 = reflectionInheritCardData2.Score;
										break;
									case 2:
										reference5 = ref reference6;
										num4 = 0;
										break;
									case 10:
										if (enumerator.MoveNext())
										{
											num = 12;
											continue;
										}
										goto end_IL_015c;
									case 16:
										{
											reference = ref reference2;
											num2 = -2147483648;
											goto IL_03cf;
										}
										IL_045f:
										num5 = num7;
										reference7 = ref reference10;
										num = 4;
										continue;
										IL_042f:
										num3 = num8;
										reference3 = ref reference11;
										num = 11;
										continue;
										IL_03cf:
										num6 = num2;
										reference8 = ref reference;
										num = 13;
										continue;
										IL_03ff:
										num10 = num9;
										reference14 = ref reference13;
										num = 7;
										continue;
									}
									num11 = num4;
									reference15 = ref reference5;
									num = 14;
									continue;
									IL_01e4:
									((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference15)))->Append((num11));
									goto IL_0316;
									continue;
									end_IL_015c:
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
							_ => utf16ValueStringBuilder.ToString(), 
						};
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)utf16ValueStringBuilder/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private unsafe string BuildBaselineSignature(ReflectionInheritSessionData state)
		{
			switch (0)
			{
			default:
			{
				Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
				try
				{
					switch (0)
					{
					default:
					{
						List<ReflectionInheritBagData> list = new List<ReflectionInheritBagData>(state.Bags);
						list.Sort(CompareBagID);
						List<ReflectionInheritBagData>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							ref Utf16ValueStringBuilder reference2 = default;
							ReflectionInheritBagData current = default;
							object obj = default;
							ref Utf16ValueStringBuilder reference7 = default;
							ReflectionInheritCardData reflectionInheritCardData2 = default;
							ref Utf16ValueStringBuilder reference3 = default;
							int num2 = default;
							ReflectionInheritEntryData current2 = default;
							ReflectionInheritCardData reflectionInheritCardData = default;
							ref Utf16ValueStringBuilder reference4 = default;
							int num5 = default;
							ref Utf16ValueStringBuilder reference8 = default;
							while (true)
							{
								switch (0)
								{
								default:
								{
									if (!enumerator.MoveNext())
									{
										break;
									}
									int num = 1;
									while (true)
									{
										ref Utf16ValueStringBuilder reference;
										string text;
										switch (num)
										{
										case 2:
											reference = ref reference2;
											text = string.Empty;
											goto IL_0146;
										default:
											current = enumerator.Current;
											((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)(124))));
											((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((current.BagID));
											((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)ExprUtility.Xor((-1719841873), (-1719841917)))));
											((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append(((current.Unlocked ? ((byte)1) : ((byte)0))) != 0);
											((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)ExprUtility.Xor((-1719841873), (-1719841917)))));
											reference = ref utf16ValueStringBuilder;
											text = current.Name;
											if (text == null)
											{
												obj = text;
												reference2 = ref reference;
												num = 2;
												continue;
											}
											goto IL_0146;
										case 0:
											break;
											IL_0146:
											obj = text;
											reference2 = ref reference;
											num = 0;
											continue;
										}
										break;
									}
									((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2)))->Append((string)(obj));
									List<ReflectionInheritEntryData> list2 = new List<ReflectionInheritEntryData>(current.Slots);
									list2.Sort(CompareSlotIndex);
									List<ReflectionInheritEntryData>.Enumerator enumerator2 = list2.GetEnumerator();
									try
									{
										while (true)
										{
											IL_01b9:
											num = 3;
											while (true)
											{
												ref Utf16ValueStringBuilder reference6;
												int num4;
												ref Utf16ValueStringBuilder reference5;
												int num3;
												switch (num)
												{
												case 6:
													reference6 = ref reference7;
													num4 = reflectionInheritCardData2.ChessID;
													goto IL_02d0;
												case 1:
												{
													((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference3)))->Append((num2));
													((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)ExprUtility.Xor((-1719841873), (-1719841917)))));
													ReflectionInheritCardData card = current2.Card;
													if (card == null)
													{
														reflectionInheritCardData = card;
														reference4 = ref utf16ValueStringBuilder;
														num = 4;
													}
													else
													{
														reflectionInheritCardData = card;
														reference4 = ref utf16ValueStringBuilder;
														num = 2;
													}
													continue;
												}
												default:
												{
													current2 = enumerator2.Current;
													((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)ExprUtility.Xor((2100353460), (2100353423)))));
													ReflectionInheritCardData card2 = current2.Card;
													if (card2 == null)
													{
														reflectionInheritCardData2 = card2;
														reference7 = ref utf16ValueStringBuilder;
														num = 5;
													}
													else
													{
														reflectionInheritCardData2 = card2;
														reference7 = ref utf16ValueStringBuilder;
														num = 6;
													}
													continue;
												}
												case 5:
													reference6 = ref reference7;
													num4 = ExprUtility.Multiply((-1691519837), (0));
													goto IL_02d0;
												case 2:
													reference5 = ref reference4;
													num3 = reflectionInheritCardData.Level;
													break;
												case 4:
													reference5 = ref reference4;
													num3 = 0;
													break;
												case 0:
													goto IL_028f;
												case 3:
													{
														if (enumerator2.MoveNext())
														{
															num = 7;
															continue;
														}
														goto end_IL_0190;
													}
													IL_02d0:
													num2 = num4;
													reference3 = ref reference6;
													num = 1;
													continue;
												}
												num5 = num3;
												reference8 = ref reference5;
												num = 0;
												continue;
												IL_028f:
												((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference8)))->Append((num5));
												goto IL_01b9;
												continue;
												end_IL_0190:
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
									continue;
								}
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
							_ => utf16ValueStringBuilder.ToString(), 
						};
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)utf16ValueStringBuilder/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private bool MatchesCurrentBaseline(ReflectionInheritSessionData cached, ReflectionInheritSessionData baseline)
		{
			int num = 2;
			List<string> list = default;
			<>c__DisplayClass120_0 obj = default;
			List<string> list2 = default;
			ReflectionInheritBagData reflectionInheritBagData = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				default:
					num = ((cached.Bags.Count != baseline.Bags.Count) ? 0 : 1);
					break;
				case 1:
				{
					List<ReflectionInheritBagData>.Enumerator enumerator = baseline.Bags.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00b1:
							num = 4;
							while (true)
							{
								switch (num)
								{
								case 11:
									list = new List<string>();
									((ReflectionInheritController)(this)).AddOriginalKeys((List<ReflectionInheritEntryData>)(obj.baselineBag.Slots), (List<string>)(list));
									list.Sort(StringComparer.Ordinal);
									list2 = new List<string>();
									((ReflectionInheritController)(this)).AddOriginalKeys((List<ReflectionInheritEntryData>)(reflectionInheritBagData.Slots), (List<string>)(list2));
									((ReflectionInheritController)(this)).AddOriginalKeys((List<ReflectionInheritEntryData>)(reflectionInheritBagData.Discard), (List<string>)(list2));
									list2.Sort(StringComparer.Ordinal);
									num = ((list.Count == list2.Count) ? 10 : 6);
									continue;
								default:
									obj = new <>c__DisplayClass120_0();
									obj.baselineBag = enumerator.Current;
									reflectionInheritBagData = cached.Bags.Find(obj.<MatchesCurrentBaseline>b__0);
									if (reflectionInheritBagData != null)
									{
										num = 5;
										continue;
									}
									goto IL_0189;
								case 10:
									num2 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_023d;
								case 9:
									num = (string.Equals(list[num2], list2[num2], (StringComparison)ExprUtility.Add((2018297415), (-2018297411))) ? 7 : 3);
									continue;
								case 5:
									if (reflectionInheritBagData.Unlocked == obj.baselineBag.Unlocked)
									{
										num = 2;
										continue;
									}
									goto IL_0189;
								case 3:
									return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								case 7:
									num2 += 1;
									goto IL_023d;
								case 6:
									return (byte)(0) != 0;
								case 2:
									if (reflectionInheritBagData.Slots.Count == obj.baselineBag.Slots.Count)
									{
										num = 11;
										continue;
									}
									goto IL_0189;
								case 0:
									return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								case 8:
									break;
								case 4:
									{
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_0075;
									}
									IL_023d:
									num = 8;
									continue;
									IL_0189:
									num = 0;
									continue;
								}
								if (num2 < list.Count)
								{
									num = 9;
									continue;
								}
								goto IL_00b1;
								continue;
								end_IL_0075:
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
						_ => (byte)(1) != 0, 
					};
				}
				}
			}
		}

		private void AddOriginalKeys(List<ReflectionInheritEntryData> entries, List<string> keys)
		{
			switch (0)
			{
			default:
			{
				List<ReflectionInheritEntryData>.Enumerator enumerator = entries.GetEnumerator();
				try
				{
					ReflectionInheritCardData card = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							case 3:
								keys.Add(ZString.Format((string)("{0}:{1}:{2}:{3}"), (card.OriginBagID), (card.OriginSlotIndex), (card.ChessID), (card.OriginalLevel)));
								break;
							default:
								card = enumerator.Current.Card;
								if (card != null)
								{
									num = 1;
									continue;
								}
								break;
							case 1:
								if (card.IsOriginal)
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

		private int CompareSourceInstance(ReflectionInheritEntryData left, ReflectionInheritEntryData right)
		{
			int num = 1;
			long? num6 = default;
			ReflectionInheritCardData reflectionInheritCardData = default;
			long? num3 = default;
			ReflectionInheritCardData reflectionInheritCardData2 = default;
			long? n = default;
			long? n2 = default;
			while (true)
			{
				long? num5;
				long? num2;
				long? num4;
				switch (num)
				{
				case 2:
				{
					long? num7 = num6;
					ReflectionInheritCardData card2 = right.Card;
					if (card2 == null)
					{
						reflectionInheritCardData = card2;
						num3 = num7;
						num = 4;
					}
					else
					{
						reflectionInheritCardData = card2;
						num3 = num7;
						num = 3;
					}
					break;
				}
				default:
				{
					ReflectionInheritCardData card = left.Card;
					if (card == null)
					{
						reflectionInheritCardData2 = card;
						num = 6;
					}
					else
					{
						reflectionInheritCardData2 = card;
						num = 0;
					}
					break;
				}
				case 6:
					num5 = null;
					goto IL_009e;
				case 4:
					num2 = num3;
					num4 = null;
					goto IL_00c8;
				case 0:
					num5 = reflectionInheritCardData2.ClientInstanceID;
					goto IL_009e;
				case 3:
					num2 = num3;
					num4 = reflectionInheritCardData.ClientInstanceID;
					goto IL_00c8;
				case 5:
					{
						return Nullable.Compare(n, n2);
					}
					IL_00c8:
					n2 = num4;
					n = num2;
					num = 5;
					break;
					IL_009e:
					num6 = num5;
					num = 2;
					break;
				}
			}
		}

		private int CompareBagID(ReflectionInheritBagData left, ReflectionInheritBagData right)
		{
			return left.BagID.CompareTo(right.BagID);
		}

		private int CompareSlotIndex(ReflectionInheritEntryData left, ReflectionInheritEntryData right)
		{
			return left.SlotIndex.CompareTo(right.SlotIndex);
		}

		private Dictionary<string, object> SerializeSession(ReflectionInheritSessionData state)
		{
			switch (0)
			{
			default:
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>
				{
					["maxCards"] = state.MaxCards,
					["maxScore"] = state.MaxScore,
					["scriptID"] = state.ScriptID,
					["ratingLevel"] = state.RatingLevel,
					["ratingNameTextID"] = state.RatingNameTextID,
					["commissionScriptID"] = state.CommissionScriptID
				};
				List<object> list = new List<object>();
				List<ReflectionInheritEntryData>.Enumerator enumerator = state.Sources.GetEnumerator();
				try
				{
					while (true)
					{
						IL_00d5:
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
								goto end_IL_00c2;
							}
							ReflectionInheritEntryData current = enumerator.Current;
							list.Add(((ReflectionInheritController)(this)).SerializeEntry((ReflectionInheritEntryData)(current)));
							goto IL_00d5;
							continue;
							end_IL_00c2:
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
				default:
				{
					dictionary["sources"] = list;
					List<object> list2 = new List<object>();
					List<ReflectionInheritBagData>.Enumerator enumerator2 = state.Bags.GetEnumerator();
					try
					{
						while (true)
						{
							IL_01a7:
							int num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator2.MoveNext())
									{
										goto end_IL_0182;
									}
									num = 1;
									continue;
								}
								ReflectionInheritBagData current2 = enumerator2.Current;
								list2.Add(((ReflectionInheritController)(this)).SerializeBag((ReflectionInheritBagData)(current2)));
								goto IL_01a7;
								continue;
								end_IL_0182:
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
					switch (0)
					{
					default:
						dictionary["bags"] = list2;
						return dictionary;
					}
				}
				}
			}
			}
		}

		private Dictionary<string, object> SerializeBag(ReflectionInheritBagData bag)
		{
			switch (0)
			{
			default:
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>
				{
					["bagID"] = bag.BagID,
					["name"] = bag.Name,
					["unlocked"] = bag.Unlocked,
					["isPrivilegeBag"] = bag.IsPrivilegeBag
				};
				List<object> list = new List<object>();
				List<ReflectionInheritEntryData>.Enumerator enumerator = bag.Slots.GetEnumerator();
				try
				{
					while (true)
					{
						IL_00cd:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0091;
								}
								num = 1;
								continue;
							}
							ReflectionInheritEntryData current = enumerator.Current;
							list.Add(((ReflectionInheritController)(this)).SerializeEntry((ReflectionInheritEntryData)(current)));
							goto IL_00cd;
							continue;
							end_IL_0091:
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
				default:
				{
					dictionary["slots"] = list;
					List<object> list2 = new List<object>();
					enumerator = bag.Discard.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0188:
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
									goto end_IL_0150;
								}
								ReflectionInheritEntryData current2 = enumerator.Current;
								list2.Add(((ReflectionInheritController)(this)).SerializeEntry((ReflectionInheritEntryData)(current2)));
								goto IL_0188;
								continue;
								end_IL_0150:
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
					default:
						dictionary["discard"] = list2;
						return dictionary;
					}
				}
				}
			}
			}
		}

		private Dictionary<string, object> SerializeEntry(ReflectionInheritEntryData entry)
		{
			int num = 0;
			Dictionary<string, object> dictionary4 = default;
			Dictionary<string, object> dictionary6 = default;
			object obj2 = default;
			Dictionary<string, object> dictionary = default;
			Dictionary<string, object> dictionary2 = default;
			object key = default;
			object value = default;
			while (true)
			{
				Dictionary<string, object> dictionary3;
				Dictionary<string, object> dictionary5;
				object obj;
				object obj3;
				switch (num)
				{
				case 2:
					dictionary3 = dictionary4;
					dictionary5 = dictionary6;
					obj = obj2;
					obj3 = ((ReflectionInheritController)(this)).SerializeCard((ReflectionInheritCardData)(entry.Card));
					goto IL_00df;
				case 3:
					dictionary3 = dictionary4;
					dictionary5 = dictionary6;
					obj = obj2;
					obj3 = null;
					goto IL_00df;
				case 1:
					{
						Dictionary<string, object> result = dictionary;
						dictionary2[(string)key] = value;
						return result;
					}
					IL_00df:
					value = obj3;
					key = obj;
					dictionary2 = dictionary5;
					dictionary = dictionary3;
					num = 1;
					continue;
				}
				Dictionary<string, object> dictionary7 = new Dictionary<string, object>
				{
					["entryID"] = entry.EntryID,
					["area"] = (int)entry.Area,
					["bagID"] = entry.BagID,
					["slotIndex"] = entry.SlotIndex,
					["locked"] = entry.Locked
				};
				if (entry.Card != null)
				{
					obj2 = "card";
					dictionary6 = dictionary7;
					dictionary4 = dictionary7;
					num = 2;
				}
				else
				{
					obj2 = "card";
					dictionary6 = dictionary7;
					dictionary4 = dictionary7;
					num = 3;
				}
			}
		}

		private Dictionary<string, object> SerializeCard(ReflectionInheritCardData card)
		{
			int num = 3;
			Dictionary<string, object> dictionary11 = default;
			Dictionary<string, object> dictionary13 = default;
			object obj5 = default;
			Dictionary<string, object> dictionary9 = default;
			Dictionary<string, object> dictionary8 = default;
			object key2 = default;
			object value2 = default;
			object obj2 = default;
			Dictionary<string, object> dictionary7 = default;
			Dictionary<string, object> dictionary5 = default;
			Dictionary<string, object> dictionary2 = default;
			Dictionary<string, object> dictionary3 = default;
			object key = default;
			object value = default;
			while (true)
			{
				Dictionary<string, object> dictionary10;
				Dictionary<string, object> dictionary12;
				object obj4;
				object obj6;
				Dictionary<string, object> dictionary4;
				Dictionary<string, object> dictionary6;
				object obj;
				object obj3;
				switch (num)
				{
				case 0:
					dictionary10 = dictionary11;
					dictionary12 = dictionary13;
					obj4 = obj5;
					obj6 = null;
					goto IL_021b;
				case 2:
				{
					Dictionary<string, object> dictionary15 = dictionary9;
					dictionary8[(string)key2] = value2;
					dictionary15["itemID"] = card.ItemID;
					dictionary15["chessID"] = card.ChessID;
					dictionary15["level"] = card.Level;
					dictionary15["originalLevel"] = card.OriginalLevel;
					dictionary15["rarity"] = card.Rarity;
					dictionary15["score"] = card.Score;
					dictionary15["name"] = card.Name;
					dictionary15["icon"] = card.Icon;
					dictionary15["iconStyle"] = card.IconStyle;
					dictionary15["isOriginal"] = card.IsOriginal;
					dictionary15["originBagID"] = card.OriginBagID;
					dictionary15["originSlotIndex"] = card.OriginSlotIndex;
					if (!card.UpgradeClientInstanceID.HasValue)
					{
						obj5 = "upgradeClientInstanceID";
						dictionary13 = dictionary15;
						dictionary11 = dictionary15;
						num = 0;
					}
					else
					{
						obj5 = "upgradeClientInstanceID";
						dictionary13 = dictionary15;
						dictionary11 = dictionary15;
						num = 4;
					}
					break;
				}
				default:
				{
					Dictionary<string, object> dictionary14 = new Dictionary<string, object> { ["clientInstanceID"] = card.ClientInstanceID };
					if (!card.ServerInstanceID.HasValue)
					{
						obj2 = "serverInstanceID";
						dictionary7 = dictionary14;
						dictionary5 = dictionary14;
						num = 1;
					}
					else
					{
						obj2 = "serverInstanceID";
						dictionary7 = dictionary14;
						dictionary5 = dictionary14;
						num = 6;
					}
					break;
				}
				case 4:
					dictionary10 = dictionary11;
					dictionary12 = dictionary13;
					obj4 = obj5;
					obj6 = card.UpgradeClientInstanceID.Value;
					goto IL_021b;
				case 6:
					dictionary4 = dictionary5;
					dictionary6 = dictionary7;
					obj = obj2;
					obj3 = card.ServerInstanceID.Value;
					goto IL_01e6;
				case 1:
					dictionary4 = dictionary5;
					dictionary6 = dictionary7;
					obj = obj2;
					obj3 = null;
					goto IL_01e6;
				case 5:
					{
						Dictionary<string, object> dictionary = dictionary2;
						dictionary3[(string)key] = value;
						dictionary["replacedOriginal"] = card.ReplacedOriginal;
						return dictionary;
					}
					IL_01e6:
					value2 = obj3;
					key2 = obj;
					dictionary8 = dictionary6;
					dictionary9 = dictionary4;
					num = 2;
					break;
					IL_021b:
					value = obj6;
					key = obj4;
					dictionary3 = dictionary12;
					dictionary2 = dictionary10;
					num = 5;
					break;
				}
			}
		}

		private ReflectionInheritSessionData DeserializeSession(object value)
		{
			int num = 0;
			List<object> list = default;
			Dictionary<string, object> dictionary = default;
			List<object> list2 = default;
			ReflectionInheritEntryData reflectionInheritEntryData = default;
			ReflectionInheritBagData reflectionInheritBagData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					list = ((ReflectionInheritController)(this)).ReadList((Dictionary<string, object>)(dictionary), (string)("sources"));
					list2 = ((ReflectionInheritController)(this)).ReadList((Dictionary<string, object>)(dictionary), (string)("bags"));
					if (list != null && list2 != null)
					{
						num = 1;
						break;
					}
					return null;
				default:
					dictionary = value as Dictionary<string, object>;
					if (dictionary == null)
					{
						return null;
					}
					num = 2;
					break;
				case 1:
				{
					ReflectionInheritSessionData reflectionInheritSessionData = new ReflectionInheritSessionData
					{
						MaxCards = ((ReflectionInheritController)(this)).ReadInt((Dictionary<string, object>)(dictionary), (string)("maxCards"), (0)),
						MaxScore = ((ReflectionInheritController)(this)).ReadInt((Dictionary<string, object>)(dictionary), (string)("maxScore"), (0)),
						ScriptID = ((ReflectionInheritController)(this)).ReadInt((Dictionary<string, object>)(dictionary), (string)("scriptID"), (0)),
						RatingLevel = ((ReflectionInheritController)(this)).ReadInt((Dictionary<string, object>)(dictionary), (string)("ratingLevel"), (0)),
						RatingNameTextID = ((ReflectionInheritController)(this)).ReadInt((Dictionary<string, object>)(dictionary), (string)("ratingNameTextID"), (0)),
						CommissionScriptID = ((ReflectionInheritController)(this)).ReadInt((Dictionary<string, object>)(dictionary), (string)("commissionScriptID"), (0))
					};
					List<object>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0183:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 2:
									break;
								default:
								{
									object current = enumerator.Current;
									reflectionInheritEntryData = ((ReflectionInheritController)(this)).DeserializeEntry((current));
									num = ((reflectionInheritEntryData != null) ? 2 : 3);
									continue;
								}
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_0158;
								case 3:
									return null;
								}
								reflectionInheritSessionData.Sources.Add(reflectionInheritEntryData);
								goto IL_0183;
								continue;
								end_IL_0158:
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
					default:
						enumerator = list2.GetEnumerator();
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
										if (enumerator.MoveNext())
										{
											num = 3;
											continue;
										}
										return reflectionInheritSessionData;
									case 2:
										return null;
									case 0:
										break;
									default:
									{
										object current2 = enumerator.Current;
										reflectionInheritBagData = ((ReflectionInheritController)(this)).DeserializeBag((current2));
										num = ((reflectionInheritBagData != null) ? 0 : 2);
										continue;
									}
									}
									break;
								}
								reflectionInheritSessionData.Bags.Add(reflectionInheritBagData);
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
			}
		}

		private ReflectionInheritBagData DeserializeBag(object value)
		{
			int num = 0;
			List<object> list = default;
			Dictionary<string, object> dictionary = default;
			List<object> list2 = default;
			ReflectionInheritEntryData reflectionInheritEntryData = default;
			ReflectionInheritEntryData reflectionInheritEntryData2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					list = ((ReflectionInheritController)(this)).ReadList((Dictionary<string, object>)(dictionary), (string)("slots"));
					list2 = ((ReflectionInheritController)(this)).ReadList((Dictionary<string, object>)(dictionary), (string)("discard"));
					if (list != null && list2 != null)
					{
						num = 1;
						break;
					}
					return null;
				default:
					dictionary = value as Dictionary<string, object>;
					if (dictionary == null)
					{
						return null;
					}
					num = 2;
					break;
				case 1:
				{
					ReflectionInheritBagData reflectionInheritBagData = new ReflectionInheritBagData
					{
						BagID = ((ReflectionInheritController)(this)).ReadInt((Dictionary<string, object>)(dictionary), (string)("bagID"), (-1)),
						Name = ((ReflectionInheritController)(this)).ReadString((Dictionary<string, object>)(dictionary), (string)("name")),
						Unlocked = ((ReflectionInheritController)(this)).ReadBool((Dictionary<string, object>)(dictionary), (string)("unlocked")),
						IsPrivilegeBag = ((ReflectionInheritController)(this)).ReadBool((Dictionary<string, object>)(dictionary), (string)("isPrivilegeBag"))
					};
					List<object>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0130:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 0:
									break;
								case 3:
									return null;
								case 2:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_00ed;
								default:
								{
									object current = enumerator.Current;
									reflectionInheritEntryData = ((ReflectionInheritController)(this)).DeserializeEntry((current));
									num = ((reflectionInheritEntryData == null) ? 3 : 0);
									continue;
								}
								}
								reflectionInheritBagData.Slots.Add(reflectionInheritEntryData);
								goto IL_0130;
								continue;
								end_IL_00ed:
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
					default:
						enumerator = list2.GetEnumerator();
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
									{
										object current2 = enumerator.Current;
										reflectionInheritEntryData2 = ((ReflectionInheritController)(this)).DeserializeEntry((current2));
										num = ((reflectionInheritEntryData2 == null) ? 0 : 2);
										continue;
									}
									case 0:
										return null;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 3;
											continue;
										}
										return reflectionInheritBagData;
									case 2:
										break;
									}
									break;
								}
								reflectionInheritBagData.Discard.Add(reflectionInheritEntryData2);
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
			}
		}

		private ReflectionInheritEntryData DeserializeEntry(object value)
		{
			int num = 3;
			ReflectionInheritCardData reflectionInheritCardData = default;
			object obj2 = default;
			object value2 = default;
			Dictionary<string, object> dictionary = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					reflectionInheritCardData = (ReflectionInheritCardData)obj2;
					if (value2 != null && reflectionInheritCardData == null)
					{
						return null;
					}
					num = 2;
					break;
				default:
					dictionary = value as Dictionary<string, object>;
					if (dictionary != null)
					{
						num = 4;
						break;
					}
					return null;
				case 4:
					dictionary.TryGetValue("card", out value2);
					if (value2 != null)
					{
						num = 0;
						break;
					}
					obj = null;
					goto IL_0083;
				case 0:
					obj = ((ReflectionInheritController)(this)).DeserializeCard((value2));
					goto IL_0083;
				case 2:
					{
						return new ReflectionInheritEntryData
						{
							EntryID = ((ReflectionInheritController)(this)).ReadString((Dictionary<string, object>)(dictionary), (string)("entryID")),
							Area = (ReflectionInheritArea)((ReflectionInheritController)(this)).ReadInt((Dictionary<string, object>)(dictionary), (string)("area"), (0)),
							BagID = ((ReflectionInheritController)(this)).ReadInt((Dictionary<string, object>)(dictionary), (string)("bagID"), (-1)),
							SlotIndex = ((ReflectionInheritController)(this)).ReadInt((Dictionary<string, object>)(dictionary), (string)("slotIndex"), (-1)),
							Locked = ((ReflectionInheritController)(this)).ReadBool((Dictionary<string, object>)(dictionary), (string)("locked")),
							Card = reflectionInheritCardData
						};
					}
					IL_0083:
					obj2 = obj;
					num = 1;
					break;
				}
			}
		}

		private ReflectionInheritCardData DeserializeCard(object value)
		{
			int num = 0;
			Dictionary<string, object> dictionary = default;
			while (true)
			{
				switch (num)
				{
				default:
					dictionary = value as Dictionary<string, object>;
					if (dictionary == null)
					{
						return null;
					}
					break;
				case 1:
					return new ReflectionInheritCardData
					{
						ClientInstanceID = ((ReflectionInheritController)(this)).ReadLong((Dictionary<string, object>)(dictionary), (string)("clientInstanceID"), (0)),
						ServerInstanceID = ((ReflectionInheritController)(this)).ReadNullableLong((Dictionary<string, object>)(dictionary), (string)("serverInstanceID")),
						ChessID = ((ReflectionInheritController)(this)).ReadInt((Dictionary<string, object>)(dictionary), (string)("chessID"), (ExprUtility.Multiply((-1691519837), (0)))),
						ItemID = ((ReflectionInheritController)(this)).ReadInt((Dictionary<string, object>)(dictionary), (string)("itemID"), (0)),
						Level = ((ReflectionInheritController)(this)).ReadInt((Dictionary<string, object>)(dictionary), (string)("level"), (0)),
						OriginalLevel = ((ReflectionInheritController)(this)).ReadInt((Dictionary<string, object>)(dictionary), (string)("originalLevel"), (ExprUtility.Multiply((-1691519837), (0)))),
						Rarity = ((ReflectionInheritController)(this)).ReadInt((Dictionary<string, object>)(dictionary), (string)("rarity"), (ExprUtility.Multiply((-1691519837), (0)))),
						Score = ((ReflectionInheritController)(this)).ReadInt((Dictionary<string, object>)(dictionary), (string)("score"), (ExprUtility.Multiply((-1691519837), (0)))),
						Name = ((ReflectionInheritController)(this)).ReadString((Dictionary<string, object>)(dictionary), (string)("name")),
						Icon = ((ReflectionInheritController)(this)).ReadString((Dictionary<string, object>)(dictionary), (string)("icon")),
						IconStyle = ((ReflectionInheritController)(this)).ReadInt((Dictionary<string, object>)(dictionary), (string)("iconStyle"), (0)),
						IsOriginal = ((ReflectionInheritController)(this)).ReadBool((Dictionary<string, object>)(dictionary), (string)("isOriginal")),
						OriginBagID = ((ReflectionInheritController)(this)).ReadInt((Dictionary<string, object>)(dictionary), (string)("originBagID"), (-1)),
						OriginSlotIndex = ((ReflectionInheritController)(this)).ReadInt((Dictionary<string, object>)(dictionary), (string)("originSlotIndex"), (-1)),
						UpgradeClientInstanceID = ((ReflectionInheritController)(this)).ReadNullableLong((Dictionary<string, object>)(dictionary), (string)("upgradeClientInstanceID")),
						ReplacedOriginal = ((ReflectionInheritController)(this)).ReadBool((Dictionary<string, object>)(dictionary), (string)("replacedOriginal"))
					};
				}
				num = 1;
			}
		}

		private int ReadInt(Dictionary<string, object> data, string key, int defaultValue = 0)
		{
			switch (0)
			{
			default:
			{
				if (!data.TryGetValue(key, out var value) || value == null)
				{
					return defaultValue;
				}
				try
				{
					return 0 switch
					{
						_ => Convert.ToInt32(value), 
					};
				}
				catch (Exception ex)
				{
					switch (0)
					{
					default:
					{
						Exception ex2 = ex;
						Log.Error((string)(ZString.Format((string)("[CultivationInherit][Cache] 整数字段解析失败 Key={0} Value={1} Exception={2}"), (string)(key), (value), (Exception)(ex2))));
						return defaultValue;
					}
					}
				}
			}
			}
		}

		private long ReadLong(Dictionary<string, object> data, string key, long defaultValue = 0L)
		{
			switch (0)
			{
			default:
			{
				if (!data.TryGetValue(key, out var value) || value == null)
				{
					return defaultValue;
				}
				try
				{
					return 0 switch
					{
						_ => Convert.ToInt64(value), 
					};
				}
				catch (Exception ex)
				{
					switch (0)
					{
					default:
					{
						Exception ex2 = ex;
						Log.Error((string)(ZString.Format((string)("[CultivationInherit][Cache] 长整数字段解析失败 Key={0} Value={1} Exception={2}"), (string)(key), (value), (Exception)(ex2))));
						return defaultValue;
					}
					}
				}
			}
			}
		}

		private long? ReadNullableLong(Dictionary<string, object> data, string key)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((ReflectionInheritController)(this)).ReadLong((Dictionary<string, object>)(data), (string)(key), (ExprUtility.Multiply((-1691519837), (0))));
				case 1:
					return null;
				}
				num = ((!data.TryGetValue(key, out var value) || value == null) ? 1 : 2);
			}
		}

		private bool ReadBool(Dictionary<string, object> data, string key)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					if (!data.TryGetValue(key, out var value) || value == null)
					{
						break;
					}
					try
					{
						return 0 switch
						{
							_ => Convert.ToBoolean(value), 
						};
					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
						{
							Exception ex2 = ex;
							Log.Error((string)(ZString.Format((string)("[CultivationInherit][Cache] 布尔字段解析失败 Key={0} Value={1} Exception={2}"), (string)(key), (value), (Exception)(ex2))));
							return (byte)(0) != 0;
						}
						}
					}
				}
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = 1;
			}
		}

		private string ReadString(Dictionary<string, object> data, string key)
		{
			int num = 1;
			object value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!data.TryGetValue(key, out value))
					{
						return null;
					}
					break;
				case 0:
					return value as string;
				}
				num = 0;
			}
		}

		private List<object> ReadList(Dictionary<string, object> data, string key)
		{
			int num = 0;
			object value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!data.TryGetValue(key, out value))
					{
						return null;
					}
					break;
				case 1:
					return value as List<object>;
				}
				num = 1;
			}
		}

		private bool BeginModal()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = (((ReflectionInheritController)(this)).IsBusy ? 2 : 1);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					((ReflectionInheritController)(this)).CancelDrag();
					_busy = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((ReflectionInheritController)(this)).Refresh();
					return (byte)(1) != 0;
				}
			}
		}

		private void EndModal()
		{
						goto __obf_state_289_default;
			__obf_state_289_1:
				if (!_completed)
				{
					goto __obf_state_289_2;
				}
				return;
			__obf_state_289_default:
				if (_disposed)
				{
					return;
				}
				goto __obf_state_289_1;
			__obf_state_289_2:
				_busy = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				((ReflectionInheritController)(this)).Refresh();
				return;


		}

		internal void SaveOnApplicationPause()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_disposed)
					{
						return;
					}
					break;
				case 0:
					((ReflectionInheritController)(this)).SaveCache();
					return;
				}
				num = 0;
			}
		}

		private void OnApplicationQuitting()
		{
						goto __obf_state_290_default;
			__obf_state_290_1:
				if (!_savedOnApplicationQuit)
				{
					goto __obf_state_290_0;
				}
				return;
			__obf_state_290_0:
				_savedOnApplicationQuit = ((ReflectionInheritController)(this)).SaveCache();
				return;
			__obf_state_290_default:
				if (!_disposed)
				{
					goto __obf_state_290_1;
				}
				return;


		}

		public void Dispose()
		{
						goto __obf_state_291_default;
			__obf_state_291_6:
				((ReflectionInheritController)(this)).SaveCache();
				goto IL_0042;
			__obf_state_291_2:
				if (!_completed)
				{
					goto __obf_state_291_0;
				}
				goto IL_0042;
			__obf_state_291_default:
				if (_disposed)
				{
					return;
				}
				goto __obf_state_291_4;
			__obf_state_291_0:
				if (!((ReflectionInheritController)(this)).IsCommission)
				{
					goto __obf_state_291_1;
				}
				goto IL_0042;
			__obf_state_291_4:
				_disposed = (byte)(1) != 0;
				Application.quitting -= (System.Action)(new System.Action(OnApplicationQuitting));
				Log.Info((string)(ZString.Format((string)("[CultivationInherit][Lifecycle] 释放Controller Completed={0} Busy={1} UsedCount={2} UsedScore={3} HasDiscard={4}"), ((_completed ? ((byte)1) : ((byte)0))) != 0, ((_busy ? ((byte)1) : ((byte)0))) != 0, (((ReflectionInheritController)(this)).UsedCount), (((ReflectionInheritController)(this)).UsedScore), ((((ReflectionInheritController)(this)).HasDiscard ? ((byte)1) : ((byte)0))) != 0)));
				if (!_savedOnApplicationQuit)
				{
					goto __obf_state_291_2;
				}
				goto IL_0042;
			__obf_state_291_1:
				if (_isValid)
				{
					goto __obf_state_291_6;
				}
				goto IL_0042;
			__obf_state_291_3:
				{
					ReflectionCardInheritService.UnregisterController((_playerGID), (ReflectionInheritController)(this));
					((ReflectionInheritController)(this)).CancelDrag();
					return;
				}
			IL_0042:
				goto __obf_state_291_3;


		}
	}
}
