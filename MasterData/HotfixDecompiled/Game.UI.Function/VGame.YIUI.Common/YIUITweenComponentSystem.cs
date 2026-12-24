namespace VGame.YIUI.Common
{
	public static class YIUITweenComponentSystem
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayOnHide>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public YIUITweenComponent component;

			private TaskAwaiter <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
					TaskAwaiter awaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							awaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_00d4;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						default:
							awaiter = YIUITweenComponentSystem.PlayOnHide((component.Tweens)).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00d4;
						case 1:
							{
								awaiter.GetResult();
								break;
							}
							IL_00d4:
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
		private struct <PlayOnHide>d__3 : IAsyncStateMachine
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
						<__taskList>5__2 = UnityEngine.Pool.CollectionPool<List<System.Threading.Tasks.Task>, System.Threading.Tasks.Task>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 2 : 5);
						IUIDOTween[] array = default;
						int num3 = default;
						TaskAwaiter awaiter = default;
						while (true)
						{
							switch (num2)
							{
							case 4:
							{
								IUIDOTween iUIDOTween = array[num3];
								list.Add(((IUIDOTween)(iUIDOTween)).OnHide());
								num3 = ExprUtility.Add((num3), (1));
								goto IL_013d;
							}
							default:
								array = tweens;
								num3 = 0;
								goto IL_013d;
							case 0:
								awaiter = System.Threading.Tasks.Task.WhenAll(list).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_0131;
							case 6:
								num2 = ((num3 >= array.Length) ? 0 : 4);
								continue;
							case 5:
								awaiter = <>u__1;
								<>u__1 = default;
								num = (<>1__state = -1);
								goto IL_0131;
							case 1:
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							case 3:
								{
									awaiter.GetResult();
									break;
								}
								IL_013d:
								num2 = 6;
								continue;
								IL_0131:
								num2 = 3;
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
								if (num < ExprUtility.Multiply((-1691519837), (0)))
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <PlayOnShow>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public YIUITweenComponent component;

			private TaskAwaiter <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					TaskAwaiter awaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							awaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_0068;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						default:
							YIUITweenComponentSystem.ResetAnim((YIUITweenComponent)(component));
							awaiter = YIUITweenComponentSystem.PlayOnShow((component.Tweens)).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0068;
						case 3:
							{
								awaiter.GetResult();
								break;
							}
							IL_0068:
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
		private struct <PlayOnShow>d__1 : IAsyncStateMachine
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
						<__taskList>5__2 = UnityEngine.Pool.CollectionPool<List<System.Threading.Tasks.Task>, System.Threading.Tasks.Task>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 6 : 1);
						TaskAwaiter awaiter = default;
						IUIDOTween[] array = default;
						int num3 = default;
						while (true)
						{
							switch (num2)
							{
							case 4:
								awaiter = System.Threading.Tasks.Task.WhenAll(list).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_00da;
							case 1:
								awaiter = <>u__1;
								<>u__1 = default;
								num = (<>1__state = -1);
								goto IL_00da;
							case 3:
							{
								IUIDOTween iUIDOTween = array[num3];
								list.Add(((IUIDOTween)(iUIDOTween)).OnShow());
								num3 = ExprUtility.Add((num3), (1));
								goto IL_0164;
							}
							case 0:
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							case 2:
								num2 = ((num3 >= array.Length) ? 4 : 3);
								continue;
							default:
								array = tweens;
								num3 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_0164;
							case 5:
								{
									awaiter.GetResult();
									break;
								}
								IL_00da:
								num2 = 5;
								continue;
								IL_0164:
								num2 = 2;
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

		[AsyncStateMachine(typeof(<PlayOnShow>d__0))]
		public static System.Threading.Tasks.Task PlayOnShow(this YIUITweenComponent component)
		{
			<PlayOnShow>d__0 stateMachine = default;
			stateMachine.<>t__builder = AsyncTaskMethodBuilder.Create();
			stateMachine.component = component;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<PlayOnShow>d__1))]
		public static System.Threading.Tasks.Task PlayOnShow(IUIDOTween[] tweens)
		{
			<PlayOnShow>d__1 stateMachine = default;
			stateMachine.<>t__builder = AsyncTaskMethodBuilder.Create();
			stateMachine.tweens = tweens;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<PlayOnHide>d__2))]
		public static System.Threading.Tasks.Task PlayOnHide(this YIUITweenComponent component)
		{
			<PlayOnHide>d__2 stateMachine = default;
			stateMachine.<>t__builder = AsyncTaskMethodBuilder.Create();
			stateMachine.component = component;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<PlayOnHide>d__3))]
		public static System.Threading.Tasks.Task PlayOnHide(IUIDOTween[] tweens)
		{
			<PlayOnHide>d__3 stateMachine = default;
			stateMachine.<>t__builder = AsyncTaskMethodBuilder.Create();
			stateMachine.tweens = tweens;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public static YIUITweenComponent InitializeTweenComponent(this RectTransform rectTransform)
		{
			int num = 2;
			int num2 = default;
			IUIDOTween[] array2 = default;
			YIUITweenComponent yIUITweenComponent = default;
			IUIDOTween[] array = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((num2 >= array2.Length) ? 0 : 3);
					break;
				default:
					yIUITweenComponent = new YIUITweenComponent();
					array = ((UnityEngine.Component)(rectTransform)).GetComponentsInChildren<IUIDOTween>();
					array2 = array;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_008e;
				case 3:
					((IUIDOTween)(array2[num2])).InitAnim();
					num2 = ExprUtility.Add((num2), (1));
					goto IL_008e;
				case 0:
					{
						yIUITweenComponent.Tweens = array;
						return yIUITweenComponent;
					}
					IL_008e:
					num = 1;
					break;
				}
			}
		}

		private static void ResetAnim(this YIUITweenComponent component)
		{
			YIUITweenComponentSystem.ResetAnim((component.Tweens));
		}

		private static void ResetAnim(this IUIDOTween[] tweens)
		{
			int num = 0;
			IUIDOTween[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					array = tweens;
					num2 = 0;
					break;
				case 1:
					((IUIDOTween)(array[num2])).ResetAnim();
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				case 2:
					if (num2 >= array.Length)
					{
						return;
					}
					num = 1;
					continue;
				}
				num = 2;
			}
		}
	}
}
