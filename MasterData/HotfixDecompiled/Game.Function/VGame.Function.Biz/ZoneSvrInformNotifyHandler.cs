namespace VGame.Function.Biz
{
	[MessageHandler(SceneType.Client)]
	public class ZoneSvrInformNotifyHandler : MessageHandler<Scene, ZoneSvrNotify>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public ZoneSvrNotify message;

			public Scene clientScene;

			internal void <Run>b__0()
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 3:
						if (NetWorkUtils.IsClientTokenError((((RetInfo)(((ZoneSvrNotify)(message)).RetInfo)).RetCode)))
						{
							num = 1;
							break;
						}
						return;
					case 1:
					{
						EventSystem eventSystem = Singleton<EventSystem>.Instance;
						Scene scene = clientScene;
						TraceRt.ViewEnter((166723745));
						((EventSystem)(eventSystem)).Publish((Scene)(scene), (default));
						TraceRt.ViewExit();
						return;
					}
					case 0:
						SDKUtil.HandleLoginTicketExpired();
						return;
					default:
						num = (NetWorkUtils.IsLoginTicketExpired((((RetInfo)(((ZoneSvrNotify)(message)).RetInfo)).RetCode)) ? 0 : 3);
						break;
					}
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ZoneSvrNotify message;

			public Scene entity;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 8 : 0);
					object obj4 = default;
					ZoneSession zoneSession2 = default;
					int num3 = default;
					ETTask eTTask = default;
					object obj = default;
					<>c__DisplayClass0_0 obj2 = default;
					while (true)
					{
						object obj3;
						switch (num2)
						{
						case 10:
							obj3 = obj4;
							((ZoneSession)(zoneSession2)).ZoneDisconnect((num3));
							goto IL_029e;
						case 5:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_01e0;
						case 6:
							obj3 = obj;
							if (NetWorkUtils.IsLoginTicketExpired((num3)))
							{
								goto IL_0270;
							}
							goto IL_029e;
						case 9:
							obj3 = ZoneSvrInformNotifyHandler.GetErrorMessage((((RetInfo)(((ZoneSvrNotify)(obj2.message)).RetInfo)).RetCode));
							obj2.clientScene = ((Entity)(entity)).ClientScene();
							num3 = ((RetInfo)(((ZoneSvrNotify)(obj2.message)).RetInfo)).RetCode;
							if (!NetWorkUtils.IsClientTokenError((num3)))
							{
								obj = obj3;
								num2 = 6;
								continue;
							}
							goto IL_0270;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
						{
							object obj5 = obj;
							ZoneSession zoneSession = ((Entity)(obj2.clientScene)).GetComponent<ZoneSession>();
							if (zoneSession == null)
							{
								zoneSession2 = zoneSession;
								obj4 = obj5;
								num2 = 7;
							}
							else
							{
								zoneSession2 = zoneSession;
								obj4 = obj5;
								num2 = 10;
							}
							continue;
						}
						case 7:
							obj3 = obj4;
							goto IL_029e;
						default:
							obj2 = new <>c__DisplayClass0_0();
							obj2.message = message;
							num2 = ((((RetInfo)(((ZoneSvrNotify)(obj2.message)).RetInfo)).RetCode != 0) ? 9 : 5);
							continue;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01e0;
						case 1:
							NetWorkUtils.ShowErrorMessage((string)(obj), (((RetInfo)(((ZoneSvrNotify)(obj2.message)).RetInfo)).RetCode), (Scene)(obj2.clientScene), (System.Action)(new System.Action(obj2.<Run>b__0)));
							break;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0270:
							obj = obj3;
							num2 = 2;
							continue;
							IL_029e:
							obj = obj3;
							num2 = 1;
							continue;
							IL_01e0:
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
		protected unsafe override ETTask Run(Scene entity, ZoneSvrNotify message)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.entity = entity;
			obj.message = message;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ZoneSvrInformNotifyHandler.<Run>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static string GetErrorMessage(int retCode)
		{
			int num = 0;
			SvrErrorCode svrErrorCode = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (svrErrorCode == (SvrErrorCode)-300104)
					{
						return "登录已过期";
					}
					break;
				case 4:
					if (svrErrorCode != (SvrErrorCode)(-300116))
					{
						num = 3;
						continue;
					}
					return "该账号被封禁";
				case 2:
					if (svrErrorCode != (SvrErrorCode)(-300105))
					{
						num = 1;
						continue;
					}
					return "账号在其他设备登录";
				default:
					svrErrorCode = (SvrErrorCode)retCode;
					num = (((int)svrErrorCode > (-300113)) ? 2 : 4);
					continue;
				case 3:
					if (svrErrorCode == (SvrErrorCode)(-300113))
					{
						return "连接被断开";
					}
					break;
				}
				break;
			}
			return "网络异常";
		}
	}
}
