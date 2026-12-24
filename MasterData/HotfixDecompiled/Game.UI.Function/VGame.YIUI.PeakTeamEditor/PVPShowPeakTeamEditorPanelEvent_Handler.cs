namespace VGame.YIUI.PeakTeamEditor
{
	[Event(SceneType.Client)]
	public class PVPShowPeakTeamEditorPanelEvent_Handler : AAsyncEvent<PVPShowPeakTeamEditorPanelEvent>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPShowPeakTeamEditorPanelEvent args;

			public Scene scene;

			private PeakType <peakType>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 11 : 14);
					ETTask eTTask = default;
					YIUI_PeakTeamEditorComponent yIUI_PeakTeamEditorComponent = default;
					ETTask<PeakPrepareStatus> eTTask2 = default;
					PeakTeamEditorPanel peakTeamEditorPanel = default;
					PeakPrepareStatus peakPrepareStatus = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0304;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 9 : 1);
							continue;
						case 1:
							if (Enum.IsDefined(typeof(PeakType), args.Mode))
							{
								num2 = 8;
								continue;
							}
							break;
						case 8:
							<peakType>5__2 = (PeakType)args.Mode;
							yIUI_PeakTeamEditorComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PeakTeamEditorComponent>();
							if (yIUI_PeakTeamEditorComponent.Busy)
							{
								break;
							}
							num2 = 15;
							continue;
						case 11:
							eTTask2 = (ETTask<PeakPrepareStatus>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00df;
						case 10:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							if (((UIBase)(peakTeamEditorPanel)).ActiveSelf)
							{
								num2 = 6;
								continue;
							}
							goto IL_0116;
						case 6:
						{
							((PeakTeamEditorPanel)(peakTeamEditorPanel)).RefreshAll();
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene = this.scene;
							Evt_NewbieGuideTrigger evt_NewbieGuideTrigger = new Evt_NewbieGuideTrigger
							{
								Type = (EGuideTriggerType)2,
								Args = GuideTriggerArgs.ForUIOpenTweenFinished((string)("PeakTeamEditorPanel"), (string)("PeakTeamEditor")),
								TriggerAliveChecker = IsPeakTeamEditorPanelAlive
							};
							TraceRt.ViewEnter((509372465));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_NewbieGuideTrigger));
							TraceRt.ViewExit();
							DisplayUtility.PauseMainInterfaceCutscene();
							break;
						}
						case 3:
							if (peakPrepareStatus == (PeakPrepareStatus)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 4;
								continue;
							}
							break;
						case 5:
							peakPrepareStatus = ((ETTask<PeakPrepareStatus>)(eTTask2)).GetResult();
							num2 = ((peakPrepareStatus != PeakPrepareStatus.Success) ? 3 : 0);
							continue;
						case 0:
							peakTeamEditorPanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<PeakTeamEditorPanel>();
							if (peakTeamEditorPanel != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_0116;
						case 4:
						{
							string text = Lang.GetText((302092), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							int num3 = 0;
							int num4 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((ExprUtility.Xor((-1375221059), (-1104520489))));
							UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							break;
						}
						case 15:
							eTTask2 = ((ETTask<PeakPrepareStatus>)(((YIUI_PeakTeamEditorComponent)(yIUI_PeakTeamEditorComponent)).PreparePeakTeamEditorAsync((PeakType)((int)<peakType>5__2)))).GetAwaiter();
							if (!((ETTask<PeakPrepareStatus>)(eTTask2)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_00df;
						case 12:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 7:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PeakTeamEditorPanel, PeakType>((PeakType)((int)<peakType>5__2), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_0304;
						case 13:
							{
								((ETTask)(eTTask)).GetResult();
								DisplayUtility.PauseMainInterfaceCutscene();
								break;
							}
							IL_00df:
							num2 = 5;
							continue;
							IL_0304:
							num2 = 13;
							continue;
							IL_0116:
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
		protected unsafe override ETTask Run(Scene scene, PVPShowPeakTeamEditorPanelEvent args)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.args = args;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool IsPeakTeamEditorPanelAlive()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened((string)("PeakTeamEditorPanel"), (((byte)(1))) != 0);
				case 2:
					return (byte)(0) != 0;
				}
				num = ((YIUIFramework.Singleton<PanelMgr>.Inst == null) ? 2 : 1);
			}
		}
	}
}
