namespace VGame.Mono
{
	public static class ResUtils
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadListAssetsAsync>d__2<T> : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public string loaderName;

			public List<string> assetPaths;

			private VGame.Core.Pool.PooledObject<List<string>> <__uncached>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				try
				{
					List<string> list = default;
					if (num != 0)
					{
						<__uncached>5__2 = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list)));
					}
					try
					{
						ETTask awaiter;
						if (num == 0)
						{
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_014d;
						}
						if (loaderName == null)
						{
							loaderName = "Normal";
						}
						ALoader aLoader = ((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).Get((string)(loaderName), (((byte)(1))) != 0, (((byte)(0))) != 0);
						AssetCache.GetUncached((IList)(assetPaths), (List<string>)(list));
						if (list.Count > 0)
						{
							List<string>.Enumerator enumerator = list.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									string current = enumerator.Current;
									aLoader.AddLoadTask<T>(current);
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								}
							}
							awaiter = ((ETTask)(((ALoader)(aLoader)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_014d;
						}
						goto end_IL_001d;
						IL_014d:
						((ETTask)(awaiter)).GetResult();
						end_IL_001d:;
					}
					finally
					{
						if (num < ExprUtility.Multiply((-1691519837), (0)))
						{
							((IDisposable)<__uncached>5__2/*cast due to constrained. prefix*/).Dispose();
						}
					}
				}
				catch (Exception ex)
				{
					<>1__state = -2;
					<__uncached>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
				}
				<>1__state = -2;
				<__uncached>5__2 = default;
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
		private struct <LoadOneAssetAsync>d__1<T> : IAsyncStateMachine where T : class
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<T> <>t__builder;

			public string loaderName;

			public string assetPath;

			private VGame.Core.Pool.PooledObject<List<string>> <__lstRes>5__2;

			private VGame.Core.Pool.PooledObject<List<string>> <__uncached>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				T cachedAssetAutoLoad;
				try
				{
					List<string> list = default;
					if (num != 0)
					{
						<__lstRes>5__2 = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list)));
					}
					try
					{
						List<string> list2 = default;
						if (num != 0)
						{
							<__uncached>5__3 = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list2)));
						}
						try
						{
							ETTask awaiter;
							if (num != 0)
							{
								if (loaderName == null)
								{
									loaderName = "Normal";
								}
								ALoader aLoader = ((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).Get((string)(loaderName), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0);
								list.Add(assetPath);
								AssetCache.GetUncached((IList)(list), (List<string>)(list2));
								if (list2.Count <= ExprUtility.Multiply((-1691519837), (0)))
								{
									goto IL_0183;
								}
								List<string>.Enumerator enumerator = list2.GetEnumerator();
								try
								{
									while (enumerator.MoveNext())
									{
										string current = enumerator.Current;
										aLoader.AddLoadTask<T>(current);
									}
								}
								finally
								{
									if (num < 0)
									{
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									}
								}
								awaiter = ((ETTask)(((ALoader)(aLoader)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
								if (!((ETTask)(awaiter)).IsCompleted)
								{
									num = (<>1__state = 0);
									<>u__1 = awaiter;
									<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
							}
							else
							{
								awaiter = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
							}
							((ETTask)(awaiter)).GetResult();
							goto IL_0183;
							IL_0183:
							cachedAssetAutoLoad = AssetCache.GetCachedAssetAutoLoad<T>(assetPath);
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)<__uncached>5__3/*cast due to constrained. prefix*/).Dispose();
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)<__lstRes>5__2/*cast due to constrained. prefix*/).Dispose();
						}
					}
				}
				catch (Exception exception)
				{
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<__lstRes>5__2 = default;
					<__uncached>5__3 = default;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<__lstRes>5__2 = default;
				<__uncached>5__3 = default;
				<>t__builder.SetResult(cachedAssetAutoLoad);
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

		public static string GetAddressAblePath<T>(T self) where T : UnityEngine.Object
		{
			UnityEngine.Debug.LogWarning(("Addressable信息只能在编辑器模式下获取"));
			return null;
		}

		[AsyncStateMachine(typeof(<LoadOneAssetAsync>d__1<>))]
		public static ETTask<T> LoadOneAssetAsync<T>(string assetPath, string loaderName = null) where T : class
		{
			<LoadOneAssetAsync>d__1<T> stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<T>.Create();
			stateMachine.assetPath = assetPath;
			stateMachine.loaderName = loaderName;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<LoadListAssetsAsync>d__2<>))]
		public unsafe static ETTask LoadListAssetsAsync<T>(List<string> assetPaths, string loaderName = null)
		{
			<LoadListAssetsAsync>d__2<T> stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.assetPaths = assetPaths;
			stateMachine.loaderName = loaderName;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&stateMachine.<>t__builder)))->Task;
		}
	}
}
