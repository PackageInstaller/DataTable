namespace VGame.FunctionView
{
	[FriendOf(typeof(UITweenComponent))]
	public static class UITweenComponentSystem
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayTweenOnHide>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public UITweenComponent component;

			private TaskAwaiter <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					TaskAwaiter awaiter = default;
					while (true)
					{
						switch (num2)
						{
						default:
							awaiter = (component.Tweens).PlayTweenOnHide().GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00b2;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 0:
							awaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_00b2;
						case 3:
							{
								awaiter.GetResult();
								break;
							}
							IL_00b2:
							num2 = 3;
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
				<>1__state = -2;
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
		private struct <PlayTweenOnHide>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public IUIDOTween[] tweens;

			private UnityEngine.Pool.PooledObject<List<System.Threading.Tasks.Task>> <__taskList>5__2;

			private TaskAwaiter <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					List<System.Threading.Tasks.Task> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__taskList>5__2 = UnityEngine.Pool.CollectionPool<List<System.Threading.Tasks.Task>, System.Threading.Tasks.Task>.Get(out *(List<System.Threading.Tasks.Task>*)((UIntPtr)(&list)));
					}
					try
					{
						int num2 = ((num != 0) ? 2 : 3);
						TaskAwaiter awaiter = default;
						int num3 = default;
						IUIDOTween[] array = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								awaiter = System.Threading.Tasks.Task.WhenAll(list).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num2 = 6;
									continue;
								}
								goto IL_0091;
							case 1:
								num2 = ((num3 >= array.Length) ? 0 : 4);
								continue;
							case 4:
							{
								IUIDOTween iUIDOTween = array[num3];
								list.Add(((IUIDOTween)(iUIDOTween)).OnHide());
								num3 += 1;
								goto IL_018b;
							}
							case 6:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							case 3:
								awaiter = <>u__1;
								<>u__1 = default;
								num = (<>1__state = -1);
								goto IL_0091;
							default:
								array = tweens;
								num3 = 0;
								goto IL_018b;
							case 5:
								{
									awaiter.GetResult();
									break;
								}
								IL_018b:
								num2 = 1;
								continue;
								IL_0091:
								num2 = 5;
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
							case 1:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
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
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception exception = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<__taskList>5__2 = default;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <PlayTweenOnShow>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public UITweenComponent component;

			private TaskAwaiter <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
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
						case 2:
							awaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_006e;
						default:
							UITweenComponentSystem.ResetAnim((UITweenComponent)(component));
							awaiter = (component.Tweens).PlayTweenOnShow().GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_006e;
						case 1:
							{
								awaiter.GetResult();
								Log.Info((string)("PlayTweenOnShow"));
								break;
							}
							IL_006e:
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
		private struct <PlayTweenOnShow>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public IUIDOTween[] tweens;

			private UnityEngine.Pool.PooledObject<List<System.Threading.Tasks.Task>> <__taskList>5__2;

			private TaskAwaiter <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					List<System.Threading.Tasks.Task> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__taskList>5__2 = UnityEngine.Pool.CollectionPool<List<System.Threading.Tasks.Task>, System.Threading.Tasks.Task>.Get(out *(List<System.Threading.Tasks.Task>*)((UIntPtr)(&list)));
					}
					try
					{
						int num2 = ((num != 0) ? 2 : 1);
						TaskAwaiter awaiter = default;
						IUIDOTween[] array = default;
						int num3 = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							case 5:
							{
								IUIDOTween iUIDOTween = array[num3];
								list.Add(((IUIDOTween)(iUIDOTween)).OnShow());
								num3 += 1;
								goto IL_00d0;
							}
							case 6:
								num2 = ((num3 >= array.Length) ? 4 : 5);
								continue;
							case 1:
								awaiter = <>u__1;
								<>u__1 = default;
								num = (<>1__state = -1);
								goto IL_0161;
							default:
								array = tweens;
								num3 = 0;
								goto IL_00d0;
							case 4:
								awaiter = System.Threading.Tasks.Task.WhenAll(list).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0161;
							case 3:
								{
									awaiter.GetResult();
									break;
								}
								IL_0161:
								num2 = 3;
								continue;
								IL_00d0:
								num2 = 6;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 0:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							default:
								if (num < 0)
								{
									num2 = 0;
									continue;
								}
								break;
							}
							break;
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

		[AsyncStateMachine(typeof(<PlayTweenOnShow>d__0))]
		public static System.Threading.Tasks.Task PlayTweenOnShow(this UITweenComponent component)
		{
			<PlayTweenOnShow>d__0 stateMachine = default;
			stateMachine.<>t__builder = AsyncTaskMethodBuilder.Create();
			stateMachine.component = component;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<PlayTweenOnShow>d__1))]
		public static System.Threading.Tasks.Task PlayTweenOnShow(this IUIDOTween[] tweens)
		{
			<PlayTweenOnShow>d__1 stateMachine = default;
			stateMachine.<>t__builder = AsyncTaskMethodBuilder.Create();
			stateMachine.tweens = tweens;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<PlayTweenOnHide>d__2))]
		public static System.Threading.Tasks.Task PlayTweenOnHide(this UITweenComponent component)
		{
			<PlayTweenOnHide>d__2 stateMachine = default;
			stateMachine.<>t__builder = AsyncTaskMethodBuilder.Create();
			stateMachine.component = component;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<PlayTweenOnHide>d__3))]
		public static System.Threading.Tasks.Task PlayTweenOnHide(this IUIDOTween[] tweens)
		{
			<PlayTweenOnHide>d__3 stateMachine = default;
			stateMachine.<>t__builder = AsyncTaskMethodBuilder.Create();
			stateMachine.tweens = tweens;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public static void OnInitialize(this UITweenComponent component, Transform transform)
		{
			int num = 5;
			IUIDOTween[] array2 = default;
			int num2 = default;
			IUIDOTween[] array = default;
			CanvasGroup canvasGroup = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((IUIDOTween)(array2[num2])).InitAnim();
					num2 += 1;
					goto IL_005a;
				case 3:
					num = ((num2 < array2.Length) ? 0 : 4);
					break;
				case 4:
					component.Tweens = array;
					canvasGroup = ((UnityEngine.Component)(transform)).GetComponent<CanvasGroup>();
					if ((UnityEngine.Object)(canvasGroup) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0048;
				case 2:
					canvasGroup = ((GameObject)(((UnityEngine.Component)(transform)).gameObject)).AddComponent<CanvasGroup>();
					goto IL_0048;
				default:
					array = ((UnityEngine.Component)(transform)).GetComponentsInChildren<IUIDOTween>();
					array2 = array;
					num2 = 0;
					goto IL_005a;
				case 1:
					{
						component.CanvasGroup = canvasGroup;
						return;
					}
					IL_005a:
					num = 3;
					break;
					IL_0048:
					num = 1;
					break;
				}
			}
		}

		private static void ResetAnim(this UITweenComponent component)
		{
			UITweenComponentSystem.ResetAnim((component.Tweens));
		}

		private static void ResetAnim(this IUIDOTween[] tweens)
		{
			int num = 2;
			int num2 = default;
			IUIDOTween[] array = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 >= array.Length)
					{
						return;
					}
					num = 1;
					continue;
				default:
					array = tweens;
					num2 = 0;
					break;
				case 1:
					((IUIDOTween)(array[num2])).ResetAnim();
					num2 += 1;
					break;
				}
				num = 0;
			}
		}
	}
}
