namespace StoryFlowSequencer
{
	internal sealed class StoryFlowSequencerGamePlayResourceLoader : IStoryFlowSequencerResourceLoader
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadAsync>d__2<T> : IAsyncStateMachine where T : class
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder<T> <>t__builder;

			public string path;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				T result;
				try
				{
					T val;
					ETTask<T> awaiter;
					if (num != 0)
					{
						if (string.IsNullOrEmpty(path))
						{
							val = null;
							goto IL_0094;
						}
						awaiter = DialogueUtil.Load<T>(path).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = (ETTask<T>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
					}
					val = awaiter.GetResult();
					goto IL_0094;
					IL_0094:
					result = val;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>t__builder.SetResult(result);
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

		public T LoadSync<T>(string path) where T : class
		{
			if (string.IsNullOrEmpty(path))
			{
				return null;
			}
			if (!StoryFlowSequencerGamePlayResourceLoader.AddressableKeyExists((string)(path)))
			{
				StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("[StoryFlowSequencer] 资源 key 不存在（检查配表引用的资源 ID）："), (string)(path))), (UnityEngine.Object)(null));
				return null;
			}
			return DialogueUtil.Load<T>(path).GetResult();
		}

		private static bool AddressableKeyExists(string path)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<IResourceLocator> enumerator = Addressables.ResourceLocators.GetEnumerator())
				{
					while (true)
					{
						switch (0)
						{
						default:
						{
							if (!enumerator.MoveNext())
							{
								break;
							}
							switch (0)
							{
							}
							using (IEnumerator<object> enumerator2 = ((IResourceLocator)(enumerator.Current)).Keys.GetEnumerator())
							{
								while (true)
								{
									IL_00a9:
									int num = 0;
									while (true)
									{
										switch (num)
										{
										case 2:
											return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
										case 0:
											if (enumerator2.MoveNext())
											{
												num = 1;
												continue;
											}
											goto end_IL_0069;
										}
										if (string.Equals(enumerator2.Current as string, path, (StringComparison)ExprUtility.Add((2018297415), (-2018297411))))
										{
											num = 2;
											continue;
										}
										goto IL_00a9;
										continue;
										end_IL_0069:
										break;
									}
									break;
								}
							}
							continue;
						}
						}
						break;
					}
				}
				return 0 switch
				{
					_ => (byte)(0) != 0, 
				};
			}
			}
		}

		[AsyncStateMachine(typeof(<LoadAsync>d__2<>))]
		public Task<T> LoadAsync<T>(string path) where T : class
		{
			<LoadAsync>d__2<T> stateMachine = default;
			stateMachine.<>t__builder = AsyncTaskMethodBuilder<T>.Create();
			stateMachine.path = path;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public void UnloadAsset(UnityEngine.Object asset)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(asset) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					Resources.UnloadAsset((UnityEngine.Object)(asset));
					return;
				}
				num = 0;
			}
		}
	}
}
