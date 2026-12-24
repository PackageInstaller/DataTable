namespace VGame.Mono
{
	public static class GameObjectPoolHelper
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <InitPoolAsync>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public string poolName;

			public int size;

			public PoolInflationType type;

			public PoolEvictPolicy policy;

			public float idleTtl;

			public bool trimIdle;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 5 : 6);
					ETTask eTTask = default;
					GameObjectPool value = default;
					while (true)
					{
						switch (num2)
						{
						case 12:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							((ETTask)(eTTask)).GetResult();
							break;
						default:
							if (num != (1))
							{
								if (EnableAsyncInstantiate)
								{
									num2 = 1;
									continue;
								}
								goto IL_02cd;
							}
							num2 = 10;
							continue;
						case 14:
							GameObjectPoolHelper.InitPool((string)(poolName), (size), (PoolInflationType)((int)type), (PoolEvictPolicy)((int)policy), (idleTtl), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, ((trimIdle ? ((byte)1) : ((byte)0))) != 0);
							if (poolDict.TryGetValue(poolName, out value))
							{
								num2 = 3;
								continue;
							}
							break;
						case 7:
							((GameObjectPool)(value)).EnableIdleTrim((size));
							goto IL_0301;
						case 2:
							eTTask = ((ETTask)(((GameObjectPool)(value)).WaitPendingAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_02f5;
						case 0:
							if (trimIdle)
							{
								num2 = 7;
								continue;
							}
							goto IL_0301;
						case 3:
							eTTask = ((ETTask)(((GameObjectPool)(value)).PopulateAsync((Mathf.Max((size), (1)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_014b;
						case 13:
							((ETTask)(eTTask)).GetResult();
							break;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02f5;
						case 11:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 9:
							num2 = ((!poolDict.TryGetValue(poolName, out value)) ? 14 : 0);
							continue;
						case 1:
							if (Application.isPlaying)
							{
								num2 = 9;
								continue;
							}
							goto IL_02cd;
						case 8:
							GameObjectPoolHelper.InitPool((string)(poolName), (size), (PoolInflationType)((int)type), (PoolEvictPolicy)((int)policy), (idleTtl), (((byte)(1))) != 0, ((trimIdle ? ((byte)1) : ((byte)0))) != 0);
							break;
						case 10:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_014b;
							}
							IL_0301:
							num2 = 2;
							continue;
							IL_02cd:
							num2 = 8;
							continue;
							IL_014b:
							num2 = 4;
							continue;
							IL_02f5:
							num2 = 13;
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
		private struct <InitPoolFormGamObjectAsync>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GameObject pb;

			public int size;

			public PoolInflationType type;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2;
					if (num == 0)
					{
						num2 = 2;
						goto IL_015d;
					}
					switch (0)
					{
					}
					string text = ((UnityEngine.Object)(pb)).name;
					if (!poolDict.ContainsKey(text))
					{
						try
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								case 0:
									UnityEngine.Debug.LogError(("[ResourceManager] Invalide prefab name for pooling :" + text));
									goto end_IL_0071;
								default:
									num2 = ((UnityEngine.Object)(pb) == (UnityEngine.Object)(null) ? 0 : 2);
									continue;
								case 2:
									poolDict[text] = new GameObjectPool(text, pb, GameObject.Find((string)("Global/PoolRoot")), size, type, (PoolEvictPolicy)(0), 1625819369, null, (byte)(1) != 0);
									break;
								}
								break;
							}
							goto IL_01a1;
							end_IL_0071:;
						}
						catch (Exception ex)
						{
							switch (0)
							{
							default:
								UnityEngine.Debug.LogError((ex));
								break;
							}
							goto IL_01a1;
						}
					}
					goto end_IL_0024;
					IL_015d:
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01d7;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_01d7;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01d7:
							num2 = 0;
							continue;
						}
						break;
					}
					goto end_IL_0024;
					IL_01a1:
					num2 = 1;
					goto IL_015d;
					end_IL_0024:;
				}
				catch (Exception ex2)
				{
					switch (0)
					{
					}
					Exception ex3 = ex2;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex3));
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

		public static bool EnableAsyncInstantiate = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		private static Dictionary<string, GameObjectPool> poolDict = new Dictionary<string, GameObjectPool>();

		private static readonly List<string> s_evictBuf = new List<string>();

		private const int MaxTrimPerTick = 8;

		private static LoaderManageComponent s_hookedMgr;

		private static void EnsureTickHook()
		{
			int num = 2;
			LoaderManageComponent loaderManageComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (loaderManageComponent == s_hookedMgr)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					((LoaderManageComponent)(loaderManageComponent)).OnCacheTick += (Action)(new Action(TickPools));
					s_hookedMgr = loaderManageComponent;
					return;
				}
				loaderManageComponent = ET.Singleton<LoaderManageComponent>.Instance;
				if (loaderManageComponent == null)
				{
					return;
				}
				num = 1;
			}
		}

		public static void InitPool(string poolName, int size, PoolInflationType type = PoolInflationType.DOUBLE, PoolEvictPolicy policy = PoolEvictPolicy.Resident, float idleTtl = 15f)
		{
			GameObjectPoolHelper.InitPool((string)(poolName), (size), (PoolInflationType)((int)type), (PoolEvictPolicy)((int)policy), (idleTtl), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0);
		}

		public static void InitPool(string poolName, int size, PoolInflationType type, bool trimIdle)
		{
			GameObjectPoolHelper.InitPool((string)(poolName), (size), (PoolInflationType)((int)type), (PoolEvictPolicy)(0), (1625819369), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, ((trimIdle ? ((byte)1) : ((byte)0))) != 0);
		}

		public static ETTask InitPoolAsync(string poolName, int size, PoolInflationType type = PoolInflationType.DOUBLE, PoolEvictPolicy policy = PoolEvictPolicy.Resident, float idleTtl = 15f)
		{
			return GameObjectPoolHelper.InitPoolAsync((string)(poolName), (size), (PoolInflationType)((int)type), (((byte)(0))) != 0, (PoolEvictPolicy)((int)policy), (idleTtl));
		}

		[AsyncStateMachine(typeof(<InitPoolAsync>d__9))]
		public unsafe static ETTask InitPoolAsync(string poolName, int size, PoolInflationType type, bool trimIdle, PoolEvictPolicy policy = PoolEvictPolicy.Resident, float idleTtl = 15f)
		{
			<InitPoolAsync>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.poolName = poolName;
			obj.size = size;
			obj.type = type;
			obj.trimIdle = trimIdle;
			obj.policy = policy;
			obj.idleTtl = idleTtl;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GameObjectPoolHelper.<InitPoolAsync>d__9*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static int PlannedCount(string poolName)
		{
			int num = 1;
			GameObjectPool value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return ((GameObjectPool)(value)).PlannedCount;
				}
				num = (poolDict.TryGetValue(poolName, out value) ? 2 : 0);
			}
		}

		public unsafe static int PrewarmPool(string poolName, int target, int budget, bool trimIdle, out bool complete)
		{
			int num = 6;
			GameObjectPool value = default;
			GameObjectPool gameObjectPool3 = default;
			int num6 = default;
			int num8 = default;
			GameObjectPool gameObjectPool = default;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				GameObjectPool gameObjectPool2;
				int num5;
				int num7;
				int num9;
				switch (num)
				{
				default:
					if (!poolDict.TryGetValue(poolName, out value))
					{
						num = 2;
						break;
					}
					if (trimIdle)
					{
						num = 5;
						break;
					}
					goto IL_0121;
				case 5:
					((GameObjectPool)(value)).EnableIdleTrim((target));
					goto IL_0121;
				case 3:
					gameObjectPool2 = gameObjectPool3;
					num5 = num6;
					num7 = num8;
					num9 = (Application.isPlaying ? 1 : 0);
					goto IL_014a;
				case 0:
				{
					GameObjectPool gameObjectPool4 = value;
					if (EnableAsyncInstantiate)
					{
						num8 = budget;
						num6 = target;
						gameObjectPool3 = gameObjectPool4;
						num = 3;
					}
					else
					{
						num8 = budget;
						num6 = target;
						gameObjectPool3 = gameObjectPool4;
						num = 1;
					}
					break;
				}
				case 2:
					GameObjectPoolHelper.InitPool((string)(poolName), (target), (PoolInflationType)(0), (PoolEvictPolicy)(0), (1625819369), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, ((trimIdle ? ((byte)1) : ((byte)0))) != 0);
					if (!poolDict.TryGetValue(poolName, out value))
					{
						num = 4;
						break;
					}
					goto IL_0121;
				case 4:
					complete = (byte)(1) != 0;
					return 0;
				case 1:
					gameObjectPool2 = gameObjectPool3;
					num5 = num6;
					num7 = num8;
					num9 = 0;
					goto IL_014a;
				case 7:
					{
						return ((GameObjectPool)(gameObjectPool)).Prewarm((num2), (num3), (((byte)num4)) != 0, out complete);
					}
					IL_0121:
					num = 0;
					break;
					IL_014a:
					num4 = num9;
					num3 = num7;
					num2 = num5;
					gameObjectPool = gameObjectPool2;
					num = 7;
					break;
				}
			}
		}

		private static void InitPool(string poolName, int size, PoolInflationType type, PoolEvictPolicy policy, float idleTtl, bool populateNow, bool trimIdle)
		{
			int num = 1;
			GameObjectPool value = default;
			GameObject gameObject3 = default;
			GameObject gameObject2 = default;
			GameObjectPool gameObjectPool = default;
			Exception ex2 = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					GameObjectPoolHelper.EnsureTickHook();
					if (poolDict.TryGetValue(poolName, out value))
					{
						if (trimIdle)
						{
							break;
						}
						return;
					}
					GameObject gameObject = null;
					try
					{
						num = 6;
						while (true)
						{
							switch (num)
							{
							case 2:
								gameObject3 = GameObjectPoolHelper.GetGameObjectByResType((string)(poolName));
								goto IL_017e;
							case 0:
								num = ((!(UnityEngine.Object)(gameObject3) == (UnityEngine.Object)(null)) ? 10 : 5);
								break;
							case 9:
								UnityEngine.Object.Destroy((UnityEngine.Object)(gameObject));
								goto IL_0098;
							default:
								gameObject2 = GameObject.Find((string)("Global/PoolRoot"));
								if (Application.isPlaying)
								{
									num = 4;
									break;
								}
								goto IL_00bb;
							case 8:
								UnityEngine.Debug.LogError(("[ResourceManager] Invalide prefab name for pooling :" + poolName));
								return;
							case 1:
								((GameObjectPool)(gameObjectPool)).EnableIdleTrim((0));
								goto IL_01b8;
							case 4:
								if ((UnityEngine.Object)(gameObject2) != (UnityEngine.Object)(null))
								{
									num = 7;
									break;
								}
								goto IL_00bb;
							case 5:
								if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
								{
									num = 9;
									break;
								}
								goto IL_0098;
							case 10:
								gameObjectPool = new GameObjectPool(poolName, gameObject3, gameObject2, size, type, policy, idleTtl, gameObject, populateNow);
								if (trimIdle)
								{
									num = 1;
									break;
								}
								goto IL_01b8;
							case 7:
							{
								gameObject = new GameObject(poolName + "Pool");
								((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(((GameObject)(gameObject2)).transform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								AssetScopeBinder assetScopeBinder = ((GameObject)(gameObject)).AddComponent<AssetScopeBinder>();
								gameObject3 = ResManager.Load<GameObject>((string)(poolName), (UnityEngine.Component)(assetScopeBinder));
								goto IL_017e;
							}
							case 3:
								{
									poolDict[poolName] = gameObjectPool;
									return;
								}
								IL_0098:
								num = 8;
								break;
								IL_01b8:
								num = 3;
								break;
								IL_017e:
								num = 0;
								break;
								IL_00bb:
								num = 2;
								break;
							}
						}
					}
					catch (Exception ex)
					{
						num = 2;
						while (true)
						{
							Exception ex3;
							switch (num)
							{
							default:
								ex3 = ex;
								if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
								{
									ex2 = ex3;
									num = 1;
									break;
								}
								goto IL_02a5;
							case 1:
								ex3 = ex2;
								UnityEngine.Object.Destroy((UnityEngine.Object)(gameObject));
								goto IL_02a5;
							case 0:
								{
									UnityEngine.Debug.LogError((ex2));
									return;
								}
								IL_02a5:
								ex2 = ex3;
								num = 0;
								break;
							}
						}
					}
				}
				case 0:
					((GameObjectPool)(value)).EnableIdleTrim((size));
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<InitPoolFormGamObjectAsync>d__13))]
		public unsafe static ETTask InitPoolFormGamObjectAsync(GameObject pb, int size, PoolInflationType type = PoolInflationType.DOUBLE)
		{
			<InitPoolFormGamObjectAsync>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.pb = pb;
			obj.size = size;
			obj.type = type;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GameObjectPoolHelper.<InitPoolFormGamObjectAsync>d__13*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static GameObject GetObjectFromPool(string poolName, bool autoActive = true, int autoCreate = 0)
		{
			return GameObjectPoolHelper.GetObjectFromPool((string)(poolName), ((autoActive ? ((byte)1) : ((byte)0))) != 0, (autoCreate), (((byte)(0))) != 0);
		}

		public static GameObject GetObjectFromPool(string poolName, bool autoActive, int autoCreate, bool trimIdle)
		{
			int num = 4;
			GameObject result = default;
			GameObjectPool value = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					result = ((GameObjectPool)(value)).NextAvailableObject(((autoActive ? ((byte)1) : ((byte)0))) != 0);
					break;
				default:
					result = null;
					if (!poolDict.ContainsKey(poolName))
					{
						num = 3;
						continue;
					}
					goto IL_00d3;
				case 1:
					GameObjectPoolHelper.InitPool((string)(poolName), (autoCreate), (PoolInflationType)(0), (PoolEvictPolicy)(0), (1625819369));
					goto IL_00d3;
				case 2:
					if (!poolDict.TryGetValue(poolName, out value))
					{
						break;
					}
					if (trimIdle)
					{
						num = 0;
						continue;
					}
					goto IL_0048;
				case 3:
					if (autoCreate > 0)
					{
						num = 1;
						continue;
					}
					goto IL_00d3;
				case 0:
					{
						((GameObjectPool)(value)).EnableIdleTrim((0));
						goto IL_0048;
					}
					IL_00d3:
					num = 2;
					continue;
					IL_0048:
					num = 5;
					continue;
				}
				break;
			}
			return result;
		}

		public static bool HasAvailableObject(string poolName)
		{
			int num = 0;
			GameObjectPool value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((GameObjectPool)(value)).AvailableCount > 0;
				case 1:
					return (byte)(0) != 0;
				}
				num = (poolDict.TryGetValue(poolName, out value) ? 2 : 1);
			}
		}

		public static void ReturnObjectToPool(GameObject go, bool autoInactive = true)
		{
			int num = 0;
			GameObjectPool value = default;
			PoolObject poolObject = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					value = null;
					num = (poolDict.TryGetValue(poolObject.poolName, out value) ? 1 : 2);
					continue;
				case 2:
					UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(poolObject)).gameObject));
					return;
				case 1:
					((GameObjectPool)(value)).ReturnObjectToPool((PoolObject)(poolObject), ((autoInactive ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				poolObject = ((GameObject)(go)).GetComponent<PoolObject>();
				if (!(UnityEngine.Object)(poolObject) == (UnityEngine.Object)(null))
				{
					num = 3;
					continue;
				}
				return;
			}
		}

		public static void ReturnTransformToPool(Transform t)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(t) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					GameObjectPoolHelper.ReturnObjectToPool((GameObject)(((UnityEngine.Component)(t)).gameObject), (((byte)(1))) != 0);
					return;
				}
				num = 0;
			}
		}

		public static GameObject GetGameObjectByResType(string poolName)
		{
			return ResManager.Load<GameObject>((string)(poolName));
		}

		private static void ReleasePoolInstance(GameObjectPool pool)
		{
			if (pool == null)
			{
				return;
			}
			int num = 1;
			GameObject gameObject = default;
			AssetScopeBinder assetScopeBinder = default;
			while (true)
			{
				switch (num)
				{
				default:
					((GameObjectPool)(pool)).CompletePending();
					gameObject = ((GameObjectPool)(pool)).Root;
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto case 2;
				case 3:
				{
					AssetScopeBinder assetScopeBinder2 = ((GameObject)(gameObject)).GetComponent<AssetScopeBinder>();
					if ((object)assetScopeBinder2 == null)
					{
						assetScopeBinder = assetScopeBinder2;
						num = 2;
					}
					else
					{
						assetScopeBinder = assetScopeBinder2;
						num = 0;
					}
					break;
				}
				case 0:
					((AssetScopeBinder)(assetScopeBinder)).ReleaseLoader();
					goto case 2;
				case 2:
					num = 4;
					break;
				case 4:
					((GameObjectPool)(pool)).Release();
					return;
				}
			}
		}

		public static void ReleasePool(string poolName)
		{
			int num = 0;
			GameObjectPool value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (poolDict.TryGetValue(poolName, out value))
					{
						break;
					}
					return;
				case 1:
					GameObjectPoolHelper.ReleasePoolInstance((GameObjectPool)(value));
					poolDict.Remove(poolName);
					return;
				}
				num = 1;
			}
		}

		public static void ReleaseAll()
		{
			switch (0)
			{
			}
			Dictionary<string, GameObjectPool>.Enumerator enumerator = poolDict.GetEnumerator();
			try
			{
				while (true)
				{
					IL_003d:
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
							goto end_IL_002d;
						}
						GameObjectPoolHelper.ReleasePoolInstance((GameObjectPool)(enumerator.Current.Value));
						goto IL_003d;
						continue;
						end_IL_002d:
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
			poolDict.Clear();
		}

		public static bool HasPool(string poolName)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 1:
					return poolDict.ContainsKey(poolName);
				}
				num = ((!string.IsNullOrEmpty(poolName)) ? 1 : 2);
			}
		}

		public static void CollectPoolNames(ICollection<string> into)
		{
			switch (0)
			{
			default:
			{
				Dictionary<string, GameObjectPool>.Enumerator enumerator = poolDict.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							}
							break;
						}
						into.Add(enumerator.Current.Key);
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
			}
			}
		}

		public static void SetPoolEvict(string poolName, PoolEvictPolicy policy, float idleTtl = 15f)
		{
			GameObjectPool value = default;
						goto __obf_state_107_default;
			__obf_state_107_default:
				if (string.IsNullOrEmpty(poolName))
				{
					return;
				}
				goto __obf_state_107_1;
			__obf_state_107_1:
				if (poolDict.TryGetValue(poolName, out value))
				{
					goto __obf_state_107_2;
				}
				return;
			__obf_state_107_2:
				((GameObjectPool)(value)).SetEvictPolicy((PoolEvictPolicy)((int)policy), (idleTtl));
				return;


		}

		public static void TickPools()
		{
			switch (0)
			{
			default:
			{
				float num = Time.realtimeSinceStartup;
				int num2 = 8;
				s_evictBuf.Clear();
				Dictionary<string, GameObjectPool>.Enumerator enumerator = poolDict.GetEnumerator();
				int num3;
				try
				{
					KeyValuePair<string, GameObjectPool> current = default;
					while (true)
					{
						IL_00b0:
						num3 = 0;
						while (true)
						{
							switch (num3)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_004f;
								}
								num3 = 3;
								continue;
							case 1:
								num2 -= ((GameObjectPool)(current.Value)).TrimIdle((num), (num2));
								break;
							case 2:
								s_evictBuf.Add(current.Key);
								break;
							default:
								current = enumerator.Current;
								num3 = (((GameObjectPool)(current.Value)).ShouldEvictByTtl((num)) ? 2 : 1);
								continue;
							}
							goto IL_00b0;
							continue;
							end_IL_004f:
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
				num3 = 3;
				int num4 = default;
				while (true)
				{
					switch (num3)
					{
					case 1:
						GameObjectPoolHelper.ReleasePool((string)(s_evictBuf[num4]));
						num4 += 1;
						goto IL_012f;
					case 2:
						num3 = ((num4 < s_evictBuf.Count) ? 1 : 0);
						break;
					default:
						num4 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_012f;
					case 0:
						{
							s_evictBuf.Clear();
							return;
						}
						IL_012f:
						num3 = 2;
						break;
					}
				}
			}
			}
		}
	}
}
