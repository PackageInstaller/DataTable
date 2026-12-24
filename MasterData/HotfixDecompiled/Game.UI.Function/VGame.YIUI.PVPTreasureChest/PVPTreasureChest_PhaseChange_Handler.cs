namespace VGame.YIUI.PVPTreasureChest
{
	[Event(SceneType.Client)]
	public class PVPTreasureChest_PhaseChange_Handler : AAsyncEvent<PVPShowPanelArenaPhaseChangeEvent>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPShowPanelArenaPhaseChangeEvent args;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 1 : 10);
					ETTask eTTask = default;
					EPVPArenaPhase toPhase = default;
					PVPTreasureChestPanel pVPTreasureChestPanel = default;
					PVPTreasureChestPanel pVPTreasureChestPanel3 = default;
					while (true)
					{
						switch (num2)
						{
						case 16:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 9 : 15);
							continue;
						case 14:
							if ((uint)(toPhase - 6) <= (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 18;
								continue;
							}
							break;
						case 0:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							break;
						case 15:
							toPhase = args.ToPhase;
							num2 = ((toPhase == (EPVPArenaPhase)5) ? 17 : 14);
							continue;
						case 18:
						{
							PVPTreasureChestPanel pVPTreasureChestPanel2 = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<PVPTreasureChestPanel>();
							if (pVPTreasureChestPanel2 == null)
							{
								pVPTreasureChestPanel = pVPTreasureChestPanel2;
								num2 = 12;
							}
							else
							{
								pVPTreasureChestPanel = pVPTreasureChestPanel2;
								num2 = 4;
							}
							continue;
						}
						case 3:
							eTTask = ((ETTask)(PVPTreasureChestPanel.OpenHubAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0085;
						case 7:
						{
							PVPTreasureChestPanel pVPTreasureChestPanel4 = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<PVPTreasureChestPanel>();
							if (pVPTreasureChestPanel4 == null)
							{
								pVPTreasureChestPanel3 = pVPTreasureChestPanel4;
								num2 = 5;
							}
							else
							{
								pVPTreasureChestPanel3 = pVPTreasureChestPanel4;
								num2 = 13;
							}
							continue;
						}
						case 6:
							num2 = ((args.FromPhase == (EPVPArenaPhase)3) ? 8 : 3);
							continue;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0085;
						case 13:
							((PVPTreasureChestPanel)(pVPTreasureChestPanel3)).RefreshMatchUi();
							break;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ef;
						case 2:
							((ETTask)(eTTask)).GetResult();
							break;
						case 11:
							((ETTask)(eTTask)).GetResult();
							break;
						case 8:
							eTTask = ((ETTask)(PVPTreasureChestPanel.OpenPvpShopAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 16;
								continue;
							}
							goto IL_01ef;
						case 4:
							((PVPTreasureChestPanel)(pVPTreasureChestPanel)).RefreshMatchUi();
							break;
						case 12:
							break;
						case 17:
							{
								num2 = ((args.FromPhase == (EPVPArenaPhase)6) ? 7 : 6);
								continue;
							}
							IL_0085:
							num2 = 2;
							continue;
							IL_01ef:
							num2 = 11;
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

		[AsyncStateMachine(typeof(<Run>d__0))]
		protected unsafe override ETTask Run(Scene scene, PVPShowPanelArenaPhaseChangeEvent args)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.args = args;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
