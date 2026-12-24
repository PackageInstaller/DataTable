namespace VGame.Mono
{
	public static class CoroutineHelper
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GetAwaiter>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AsyncOperation asyncOperation;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							ETTask task = ETTask.Create((((byte)(1))) != 0);
							((AsyncOperation)(asyncOperation)).completed += (Action<AsyncOperation>)((Action<AsyncOperation>)((AsyncOperation _) =>
							{
								((ETTask)(task)).SetResult();
							}));
							eTTask = ((ETTask)(task)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_011a;
						}
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011a;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_011a:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <HttpGet>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<string> <>t__builder;

			public string link;

			private UnityWebRequest <req>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				string text;
				try
				{
					switch (0)
					{
					default:
						try
						{
							int num2 = ((num == 0) ? 2 : 3);
							ETTask eTTask = default;
							while (true)
							{
								switch (num2)
								{
								case 0:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder<string>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								default:
									<req>5__2 = UnityWebRequest.Get((string)(link));
									eTTask = ((AsyncOperation)(((UnityWebRequest)(<req>5__2)).SendWebRequest())).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 0;
										continue;
									}
									goto IL_0123;
								case 2:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0123;
								case 1:
									{
										((ETTask)(eTTask)).GetResult();
										text = ((DownloadHandler)(((UnityWebRequest)(<req>5__2)).downloadHandler)).text;
										break;
									}
									IL_0123:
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
							default:
							{
								Exception arg = ex;
								throw new Exception($"http request fail: {link.Substring(0, link.IndexOf((char)ExprUtility.Add((575908696), (-575908633))))}\n{arg}");
							}
							}
						}
						break;
					}
				}
				catch (Exception ex2)
				{
					switch (0)
					{
					}
					Exception ex3 = ex2;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<string>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex3));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<string>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((string)(text));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<string>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[AsyncStateMachine(typeof(<GetAwaiter>d__0))]
		public unsafe static ETTask GetAwaiter(this AsyncOperation asyncOperation)
		{
			<GetAwaiter>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.asyncOperation = asyncOperation;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CoroutineHelper.<GetAwaiter>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<HttpGet>d__1))]
		public unsafe static ETTask<string> HttpGet(string link)
		{
			<HttpGet>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<string>.Create();
			obj.link = link;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<string>*)((nint)(&obj.<>t__builder)))->Start(ref *(CoroutineHelper.<HttpGet>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<string>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
