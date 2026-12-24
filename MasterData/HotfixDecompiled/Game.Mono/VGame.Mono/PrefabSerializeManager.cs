namespace VGame.Mono
{
	public static class PrefabSerializeManager
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Action<object> <>9__9_0;

			internal void <InitGameObjectCache>b__9_0(object o)
			{
				PrefabSerializeManager.Release((GameObject)(o as GameObject));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <DeSerialize>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<GameObject> <>t__builder;

			public byte[] data;

			public int length;

			public bool isAsync;

			private DeSerializeData <serializeData>5__2;

			private FastBinaryReader <binaryReader>5__3;

			private GameObject <attachObj>5__4;

			private GameObject <rootObj>5__5;

			private PrefabSerializerBase <debuger>5__6;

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
					if (num != 0)
					{
						switch (0)
						{
						}
						<serializeData>5__2 = PrefabSerializeManager.GetDeSerializeData();
						<binaryReader>5__3 = PrefabSerializeManager.GetBinaryReader();
						((FastBinaryReader)(<binaryReader>5__3)).Reset((data), (length));
						<attachObj>5__4 = null;
						<rootObj>5__5 = null;
						<debuger>5__6 = null;
					}
					try
					{
						int num2 = ((num != 0) ? 7 : 3);
						ETTask eTTask = default;
						PrefabSerializerBase prefabSerializerBase = default;
						int num4 = default;
						int num5 = default;
						bool flag = default;
						ComponentMask componentMask = default;
						while (true)
						{
							int num3;
							int num6;
							switch (num2)
							{
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0293;
							case 14:
								prefabSerializerBase = PrefabSerializeManager.GetSerializer((num4));
								if (prefabSerializerBase != null)
								{
									num2 = 13;
									continue;
								}
								throw new Exception();
							case 1:
								num3 = ((FastBinaryReader)(<binaryReader>5__3)).ReadInt();
								if (num3 == 0)
								{
									num4 = num3;
									num2 = 5;
									continue;
								}
								goto IL_03cf;
							case 2:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(<serializeData>5__2.Tasks)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 4;
									continue;
								}
								goto IL_0293;
							case 11:
								((ETTask)(eTTask)).GetResult();
								goto IL_026f;
							case 6:
								num6 = num5;
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								goto IL_03b3;
							default:
								<serializeData>5__2.PrefabId = ((FastBinaryReader)(<binaryReader>5__3)).ReadInt();
								goto IL_0333;
							case 5:
								num6 = num4;
								flag = (byte)(0) != 0;
								componentMask = default;
								((ComponentMask*)((nint)(&componentMask)))->Deserialize((FastBinaryReader)(<binaryReader>5__3));
								if ((UnityEngine.Object)(<attachObj>5__4) == (UnityEngine.Object)(null))
								{
									num5 = num6;
									num2 = 6;
									continue;
								}
								goto IL_03b3;
							case 4:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 12:
								num3 = num4;
								<serializeData>5__2.RootObject = (<rootObj>5__5 = <attachObj>5__4);
								((GameObject)(<rootObj>5__5)).SetActive((((byte)(0))) != 0);
								goto IL_03cf;
							case 13:
								prefabSerializerBase.IsAsync = isAsync;
								((PrefabSerializerBase)(prefabSerializerBase)).DeSerialize((FastBinaryReader)(<binaryReader>5__3), (GameObject)(<attachObj>5__4), (DeSerializeData)(<serializeData>5__2));
								<debuger>5__6 = prefabSerializerBase;
								goto IL_0333;
							case 10:
								num3 = num5;
								<attachObj>5__4 = ((GameObjectCache)(_cache)).Pop((componentMask));
								if (flag)
								{
									num4 = num3;
									num2 = 12;
									continue;
								}
								goto IL_03cf;
							case 8:
								if (isAsync)
								{
									num2 = 2;
									continue;
								}
								goto IL_026f;
							case 0:
								num2 = ((((FastBinaryReader)(<binaryReader>5__3)).CurrentPosition >= ((FastBinaryReader)(<binaryReader>5__3)).Length) ? 8 : 1);
								continue;
							case 9:
								{
									Dictionary<Type, PrefabSerializerBase>.Enumerator enumerator = _serializerMap.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0419:
											num2 = 0;
											while (true)
											{
												switch (num2)
												{
												case 0:
													if (enumerator.MoveNext())
													{
														num2 = 1;
														continue;
													}
													goto end_IL_03f2;
												}
												((PrefabSerializerBase)(enumerator.Current.Value)).AfterDeSerialize((DeSerializeData)(<serializeData>5__2));
												goto IL_0419;
												continue;
												end_IL_03f2:
												break;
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
											case 0:
												((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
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
								}
								IL_0293:
								num2 = 11;
								continue;
								IL_03cf:
								num4 = num3;
								num2 = 14;
								continue;
								IL_0333:
								num2 = 0;
								continue;
								IL_03b3:
								num5 = num6;
								num2 = 10;
								continue;
								IL_026f:
								num2 = 9;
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
							Exception ex2 = ex;
							UnityEngine.Debug.LogError((ex2.Message + "\n" + ex2.StackTrace));
							UnityEngine.Debug.LogError((((UnityEngine.Object)(<attachObj>5__4)).name + "出错了 上一个组件是 ： " + <debuger>5__6.GetType().FullName));
							break;
						}
						}
					}
					switch (0)
					{
					default:
						PrefabSerializeManager.ReleaseDeSerializeData((DeSerializeData)(<serializeData>5__2));
						PrefabSerializeManager.ReleaseBinaryReader((FastBinaryReader)(<binaryReader>5__3));
						SerializedAssetsManager.RegistRootObject((GameObject)(<rootObj>5__5));
						((Transform)(((GameObject)(<rootObj>5__5)).transform)).localScale = (Vector3.one);
						((GameObject)(<rootObj>5__5)).SetActive((((byte)(1))) != 0);
						gameObject = <rootObj>5__5;
						break;
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					<serializeData>5__2 = null;
					<binaryReader>5__3 = null;
					<attachObj>5__4 = null;
					<rootObj>5__5 = null;
					<debuger>5__6 = null;
					((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<serializeData>5__2 = null;
				<binaryReader>5__3 = null;
				<attachObj>5__4 = null;
				<rootObj>5__5 = null;
				<debuger>5__6 = null;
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
		private struct <InitGameObjectCache>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private TaskAwaiter<object> <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 0 : 3);
					TaskAwaiter<object> taskAwaiter = default;
					SerializedPrefabFileNamesData serializedPrefabFileNamesData = default;
					Action<object> releaseFunc = default;
					while (true)
					{
						Action<object> action;
						switch (num2)
						{
						case 4:
							action = (<>c.<>9__9_0 = (object o) =>
							{
								PrefabSerializeManager.Release((GameObject)(o as GameObject));
							});
							goto IL_01af;
						case 3:
							taskAwaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_0163;
						case 1:
							serializedPrefabFileNamesData = (SerializedPrefabFileNamesData)taskAwaiter.GetResult();
							SerializedPrefabMap.Init((string)(Application.streamingAssetsPath), (string)(Application.persistentDataPath), (List<string>)(serializedPrefabFileNamesData.FileAdress), (List<string>)(serializedPrefabFileNamesData.FileNames), (List<SerializedPrefabFileInfo>)(serializedPrefabFileNamesData.FileInfos));
							SerializedPrefabMap.LoadAsyncFunc = LoadAsync;
							SerializedPrefabMap.LoadFunc = Load;
							action = <>c.<>9__9_0;
							if (action == null)
							{
								releaseFunc = action;
								num2 = 4;
								continue;
							}
							goto IL_01af;
						default:
						{
							PrefabSerializeManager.ClearGameObjectCache();
							AsyncOperationHandle<object> asyncOperationHandle = Addressables.LoadAssetAsync<object>(("SerializedPrefab/SerializedPrefabFileNamesData.asset"));
							taskAwaiter = ((AsyncOperationHandle<object>*)((nint)(&asyncOperationHandle)))->Task.GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0163;
						}
						case 5:
							num = (<>1__state = 0);
							<>u__1 = taskAwaiter;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter<object>*)((UIntPtr)(&taskAwaiter)), ref this);
							return;
						case 2:
							{
								SerializedPrefabMap.ReleaseFunc = releaseFunc;
								((GameObjectCache)(_cache)).InitCache((List<ComponentMask>)(serializedPrefabFileNamesData.ComponentMasks), (List<int>)(serializedPrefabFileNamesData.ComponentMasksCount));
								Addressables.Release((SerializedPrefabFileNamesData)(serializedPrefabFileNamesData));
								break;
							}
							IL_01af:
							releaseFunc = action;
							num2 = 2;
							continue;
							IL_0163:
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
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <LoadAsync>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AssetLoadItem item;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask<GameObject> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask<GameObject>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006b;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<GameObject>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							SerializedPrefabFileInfo serializedPrefabFileInfo = SerializedPrefabMap.GetSerializeFileInfoByName((string)(item.path));
							eTTask = ((ETTask<GameObject>)(PrefabSerializeManager.DeSerialize((((IFileStreamReader)(GlobalFileStreamReader.FileStreamReader)).LoadFromFile(((serializedPrefabFileInfo.FileIndex)), (serializedPrefabFileInfo.FileOffset), (serializedPrefabFileInfo.Length))), (serializedPrefabFileInfo.Length), (((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask<GameObject>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_006b;
						}
						case 2:
							{
								GameObject obj = ((ETTask<GameObject>)(eTTask)).GetResult();
								item.obj = obj;
								break;
							}
							IL_006b:
							num2 = 2;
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

		private static Dictionary<Type, PrefabSerializerBase> _serializerMap;

		private static PrefabSerializerBase[] _serializerArray;

		private static Stack<FastBinaryReader> _binaryReaderCache;

		private static Stack<List<Type>> _typeListCache;

		private static GameObjectCache _cache;

		private static Stack<DeSerializeData> _serializeDataCache;

		static PrefabSerializeManager()
		{
			int num = 3;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					_serializerMap = new Dictionary<Type, PrefabSerializerBase>();
					_serializerArray = new PrefabSerializerBase[0x7FE0CA88 ^ 2145438343];
					_binaryReaderCache = new Stack<FastBinaryReader>();
					_typeListCache = new Stack<List<Type>>();
					_cache = new GameObjectCache();
					_serializeDataCache = new Stack<DeSerializeData>(5);
					num2 = 0;
					goto IL_002a;
				case 6:
					num3 = 0;
					goto IL_00fe;
				case 2:
					_typeListCache.Push(new List<Type>(8));
					num3 = ExprUtility.Add((num3), (1));
					goto IL_00fe;
				case 0:
					num = ((num3 < 50) ? 2 : 4);
					break;
				case 1:
					_binaryReaderCache.Push(new FastBinaryReader());
					num2 = ExprUtility.Add((num2), (1));
					goto IL_002a;
				case 5:
					num = ((num2 >= ExprUtility.Multiply((204414885), (71198922))) ? 6 : 1);
					break;
				case 4:
					{
						PrefabSerializeManager.InitSerializer((PrefabSerializerBase)(new GameObjectSerializer()));
						PrefabSerializeManager.InitSerializer((PrefabSerializerBase)(new TransformSerializer()));
						PrefabSerializeManager.InitSerializer((PrefabSerializerBase)(new RectTransformSerializer()));
						PrefabSerializeManager.InitSerializer((PrefabSerializerBase)(new CanvasSerializer()));
						PrefabSerializeManager.InitSerializer((PrefabSerializerBase)(new CanvasRendererSerializer()));
						PrefabSerializeManager.InitSerializer((PrefabSerializerBase)(new AnimatorSerializer()));
						PrefabSerializeManager.InitSerializer((PrefabSerializerBase)(new AnimationSerializer()));
						PrefabSerializeManager.InitSerializer((PrefabSerializerBase)(new CameraSerializer()));
						PrefabSerializeManager.InitSerializer((PrefabSerializerBase)(new SpriteRendererSerializer()));
						PrefabSerializeManager.InitSerializer((PrefabSerializerBase)(new BoxCollider2DSerializer()));
						PrefabSerializeManager.InitSerializer((PrefabSerializerBase)(new ParticleSystemSerializer()));
						PrefabSerializeManager.InitSerializer((PrefabSerializerBase)(new ParticleSystemRendererSerializer()));
						PrefabSerializeManager.InitSerializer((PrefabSerializerBase)(new PlayableDirectorSerializer()));
						PrefabSerializeManager.InitSerializer((PrefabSerializerBase)(new SignalReceiverSerializer()));
						PrefabSerializeManager.InitSerializer((PrefabSerializerBase)(new EffectControllerSerializer()));
						return;
					}
					IL_00fe:
					num = 0;
					break;
					IL_002a:
					num = 5;
					break;
				}
			}
		}

		private static void InitSerializer(PrefabSerializerBase serializer)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					UnityEngine.Debug.LogError(("已经包含该类型 : " + serializer.GetType().FullName + "  " + ((PrefabSerializerBase)(serializer)).ComponentType.FullName));
					return;
				case 1:
					UnityEngine.Debug.LogError(("未给Serializer.ComponentType赋值 : " + serializer.GetType().FullName));
					return;
				default:
					num = ((!(((PrefabSerializerBase)(serializer)).ComponentType == null)) ? 4 : 1);
					break;
				case 4:
					num = (_serializerMap.ContainsKey(((PrefabSerializerBase)(serializer)).ComponentType) ? 2 : 3);
					break;
				case 3:
					_serializerArray[(int)((PrefabSerializerBase)(serializer)).SerializerType] = serializer;
					_serializerMap[((PrefabSerializerBase)(serializer)).ComponentType] = serializer;
					return;
				}
			}
		}

		public static int GetSerializeFileIndexByName(string fileName)
		{
			return SerializedPrefabMap.GetSerializeFileInfoByName((string)(fileName)).FileIndex;
		}

		[AsyncStateMachine(typeof(<InitGameObjectCache>d__9))]
		public unsafe static ETTask InitGameObjectCache()
		{
			<InitGameObjectCache>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PrefabSerializeManager.<InitGameObjectCache>d__9*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadAsync>d__10))]
		private unsafe static ETTask LoadAsync(AssetLoadItem item)
		{
			<LoadAsync>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.item = item;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PrefabSerializeManager.<LoadAsync>d__10*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static GameObject Load(AssetLoadItem item)
		{
			SerializedPrefabFileInfo serializedPrefabFileInfo = SerializedPrefabMap.GetSerializeFileInfoByName((string)(item.path));
			return ((ETTask<GameObject>)(PrefabSerializeManager.DeSerialize((((IFileStreamReader)(GlobalFileStreamReader.FileStreamReader)).LoadFromFile(((serializedPrefabFileInfo.FileIndex)), (serializedPrefabFileInfo.FileOffset), (serializedPrefabFileInfo.Length))), (serializedPrefabFileInfo.Length), (((byte)(0))) != 0))).GetResult();
		}

		public static void ClearGameObjectCache()
		{
			((GameObjectCache)(_cache)).ClearCache();
		}

		public static PrefabSerializerBase GetSerializer(Type type)
		{
			switch (0)
			{
			default:
			{
				if (_serializerMap.TryGetValue(type, out var value))
				{
					return value;
				}
				return null;
			}
			}
		}

		public static PrefabSerializerBase GetSerializer(int serializerType)
		{
			return _serializerArray[serializerType];
		}

		public unsafe static void GetComponentsType(ComponentMask mask, List<Type> types)
		{
			int num2 = default;
						goto __obf_state_113_default;
			__obf_state_113_default:
				if (!((ComponentMask*)((nint)(&mask)))->IsVaild())
				{
					return;
				}
				goto __obf_state_113_2;
			__obf_state_113_3:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0041;
			__obf_state_113_2:
				num2 = 0;
				goto IL_0041;
			__obf_state_113_4:
				if ((((ComponentMask*)((nint)(&mask)))->GetMask((num2)) & (ulong)((long)(1) << (num2 & ExprUtility.Add((575908696), (-575908633))))) != 0L)
				{
					goto __obf_state_113_0;
				}
				goto IL_007a;
			__obf_state_113_0:
				types.Add(((PrefabSerializerBase)(PrefabSerializeManager.GetSerializer((num2)))).ComponentType);
				goto IL_007a;
			__obf_state_113_1:
				{
					if (num2 < ExprUtility.Xor((2145438344), (2145438343)))
					{
						goto __obf_state_113_4;
					}
					return;
				}
			IL_0041:
				goto __obf_state_113_1;
			IL_007a:
				goto __obf_state_113_3;


		}

		[Il2CppSetOption(Option.NullChecks, false)]
		public unsafe static ComponentMask GetComponentsTypeId(UnityEngine.Component[] components, bool clearUnSupportType = false)
		{
			int num = 7;
			ComponentMask result = default;
			PrefabSerializerBase prefabSerializerBase = default;
			int num2 = default;
			UnityEngine.Component component = default;
			while (true)
			{
				switch (num)
				{
				default:
					result = default;
					if (components.Length == 0)
					{
						return result;
					}
					num = 2;
					break;
				case 8:
					((ComponentMask*)((nint)(&result)))->OrOperation(((int)((PrefabSerializerBase)(prefabSerializerBase)).SerializerType));
					goto IL_004e;
				case 3:
					if (num2 < components.Length)
					{
						num = 1;
						break;
					}
					return result;
				case 2:
					num2 = 0;
					goto IL_00ee;
				case 1:
					component = components[num2];
					num = ((!(UnityEngine.Object)(component) == (UnityEngine.Object)(null)) ? 4 : 5);
					break;
				case 4:
					prefabSerializerBase = PrefabSerializeManager.GetSerializer((Type)(component.GetType()));
					if (prefabSerializerBase == null)
					{
						if (clearUnSupportType)
						{
							num = 0;
							break;
						}
						goto IL_004e;
					}
					num = 8;
					break;
				case 0:
					UnityEngine.Object.Destroy((UnityEngine.Object)(component));
					goto IL_004e;
				case 5:
					UnityEngine.Debug.LogError(("Component为空"));
					goto IL_004e;
				case 6:
					{
						num2 += 1;
						goto IL_00ee;
					}
					IL_00ee:
					num = 3;
					break;
					IL_004e:
					num = 6;
					break;
				}
			}
		}

		[Il2CppSetOption(Option.NullChecks, false)]
		public static void RevertGameObjectWithMask(GameObject obj, ComponentMask mask)
		{
			int num = 0;
			int num2 = default;
			List<Type> list = default;
			UnityEngine.Component[] array = default;
			PrefabSerializerBase prefabSerializerBase = default;
			UnityEngine.Component component = default;
			Type type = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 -= 1;
					goto IL_00be;
				case 3:
					num = ((num2 <= -1) ? 1 : 5);
					break;
				default:
					list = PrefabSerializeManager.GetTypeList();
					PrefabSerializeManager.GetComponentsType((mask), (List<Type>)(list));
					array = ((GameObject)(obj)).GetComponents<UnityEngine.Component>();
					num2 = ExprUtility.Subtract((array.Length), (1));
					goto IL_00be;
				case 4:
					((PrefabSerializerBase)(prefabSerializerBase)).Release((UnityEngine.Component)(component));
					goto IL_0068;
				case 6:
					UnityEngine.Object.Destroy((UnityEngine.Object)(component));
					goto IL_0068;
				case 7:
					prefabSerializerBase = PrefabSerializeManager.GetSerializer((Type)(type));
					if (prefabSerializerBase != null)
					{
						num = 4;
						break;
					}
					goto IL_0068;
				case 5:
					component = array[num2];
					type = component.GetType();
					num = ((!list.Contains(type)) ? 6 : 7);
					break;
				case 1:
					{
						PrefabSerializeManager.ReleaseTypeList((List<Type>)(list));
						return;
					}
					IL_00be:
					num = 3;
					break;
					IL_0068:
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<DeSerialize>d__18))]
		[Il2CppSetOption(Option.NullChecks, false)]
		public unsafe static ETTask<GameObject> DeSerialize(byte[] data, int length, bool isAsync = true)
		{
			<DeSerialize>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<GameObject>.Create();
			obj.data = data;
			obj.length = length;
			obj.isAsync = isAsync;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<GameObject>*)((nint)(&obj.<>t__builder)))->Start(ref *(PrefabSerializeManager.<DeSerialize>d__18*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<GameObject>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void Release(GameObject root)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((GameObjectCache)(_cache)).Release((GameObject)(root));
					return;
				}
				if (SerializedAssetsManager.ReleaseGameObject((GameObject)(root)))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private static FastBinaryReader GetBinaryReader()
		{
			int num2 = default;
						goto __obf_state_114_default;
			__obf_state_114_2:
				num2 = 0;
				goto IL_0090;
			__obf_state_114_default:
				if (_binaryReaderCache.Count == 0)
				{
					goto __obf_state_114_2;
				}
				goto IL_006d;
			__obf_state_114_0:
				_binaryReaderCache.Push(new FastBinaryReader());
				num2 += 1;
				goto IL_0090;
			__obf_state_114_4:
				if (num2 >= 10)
				{
					goto IL_006d;
				}
				goto __obf_state_114_0;
			__obf_state_114_3:
				{
					return _binaryReaderCache.Pop();
				}
			IL_0090:
				goto __obf_state_114_4;
			IL_006d:
				goto __obf_state_114_3;


		}

		private static void ReleaseBinaryReader(FastBinaryReader reader)
		{
			_binaryReaderCache.Push(reader);
		}

		public static List<Type> GetTypeList()
		{
			int num2 = default;
						goto __obf_state_115_default;
			__obf_state_115_1:
				_typeListCache.Push(new List<Type>(8));
				num2 += 1;
				goto IL_004e;
			__obf_state_115_default:
				if (_typeListCache.Count == 0)
				{
					goto __obf_state_115_2;
				}
				goto IL_0056;
			__obf_state_115_2:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_004e;
			__obf_state_115_0:
				if (num2 < 10)
				{
					goto __obf_state_115_1;
				}
				goto IL_0056;
			__obf_state_115_3:
				{
					return _typeListCache.Pop();
				}
			IL_004e:
				goto __obf_state_115_0;
			IL_0056:
				goto __obf_state_115_3;


		}

		public static void ReleaseTypeList(List<Type> list)
		{
			list.Clear();
			_typeListCache.Push(list);
		}

		public static DeSerializeData GetDeSerializeData()
		{
			int num2 = default;
						goto __obf_state_116_default;
			__obf_state_116_0:
				_serializeDataCache.Push(new DeSerializeData());
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0086;
			__obf_state_116_default:
				if (_serializeDataCache.Count == 0)
				{
					goto __obf_state_116_3;
				}
				goto IL_006e;
			__obf_state_116_3:
				num2 = 0;
				goto IL_0086;
			__obf_state_116_2:
				if (num2 < 5)
				{
					goto __obf_state_116_0;
				}
				goto IL_006e;
			__obf_state_116_1:
				{
					return _serializeDataCache.Pop();
				}
			IL_0086:
				goto __obf_state_116_2;
			IL_006e:
				goto __obf_state_116_1;


		}

		public static void ReleaseDeSerializeData(DeSerializeData data)
		{
			data.RootObject = null;
			data.GameObjectMap.Clear();
			data.Tasks.Clear();
			data.InstantiateSerializerId = 1;
			_serializeDataCache.Push(data);
		}
	}
}
