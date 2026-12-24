namespace VGame.Mono
{
	public class ResManager
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <InstantiatePrefabAsync>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<GameObject> <>t__builder;

			public GameObject prefab;

			public Transform parent;

			public bool worldPositionStays;

			private AsyncInstantiateOperation<GameObject> <request>5__2;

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
					int num2 = ((num == 0) ? 6 : 3);
					GameObject gameObject2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							gameObject = null;
							break;
						case 9:
							((Transform)(((GameObject)(gameObject2)).transform)).localPosition = (((Transform)(((GameObject)(prefab)).transform)).localPosition);
							goto IL_01de;
						default:
							num2 = ((!(UnityEngine.Object)(prefab) == (UnityEngine.Object)(null)) ? 11 : 8);
							continue;
						case 4:
							((AsyncInstantiateOperation<GameObject>)(<request>5__2)).WaitForCompletion();
							goto IL_02fc;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0177;
						case 12:
							((ETTask)(eTTask)).GetResult();
							goto IL_023f;
						case 7:
							if (!((AsyncInstantiateOperation<GameObject>)(<request>5__2)).isDone)
							{
								num2 = 15;
								continue;
							}
							goto IL_02fc;
						case 1:
							((Transform)(((GameObject)(gameObject2)).transform)).position = (((Transform)(((GameObject)(prefab)).transform)).position);
							goto IL_01de;
						case 11:
							<request>5__2 = UnityEngine.Object.InstantiateAsync((GameObject)(prefab), (Transform)(parent));
							goto IL_023f;
						case 5:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_0177;
						case 15:
							num2 = ((ET.Singleton<TimerComponent>.Instance != null) ? 5 : 4);
							continue;
						case 14:
							gameObject2 = ((AsyncInstantiateOperation<GameObject>)(<request>5__2)).Result[0];
							num2 = ((!worldPositionStays) ? 9 : 1);
							continue;
						case 8:
							Log.Error((string)("Prefab is null."));
							gameObject = null;
							break;
						case 10:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 13:
							num2 = ((((AsyncInstantiateOperation<GameObject>)(<request>5__2)).Result.Length != 0) ? 14 : 2);
							continue;
						case 0:
							{
								gameObject = gameObject2;
								break;
							}
							IL_0177:
							num2 = 12;
							continue;
							IL_02fc:
							num2 = 13;
							continue;
							IL_01de:
							num2 = 0;
							continue;
							IL_023f:
							num2 = 7;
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
					<request>5__2 = null;
					((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<request>5__2 = null;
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
		private struct <InstantiatePrefabByPathAsync>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<GameObject> <>t__builder;

			public string path;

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
					int num2 = ((num == 0) ? 4 : 3);
					ETTask<GameObject> eTTask = default;
					GameObject gameObject2 = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = (ETTask<GameObject>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008b;
						case 6:
							gameObject = null;
							break;
						default:
							num2 = ((!string.IsNullOrEmpty(path)) ? 0 : 2);
							continue;
						case 0:
							gameObject2 = AssetCache.GetCachedAssetAutoLoad<GameObject>((string)(path));
							num2 = ((!(UnityEngine.Object)(gameObject2) == (UnityEngine.Object)(null)) ? 7 : 6);
							continue;
						case 7:
							eTTask = ((ETTask<GameObject>)(ResManager.InstantiatePrefabAsync((GameObject)(gameObject2), (Transform)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask<GameObject>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_008b;
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<GameObject>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							gameObject = null;
							break;
						case 1:
							{
								gameObject = ((ETTask<GameObject>)(eTTask)).GetResult();
								break;
							}
							IL_008b:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <InstantiatePrefabsAsync>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<GameObject[]> <>t__builder;

			public GameObject prefab;

			public int num;

			public Transform parent;

			public bool worldPositionStays;

			private AsyncInstantiateOperation<GameObject> <request>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GameObject[] array;
				try
				{
					int num2 = ((num != 0) ? 5 : 8);
					GameObject gameObject = default;
					int num3 = default;
					GameObject[] array2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 10:
							((AsyncInstantiateOperation<GameObject>)(<request>5__2)).WaitForCompletion();
							goto IL_0172;
						case 9:
							((Transform)(((GameObject)(gameObject)).transform)).localPosition = (((Transform)(((GameObject)(prefab)).transform)).localPosition);
							goto IL_0316;
						case 13:
							<request>5__2 = UnityEngine.Object.InstantiateAsync((GameObject)(prefab), (this.num), (Transform)(parent));
							goto IL_0166;
						case 3:
							num3 = ExprUtility.Add((num3), (1));
							goto IL_027c;
						case 16:
							gameObject = array2[num3];
							num2 = (worldPositionStays ? 1 : 9);
							continue;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_015a;
						case 17:
							if (!((AsyncInstantiateOperation<GameObject>)(<request>5__2)).isDone)
							{
								num2 = 7;
								continue;
							}
							goto IL_0172;
						default:
							num2 = ((UnityEngine.Object)(prefab) == (UnityEngine.Object)(null) ? 11 : 13);
							continue;
						case 18:
							array = null;
							break;
						case 11:
							Log.Error((string)("Prefab is null."));
							array = null;
							break;
						case 7:
							num2 = ((ET.Singleton<TimerComponent>.Instance == null) ? 10 : 6);
							continue;
						case 6:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_015a;
						case 0:
							array2 = ((AsyncInstantiateOperation<GameObject>)(<request>5__2)).Result;
							num3 = 0;
							goto IL_027c;
						case 14:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<GameObject[]>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 12:
							num2 = ((num3 >= array2.Length) ? 2 : 16);
							continue;
						case 15:
							num2 = ((((AsyncInstantiateOperation<GameObject>)(<request>5__2)).Result.Length != 0) ? 0 : 18);
							continue;
						case 4:
							((ETTask)(eTTask)).GetResult();
							goto IL_0166;
						case 1:
							((Transform)(((GameObject)(gameObject)).transform)).position = (((Transform)(((GameObject)(prefab)).transform)).position);
							goto IL_0316;
						case 2:
							{
								array = ((AsyncInstantiateOperation<GameObject>)(<request>5__2)).Result;
								break;
							}
							IL_015a:
							num2 = 4;
							continue;
							IL_0172:
							num2 = 15;
							continue;
							IL_027c:
							num2 = 12;
							continue;
							IL_0166:
							num2 = 17;
							continue;
							IL_0316:
							num2 = 3;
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
					<request>5__2 = null;
					((ETAsyncTaskMethodBuilder<GameObject[]>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<request>5__2 = null;
				((ETAsyncTaskMethodBuilder<GameObject[]>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((array));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<GameObject[]>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadAsync>d__8<T> : IAsyncStateMachine where T : UnityEngine.Object
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<T> <>t__builder;

			public string path;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				T result;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_00fc;
					}
					T cachedAssetAutoLoad = AssetCache.GetCachedAssetAutoLoad<T>(path);
					if (!(UnityEngine.Object)(cachedAssetAutoLoad) != (UnityEngine.Object)(null))
					{
						ALoader aLoader = ((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).Get((string)(ZString.Format((string)("dynamic_{0}"), (string)(path))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0);
						((ALoader)(aLoader)).AddLoadTask((string)(path));
						awaiter = ((ETTask)(((ALoader)(aLoader)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
						if (!((ETTask)(awaiter)).IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00fc;
					}
					result = cachedAssetAutoLoad;
					goto end_IL_0007;
					IL_00fc:
					((ETTask)(awaiter)).GetResult();
					cachedAssetAutoLoad = AssetCache.GetCachedAssetAutoLoad<T>(path);
					result = cachedAssetAutoLoad;
					end_IL_0007:;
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

		public static Encoding UTF8noBom = new UTF8Encoding((byte)(0) != 0);

		public unsafe static GameObject LoadPrefab(string path)
		{
			int num = 1;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = (Application.isPlaying ? 0 : 2);
					continue;
				case 2:
				{
					AsyncOperationHandle<GameObject> asyncOperationHandle = Addressables.LoadAssetAsync<GameObject>((path));
					gameObject = ((AsyncOperationHandle<GameObject>*)((nint)(&asyncOperationHandle)))->WaitForCompletion();
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					break;
				}
				case 3:
				{
					object[] array = new object[1];
					array[ExprUtility.Multiply((-1691519837), (0))] = path;
					UnityEngine.Debug.LogErrorFormat((string)("Prefab not exist: {0}"), (array));
					break;
				}
				case 0:
					Log.Warning((string)(ZString.Format((string)("load asset({0}) synchronously in game is not allowed"), (string)(path))));
					return null;
				default:
					gameObject = AssetCache.GetCachedAssetAutoLoad<GameObject>((string)(path));
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						return gameObject;
					}
					num = 4;
					continue;
				}
				break;
			}
			return gameObject;
		}

		public static bool AssetExist(string key)
		{
			return ResLoader.AssetExists((string)(key));
		}

		public static bool _assetExists(string key)
		{
			return ResLoader.LocateAsset((string)(key));
		}

		public static GameObject InstantiatePrefabByPath(string path)
		{
			GameObject gameObject = default;
						goto __obf_state_138_default;
			__obf_state_138_default:
				if (!string.IsNullOrEmpty(path))
				{
					goto __obf_state_138_0;
				}
				return null;
			__obf_state_138_0:
				gameObject = AssetCache.GetCachedAssetAutoLoad<GameObject>((string)(path));
				if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
				{
					goto __obf_state_138_2;
				}
				return null;
			__obf_state_138_2:
				return UnityEngine.Object.Instantiate((GameObject)(gameObject));


		}

		[AsyncStateMachine(typeof(<InstantiatePrefabByPathAsync>d__5))]
		public unsafe static ETTask<GameObject> InstantiatePrefabByPathAsync(string path)
		{
			<InstantiatePrefabByPathAsync>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<GameObject>.Create();
			obj.path = path;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<GameObject>*)((nint)(&obj.<>t__builder)))->Start(ref *(ResManager.<InstantiatePrefabByPathAsync>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<GameObject>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<InstantiatePrefabsAsync>d__6))]
		public unsafe static ETTask<GameObject[]> InstantiatePrefabsAsync(GameObject prefab, int num, Transform parent = null, bool worldPositionStays = false)
		{
			<InstantiatePrefabsAsync>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<GameObject[]>.Create();
			obj.prefab = prefab;
			obj.num = num;
			obj.parent = parent;
			obj.worldPositionStays = worldPositionStays;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<GameObject[]>*)((nint)(&obj.<>t__builder)))->Start(ref *(ResManager.<InstantiatePrefabsAsync>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<GameObject[]>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<InstantiatePrefabAsync>d__7))]
		public unsafe static ETTask<GameObject> InstantiatePrefabAsync(GameObject prefab, Transform parent = null, bool worldPositionStays = false)
		{
			<InstantiatePrefabAsync>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<GameObject>.Create();
			obj.prefab = prefab;
			obj.parent = parent;
			obj.worldPositionStays = worldPositionStays;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<GameObject>*)((nint)(&obj.<>t__builder)))->Start(ref *(ResManager.<InstantiatePrefabAsync>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<GameObject>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadAsync>d__8<>))]
		public static ETTask<T> LoadAsync<T>(string path) where T : UnityEngine.Object
		{
			<LoadAsync>d__8<T> stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<T>.Create();
			stateMachine.path = path;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public static T Load<T>(string path) where T : class
		{
			T cachedAssetAutoLoad = AssetCache.GetCachedAssetAutoLoad<T>(path);
			if (cachedAssetAutoLoad != null)
			{
				return cachedAssetAutoLoad;
			}
			return ((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).Get((string)(ZString.Format((string)("dynamic_{0}"), (string)(path))), (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0).Load<T>(path);
		}

		public unsafe static T Load<T>(string path, UnityEngine.Component owner) where T : class
		{
			if ((UnityEngine.Object)(owner) == (UnityEngine.Object)(null))
			{
				return Load<T>(path);
			}
			if (string.IsNullOrEmpty(path))
			{
				return null;
			}
			AssetScopeBinder.LoaderLease loaderLease = AssetScopeBinder.GetOrBindLoader((UnityEngine.Component)(owner), (string)("owned_go"));
			if (!((AssetScopeBinder.LoaderLease*)((nint)(&loaderLease)))->IsValid)
			{
				return null;
			}
			return loaderLease.Loader.Load<T>(path);
		}

		public static object Load(string path)
		{
			return ((ALoader)(((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).Get((string)(ZString.Format((string)("dynamic_{0}"), (string)(path))), (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Load<object>((string)(path));
		}

		public static void Release(object obj)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (obj is UnityEngine.Object)
					{
						break;
					}
					return;
				case 0:
					Addressables.Release((obj));
					return;
				}
				num = 0;
			}
		}
	}
}
