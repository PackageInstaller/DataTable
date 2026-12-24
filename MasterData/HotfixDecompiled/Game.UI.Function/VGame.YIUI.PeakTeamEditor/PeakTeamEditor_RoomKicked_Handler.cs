namespace VGame.YIUI.PeakTeamEditor
{
	[Event(SceneType.Client)]
	public class PeakTeamEditor_RoomKicked_Handler : AAsyncEvent<PVPRoomKickedEvent>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__1 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 6 : 2);
					YIUI_PeakTeamEditorComponent yIUI_PeakTeamEditorComponent2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							int num3 = ExprUtility.Multiply((-1691519837), (0));
							int num4 = 0;
							TraceRt.ViewEnter((128625654));
							UIHelper.ShowTips((string)("你已被房主移出房间"), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							YIUI_PeakTeamEditorComponent yIUI_PeakTeamEditorComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PeakTeamEditorComponent>();
							if (yIUI_PeakTeamEditorComponent == null)
							{
								yIUI_PeakTeamEditorComponent2 = yIUI_PeakTeamEditorComponent;
								num2 = 5;
							}
							else
							{
								yIUI_PeakTeamEditorComponent2 = yIUI_PeakTeamEditorComponent;
								num2 = 1;
							}
							continue;
						}
						case 1:
							((YIUI_PeakTeamEditorComponent)(yIUI_PeakTeamEditorComponent2)).ClearSelectedTeam();
							goto case 5;
						case 3:
							eTTask = ((ETTask)(PVPSettlePresentation.BackToEntranceAsync((1)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_011a;
						case 5:
							num2 = 3;
							continue;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011a;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_011a:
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

		private const string RoomKickedTip = "你已被房主移出房间";

		[AsyncStateMachine(typeof(<Run>d__1))]
		protected unsafe override ETTask Run(Scene scene, PVPRoomKickedEvent args)
		{
			<Run>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
