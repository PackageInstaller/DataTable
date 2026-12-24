namespace VGame.Function
{
	public sealed class GameApp
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <StartAsync>d__5 : IAsyncStateMachine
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
					int num2 = num switch
					{
						3 => 4, 
						0 => 14, 
						1 => 13, 
						2 => 9, 
						_ => 3, 
					};
					ETTask eTTask = default;
					System.Action action = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0263;
						case 1:
						{
							((ETTask)(eTTask)).GetResult();
							EventSystem eventSystem3 = Singleton<EventSystem>.Instance;
							Scene scene3 = ((Root)(Singleton<Root>.Instance)).Scene;
							TraceRt.ViewEnter((128536535));
							ETTask eTTask4 = ((EventSystem)(eventSystem3)).PublishAsync((Scene)(scene3), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask4)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0257;
						}
						case 8:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
						{
							((ETTask)(eTTask)).GetResult();
							System.Action beforeClientEntryFinish = GameApp.m_BeforeClientEntryFinish;
							if (beforeClientEntryFinish == null)
							{
								action = beforeClientEntryFinish;
								num2 = 7;
							}
							else
							{
								action = beforeClientEntryFinish;
								num2 = 11;
							}
							continue;
						}
						case 10:
						{
							((ETTask)(eTTask)).GetResult();
							EventSystem eventSystem4 = Singleton<EventSystem>.Instance;
							Scene scene4 = ((Root)(Singleton<Root>.Instance)).Scene;
							TraceRt.ViewEnter((ExprUtility.Multiply((-1134647103), (-492205497))));
							ETTask eTTask5 = ((EventSystem)(eventSystem4)).PublishAsync((Scene)(scene4), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask5)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_011f;
						}
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0257;
						case 7:
							num2 = 5;
							continue;
						case 2:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 11:
							action();
							goto case 7;
						case 15:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 14:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0146;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011f;
						case 5:
						{
							EventSystem eventSystem2 = Singleton<EventSystem>.Instance;
							Scene scene2 = ((Root)(Singleton<Root>.Instance)).Scene;
							TraceRt.ViewEnter((370036053));
							ETTask eTTask3 = ((EventSystem)(eventSystem2)).PublishAsync((Scene)(scene2), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0263;
						}
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							ET.Game.AddSingleton<Root>();
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = ((Root)(Singleton<Root>.Instance)).Scene;
							TraceRt.ViewEnter((ExprUtility.Add((-891778435), (938735789))));
							ETTask eTTask2 = ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0146;
						}
						case 12:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0146:
							num2 = 10;
							continue;
							IL_0263:
							num2 = 1;
							continue;
							IL_011f:
							num2 = 6;
							continue;
							IL_0257:
							num2 = 12;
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

		private static List<System.Type> m_allTypes;

		[CompilerGenerated]
		private static System.Action m_BeforeClientEntryFinish;

		public static event System.Action BeforeClientEntryFinish
		{
			[CompilerGenerated]
			add
			{
				System.Action action = GameApp.m_BeforeClientEntryFinish;
				while (true)
				{
					switch (0)
					{
					}
					System.Action action2 = action;
					System.Action value2 = (System.Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref GameApp.m_BeforeClientEntryFinish, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				System.Action action = GameApp.m_BeforeClientEntryFinish;
				while (true)
				{
					switch (0)
					{
					}
					System.Action action2 = action;
					System.Action value2 = (System.Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref GameApp.m_BeforeClientEntryFinish, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
		}

		public GameApp()
		{
			Rnd.Init();
			((ETTask)(GameApp.StartAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<StartAsync>d__5))]
		private unsafe static ETTask StartAsync()
		{
			<StartAsync>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GameApp.<StartAsync>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static List<System.Type> GetGameTypes()
		{
			if (m_allTypes == null)
			{
				switch (0)
				{
				}
				m_allTypes = new List<System.Type>(((EventSystem)(Singleton<EventSystem>.Instance)).GetTypes().Values);
			}
			return m_allTypes;
		}
	}
}
