namespace VGame.FunctionView
{
	public static class PVPSettlePresentation
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LeaveToEntranceAsync>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 0 : 6);
					ETTask eTTask = default;
					PVPArenaComponent pVPArenaComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = ((ETTask)(PVPSettlePresentation.BackToEntranceAsync((0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00f4;
						case 2:
							num2 = 4;
							continue;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f4;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							PVPArenaComponent pVPArenaComponent2 = ((Entity)(YIUIComponent.ClientScene)).PVPArenaComp();
							if (pVPArenaComponent2 == null)
							{
								pVPArenaComponent = pVPArenaComponent2;
								num2 = 2;
							}
							else
							{
								pVPArenaComponent = pVPArenaComponent2;
								num2 = 1;
							}
							continue;
						}
						case 1:
							((PVPArenaComponent)(pVPArenaComponent)).OnFinalSettlementExit();
							goto case 2;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00f4:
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
		private struct <OpenRewardTipsAsync>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PVPFinalSettlementEvent args;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 12 : 5);
					PVPArenaRewardData rewardData = default;
					PVPAwardItem pVPAwardItem = default;
					object obj2 = default;
					ETTask eTTask = default;
					Dictionary<int, int> dictionary2 = default;
					int num3 = default;
					int num4 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 10:
							if (((PVPArenaRewardData)(rewardData)).Items.Count == 0)
							{
								goto IL_0155;
							}
							num2 = 18;
							continue;
						case 1:
							if (((PVPAwardItem)(pVPAwardItem)).Count > 0)
							{
								num2 = 4;
								continue;
							}
							goto IL_009a;
						case 2:
							flag = (byte)(0) != 0;
							break;
						case 16:
							if (obj2 != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_0155;
						default:
							rewardData = args.RewardData;
							if (rewardData == null)
							{
								obj = null;
								goto IL_039d;
							}
							num2 = 6;
							continue;
						case 3:
							if (((PVPAwardItem)(pVPAwardItem)).ItemId > 0)
							{
								num2 = 1;
								continue;
							}
							goto IL_009a;
						case 17:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync((string)("ReceiveRewardTipsPanel"), (Dictionary<int, int>)(dictionary2), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_00ff;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ff;
						case 4:
							num3 = (int)((PVPAwardItem)(pVPAwardItem)).Count;
							if (!dictionary2.TryAdd(((PVPAwardItem)(pVPAwardItem)).ItemId, num3))
							{
								num2 = 8;
								continue;
							}
							goto IL_009a;
						case 9:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 13:
							num2 = ((num4 >= ((PVPArenaRewardData)(rewardData)).Items.Count) ? 14 : 0);
							continue;
						case 15:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 11:
							num4 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
							goto IL_02c7;
						case 0:
							pVPAwardItem = ((PVPArenaRewardData)(rewardData)).Items[num4];
							if (pVPAwardItem != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_009a;
						case 14:
							num2 = ((dictionary2.Count == 0) ? 2 : 17);
							continue;
						case 18:
							dictionary2 = new Dictionary<int, int>();
							num4 = 0;
							goto IL_02c7;
						case 8:
						{
							Dictionary<int, int> dictionary = dictionary2;
							int key = ((PVPAwardItem)(pVPAwardItem)).ItemId;
							dictionary[key] = ExprUtility.Add((dictionary[key]), (num3));
							goto IL_009a;
						}
						case 6:
							obj = ((PVPArenaRewardData)(rewardData)).Items;
							goto IL_039d;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0155:
							num2 = 15;
							continue;
							IL_039d:
							obj2 = obj;
							num2 = 16;
							continue;
							IL_02c7:
							num2 = 13;
							continue;
							IL_009a:
							num2 = 11;
							continue;
							IL_00ff:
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
		private struct <WaitRewardTipsClosedAsync>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					if (num != 0)
					{
						goto IL_0121;
					}
					int num2 = 4;
					goto IL_0030;
					IL_0030:
					ETTask eTTask = default;
					BasePanel basePanel = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0051;
						default:
							basePanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel((string)("ReceiveRewardTipsPanel"));
							if (basePanel == null)
							{
								goto end_IL_0030;
							}
							num2 = 2;
							continue;
						case 3:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0051;
						case 2:
							if (!((UIBase)(basePanel)).ActiveSelf)
							{
								goto end_IL_0030;
							}
							num2 = 3;
							continue;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0051:
							num2 = 1;
							continue;
						}
						goto IL_0121;
						continue;
						end_IL_0030:
						break;
					}
					goto end_IL_0024;
					IL_0121:
					num2 = 5;
					goto IL_0030;
					end_IL_0024:;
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
		private struct <WaitSettledAsync>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<PVPFinalSettlementEvent> <>t__builder;

			private int <i>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPFinalSettlementEvent settled;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							<i>5__2 = 0;
							goto IL_0071;
						case 2:
							num2 = ((<i>5__2 >= 300 || _hasSettled) ? 5 : 0);
							continue;
						case 6:
						{
							((ETTask)(eTTask)).GetResult();
							int num3 = <i>5__2;
							<i>5__2 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
							goto IL_0071;
						}
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d1;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<PVPFinalSettlementEvent>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00d1;
						case 5:
							{
								settled = _settled;
								break;
							}
							IL_0071:
							num2 = 2;
							continue;
							IL_00d1:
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
					((ETAsyncTaskMethodBuilder<PVPFinalSettlementEvent>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<PVPFinalSettlementEvent>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((settled));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<PVPFinalSettlementEvent>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public const int OpenRewardFrame = 67;

		private static PVPFinalSettlementEvent _settled;

		private static bool _hasSettled;

		public static void OnSettled(PVPFinalSettlementEvent args)
		{
			_settled = args;
			_hasSettled = (byte)(1) != 0;
		}

		public static void ClearSettled()
		{
			_hasSettled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_settled = default;
		}

		[AsyncStateMachine(typeof(<WaitSettledAsync>d__5))]
		public unsafe static ETTask<PVPFinalSettlementEvent> WaitSettledAsync()
		{
			<WaitSettledAsync>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<PVPFinalSettlementEvent>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<PVPFinalSettlementEvent>*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPSettlePresentation.<WaitSettledAsync>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<PVPFinalSettlementEvent>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenRewardTipsAsync>d__6))]
		public unsafe static ETTask<bool> OpenRewardTipsAsync(PVPFinalSettlementEvent args)
		{
			<OpenRewardTipsAsync>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.args = args;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPSettlePresentation.<OpenRewardTipsAsync>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<WaitRewardTipsClosedAsync>d__7))]
		public unsafe static ETTask WaitRewardTipsClosedAsync()
		{
			<WaitRewardTipsClosedAsync>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPSettlePresentation.<WaitRewardTipsClosedAsync>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LeaveToEntranceAsync>d__8))]
		public unsafe static ETTask LeaveToEntranceAsync()
		{
			<LeaveToEntranceAsync>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPSettlePresentation.<LeaveToEntranceAsync>d__8*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static ETTask BackToEntranceAsync(int mode = 0)
		{
			Scene clientScene = YIUIComponent.ClientScene;
			PanelOpenOptions panelOpenOptions = new PanelOpenOptions
			{
				PanelName = "PVPMainEntrancePanel"
			};
			object[] array = new object[1];
			array[0] = mode;
			panelOpenOptions.Parameters = array;
			PanelOpenOptions panelOpenOptions2 = panelOpenOptions;
			TraceRt.ViewEnter((189204155));
			ETTask result = SystemDomainChangeHelper.GotoLobbyAsync((Scene)(clientScene), (panelOpenOptions2), (string)(""));
			TraceRt.ViewExit();
			return result;
		}
	}
}
