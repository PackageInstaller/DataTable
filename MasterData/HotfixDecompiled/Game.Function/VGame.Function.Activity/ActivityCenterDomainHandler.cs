namespace VGame.Function.Activity
{
	[SystemDomainHandler(ESystemDomainCategory.Additional, ESystemDomainType.ActivityCenter)]
	public class ActivityCenterDomainHandler : SwitchableSystemDomainHandler<ActivityCenterComponent>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEnterPostprocess>d__2 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b6;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00b6;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00b6:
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
		private struct <OnEnterPreprocess>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SystemDomainSwitchContext context;

			public ActivityCenterDomainHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ActivityCenterDomainHandler activityCenterDomainHandler = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 0);
					int num3 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
						{
							EventSystem eventSystem2 = Singleton<EventSystem>.Instance;
							Scene scene2 = ((Entity)(((SwitchableSystemDomainHandler<ActivityCenterComponent>)(activityCenterDomainHandler)).Owner)).ClientScene();
							Evt_ShowUIPanel<int> evt_ShowUIPanel2 = new Evt_ShowUIPanel<int>
							{
								PanelName = "ActivityCenterPanel",
								p1 = num3
							};
							TraceRt.ViewEnter((439890906));
							ETTask eTTask3 = ((EventSystem)(eventSystem2)).PublishAsync((Scene)(scene2), (evt_ShowUIPanel2));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0068;
						}
						case 8:
							num3 = ActivityCenterDomainHandler.ResolveTargetActId((context.PanelOpenOptions));
							num2 = ((num3 > 0) ? 6 : 5);
							continue;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01c2;
						case 1:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0068;
						case 3:
							((ETTask)(eTTask)).GetResult();
							break;
						default:
							num2 = ((num != (1)) ? 8 : 2);
							continue;
						case 7:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
						{
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = ((Entity)(((SwitchableSystemDomainHandler<ActivityCenterComponent>)(activityCenterDomainHandler)).Owner)).ClientScene();
							Evt_ShowUIPanel evt_ShowUIPanel = new Evt_ShowUIPanel
							{
								PanelName = "ActivityCenterPanel"
							};
							TraceRt.ViewEnter((454822469));
							ETTask eTTask2 = ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_01c2;
						}
						case 9:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0068:
							num2 = 3;
							continue;
							IL_01c2:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnPrepare>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ActivityCenterDomainHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ActivityCenterDomainHandler activityCenterDomainHandler = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 2 : 5);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008e;
						default:
							eTTask = ((ETTask<bool>)(((ActivityCenterComponent)(((SwitchableSystemDomainHandler<ActivityCenterComponent>)(activityCenterDomainHandler)).Owner)).RequestActList())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_008e;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							Log.LogWarning((string)("[Act][Domain] 活动列表拉取失败，活动中心将为空"));
							goto IL_0116;
						case 3:
							if (!((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 0;
								continue;
							}
							goto IL_0116;
						case 4:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_0116:
							num2 = 4;
							continue;
							IL_008e:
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

		[AsyncStateMachine(typeof(<OnPrepare>d__0))]
		protected unsafe override ETTask<bool> OnPrepare(SystemDomainSwitchContext context)
		{
			<OnPrepare>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ActivityCenterDomainHandler.<OnPrepare>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEnterPreprocess>d__1))]
		protected unsafe override ETTask OnEnterPreprocess(SystemDomainSwitchContext context)
		{
			<OnEnterPreprocess>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.context = context;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ActivityCenterDomainHandler.<OnEnterPreprocess>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEnterPostprocess>d__2))]
		protected unsafe override ETTask OnEnterPostprocess(SystemDomainSwitchContext context)
		{
			<OnEnterPostprocess>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ActivityCenterDomainHandler.<OnEnterPostprocess>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe static int ResolveTargetActId(PanelOpenOptions options)
		{
			int num = 7;
			object[] parameters = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					parameters = options.Parameters;
					if (parameters != null)
					{
						num = 5;
						break;
					}
					goto IL_007f;
				case 6:
					if (options.Parameters != null)
					{
						num = 8;
						break;
					}
					goto IL_0065;
				case 11:
					return ExprUtility.Multiply((-1691519837), (0));
				case 4:
					Log.LogWarning((string)("[Act][Domain] 忽略非活动中心界面的跳转参数，界面：{0}"), (string)(options.PanelName));
					return 0;
				case 8:
					if (options.Parameters.Length != 0)
					{
						num = 10;
						break;
					}
					goto IL_0065;
				case 0:
					return 0;
				default:
					num = ((!((PanelOpenOptions*)((nint)(&options)))->IsValid) ? 0 : 9);
					break;
				case 5:
					if (parameters.Length == ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 2;
						break;
					}
					goto IL_007f;
				case 9:
					num = ((!(options.PanelName != "ActivityCenterPanel")) ? 6 : 4);
					break;
				case 1:
					return (int)obj;
				case 2:
					obj = options.Parameters[0];
					if (obj is int)
					{
						num = 1;
						break;
					}
					goto IL_007f;
				case 3:
					{
						Log.LogError((string)("[Act][Domain] 活动中心跳转参数非法，按默认页签打开，参数个数：{0}"), (options.Parameters.Length));
						return ExprUtility.Multiply((-1691519837), (0));
					}
					IL_007f:
					num = 3;
					break;
					IL_0065:
					num = 11;
					break;
				}
			}
		}
	}
}
