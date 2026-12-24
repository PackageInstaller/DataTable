namespace VGame.Model.Network
{
	public class MessageDispatcher : Singleton<MessageDispatcher>, ISingletonAwake
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Handle>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MessageDispatcher <>4__this;

			public IMsg msg;

			public Entity entity;

			private SceneType <sceneType>5__2;

			private List<MessageDispatcherInfo>.Enumerator <>7__wrap2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MessageDispatcher messageDispatcher = <>4__this;
				try
				{
					if (num != 0)
					{
						int num2 = 0;
						List<MessageDispatcherInfo> value = default;
						while (true)
						{
							switch (num2)
							{
							case 2:
								Log.Warning((string)(ZString.Format((string)("[DispatchBroadcastMessage] 收到未注册广播消息：{0}"), (Type)(msg.GetType()))));
								goto IL_0086;
							case 1:
								break;
							default:
								{
									if (!messageDispatcher.messageHandlers.TryGetValue(msg.GetType(), out value))
									{
										num2 = 2;
										continue;
									}
									goto IL_0086;
								}
								IL_0086:
								num2 = 1;
								continue;
							}
							break;
						}
						<sceneType>5__2 = ((Scene)(((Entity)(entity)).Root())).SceneType;
						<>7__wrap2 = value.GetEnumerator();
					}
					try
					{
						if (num != 0)
						{
							goto IL_010a;
						}
						int num2 = 4;
						goto IL_00e9;
						IL_00e9:
						MessageDispatcherInfo current = default;
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								current = <>7__wrap2.Current;
								if (((SceneType)((int)((MessageDispatcherInfo)(current)).SceneType)).HasSameFlag((SceneType)((int)<sceneType>5__2)))
								{
									num2 = 5;
									continue;
								}
								break;
							case 5:
								eTTask = ((ETTask)(((IMHandler)(((MessageDispatcherInfo)(current)).IMHandler)).Handle((Entity)(entity), (IMsg)(msg)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_0127;
							case 0:
								if (<>7__wrap2.MoveNext())
								{
									num2 = 3;
									continue;
								}
								goto end_IL_00e9;
							case 2:
								((ETTask)(eTTask)).GetResult();
								break;
							case 4:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0127;
							case 1:
								{
									num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								}
								IL_0127:
								num2 = 2;
								continue;
							}
							goto IL_010a;
							continue;
							end_IL_00e9:
							break;
						}
						goto end_IL_00dd;
						IL_010a:
						num2 = 0;
						goto IL_00e9;
						end_IL_00dd:;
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
									goto IL_0260;
								}
								break;
							case 1:
								((IDisposable)<>7__wrap2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_0260:
							num2 = 1;
						}
					}
					switch (0)
					{
					default:
						<>7__wrap2 = default;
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

		private readonly Dictionary<Type, List<MessageDispatcherInfo>> messageHandlers = new Dictionary<Type, List<MessageDispatcherInfo>>();

		public unsafe void Awake()
		{
			switch (0)
			{
			default:
			{
				HashSet<Type>.Enumerator enumerator = ((EventSystem)(Singleton<EventSystem>.Instance)).GetTypes((Type)(typeof(MessageHandlerAttribute))).GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!((HashSet<Type>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							}
							break;
						}
						Type type2 = ((HashSet<Type>.Enumerator*)((nint)(&enumerator)))->Current;
						((MessageDispatcher)(this)).Register((Type)(type2));
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private void Register(Type type)
		{
			int num = 3;
			object[] customAttributes = default;
			int num2 = default;
			IMHandler iMHandler = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					MessageHandlerAttribute obj2 = customAttributes[num2] as MessageHandlerAttribute;
					Type type2 = ((IMHandler)(iMHandler)).GetRequestType();
					MessageDispatcherInfo messageDispatcherInfo = new MessageDispatcherInfo(((MessageHandlerAttribute)(obj2)).SceneType, iMHandler);
					((MessageDispatcher)(this)).RegisterHandler((Type)(type2), (MessageDispatcherInfo)(messageDispatcherInfo));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_008b;
				}
				case 4:
					customAttributes = type.GetCustomAttributes(typeof(MessageHandlerAttribute), (byte)(1) != 0);
					num2 = 0;
					goto IL_008b;
				case 2:
					if (num2 < customAttributes.Length)
					{
						num = 1;
						break;
					}
					return;
				default:
					obj = Activator.CreateInstance(type);
					iMHandler = obj as IMHandler;
					num = ((iMHandler == null) ? 0 : 4);
					break;
				case 0:
					{
						throw new Exception("message handler not inherit IMActorHandler abstract class: " + obj.GetType().FullName);
					}
					IL_008b:
					num = 2;
					break;
				}
			}
		}

		private void RegisterHandler(Type type, MessageDispatcherInfo handler)
		{
						goto __obf_state_1249_default;
			__obf_state_1249_default:
				if (!messageHandlers.ContainsKey(type))
				{
					goto __obf_state_1249_0;
				}
				goto IL_004d;
			__obf_state_1249_0:
				messageHandlers.Add(type, new List<MessageDispatcherInfo>());
				goto IL_004d;
			__obf_state_1249_1:
				{
					messageHandlers[type].Add(handler);
					return;
				}
			IL_004d:
				goto __obf_state_1249_1;


		}

		[AsyncStateMachine(typeof(<Handle>d__4))]
		public unsafe ETTask Handle(Entity entity, IMsg msg)
		{
			<Handle>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.entity = entity;
			obj.msg = msg;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(MessageDispatcher.<Handle>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
