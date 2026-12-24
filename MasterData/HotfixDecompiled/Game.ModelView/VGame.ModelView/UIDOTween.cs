namespace VGame.ModelView
{
	public class UIDOTween : MonoBehaviour, IUIDOTween
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass11_0
		{
			public TaskCompletionSource<bool> tcs;

			internal void <PlayTween>b__0()
			{
				tcs.SetResult((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <DoTweenPlay>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public UIDOTween <>4__this;

			public List<UIDOTweenContext> contexts;

			private UnityEngine.Pool.PooledObject<List<System.Threading.Tasks.Task>> <__taskList>5__2;

			private TaskAwaiter <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				UIDOTween uIDOTween = <>4__this;
				try
				{
					List<System.Threading.Tasks.Task> list = default;
					if (num != 0)
					{
						int num2 = 2;
						Transform transform2 = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								((UnityEngine.Component)(transform2)).DOKill((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								goto case 1;
							default:
							{
								Transform transform = ((UnityEngine.Component)(uIDOTween)).transform;
								if ((object)transform == null)
								{
									transform2 = transform;
									num2 = 1;
								}
								else
								{
									transform2 = transform;
									num2 = 3;
								}
								continue;
							}
							case 0:
								break;
							case 1:
								num2 = 0;
								continue;
							}
							break;
						}
						<__taskList>5__2 = UnityEngine.Pool.CollectionPool<List<System.Threading.Tasks.Task>, System.Threading.Tasks.Task>.Get(out *(List<System.Threading.Tasks.Task>*)((UIntPtr)(&list)));
					}
					try
					{
						int num2;
						if (num != 0)
						{
							switch (0)
							{
							}
							List<UIDOTweenContext>.Enumerator enumerator = contexts.GetEnumerator();
							try
							{
								while (true)
								{
									IL_014e:
									num2 = 0;
									while (true)
									{
										switch (num2)
										{
										case 0:
											if (!enumerator.MoveNext())
											{
												goto end_IL_0109;
											}
											num2 = 1;
											continue;
										}
										UIDOTweenContext current = enumerator.Current;
										list.Add(((UIDOTween)(uIDOTween)).PlayTween((UIDOTweenContext)(current)));
										goto IL_014e;
										continue;
										end_IL_0109:
										break;
									}
									break;
								}
							}
							finally
							{
								num2 = 0;
								while (true)
								{
									switch (num2)
									{
									case 1:
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
										break;
									default:
										if (num < 0)
										{
											num2 = 1;
											continue;
										}
										break;
									}
									break;
								}
							}
							num2 = 2;
						}
						else
						{
							num2 = 1;
						}
						TaskAwaiter awaiter = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								awaiter = <>u__1;
								<>u__1 = default;
								num = (<>1__state = -1);
								goto IL_01c6;
							case 3:
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							default:
								awaiter = System.Threading.Tasks.Task.WhenAll(list).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_01c6;
							case 0:
								{
									awaiter.GetResult();
									break;
								}
								IL_01c6:
								num2 = 0;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_02a9;
								}
								break;
							case 1:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_02a9:
							num2 = 1;
						}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception exception = ex;
					<>1__state = -2;
					<__taskList>5__2 = default;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__taskList>5__2 = default;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnHide>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public UIDOTween <>4__this;

			private TaskAwaiter <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				UIDOTween uIDOTween = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					TaskAwaiter awaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							awaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_00d6;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						default:
							awaiter = ((UIDOTween)(uIDOTween)).DoTweenPlay((List<UIDOTweenContext>)(uIDOTween._hideContexts)).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00d6;
						case 1:
							{
								awaiter.GetResult();
								break;
							}
							IL_00d6:
							num2 = 1;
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
					Exception exception = ex;
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnShow>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public UIDOTween <>4__this;

			private TaskAwaiter <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				UIDOTween uIDOTween = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					TaskAwaiter awaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						default:
							awaiter = ((UIDOTween)(uIDOTween)).DoTweenPlay((List<UIDOTweenContext>)(uIDOTween._showContexts)).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00d6;
						case 3:
							awaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_00d6;
						case 2:
							{
								awaiter.GetResult();
								break;
							}
							IL_00d6:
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
					Exception exception = ex;
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayTween>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public UIDOTweenContext context;

			public UIDOTween <>4__this;

			private TaskAwaiter<bool> <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				UIDOTween uIDOTween = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 10 : 6);
					TaskAwaiter<bool> awaiter = default;
					Tweener tweener = default;
					<>c__DisplayClass11_0 obj = default;
					while (true)
					{
						switch (num2)
						{
						case 10:
							awaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_0327;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 8:
							tweener = ((RectTransform)((RectTransform)((UnityEngine.Component)(uIDOTween)).transform)).DoMove((context.toPos), (context.duraton), (Ease)((int)context.Ease));
							goto IL_0278;
						case 2:
							((Tweener)(tweener)).SetDelay((context.delay));
							goto IL_007c;
						case 0:
							tweener = ((RectTransform)((RectTransform)((UnityEngine.Component)(uIDOTween)).transform)).DoScale((context.toScale), (context.duraton), (Ease)((int)context.Ease));
							goto IL_0278;
						case 7:
							((UnityEngine.Component)(uIDOTween.canvasGroup)).DOKill((((byte)(1))) != 0);
							tweener = ((CanvasGroup)(uIDOTween.canvasGroup)).DoFade((context.a), (context.duraton), (Ease)((int)context.Ease));
							goto IL_0278;
						default:
							obj = new <>c__DisplayClass11_0();
							tweener = null;
							obj.tcs = new TaskCompletionSource<bool>();
							switch (context.TweenType)
							{
							case UIDOTweenType.Rotate:
								num2 = 1;
								continue;
							case UIDOTweenType.Move:
								num2 = 8;
								continue;
							case UIDOTweenType.Fade:
								num2 = 3;
								continue;
							case UIDOTweenType.Scale:
								num2 = 0;
								continue;
							}
							goto IL_0278;
						case 5:
							tweener.onComplete = obj.<PlayTween>b__0;
							awaiter = obj.tcs.Task.GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0327;
						case 1:
							tweener = ((RectTransform)((RectTransform)((UnityEngine.Component)(uIDOTween)).transform)).DoRot((context.toRotate), (context.duraton), (Ease)((int)context.Ease));
							goto IL_0278;
						case 9:
							if (context.delay > 1913848805)
							{
								num2 = 2;
								continue;
							}
							goto IL_007c;
						case 3:
							if ((UnityEngine.Object)(uIDOTween.canvasGroup))
							{
								num2 = 7;
								continue;
							}
							goto IL_0278;
						case 11:
							{
								awaiter.GetResult();
								break;
							}
							IL_0327:
							num2 = 11;
							continue;
							IL_007c:
							num2 = 5;
							continue;
							IL_0278:
							if (tweener != null)
							{
								num2 = 9;
								continue;
							}
							break;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception exception = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[SerializeField]
		private List<UIDOTweenContext> _showContexts = new List<UIDOTweenContext>();

		[SerializeField]
		private List<UIDOTweenContext> _hideContexts = new List<UIDOTweenContext>();

		[SerializeField]
		private Vector3 anchoredPosition3D;

		[SerializeField]
		private Vector3 scale = new Vector3(1908845755, 1908845755, 1908845755);

		[SerializeField]
		private float a = 1908845755;

		[SerializeField]
		private Vector3 rotate = new Vector3(1913848805, 1913848805, 1913848805);

		private CanvasGroup canvasGroup;

		private RectTransform rectTransform;

		public void InitAnim()
		{
			rectTransform = ((UnityEngine.Component)(this)).GetComponent<RectTransform>();
			canvasGroup = ((UnityEngine.Component)(this)).GetComponent<CanvasGroup>();
		}

		public void ResetAnim()
		{
			int num = 0;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = 5;
					continue;
				case 2:
					((UnityEngine.Component)(canvasGroup)).DOKill((((byte)(0))) != 0);
					((CanvasGroup)(canvasGroup)).alpha = (a);
					return;
				case 4:
					((Transform)(((UnityEngine.Component)(this)).transform)).localScale = (scale);
					((Transform)(((UnityEngine.Component)(this)).transform)).localEulerAngles = (rotate);
					if ((UnityEngine.Object)(canvasGroup))
					{
						num = 2;
						continue;
					}
					return;
				default:
				{
					RectTransform rectTransform2 = this.rectTransform;
					if ((object)rectTransform2 == null)
					{
						rectTransform = rectTransform2;
						num = 3;
					}
					else
					{
						rectTransform = rectTransform2;
						num = 6;
					}
					continue;
				}
				case 1:
					((RectTransform)(this.rectTransform)).anchoredPosition3D = (anchoredPosition3D);
					break;
				case 6:
					((UnityEngine.Component)(rectTransform)).DOKill((((byte)(0))) != 0);
					goto case 3;
				case 5:
					if ((UnityEngine.Object)(this.rectTransform) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					break;
				}
				num = 4;
			}
		}

		[AsyncStateMachine(typeof(<DoTweenPlay>d__10))]
		private System.Threading.Tasks.Task DoTweenPlay(List<UIDOTweenContext> contexts)
		{
			<DoTweenPlay>d__10 stateMachine = default;
			stateMachine.<>t__builder = AsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.contexts = contexts;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<PlayTween>d__11))]
		private System.Threading.Tasks.Task PlayTween(UIDOTweenContext context)
		{
			<PlayTween>d__11 stateMachine = default;
			stateMachine.<>t__builder = AsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.context = context;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<OnShow>d__12))]
		public System.Threading.Tasks.Task OnShow()
		{
			<OnShow>d__12 stateMachine = default;
			stateMachine.<>t__builder = AsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<OnHide>d__13))]
		public System.Threading.Tasks.Task OnHide()
		{
			<OnHide>d__13 stateMachine = default;
			stateMachine.<>t__builder = AsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}
	}
}
