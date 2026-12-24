namespace VGame.Function.Network
{
	public abstract class MessageHandler<E, Message> : IMHandler where E : Entity where Message : class, IMsg
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Handle>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public IMsg actorMessage;

			public Entity entity;

			public MessageHandler<E, Message> <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				MessageHandler<E, Message> messageHandler = <>4__this;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_013d;
					}
					if (!(actorMessage is Message message))
					{
						Log.Error((string)(ZString.Format((string)("消息类型转换错误: {0} to {1}"), (string)(actorMessage.GetType().FullName), (string)(typeof(Message).Name))));
					}
					else
					{
						if (entity is E val)
						{
							awaiter = ((ETTask)(messageHandler.Run(val, message))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_013d;
						}
						Log.Error((string)(ZString.Format((string)("Actor类型转换错误: {0} to {1} --{2}"), (string)(entity.GetType().FullName), (string)(typeof(E).Name), (string)(typeof(Message).FullName))));
					}
					goto end_IL_000e;
					IL_013d:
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

		protected abstract ETTask Run(E entity, Message message);

		[AsyncStateMachine(typeof(MessageHandler<, >.<Handle>d__1))]
		public unsafe ETTask Handle(Entity entity, IMsg actorMessage)
		{
			<Handle>d__1 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.entity = entity;
			stateMachine.actorMessage = actorMessage;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&stateMachine.<>t__builder)))->Task;
		}

		public System.Type GetRequestType()
		{
			return typeof(Message);
		}

		public System.Type GetResponseType()
		{
			return null;
		}
	}
}
