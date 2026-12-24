namespace VGame.FunctionView.Biz.Story
{
	[Event(SceneType.Client)]
	public class ClearCharacterAnimStateEvent : AAsyncEvent<Evt_ClearCharacterAnimState>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static System.Action <>9__0_1;

			internal void <Run>b__0_1()
			{
				DialogueUtil.ClearAllObjectState();
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public Evt_ClearCharacterAnimState evt;

			internal void <Run>b__0()
			{
				DialogueUtil.ClearObjectState((evt.characterID));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Evt_ClearCharacterAnimState evt;

			public Scene scene;

			private <>c__DisplayClass0_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 8 : 7);
					System.Action action2 = default;
					ETTask eTTask = default;
					while (true)
					{
						System.Action action;
						switch (num2)
						{
						case 1:
							DialogueUtil.SetCutscenePreExecutionAction((System.Action)(action2));
							goto end_IL_002c;
						case 6:
							action = <>c.<>9__0_1;
							if (action == null)
							{
								action2 = action;
								num2 = 0;
								continue;
							}
							break;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0218;
						case 2:
							Log.LogInfo((string)("[Story] 跳过本次清除角色动画状态，characterId：{0}"), (<>8__1.evt.characterID));
							goto end_IL_002c;
						case 4:
							DialogueUtil.SetCutscenePreExecutionAction((System.Action)((System.Action)(() =>
							{
								DialogueUtil.ClearObjectState((<>8__1.evt.characterID));
							})));
							goto end_IL_002c;
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							<>8__1 = new <>c__DisplayClass0_0();
							<>8__1.evt = evt;
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0218;
						case 9:
							Log.LogInfo((string)("[Story] 清除角色动画状态，characterId：{0}"), (<>8__1.evt.characterID));
							num2 = ((<>8__1.evt.characterID == 0) ? 6 : 4);
							continue;
						case 3:
							((ETTask)(eTTask)).GetResult();
							num2 = (((StoryComponent)(((Entity)(scene)).GetComponent<StoryComponent>())).TryConsumeSkipNextCharacterAnimStateClear() ? 2 : 9);
							continue;
						case 0:
							{
								action = (<>c.<>9__0_1 = () =>
								{
									DialogueUtil.ClearAllObjectState();
								});
								break;
							}
							IL_0218:
							num2 = 3;
							continue;
						}
						action2 = action;
						num2 = 1;
						continue;
						end_IL_002c:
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
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>8__1 = null;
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
		protected unsafe override ETTask Run(Scene scene, Evt_ClearCharacterAnimState evt)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ClearCharacterAnimStateEvent.<Run>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
