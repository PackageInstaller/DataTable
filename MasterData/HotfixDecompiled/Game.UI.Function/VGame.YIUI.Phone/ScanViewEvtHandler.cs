namespace VGame.YIUI.Phone
{
	public static class ScanViewEvtHandler
	{
		[Event(SceneType.Client)]
		public class OnEvt_RestoreScanMove : AAsyncEvent<Evt_RestoreScanMove>
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <Run>d__0 : IAsyncStateMachine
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
						int num2 = ((num == 0) ? 9 : 3);
						ETTask eTTask = default;
						PhonePanel phonePanel = default;
						Phone_Mono phone_Mono2 = default;
						ScanView_Mono scanView_Mono = default;
						ScanView scanView = default;
						object obj4 = default;
						object obj2 = default;
						while (true)
						{
							object obj3;
							object obj;
							switch (num2)
							{
							case 9:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0217;
							case 15:
							{
								PhonePanel phonePanel2 = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<PhonePanel>();
								if (phonePanel2 == null)
								{
									phonePanel = phonePanel2;
									num2 = 11;
								}
								else
								{
									phonePanel = phonePanel2;
									num2 = 2;
								}
								continue;
							}
							default:
								num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 18 : 4);
								continue;
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 18:
							{
								Phone_Mono phone_Mono = Phone_Mono.Instance;
								if ((object)phone_Mono == null)
								{
									phone_Mono2 = phone_Mono;
									num2 = 12;
								}
								else
								{
									phone_Mono2 = phone_Mono;
									num2 = 14;
								}
								continue;
							}
							case 17:
								eTTask = ((ETTask)(((ScanView_Mono)(scanView_Mono)).RestoreScanMove())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_0217;
							case 11:
								obj3 = null;
								goto IL_0352;
							case 13:
								if (!((UIBase)(scanView)).ActiveSelf)
								{
									break;
								}
								num2 = 6;
								continue;
							case 6:
								eTTask = ((ETTask)(((ScanView)(scanView)).RestoreScanMove())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 10;
									continue;
								}
								goto IL_023b;
							case 10:
								num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 8:
								scanView = (ScanView)obj4;
								if (scanView != null)
								{
									num2 = 13;
									continue;
								}
								break;
							case 0:
								((ETTask)(eTTask)).GetResult();
								break;
							case 7:
								scanView_Mono = (ScanView_Mono)obj2;
								if ((UnityEngine.Object)(scanView_Mono) != (UnityEngine.Object)(null))
								{
									num2 = 16;
									continue;
								}
								goto IL_0085;
							case 2:
								obj3 = ((PhonePanelBase)(phonePanel)).u_UIScanView;
								goto IL_0352;
							case 14:
								obj = phone_Mono2.u_UIScanView;
								goto IL_0328;
							case 12:
								obj = null;
								goto IL_0328;
							case 16:
								if (((VGameMonoUIBase)(scanView_Mono)).ActiveSelf)
								{
									num2 = 17;
									continue;
								}
								goto IL_0085;
							case 4:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_023b;
							case 5:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0328:
								obj2 = obj;
								num2 = 7;
								continue;
								IL_0217:
								num2 = 0;
								continue;
								IL_0085:
								num2 = 15;
								continue;
								IL_023b:
								num2 = 5;
								continue;
								IL_0352:
								obj4 = obj3;
								num2 = 8;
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
			protected unsafe override ETTask Run(Scene scene, Evt_RestoreScanMove evt)
			{
				<Run>d__0 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}
	}
}
