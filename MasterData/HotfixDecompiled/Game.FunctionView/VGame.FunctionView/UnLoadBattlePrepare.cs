namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class UnLoadBattlePrepare : AAsyncEvent<Evt_UnLoadBattlePrepare>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			private unsafe void MoveNext()
			{
				try
				{
					int num = 1;
					PreBattleViewComponent preBattleViewComponent = default;
					Scene scene2 = default;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!((PreBattleViewComponent)(preBattleViewComponent)).IsLoadedUnit)
							{
								break;
							}
							num = 2;
							continue;
						default:
							scene2 = ((Scene)(this.scene)).CurrentScene();
							preBattleViewComponent = ((Entity)(scene2)).GetComponent<PreBattleViewComponent>();
							if (preBattleViewComponent != null)
							{
								num = 0;
								continue;
							}
							break;
						case 2:
						{
							Scene scene = scene2;
							TraceRt.ViewEnter((ExprUtility.Add((-1294040895), (1644492589))));
							BattleAPI.PreviewResetUnitAndTeam((Scene)(scene));
							TraceRt.ViewExit();
							Scene scene3 = scene2;
							TraceRt.ViewEnter((343984430));
							BattleAPI.PreviewRemoveSimulation((Scene)(scene3));
							TraceRt.ViewExit();
							Scene scene4 = this.scene;
							TraceRt.ViewEnter((450553166));
							((Entity)(scene4)).RemoveComponent<BattleStateComponent>();
							TraceRt.ViewExit();
							((PreBattleViewComponent)(preBattleViewComponent)).IsLoadedUnit = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
							break;
						}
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
		protected unsafe override ETTask Run(Scene scene, Evt_UnLoadBattlePrepare evt)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(UnLoadBattlePrepare.<Run>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
