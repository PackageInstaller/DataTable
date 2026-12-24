namespace VGame.Function.Network
{
	[FriendOf(typeof(DirSession))]
	public static class VGameDirConnectionSystem
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			public bool finished;

			public DirSession self;

			public ETTask<(int, string)> tcs;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ConnectAsync>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<(int, string)> <>t__builder;

			public DirSession self;

			public string url;

			public ChannelType platform;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				(int, string) tuple;
				try
				{
					int num2 = ((num == 0) ? 1 : 2);
					<>c__DisplayClass4_0 CS$<>8__locals32 = default;
					ETTask<(int, string)> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							CS$<>8__locals32 = new <>c__DisplayClass4_0();
							CS$<>8__locals32.self = self;
							((DirSession)(CS$<>8__locals32.self)).CreateConnection((string)(url));
							num2 = ((CS$<>8__locals32.self._dirconn == null) ? 3 : 5);
							continue;
						case 3:
							tuple = (-1, "Dir conn is null");
							break;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<(int, string)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<(int, string)>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
						{
							NetTransportComponent.EPConfig.Platform = platform;
							NetTransportComponent.EPConfig.Url = url;
							GCloudConnection dirconn = CS$<>8__locals32.self._dirconn;
							((GCloudConnection)(dirconn)).OnDisconnectedCallback = (OnDisconnectedDelegate)((OnDisconnectedDelegate)Delegate.Remove(((GCloudConnection)(dirconn)).OnDisconnectedCallback, new OnDisconnectedDelegate(CS$<>8__locals32.self._OnDisconnected)));
							GCloudConnection dirconn2 = CS$<>8__locals32.self._dirconn;
							((GCloudConnection)(dirconn2)).OnDisconnectedCallback = (OnDisconnectedDelegate)((OnDisconnectedDelegate)Delegate.Combine(((GCloudConnection)(dirconn2)).OnDisconnectedCallback, new OnDisconnectedDelegate(CS$<>8__locals32.self._OnDisconnected)));
							CS$<>8__locals32.tcs = ETTask<(int, string)>.Create((((byte)(0))) != 0);
							CS$<>8__locals32.finished = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							GCloudConnection dirconn3 = CS$<>8__locals32.self._dirconn;
							((GCloudConnection)(dirconn3)).OnConnectedCallback = (OnConnectedDelegate)((OnConnectedDelegate)Delegate.Combine(((GCloudConnection)(dirconn3)).OnConnectedCallback, new OnConnectedDelegate(OnConnected)));
							GCloudConnection dirconn4 = CS$<>8__locals32.self._dirconn;
							((GCloudConnection)(dirconn4)).OnErrorCallback = (OnConnectErrorDelegate)((OnConnectErrorDelegate)Delegate.Combine(((GCloudConnection)(dirconn4)).OnErrorCallback, new OnConnectErrorDelegate(OnError)));
							((GCloudConnection)(CS$<>8__locals32.self._dirconn)).OnConnectTimeout = (OnConnectTimeout)(new OnConnectTimeout(OnTimeout));
							((GCloudConnection)(CS$<>8__locals32.self._dirconn)).Connect((((byte)(0))) != 0);
							eTTask = ((ETTask<(int, string)>)(CS$<>8__locals32.tcs)).GetAwaiter();
							if (!((ETTask<(int, string)>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_009b;
						}
						case 1:
							eTTask = (ETTask<(int, string)>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009b;
						case 0:
							{
								tuple = ((ETTask<(int, string)>)(eTTask)).GetResult();
								break;
							}
							IL_009b:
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
					((ETAsyncTaskMethodBuilder<(int, string)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<(int, string)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((tuple));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<(int, string)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public static GCloudConnection CreateConnection(this DirSession self, string url = "")
		{
			self._dirconn = ((NetworkComponent)(((Entity)(((Entity)(self)).Root())).GetComponent<NetworkComponent>())).CreateConnection((ExprUtility.Xor((-2097817526), (-2097817525))), (string)(url), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(1))) != 0);
			return self._dirconn;
		}

		public static void Start(this DirSession self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (self._dirconn != null)
					{
						break;
					}
					return;
				case 0:
				{
					GCloudConnection dirconn = self._dirconn;
					((GCloudConnection)(dirconn)).OnDisconnectedCallback = (OnDisconnectedDelegate)((OnDisconnectedDelegate)Delegate.Combine(((GCloudConnection)(dirconn)).OnDisconnectedCallback, new OnDisconnectedDelegate(self._OnDisconnected)));
					return;
				}
				}
				num = 0;
			}
		}

		public static void Stop(this DirSession self)
		{
						goto __obf_state_191_default;
			__obf_state_191_default:
				if (self._dirconn != null)
				{
					goto __obf_state_191_1;
				}
				goto IL_007e;
			__obf_state_191_1:
				{
					GCloudConnection dirconn = self._dirconn;
					((GCloudConnection)(dirconn)).OnDisconnectedCallback = (OnDisconnectedDelegate)((OnDisconnectedDelegate)Delegate.Remove(((GCloudConnection)(dirconn)).OnDisconnectedCallback, new OnDisconnectedDelegate(self._OnDisconnected)));
					((GCloudConnection)(self._dirconn)).Disconnect();
					self._dirconn = null;
					goto IL_007e;
				}
			__obf_state_191_0:
				{
					self.DirDisConnectHandler = null;
					return;
				}
			IL_007e:
				goto __obf_state_191_0;


		}

		public static bool IsConnected(this DirSession self)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((GCloudConnection)(self._dirconn)).IsConnected;
				case 1:
					return (byte)(0) != 0;
				}
				num = ((self._dirconn != null) ? 0 : 1);
			}
		}

		[AsyncStateMachine(typeof(<ConnectAsync>d__4))]
		public unsafe static ETTask<(int, string)> ConnectAsync(this DirSession self, ChannelType platform, string url)
		{
			<ConnectAsync>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<(int, string)>.Create();
			obj.self = self;
			obj.platform = platform;
			obj.url = url;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<(int, string)>*)((nint)(&obj.<>t__builder)))->Start(ref *(VGameDirConnectionSystem.<ConnectAsync>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<(int, string)>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void _OnDisconnected(this DirSession self, GCloudConnection connection)
		{
						goto __obf_state_192_default;
			__obf_state_192_default:
				UnityEngine.Debug.Log(("[DirSession] _OnDisconnected ! "));
				if (self.DirDisConnectHandler != null)
				{
					goto __obf_state_192_1;
				}
				goto IL_001a;
			__obf_state_192_1:
				self.DirDisConnectHandler(connection);
				goto IL_001a;
			__obf_state_192_2:
				{
					((DirSession)(self)).Stop();
					return;
				}
			IL_001a:
				goto __obf_state_192_2;


		}
	}
}
