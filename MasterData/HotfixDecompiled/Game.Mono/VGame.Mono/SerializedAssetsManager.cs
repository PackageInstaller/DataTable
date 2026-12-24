namespace VGame.Mono
{
	public static class SerializedAssetsManager
	{
		private class DependenciesAssetInfo
		{
			public List<string> AssetNames = new List<string>(0x23965891 ^ 597055631);
		}

		private class SerializedAsset
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <WaitLoadEnd>d__5 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public SerializedAsset <>4__this;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					SerializedAsset serializedAsset = <>4__this;
					try
					{
						if (num != 0)
						{
							goto IL_00ae;
						}
						int num2 = 1;
						goto IL_0034;
						IL_0034:
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								if (serializedAsset.IsLoaded)
								{
									goto end_IL_0034;
								}
								num2 = 3;
								continue;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0054;
							case 4:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 2:
								((ETTask)(eTTask)).GetResult();
								break;
							default:
								{
									eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((16), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 4;
										continue;
									}
									goto IL_0054;
								}
								IL_0054:
								num2 = 2;
								continue;
							}
							goto IL_00ae;
							continue;
							end_IL_0034:
							break;
						}
						goto end_IL_002b;
						IL_00ae:
						num2 = 0;
						goto IL_0034;
						end_IL_002b:;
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

			public UnityEngine.Object Asset;

			public int RefCount;

			public bool IsLoaded;

			public bool IsCloneAsset;

			public bool CanRelease = (byte)(1) != 0;

			[AsyncStateMachine(typeof(<WaitLoadEnd>d__5))]
			public unsafe ETTask WaitLoadEnd()
			{
				<WaitLoadEnd>d__5 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SerializedAssetsManager.SerializedAsset.<WaitLoadEnd>d__5*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadAssetAsync>d__11<T> : IAsyncStateMachine where T : UnityEngine.Object
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<T> <>t__builder;

			public string key;

			public GameObject rootObject;

			public bool isAsync;

			public bool canRelease;

			private SerializedAsset <serializedAsset>5__2;

			private object <>u__1;

			private SerializedAsset <>7__wrap2;

			private TaskAwaiter<T> <>u__2;

			private void MoveNext()
			{
				int num = <>1__state;
				T result2;
				try
				{
					ETTask awaiter;
					if (num != 0)
					{
						TaskAwaiter<T> awaiter2;
						if (num != (1))
						{
							<serializedAsset>5__2 = null;
							if (_assetCache.TryGetValue(key, out <serializedAsset>5__2))
							{
								if (!<serializedAsset>5__2.IsLoaded)
								{
									awaiter = ((ETTask)(((SerializedAssetsManager.SerializedAsset)(<serializedAsset>5__2)).WaitLoadEnd())).GetAwaiter();
									if (!((ETTask)(awaiter)).IsCompleted)
									{
										num = (<>1__state = 0);
										<>u__1 = awaiter;
										<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
										return;
									}
									goto IL_00c5;
								}
								goto IL_00d0;
							}
							<serializedAsset>5__2 = SerializedAssetsManager.GetSerializeAsset();
							<serializedAsset>5__2.IsLoaded = (byte)(0) != 0;
							_assetCache[key] = <serializedAsset>5__2;
							AsyncOperationHandle<T> asyncOperationHandle = Addressables.LoadAssetAsync<T>(key);
							if (!isAsync)
							{
								<serializedAsset>5__2.Asset = asyncOperationHandle.WaitForCompletion();
								goto IL_021b;
							}
							<>7__wrap2 = <serializedAsset>5__2;
							awaiter2 = asyncOperationHandle.Task.GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (<>1__state = 1);
								<>u__2 = awaiter2;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
						}
						else
						{
							awaiter2 = <>u__2;
							<>u__2 = default;
							num = (<>1__state = -1);
						}
						T result = awaiter2.GetResult();
						<>7__wrap2.Asset = result;
						<>7__wrap2 = null;
						goto IL_021b;
					}
					awaiter = (ETTask)<>u__1;
					<>u__1 = null;
					num = (<>1__state = -1);
					goto IL_00c5;
					IL_021b:
					<serializedAsset>5__2.RefCount = 1;
					<serializedAsset>5__2.IsLoaded = (byte)(1) != 0;
					<serializedAsset>5__2.IsCloneAsset = (byte)(0) != 0;
					<serializedAsset>5__2.CanRelease = canRelease;
					SerializedAssetsManager.RegistAsset((GameObject)(rootObject), (string)(key));
					result2 = (T)<serializedAsset>5__2.Asset;
					goto end_IL_0007;
					IL_00c5:
					((ETTask)(awaiter)).GetResult();
					goto IL_00d0;
					IL_00d0:
					if (SerializedAssetsManager.RegistAsset((GameObject)(rootObject), (string)(key)))
					{
						<serializedAsset>5__2.RefCount += 1;
					}
					result2 = (T)<serializedAsset>5__2.Asset;
					end_IL_0007:;
				}
				catch (Exception exception)
				{
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<serializedAsset>5__2 = null;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<serializedAsset>5__2 = null;
				<>t__builder.SetResult(result2);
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
		private struct <LoadSprite>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<Sprite> <>t__builder;

			public string spriteKey;

			public GameObject rootObject;

			public string spriteAtlasKey;

			public bool isAsync;

			private SerializedAsset <serializedAsset>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Sprite sprite;
				try
				{
					int num2 = ((num != 0) ? 4 : 0);
					ETTask eTTask = default;
					ETTask<SpriteAtlas> eTTask2 = default;
					Sprite sprite2 = default;
					while (true)
					{
						switch (num2)
						{
						case 15:
						{
							string[] array = new string[6];
							array[0] = "PrefabSerializer Load Sprite Failed : ";
							array[1] = spriteAtlasKey;
							array[2] = " ";
							array[3] = spriteKey;
							array[ExprUtility.Add((2018297415), (-2018297411))] = " ";
							array[5] = ((UnityEngine.Object)(rootObject)).name;
							UnityEngine.Debug.LogWarning((string.Concat(array)));
							goto IL_03bb;
						}
						case 1:
							if (SerializedAssetsManager.RegistAsset((GameObject)(rootObject), (string)(spriteKey)))
							{
								num2 = 5;
								continue;
							}
							goto IL_010a;
						default:
							num2 = ((num == (1)) ? 6 : 10);
							continue;
						case 10:
							num2 = ((!_assetCache.TryGetValue(spriteKey, out <serializedAsset>5__2)) ? 3 : 7);
							continue;
						case 9:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<Sprite>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							if (!<serializedAsset>5__2.IsLoaded)
							{
								num2 = 8;
								continue;
							}
							goto IL_0116;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0239;
						case 13:
							sprite = (Sprite)<serializedAsset>5__2.Asset;
							break;
						case 3:
							<serializedAsset>5__2 = SerializedAssetsManager.GetSerializeAsset();
							<serializedAsset>5__2.RefCount = 1;
							<serializedAsset>5__2.IsLoaded = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							_assetCache[spriteKey] = <serializedAsset>5__2;
							eTTask2 = ((ETTask<SpriteAtlas>)(SerializedAssetsManager.LoadAssetAsync<SpriteAtlas>((string)(spriteAtlasKey), (GameObject)(rootObject), ((isAsync ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask<SpriteAtlas>)(eTTask2)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_01e9;
						case 5:
							<serializedAsset>5__2.RefCount += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_010a;
						case 8:
							eTTask = ((ETTask)(((SerializedAssetsManager.SerializedAsset)(<serializedAsset>5__2)).WaitLoadEnd())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_0239;
						case 11:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<Sprite>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<SpriteAtlas>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 14:
							sprite2 = ((SpriteAtlas)(((ETTask<SpriteAtlas>)(eTTask2)).GetResult())).GetSprite((string)(spriteKey));
							<serializedAsset>5__2.Asset = sprite2;
							<serializedAsset>5__2.IsLoaded = (byte)(1) != 0;
							<serializedAsset>5__2.IsCloneAsset = (byte)(1) != 0;
							SerializedAssetsManager.RegistAsset((GameObject)(rootObject), (string)(spriteKey));
							if ((UnityEngine.Object)(sprite2) == (UnityEngine.Object)(null))
							{
								num2 = 15;
								continue;
							}
							goto IL_03bb;
						case 6:
							eTTask2 = (ETTask<SpriteAtlas>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01e9;
						case 2:
							((ETTask)(eTTask)).GetResult();
							goto IL_0116;
						case 12:
							{
								sprite = sprite2;
								break;
							}
							IL_03bb:
							num2 = 12;
							continue;
							IL_010a:
							num2 = 13;
							continue;
							IL_01e9:
							num2 = 14;
							continue;
							IL_0239:
							num2 = 2;
							continue;
							IL_0116:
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
					<serializedAsset>5__2 = null;
					((ETAsyncTaskMethodBuilder<Sprite>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<serializedAsset>5__2 = null;
				((ETAsyncTaskMethodBuilder<Sprite>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((Sprite)(sprite));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<Sprite>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private static Dictionary<GameObject, DependenciesAssetInfo> _obj2AssetsMap;

		private static List<GameObject> _instantiatedAssets;

		private static Dictionary<string, SerializedAsset> _assetCache;

		private static Stack<SerializedAsset> _serializeAssetCache;

		private static Stack<DependenciesAssetInfo> _dependenciesAssetCache;

		private static Dictionary<int, List<GameObject>> _instantatedObjCache;

		private static GameObject _instantiatedObjCacheRoot;

		private static List<string> _removeList;

		static SerializedAssetsManager()
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					_instantiatedObjCacheRoot = new GameObject("InstantiatedObjCacheRoot");
					((GameObject)(_instantiatedObjCacheRoot)).SetActive((((byte)(0))) != 0);
					UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(_instantiatedObjCacheRoot));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0032;
				case 3:
					if (num3 >= 10)
					{
						return;
					}
					num = 4;
					continue;
				case 4:
					_dependenciesAssetCache.Push(new DependenciesAssetInfo());
					num3 += 1;
					goto IL_0138;
				case 0:
					num = ((num2 >= 300) ? 6 : 1);
					continue;
				case 6:
					num3 = 0;
					goto IL_0138;
				case 1:
					{
						_serializeAssetCache.Push(new SerializedAsset());
						num2 += 1;
						goto IL_0032;
					}
					IL_0032:
					num = 0;
					continue;
					IL_0138:
					num = 3;
					continue;
				}
				_obj2AssetsMap = new Dictionary<GameObject, DependenciesAssetInfo>();
				_instantiatedAssets = new List<GameObject>();
				_assetCache = new Dictionary<string, SerializedAsset>();
				_serializeAssetCache = new Stack<SerializedAsset>(300);
				_dependenciesAssetCache = new Stack<DependenciesAssetInfo>(10);
				_instantatedObjCache = new Dictionary<int, List<GameObject>>();
				_removeList = new List<string>();
				if (Application.isPlaying)
				{
					num = 5;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<LoadAssetAsync>d__11<>))]
		public static ETTask<T> LoadAssetAsync<T>(string key, GameObject rootObject, bool isAsync, bool canRelease = true) where T : UnityEngine.Object
		{
			<LoadAssetAsync>d__11<T> stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<T>.Create();
			stateMachine.key = key;
			stateMachine.rootObject = rootObject;
			stateMachine.isAsync = isAsync;
			stateMachine.canRelease = canRelease;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<LoadSprite>d__12))]
		public unsafe static ETTask<Sprite> LoadSprite(string spriteAtlasKey, string spriteKey, GameObject rootObject, bool isAsync)
		{
			<LoadSprite>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<Sprite>.Create();
			obj.spriteAtlasKey = spriteAtlasKey;
			obj.spriteKey = spriteKey;
			obj.rootObject = rootObject;
			obj.isAsync = isAsync;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<Sprite>*)((nint)(&obj.<>t__builder)))->Start(ref *(SerializedAssetsManager.<LoadSprite>d__12*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<Sprite>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool RegistAsset(GameObject root, string key)
		{
			int num = 0;
			DependenciesAssetInfo value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_obj2AssetsMap.TryGetValue(root, out value))
					{
						num = 4;
						break;
					}
					goto IL_004b;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = (value.AssetNames.Contains(key) ? 1 : 2);
					break;
				case 4:
					value = SerializedAssetsManager.GetDependenciesAssetInfo();
					_obj2AssetsMap[root] = value;
					goto IL_004b;
				case 2:
					{
						value.AssetNames.Add(key);
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_004b:
					num = 3;
					break;
				}
			}
		}

		public static void RegistInstantiatedObject(GameObject asset)
		{
			_instantiatedAssets.Add(asset);
		}

		public static void RegistRootObject(GameObject root)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					if (!_obj2AssetsMap.TryGetValue(root, out var _))
					{
						break;
					}
					return;
				}
				case 0:
				{
					DependenciesAssetInfo dependenciesAssetInfo = SerializedAssetsManager.GetDependenciesAssetInfo();
					_obj2AssetsMap[root] = new DependenciesAssetInfo();
					return;
				}
				}
				num = 0;
			}
		}

		public static bool ReleaseGameObject(GameObject root)
		{
			int num = 1;
			DependenciesAssetInfo value2 = default;
			int num2 = default;
			SerializedAsset value = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					if (_assetCache.TryGetValue(value2.AssetNames[num2], out value))
					{
						num = 5;
						break;
					}
					goto IL_00d8;
				case 5:
					value.RefCount -= 1;
					if (value.CanRelease)
					{
						num = 0;
						break;
					}
					goto IL_00d8;
				case 2:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(value.Asset));
					goto IL_010f;
				case 12:
					Addressables.Release((UnityEngine.Object)(value.Asset));
					goto IL_010f;
				case 11:
					SerializedAssetsManager.ReleaseDependenciesAssetInfo((SerializedAssetsManager.DependenciesAssetInfo)(value2));
					_obj2AssetsMap.Remove(root);
					return (byte)(1) != 0;
				case 7:
					num = ((num2 >= value2.AssetNames.Count) ? 11 : 10);
					break;
				case 6:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f9;
				default:
					num = (_obj2AssetsMap.TryGetValue(root, out value2) ? 6 : 3);
					break;
				case 4:
					num2 += 1;
					goto IL_00f9;
				case 9:
					SerializedAssetsManager.ReleaseSerializeAsset((SerializedAssetsManager.SerializedAsset)(value));
					goto IL_00d8;
				case 8:
					_assetCache.Remove(value2.AssetNames[num2]);
					num = (value.IsCloneAsset ? 2 : 12);
					break;
				case 0:
					if (value.RefCount == 0)
					{
						num = 8;
						break;
					}
					goto IL_00d8;
				case 3:
					{
						return (byte)(0) != 0;
					}
					IL_010f:
					num = 9;
					break;
					IL_00f9:
					num = 7;
					break;
					IL_00d8:
					num = 4;
					break;
				}
			}
		}

		public static void ReleaseAllInstantiatedAssets()
		{
			int num = 1;
			int num4 = default;
			List<GameObject> value = default;
			int num2 = default;
			KeyValuePair<string, SerializedAsset> current = default;
			SerializedAsset value2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((num4 >= _instantiatedAssets.Count) ? 2 : 3);
					break;
				case 3:
					Addressables.ReleaseInstance((GameObject)(_instantiatedAssets[num4]));
					num4 += 1;
					goto IL_002f;
				default:
					num4 = 0;
					goto IL_002f;
				case 2:
					{
						Dictionary<int, List<GameObject>>.Enumerator enumerator = _instantatedObjCache.GetEnumerator();
						try
						{
							while (true)
							{
								IL_015c:
								num = 5;
								while (true)
								{
									switch (num)
									{
									case 3:
										UnityEngine.Object.Destroy((UnityEngine.Object)(value[num2]));
										goto IL_00d3;
									default:
										value = enumerator.Current.Value;
										num2 = 0;
										break;
									case 2:
										if ((UnityEngine.Object)(value[num2]) != (UnityEngine.Object)(null))
										{
											num = 3;
											continue;
										}
										goto IL_00d3;
									case 4:
										num2 += ExprUtility.Xor((-2097817526), (-2097817525));
										break;
									case 0:
										goto IL_0150;
									case 5:
										{
											if (enumerator.MoveNext())
											{
												num = 1;
												continue;
											}
											goto end_IL_009e;
										}
										IL_00d3:
										num = 4;
										continue;
									}
									num = 0;
									continue;
									IL_0150:
									if (num2 < value.Count)
									{
										num = 2;
										continue;
									}
									goto IL_015c;
									continue;
									end_IL_009e:
									break;
								}
								break;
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
						switch (0)
						{
						default:
						{
							_instantatedObjCache.Clear();
							Dictionary<string, SerializedAsset>.Enumerator enumerator2 = _assetCache.GetEnumerator();
							try
							{
								while (true)
								{
									IL_027d:
									num = 1;
									while (true)
									{
										switch (num)
										{
										default:
											current = enumerator2.Current;
											value2 = current.Value;
											num = (value2.IsCloneAsset ? 0 : 3);
											continue;
										case 2:
											_removeList.Add(current.Key);
											Addressables.Release((UnityEngine.Object)(value2.Asset));
											SerializedAssetsManager.ReleaseSerializeAsset((SerializedAssetsManager.SerializedAsset)(value2));
											break;
										case 3:
											if (value2.RefCount == 0)
											{
												num = 2;
												continue;
											}
											break;
										case 0:
											_removeList.Add(current.Key);
											UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(value2.Asset));
											SerializedAssetsManager.ReleaseSerializeAsset((SerializedAssetsManager.SerializedAsset)(value2));
											break;
										case 1:
											if (enumerator2.MoveNext())
											{
												num = 4;
												continue;
											}
											goto end_IL_01eb;
										}
										goto IL_027d;
										continue;
										end_IL_01eb:
										break;
									}
									break;
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 0:
									_assetCache.Remove(_removeList[num3]);
									num3 = ExprUtility.Add((num3), (1));
									goto IL_031d;
								default:
									num3 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_031d;
								case 1:
									num = ((num3 >= _removeList.Count) ? 3 : 0);
									break;
								case 3:
									{
										_removeList.Clear();
										return;
									}
									IL_031d:
									num = 1;
									break;
								}
							}
						}
						}
					}
					IL_002f:
					num = 0;
					break;
				}
			}
		}

		public static void DisableDepenciesAssetRelease(GameObject root)
		{
			int num = 6;
			int num2 = default;
			DependenciesAssetInfo value = default;
			SerializedAsset value2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 < value.AssetNames.Count)
					{
						num = 4;
						continue;
					}
					return;
				default:
					if (!_obj2AssetsMap.TryGetValue(root, out value))
					{
						num = 5;
						continue;
					}
					goto IL_00ef;
				case 0:
					num2 = ExprUtility.Add((num2), (1));
					break;
				case 5:
					value = SerializedAssetsManager.GetDependenciesAssetInfo();
					_obj2AssetsMap[root] = value;
					goto IL_00ef;
				case 3:
					value2.CanRelease = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_00fa;
				case 4:
					if (_assetCache.TryGetValue(value.AssetNames[num2], out value2))
					{
						num = 3;
						continue;
					}
					goto IL_00fa;
				case 1:
					{
						num2 = 0;
						break;
					}
					IL_00ef:
					num = 1;
					continue;
					IL_00fa:
					num = 0;
					continue;
				}
				num = 2;
			}
		}

		public static int GetInstantiatedObjCacheId(int prefabId, int instantiateSerializerId)
		{
			return (prefabId << 16) | instantiateSerializerId;
		}

		public static List<GameObject> GetInstantiatedObjectsFromCache(int instantiateCacheId)
		{
			int num = 1;
			List<GameObject> value = default;
			while (true)
			{
				switch (num)
				{
				default:
					value = null;
					if (_instantatedObjCache.TryGetValue(instantiateCacheId, out value))
					{
						goto IL_0029;
					}
					break;
				case 0:
					_instantatedObjCache.Remove(instantiateCacheId);
					break;
				}
				break;
				IL_0029:
				num = 0;
			}
			return value;
		}

		public static void ReleaseInstantiatedObjectToCache(int instantiateCacheId, List<GameObject> objs)
		{
			if (objs == null)
			{
				return;
			}
			int num = 3;
			int num2 = default;
			List<GameObject> value = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((num2 < objs.Count) ? 0 : 1);
					break;
				case 1:
					num = (_instantatedObjCache.TryGetValue(instantiateCacheId, out value) ? 5 : 2);
					break;
				case 5:
					value.AddRange(objs);
					return;
				default:
					num2 = 0;
					goto IL_0028;
				case 0:
					((Transform)(((GameObject)(objs[num2])).transform)).SetParent((Transform)(((GameObject)(_instantiatedObjCacheRoot)).transform), (((byte)(0))) != 0);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0028;
				case 2:
					{
						_instantatedObjCache[instantiateCacheId] = new List<GameObject>(objs);
						return;
					}
					IL_0028:
					num = 4;
					break;
				}
			}
		}

		private static SerializedAsset GetSerializeAsset()
		{
			int num2 = default;
						goto __obf_state_120_default;
			__obf_state_120_0:
				num2 = 0;
				goto IL_0022;
			__obf_state_120_3:
				if (num2 >= 50)
				{
					goto IL_008e;
				}
				goto __obf_state_120_1;
			__obf_state_120_default:
				if (_serializeAssetCache.Count == 0)
				{
					goto __obf_state_120_0;
				}
				goto IL_008e;
			__obf_state_120_1:
				_serializeAssetCache.Push(new SerializedAsset());
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0022;
			__obf_state_120_2:
				{
					return _serializeAssetCache.Pop();
				}
			IL_008e:
				goto __obf_state_120_2;
			IL_0022:
				goto __obf_state_120_3;


		}

		private static void ReleaseSerializeAsset(SerializedAsset data)
		{
			data.Asset = null;
			data.RefCount = ExprUtility.Multiply((-1691519837), (0));
			data.IsLoaded = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			data.IsCloneAsset = (byte)(0) != 0;
			data.CanRelease = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			_serializeAssetCache.Push(data);
		}

		private static DependenciesAssetInfo GetDependenciesAssetInfo()
		{
			int num2 = default;
						goto __obf_state_121_default;
			__obf_state_121_2:
				num2 = 0;
				goto IL_0057;
			__obf_state_121_4:
				_dependenciesAssetCache.Push(new DependenciesAssetInfo());
				num2 += 1;
				goto IL_0057;
			__obf_state_121_3:
				if (num2 < ExprUtility.Add((-201418147), (201418157)))
				{
					goto __obf_state_121_4;
				}
				goto IL_0099;
			__obf_state_121_default:
				if (_dependenciesAssetCache.Count == 0)
				{
					goto __obf_state_121_2;
				}
				goto IL_0099;
			__obf_state_121_0:
				{
					return _dependenciesAssetCache.Pop();
				}
			IL_0099:
				goto __obf_state_121_0;
			IL_0057:
				goto __obf_state_121_3;


		}

		private static void ReleaseDependenciesAssetInfo(DependenciesAssetInfo data)
		{
			data.AssetNames.Clear();
			_dependenciesAssetCache.Push(data);
		}
	}
}
