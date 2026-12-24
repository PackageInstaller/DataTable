namespace VGame.UniScript.Impl
{
	public class AT_GhostEffectHandler : ASimpleTaskHandler<AT_GhostEffect>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ShowGhostAsync>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AT_GhostEffect task;

			private unsafe void MoveNext()
			{
				try
				{
					int num = 1;
					UnitView unitView = default;
					object obj = default;
					while (true)
					{
						object obj2;
						switch (num)
						{
						case 0:
							obj2 = null;
							goto IL_0077;
						default:
						{
							UnitView unitView2 = BattleViewActor.ViewOf((IUniAgent)(((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(task)).agent));
							if (unitView2 == null)
							{
								unitView = unitView2;
								num = 0;
							}
							else
							{
								unitView = unitView2;
								num = 2;
							}
							continue;
						}
						case 2:
							obj2 = ((GameObjectComponent)(((Entity)(unitView)).GetComponent<GameObjectComponent>())).GameObject;
							goto IL_0077;
						case 3:
							{
								GameObject gameObject = (GameObject)obj;
								GhostTask ghostTask = new GhostTask
								{
									duration = task.duration,
									ghostColor = task.ghostColor,
									initialAlpha = task.initialAlpha,
									survivalTime = task.survivalTime,
									intervalTime = task.intervalTime
								};
								((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).StartGhostBlurTask((ghostTask), (GameObject)(gameObject));
								break;
							}
							IL_0077:
							obj = obj2;
							num = 3;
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

		protected override void OnExecute(AT_GhostEffect task)
		{
			((ETTask)(((AT_GhostEffectHandler)(this)).ShowGhostAsync((AT_GhostEffect)(task)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<ShowGhostAsync>d__1))]
		private unsafe ETTask ShowGhostAsync(AT_GhostEffect task)
		{
			<ShowGhostAsync>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.task = task;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(AT_GhostEffectHandler.<ShowGhostAsync>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
