namespace VGame.Function.Battle
{
	[SystemDomainHandler(ESystemDomainCategory.Base, ESystemDomainType.Battle)]
	public class BattleDomainHandler : SwitchableSystemDomainHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEnterPostprocess>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleDomainHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleDomainHandler battleDomainHandler = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f1;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00f1;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								Scene scene = ((Entity)(((SwitchableSystemDomainHandler)(battleDomainHandler)).DomainComp)).ClientScene();
								EventSystem eventSystem = Singleton<EventSystem>.Instance;
								Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
								{
									PanelName = "MapLoadingPanel"
								};
								TraceRt.ViewEnter((349070376));
								((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_CloseUIPanel));
								TraceRt.ViewExit();
								break;
							}
							IL_00f1:
							num2 = 2;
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
		private struct <PrepareFightPatch>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Scene clientScene;

			private int <dungeonID>5__2;

			private EDungeonType <dungeonType>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 6);
					PlayerComponent playerComponent = default;
					int num4 = default;
					ETTask<bool> eTTask = default;
					DungeonComponent dungeonComponent = default;
					while (true)
					{
						int num3;
						switch (num2)
						{
						case 5:
							if (((PlayerComponent)(playerComponent)).bFromLogin)
							{
								num2 = 3;
								continue;
							}
							goto IL_01b4;
						case 0:
							flag = (byte)num4 != 0;
							break;
						case 9:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							if (BattleTestRuntimeContext.Active)
							{
								num2 = 8;
								continue;
							}
							goto IL_0101;
						case 12:
							playerComponent = ((Entity)(clientScene)).PlayerComp();
							dungeonComponent = ((Entity)(clientScene)).DungeonComp();
							if (playerComponent != null && dungeonComponent != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_01b4;
						case 4:
							num3 = (((ETTask<bool>)(eTTask)).GetResult() ? 1 : 0);
							if (num3 == 0)
							{
								num4 = num3;
								num2 = 13;
								continue;
							}
							goto IL_029e;
						case 6:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01fb;
						case 8:
							if (!BattleTestRuntimeContext.SuppressNetwork)
							{
								goto IL_0101;
							}
							goto IL_01b4;
						case 1:
							eTTask = ((ETTask<bool>)(FightPatchNetWorkSystem.TryGetPveFightPatch((Scene)(clientScene)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_01fb;
						case 13:
							num3 = num4;
							Log.LogError((string)("[Battle] 战斗请求 Patch 失败，战斗 ID：{0}，战斗类型：{1}"), (<dungeonID>5__2), (EDungeonType)((int)<dungeonType>5__3));
							goto IL_029e;
						case 3:
							<dungeonID>5__2 = ((DungeonComponent)(dungeonComponent)).GetDungeonID();
							<dungeonType>5__3 = ((DungeonComponent)(dungeonComponent)).GetDungeonType();
							if (<dungeonType>5__3 != EDungeonType.Unknown)
							{
								num2 = 7;
								continue;
							}
							goto IL_00f5;
						case 11:
							flag = (byte)(1) != 0;
							break;
						case 7:
							if (<dungeonType>5__3 != (EDungeonType)(4))
							{
								num2 = 1;
								continue;
							}
							goto IL_00f5;
						case 10:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_01b4:
							num2 = 10;
							continue;
							IL_00f5:
							num2 = 11;
							continue;
							IL_0101:
							num2 = 12;
							continue;
							IL_01fb:
							num2 = 4;
							continue;
							IL_029e:
							num4 = num3;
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		[AsyncStateMachine(typeof(<PrepareFightPatch>d__0))]
		public unsafe static ETTask<bool> PrepareFightPatch(Scene clientScene)
		{
			<PrepareFightPatch>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.clientScene = clientScene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleDomainHandler.<PrepareFightPatch>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEnterPostprocess>d__1))]
		protected unsafe override ETTask OnEnterPostprocess(SystemDomainSwitchContext context)
		{
			<OnEnterPostprocess>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleDomainHandler.<OnEnterPostprocess>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
