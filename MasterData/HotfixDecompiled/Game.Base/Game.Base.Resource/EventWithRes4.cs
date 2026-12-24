namespace Game.Base.Resource
{
	public abstract class EventWithRes4<A> : EventWithRes3<A> where A : struct
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadDependentResources4>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public EventWithRes4<A> <>4__this;

			public Scene scene;

			public A a;

			private PooledObject<List<string>> <__lstRes>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				EventWithRes4<A> eventWithRes = <>4__this;
				try
				{
					List<string> list = default;
					if (num != 0)
					{
						<__lstRes>5__2 = ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list)));
					}
					try
					{
						ETTask awaiter;
						if (num == 0)
						{
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0154;
						}
						list.Clear();
						eventWithRes.GetDependentRes4(scene, a, list);
						if (list.Count > 0)
						{
							ALoader loader = eventWithRes.GetLoader();
							List<string>.Enumerator enumerator = list.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									string current = enumerator.Current;
									if (!RuntimeSettings.UseAnimStream || current.Contains(".") || current.Contains("Timeline"))
									{
										((ALoader)(loader)).AddLoadTask((string)(current));
									}
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								}
							}
							awaiter = ((ETTask)(((ALoader)(loader)).StartLoadTaskAsync((Action<float>)(new Action<float>(eventWithRes.OnResLoading4))))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0154;
						}
						goto end_IL_0024;
						IL_0154:
						((ETTask)(awaiter)).GetResult();
						end_IL_0024:;
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)<__lstRes>5__2/*cast due to constrained. prefix*/).Dispose();
						}
					}
				}
				catch (Exception ex)
				{
					<>1__state = -2;
					<__lstRes>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<__lstRes>5__2 = default;
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[AsyncStateMachine(typeof(EventWithRes4<>.<LoadDependentResources4>d__0))]
		protected unsafe override ETTask LoadDependentResources4(Scene scene, A a)
		{
			<LoadDependentResources4>d__0 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.scene = scene;
			stateMachine.a = a;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&stateMachine.<>t__builder)))->Task;
		}

		protected virtual void GetDependentRes4(Scene scene, A evt, List<string> lstRes)
		{
		}

		protected virtual void OnResLoading4(float progress)
		{
		}
	}
}
