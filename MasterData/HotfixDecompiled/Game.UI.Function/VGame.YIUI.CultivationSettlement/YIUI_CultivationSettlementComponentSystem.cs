namespace VGame.YIUI.CultivationSettlement
{
	[FriendOf(typeof(YIUI_CultivationSettlementComponent))]
	public static class YIUI_CultivationSettlementComponentSystem
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayPendingBgShow>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public YIUI_CultivationSettlementComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = ((ETTask)(((YIUI_CultivationSettlementComponent)(self)).BgShowAction())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0091;
						default:
							if (!((YIUI_CultivationSettlementComponent)(self)).BgShowPending)
							{
								break;
							}
							num2 = 2;
							continue;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0091;
						case 6:
							Log.Error((string)("[CultivationSettlement][Bridge] 背景显示动画未注册，无法播放"));
							break;
						case 2:
							((YIUI_CultivationSettlementComponent)(self)).BgShowPending = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
							num2 = ((((YIUI_CultivationSettlementComponent)(self)).BgShowAction == null) ? 6 : 4);
							continue;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0091:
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
		private struct <PlayPendingCloseTween>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public YIUI_CultivationSettlementComponent self;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					Func<ETTask> func2 = default;
					Func<ETTask> func = default;
					List<ETTask> list = default;
					if (num != 0)
					{
						int num2 = 3;
						object obj2 = default;
						object obj = default;
						while (true)
						{
							object obj3;
							object obj4;
							switch (num2)
							{
							case 4:
								obj3 = ((YIUI_CultivationSettlementComponent)(self)).BtnHideAction;
								goto IL_01ea;
							case 7:
								obj4 = ((YIUI_CultivationSettlementComponent)(self)).SwitchOutAction;
								goto IL_01dc;
							case 0:
								break;
							case 6:
								func2 = (Func<ETTask>)obj2;
								if (!((YIUI_CultivationSettlementComponent)(self)).BtnHidePending)
								{
									obj3 = null;
									goto IL_01ea;
								}
								num2 = 4;
								continue;
							case 8:
								Log.Error((string)("[CultivationSettlement][Bridge] 标题切换退场动画未注册，无法播放"));
								goto IL_006f;
							case 1:
								if (((YIUI_CultivationSettlementComponent)(self)).BtnHidePending && func == null)
								{
									num2 = 2;
									continue;
								}
								goto IL_010d;
							default:
								if (((YIUI_CultivationSettlementComponent)(self)).SwitchOutPending)
								{
									num2 = 7;
									continue;
								}
								obj4 = null;
								goto IL_01dc;
							case 2:
								Log.Error((string)("[CultivationSettlement][Bridge] 按钮隐藏动画未注册，无法播放"));
								goto IL_010d;
							case 5:
								{
									func = (Func<ETTask>)obj;
									if (((YIUI_CultivationSettlementComponent)(self)).SwitchOutPending && func2 == null)
									{
										num2 = 8;
										continue;
									}
									goto IL_006f;
								}
								IL_006f:
								num2 = 1;
								continue;
								IL_01ea:
								obj = obj3;
								num2 = 5;
								continue;
								IL_01dc:
								obj2 = obj4;
								num2 = 6;
								continue;
								IL_010d:
								num2 = 0;
								continue;
							}
							break;
						}
						((YIUI_CultivationSettlementComponent)(self)).SwitchOutPending = (((byte)(0))) != 0;
						((YIUI_CultivationSettlementComponent)(self)).BtnHidePending = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
						<__taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2;
						if (num != 0)
						{
							if (func2 == null)
							{
								goto IL_024e;
							}
							num2 = 1;
						}
						else
						{
							num2 = 4;
						}
						goto IL_0202;
						IL_024e:
						if (func != null)
						{
							num2 = 2;
							goto IL_0202;
						}
						goto IL_030d;
						IL_030d:
						num2 = 0;
						goto IL_0202;
						IL_0295:
						list.Add(func());
						goto IL_030d;
						IL_0202:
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
							case 2:
								goto IL_0295;
							case 4:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_023a;
							case 0:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_023a;
							case 5:
								{
									((ETTask)(eTTask)).GetResult();
									goto end_IL_01f9;
								}
								IL_023a:
								num2 = 5;
								continue;
							}
							break;
						}
						list.Add(func2());
						goto IL_024e;
						end_IL_01f9:;
					}
					finally
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_035e;
								}
								break;
							case 0:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_035e:
							num2 = 0;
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
					<__taskList>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<__taskList>5__2 = default;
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

		public static void SetSequence(this YIUI_CultivationSettlementComponent self, CommandSequence commandSequence)
		{
			((YIUI_CultivationSettlementComponent)(self)).Sequence = (CommandSequence)(commandSequence);
		}

		public static void ExecuteSequence(this YIUI_CultivationSettlementComponent self)
		{
			int num = 1;
			CommandSequence commandSequence = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((CommandSequence)(commandSequence)).Execute();
					return;
				}
				CommandSequence commandSequence2 = ((YIUI_CultivationSettlementComponent)(self)).Sequence;
				if (commandSequence2 == null)
				{
					commandSequence = commandSequence2;
					num = 0;
				}
				else
				{
					commandSequence = commandSequence2;
					num = 2;
				}
			}
		}

		public static MemoryCardDetailData GetDetailsData(this YIUI_CultivationSettlementComponent self)
		{
			return ((YIUI_CultivationSettlementComponent)(self)).DetailData;
		}

		public static void SetDetailsData(this YIUI_CultivationSettlementComponent self, MemoryCardDetailData detailData)
		{
			((YIUI_CultivationSettlementComponent)(self)).DetailData = (MemoryCardDetailData)(detailData);
		}

		public static void SetBgShowAction(this YIUI_CultivationSettlementComponent self, Func<ETTask> bgShowAction)
		{
			((YIUI_CultivationSettlementComponent)(self)).BgShowAction = (Func<ETTask>)(bgShowAction);
			((YIUI_CultivationSettlementComponent)(self)).BgShowPending = (((byte)(0))) != 0;
		}

		public static void MarkBgShowPending(this YIUI_CultivationSettlementComponent self)
		{
			((YIUI_CultivationSettlementComponent)(self)).BgShowPending = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
		}

		[AsyncStateMachine(typeof(<PlayPendingBgShow>d__6))]
		public unsafe static ETTask PlayPendingBgShow(this YIUI_CultivationSettlementComponent self)
		{
			<PlayPendingBgShow>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void SetSwitchOutAction(this YIUI_CultivationSettlementComponent self, Func<ETTask> switchOutAction)
		{
			((YIUI_CultivationSettlementComponent)(self)).SwitchOutAction = (Func<ETTask>)(switchOutAction);
			((YIUI_CultivationSettlementComponent)(self)).SwitchOutPending = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
		}

		public static void MarkSwitchOutPending(this YIUI_CultivationSettlementComponent self)
		{
			((YIUI_CultivationSettlementComponent)(self)).SwitchOutPending = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
		}

		public static void SetBtnHideAction(this YIUI_CultivationSettlementComponent self, Func<ETTask> btnHideAction)
		{
			((YIUI_CultivationSettlementComponent)(self)).BtnHideAction = (Func<ETTask>)(btnHideAction);
			((YIUI_CultivationSettlementComponent)(self)).BtnHidePending = (((byte)(0))) != 0;
		}

		public static void MarkBtnHidePending(this YIUI_CultivationSettlementComponent self)
		{
			((YIUI_CultivationSettlementComponent)(self)).BtnHidePending = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
		}

		[AsyncStateMachine(typeof(<PlayPendingCloseTween>d__11))]
		public unsafe static ETTask PlayPendingCloseTween(this YIUI_CultivationSettlementComponent self)
		{
			<PlayPendingCloseTween>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
