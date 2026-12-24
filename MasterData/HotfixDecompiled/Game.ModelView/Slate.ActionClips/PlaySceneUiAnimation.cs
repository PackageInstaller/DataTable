namespace Slate.ActionClips
{
	[Category("UI")]
	[Name("3D UI动画触发Clip")]
	public class PlaySceneUiAnimation : ActorActionClip
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEnterAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlaySceneUiAnimation <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlaySceneUiAnimation playSceneUiAnimation = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
					ETTask eTTask = default;
					Transform transform = default;
					UIAnimationAdapter uIAnimationAdapter = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							if ((UnityEngine.Object)(((Slate.ActionClip)(playSceneUiAnimation)).actor) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 0;
							continue;
						case 0:
							transform = ((Transform)(((GameObject)(((Slate.ActionClip)(playSceneUiAnimation)).actor)).transform)).Find((string)(playSceneUiAnimation.UiNodePath));
							if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 2;
							continue;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0160;
						case 2:
							uIAnimationAdapter = ((UnityEngine.Component)(transform)).GetComponent<UIAnimationAdapter>();
							if ((UnityEngine.Object)(uIAnimationAdapter) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 5;
							continue;
						case 5:
							eTTask = ((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter)).Play((string)(playSceneUiAnimation.UiAnimationName), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0160;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0160:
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

		public string UiNodePath;

		public string UiAnimationName;

		[AsyncStateMachine(typeof(<OnEnterAsync>d__2))]
		protected unsafe override ETTask OnEnterAsync()
		{
			<OnEnterAsync>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlaySceneUiAnimation.<OnEnterAsync>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
