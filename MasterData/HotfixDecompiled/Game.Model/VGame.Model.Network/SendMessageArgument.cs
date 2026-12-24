namespace VGame.Model.Network
{
	public class SendMessageArgument
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Wait>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<IMsg> <>t__builder;

			public SendMessageArgument <>4__this;

			private ETTask<IMsg> <task>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SendMessageArgument sendMessageArgument = <>4__this;
				IMsg msg;
				try
				{
					int num2 = ((num != 0) ? 1 : 4);
					ETTask<ETCancellationToken> eTTask = default;
					ETCancellationToken eTCancellationToken = default;
					ETTask<IMsg> eTTask2 = default;
					ETCancellationToken eTCancellationToken2 = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							<task>5__2 = sendMessageArgument.tcs;
							num2 = ((<task>5__2 == null) ? 2 : 0);
							continue;
						case 2:
							msg = null;
							goto end_IL_0037;
						case 0:
							eTTask = ((ETTask<ETCancellationToken>)(ETTaskHelper.GetContextAsync<ETCancellationToken>())).GetAwaiter();
							if (!((ETTask<ETCancellationToken>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00d6;
						default:
							if (num != (1))
							{
								num2 = 3;
								continue;
							}
							break;
						case 4:
							eTTask = (ETTask<ETCancellationToken>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d6;
						case 5:
						{
							ETCancellationToken cancellationToken = ((ETTask<ETCancellationToken>)(eTTask)).GetResult();
							sendMessageArgument.cancellationToken = cancellationToken;
							break;
						}
						case 6:
							{
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<IMsg>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<ETCancellationToken>*)((UIntPtr)(&eTTask)), ref this);
								return;
							}
							IL_00d6:
							num2 = 5;
							continue;
						}
						try
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								case 1:
								{
									ETCancellationToken cancellationToken2 = sendMessageArgument.cancellationToken;
									if (cancellationToken2 == null)
									{
										eTCancellationToken = cancellationToken2;
										num2 = 6;
									}
									else
									{
										eTCancellationToken = cancellationToken2;
										num2 = 7;
									}
									continue;
								}
								default:
									num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 4 : 1);
									continue;
								case 2:
									eTTask2 = ((ETTask<IMsg>)(<task>5__2)).GetAwaiter();
									if (!((ETTask<IMsg>)(eTTask2)).IsCompleted)
									{
										num2 = 5;
										continue;
									}
									goto IL_01e7;
								case 7:
									((ETCancellationToken)(eTCancellationToken)).Add((System.Action)(new System.Action(sendMessageArgument.CancelAction)));
									goto case 6;
								case 5:
									num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder<IMsg>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<IMsg>*)((UIntPtr)(&eTTask2)), ref this);
									return;
								case 4:
									eTTask2 = (ETTask<IMsg>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_01e7;
								case 6:
									num2 = 2;
									continue;
								case 3:
									{
										msg = ((ETTask<IMsg>)(eTTask2)).GetResult();
										break;
									}
									IL_01e7:
									num2 = 3;
									continue;
								}
								break;
							}
						}
						finally
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										num2 = 2;
										continue;
									}
									break;
								case 0:
									break;
								case 2:
								{
									ETCancellationToken cancellationToken3 = sendMessageArgument.cancellationToken;
									if (cancellationToken3 == null)
									{
										eTCancellationToken2 = cancellationToken3;
										num2 = 0;
									}
									else
									{
										eTCancellationToken2 = cancellationToken3;
										num2 = 3;
									}
									continue;
								}
								case 3:
									((ETCancellationToken)(eTCancellationToken2)).Remove((System.Action)(new System.Action(sendMessageArgument.CancelAction)));
									break;
								}
								break;
							}
						}
						break;
						continue;
						end_IL_0037:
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
					<task>5__2 = null;
					((ETAsyncTaskMethodBuilder<IMsg>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<task>5__2 = null;
				((ETAsyncTaskMethodBuilder<IMsg>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((IMsg)(msg));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<IMsg>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public uint cmdId;

		public IMsg Msg;

		public NetworkErrorHandle errorCallback;

		public uint serial;

		public double timeout;

		public float starttime;

		public int connID;

		public bool displayTip;

		public bool used;

		public ETTask<IMsg> tcs;

		private ETCancellationToken cancellationToken;

		private static List<SendMessageArgument> argInstances = new List<SendMessageArgument>();

		public static SendMessageArgument BorrowArg()
		{
			int num = 0;
			SendMessageArgument result;
			while (true)
			{
				switch (num)
				{
				default:
					result = null;
					if (argInstances.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto IL_006a;
					}
					result = new SendMessageArgument();
					break;
				case 1:
				{
					int index = argInstances.Count - (1);
					result = argInstances[index];
					argInstances.RemoveAt(index);
					break;
				}
				}
				break;
				IL_006a:
				num = 1;
			}
			return result;
		}

		public void OverrideArg(uint cmdId, IMsg msg, uint serial, bool displayTip, NetworkErrorHandle errorCallback, double timeout)
		{
			tcs = ETTask<IMsg>.Create((((byte)(1))) != 0);
			this.cmdId = cmdId;
			Msg = msg;
			this.serial = serial;
			this.displayTip = displayTip;
			this.errorCallback = errorCallback;
			this.timeout = timeout;
			starttime = ET.Game.realtimeSinceStartup;
			used = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		public static void ReturnArg(SendMessageArgument arg)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (arg.used)
					{
						break;
					}
					return;
				case 0:
					arg.tcs = null;
					arg.cancellationToken = null;
					arg.used = (byte)(0) != 0;
					arg.Msg = null;
					arg.errorCallback = null;
					argInstances.Add(arg);
					return;
				}
				num = 0;
			}
		}

		public void SetResult(IMsg response)
		{
			int num = 1;
			ETTask<IMsg> eTTask = default;
			while (true)
			{
				switch (num)
				{
				default:
					eTTask = tcs;
					if (eTTask == null)
					{
						return;
					}
					break;
				case 0:
					tcs = null;
					((ETTask<IMsg>)(eTTask)).SetResult((IMsg)(response));
					return;
				}
				num = 0;
			}
		}

		public void SetException(Exception exception)
		{
			int num = 1;
			ETTask<IMsg> eTTask = default;
			while (true)
			{
				switch (num)
				{
				default:
					eTTask = tcs;
					if (eTTask == null)
					{
						return;
					}
					break;
				case 0:
					tcs = null;
					((ETTask<IMsg>)(eTTask)).SetException((Exception)(exception));
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<Wait>d__17))]
		public unsafe ETTask<IMsg> Wait()
		{
			<Wait>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<IMsg>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<IMsg>*)((nint)(&obj.<>t__builder)))->Start(ref *(SendMessageArgument.<Wait>d__17*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<IMsg>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void CancelAction()
		{
			((SendMessageArgument)(this)).SetResult((IMsg)(null));
		}

		public void Cancel()
		{
			int num = 2;
			ETCancellationToken eTCancellationToken = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((ETCancellationToken)(eTCancellationToken)).Cancel();
					return;
				}
				ETCancellationToken eTCancellationToken2 = cancellationToken;
				if (eTCancellationToken2 == null)
				{
					eTCancellationToken = eTCancellationToken2;
					num = 1;
				}
				else
				{
					eTCancellationToken = eTCancellationToken2;
					num = 0;
				}
			}
		}
	}
}
