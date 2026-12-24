namespace VGame.Function
{
	[FriendOf(typeof(PVPBattleComponent))]
	public static class PVPBattleComponentSystem
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <StartBattle>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPBattleComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 6 : 3);
					int sceneId = default;
					bool useLockstep = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
						{
							EventSystem eventSystem2 = Singleton<EventSystem>.Instance;
							Scene scene2 = ((Entity)(self)).ClientScene();
							Evt_EnterShowcasePVP evt_EnterShowcasePVP = new Evt_EnterShowcasePVP
							{
								sceneId = sceneId,
								useLockstep = useLockstep
							};
							TraceRt.ViewEnter((525337082));
							((EventSystem)(eventSystem2)).Publish((Scene)(scene2), (evt_EnterShowcasePVP));
							TraceRt.ViewExit();
							goto IL_0145;
						}
						default:
							sceneId = 0x2F84D558 ^ 797677415;
							useLockstep = ((PVPArenaComponent)(((Entity)(((Entity)(self)).ClientScene())).PVPArenaComp())).EnableFrameSync;
							num2 = ((ExprUtility.Xor((-2097817526), (-2097817525)) != 0) ? 2 : 4);
							continue;
						case 0:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0055;
						case 4:
						{
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = ((Entity)(self)).ClientScene();
							Evt_EnterPVP evt_EnterPVP = new Evt_EnterPVP
							{
								sceneId = sceneId,
								useLockstep = useLockstep
							};
							TraceRt.ViewEnter((502593081));
							((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_EnterPVP));
							TraceRt.ViewExit();
							goto IL_0145;
						}
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0055;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0145:
							num2 = 0;
							continue;
							IL_0055:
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

		public const bool UseShowcaseEntry = true;

		[AsyncStateMachine(typeof(<StartBattle>d__1))]
		public unsafe static ETTask StartBattle(this PVPBattleComponent self)
		{
			<StartBattle>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPBattleComponentSystem.<StartBattle>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
