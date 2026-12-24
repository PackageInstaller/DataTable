namespace VGame.Mono
{
	public class GameObjectPool
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PopulateAsync>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GameObjectPool <>4__this;

			public int count;

			private VGame.Core.Pool.PooledObject<List<AsyncInstantiateOperation<GameObject>>> <__ops>5__2;

			private List<AsyncInstantiateOperation<GameObject>>.Enumerator <>7__wrap2;

			private AsyncInstantiateOperation<GameObject> <op>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GameObjectPool gameObjectPool = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_017b;
					}
					int num2 = 2;
					List<AsyncInstantiateOperation<GameObject>> list = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							if (count <= 0)
							{
								goto end_IL_0037;
							}
							num2 = 0;
							continue;
						case 4:
							<__ops>5__2 = VGame.Core.Pool.ListPool<AsyncInstantiateOperation<GameObject>>.Get(out *(List<AsyncInstantiateOperation<GameObject>>*)((UIntPtr)(&list)));
							break;
						case 0:
							if ((UnityEngine.Object)(gameObjectPool.stagingRoot) == (UnityEngine.Object)(null))
							{
								num2 = 5;
								continue;
							}
							goto IL_00bc;
						case 1:
							if ((UnityEngine.Object)(gameObjectPool.rootObj) == (UnityEngine.Object)(null))
							{
								goto end_IL_0037;
							}
							num2 = 3;
							continue;
						default:
							if ((UnityEngine.Object)(gameObjectPool.poolObjectPrefab) == (UnityEngine.Object)(null))
							{
								goto end_IL_0037;
							}
							num2 = 1;
							continue;
						case 5:
							{
								gameObjectPool.stagingRoot = new GameObject("AsyncStaging");
								((GameObject)(gameObjectPool.stagingRoot)).SetActive((((byte)(0))) != 0);
								((Transform)(((GameObject)(gameObjectPool.stagingRoot)).transform)).SetParent((Transform)(((GameObject)(gameObjectPool.rootObj)).transform), (((byte)(0))) != 0);
								goto IL_00bc;
							}
							IL_00bc:
							num2 = 4;
							continue;
						}
						goto IL_017b;
						continue;
						end_IL_0037:
						break;
					}
					goto end_IL_002b;
					IL_017b:
					try
					{
						if (num != 0)
						{
							num2 = 1;
							int num3 = default;
							while (true)
							{
								switch (num2)
								{
								case 2:
									break;
								default:
									num3 = 0;
									goto IL_01ae;
								case 0:
									num2 = ((num3 < count) ? 3 : 2);
									continue;
								case 3:
									{
										AsyncInstantiateOperation<GameObject> item = UnityEngine.Object.InstantiateAsync((GameObject)(gameObjectPool.poolObjectPrefab), (Transform)(((GameObject)(gameObjectPool.stagingRoot)).transform));
										list.Add(item);
										gameObjectPool.pendingOps.Add(item);
										num3 += 1;
										goto IL_01ae;
									}
									IL_01ae:
									num2 = 0;
									continue;
								}
								break;
							}
							<>7__wrap2 = list.GetEnumerator();
						}
						try
						{
							if (num == 0)
							{
								num2 = 1;
								goto IL_0247;
							}
							goto IL_02b7;
							IL_0247:
							ETTask eTTask = default;
							while (true)
							{
								switch (num2)
								{
								case 7:
									((ETTask)(eTTask)).GetResult();
									goto IL_03cc;
								case 6:
									if (!<>7__wrap2.MoveNext())
									{
										goto end_IL_0247;
									}
									num2 = 2;
									continue;
								default:
									<op>5__4 = <>7__wrap2.Current;
									goto IL_03cc;
								case 5:
									num2 = (((AsyncInstantiateOperation<GameObject>)(<op>5__4)).isDone ? 3 : 0);
									continue;
								case 4:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 1:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0330;
								case 0:
									eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 4;
										continue;
									}
									goto IL_0330;
								case 3:
									{
										gameObjectPool.pendingOps.Remove(<op>5__4);
										((GameObjectPool)(gameObjectPool)).AddAsyncResult((((AsyncInstantiateOperation<GameObject>)(<op>5__4)).Result));
										<op>5__4 = null;
										break;
									}
									IL_0330:
									num2 = 7;
									continue;
									IL_03cc:
									num2 = 5;
									continue;
								}
								goto IL_02b7;
								continue;
								end_IL_0247:
								break;
							}
							goto end_IL_023b;
							IL_02b7:
							num2 = 6;
							goto IL_0247;
							end_IL_023b:;
						}
						finally
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num < 0)
									{
										goto IL_040b;
									}
									break;
								case 0:
									((IDisposable)<>7__wrap2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
								break;
								IL_040b:
								num2 = 0;
							}
						}
						switch (0)
						{
						default:
							<>7__wrap2 = default;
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
							case 1:
								((IDisposable)<__ops>5__2/*cast due to constrained. prefix*/).Dispose();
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
					end_IL_002b:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<__ops>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__ops>5__2 = default;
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
		private struct <WaitPendingAsync>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GameObjectPool <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GameObjectPool gameObjectPool = <>4__this;
				try
				{
					if (num != 0)
					{
						goto IL_00fb;
					}
					int num2 = 5;
					goto IL_0034;
					IL_0034:
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0058;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							if (gameObjectPool.pendingOps.Count > 0)
							{
								num2 = 3;
								continue;
							}
							goto end_IL_0034;
						case 0:
							((ETTask)(eTTask)).GetResult();
							break;
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0058;
						case 3:
							{
								if (ET.Singleton<TimerComponent>.Instance != null)
								{
									num2 = 2;
									continue;
								}
								goto end_IL_0034;
							}
							IL_0058:
							num2 = 0;
							continue;
						}
						goto IL_00fb;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_00fb:
					num2 = 1;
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

		private Stack<PoolObject> availableObjStack;

		private GameObject poolObjectPrefab;

		private GameObject rootObj;

		private PoolInflationType inflationType;

		private string poolName;

		private int objectsInUse;

		private PoolEvictPolicy evictPolicy;

		private float idleTtlSeconds;

		private float idleSince;

		private const float TrimWindowSeconds = 10f;

		private int prewarmCount;

		private float trimWindowEnd;

		private int peakInUse;

		private int lastWindowPeak;

		private readonly List<AsyncInstantiateOperation<GameObject>> pendingOps;

		private GameObject stagingRoot;

		public GameObject Root => rootObj;

		public int AvailableCount => availableObjStack.Count;

		internal int PlannedCount => ExprUtility.Add((availableObjStack.Count + objectsInUse), (pendingOps.Count));

		public GameObjectPool(string poolName, GameObject poolObjectPrefab, GameObject rootPoolObj, int initialCount, PoolInflationType type, PoolEvictPolicy policy = PoolEvictPolicy.Resident, float idleTtl = 15f, GameObject existingRoot = null, bool populateNow = true)
		{
						goto __obf_state_102_default;
			__obf_state_102_3:
				((GameObjectPool)(this)).populatePool((prewarmCount), (((byte)(0))) != 0);
				return;
			__obf_state_102_default:
				availableObjStack = new Stack<PoolObject>();
				idleTtlSeconds = 1625819369;
				idleSince = 943836882;
				lastWindowPeak = 2147483647;
				pendingOps = new List<AsyncInstantiateOperation<GameObject>>();
				base..ctor();
				if ((UnityEngine.Object)(poolObjectPrefab) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_102_0;
			__obf_state_102_2:
				rootObj = new GameObject(poolName + "Pool");
				((Transform)(((GameObject)(rootObj)).transform)).SetParent((Transform)(((GameObject)(rootPoolObj)).transform), (((byte)(0))) != 0);
				goto IL_003f;
			__obf_state_102_0:
				{
					this.poolName = poolName;
					this.poolObjectPrefab = poolObjectPrefab;
					inflationType = type;
					prewarmCount = Mathf.Max((initialCount), (ExprUtility.Xor((-2097817526), (-2097817525))));
					evictPolicy = policy;
					idleTtlSeconds = idleTtl;
					rootObj = existingRoot;
					if ((UnityEngine.Object)(rootObj) == (UnityEngine.Object)(null))
					{
						goto __obf_state_102_2;
					}
					goto IL_003f;
				}
			IL_003f:
				if (populateNow)
				{
					goto __obf_state_102_3;
				}
				return;


		}

		private PoolObject CreatePooledObject(bool autoActive = false)
		{
			GameObject gameObject = default;
			PoolObject poolObject = default;
						goto __obf_state_103_default;
			__obf_state_103_0:
				gameObject = UnityEngine.Object.Instantiate((GameObject)(poolObjectPrefab));
				poolObject = ((GameObject)(gameObject)).GetComponent<PoolObject>();
				if ((UnityEngine.Object)(poolObject) == (UnityEngine.Object)(null))
				{
					goto __obf_state_103_3;
				}
				goto IL_001e;
			__obf_state_103_default:
				if ((UnityEngine.Object)(poolObjectPrefab) == (UnityEngine.Object)(null))
				{
					return null;
				}
				goto __obf_state_103_0;
			__obf_state_103_3:
				poolObject = ((GameObject)(gameObject)).AddComponent<PoolObject>();
				goto IL_001e;
			__obf_state_103_1:
				{
					poolObject.poolName = poolName;
					((GameObjectPool)(this)).AddObjectToPool((PoolObject)(poolObject), ((autoActive ? ((byte)1) : ((byte)0))) != 0);
					return poolObject;
				}
			IL_001e:
				goto __obf_state_103_1;


		}

		internal int Prewarm(int target, int budget, bool useAsync, out bool complete)
		{
			int num = 1;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return ExprUtility.Multiply((-1691519837), (0));
				case 3:
					num2 = Mathf.Min((num3), (budget));
					num = (useAsync ? 0 : 2);
					continue;
				default:
					num3 = target - ((GameObjectPool)(this)).PlannedCount;
					complete = ((num3 > budget) ? 1 : 0) == 0;
					num = ((num3 > 0) ? 3 : 4);
					continue;
				case 2:
					((GameObjectPool)(this)).populatePool((num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					break;
				case 0:
					((ETTask)(((GameObjectPool)(this)).PopulateAsync((num2)))).Coroutine();
					break;
				}
				break;
			}
			return num2;
		}

		[AsyncStateMachine(typeof(<PopulateAsync>d__25))]
		public unsafe ETTask PopulateAsync(int count)
		{
			<PopulateAsync>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.count = count;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GameObjectPool.<PopulateAsync>d__25*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void AddAsyncResult(GameObject[] results)
		{
			if (results == null)
			{
				return;
			}
			int num = 7;
			GameObject gameObject = default;
			GameObject[] array = default;
			int num2 = default;
			PoolObject poolObject = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					gameObject = array[num2];
					if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0140;
				case 0:
					num2 += 1;
					goto IL_0092;
				case 5:
					if (num2 >= array.Length)
					{
						return;
					}
					num = 1;
					break;
				default:
					array = results;
					num2 = 0;
					goto IL_0092;
				case 2:
					poolObject = ((GameObject)(gameObject)).GetComponent<PoolObject>();
					if ((UnityEngine.Object)(poolObject) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_0050;
				case 3:
					poolObject.poolName = poolName;
					((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(((GameObject)(rootObj)).transform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObjectPool)(this)).AddObjectToPool((PoolObject)(poolObject), (((byte)(0))) != 0);
					goto IL_0140;
				case 4:
					num = ((UnityEngine.Object)(rootObj) == (UnityEngine.Object)(null) ? 6 : 2);
					break;
				case 6:
					UnityEngine.Object.Destroy((UnityEngine.Object)(gameObject));
					goto IL_0140;
				case 8:
					{
						poolObject = ((GameObject)(gameObject)).AddComponent<PoolObject>();
						goto IL_0050;
					}
					IL_0092:
					num = 5;
					break;
					IL_0050:
					num = 3;
					break;
					IL_0140:
					num = 0;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<WaitPendingAsync>d__27))]
		public unsafe ETTask WaitPendingAsync()
		{
			<WaitPendingAsync>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GameObjectPool.<WaitPendingAsync>d__27*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void CompletePending()
		{
			switch (0)
			{
			}
			List<AsyncInstantiateOperation<GameObject>>.Enumerator enumerator = pendingOps.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0048:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							goto end_IL_002e;
						}
						((AsyncInstantiateOperation<GameObject>)(enumerator.Current)).WaitForCompletion();
						goto IL_0048;
						continue;
						end_IL_002e:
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
			pendingOps.Clear();
		}

		private void AddObjectToPool(PoolObject po, bool autoActive = false)
		{
						goto __obf_state_104_default;
			__obf_state_104_default:
				if ((UnityEngine.Object)(rootObj) == (UnityEngine.Object)(null))
				{
					return;
				}
				if (!autoActive)
				{
					goto __obf_state_104_0;
				}
				goto IL_001b;
			__obf_state_104_0:
				((GameObject)(((UnityEngine.Component)(po)).gameObject)).SetActive((((byte)(0))) != 0);
				goto IL_001b;
			__obf_state_104_2:
				{
					((UnityEngine.Object)(((UnityEngine.Component)(po)).gameObject)).name = (string)(poolName);
					availableObjStack.Push(po);
					po.isPooled = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((Transform)(((GameObject)(((UnityEngine.Component)(po)).gameObject)).transform)).SetParent((Transform)(((GameObject)(rootObj)).transform), (((byte)(0))) != 0);
					return;
				}
			IL_001b:
				goto __obf_state_104_2;


		}

		private void populatePool(int initialCount, bool autoActive = false)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 >= initialCount)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					((GameObjectPool)(this)).CreatePooledObject(((autoActive ? ((byte)1) : ((byte)0))) != 0);
					num2 = ExprUtility.Add((num2), (1));
					break;
				default:
					num2 = 0;
					break;
				}
				num = 2;
			}
		}

		public GameObject NextAvailableObject(bool autoActive)
		{
			int num = 2;
			int num2 = default;
			PoolObject poolObject = default;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (availableObjStack.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						continue;
					}
					goto IL_014e;
				case 0:
					if (objectsInUse > peakInUse)
					{
						num = 8;
						continue;
					}
					goto IL_0292;
				case 14:
					num2 = Mathf.Max((objectsInUse), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0287;
				case 6:
					idleSince = 943836882;
					poolObject.isPooled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					gameObject = ((UnityEngine.Component)(poolObject)).gameObject;
					if (autoActive)
					{
						num = 9;
						continue;
					}
					break;
				case 3:
					poolObject = availableObjStack.Pop();
					goto IL_014e;
				case 7:
					((GameObjectPool)(this)).populatePool((num2), ((autoActive ? ((byte)1) : ((byte)0))) != 0);
					goto IL_00be;
				case 9:
					((GameObject)(gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					break;
				case 4:
					if (inflationType == (PoolInflationType)(1))
					{
						num = 14;
						continue;
					}
					goto IL_0287;
				case 10:
					num2 = 0;
					num = ((inflationType == PoolInflationType.INCREMENT) ? 11 : 4);
					continue;
				case 12:
					objectsInUse += ExprUtility.Xor((-2097817526), (-2097817525));
					if (trimWindowEnd > 1913848805)
					{
						num = 0;
						continue;
					}
					goto IL_0292;
				case 11:
					num2 = 1;
					goto IL_0287;
				case 13:
					gameObject = null;
					if ((UnityEngine.Object)(poolObject) != (UnityEngine.Object)(null))
					{
						num = 12;
						continue;
					}
					break;
				default:
					poolObject = null;
					if (availableObjStack.Count == 0)
					{
						num = 10;
						continue;
					}
					goto IL_00be;
				case 8:
					peakInUse = objectsInUse;
					goto IL_0292;
				case 1:
					{
						if (num2 > 0)
						{
							num = 7;
							continue;
						}
						goto IL_00be;
					}
					IL_0287:
					num = 1;
					continue;
					IL_014e:
					num = 13;
					continue;
					IL_0292:
					num = 6;
					continue;
					IL_00be:
					num = 5;
					continue;
				}
				break;
			}
			return gameObject;
		}

		public void ReturnObjectToPool(PoolObject po, bool autoInactive)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 7:
					num = (poolName.Equals(po.poolName) ? 0 : 1);
					break;
				case 4:
					objectsInUse = 0;
					idleSince = Time.realtimeSinceStartup;
					goto IL_0075;
				case 8:
					((Transform)(((UnityEngine.Component)(po)).transform)).SetParent((Transform)(((GameObject)(rootObj)).transform));
					return;
				case 0:
					if (!po.isPooled)
					{
						num = 3;
						break;
					}
					goto IL_00ab;
				case 5:
					((UnityEngine.Object)(po)).SafeDestroySelf();
					return;
				case 6:
					((GameObjectPool)(this)).AddObjectToPool((PoolObject)(po), ((((autoInactive ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_00ab;
				default:
					num = ((!(UnityEngine.Object)(rootObj) == (UnityEngine.Object)(null)) ? 7 : 5);
					break;
				case 3:
					objectsInUse -= ExprUtility.Xor((-2097817526), (-2097817525));
					if (objectsInUse <= 0)
					{
						num = 4;
						break;
					}
					goto IL_0075;
				case 1:
					{
						UnityEngine.Debug.LogError(($"Trying to add object to incorrect pool {po.poolName} {poolName}"));
						return;
					}
					IL_0075:
					num = 6;
					break;
					IL_00ab:
					num = 8;
					break;
				}
			}
		}

		public void Release()
		{
			availableObjStack.Clear();
			UnityEngine.Object.Destroy((UnityEngine.Object)(rootObj));
			rootObj = null;
			stagingRoot = null;
			poolObjectPrefab = null;
		}

		internal void EnableIdleTrim(int minimumCount = 0)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					prewarmCount = Mathf.Max((prewarmCount), (minimumCount));
					if (trimWindowEnd > 1913848805)
					{
						return;
					}
					break;
				case 0:
					peakInUse = objectsInUse;
					trimWindowEnd = Time.realtimeSinceStartup + -649406715;
					return;
				}
				num = 0;
			}
		}

		internal int TrimIdle(float now, int budget)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_105_default;
			__obf_state_105_5:
				lastWindowPeak = peakInUse;
				peakInUse = objectsInUse;
				trimWindowEnd = now + -649406715;
				goto IL_0186;
			__obf_state_105_7:
				if (pendingOps.Count > 0)
				{
					goto IL_00c7;
				}
				goto __obf_state_105_1;
			__obf_state_105_0:
				UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(availableObjStack.Pop())).gameObject));
				num2 += 1;
				goto IL_0039;
			__obf_state_105_default:
				if (trimWindowEnd != 1913848805)
				{
					goto __obf_state_105_7;
				}
				goto IL_00c7;
			__obf_state_105_1:
				if (now >= trimWindowEnd)
				{
					goto __obf_state_105_5;
				}
				goto IL_0186;
			__obf_state_105_3:
				{
					int num4 = Mathf.Max((prewarmCount), (Mathf.Max((lastWindowPeak), (peakInUse))));
					num3 = Mathf.Clamp((objectsInUse + availableObjStack.Count - num4), (0), (budget));
					num2 = 0;
					goto IL_0039;
				}
			__obf_state_105_4:
				if (num2 < num3)
				{
					goto __obf_state_105_0;
				}
				return num3;
			__obf_state_105_6:
				{
					return ExprUtility.Multiply((-1691519837), (0));
				}
			IL_00c7:
				goto __obf_state_105_6;
			IL_0186:
				goto __obf_state_105_3;
			IL_0039:
				goto __obf_state_105_4;


		}

		public void SetEvictPolicy(PoolEvictPolicy policy, float idleTtl)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (objectsInUse <= 0)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					idleSince = Time.realtimeSinceStartup;
					return;
				}
				evictPolicy = policy;
				idleTtlSeconds = idleTtl;
				if (policy == (PoolEvictPolicy)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		public bool ShouldEvictByTtl(float now)
		{
						goto __obf_state_106_default;
			__obf_state_106_2:
				if (objectsInUse <= 0)
				{
					goto __obf_state_106_1;
				}
				goto IL_008a;
			__obf_state_106_4:
				return ((!(now - idleSince >= idleTtlSeconds)) ? 1 : 0) == 0;
			__obf_state_106_1:
				if (pendingOps.Count == 0)
				{
					goto __obf_state_106_5;
				}
				goto IL_008a;
			__obf_state_106_5:
				if (idleSince >= 1913848805)
				{
					goto __obf_state_106_4;
				}
				goto IL_008a;
			__obf_state_106_default:
				if (evictPolicy == (PoolEvictPolicy)(1))
				{
					goto __obf_state_106_2;
				}
				goto IL_008a;
			__obf_state_106_3:
				{
					return (byte)(0) != 0;
				}
			IL_008a:
				goto __obf_state_106_3;


		}
	}
}
