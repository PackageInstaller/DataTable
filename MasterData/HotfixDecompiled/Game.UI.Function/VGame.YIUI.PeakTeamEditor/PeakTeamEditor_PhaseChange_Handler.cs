namespace VGame.YIUI.PeakTeamEditor
{
	[Event(SceneType.Client)]
	public class PeakTeamEditor_PhaseChange_Handler : AAsyncEvent<PVPShowPanelArenaPhaseChangeEvent>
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
					int num2 = ((num == 0) ? 15 : 13);
					PeakTeamEditorPanel peakTeamEditorPanel = default;
					ETTask eTTask = default;
					EPVPArenaPhase toPhase = default;
					YIUI_PeakTeamEditorComponent yIUI_PeakTeamEditorComponent2 = default;
					int num4 = default;
					while (true)
					{
						int num3;
						switch (num2)
						{
						case 7:
							((PeakTeamEditorPanel)(peakTeamEditorPanel)).RefreshAll();
							goto end_IL_0030;
						case 14:
							((PeakTeamEditorPanel)(peakTeamEditorPanel)).RefreshAll();
							goto end_IL_0030;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_02ae;
						case 10:
							if (toPhase == (EPVPArenaPhase)(12))
							{
								goto IL_034f;
							}
							goto end_IL_0030;
						case 11:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							toPhase = args.ToPhase;
							switch (toPhase)
							{
							case EPVPArenaPhase.CoreBoxMain:
								num2 = 12;
								continue;
							case EPVPArenaPhase.None:
								num2 = 1;
								continue;
							case EPVPArenaPhase.Battle:
								num2 = 8;
								continue;
							default:
								num2 = 10;
								continue;
							case EPVPArenaPhase.Matching:
							case EPVPArenaPhase.PreBattle:
								break;
							case EPVPArenaPhase.ShowEntry:
							case EPVPArenaPhase.PlayEntryAnim:
							case EPVPArenaPhase.CoreBoxSelect:
							case EPVPArenaPhase.CharacterSelect:
								goto end_IL_0030;
							}
							goto IL_034f;
						case 1:
							((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<PeakTeamEditorPanel>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0)))).Coroutine();
							goto end_IL_0030;
						case 5:
							num3 = ((yIUI_PeakTeamEditorComponent2.PeakType == (PeakType)2) ? 1 : 0);
							break;
						case 8:
							num2 = ((ExprUtility.Xor((-2097817526), (-2097817525)) == 0) ? 2 : 14);
							continue;
						case 0:
							((PeakTeamEditorPanel)(peakTeamEditorPanel)).RefreshAll();
							goto end_IL_0030;
						case 16:
							((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<PeakTeamEditorPanel>((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0)))).Coroutine();
							goto end_IL_0030;
						case 12:
						{
							YIUI_PeakTeamEditorComponent yIUI_PeakTeamEditorComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PeakTeamEditorComponent>();
							if (yIUI_PeakTeamEditorComponent == null)
							{
								yIUI_PeakTeamEditorComponent2 = yIUI_PeakTeamEditorComponent;
								num2 = 9;
							}
							else
							{
								yIUI_PeakTeamEditorComponent2 = yIUI_PeakTeamEditorComponent;
								num2 = 5;
							}
							continue;
						}
						case 2:
							((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<PeakTeamEditorPanel>((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0)))).Coroutine();
							goto end_IL_0030;
						case 3:
							num2 = ((num4 == 0) ? 16 : 0);
							continue;
						case 6:
							((ETTask)(eTTask)).GetResult();
							peakTeamEditorPanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<PeakTeamEditorPanel>();
							if (peakTeamEditorPanel != null)
							{
								num2 = 4;
								continue;
							}
							goto end_IL_0030;
						case 9:
							num3 = 0;
							break;
						case 15:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_02ae;
							}
							IL_034f:
							num2 = 7;
							continue;
							IL_02ae:
							num2 = 6;
							continue;
						}
						num4 = num3;
						num2 = 3;
						continue;
						end_IL_0030:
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
