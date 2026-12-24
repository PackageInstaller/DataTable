namespace VGame.Model.SDK
{
	public class SDKModuleBase : ISDKModule
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PublishEventAsync>d__17<T> : IAsyncStateMachine where T : struct
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SDKModuleBase <>4__this;

			public T evt;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				SDKModuleBase sDKModuleBase = <>4__this;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_00c5;
					}
					if (((SDKModuleBase)(sDKModuleBase))._Scene != null)
					{
						EventSystem eventSystem = Singleton<EventSystem>.Instance;
						Scene scene = ((SDKModuleBase)(sDKModuleBase))._Scene;
						T a = evt;
						TraceRt.ViewEnter((65781032));
						ETTask eTTask = eventSystem.PublishAsync(scene, a);
						TraceRt.ViewExit();
						awaiter = ((ETTask)(eTTask)).GetAwaiter();
						if (!((ETTask)(awaiter)).IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00c5;
					}
					goto end_IL_000e;
					IL_00c5:
					((ETTask)(awaiter)).GetResult();
					end_IL_000e:;
				}
				catch (Exception ex)
				{
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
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

		public virtual string ModuleName { get; }

		public bool IsInitialized { get; protected set; }

		protected SDKConfig Config { get; private set; }

		protected Scene _Scene { get; private set; }

		public virtual void Initialize(Scene scene)
		{
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.LogInfo((string)("Already Inited"));
					return;
				default:
					num = (((SDKModuleBase)(this)).IsInitialized ? 0 : 2);
					break;
				case 2:
					((SDKModuleBase)(this))._Scene = (Scene)(scene);
					((SDKModuleBase)(this)).IsInitialized = (((byte)(1))) != 0;
					return;
				}
			}
		}

		protected void PublishEvent<T>(T evt) where T : struct
		{
			if (((SDKModuleBase)(this))._Scene != null)
			{
				EventSystem eventSystem = Singleton<EventSystem>.Instance;
				Scene scene = ((SDKModuleBase)(this))._Scene;
				TraceRt.ViewEnter((ExprUtility.Add((-1704594730), (-2126200137))));
				eventSystem.Publish(scene, evt);
				TraceRt.ViewExit();
			}
			else
			{
				Log.LogError((string)("Scene is null, cannot publish event"));
			}
		}

		[AsyncStateMachine(typeof(<PublishEventAsync>d__17<>))]
		protected unsafe ETTask PublishEventAsync<T>(T evt) where T : struct
		{
			<PublishEventAsync>d__17<T> stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.evt = evt;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&stateMachine.<>t__builder)))->Task;
		}

		protected void DispatchEvent(string eventName, object eventData = null)
		{
		}

		public virtual void Dispose()
		{
			((SDKModuleBase)(this)).IsInitialized = (((byte)(0))) != 0;
		}
	}
}
