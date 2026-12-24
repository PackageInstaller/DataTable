namespace VGame.YIUI
{
	[Event(SceneType.Client)]
	public class SwitchCultivationStageFailedEvent : AAsyncEvent<Evt_SwitchCultivationStageFailed>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<Run>b__0_0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Func<ETTask> closeAction;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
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
								goto IL_0134;
							default:
							{
								((ETTask)(closeAction())).Coroutine();
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene clientScene = YIUIComponent.ClientScene;
								TraceRt.ViewEnter((93899265));
								ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (default));
								TraceRt.ViewExit();
								eTTask = ((ETTask)(eTTask2)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_0134;
							}
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0134:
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

			public static readonly <>c <>9 = new <>c();

			public static Func<MessageBoxStyle, Func<ETTask>, ETTask> <>9__0_0;

			[AsyncStateMachine(typeof(<<Run>b__0_0>d))]
			internal unsafe ETTask <Run>b__0_0(MessageBoxStyle style, Func<ETTask> closeAction)
			{
				<<Run>b__0_0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.closeAction = closeAction;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		protected unsafe override ETTask Run(Scene scene, Evt_SwitchCultivationStageFailed evt)
		{
			int num = 0;
			Func<MessageBoxStyle, Func<ETTask>, ETTask> callback = default;
			PopupData popupData3 = default;
			PopupData popupData2 = default;
			while (true)
			{
				PopupData popupData4;
				PopupData popupData5;
				Func<MessageBoxStyle, Func<ETTask>, ETTask> func;
				switch (num)
				{
				default:
					Log.LogError((string)("[Cultivation][Stage] 养成阶段切换失败，致命问题无法恢复，弹窗提示返回登录界面，当前阶段={0}，目标阶段={1}"), (cfg.Cultivation.EScheduleStageType)((int)evt.StageContext.PrevStageType), (cfg.Cultivation.EScheduleStageType)((int)evt.StageContext.NextStageType));
					popupData4 = new PopupData
					{
						Title = Lang.GetText((0x2EAEF541 ^ 782918191), (((byte)(0))) != 0),
						ContentText = Lang.GetText((300911), (((byte)(0))) != 0),
						Style = (MessageBoxStyle)ExprUtility.Xor((-2097817526), (-2097817525)),
						OkLabel = Lang.GetText((300912), (((byte)(0))) != 0),
						PopupState = (CommonPopupState)(1)
					};
					popupData5 = popupData4;
					func = <>c.<>9__0_0;
					if (func == null)
					{
						callback = func;
						popupData3 = popupData5;
						popupData2 = popupData4;
						num = 1;
						break;
					}
					goto IL_0118;
				case 1:
					popupData4 = popupData2;
					popupData5 = popupData3;
					func = (<>c.<>9__0_0 = [AsyncStateMachine(typeof(<>c.<<Run>b__0_0>d))] (MessageBoxStyle style, Func<ETTask> closeAction) =>
					{
						<>c.<<Run>b__0_0>d obj = default;
						obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
						obj.closeAction = closeAction;
						obj.<>1__state = -1;
						((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
						return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
					});
					goto IL_0118;
				case 2:
					{
						PopupData popupData = popupData2;
						popupData3.Callback = callback;
						TraceRt.ViewEnter((130339115));
						UIHelper.ShowPopup((PopupData)(popupData));
						TraceRt.ViewExit();
						return ETTask.CompletedTask;
					}
					IL_0118:
					callback = func;
					popupData3 = popupData5;
					popupData2 = popupData4;
					num = 2;
					break;
				}
			}
		}
	}
}
