namespace VGame.Mono
{
	public class GameObjectCache
	{
		private class ComponentMaskHashMap
		{
			private class BucketData
			{
				public ComponentMask Mask;

				public Queue<GameObject> GameObjects;
			}

			private List<BucketData>[] _buckets;

			private int _bucketCount;

			public ComponentMaskHashMap(int bucketCount = 32)
			{
				int num2 = default;
								goto __obf_state_108_default;
				__obf_state_108_default:
					base..ctor();
					_bucketCount = bucketCount;
					_buckets = new List<BucketData>[_bucketCount];
					num2 = 0;
					goto IL_0074;
				__obf_state_108_1:
					_buckets[num2] = new List<BucketData>();
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0074;
				__obf_state_108_0:
					{
						if (num2 >= _bucketCount)
						{
							return;
						}
						goto __obf_state_108_1;
					}
				IL_0074:
					goto __obf_state_108_0;


			}

			private int GetBucketIndex(ComponentMask key)
			{
				return ExprUtility.Rem((Mathf.Abs((key.GetHashCode()))), (_bucketCount));
			}

			public bool TryGetValue(ComponentMask key, out Queue<GameObject> value)
			{
				int num = 5;
				int num2 = default;
				BucketData bucketData = default;
				List<BucketData> list = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						num2 += 1;
						goto IL_005e;
					case 4:
						bucketData = list[num2];
						num = ((bucketData.Mask) == (key) ? 3 : 1);
						break;
					case 3:
						value = bucketData.GameObjects;
						return (byte)(1) != 0;
					default:
					{
						value = null;
						int num3 = ((GameObjectCache.ComponentMaskHashMap)(this)).GetBucketIndex((key));
						list = _buckets[num3];
						num2 = 0;
						goto IL_005e;
					}
					case 0:
						num = ((num2 < list.Count) ? 4 : 2);
						break;
					case 2:
						{
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						IL_005e:
						num = 0;
						break;
					}
				}
			}

			public void Add(ComponentMask key, Queue<GameObject> value, bool fastAdd = false)
			{
				int num = 4;
				int num2 = default;
				List<BucketData> list = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0057;
					case 6:
						if (num2 < list.Count)
						{
							num = 2;
							break;
						}
						goto IL_00e8;
					case 0:
						UnityEngine.Debug.LogError(("已添加相同key"));
						return;
					default:
					{
						int num3 = ((GameObjectCache.ComponentMaskHashMap)(this)).GetBucketIndex((key));
						list = _buckets[num3];
						if (!fastAdd)
						{
							num = 3;
							break;
						}
						goto IL_00e8;
					}
					case 3:
						num2 = 0;
						goto IL_0057;
					case 2:
					{
						BucketData bucketData = list[num2];
						num = ((bucketData.Mask) == (key) ? 0 : 1);
						break;
					}
					case 5:
						{
							BucketData bucketData = new BucketData();
							bucketData.Mask = key;
							bucketData.GameObjects = value;
							list.Add(bucketData);
							return;
						}
						IL_00e8:
						num = 5;
						break;
						IL_0057:
						num = 6;
						break;
					}
				}
			}

			public void Clear()
			{
				int num3 = default;
				int num2 = default;
				BucketData bucketData = default;
				List<BucketData> list = default;
								goto __obf_state_109_default;
				__obf_state_109_2:
					if (num3 >= _buckets.Length)
					{
						return;
					}
					goto __obf_state_109_6;
				__obf_state_109_4:
					num2 += 1;
					goto IL_00c1;
				__obf_state_109_9:
					bucketData = list[num2];
					if (bucketData != null)
					{
						goto IL_0038;
					}
					goto IL_0053;
				__obf_state_109_5:
					num2 = 0;
					goto IL_00c1;
				__obf_state_109_7:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(bucketData.GameObjects.Dequeue()));
					goto IL_0038;
				__obf_state_109_default:
					num3 = 0;
					goto IL_00f3;
				__obf_state_109_1:
					if (bucketData.GameObjects.Count <= ExprUtility.Multiply((-1691519837), (0)))
					{
						goto IL_0053;
					}
					goto __obf_state_109_7;
				__obf_state_109_8:
					num3 += 1;
					goto IL_00f3;
				__obf_state_109_6:
					list = _buckets[num3];
					if (list != null)
					{
						goto __obf_state_109_5;
					}
					goto IL_013d;
				__obf_state_109_3:
					{
						if (num2 < list.Count)
						{
							goto __obf_state_109_9;
						}
						list.Clear();
						goto IL_013d;
					}
				IL_0053:
					goto __obf_state_109_4;
				IL_00c1:
					goto __obf_state_109_3;
				IL_013d:
					goto __obf_state_109_8;
				IL_00f3:
					goto __obf_state_109_2;
				IL_0038:
					goto __obf_state_109_1;


			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Release>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GameObjectCache <>4__this;

			public GameObject obj;

			private Stack<Transform> <releaseStack>5__2;

			private Dictionary<ComponentMask, Stack<Transform>> <revertedObjects>5__3;

			private int <releaseCount>5__4;

			private Transform <t>5__5;

			private object <>u__1;

			private Dictionary<ComponentMask, Stack<Transform>>.Enumerator <>7__wrap5;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GameObjectCache gameObjectCache = <>4__this;
				try
				{
					int num3 = default;
					ETTask eTTask = default;
					int num2;
					switch (num)
					{
					case 0:
						num2 = 6;
						goto IL_0037;
					case 1:
						num2 = 9;
						goto IL_0037;
					default:
						num2 = 2;
						goto IL_0037;
					case 2:
						break;
						IL_0037:
						while (true)
						{
							switch (num2)
							{
							case 5:
								num3 = 0;
								goto IL_01cc;
							case 13:
								((ETTask)(eTTask)).GetResult();
								<releaseStack>5__2.Push(<t>5__5);
								goto IL_01e4;
							case 12:
								if (num3 >= ((Transform)(<t>5__5)).childCount)
								{
									goto IL_01e4;
								}
								num2 = 0;
								continue;
							case 6:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0078;
							default:
								<releaseStack>5__2 = ((GameObjectCache)(gameObjectCache)).GetReleaseStack();
								<revertedObjects>5__3 = ((GameObjectCache)(gameObjectCache)).GetRevertedObjectTempCache();
								<releaseCount>5__4 = 0;
								<t>5__5 = ((GameObject)(obj)).transform;
								((GameObject)(obj)).SetActive((((byte)(0))) != 0);
								eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFramesAsync((1), (ETCancellationToken)(null)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_0078;
							case 3:
								((GameObjectCache)(gameObjectCache)).RevertGameObject((GameObject)(((UnityEngine.Component)(<t>5__5)).gameObject), (Dictionary<ComponentMask, Stack<Transform>>)(<revertedObjects>5__3));
								if (!(UnityEngine.Object)(<t>5__5) == (UnityEngine.Object)(null))
								{
									num2 = 5;
									continue;
								}
								goto IL_01e4;
							case 10:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 0:
							{
								Transform item = ((Transform)(<t>5__5)).GetChild((num3));
								<releaseStack>5__2.Push(item);
								num3 += 1;
								goto IL_01cc;
							}
							case 7:
								<t>5__5 = <releaseStack>5__2.Pop();
								if (!(UnityEngine.Object)(<t>5__5) == (UnityEngine.Object)(null))
								{
									num2 = 3;
									continue;
								}
								goto IL_01e4;
							case 11:
								break;
							case 8:
								num2 = ((<releaseStack>5__2.Count > ExprUtility.Multiply((-1691519837), (0))) ? 7 : 4);
								continue;
							case 4:
								eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFramesAsync((1), (ETCancellationToken)(null)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 10;
									continue;
								}
								goto IL_0386;
							case 9:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0386;
							case 1:
								{
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								}
								IL_0078:
								num2 = 13;
								continue;
								IL_0386:
								num2 = 11;
								continue;
								IL_01cc:
								num2 = 12;
								continue;
								IL_01e4:
								num2 = 8;
								continue;
							}
							break;
						}
						((ETTask)(eTTask)).GetResult();
						<>7__wrap5 = <revertedObjects>5__3.GetEnumerator();
						break;
					}
					try
					{
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num == 2)
								{
									num2 = 4;
									continue;
								}
								break;
							case 3:
								<releaseCount>5__4 = 0;
								eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFramesAsync((1), (ETCancellationToken)(null)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 5;
									continue;
								}
								goto IL_0575;
							case 5:
								num = (<>1__state = 2);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 4:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0575;
							case 0:
								if (<>7__wrap5.MoveNext())
								{
									num2 = 6;
									continue;
								}
								goto end_IL_03ee;
							case 2:
								((ETTask)(eTTask)).GetResult();
								break;
							case 6:
								{
									KeyValuePair<ComponentMask, Stack<Transform>> current = <>7__wrap5.Current;
									<releaseCount>5__4 += current.Value.Count;
									((GameObjectCache)(gameObjectCache)).ResetTransform((Stack<Transform>)(current.Value));
									if (<releaseCount>5__4 > ExprUtility.Xor((597055633), (597055631)))
									{
										num2 = 3;
										continue;
									}
									break;
								}
								IL_0575:
								num2 = 2;
								continue;
							}
							num2 = 0;
							continue;
							end_IL_03ee:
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
								((IDisposable)<>7__wrap5/*cast due to constrained. prefix*/).Dispose();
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
					switch (0)
					{
					default:
					{
						<>7__wrap5 = default;
						Dictionary<ComponentMask, Stack<Transform>>.Enumerator enumerator = <revertedObjects>5__3.GetEnumerator();
						try
						{
							while (true)
							{
								IL_065c:
								num2 = 0;
								while (true)
								{
									switch (num2)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_061c;
										}
										num2 = 1;
										continue;
									}
									KeyValuePair<ComponentMask, Stack<Transform>> current2 = enumerator.Current;
									((GameObjectCache)(gameObjectCache)).ReleaseToCache((current2.Key), (Stack<Transform>)(current2.Value));
									goto IL_065c;
									continue;
									end_IL_061c:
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
										goto IL_068a;
									}
									break;
								case 1:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								}
								break;
								IL_068a:
								num2 = 1;
							}
						}
						switch (0)
						{
						default:
							((GameObjectCache)(gameObjectCache)).PushRevertedObjectTempCache((Dictionary<ComponentMask, Stack<Transform>>)(<revertedObjects>5__3));
							((GameObjectCache)(gameObjectCache)).PushReleaseStack((Stack<Transform>)(<releaseStack>5__2));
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
					<releaseStack>5__2 = null;
					<revertedObjects>5__3 = null;
					<t>5__5 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<releaseStack>5__2 = null;
				<revertedObjects>5__3 = null;
				<t>5__5 = null;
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

		private static GameObject _cacheRoot;

		private static GameObject _releaseTempRoot;

		private ComponentMaskHashMap _cache;

		private Stack<Stack<Transform>> _releaseStacks;

		private Stack<Dictionary<ComponentMask, Stack<Transform>>> _revertedObjectCache;

		private const int MAX_RELEASE_COUNT_PERFRAME = 30;

		private Dictionary<GameObject, ComponentMask> _lendObjects;

		public GameObjectCache()
		{
			int num = 5;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((num2 < 5) ? 0 : 3);
					continue;
				case 4:
					_releaseStacks.Push(new Stack<Transform>(50));
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_01d1;
				case 7:
					num = ((num3 >= 200) ? 6 : 4);
					continue;
				case 1:
					_cacheRoot = new GameObject("GameobjectCacheRoot");
					((GameObject)(_cacheRoot)).AddComponent<PrefabSerializerMono>();
					((GameObject)(_cacheRoot)).SetActive((((byte)(0))) != 0);
					UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(_cacheRoot));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01d1;
				case 3:
					_releaseTempRoot = new GameObject("ReleaseTempRoot");
					UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(_releaseTempRoot));
					return;
				case 0:
					_revertedObjectCache.Push(new Dictionary<ComponentMask, Stack<Transform>>());
					num2 += 1;
					goto IL_0182;
				case 6:
					{
						num2 = 0;
						goto IL_0182;
					}
					IL_0182:
					num = 2;
					continue;
					IL_01d1:
					num = 7;
					continue;
				}
				_cache = new ComponentMaskHashMap(128);
				_releaseStacks = new Stack<Stack<Transform>>(200);
				_revertedObjectCache = new Stack<Dictionary<ComponentMask, Stack<Transform>>>();
				_lendObjects = new Dictionary<GameObject, ComponentMask>(7000);
				base..ctor();
				if (Application.isPlaying)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public unsafe void InitCache(List<ComponentMask> masks, List<int> masksCount)
		{
			int num = 8;
			int num2 = default;
			int num4 = default;
			int num5 = default;
			GameObject gameObject = default;
			List<Type> list = default;
			ComponentMask componentMask = default;
			int num3 = default;
			Queue<GameObject> queue = default;
			MonoBehaviour monoBehaviour = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((num2 < num4) ? 3 : 12);
					continue;
				case 10:
					num4 = masksCount[num5];
					num2 = 0;
					goto IL_00f7;
				case 3:
					gameObject = new GameObject();
					list = PrefabSerializeManager.GetTypeList();
					PrefabSerializeManager.GetComponentsType((componentMask), (List<Type>)(list));
					num3 = 0;
					goto IL_0151;
				case 11:
					if (num5 >= masks.Count)
					{
						return;
					}
					num = 7;
					continue;
				default:
					num5 = 0;
					goto IL_0169;
				case 5:
					if ((UnityEngine.Object)(((GameObject)(gameObject)).GetComponent((Type)(list[num3]))) == (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					break;
				case 12:
					num5 = ExprUtility.Add((num5), (1));
					goto IL_0169;
				case 7:
					componentMask = masks[num5];
					if (!((GameObjectCache.ComponentMaskHashMap)(_cache)).TryGetValue((componentMask), out *(Queue<GameObject>*)((UIntPtr)(&queue))))
					{
						num = 9;
						continue;
					}
					goto IL_0285;
				case 13:
					num = ((num3 >= list.Count) ? 1 : 5);
					continue;
				case 4:
					monoBehaviour = ((GameObject)(gameObject)).AddComponent((Type)(list[num3])) as MonoBehaviour;
					if ((UnityEngine.Object)(monoBehaviour) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0151;
				case 1:
					((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(((GameObject)(_cacheRoot)).transform));
					queue.Enqueue(gameObject);
					PrefabSerializeManager.ReleaseTypeList((List<Type>)(list));
					num2 += 1;
					goto IL_00f7;
				case 9:
					queue = new Queue<GameObject>(50);
					((GameObjectCache.ComponentMaskHashMap)(_cache)).Add((componentMask), (Queue<GameObject>)(queue), (((byte)(0))) != 0);
					goto IL_0285;
				case 0:
					{
						((Behaviour)(monoBehaviour)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
						break;
					}
					IL_0151:
					num = 13;
					continue;
					IL_0285:
					num = 10;
					continue;
					IL_00f7:
					num = 6;
					continue;
					IL_0169:
					num = 11;
					continue;
				}
				num = 2;
			}
		}

		public void ClearCache()
		{
			((GameObjectCache.ComponentMaskHashMap)(_cache)).Clear();
		}

		public unsafe GameObject Pop(ComponentMask mask)
		{
			int num = 10;
			MonoBehaviour monoBehaviour = default;
			GameObject gameObject2 = default;
			List<Type> list = default;
			int num2 = default;
			Queue<GameObject> queue = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((Behaviour)(monoBehaviour)).enabled = (((byte)(0))) != 0;
					goto IL_01cd;
				case 0:
					gameObject2 = new GameObject();
					((GameObject)(gameObject2)).SetActive((((byte)(0))) != 0);
					list = PrefabSerializeManager.GetTypeList();
					PrefabSerializeManager.GetComponentsType((mask), (List<Type>)(list));
					num2 = 0;
					goto IL_018a;
				case 4:
					queue = new Queue<GameObject>(50);
					((GameObjectCache.ComponentMaskHashMap)(_cache)).Add((mask), (Queue<GameObject>)(queue), (((byte)(1))) != 0);
					goto IL_00ac;
				default:
					if (!((GameObjectCache.ComponentMaskHashMap)(_cache)).TryGetValue((mask), out *(Queue<GameObject>*)((UIntPtr)(&queue))))
					{
						num = 4;
						break;
					}
					goto IL_00ac;
				case 2:
					num = ((num2 < list.Count) ? 8 : 1);
					break;
				case 8:
					if ((UnityEngine.Object)(((GameObject)(gameObject2)).GetComponent((Type)(list[num2]))) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_01cd;
				case 7:
					num2 += 1;
					goto IL_018a;
				case 5:
					monoBehaviour = ((GameObject)(gameObject2)).AddComponent((Type)(list[num2])) as MonoBehaviour;
					if ((UnityEngine.Object)(monoBehaviour) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_01cd;
				case 6:
					if (queue.Count == 0)
					{
						num = 0;
						break;
					}
					goto IL_00a0;
				case 1:
					queue.Enqueue(gameObject2);
					PrefabSerializeManager.ReleaseTypeList((List<Type>)(list));
					goto IL_00a0;
				case 9:
					{
						GameObject gameObject = queue.Dequeue();
						_lendObjects[gameObject] = mask;
						return gameObject;
					}
					IL_00a0:
					num = 9;
					break;
					IL_00ac:
					num = 6;
					break;
					IL_018a:
					num = 2;
					break;
					IL_01cd:
					num = 7;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<Release>d__12))]
		public unsafe ETTask Release(GameObject obj)
		{
			<Release>d__12 obj2 = default;
			obj2.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj2.<>4__this = this;
			obj2.obj = obj;
			obj2.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj2.<>t__builder)))->Start(ref *(GameObjectCache.<Release>d__12*)((UIntPtr)(&obj2)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj2.<>t__builder)))->Task;
		}

		private void RevertGameObject(GameObject obj, Dictionary<ComponentMask, Stack<Transform>> revertedObjects)
		{
			int num = 3;
			ComponentMask value2 = default;
			Stack<Transform> value = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					_lendObjects.Remove(obj);
					PrefabSerializeManager.RevertGameObjectWithMask((GameObject)(obj), (value2));
					if (!revertedObjects.TryGetValue(value2, out value))
					{
						num = 2;
						break;
					}
					goto IL_007a;
				default:
					num = ((!_lendObjects.TryGetValue(obj, out value2)) ? 1 : 4);
					break;
				case 2:
					value = (revertedObjects[value2] = new Stack<Transform>());
					goto IL_007a;
				case 1:
					UnityEngine.Object.Destroy((UnityEngine.Object)(obj));
					return;
				case 0:
					{
						value.Push(((GameObject)(obj)).transform);
						return;
					}
					IL_007a:
					num = 0;
					break;
				}
			}
		}

		private void ResetTransform(Stack<Transform> objs)
		{
			int num = 6;
			Stack<Transform>.Enumerator enumerator = default;
			Transform current = default;
			while (true)
			{
				switch (num)
				{
				default:
					enumerator = objs.GetEnumerator();
					goto IL_0043;
				case 1:
					current = enumerator.Current;
					if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0043;
				case 5:
					if (enumerator.MoveNext())
					{
						num = 1;
						break;
					}
					return;
				case 3:
					((Transform)(current)).SetParent((Transform)(((GameObject)(_cacheRoot)).transform), (((byte)(0))) != 0);
					goto IL_0071;
				case 4:
					num = ((!(current is RectTransform)) ? 3 : 0);
					break;
				case 0:
					((Transform)(current)).SetParent((Transform)(((GameObject)(_cacheRoot)).transform));
					goto IL_0071;
				case 2:
					{
						((Transform)(current)).localScale = (Vector3.one);
						goto IL_0043;
					}
					IL_0043:
					num = 5;
					break;
					IL_0071:
					num = 2;
					break;
				}
			}
		}

		private unsafe void ReleaseToCache(ComponentMask mask, Stack<Transform> objs)
		{
			Queue<GameObject> queue = default;
			Transform current = default;
			Stack<Transform>.Enumerator enumerator = default;
						goto __obf_state_110_default;
			__obf_state_110_1:
				queue.Enqueue(((UnityEngine.Component)(current)).gameObject);
				goto IL_0084;
			__obf_state_110_5:
				queue = new Queue<GameObject>(50);
				((GameObjectCache.ComponentMaskHashMap)(_cache)).Add((mask), (Queue<GameObject>)(queue), (((byte)(1))) != 0);
				goto IL_009a;
			__obf_state_110_0:
				if (enumerator.MoveNext())
				{
					goto __obf_state_110_2;
				}
				return;
			__obf_state_110_default:
				if (!((GameObjectCache.ComponentMaskHashMap)(_cache)).TryGetValue((mask), out *(Queue<GameObject>*)((UIntPtr)(&queue))))
				{
					goto __obf_state_110_5;
				}
				goto IL_009a;
			__obf_state_110_2:
				current = enumerator.Current;
				if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
				{
					goto __obf_state_110_1;
				}
				goto IL_0084;
			__obf_state_110_4:
				{
					enumerator = objs.GetEnumerator();
					goto IL_0084;
				}
			IL_009a:
				goto __obf_state_110_4;
			IL_0084:
				goto __obf_state_110_0;


		}

		private Stack<Transform> GetReleaseStack()
		{
						goto __obf_state_111_default;
			__obf_state_111_default:
				if (_releaseStacks.Count == 0)
				{
					goto __obf_state_111_1;
				}
				goto IL_004e;
			__obf_state_111_1:
				_releaseStacks.Push(new Stack<Transform>(50));
				goto IL_004e;
			__obf_state_111_2:
				{
					Stack<Transform> stack = _releaseStacks.Pop();
					stack.Clear();
					return stack;
				}
			IL_004e:
				goto __obf_state_111_2;


		}

		private void PushReleaseStack(Stack<Transform> stack)
		{
			stack.Clear();
			_releaseStacks.Push(stack);
		}

		private Dictionary<ComponentMask, Stack<Transform>> GetRevertedObjectTempCache()
		{
						goto __obf_state_112_default;
			__obf_state_112_default:
				if (_revertedObjectCache.Count == 0)
				{
					goto __obf_state_112_1;
				}
				goto IL_0031;
			__obf_state_112_1:
				_revertedObjectCache.Push(new Dictionary<ComponentMask, Stack<Transform>>());
				goto IL_0031;
			__obf_state_112_2:
				{
					Dictionary<ComponentMask, Stack<Transform>> dictionary = _revertedObjectCache.Pop();
					dictionary.Clear();
					return dictionary;
				}
			IL_0031:
				goto __obf_state_112_2;


		}

		private void PushRevertedObjectTempCache(Dictionary<ComponentMask, Stack<Transform>> temp)
		{
			switch (0)
			{
			}
			Dictionary<ComponentMask, Stack<Transform>>.Enumerator enumerator = temp.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0046:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (!enumerator.MoveNext())
							{
								goto end_IL_0029;
							}
							num = 0;
							continue;
						}
						((GameObjectCache)(this)).PushReleaseStack((Stack<Transform>)(enumerator.Current.Value));
						goto IL_0046;
						continue;
						end_IL_0029:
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
			}
			temp.Clear();
			_revertedObjectCache.Push(temp);
		}
	}
}
