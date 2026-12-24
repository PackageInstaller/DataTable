namespace VGame.FunctionView
{
	public class GuidedInteractionCompButton : GuidedInteractionCompBase, IPointerDownHandler, IEventSystemHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <TriggerAsync>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GuidedInteractionCompButton <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GuidedInteractionCompButton guidedInteractionCompButton = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0143;
						case 0:
							((ETTask)(eTTask)).GetResult();
							if ((UnityEngine.Object)(guidedInteractionCompButton) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 1;
							continue;
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(guidedInteractionCompButton.UIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(1), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0143;
						case 1:
							{
								((GuidedInteractionCompBase)(guidedInteractionCompButton)).OnInteraction();
								break;
							}
							IL_0143:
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

		public UIAnimationAdapter UIAnimationAdapter;

		private bool _triggered;

		protected override void Start()
		{
			_triggered = (byte)(0) != 0;
			((GuidedInteractionCompBase)(this)).RefreshText();
		}

		private void OnEnable()
		{
						goto __obf_state_223_default;
			__obf_state_223_1:
				if ((UnityEngine.Object)(UIAnimationAdapter) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_223_0;
			__obf_state_223_default:
				if (_triggered)
				{
					return;
				}
				goto __obf_state_223_1;
			__obf_state_223_0:
				((ETTask)(((UIAnimationAdapter)(UIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
				return;


		}

		public void OnPointerDown(PointerEventData eventData)
		{
						goto __obf_state_224_default;
			__obf_state_224_2:
				if (!(UnityEngine.Object)(UIAnimationAdapter) == (UnityEngine.Object)(null))
				{
					goto __obf_state_224_1;
				}
				return;
			__obf_state_224_default:
				if (!_triggered)
				{
					goto __obf_state_224_2;
				}
				return;
			__obf_state_224_1:
				_triggered = (byte)(1) != 0;
				((ETTask)(((GuidedInteractionCompButton)(this)).TriggerAsync())).Coroutine();
				return;


		}

		[AsyncStateMachine(typeof(<TriggerAsync>d__5))]
		private unsafe ETTask TriggerAsync()
		{
			<TriggerAsync>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GuidedInteractionCompButton.<TriggerAsync>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnDisable()
		{
			int num = 2;
			UIAnimationAdapter uIAnimationAdapter = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((UIAnimationAdapter)(uIAnimationAdapter)).StopAll();
					return;
				}
				UIAnimationAdapter uIAnimationAdapter2 = UIAnimationAdapter;
				if ((object)uIAnimationAdapter2 == null)
				{
					uIAnimationAdapter = uIAnimationAdapter2;
					num = 1;
				}
				else
				{
					uIAnimationAdapter = uIAnimationAdapter2;
					num = 0;
				}
			}
		}
	}
}
