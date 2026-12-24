namespace VGame.YIUI.BattleTopHud
{
	[PanelEvent]
	public sealed class BattleTopHudPanel : BattleTopHudPanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <BattleSettlementBrutalAsync>d__53 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Evt_OnBattleSettlementBrutal argv;

			public BattleTopHudPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleTopHudPanel battleTopHudPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 4 : 2);
							continue;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							eTTask = ((ETTask)(((Item_Round_Score)(((BattleTopHudPanelBase)(battleTopHudPanel)).u_UIItem_Round_Score)).PlayFinalBattle())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_020c;
						case 1:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((BattleTopHudPanel)(battleTopHudPanel)).PlayHideAnim())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0125;
						case 2:
							if (argv.Stage == ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 8;
								continue;
							}
							break;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_020c;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0125;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0125:
							num2 = 5;
							continue;
							IL_020c:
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

		[CompilerGenerated]
		private sealed class <DelaySetUIPos>d__9 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			float IEnumerator<float>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <DelaySetUIPos>d__9(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 4:
						return (byte)(0) != 0;
					case 1:
						<>1__state = -1;
						<>2__current = 338362722;
						<>1__state = 1;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 3:
						<>1__state = -1;
						<>2__current = 338362722;
						<>1__state = 2;
						return (byte)(1) != 0;
					default:
						num = <>1__state switch
						{
							0 => 1, 
							1 => 3, 
							2 => 0, 
							_ => 4, 
						};
						break;
					case 0:
						<>1__state = -1;
						return (byte)(0) != 0;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleTopHudPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleTopHudPanel battleTopHudPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b4;
						default:
							eTTask = ((ETTask)(((BattleTopHudPanel)(battleTopHudPanel)).PlayHideAnim())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00b4;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00b4:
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
		private struct <OnOpen>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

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
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b4;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00b4;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00b4:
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
		private struct <OnOpenTween>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleTopHudPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleTopHudPanel battleTopHudPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = ((ETTask)(((BattleTopHudPanel)(battleTopHudPanel)).PlayShowAnim())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0142;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0142;
						case 0:
							battleTopHudPanel.m_IsVisible = (byte)(0) != 0;
							((BasePanel)(battleTopHudPanel)).SetVisiblie((((byte)(0))) != 0);
							break;
						default:
							num2 = ((BattleScriptComponentViewSystem.GetBattleHudShowState((Scene)(YIUIComponent.ClientScene)) != EHudShowState.Hidden) ? 1 : 0);
							continue;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0142:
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
		private struct <OnUIChangeExecutant>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public BattleTopHudPanel <>4__this;

			public Evt_ChangeExecutant evt;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleTopHudPanel battleTopHudPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 0);
					ETTask awaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 0:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0096;
						case 2:
							awaiter = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((battleTopHudPanel.delayShowTime), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0096;
						default:
							if (((BattleTopHudPanel)(battleTopHudPanel)).ViewComponent.BattleAgainstEnded)
							{
								num2 = 2;
								continue;
							}
							break;
						case 4:
							{
								((ETTask)(awaiter)).GetResult();
								((Item_Head_Big)(((OurPlayerHeadBase)(((BattleTopHudPanelBase)(battleTopHudPanel)).u_UIOurPlayerHead)).u_UIItem_Head_Big)).ProcessChangeExecutant((evt));
								((Item_Head_Big)(((OurPlayerHeadBase)(((BattleTopHudPanelBase)(battleTopHudPanel)).u_UIEnemyPlayerHead)).u_UIItem_Head_Big)).ProcessChangeExecutant((evt));
								break;
							}
							IL_0096:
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
					Exception exception = ex;
					<>1__state = -2;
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
		private struct <OnUIPpChange>d__36 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public BattleTopHudPanel <>4__this;

			public Evt_PpChange evt;

			private int <teamId>5__2;

			private bool <mine>5__3;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleTopHudPanel battleTopHudPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					YIUI_BattleTopHudComponent yIUI_BattleTopHudComponent = default;
					ETTask awaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							<teamId>5__2 = evt.EntityTeamId;
							<mine>5__3 = <teamId>5__2 == yIUI_BattleTopHudComponent.TeamId1;
							awaiter = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((battleTopHudPanel.delayShowTime), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0057;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 0:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0057;
						default:
							yIUI_BattleTopHudComponent = ((BattleTopHudPanel)(battleTopHudPanel)).ViewComponent;
							if (!yIUI_BattleTopHudComponent.BattleAgainstEnded)
							{
								break;
							}
							num2 = 1;
							continue;
						case 4:
							{
								((ETTask)(awaiter)).GetResult();
								Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
								TraceRt.ViewEnter((161743462));
								BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
								TraceRt.ViewExit();
								BattleWorldSnapshot battleWorldSnapshot2 = battleWorldSnapshot;
								((BattleTopHudPanel)(battleTopHudPanel)).RefreshApPp((BattleWorldSnapshot)(battleWorldSnapshot2), (<teamId>5__2), ((<mine>5__3 ? ((byte)1) : ((byte)0))) != 0);
								break;
							}
							IL_0057:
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
					Exception exception = ex;
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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
		private struct <OnUIUpdateAP>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public BattleTopHudPanel <>4__this;

			public Evt_TeamApChange argv;

			private int <teamId>5__2;

			private bool <mine>5__3;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleTopHudPanel battleTopHudPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 3);
					ETTask awaiter = default;
					YIUI_BattleTopHudComponent yIUI_BattleTopHudComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 1:
							<teamId>5__2 = argv.TeamId;
							<mine>5__3 = <teamId>5__2 == yIUI_BattleTopHudComponent.TeamId1;
							awaiter = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((battleTopHudPanel.delayShowTime), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0144;
						case 4:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0144;
						default:
							yIUI_BattleTopHudComponent = ((BattleTopHudPanel)(battleTopHudPanel)).ViewComponent;
							if (!yIUI_BattleTopHudComponent.BattleAgainstEnded)
							{
								break;
							}
							num2 = 1;
							continue;
						case 0:
							{
								((ETTask)(awaiter)).GetResult();
								Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
								TraceRt.ViewEnter((ExprUtility.Multiply((-629378267), (1735807050))));
								BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
								TraceRt.ViewExit();
								BattleWorldSnapshot battleWorldSnapshot2 = battleWorldSnapshot;
								((BattleTopHudPanel)(battleTopHudPanel)).RefreshApPp((BattleWorldSnapshot)(battleWorldSnapshot2), (<teamId>5__2), ((<mine>5__3 ? ((byte)1) : ((byte)0))) != 0);
								break;
							}
							IL_0144:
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
					Exception exception = ex;
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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
		private struct <PlayHideAnim>d__63 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleTopHudPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleTopHudPanel battleTopHudPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							if (((GameObject)(battleTopHudPanel.OwnerGameObject)).activeInHierarchy)
							{
								num2 = 6;
								continue;
							}
							goto IL_0106;
						default:
							battleTopHudPanel.m_IsVisible = (byte)(0) != 0;
							if ((battleTopHudPanel.showAnimDelayHandle) != (default))
							{
								num2 = 5;
								continue;
							}
							goto IL_00c9;
						case 10:
							eTTask = ((ETTask)(((Animator)(((BattleTopHudPanelBase)(battleTopHudPanel)).u_ComBattleTopHudPanelAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_022b;
						case 6:
							if ((UnityEngine.Object)(battleTopHudPanel.OwnerCanvas) != (UnityEngine.Object)(null))
							{
								num2 = 8;
								continue;
							}
							goto IL_0106;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_022b;
						case 4:
							((BasePanel)(battleTopHudPanel)).SetVisiblie((((byte)(0))) != 0);
							break;
						case 9:
							((ETTask)(eTTask)).GetResult();
							goto IL_0106;
						case 8:
							if (((Behaviour)(battleTopHudPanel.OwnerCanvas)).enabled)
							{
								num2 = 10;
								continue;
							}
							goto IL_0106;
						case 5:
							Timing.KillCoroutines((battleTopHudPanel.showAnimDelayHandle));
							battleTopHudPanel.showAnimDelayHandle = default;
							goto IL_00c9;
						case 7:
							{
								if (!battleTopHudPanel.m_IsVisible)
								{
									num2 = 4;
									continue;
								}
								break;
							}
							IL_0106:
							num2 = 7;
							continue;
							IL_00c9:
							num2 = 0;
							continue;
							IL_022b:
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
		private struct <PlayShowAnim>d__61 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleTopHudPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleTopHudPanel battleTopHudPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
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
						default:
							battleTopHudPanel.m_IsVisible = (byte)(1) != 0;
							((BasePanel)(battleTopHudPanel)).SetVisiblie((((byte)(1))) != 0);
							((Animator)(((BattleTopHudPanelBase)(battleTopHudPanel)).u_ComBattleTopHudPanelAnimator)).Update((1913848805));
							battleTopHudPanel.showAnimDelayHandle = Timing.RunCoroutine((IEnumerator<float>)(((BattleTopHudPanel)(battleTopHudPanel)).WaitShowAnim()), (GameObject)(battleTopHudPanel.OwnerGameObject));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0150;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0150;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0150:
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

		[CompilerGenerated]
		private sealed class <WaitShowAnim>d__62 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public BattleTopHudPanel <>4__this;

			float IEnumerator<float>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <WaitShowAnim>d__62(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 5;
				int num2 = default;
				BattleTopHudPanel battleTopHudPanel = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						num = ((num2 != (1)) ? 6 : 2);
						break;
					case 6:
						return (byte)(0) != 0;
					case 3:
						((ETTask)(((Animator)(((BattleTopHudPanelBase)(battleTopHudPanel)).u_ComBattleTopHudPanelAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).Coroutine();
						goto IL_0059;
					default:
						num2 = <>1__state;
						battleTopHudPanel = <>4__this;
						num = ((num2 != 0) ? 1 : 4);
						break;
					case 2:
						<>1__state = -1;
						battleTopHudPanel.showAnimDelayHandle = default;
						if (battleTopHudPanel.m_IsVisible)
						{
							num = 3;
							break;
						}
						goto IL_0059;
					case 4:
						<>1__state = -1;
						<>2__current = Timing.WaitForSeconds((1657413863));
						<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
						return (byte)(1) != 0;
					case 0:
						{
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						IL_0059:
						num = 0;
						break;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		private UnitTokenItemGroup ourUnitItemGroup = new UnitTokenItemGroup();

		private UnitTokenItemGroup enemyUnitItemGroup = new UnitTokenItemGroup();

		private UnitBuffItemGroup ourUnitBuffItemGroup = new UnitBuffItemGroup();

		private UnitBuffItemGroup enemyUnitBuffItemGroup = new UnitBuffItemGroup();

		private int delayShowTime;

		private int settledRounds;

		private readonly List<int> myTipFeatureIds = new List<int>();

		private readonly List<int> enemyTipFeatureIds = new List<int>();

		private readonly HashSet<int> myTipAgainstWinIds = new HashSet<int>();

		private readonly HashSet<int> enemyTipAgainstWinIds = new HashSet<int>();

		private CoroutineHandle showAnimDelayHandle;

		private bool m_IsVisible = (byte)(1) != 0;

		private int GuardDelayRefreshFrameCount = 2;

		private float curGuard;

		private List<Item_BPBuff> _ourExplosionPointItemComponents = new List<Item_BPBuff>();

		private List<Item_BPBuff> _enemyExplosionPointItemComponents = new List<Item_BPBuff>();

		private YIUI_BattleTopHudComponent ViewComponent => ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_BattleTopHudComponent>();

		protected override void Initialize()
		{
			int num = 1;
			YIUI_BattleTopHudComponent yIUI_BattleTopHudComponent = default;
			int num3 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num4 = default;
			int num2 = default;
			int teamId = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Item_Round_Score)(((BattleTopHudPanelBase)(this)).u_UIItem_Round_Score)).SetRound((yIUI_BattleTopHudComponent.CurRoundNum));
					goto IL_043f;
				case 10:
					yIUI_BattleTopHudComponent = ((BattleTopHudPanel)(this)).ViewComponent;
					num3 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId;
					num4 = ((BattleWorldSnapshot)(battleWorldSnapshot)).OtherTeamOf((num3));
					if (num3 == 0 || num4 == 0)
					{
						return;
					}
					num = 2;
					break;
				case 2:
					yIUI_BattleTopHudComponent.TeamId1 = num3;
					yIUI_BattleTopHudComponent.TeamId2 = num4;
					delayShowTime = yIUI_BattleTopHudComponent.delayShowTime;
					settledRounds = ((BattleWorldSnapshot)(battleWorldSnapshot)).CurRound - (1);
					((OurPlayerHead)(((BattleTopHudPanelBase)(this)).u_UIOurPlayerHead)).SetTeam((BattleWorldSnapshot)(battleWorldSnapshot), (yIUI_BattleTopHudComponent.TeamId1), (TeamColor)(ExprUtility.Multiply((-1691519837), (0))));
					((OurPlayerHead)(((BattleTopHudPanelBase)(this)).u_UIEnemyPlayerHead)).SetTeam((BattleWorldSnapshot)(battleWorldSnapshot), (yIUI_BattleTopHudComponent.TeamId2), (TeamColor)(1));
					((UnitTokenItemGroup)(ourUnitItemGroup)).Init((RectTransform)(((BattleTopHudPanelBase)(this)).u_ComItem_NewBuffRectTransform));
					((UnitTokenItemGroup)(ourUnitItemGroup)).UpdateUnit((BattleWorldSnapshot)(battleWorldSnapshot), (yIUI_BattleTopHudComponent.TeamId1), (((BattleWorldSnapshot)(battleWorldSnapshot)).MainMemberOf((yIUI_BattleTopHudComponent.TeamId1))), (yIUI_BattleTopHudComponent.TeamId2), (((byte)(1))) != 0);
					((UnitTokenItemGroup)(enemyUnitItemGroup)).Init((RectTransform)(((BattleTopHudPanelBase)(this)).u_ComItem_NewBuffRectTransform_1));
					((UnitTokenItemGroup)(enemyUnitItemGroup)).UpdateUnit((BattleWorldSnapshot)(battleWorldSnapshot), (yIUI_BattleTopHudComponent.TeamId2), (((BattleWorldSnapshot)(battleWorldSnapshot)).MainMemberOf((yIUI_BattleTopHudComponent.TeamId2))), (yIUI_BattleTopHudComponent.TeamId1), (((byte)(0))) != 0);
					((UnitBuffItemGroup)(ourUnitBuffItemGroup)).Init((RectTransform)(((BattleTopHudPanelBase)(this)).u_ComItem_NewBuffRectTransform), (TeamColor)(0));
					((UnitBuffItemGroup)(enemyUnitBuffItemGroup)).Init((RectTransform)(((BattleTopHudPanelBase)(this)).u_ComItem_NewBuffRectTransform_1), (TeamColor)(1));
					((Item_BloodBar_Our)(((BattleTopHudPanelBase)(this)).u_UIItem_BloodBar_Our)).SetData((yIUI_BattleTopHudComponent.TeamId1), (1));
					((Item_BloodBar_Our)(((BattleTopHudPanelBase)(this)).u_UIItem_BloodBar_Enemy)).SetData((yIUI_BattleTopHudComponent.TeamId2), (2));
					((BattleTopHudPanel)(this)).RefreshGuard((BattleWorldSnapshot)(battleWorldSnapshot), (((BattleWorldSnapshot)(battleWorldSnapshot)).MainMemberOf((yIUI_BattleTopHudComponent.TeamId1))), (((byte)(1))) != 0);
					((BattleTopHudPanel)(this)).RefreshGuard((BattleWorldSnapshot)(battleWorldSnapshot), (((BattleWorldSnapshot)(battleWorldSnapshot)).MainMemberOf((yIUI_BattleTopHudComponent.TeamId2))), (((byte)(0))) != 0);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_03de;
				default:
				{
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_SwitchUI>)(new Action<Evt_SwitchUI>(OnUISwitchUI)), (((byte)(0))) != 0);
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((166221170));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot == null)
					{
						return;
					}
					num = 5;
					break;
				}
				case 8:
					((YIUI_BattleTopHudComponent)(yIUI_BattleTopHudComponent)).RegisterEvents();
					((BattleTopHudPanel)(this)).RegisterUIEvents();
					((BattleTopHudPanel)(this)).RegisterBuffTipsBtnEvents();
					((BattleTopHudPanel)(this)).InitExplosionPointComponents();
					((Item_Round_Score)(((BattleTopHudPanelBase)(this)).u_UIItem_Round_Score)).ResetScore();
					((BattleTopHudPanel)(this)).ApplyRoundScore((BattleWorldSnapshot)(battleWorldSnapshot));
					if (yIUI_BattleTopHudComponent.CurRoundNum > 0)
					{
						num = 0;
						break;
					}
					goto IL_043f;
				case 5:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount < 2)
					{
						return;
					}
					num = 10;
					break;
				case 6:
					num = ((num2 >= ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount) ? 8 : 3);
					break;
				case 7:
					num2 += 1;
					goto IL_03de;
				case 4:
					((BattleTopHudPanel)(this)).RefreshApPp((BattleWorldSnapshot)(battleWorldSnapshot), (teamId), (((teamId == yIUI_BattleTopHudComponent.TeamId1) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_003f;
				case 3:
					teamId = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num2)).TeamId;
					if (teamId != 0)
					{
						num = 4;
						break;
					}
					goto IL_003f;
				case 9:
					{
						Timing.RunCoroutine((IEnumerator<float>)(((BattleTopHudPanel)(this)).DelaySetUIPos()), (GameObject)(OwnerGameObject));
						return;
					}
					IL_043f:
					num = 9;
					break;
					IL_003f:
					num = 7;
					break;
					IL_03de:
					num = 6;
					break;
				}
			}
		}

		[IteratorStateMachine(typeof(<DelaySetUIPos>d__9))]
		private IEnumerator<float> DelaySetUIPos()
		{
			return new <DelaySetUIPos>d__9(ExprUtility.Multiply((-1691519837), (0)));
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__10))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__11))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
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
				case 4:
					m_IsVisible = (byte)(0) != 0;
					((BasePanel)(this)).SetVisiblie((((byte)(0))) != 0);
					return;
				case 1:
					if (!tweenClosing)
					{
						num = 3;
						break;
					}
					return;
				case 0:
					if (!m_IsVisible)
					{
						num = 1;
						break;
					}
					return;
				case 3:
					((ETTask)(((BattleTopHudPanel)(this)).PlayShowAnim())).Coroutine();
					return;
				default:
					((YIUI_BattleTopHudComponent)(((BattleTopHudPanel)(this)).ViewComponent)).ResetVS();
					((BattleTopHudPanel)(this)).RefreshVsWinner();
					num = ((BattleScriptComponentViewSystem.GetBattleHudShowState((Scene)(YIUIComponent.ClientScene)) == EHudShowState.Hidden) ? 4 : 0);
					break;
				}
			}
		}

		protected override void OnDisable()
		{
			((BattleTopHudPanel)(this)).HideBuffTips((((byte)(1))) != 0);
			((BattleTopHudPanel)(this)).HideBuffTips((((byte)(0))) != 0);
		}

		protected override void OnDestroy()
		{
			((YIUI_BattleTopHudComponent)(((BattleTopHudPanel)(this)).ViewComponent)).UnRegisterEvents();
			((BattleTopHudPanel)(this)).UnRegisterUIEvents();
			((BattleTopHudPanel)(this)).UnRegisterBuffTipsBtnEvents();
			((UnitTokenItemGroup)(ourUnitItemGroup)).Clear();
			((UnitBuffItemGroup)(ourUnitBuffItemGroup)).Clear();
			((UnitTokenItemGroup)(enemyUnitItemGroup)).Clear();
			((UnitBuffItemGroup)(enemyUnitBuffItemGroup)).Clear();
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__16))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RegisterBuffTipsBtnEvents()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleTopHudPanelBase)(this)).u_ComMyBuffTipsBtnPressBtn)).onClick)).AddListener((UnityAction)(new UnityAction(OnMyBuffBtnClick)));
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleTopHudPanelBase)(this)).u_ComEnemyBuffTipsBtnPressBtn)).onClick)).AddListener((UnityAction)(new UnityAction(OnEnemyBuffBtnClick)));
		}

		private void UnRegisterBuffTipsBtnEvents()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleTopHudPanelBase)(this)).u_ComMyBuffTipsBtnPressBtn)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnMyBuffBtnClick)));
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleTopHudPanelBase)(this)).u_ComEnemyBuffTipsBtnPressBtn)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnEnemyBuffBtnClick)));
		}

		private void OnMyBuffBtnClick()
		{
			((BattleTopHudPanel)(this)).ToggleBuffTips((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		private void OnEnemyBuffBtnClick()
		{
			((BattleTopHudPanel)(this)).ToggleBuffTips((((byte)(0))) != 0);
		}

		private void ToggleBuffTips(bool isMine)
		{
			int num = ((!isMine) ? 2 : 4);
			Popup_TeamFeatures popup_TeamFeatures2 = default;
			while (true)
			{
				Popup_TeamFeatures popup_TeamFeatures;
				switch (num)
				{
				case 3:
					num = ((!((UIBase)(popup_TeamFeatures2)).ActiveSelf) ? 1 : 0);
					break;
				default:
					popup_TeamFeatures = ((BattleTopHudPanelBase)(this)).u_UIEnemy_Popup_TeamFeatures;
					goto IL_007f;
				case 0:
					((BattleTopHudPanel)(this)).HideBuffTips(((isMine ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 4:
					popup_TeamFeatures = ((BattleTopHudPanelBase)(this)).u_UIMy_Popup_TeamFeatures;
					goto IL_007f;
				case 1:
					{
						((BattleTopHudPanel)(this)).ShowBuffTips(((isMine ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_007f:
					popup_TeamFeatures2 = popup_TeamFeatures;
					num = 3;
					break;
				}
			}
		}

		private unsafe void ShowBuffTips(bool isMine)
		{
			int num = (isMine ? 4 : 6);
			List<int> list = default;
			List<int> list3 = default;
			Popup_TeamFeatures popup_TeamFeatures = default;
			Popup_TeamFeatures popup_TeamFeatures2 = default;
			BattleWorldTeam battleWorldTeam = default;
			HashSet<int> hashSet2 = default;
			while (true)
			{
				Popup_TeamFeatures popup_TeamFeatures3;
				HashSet<int> hashSet3;
				List<int> list2;
				switch (num)
				{
				case 4:
					popup_TeamFeatures3 = ((BattleTopHudPanelBase)(this)).u_UIMy_Popup_TeamFeatures;
					goto IL_00c3;
				default:
					popup_TeamFeatures3 = ((BattleTopHudPanelBase)(this)).u_UIEnemy_Popup_TeamFeatures;
					goto IL_00c3;
				case 2:
					list = list3;
					if (!isMine)
					{
						num = 1;
						break;
					}
					hashSet3 = myTipAgainstWinIds;
					goto IL_00df;
				case 3:
					popup_TeamFeatures = popup_TeamFeatures2;
					if (!((BattleTopHudPanel)(this)).TryCollectBuffTips(((isMine ? ((byte)1) : ((byte)0))) != 0, out battleWorldTeam))
					{
						return;
					}
					if (isMine)
					{
						list2 = myTipFeatureIds;
						goto IL_00d1;
					}
					num = 5;
					break;
				case 5:
					list2 = enemyTipFeatureIds;
					goto IL_00d1;
				case 1:
					hashSet3 = enemyTipAgainstWinIds;
					goto IL_00df;
				case 0:
					{
						HashSet<int> hashSet = hashSet2;
						((Popup_TeamFeatures)(popup_TeamFeatures)).SetData((List<int>)(list), (HashSet<int>)(hashSet), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, ((FP)(battleWorldTeam.TotalCost)));
						((ETTask)(((Popup_TeamFeatures)(popup_TeamFeatures)).Show())).Coroutine();
						((GameObject)(((UnityEngine.Component)(((BattleTopHudPanelBase)(this)).u_ComClickableRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return;
					}
					IL_00c3:
					popup_TeamFeatures2 = popup_TeamFeatures3;
					num = 3;
					break;
					IL_00df:
					hashSet2 = hashSet3;
					num = 0;
					break;
					IL_00d1:
					list3 = list2;
					num = 2;
					break;
				}
			}
		}

		private void RefreshOpenedBuffTips()
		{
			((BattleTopHudPanel)(this)).RefreshBuffTipsData((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((BattleTopHudPanel)(this)).RefreshBuffTipsData((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private unsafe void RefreshBuffTipsData(bool isMine)
		{
			int num = ((!isMine) ? 8 : 0);
			List<int> list = default;
			List<int> list3 = default;
			BattleWorldTeam battleWorldTeam = default;
			Popup_TeamFeatures popup_TeamFeatures = default;
			Popup_TeamFeatures popup_TeamFeatures2 = default;
			HashSet<int> hashSet2 = default;
			while (true)
			{
				HashSet<int> hashSet3;
				List<int> list2;
				Popup_TeamFeatures popup_TeamFeatures3;
				switch (num)
				{
				case 5:
					hashSet3 = enemyTipAgainstWinIds;
					goto IL_0124;
				case 1:
					list = list3;
					if (!isMine)
					{
						num = 5;
						break;
					}
					hashSet3 = myTipAgainstWinIds;
					goto IL_0124;
				case 7:
					list2 = enemyTipFeatureIds;
					goto IL_0116;
				case 0:
					popup_TeamFeatures3 = ((BattleTopHudPanelBase)(this)).u_UIMy_Popup_TeamFeatures;
					goto IL_0108;
				case 4:
					if (((BattleTopHudPanel)(this)).TryCollectBuffTips(((isMine ? ((byte)1) : ((byte)0))) != 0, out battleWorldTeam))
					{
						if (isMine)
						{
							list2 = myTipFeatureIds;
							goto IL_0116;
						}
						num = 7;
						break;
					}
					num = 6;
					break;
				default:
					popup_TeamFeatures3 = ((BattleTopHudPanelBase)(this)).u_UIEnemy_Popup_TeamFeatures;
					goto IL_0108;
				case 2:
					popup_TeamFeatures = popup_TeamFeatures2;
					if (((UIBase)(popup_TeamFeatures)).ActiveSelf)
					{
						num = 4;
						break;
					}
					return;
				case 6:
					((BattleTopHudPanel)(this)).HideBuffTips(((isMine ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 3:
					{
						HashSet<int> hashSet = hashSet2;
						((Popup_TeamFeatures)(popup_TeamFeatures)).SetData((List<int>)(list), (HashSet<int>)(hashSet), (((byte)(0))) != 0, ((FP)(battleWorldTeam.TotalCost)));
						return;
					}
					IL_0116:
					list3 = list2;
					num = 1;
					break;
					IL_0124:
					hashSet2 = hashSet3;
					num = 3;
					break;
					IL_0108:
					popup_TeamFeatures2 = popup_TeamFeatures3;
					num = 2;
					break;
				}
			}
		}

		private unsafe bool TryCollectBuffTips(bool isMine, out BattleWorldTeam team)
		{
			int num = 3;
			int num4 = default;
			int num5 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			List<int> list = default;
			List<int> list2 = default;
			int num2 = default;
			YIUI_BattleTopHudComponent yIUI_BattleTopHudComponent = default;
			HashSet<int> hashSet = default;
			HashSet<int> hashSet3 = default;
			while (true)
			{
				List<int> list3;
				HashSet<int> hashSet2;
				int num3;
				switch (num)
				{
				case 7:
					list3 = enemyTipFeatureIds;
					goto IL_0198;
				case 0:
				{
					num4 = num5;
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((448574300));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					num = ((battleWorldSnapshot != null) ? 4 : 5);
					break;
				}
				case 9:
					list = list2;
					if (!isMine)
					{
						num = 8;
						break;
					}
					hashSet2 = myTipAgainstWinIds;
					goto IL_01a6;
				default:
					team = default;
					if (isMine)
					{
						list3 = myTipFeatureIds;
						goto IL_0198;
					}
					num = 7;
					break;
				case 5:
					return (byte)(0) != 0;
				case 4:
					num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamIndexOf((num4));
					num = ((num2 >= 0) ? 6 : 2);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num3 = yIUI_BattleTopHudComponent.TeamId2;
					goto IL_01b4;
				case 1:
					hashSet = hashSet3;
					list.Clear();
					((HashSet<int>)(hashSet)).Clear();
					yIUI_BattleTopHudComponent = ((BattleTopHudPanel)(this)).ViewComponent;
					if (isMine)
					{
						num3 = yIUI_BattleTopHudComponent.TeamId1;
						goto IL_01b4;
					}
					num = 10;
					break;
				case 8:
					hashSet2 = enemyTipAgainstWinIds;
					goto IL_01a6;
				case 6:
					{
						team = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num2));
						BattleTopHudHelper.CollectAgainstWinFeatures((BattleWorldSnapshot)(battleWorldSnapshot), in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref team)), (settledRounds), (List<int>)(list));
						((HashSet<int>)(hashSet)).UnionWith((IEnumerable<int>)(list));
						return list.Count > 0;
					}
					IL_01b4:
					num5 = num3;
					num = 0;
					break;
					IL_0198:
					list2 = list3;
					num = 9;
					break;
					IL_01a6:
					hashSet3 = hashSet2;
					num = 1;
					break;
				}
			}
		}

		private void HideBuffTips(bool isMine)
		{
			int num = (isMine ? 2 : 1);
			Popup_TeamFeatures popup_TeamFeatures = default;
			while (true)
			{
				Popup_TeamFeatures popup_TeamFeatures2;
				switch (num)
				{
				default:
					popup_TeamFeatures2 = ((BattleTopHudPanelBase)(this)).u_UIEnemy_Popup_TeamFeatures;
					break;
				case 2:
					popup_TeamFeatures2 = ((BattleTopHudPanelBase)(this)).u_UIMy_Popup_TeamFeatures;
					break;
				case 0:
					((ETTask)(((Popup_TeamFeatures)(popup_TeamFeatures)).Hide())).Coroutine();
					((GameObject)(((UnityEngine.Component)(((BattleTopHudPanelBase)(this)).u_ComClickableRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				popup_TeamFeatures = popup_TeamFeatures2;
				num = 0;
			}
		}

		private void RegisterUIEvents()
		{
			EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_TeamHpChange>)(new Action<Evt_TeamHpChange>(OnUIUpdateHP)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_TeamApChange>)(new Action<Evt_TeamApChange>(OnUIUpdateAP)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_ChangeExecutant>)(new Action<Evt_ChangeExecutant>(OnUIChangeExecutant)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_PpChange>)(new Action<Evt_PpChange>(OnUIPpChange)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_UnitGuardChange>)(new Action<Evt_UnitGuardChange>(OnUIUnitGuardChange)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_OnRoundStart>)(new Action<Evt_OnRoundStart>(OnUIRoundStart)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_OnRoundEnd>)(new Action<Evt_OnRoundEnd>(OnUIRoundEnd)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_RoundScoreEvent>)(new Action<Evt_RoundScoreEvent>(OnUIRoundScoreEvent)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_UI_UpdateExplosionPointIcon>)(new Action<Evt_UI_UpdateExplosionPointIcon>(OnUIUpdateExplosionPointIcon)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_OnBattleEnd>)(new Action<Evt_OnBattleEnd>(OnUIBattleEnd)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_BuffViewChangeBase>)(new Action<Evt_BuffViewChangeBase>(OnUIBuffViewChangeBase)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_AddBuffItem>)(new Action<Evt_AddBuffItem>(OnUIAddBuffItem)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_RemoveBuffItem>)(new Action<Evt_RemoveBuffItem>(OnUIRemoveBuffItem)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_TokenNumChange>)(new Action<Evt_TokenNumChange>(OnUITokenNumChange)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_TeamRebuildFinish>)(new Action<Evt_TeamRebuildFinish>(OnUITeamRebuildFinish)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_TeamSortChange>)(new Action<Evt_TeamSortChange>(OnUITeamSortChange)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_BattleAgainstEnd>)(new Action<Evt_BattleAgainstEnd>(OnUIBattleAgainstEnd)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_OnBattleSettlementBrutal>)(new Action<Evt_OnBattleSettlementBrutal>(OnUIBattleSettlementBrutal)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private void UnRegisterUIEvents()
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent == null)
					{
						return;
					}
					break;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_TeamHpChange>)(new Action<Evt_TeamHpChange>(OnUIUpdateHP)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_TeamApChange>)(new Action<Evt_TeamApChange>(OnUIUpdateAP)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_ChangeExecutant>)(new Action<Evt_ChangeExecutant>(OnUIChangeExecutant)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_PpChange>)(new Action<Evt_PpChange>(OnUIPpChange)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_UnitGuardChange>)(new Action<Evt_UnitGuardChange>(OnUIUnitGuardChange)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_OnRoundStart>)(new Action<Evt_OnRoundStart>(OnUIRoundStart)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_OnRoundEnd>)(new Action<Evt_OnRoundEnd>(OnUIRoundEnd)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_RoundScoreEvent>)(new Action<Evt_RoundScoreEvent>(OnUIRoundScoreEvent)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_UI_UpdateExplosionPointIcon>)(new Action<Evt_UI_UpdateExplosionPointIcon>(OnUIUpdateExplosionPointIcon)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_OnBattleEnd>)(new Action<Evt_OnBattleEnd>(OnUIBattleEnd)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_BuffViewChangeBase>)(new Action<Evt_BuffViewChangeBase>(OnUIBuffViewChangeBase)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_AddBuffItem>)(new Action<Evt_AddBuffItem>(OnUIAddBuffItem)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_RemoveBuffItem>)(new Action<Evt_RemoveBuffItem>(OnUIRemoveBuffItem)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_TokenNumChange>)(new Action<Evt_TokenNumChange>(OnUITokenNumChange)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_TeamRebuildFinish>)(new Action<Evt_TeamRebuildFinish>(OnUITeamRebuildFinish)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_TeamSortChange>)(new Action<Evt_TeamSortChange>(OnUITeamSortChange)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_BattleAgainstEnd>)(new Action<Evt_BattleAgainstEnd>(OnUIBattleAgainstEnd)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_OnBattleSettlementBrutal>)(new Action<Evt_OnBattleSettlementBrutal>(OnUIBattleSettlementBrutal)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_SwitchUI>)(new Action<Evt_SwitchUI>(OnUISwitchUI)));
					return;
				}
				num = 1;
			}
		}

		private void OnUIUpdateHP(Evt_TeamHpChange argv)
		{
			int num = 2;
			YIUI_BattleTopHudComponent yIUI_BattleTopHudComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (argv.TeamId == yIUI_BattleTopHudComponent.TeamId2)
					{
						num = 3;
						break;
					}
					return;
				case 3:
					((BattleTopHudPanel)(this)).PlayBloodHintAnim((((byte)(0))) != 0, (yIUI_BattleTopHudComponent.HpProgress2));
					return;
				case 1:
					((BattleTopHudPanel)(this)).PlayBloodHintAnim((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (yIUI_BattleTopHudComponent.HpProgress1));
					return;
				default:
					yIUI_BattleTopHudComponent = ((BattleTopHudPanel)(this)).ViewComponent;
					num = ((argv.TeamId == yIUI_BattleTopHudComponent.TeamId1) ? 1 : 0);
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnUIUpdateAP>d__34))]
		private void OnUIUpdateAP(Evt_TeamApChange argv)
		{
			<OnUIUpdateAP>d__34 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.argv = argv;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		[AsyncStateMachine(typeof(<OnUIChangeExecutant>d__35))]
		private void OnUIChangeExecutant(Evt_ChangeExecutant evt)
		{
			<OnUIChangeExecutant>d__35 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.evt = evt;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		[AsyncStateMachine(typeof(<OnUIPpChange>d__36))]
		private void OnUIPpChange(Evt_PpChange evt)
		{
			<OnUIPpChange>d__36 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.evt = evt;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		private void OnUIUnitGuardChange(Evt_UnitGuardChange argv)
		{
			int teamId = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num2 = default;
						goto __obf_state_934_default;
			__obf_state_934_3:
				teamId = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num2)).TeamId;
				if (teamId == 0)
				{
					return;
				}
				goto __obf_state_934_0;
			__obf_state_934_default:
				if (argv.UnitId == 0)
				{
					return;
				}
				goto __obf_state_934_2;
			__obf_state_934_1:
				num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitIndexOf((argv.UnitId));
				if (num2 < 0)
				{
					return;
				}
				goto __obf_state_934_3;
			__obf_state_934_2:
				{
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((129139005));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot == null)
					{
						return;
					}
					goto __obf_state_934_1;
				}
			__obf_state_934_0:
				((BattleTopHudPanel)(this)).RefreshGuard((BattleWorldSnapshot)(battleWorldSnapshot), (((BattleWorldSnapshot)(battleWorldSnapshot)).MainMemberOf((teamId))), (((teamId == ((BattleTopHudPanel)(this)).ViewComponent.TeamId1) ? ((byte)1) : ((byte)0))) != 0);
				return;


		}

		private void OnUIRoundStart(Evt_OnRoundStart argv)
		{
			int num = 4;
			YIUI_BattleTopHudComponent yIUI_BattleTopHudComponent = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num2 = default;
			int teamId = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					yIUI_BattleTopHudComponent = ((BattleTopHudPanel)(this)).ViewComponent;
					int curRoundNum = yIUI_BattleTopHudComponent.CurRoundNum;
					((Item_Round_Score)(((BattleTopHudPanelBase)(this)).u_UIItem_Round_Score)).SetRound((curRoundNum));
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((5992957));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						num = 0;
						break;
					}
					goto IL_0198;
				}
				case 5:
					((BattleTopHudPanel)(this)).RefreshBuffItemGroups((BattleWorldSnapshot)(battleWorldSnapshot));
					goto IL_0198;
				case 0:
					settledRounds = ((BattleWorldSnapshot)(battleWorldSnapshot)).CurRound - ExprUtility.Xor((-2097817526), (-2097817525));
					((BattleTopHudPanel)(this)).ApplyRoundScore((BattleWorldSnapshot)(battleWorldSnapshot));
					num2 = 0;
					goto IL_0173;
				case 3:
					((BattleTopHudPanel)(this)).RefreshApPp((BattleWorldSnapshot)(battleWorldSnapshot), (teamId), (((teamId == yIUI_BattleTopHudComponent.TeamId1) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_013f;
				case 2:
					num = ((num2 >= ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount) ? 5 : 7);
					break;
				case 6:
					num2 += 1;
					goto IL_0173;
				case 7:
					teamId = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num2)).TeamId;
					if (teamId != 0)
					{
						num = 3;
						break;
					}
					goto IL_013f;
				case 1:
					{
						((Item_Head_Big)(((OurPlayerHeadBase)(((BattleTopHudPanelBase)(this)).u_UIOurPlayerHead)).u_UIItem_Head_Big)).ProcessActionTag((((byte)(0))) != 0);
						((Item_Head_Big)(((OurPlayerHeadBase)(((BattleTopHudPanelBase)(this)).u_UIEnemyPlayerHead)).u_UIItem_Head_Big)).ProcessActionTag((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					IL_0198:
					num = 1;
					break;
					IL_013f:
					num = 6;
					break;
					IL_0173:
					num = 2;
					break;
				}
			}
		}

		private void OnUIRoundEnd(Evt_OnRoundEnd argv)
		{
			((BattleTopHudPanelBase)(this)).OnEventCloseTipsAction();
		}

		private void OnUIRoundScoreEvent(Evt_RoundScoreEvent argv)
		{
			int num = 1;
			YIUI_BattleTopHudComponent yIUI_BattleTopHudComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((BattleTopHudPanel)(this)).PlayRedWin();
					return;
				case 3:
					((BattleTopHudPanel)(this)).PlayBlueWin();
					return;
				case 2:
					num = ((argv.TeamId == yIUI_BattleTopHudComponent.TeamId1) ? 3 : 0);
					continue;
				}
				yIUI_BattleTopHudComponent = ((BattleTopHudPanel)(this)).ViewComponent;
				((BattleTopHudPanel)(this)).ShowTips((((byte)(1))) != 0, (argv));
				if (argv.isWinner)
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		private void OnUIUpdateExplosionPointIcon(Evt_UI_UpdateExplosionPointIcon evt)
		{
			int num = 1;
			YIUI_BattleTopHudComponent yIUI_BattleTopHudComponent = default;
			Item_BPBuff current = default;
			while (true)
			{
				switch (num)
				{
				default:
					yIUI_BattleTopHudComponent = ((BattleTopHudPanel)(this)).ViewComponent;
					if (evt.isBlueWin)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					if (!yIUI_BattleTopHudComponent.OurExplosionPointIcon.Contains(evt.icon))
					{
						num = 0;
						continue;
					}
					break;
				case 0:
				{
					yIUI_BattleTopHudComponent.OurExplosionPointIcon.Add(evt.icon);
					List<Item_BPBuff>.Enumerator enumerator = _ourExplosionPointItemComponents.GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 0:
									((Item_BPBuff)(current)).SetNum((evt.count));
									((Item_BPBuff)(current)).SetIcon((string)(evt.icon));
									((UIBase)(current)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
									return;
								case 2:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return;
								}
								current = enumerator.Current;
								if (((UIBase)(current)).ActiveSelf)
								{
									break;
								}
								num = 0;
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
				break;
			}
			num = 1;
			Item_BPBuff current2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!yIUI_BattleTopHudComponent.EnemyExplosionPointIcon.Contains(evt.icon))
					{
						num = 0;
						break;
					}
					return;
				default:
					if (!evt.isBlueWin)
					{
						num = 2;
						break;
					}
					return;
				case 0:
				{
					yIUI_BattleTopHudComponent.EnemyExplosionPointIcon.Add(evt.icon);
					List<Item_BPBuff>.Enumerator enumerator = _enemyExplosionPointItemComponents.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 2:
									((Item_BPBuff)(current2)).SetNum((evt.count));
									((Item_BPBuff)(current2)).SetIcon((string)(evt.icon));
									((UIBase)(current2)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
									return;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return;
								}
								current2 = enumerator.Current;
								if (((UIBase)(current2)).ActiveSelf)
								{
									break;
								}
								num = 2;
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

		private void OnUIBattleEnd(Evt_OnBattleEnd argv)
		{
			((BattleTopHudPanel)(this)).SetExplosionPointComponentsActive((((byte)(0))) != 0);
		}

		private void OnUIBuffViewChangeBase(Evt_BuffViewChangeBase argv)
		{
			((BattleTopHudPanel)(this)).RefreshBuff((argv.OwnerId), (argv.handler));
		}

		private void OnUIAddBuffItem(Evt_AddBuffItem argv)
		{
			((BattleTopHudPanel)(this)).RefreshBuff((argv.OwnerId), (argv.handler));
		}

		private void OnUIRemoveBuffItem(Evt_RemoveBuffItem argv)
		{
			((BattleTopHudPanel)(this)).RefreshBuff((argv.OwnerId), (argv.handler));
		}

		private void RefreshBuff(int ownerId, long handler)
		{
		}

		private void OnUITokenNumChange(Evt_TokenNumChange evt)
		{
			YIUI_BattleTopHudComponent yIUI_BattleTopHudComponent = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
						goto __obf_state_935_default;
			__obf_state_935_default:
				yIUI_BattleTopHudComponent = ((BattleTopHudPanel)(this)).ViewComponent;
				if (evt.OwnerTeamId == 0)
				{
					return;
				}
				goto __obf_state_935_1;
			__obf_state_935_1:
				{
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((ExprUtility.Xor((200675596), (148768511))));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot == null)
					{
						return;
					}
					goto __obf_state_935_2;
				}
			__obf_state_935_2:
				((BattleTopHudPanel)(this)).RefreshTokens((BattleWorldSnapshot)(battleWorldSnapshot), (((evt.OwnerTeamId == yIUI_BattleTopHudComponent.TeamId1) ? ((byte)1) : ((byte)0))) != 0);
				return;


		}

		private void OnUITeamRebuildFinish(Evt_TeamRebuildFinish argv)
		{
			int num = 3;
			YIUI_BattleTopHudComponent yIUI_BattleTopHudComponent = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((argv.TeamId != yIUI_BattleTopHudComponent.TeamId1) ? 0 : 2);
					continue;
				case 0:
					if (argv.TeamId == yIUI_BattleTopHudComponent.TeamId2)
					{
						num = 4;
						continue;
					}
					return;
				case 4:
					((BattleTopHudPanel)(this)).RefreshTeamPresent((BattleWorldSnapshot)(battleWorldSnapshot), (yIUI_BattleTopHudComponent.TeamId2), (((byte)(0))) != 0, (((byte)(0))) != 0);
					return;
				case 2:
					((BattleTopHudPanel)(this)).RefreshTeamPresent((BattleWorldSnapshot)(battleWorldSnapshot), (yIUI_BattleTopHudComponent.TeamId1), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				yIUI_BattleTopHudComponent = ((BattleTopHudPanel)(this)).ViewComponent;
				Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
				TraceRt.ViewEnter((494172716));
				BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
				TraceRt.ViewExit();
				battleWorldSnapshot = battleWorldSnapshot2;
				if (battleWorldSnapshot == null)
				{
					return;
				}
				num = 1;
			}
		}

		private void OnUITeamSortChange(Evt_TeamSortChange argv)
		{
			int num = 4;
			YIUI_BattleTopHudComponent yIUI_BattleTopHudComponent = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (argv.TeamId == yIUI_BattleTopHudComponent.TeamId2)
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					((BattleTopHudPanel)(this)).RefreshTeamPresent((BattleWorldSnapshot)(battleWorldSnapshot), (yIUI_BattleTopHudComponent.TeamId1), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(1))) != 0);
					return;
				case 2:
					((BattleTopHudPanel)(this)).RefreshTeamPresent((BattleWorldSnapshot)(battleWorldSnapshot), (yIUI_BattleTopHudComponent.TeamId2), (((byte)(0))) != 0, (((byte)(1))) != 0);
					return;
				case 0:
					num = ((argv.TeamId != yIUI_BattleTopHudComponent.TeamId1) ? 3 : 1);
					continue;
				}
				yIUI_BattleTopHudComponent = ((BattleTopHudPanel)(this)).ViewComponent;
				Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
				TraceRt.ViewEnter((2414777));
				BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
				TraceRt.ViewExit();
				battleWorldSnapshot = battleWorldSnapshot2;
				if (battleWorldSnapshot == null)
				{
					return;
				}
				num = 0;
			}
		}

		private void OnUIBattleAgainstEnd(Evt_BattleAgainstEnd argv)
		{
			int num = 2;
			int num2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int teamId = default;
			YIUI_BattleTopHudComponent yIUI_BattleTopHudComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = 0;
					goto IL_00a8;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00a8;
				case 8:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).ExecutantTeamId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00da;
				case 9:
					((BattleTopHudPanel)(this)).RefreshApPp((BattleWorldSnapshot)(battleWorldSnapshot), (teamId), (((teamId == yIUI_BattleTopHudComponent.TeamId1) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0049;
				case 6:
					teamId = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num2)).TeamId;
					if (teamId != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0049;
				case 0:
					num = ((num2 >= ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount) ? 8 : 6);
					continue;
				case 4:
					((BattleTopHudPanel)(this)).OnUIChangeExecutant((new Evt_ChangeExecutant
					{
						TeamId = ((BattleWorldSnapshot)(battleWorldSnapshot)).ExecutantTeamId
					}));
					goto IL_00da;
				case 3:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount < 2)
					{
						return;
					}
					num = 1;
					continue;
				case 7:
					{
						settledRounds = ((BattleWorldSnapshot)(battleWorldSnapshot)).CurRound;
						((BattleTopHudPanel)(this)).RefreshOpenedBuffTips();
						((BattleTopHudPanel)(this)).RefreshBuffItemGroups((BattleWorldSnapshot)(battleWorldSnapshot));
						return;
					}
					IL_00a8:
					num = 0;
					continue;
					IL_00da:
					num = 7;
					continue;
					IL_0049:
					num = 5;
					continue;
				}
				yIUI_BattleTopHudComponent = ((BattleTopHudPanel)(this)).ViewComponent;
				Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
				TraceRt.ViewEnter((ExprUtility.Xor((985311406), (967829099))));
				BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
				TraceRt.ViewExit();
				battleWorldSnapshot = battleWorldSnapshot2;
				if (battleWorldSnapshot == null)
				{
					return;
				}
				num = 3;
			}
		}

		private void RefreshBuffItemGroups(BattleWorldSnapshot snapshot)
		{
			YIUI_BattleTopHudComponent yIUI_BattleTopHudComponent = ((BattleTopHudPanel)(this)).ViewComponent;
			((UnitBuffItemGroup)(ourUnitBuffItemGroup)).UpdateUnit((BattleWorldSnapshot)(snapshot), (yIUI_BattleTopHudComponent.TeamId1), (settledRounds));
			((UnitBuffItemGroup)(enemyUnitBuffItemGroup)).UpdateUnit((BattleWorldSnapshot)(snapshot), (yIUI_BattleTopHudComponent.TeamId2), (settledRounds));
		}

		private void OnUIBattleSettlementBrutal(Evt_OnBattleSettlementBrutal argv)
		{
			((ETTask)(((BattleTopHudPanel)(this)).BattleSettlementBrutalAsync((argv)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<BattleSettlementBrutalAsync>d__53))]
		private unsafe ETTask BattleSettlementBrutalAsync(Evt_OnBattleSettlementBrutal argv)
		{
			<BattleSettlementBrutalAsync>d__53 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.argv = argv;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe void RefreshApPp(BattleWorldSnapshot snapshot, int teamId, bool isMyTeam)
		{
			if (snapshot == null || teamId == 0)
			{
				return;
			}
			int num = 4;
			BattleWorldTeam battleWorldTeam = default;
			int num6 = default;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			bool flag = default;
			int num5 = default;
			while (true)
			{
				int num7;
				switch (num)
				{
				case 0:
					num7 = 1;
					goto IL_0146;
				case 6:
					num7 = (battleWorldTeam.CanGetAttackChance ? 1 : 0);
					goto IL_0146;
				default:
					num6 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((teamId));
					if (num6 >= 0)
					{
						num = 3;
						break;
					}
					return;
				case 3:
					battleWorldTeam = ((BattleWorldSnapshot)(snapshot)).TeamAt((num6));
					num2 = ((FP*)((nint)(&battleWorldTeam.Ap)))->AsInt();
					num3 = ((FP*)((nint)(&battleWorldTeam.Pp)))->AsInt();
					num4 = ((FP*)((nint)(&battleWorldTeam.PpMax)))->AsInt();
					num = ((((BattleWorldSnapshot)(snapshot)).ExecutantTeamId == teamId) ? 0 : 6);
					break;
				case 2:
					flag = (byte)num5 != 0;
					num = ((!isMyTeam) ? 5 : 1);
					break;
				case 1:
					((Item_ActionPoint)(((BattleTopHudPanelBase)(this)).u_UIItem_ActionPoint_1)).SetApPp((num2), (num3), (num4), ((flag ? ((byte)1) : ((byte)0))) != 0, (((byte)(1))) != 0);
					return;
				case 5:
					{
						((Item_ActionPoint)(((BattleTopHudPanelBase)(this)).u_UIItem_ActionPoint_2)).SetApPp((num2), (num3), (num4), ((flag ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0);
						return;
					}
					IL_0146:
					num5 = num7;
					num = 2;
					break;
				}
			}
		}

		private void ApplyRoundScore(BattleWorldSnapshot snapshot)
		{
			int num = 5;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 6:
					if (((BattleWorldSnapshot)(snapshot)).TeamAt((0)).TeamId == ((BattleWorldSnapshot)(snapshot)).MyTeamId)
					{
						num = 4;
						break;
					}
					goto IL_00a7;
				case 1:
					num2 = 0;
					goto IL_0117;
				case 0:
					num = ((num3 == 0) ? 2 : 3);
					break;
				default:
					if (((BattleWorldSnapshot)(snapshot)).TeamCount > 0)
					{
						num = 6;
						break;
					}
					goto IL_00a7;
				case 3:
					((Item_Round_Score)(((BattleTopHudPanelBase)(this)).u_UIItem_Round_Score)).SetScore((((BattleWorldSnapshot)(snapshot)).TotalRoundScore0), (((BattleWorldSnapshot)(snapshot)).TotalRoundScore1));
					return;
				case 4:
					num2 = (((uint)((BattleWorldSnapshot)(snapshot)).MyTeamId > (uint)ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_0117;
				case 2:
					{
						((Item_Round_Score)(((BattleTopHudPanelBase)(this)).u_UIItem_Round_Score)).SetScore((((BattleWorldSnapshot)(snapshot)).TotalRoundScore1), (((BattleWorldSnapshot)(snapshot)).TotalRoundScore0));
						return;
					}
					IL_0117:
					num3 = num2;
					num = 0;
					break;
					IL_00a7:
					num = 1;
					break;
				}
			}
		}

		private void RefreshTokens(BattleWorldSnapshot snapshot, bool mine)
		{
			int num = 1;
			YIUI_BattleTopHudComponent yIUI_BattleTopHudComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((UnitTokenItemGroup)(ourUnitItemGroup)).UpdateUnit((BattleWorldSnapshot)(snapshot), (yIUI_BattleTopHudComponent.TeamId1), (((BattleWorldSnapshot)(snapshot)).MainMemberOf((yIUI_BattleTopHudComponent.TeamId1))), (yIUI_BattleTopHudComponent.TeamId2), (((byte)(1))) != 0);
					return;
				default:
					yIUI_BattleTopHudComponent = ((BattleTopHudPanel)(this)).ViewComponent;
					num = ((!mine) ? 2 : 0);
					break;
				case 2:
					((UnitTokenItemGroup)(enemyUnitItemGroup)).UpdateUnit((BattleWorldSnapshot)(snapshot), (yIUI_BattleTopHudComponent.TeamId2), (((BattleWorldSnapshot)(snapshot)).MainMemberOf((yIUI_BattleTopHudComponent.TeamId2))), (yIUI_BattleTopHudComponent.TeamId1), (((byte)(0))) != 0);
					return;
				}
			}
		}

		private void RefreshTeamPresent(BattleWorldSnapshot snapshot, int teamId, bool mine, bool withGuard)
		{
			int num = 3;
			YIUI_BattleTopHudComponent yIUI_BattleTopHudComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((OurPlayerHead)(((BattleTopHudPanelBase)(this)).u_UIOurPlayerHead)).SetTeam((BattleWorldSnapshot)(snapshot), (teamId), (TeamColor)(0));
					((UnitTokenItemGroup)(ourUnitItemGroup)).UpdateUnit((BattleWorldSnapshot)(snapshot), (teamId), (((BattleWorldSnapshot)(snapshot)).MainMemberOf((teamId))), (yIUI_BattleTopHudComponent.TeamId2), (((byte)(1))) != 0);
					((UnitBuffItemGroup)(ourUnitBuffItemGroup)).UpdateUnit((BattleWorldSnapshot)(snapshot), (teamId), (settledRounds));
					if (withGuard)
					{
						num = 1;
						break;
					}
					return;
				case 2:
					((BattleTopHudPanel)(this)).RefreshGuard((BattleWorldSnapshot)(snapshot), (((BattleWorldSnapshot)(snapshot)).MainMemberOf((teamId))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				default:
					yIUI_BattleTopHudComponent = ((BattleTopHudPanel)(this)).ViewComponent;
					num = (mine ? 0 : 4);
					break;
				case 4:
					((OurPlayerHead)(((BattleTopHudPanelBase)(this)).u_UIEnemyPlayerHead)).SetTeam((BattleWorldSnapshot)(snapshot), (teamId), (TeamColor)(1));
					((UnitTokenItemGroup)(enemyUnitItemGroup)).UpdateUnit((BattleWorldSnapshot)(snapshot), (teamId), (((BattleWorldSnapshot)(snapshot)).MainMemberOf((teamId))), (yIUI_BattleTopHudComponent.TeamId1), (((byte)(0))) != 0);
					((UnitBuffItemGroup)(enemyUnitBuffItemGroup)).UpdateUnit((BattleWorldSnapshot)(snapshot), (teamId), (settledRounds));
					if (withGuard)
					{
						num = 2;
						break;
					}
					return;
				case 1:
					((BattleTopHudPanel)(this)).RefreshGuard((BattleWorldSnapshot)(snapshot), (((BattleWorldSnapshot)(snapshot)).MainMemberOf((teamId))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
			}
		}

		private void RefreshVsWinner()
		{
			int num = 2;
			YIUI_BattleTopHudComponent yIUI_BattleTopHudComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((BattleTopHudPanel)(this)).PlayBlueWin();
					return;
				case 1:
					((BattleTopHudPanel)(this)).PlayRedWin();
					return;
				default:
					yIUI_BattleTopHudComponent = ((BattleTopHudPanel)(this)).ViewComponent;
					num = ((yIUI_BattleTopHudComponent.LastVsWinnerIdx == 0) ? 0 : 3);
					break;
				case 3:
					if (yIUI_BattleTopHudComponent.LastVsWinnerIdx == (1))
					{
						num = 1;
						break;
					}
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayShowAnim>d__61))]
		private unsafe ETTask PlayShowAnim()
		{
			<PlayShowAnim>d__61 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[IteratorStateMachine(typeof(<WaitShowAnim>d__62))]
		private IEnumerator<float> WaitShowAnim()
		{
			return new <WaitShowAnim>d__62(0)
			{
				<>4__this = this
			};
		}

		[AsyncStateMachine(typeof(<PlayHideAnim>d__63))]
		private unsafe ETTask PlayHideAnim()
		{
			<PlayHideAnim>d__63 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnUISwitchUI(Evt_SwitchUI argv)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!m_IsVisible)
					{
						num = 4;
						break;
					}
					return;
				case 4:
					if (((GameObject)(OwnerGameObject)).activeInHierarchy)
					{
						num = 3;
						break;
					}
					return;
				default:
					num = ((!argv.bOpen) ? 2 : 1);
					break;
				case 2:
					((ETTask)(((BattleTopHudPanel)(this)).PlayHideAnim())).Coroutine();
					return;
				case 3:
					((ETTask)(((BattleTopHudPanel)(this)).PlayShowAnim())).Coroutine();
					return;
				}
			}
		}

		private void PlayBlueWin()
		{
		}

		private void PlayRedWin()
		{
		}

		protected override void OnEventCloseTipsAction()
		{
			((GameObject)(((UnityEngine.Component)(((BattleTopHudPanelBase)(this)).u_ComClickableRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((BattleTopHudPanel)(this)).HideBuffTips((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((BattleTopHudPanel)(this)).HideBuffTips((((byte)(0))) != 0);
		}

		protected override void OnEventOurHeadDetailAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<TeamInfoDetailPanel, int, int>((0), (0), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}

		protected override void OnEventEnemyHeadDetailAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<TeamInfoDetailPanel, int, int>((1), (0), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}

		private unsafe void RefreshGuard(BattleWorldSnapshot snapshot, int logicId, bool isMyTeam)
		{
			if (snapshot == null || logicId == 0)
			{
				return;
			}
			int num = 0;
			float num2 = default;
			float num5 = default;
			int num4 = default;
			int num7 = default;
			int num3 = default;
			while (true)
			{
				float num6;
				switch (num)
				{
				case 4:
					num2 = (curGuard = num5);
					num = ((!isMyTeam) ? 3 : 2);
					break;
				case 1:
				{
					BattleWorldUnit battleWorldUnit = ((BattleWorldSnapshot)(snapshot)).UnitAt((num4));
					num7 = ((FP*)((nint)(&battleWorldUnit.Guard)))->AsInt();
					num3 = ((FP*)((nint)(&battleWorldUnit.GuardMax)))->AsInt();
					if (num3 == 0)
					{
						num6 = 1913848805;
						goto IL_0124;
					}
					num = 5;
					break;
				}
				case 5:
					num6 = (float)num7 / (float)num3;
					goto IL_0124;
				default:
					num4 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((logicId));
					if (num4 < 0)
					{
						return;
					}
					num = 1;
					break;
				case 2:
					((Item_BloodBar_Our)(((BattleTopHudPanelBase)(this)).u_UIItem_BloodBar_Our)).SetShield((num2), (curGuard), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (num3), (logicId));
					return;
				case 3:
					{
						((Item_BloodBar_Our)(((BattleTopHudPanelBase)(this)).u_UIItem_BloodBar_Enemy)).SetShield((num2), (curGuard), (((byte)(1))) != 0, (num3), (logicId));
						return;
					}
					IL_0124:
					num5 = num6;
					num = 4;
					break;
				}
			}
		}

		private void PlayBloodHintAnim(bool isMyTeam, float progress)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Item_BloodBar_Our)(((BattleTopHudPanelBase)(this)).u_UIItem_BloodBar_Our)).SetHpProgress((progress), (((byte)(1))) != 0);
					return;
				case 0:
					((Item_BloodBar_Our)(((BattleTopHudPanelBase)(this)).u_UIItem_BloodBar_Enemy)).SetHpProgress((progress), (((byte)(1))) != 0);
					return;
				}
				if (progress > 1908845755)
				{
					progress = 1908845755;
				}
				num = (isMyTeam ? 1 : 0);
			}
		}

		private void InitExplosionPointComponents()
		{
			_ourExplosionPointItemComponents = new List<Item_BPBuff>();
			_enemyExplosionPointItemComponents = new List<Item_BPBuff>();
			((BattleTopHudPanel)(this)).SetExplosionPointComponentsActive((((byte)(0))) != 0);
		}

		private void SetExplosionPointComponentsActive(bool active)
		{
			switch (0)
			{
			default:
			{
				List<Item_BPBuff>.Enumerator enumerator = _ourExplosionPointItemComponents.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0040:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_002e;
								}
								num = 1;
								continue;
							}
							((UIBase)(enumerator.Current)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
							goto IL_0040;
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
				switch (0)
				{
				default:
					enumerator = _enemyExplosionPointItemComponents.GetEnumerator();
					try
					{
						while (true)
						{
							int num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								}
								break;
							}
							((UIBase)(enumerator.Current)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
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

		private void OnClickBrustPoint()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((BattleTopHudPanel)(this)).HideTips();
					return;
				default:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlayBtnClick();
					num = ((!((BattleTopHudPanel)(this)).ViewComponent.BShowTips) ? 1 : 0);
					break;
				case 1:
					((BattleTopHudPanel)(this)).ShowTips((((byte)(0))) != 0, (default));
					return;
				}
			}
		}

		private void ShowTips(bool isAuto, Evt_RoundScoreEvent argv)
		{
			int num = 4;
			YIUI_BattleTopHudComponent yIUI_BattleTopHudComponent = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					_ = yIUI_BattleTopHudComponent.EnemyExplosionPointIcon.Count;
					return;
				case 2:
					((GameObject)(((UnityEngine.Component)(((BattleTopHudPanelBase)(this)).u_ComClickableRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					if (yIUI_BattleTopHudComponent.IsTeam1Win)
					{
						num = (isAuto ? 5 : 7);
					}
					else
					{
						num = ((!isAuto) ? 1 : 6);
					}
					continue;
				case 1:
					_ = yIUI_BattleTopHudComponent.EnemyExplosionPointIcon.Count;
					return;
				case 7:
					_ = yIUI_BattleTopHudComponent.OurExplosionPointIcon.Count;
					return;
				case 3:
					yIUI_BattleTopHudComponent = ((BattleTopHudPanel)(this)).ViewComponent;
					if (BattleTopHudHelper.HasSceneRoundFeature((BattleWorldSnapshot)(battleWorldSnapshot)))
					{
						num = 0;
						continue;
					}
					goto IL_006f;
				case 0:
					yIUI_BattleTopHudComponent.BShowTips = (byte)(1) != 0;
					goto IL_006f;
				case 5:
					{
						_ = yIUI_BattleTopHudComponent.OurExplosionPointIcon.Count;
						return;
					}
					IL_006f:
					num = 2;
					continue;
				}
				Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
				TraceRt.ViewEnter((536311681));
				BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
				TraceRt.ViewExit();
				battleWorldSnapshot = battleWorldSnapshot2;
				if (battleWorldSnapshot == null)
				{
					return;
				}
				num = 3;
			}
		}

		private void HideTips()
		{
			((BattleTopHudPanel)(this)).ViewComponent.BShowTips = (byte)(0) != 0;
		}
	}
}
