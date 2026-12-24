namespace VGame.FunctionView
{
	public class VGameUILoader : YIUILoader
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <DoLoadAssetAsync>d__2<T> : IAsyncStateMachine where T : UnityEngine.Object
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<T> <>t__builder;

			public string resLoadPath;

			public VGameUILoader <>4__this;

			public string loaderName;

			private VGameUILoadHandle <load>5__2;

			private bool <keepLoadHandle>5__3;

			private AsyncLockComponent <asyncLock>5__4;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				VGameUILoader vGameUILoader = <>4__this;
				T result;
				try
				{
					if ((uint)num <= (uint)(1))
					{
						goto IL_0095;
					}
					if (!string.IsNullOrEmpty(resLoadPath))
					{
						<load>5__2 = VGameLoadHandleHelper.GetLoad((string)(resLoadPath));
						((VGameUILoadHandle)(<load>5__2)).AddRefCount();
						<keepLoadHandle>5__3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						goto IL_0095;
					}
					Log.Error((string)(ZString.Format((string)("DoLoadAssetAsync {0}: resLoadPath is null or empty"), (string)("VGameUILoader"))));
					result = null;
					goto end_IL_000e;
					IL_0095:
					try
					{
						ETTask<AsyncLockComponent> awaiter;
						if (num != 0)
						{
							if (num == ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								goto IL_015a;
							}
							awaiter = ((ETTask<AsyncLockComponent>)(((AsyncLockMgr)(YIUIFramework.Singleton<AsyncLockMgr>.Inst)).Wait((resLoadPath.GetHashCode()), (-1)))).GetAwaiter();
							if (!((ETTask<AsyncLockComponent>)(awaiter)).IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
						}
						else
						{
							awaiter = (ETTask<AsyncLockComponent>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
						}
						AsyncLockComponent asyncLockComponent = ((ETTask<AsyncLockComponent>)(awaiter)).GetResult();
						<asyncLock>5__4 = asyncLockComponent;
						goto IL_015a;
						IL_015a:
						try
						{
							ETTask awaiter2;
							if (num != (1))
							{
								awaiter2 = ((ETTask)(vGameUILoader.EnsureLoadedIntoLoaderAsync<T>(loaderName, resLoadPath))).GetAwaiter();
								if (!((ETTask)(awaiter2)).IsCompleted)
								{
									num = (<>1__state = 1);
									<>u__1 = awaiter2;
									<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									return;
								}
							}
							else
							{
								awaiter2 = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
							}
							((ETTask)(awaiter2)).GetResult();
							T cachedAsset = AssetCache.GetCachedAsset<T>(resLoadPath);
							if ((UnityEngine.Object)(cachedAsset) == (UnityEngine.Object)(null))
							{
								Log.Error((string)(ZString.Format((string)("[VGameUILoader] Loader completed but AssetCache has no asset: {0}"), (string)(resLoadPath))));
								result = null;
							}
							else if (!VGameLoadHandleHelper.AddLoadHandle((UnityEngine.Object)(cachedAsset), (VGameUILoadHandle)(<load>5__2)))
							{
								result = null;
							}
							else
							{
								((VGameUILoadHandle)(<load>5__2)).ResetHandle((UnityEngine.Object)(cachedAsset));
								<keepLoadHandle>5__3 = (byte)(1) != 0;
								result = cachedAsset;
							}
						}
						finally
						{
							if (num < 0 && <asyncLock>5__4 != null)
							{
								((IDisposable)<asyncLock>5__4).Dispose();
							}
						}
					}
					catch (Exception ex)
					{
						Log.Error((string)(ZString.Format((string)("[VGameUILoader] Load asset failed, path={0}, error={1}"), (string)(resLoadPath), (Exception)(ex))));
						result = null;
					}
					finally
					{
						if (num < ExprUtility.Multiply((-1691519837), (0)) && !<keepLoadHandle>5__3)
						{
							((VGameUILoadHandle)(<load>5__2)).RemoveRefCount();
						}
					}
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<load>5__2 = null;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<load>5__2 = null;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnsureLoadedAssetIntoLoaderAsync>d__10<T> : IAsyncStateMachine where T : UnityEngine.Object
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<T> <>t__builder;

			public VGameUILoader <>4__this;

			public string loaderName;

			public string path;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				VGameUILoader vGameUILoader = <>4__this;
				T cachedAsset;
				try
				{
					ETTask awaiter;
					if (num != 0)
					{
						awaiter = ((ETTask)(vGameUILoader.EnsureLoadedIntoLoaderAsync<T>(loaderName, path))).GetAwaiter();
						if (!((ETTask)(awaiter)).IsCompleted)
						{
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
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
					cachedAsset = AssetCache.GetCachedAsset<T>(path);
				}
				catch (Exception exception)
				{
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>t__builder.SetResult(cachedAsset);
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
		private struct <EnsureLoadedIntoLoaderAsync>d__16<T> : IAsyncStateMachine where T : class
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public string path;

			public VGameUILoader <>4__this;

			public string loaderName;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				VGameUILoader vGameUILoader = <>4__this;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_00d7;
					}
					if (!string.IsNullOrEmpty(path))
					{
						ALoader aLoader = ((VGameUILoader)(vGameUILoader)).GetLoader((string)(loaderName)) ?? throw new InvalidOperationException(ZString.Format((string)("[VGameUILoader] Loader unavailable: {0}"), (string)(loaderName)));
						aLoader.AddLoadTask<T>(path);
						awaiter = ((ETTask)(((ALoader)(aLoader)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
						if (!((ETTask)(awaiter)).IsCompleted)
						{
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00d7;
					}
					goto end_IL_000e;
					IL_00d7:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <InstantiateGameObjectAsync>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<GameObject> <>t__builder;

			public string resLoadPath;

			public string loaderName;

			public VGameUILoader <>4__this;

			private AssetScopeBinder.LoaderLease <lease>5__2;

			private bool <bound>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				VGameUILoader vGameUILoader = <>4__this;
				GameObject gameObject;
				try
				{
					if (num == 0)
					{
						goto IL_010d;
					}
					int num2 = 2;
					while (true)
					{
						switch (num2)
						{
						case 0:
							gameObject = null;
							goto end_IL_0034;
						case 1:
							<bound>5__3 = (byte)(0) != 0;
							break;
						case 4:
							Log.Error((string)(ZString.Format((string)("InstantiateGameObjectAsync {0}: resLoadPath is null or empty"), (string)("VGameUILoader"))));
							gameObject = null;
							goto end_IL_0034;
						default:
							num2 = (string.IsNullOrEmpty(resLoadPath) ? 4 : 3);
							continue;
						case 3:
							<lease>5__2 = VGameUILoader.AcquireInstanceLoader((string)("object"), (string)(loaderName));
							num2 = (((AssetScopeBinder.LoaderLease*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <lease>5__2)))->IsValid ? 1 : 0);
							continue;
						}
						goto IL_010d;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_010d:
					try
					{
						num2 = ((num == 0) ? 1 : 2);
						ETTask<GameObject> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								eTTask = (ETTask<GameObject>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_015b;
							default:
								eTTask = ((ETTask<GameObject>)(((VGameUILoader)(vGameUILoader)).InstantiateGameObjectWithLeaseAsync((string)(resLoadPath), (<lease>5__2)))).GetAwaiter();
								if (!((ETTask<GameObject>)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_015b;
							case 0:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<GameObject>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 3:
								{
									GameObject gameObject2 = ((ETTask<GameObject>)(eTTask)).GetResult();
									<bound>5__3 = (UnityEngine.Object)(gameObject2) != (UnityEngine.Object)(null);
									gameObject = gameObject2;
									break;
								}
								IL_015b:
								num2 = 3;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 0:
								AssetScopeBinder.Release((<lease>5__2));
								break;
							case 1:
								if (!<bound>5__3)
								{
									num2 = 0;
									continue;
								}
								break;
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 1;
									continue;
								}
								break;
							}
							break;
						}
					}
					end_IL_002b:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<lease>5__2 = default;
					((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<lease>5__2 = default;
				((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((GameObject)(gameObject));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <InstantiateGameObjectWithLeaseAsync>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<GameObject> <>t__builder;

			public VGameUILoader <>4__this;

			public string resLoadPath;

			public AssetScopeBinder.LoaderLease lease;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				VGameUILoader vGameUILoader = <>4__this;
				GameObject gameObject;
				try
				{
					int num2 = ((num == 0) ? 6 : 2);
					ETTask<GameObject> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = ((ETTask<GameObject>)(((VGameUILoader)(vGameUILoader)).EnsureLoadedAssetIntoLoaderAsync<GameObject>((string)(resLoadPath), (string)(lease.Loader.Name)))).GetAwaiter();
							if (!((ETTask<GameObject>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_01d2;
						case 5:
						{
							GameObject gameObject2 = ((ETTask<GameObject>)(eTTask)).GetResult();
							eTTask = ((ETTask<GameObject>)(((VGameUILoader)(vGameUILoader)).InstantiateLoadedGameObjectWithLeaseAsync((GameObject)(gameObject2), (lease)))).GetAwaiter();
							if (!((ETTask<GameObject>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00de;
						}
						case 6:
							eTTask = (ETTask<GameObject>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01d2;
						default:
							num2 = ((num == (1)) ? 3 : 4);
							continue;
						case 3:
							eTTask = (ETTask<GameObject>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00de;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<GameObject>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<GameObject>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							{
								gameObject = ((ETTask<GameObject>)(eTTask)).GetResult();
								break;
							}
							IL_00de:
							num2 = 7;
							continue;
							IL_01d2:
							num2 = 5;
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
					((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((GameObject)(gameObject));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <InstantiateLoadedGameObjectWithLeaseAsync>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<GameObject> <>t__builder;

			public GameObject asset;

			public AssetScopeBinder.LoaderLease lease;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GameObject gameObject;
				try
				{
					int num2 = ((num != 0) ? 5 : 8);
					ETTask<GameObject> eTTask = default;
					GameObject gameObject2 = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							eTTask = (ETTask<GameObject>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_018d;
						case 9:
							gameObject = null;
							break;
						case 1:
							gameObject = null;
							break;
						case 2:
							UnityEngine.Object.Destroy((UnityEngine.Object)(gameObject2));
							gameObject = null;
							break;
						case 3:
							eTTask = ((ETTask<GameObject>)(ResManager.InstantiatePrefabAsync((GameObject)(asset), (Transform)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask<GameObject>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_018d;
						case 6:
							num2 = (AssetScopeBinder.Bind((UnityEngine.Component)(((GameObject)(gameObject2)).transform), (lease)) ? 4 : 2);
							continue;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<GameObject>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							gameObject2 = ((ETTask<GameObject>)(eTTask)).GetResult();
							num2 = ((UnityEngine.Object)(gameObject2) == (UnityEngine.Object)(null) ? 1 : 6);
							continue;
						default:
							num2 = ((UnityEngine.Object)(asset) == (UnityEngine.Object)(null) ? 9 : 3);
							continue;
						case 4:
							{
								gameObject = gameObject2;
								break;
							}
							IL_018d:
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
					((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((GameObject)(gameObject));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <InstantiatePanelGameObjectAsync>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<GameObject> <>t__builder;

			public string resLoadPath;

			public string loaderName;

			public VGameUILoader <>4__this;

			public BasePanel uIBase;

			public ParamVo paramVo;

			private AssetScopeBinder.LoaderLease <lease>5__2;

			private bool <bound>5__3;

			private ETTask <networkTask>5__4;

			private GameObject <asset>5__5;

			private object <>7__wrap5;

			private int <>7__wrap6;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				VGameUILoader vGameUILoader = <>4__this;
				GameObject gameObject;
				try
				{
					int num2 = 3;
					ETTask<GameObject> eTTask = default;
					ETTask<GameObject> eTTask2 = default;
					object obj2 = default;
					ETTask eTTask3 = default;
					Exception source = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							Log.Error((string)(ZString.Format((string)("InstantiatePanelGameObjectAsync {0}: resLoadPath is null or empty"), (string)("VGameUILoader"))));
							gameObject = null;
							goto end_IL_0032;
						case 1:
							gameObject = null;
							goto end_IL_0032;
						case 5:
							<lease>5__2 = VGameUILoader.AcquireInstanceLoader((string)("panel"), (string)(loaderName));
							num2 = (((AssetScopeBinder.LoaderLease*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <lease>5__2)))->IsValid ? 4 : 1);
							continue;
						case 4:
							<bound>5__3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 2:
							num2 = (string.IsNullOrEmpty(resLoadPath) ? 0 : 5);
							continue;
						default:
							if ((uint)num > (uint)2)
							{
								num2 = 2;
								continue;
							}
							break;
						}
						try
						{
							switch (num)
							{
							default:
								switch (0)
								{
								}
								eTTask = ((VGameUILoader)(vGameUILoader)).LoadPanelResourcesAsync((ALoader)(<lease>5__2.Loader), (string)(resLoadPath), (BasePanel)(uIBase), (ParamVo)(paramVo));
								<networkTask>5__4 = ((BasePanel)(uIBase)).RequestNetworkAsync();
								<>7__wrap5 = null;
								<>7__wrap6 = 0;
								goto case 0;
							case 0:
								try
								{
									num2 = ((num == 0) ? 1 : 2);
									while (true)
									{
										switch (num2)
										{
										case 1:
											eTTask2 = (ETTask<GameObject>)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_0274;
										case 0:
											num = (<>1__state = 0);
											<>u__1 = eTTask2;
											((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<GameObject>*)((UIntPtr)(&eTTask2)), ref this);
											return;
										default:
											eTTask2 = ((ETTask<GameObject>)(eTTask)).GetAwaiter();
											if (!((ETTask<GameObject>)(eTTask2)).IsCompleted)
											{
												num2 = 0;
												continue;
											}
											goto IL_0274;
										case 3:
											{
												GameObject gameObject2 = ((ETTask<GameObject>)(eTTask2)).GetResult();
												<asset>5__5 = gameObject2;
												break;
											}
											IL_0274:
											num2 = 3;
											continue;
										}
										break;
									}
								}
								catch (object obj)
								{
									obj2 = 0 switch
									{
										_ => <>7__wrap5 = obj, 
									};
								}
								num2 = 5;
								break;
							case 1:
								num2 = 4;
								break;
							case 2:
								num2 = 8;
								break;
							}
							while (true)
							{
								switch (num2)
								{
								case 6:
									<>7__wrap5 = null;
									num2 = ((!(UnityEngine.Object)(<asset>5__5) == (UnityEngine.Object)(null)) ? 2 : 10);
									continue;
								case 4:
									eTTask3 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_04d4;
								default:
									eTTask3 = ((ETTask)(<networkTask>5__4)).GetAwaiter();
									if (!((ETTask)(eTTask3)).IsCompleted)
									{
										num2 = 1;
										continue;
									}
									goto IL_04d4;
								case 10:
									gameObject = null;
									break;
								case 2:
									eTTask2 = ((ETTask<GameObject>)(((VGameUILoader)(vGameUILoader)).InstantiateLoadedGameObjectWithLeaseAsync((GameObject)(<asset>5__5), (<lease>5__2)))).GetAwaiter();
									if (!((ETTask<GameObject>)(eTTask2)).IsCompleted)
									{
										num2 = 7;
										continue;
									}
									goto IL_041b;
								case 0:
								{
									Exception obj3 = obj2 as Exception;
									if (obj3 == null)
									{
										source = obj3;
										num2 = 3;
									}
									else
									{
										source = obj3;
										num2 = 11;
									}
									continue;
								}
								case 11:
									ExceptionDispatchInfo.Capture(source).Throw();
									goto IL_03a3;
								case 8:
									eTTask2 = (ETTask<GameObject>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_041b;
								case 12:
									((ETTask)(eTTask3)).GetResult();
									obj2 = <>7__wrap5;
									if (obj2 != null)
									{
										num2 = 0;
										continue;
									}
									goto IL_03a3;
								case 3:
									throw obj2;
								case 1:
									num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
									<>u__1 = eTTask3;
									((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask3)), ref this);
									return;
								case 7:
									num = (<>1__state = 2);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<GameObject>*)((UIntPtr)(&eTTask2)), ref this);
									return;
								case 9:
									{
										GameObject gameObject3 = ((ETTask<GameObject>)(eTTask2)).GetResult();
										<bound>5__3 = (UnityEngine.Object)(gameObject3) != (UnityEngine.Object)(null);
										gameObject = gameObject3;
										break;
									}
									IL_03a3:
									num2 = 6;
									continue;
									IL_04d4:
									num2 = 12;
									continue;
									IL_041b:
									num2 = 9;
									continue;
								}
								break;
							}
						}
						finally
						{
							num2 = 2;
							while (true)
							{
								switch (num2)
								{
								case 0:
									if (!<bound>5__3)
									{
										num2 = 1;
										continue;
									}
									break;
								case 1:
									AssetScopeBinder.Release((<lease>5__2));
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
						break;
						continue;
						end_IL_0032:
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
					<lease>5__2 = default;
					((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<lease>5__2 = default;
				((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((GameObject)(gameObject));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadAssetAsync>d__1<T> : IAsyncStateMachine where T : UnityEngine.Object
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<T> <>t__builder;

			public string resLoadPath;

			public VGameUILoader <>4__this;

			public string loaderName;

			private int <code>5__2;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				VGameUILoader vGameUILoader = <>4__this;
				T result;
				try
				{
					if (num == 0)
					{
						goto IL_0064;
					}
					if (!string.IsNullOrEmpty(resLoadPath))
					{
						<code>5__2 = ((YIUIMiniLoadingHelper)(YIUIMiniLoadingHelper.Instance)).Show((-2146324607));
						goto IL_0064;
					}
					Log.Error((string)(ZString.Format((string)("LoadAssetAsync {0}: resLoadPath is null or empty"), (string)("VGameUILoader"))));
					result = null;
					goto end_IL_000e;
					IL_0064:
					try
					{
						ETTask<T> awaiter;
						if (num != 0)
						{
							awaiter = vGameUILoader.DoLoadAssetAsync<T>(resLoadPath, loaderName).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (<>1__state = 0);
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
						result = awaiter.GetResult();
					}
					finally
					{
						if (num < 0)
						{
							((YIUIMiniLoadingHelper)(YIUIMiniLoadingHelper.Instance)).Hide((<code>5__2));
						}
					}
					end_IL_000e:;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadPanelResourcesAsync>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<GameObject> <>t__builder;

			public ALoader loader;

			public BasePanel uIBase;

			public ParamVo paramVo;

			public string resLoadPath;

			private VGame.Core.Pool.PooledObject<List<string>> <__lstRes>5__2;

			private VGame.Core.Pool.PooledObject<HashSet<string>> <__assetPaths>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GameObject gameObject;
				try
				{
					List<string> list = default;
					if (num != 0)
					{
						int num2 = 2;
						while (true)
						{
							switch (num2)
							{
							default:
								num2 = ((loader != null) ? 1 : 0);
								continue;
							case 1:
								break;
							case 0:
								throw new InvalidOperationException("[VGameUILoader] Panel loader is unavailable.");
							}
							break;
						}
						<__lstRes>5__2 = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list)));
					}
					try
					{
						HashSet<string> hashSet = default;
						if (num != 0)
						{
							switch (0)
							{
							}
							<__assetPaths>5__3 = VGame.Core.Pool.HashSetPool<string>.Get(out *(HashSet<string>*)((UIntPtr)(&hashSet)));
						}
						try
						{
							int num2;
							if (num != 0)
							{
								switch (0)
								{
								}
								((BasePanel)(uIBase)).GetDependentRes((List<string>)(list), (ParamVo)(paramVo));
								((HashSet<string>)(hashSet)).Add((string)(resLoadPath));
								((ALoader)(loader)).AddLoadTask<GameObject>((string)(resLoadPath));
								List<string>.Enumerator enumerator = list.GetEnumerator();
								try
								{
									string current = default;
									while (true)
									{
										IL_01b6:
										num2 = 2;
										while (true)
										{
											switch (num2)
											{
											default:
												current = enumerator.Current;
												if (!string.IsNullOrEmpty(current))
												{
													num2 = 0;
													continue;
												}
												break;
											case 3:
												((ALoader)(loader)).AddLoadTask((string)(current));
												break;
											case 2:
												if (!enumerator.MoveNext())
												{
													goto end_IL_013c;
												}
												num2 = 1;
												continue;
											case 0:
												if (((HashSet<string>)(hashSet)).Add((string)(current)))
												{
													num2 = 3;
													continue;
												}
												break;
											}
											goto IL_01b6;
											continue;
											end_IL_013c:
											break;
										}
										break;
									}
								}
								finally
								{
									num2 = 0;
									while (true)
									{
										switch (num2)
										{
										default:
											if (num < 0)
											{
												goto IL_01e8;
											}
											break;
										case 1:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_01e8:
										num2 = 1;
									}
								}
								num2 = 0;
							}
							else
							{
								num2 = 2;
							}
							ETTask eTTask = default;
							while (true)
							{
								switch (num2)
								{
								default:
									eTTask = ((ETTask)(((ALoader)(loader)).StartLoadTaskAsync((Action<float>)(new Action<float>(uIBase.OnResLoading))))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 3;
										continue;
									}
									goto IL_0231;
								case 2:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0231;
								case 3:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 1:
									{
										((ETTask)(eTTask)).GetResult();
										gameObject = AssetCache.GetCachedAsset<GameObject>((string)(resLoadPath));
										break;
									}
									IL_0231:
									num2 = 1;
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
									((IDisposable)<__assetPaths>5__3/*cast due to constrained. prefix*/).Dispose();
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
					finally
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 0:
								((IDisposable)<__lstRes>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							default:
								if (num < 0)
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
					Exception ex2 = ex;
					<>1__state = -2;
					<__lstRes>5__2 = default;
					<__assetPaths>5__3 = default;
					((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__lstRes>5__2 = default;
				<__assetPaths>5__3 = default;
				((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((GameObject)(gameObject));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private static AssetScopeBinder.LoaderLease AcquireInstanceLoader(string scopeKind, string loaderName)
		{
			int num = 1;
			object obj = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				default:
					text2 = (string.IsNullOrEmpty(loaderName) ? "default" : loaderName);
					break;
				case 0:
				{
					string text = (string)obj;
					return AssetScopeBinder.AcquireLoader((string)(ZString.Format((string)("ui_{0}_{1}"), (string)(scopeKind), (string)(text))));
				}
				}
				obj = text2;
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<LoadAssetAsync>d__1<>))]
		public override ETTask<T> LoadAssetAsync<T>(string resLoadPath, string loaderName)
		{
			<LoadAssetAsync>d__1<T> stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<T>.Create();
			stateMachine.<>4__this = this;
			stateMachine.resLoadPath = resLoadPath;
			stateMachine.loaderName = loaderName;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<DoLoadAssetAsync>d__2<>))]
		protected ETTask<T> DoLoadAssetAsync<T>(string resLoadPath, string loaderName) where T : UnityEngine.Object
		{
			<DoLoadAssetAsync>d__2<T> stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<T>.Create();
			stateMachine.<>4__this = this;
			stateMachine.resLoadPath = resLoadPath;
			stateMachine.loaderName = loaderName;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public override T LoadAsset<T>(string resLoadPath)
		{
			if (string.IsNullOrEmpty(resLoadPath))
			{
				Log.Error((string)(ZString.Format((string)("LoadAsset {0}: resLoadPath is null or empty"), (string)("VGameUILoader"))));
				return null;
			}
			VGameUILoadHandle vGameUILoadHandle = VGameLoadHandleHelper.GetLoad((string)(resLoadPath));
			((VGameUILoadHandle)(vGameUILoadHandle)).AddRefCount();
			bool flag = (byte)(0) != 0;
			try
			{
				T val = EnsureLoadedIntoLoader<T>(resLoadPath, resLoadPath);
				if ((UnityEngine.Object)(val) == (UnityEngine.Object)(null))
				{
					Log.Error((string)(ZString.Format((string)("[VGameUILoader] Loader completed but AssetCache has no asset: {0}"), (string)(resLoadPath))));
					return null;
				}
				if (!VGameLoadHandleHelper.AddLoadHandle((UnityEngine.Object)(val), (VGameUILoadHandle)(vGameUILoadHandle)))
				{
					return null;
				}
				((VGameUILoadHandle)(vGameUILoadHandle)).ResetHandle((UnityEngine.Object)(val));
				flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				return val;
			}
			catch (Exception ex)
			{
				Log.Error((string)(ZString.Format((string)("[VGameUILoader] Sync load asset failed, path={0}, error={1}"), (string)(resLoadPath), (Exception)(ex))));
				return null;
			}
			finally
			{
				if (!flag)
				{
					((VGameUILoadHandle)(vGameUILoadHandle)).RemoveRefCount();
				}
			}
		}

		[AsyncStateMachine(typeof(<InstantiatePanelGameObjectAsync>d__4))]
		public unsafe override ETTask<GameObject> InstantiatePanelGameObjectAsync(string loaderName, string resLoadPath, BasePanel uIBase, ParamVo paramVo)
		{
			<InstantiatePanelGameObjectAsync>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<GameObject>.Create();
			obj.<>4__this = this;
			obj.loaderName = loaderName;
			obj.resLoadPath = resLoadPath;
			obj.uIBase = uIBase;
			obj.paramVo = paramVo;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<GameObject>*)((nint)(&obj.<>t__builder)))->Start(ref *(VGameUILoader.<InstantiatePanelGameObjectAsync>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<GameObject>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<InstantiateGameObjectAsync>d__5))]
		public unsafe override ETTask<GameObject> InstantiateGameObjectAsync(string resLoadPath, string loaderName)
		{
			<InstantiateGameObjectAsync>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<GameObject>.Create();
			obj.<>4__this = this;
			obj.resLoadPath = resLoadPath;
			obj.loaderName = loaderName;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<GameObject>*)((nint)(&obj.<>t__builder)))->Start(ref *(VGameUILoader.<InstantiateGameObjectAsync>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<GameObject>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public unsafe override GameObject InstantiateGameObject(string resLoadPath)
		{
			int num = 0;
			AssetScopeBinder.LoaderLease loaderLease = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					loaderLease = VGameUILoader.AcquireInstanceLoader((string)("object"), (string)(resLoadPath));
					if (((AssetScopeBinder.LoaderLease*)((nint)(&loaderLease)))->IsValid)
					{
						num = 3;
						break;
					}
					return null;
				default:
					num = ((!string.IsNullOrEmpty(resLoadPath)) ? 2 : 1);
					break;
				case 1:
					Log.Error((string)(ZString.Format((string)("InstantiateGameObject {0}: resLoadPath is null or empty"), (string)("VGameUILoader"))));
					return null;
				case 3:
				{
					bool flag = (byte)(0) != 0;
					try
					{
						switch (0)
						{
						default:
						{
							GameObject gameObject = ((VGameUILoader)(this)).InstantiateGameObjectWithLease((string)(resLoadPath), (loaderLease));
							flag = (UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null);
							return gameObject;
						}
						}
					}
					finally
					{
						if (!flag)
						{
							switch (0)
							{
							default:
								AssetScopeBinder.Release((loaderLease));
								break;
							}
						}
					}
				}
				}
			}
		}

		[AsyncStateMachine(typeof(<InstantiateGameObjectWithLeaseAsync>d__7))]
		private unsafe ETTask<GameObject> InstantiateGameObjectWithLeaseAsync(string resLoadPath, AssetScopeBinder.LoaderLease lease)
		{
			<InstantiateGameObjectWithLeaseAsync>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<GameObject>.Create();
			obj.<>4__this = this;
			obj.resLoadPath = resLoadPath;
			obj.lease = lease;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<GameObject>*)((nint)(&obj.<>t__builder)))->Start(ref *(VGameUILoader.<InstantiateGameObjectWithLeaseAsync>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<GameObject>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<InstantiateLoadedGameObjectWithLeaseAsync>d__8))]
		private unsafe ETTask<GameObject> InstantiateLoadedGameObjectWithLeaseAsync(GameObject asset, AssetScopeBinder.LoaderLease lease)
		{
			<InstantiateLoadedGameObjectWithLeaseAsync>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<GameObject>.Create();
			obj.asset = asset;
			obj.lease = lease;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<GameObject>*)((nint)(&obj.<>t__builder)))->Start(ref *(VGameUILoader.<InstantiateLoadedGameObjectWithLeaseAsync>d__8*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<GameObject>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private GameObject InstantiateGameObjectWithLease(string resLoadPath, AssetScopeBinder.LoaderLease lease)
		{
			GameObject gameObject = default;
			GameObject gameObject2 = default;
						goto __obf_state_346_default;
			__obf_state_346_1:
				if (!AssetScopeBinder.Bind((UnityEngine.Component)(((GameObject)(gameObject)).transform), (lease)))
				{
					goto __obf_state_346_0;
				}
				return gameObject;
			__obf_state_346_default:
				gameObject2 = ((VGameUILoader)(this)).EnsureLoadedAssetIntoLoader<GameObject>((string)(resLoadPath), (string)(lease.Loader.Name));
				if (!(UnityEngine.Object)(gameObject2) == (UnityEngine.Object)(null))
				{
					goto __obf_state_346_2;
				}
				return null;
			__obf_state_346_2:
				gameObject = UnityEngine.Object.Instantiate((GameObject)(gameObject2));
				if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
				{
					goto __obf_state_346_1;
				}
				return null;
			__obf_state_346_0:
				UnityEngine.Object.Destroy((UnityEngine.Object)(gameObject));
				return null;


		}

		[AsyncStateMachine(typeof(<EnsureLoadedAssetIntoLoaderAsync>d__10<>))]
		private ETTask<T> EnsureLoadedAssetIntoLoaderAsync<T>(string path, string loaderName) where T : UnityEngine.Object
		{
			<EnsureLoadedAssetIntoLoaderAsync>d__10<T> stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<T>.Create();
			stateMachine.<>4__this = this;
			stateMachine.path = path;
			stateMachine.loaderName = loaderName;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		private T EnsureLoadedAssetIntoLoader<T>(string path, string loaderName) where T : UnityEngine.Object
		{
			return EnsureLoadedIntoLoader<T>(loaderName, path);
		}

		public override void Release(UnityEngine.Object obj)
		{
			int num = 2;
			VGameUILoadHandle vGameUILoadHandle = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((VGameUILoadHandle)(vGameUILoadHandle)).RemoveRefCount();
					return;
				}
				VGameUILoadHandle vGameUILoadHandle2 = VGameLoadHandleHelper.GetLoadHandle((UnityEngine.Object)(obj));
				if (vGameUILoadHandle2 == null)
				{
					vGameUILoadHandle = vGameUILoadHandle2;
					num = 1;
				}
				else
				{
					vGameUILoadHandle = vGameUILoadHandle2;
					num = 0;
				}
			}
		}

		public override void ReleaseInstantiate(GameObject gameObject)
		{
			AssetScopeBinder.Release((GameObject)(gameObject));
		}

		protected ALoader GetLoader(string name)
		{
			return ((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).Get((string)(name), (((byte)(1))) != 0, (((byte)(0))) != 0);
		}

		[AsyncStateMachine(typeof(<LoadPanelResourcesAsync>d__15))]
		private unsafe ETTask<GameObject> LoadPanelResourcesAsync(ALoader loader, string resLoadPath, BasePanel uIBase, ParamVo paramVo)
		{
			<LoadPanelResourcesAsync>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<GameObject>.Create();
			obj.loader = loader;
			obj.resLoadPath = resLoadPath;
			obj.uIBase = uIBase;
			obj.paramVo = paramVo;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<GameObject>*)((nint)(&obj.<>t__builder)))->Start(ref *(VGameUILoader.<LoadPanelResourcesAsync>d__15*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<GameObject>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnsureLoadedIntoLoaderAsync>d__16<>))]
		private unsafe ETTask EnsureLoadedIntoLoaderAsync<T>(string loaderName, string path) where T : class
		{
			<EnsureLoadedIntoLoaderAsync>d__16<T> stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.loaderName = loaderName;
			stateMachine.path = path;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&stateMachine.<>t__builder)))->Task;
		}

		private T EnsureLoadedIntoLoader<T>(string loaderName, string path) where T : class
		{
			if (string.IsNullOrEmpty(path))
			{
				return null;
			}
			return (((VGameUILoader)(this)).GetLoader((string)(loaderName)) ?? throw new InvalidOperationException(ZString.Format((string)("[VGameUILoader] Loader unavailable: {0}"), (string)(loaderName)))).Load<T>(path);
		}
	}
}
