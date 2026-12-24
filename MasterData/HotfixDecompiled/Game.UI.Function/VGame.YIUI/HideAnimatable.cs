namespace VGame.YIUI
{
	public class HideAnimatable : MonoBehaviour, IHideAnimatable, IHideAnimatableAsync
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayHideAnimationAsync>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public HideAnimatable <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				HideAnimatable hideAnimatable = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					Animator animator = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = ((ETTask)(((Animator)(animator)).PlayAndWaitAnimation((string)(UIAnimNameDefine.Hide), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0144;
						default:
							animator = ((UnityEngine.Component)(hideAnimatable)).GetComponent<Animator>();
							if ((UnityEngine.Object)(animator) != (UnityEngine.Object)(null))
							{
								num2 = 4;
								continue;
							}
							break;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0144;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0144:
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

		public void PlayHideAnimation()
		{
			int num = 1;
			Animator animator = default;
			while (true)
			{
				switch (num)
				{
				default:
					animator = ((UnityEngine.Component)(this)).GetComponent<Animator>();
					if ((UnityEngine.Object)(animator) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((Animator)(animator)).PlayAnimation((string)(UIAnimNameDefine.Hide));
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<PlayHideAnimationAsync>d__1))]
		public unsafe ETTask PlayHideAnimationAsync()
		{
			<PlayHideAnimationAsync>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
