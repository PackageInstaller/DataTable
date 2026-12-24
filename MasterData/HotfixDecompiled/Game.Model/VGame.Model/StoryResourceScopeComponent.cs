namespace VGame.Model
{
	[ComponentOf(typeof(Story))]
	public sealed class StoryResourceScopeComponent : Entity, IAwake, IDestroy
	{
		private sealed class ScenePrefabSlot
		{
			public GameObject Instance;

			public bool Creating;

			public bool Taken;

			public List<ETTask> Waiters;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PrewarmScenePrefabAsync>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoryResourceScopeComponent <>4__this;

			public string path;

			public Transform parent;

			public Func<GameObject, Transform, ETTask<GameObject>> instantiate;

			private ScenePrefabSlot <slot>5__2;

			private Dictionary<string, ScenePrefabSlot> <slots>5__3;

			private GameObject <root>5__4;

			private GameObject <instance>5__5;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoryResourceScopeComponent storyResourceScopeComponent = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 5 : 10);
					ETTask eTTask2 = default;
					List<ETTask> list = default;
					ETTask eTTask = default;
					ScenePrefabSlot scenePrefabSlot = default;
					GameObject gameObject = default;
					ETTask<GameObject> eTTask3 = default;
					object obj5 = default;
					object obj6 = default;
					int num4 = default;
					object obj2 = default;
					object obj4 = default;
					List<ETTask> waiters = default;
					while (true)
					{
						List<ETTask> list2;
						switch (num2)
						{
						case 11:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 3:
							list.Add(eTTask);
							eTTask2 = ((ETTask)(eTTask)).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_0200;
						case 8:
							<slots>5__3 = storyResourceScopeComponent.m_scenePrefabs;
							<root>5__4 = storyResourceScopeComponent.m_sceneStagingRoot;
							<slot>5__2.Creating = (byte)(1) != 0;
							AssetCache.Borrow((string)(path));
							<instance>5__5 = null;
							break;
						case 4:
							eTTask = ETTask.Create((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							scenePrefabSlot = <slot>5__2;
							list2 = scenePrefabSlot.Waiters;
							if (list2 == null)
							{
								list = list2;
								num2 = 2;
								continue;
							}
							goto IL_03ab;
						default:
							if (num != (1))
							{
								num2 = 0;
								continue;
							}
							break;
						case 7:
							if ((UnityEngine.Object)(parent) == (UnityEngine.Object)(null))
							{
								goto end_IL_0034;
							}
							num2 = 6;
							continue;
						case 14:
							num2 = (<slot>5__2.Creating ? 4 : 12);
							continue;
						case 12:
							gameObject = AssetCache.GetCachedAsset<GameObject>((string)(path));
							if ((UnityEngine.Object)(<slot>5__2.Instance) != (UnityEngine.Object)(null))
							{
								goto end_IL_0034;
							}
							num2 = 15;
							continue;
						case 15:
							if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
							{
								goto end_IL_0034;
							}
							num2 = 7;
							continue;
						case 0:
							if (storyResourceScopeComponent.m_scenePrefabs != null)
							{
								num2 = 1;
								continue;
							}
							goto end_IL_0034;
						case 2:
							list2 = (scenePrefabSlot.Waiters = new List<ETTask>());
							goto IL_03ab;
						case 9:
							((ETTask)(eTTask2)).GetResult();
							goto end_IL_0034;
						case 13:
							storyResourceScopeComponent.m_sceneStagingRoot = new GameObject("StoryScenePreload");
							((GameObject)(storyResourceScopeComponent.m_sceneStagingRoot)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((Transform)(((GameObject)(storyResourceScopeComponent.m_sceneStagingRoot)).transform)).SetParent((Transform)(parent), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							goto IL_00ef;
						case 1:
							if (storyResourceScopeComponent.m_scenePrefabs.TryGetValue(path, out <slot>5__2))
							{
								num2 = 14;
								continue;
							}
							goto end_IL_0034;
						case 5:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0200;
						case 6:
							{
								if ((UnityEngine.Object)(storyResourceScopeComponent.m_sceneStagingRoot) == (UnityEngine.Object)(null))
								{
									num2 = 13;
									continue;
								}
								goto IL_00ef;
							}
							IL_00ef:
							num2 = 8;
							continue;
							IL_0200:
							num2 = 9;
							continue;
							IL_03ab:
							list = list2;
							num2 = 3;
							continue;
						}
						try
						{
							num2 = 3;
							while (true)
							{
								switch (num2)
								{
								case 4:
								{
									GameObject gameObject2 = ((ETTask<GameObject>)(eTTask3)).GetResult();
									<instance>5__5 = gameObject2;
									if (storyResourceScopeComponent.m_scenePrefabs == <slots>5__3)
									{
										num2 = 1;
										break;
									}
									goto IL_03fe;
								}
								case 5:
									eTTask3 = (ETTask<GameObject>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0538;
								case 8:
									Log.LogInfo((string)("[Story][ScenePrewarm][Start] resKey={0}"), (string)(path));
									eTTask3 = ((ETTask<GameObject>)(instantiate(gameObject, ((GameObject)(<root>5__4)).transform))).GetAwaiter();
									if (!((ETTask<GameObject>)(eTTask3)).IsCompleted)
									{
										num2 = 9;
										break;
									}
									goto IL_0538;
								default:
									num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 8 : 5);
									break;
								case 7:
									UnityEngine.Object.Destroy((UnityEngine.Object)(<instance>5__5));
									goto end_IL_03c1;
								case 1:
									if (!<slot>5__2.Taken)
									{
										num2 = 2;
										break;
									}
									goto IL_03fe;
								case 6:
									if ((UnityEngine.Object)(<instance>5__5) != (UnityEngine.Object)(null))
									{
										num2 = 7;
										break;
									}
									goto end_IL_03c1;
								case 0:
									<slot>5__2.Instance = <instance>5__5;
									goto end_IL_03c1;
								case 2:
									if ((UnityEngine.Object)(<root>5__4) != (UnityEngine.Object)(null))
									{
										num2 = 0;
										break;
									}
									goto IL_03fe;
								case 9:
									{
										num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
										<>u__1 = eTTask3;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<GameObject>*)((UIntPtr)(&eTTask3)), ref this);
										return;
									}
									IL_03fe:
									num2 = 6;
									break;
									IL_0538:
									num2 = 4;
									break;
								}
								continue;
								end_IL_03c1:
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
								Log.Warning((string)(ZString.Format((string)("[Story] 场景预实例化失败，播放时按原路径创建：{0}，{1}"), (string)(path), (string)(ex2.Message))));
								break;
							}
							}
						}
						finally
						{
							num2 = 1;
							while (true)
							{
								object obj;
								object obj3;
								int num3;
								switch (num2)
								{
								case 4:
									UnityEngine.Object.Destroy((UnityEngine.Object)(<root>5__4));
									goto IL_07fb;
								case 10:
									if ((UnityEngine.Object)(<root>5__4) != (UnityEngine.Object)(null))
									{
										num2 = 8;
										continue;
									}
									goto IL_07fb;
								case 9:
									Log.LogInfo((string)(obj5), (string)(obj6), (num4), (((UnityEngine.Object)(<slot>5__2.Instance) != (UnityEngine.Object)(null) ? ((byte)1) : ((byte)0))) != 0);
									AssetCache.Return((string)(path));
									if (storyResourceScopeComponent.m_scenePrefabs == <slots>5__3)
									{
										num2 = 2;
										continue;
									}
									goto IL_0672;
								default:
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										num2 = 0;
										continue;
									}
									break;
								case 6:
									obj = obj2;
									obj3 = obj4;
									num3 = 0;
									goto IL_087a;
								case 5:
									if (storyResourceScopeComponent.m_scenePrefabs != <slots>5__3)
									{
										num2 = 10;
										continue;
									}
									goto IL_07fb;
								case 12:
									<slots>5__3.Remove(path);
									goto IL_07fb;
								case 2:
									if (<slot>5__2.Taken)
									{
										num2 = 12;
										continue;
									}
									goto IL_0672;
								case 0:
								{
									<slot>5__2.Creating = (byte)(0) != 0;
									string text = path;
									if (!(UnityEngine.Object)(<instance>5__5) != (UnityEngine.Object)(null))
									{
										obj4 = text;
										obj2 = "[Story][ScenePrewarm][End] resKey={0} instanceId={1} cached={2}";
										num2 = 6;
									}
									else
									{
										obj4 = text;
										obj2 = "[Story][ScenePrewarm][End] resKey={0} instanceId={1} cached={2}";
										num2 = 7;
									}
									continue;
								}
								case 8:
									if (!StoryResourceScopeComponent.HasPendingClones((Dictionary<string, StoryResourceScopeComponent.ScenePrefabSlot>)(<slots>5__3)))
									{
										num2 = 4;
										continue;
									}
									goto IL_07fb;
								case 11:
									waiters = <slot>5__2.Waiters;
									<slot>5__2.Waiters = null;
									if (waiters != null)
									{
										num2 = 3;
										continue;
									}
									break;
								case 7:
									obj = obj2;
									obj3 = obj4;
									num3 = ((UnityEngine.Object)(<instance>5__5)).GetInstanceID();
									goto IL_087a;
								case 3:
									{
										List<ETTask>.Enumerator enumerator = waiters.GetEnumerator();
										try
										{
											while (true)
											{
												IL_08c3:
												num2 = 1;
												while (true)
												{
													switch (num2)
													{
													case 1:
														if (!enumerator.MoveNext())
														{
															goto end_IL_089e;
														}
														num2 = 0;
														continue;
													}
													((ETTask)(enumerator.Current)).SetResult();
													goto IL_08c3;
													continue;
													end_IL_089e:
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
												default:
													if (num < 0)
													{
														goto IL_0923;
													}
													break;
												case 0:
													((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
													break;
												}
												break;
												IL_0923:
												num2 = 0;
											}
										}
										break;
									}
									IL_07fb:
									num2 = 11;
									continue;
									IL_0672:
									num2 = 5;
									continue;
									IL_087a:
									num4 = num3;
									obj6 = obj3;
									obj5 = obj;
									num2 = 9;
									continue;
								}
								break;
							}
						}
						break;
						continue;
						end_IL_0034:
						break;
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<slot>5__2 = null;
					<slots>5__3 = null;
					<root>5__4 = null;
					<instance>5__5 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<slot>5__2 = null;
				<slots>5__3 = null;
				<root>5__4 = null;
				<instance>5__5 = null;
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

		private ALoader m_loader;

		private long m_loaderLeaseId;

		private string m_loaderName;

		private Dictionary<string, ScenePrefabSlot> m_scenePrefabs;

		private GameObject m_sceneStagingRoot;

		private static bool HasPendingClones(Dictionary<string, ScenePrefabSlot> slots)
		{
			switch (0)
			{
			default:
			{
				Dictionary<string, ScenePrefabSlot>.ValueCollection.Enumerator enumerator = slots.Values.GetEnumerator();
				try
				{
					while (true)
					{
						IL_007e:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_002e;
								}
								num = 1;
								continue;
							case 0:
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							}
							if (enumerator.Current.Creating)
							{
								num = 0;
								continue;
							}
							goto IL_007e;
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
				return 0 switch
				{
					_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
				};
			}
			}
		}

		public void RegisterScenePrefabs(IReadOnlyList<string> paths)
		{
			int num2 = default;
						goto __obf_state_1209_default;
			__obf_state_1209_4:
				m_scenePrefabs.Add(paths[num2], new ScenePrefabSlot());
				goto IL_008c;
			__obf_state_1209_6:
				if (!m_scenePrefabs.ContainsKey(paths[num2]))
				{
					goto __obf_state_1209_4;
				}
				goto IL_008c;
			__obf_state_1209_5:
				if (num2 < paths.Count)
				{
					goto __obf_state_1209_0;
				}
				return;
			__obf_state_1209_1:
				m_scenePrefabs = new Dictionary<string, ScenePrefabSlot>();
				goto IL_006c;
			__obf_state_1209_3:
				num2 += 1;
				goto IL_002d;
			__obf_state_1209_0:
				if (m_scenePrefabs == null)
				{
					goto __obf_state_1209_1;
				}
				goto IL_006c;
			__obf_state_1209_default:
				{
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_002d;
				}
			IL_008c:
				goto __obf_state_1209_3;
			IL_002d:
				goto __obf_state_1209_5;
			IL_006c:
				goto __obf_state_1209_6;


		}

		public void CollectPendingScenePrefabs(List<string> paths)
		{
			int num = 0;
			KeyValuePair<string, ScenePrefabSlot> current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (m_scenePrefabs == null)
					{
						return;
					}
					break;
				case 1:
				{
					Dictionary<string, ScenePrefabSlot>.Enumerator enumerator = m_scenePrefabs.GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 0;
									continue;
								default:
									current = enumerator.Current;
									if ((UnityEngine.Object)(current.Value.Instance) == (UnityEngine.Object)(null))
									{
										num = 1;
										continue;
									}
									break;
								case 1:
									paths.Add(current.Key);
									break;
								}
								break;
							}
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
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<PrewarmScenePrefabAsync>d__9))]
		public unsafe ETTask PrewarmScenePrefabAsync(string path, Transform parent, Func<GameObject, Transform, ETTask<GameObject>> instantiate)
		{
			<PrewarmScenePrefabAsync>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.path = path;
			obj.parent = parent;
			obj.instantiate = instantiate;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryResourceScopeComponent.<PrewarmScenePrefabAsync>d__9*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public GameObject TakePrewarmedScene(string path)
		{
			int num = 4;
			ScenePrefabSlot value = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((!value.Creating) ? 0 : 1);
					break;
				default:
					if (m_scenePrefabs != null)
					{
						num = 7;
						break;
					}
					goto IL_00ec;
				case 7:
					if (!m_scenePrefabs.TryGetValue(path, out value))
					{
						goto IL_00ec;
					}
					num = 5;
					break;
				case 1:
					value.Taken = (byte)(1) != 0;
					goto IL_00ee;
				case 0:
					m_scenePrefabs.Remove(path);
					goto IL_00ee;
				case 3:
					Log.LogInfo((string)("[Story][ScenePrewarm][Take] resKey={0} instanceId={1}"), (string)(path), (((UnityEngine.Object)(value.Instance)).GetInstanceID()));
					goto IL_0058;
				case 2:
					if ((UnityEngine.Object)(value.Instance) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0058;
				case 6:
					{
						return value.Instance;
					}
					IL_0058:
					num = 6;
					break;
					IL_00ee:
					num = 2;
					break;
					IL_00ec:
					return null;
				}
			}
		}

		public ALoader AcquireLoader(string loaderName)
		{
			int num = 5;
			LoaderComponent loaderComponent = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					m_loader = ((LoaderComponent)(loaderComponent)).Get((string)(m_loaderName), (((byte)(1))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num = ((m_loader != null) ? 7 : 0);
					break;
				case 1:
					Log.Error((string)("[StoryResourceScope] Cannot acquire a loader with an empty name."));
					return null;
				default:
					num = (string.IsNullOrEmpty(loaderName) ? 1 : 8);
					break;
				case 0:
					m_loader = null;
					m_loaderLeaseId = 0;
					goto IL_0162;
				case 6:
					if (m_loaderName != loaderName)
					{
						num = 3;
						break;
					}
					goto IL_0090;
				case 3:
					Log.Error((string)(ZString.Format((string)("[StoryResourceScope] Loader name changed within one story scope: old={0}, new={1}"), (string)(m_loaderName), (string)(loaderName))));
					return null;
				case 4:
					return m_loader;
				case 7:
					m_loader.IsScopeOwned = (byte)(1) != 0;
					m_loaderLeaseId = m_loader.LeaseId;
					goto IL_0162;
				case 2:
					m_loaderName = loaderName;
					loaderComponent = Singleton<LoaderComponent>.Instance;
					num = ((!((LoaderComponent)(loaderComponent)).IsLeaseActive((ALoader)(m_loader), (m_loaderLeaseId))) ? 10 : 4);
					break;
				case 8:
					if (!string.IsNullOrEmpty(m_loaderName))
					{
						num = 6;
						break;
					}
					goto IL_0090;
				case 9:
					{
						return m_loader;
					}
					IL_0162:
					num = 9;
					break;
					IL_0090:
					num = 2;
					break;
				}
			}
		}

		public ALoader GetActiveLoader()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!((LoaderComponent)(Singleton<LoaderComponent>.Instance)).IsLeaseActive((ALoader)(m_loader), (m_loaderLeaseId))) ? 2 : 1);
					break;
				case 1:
					return m_loader;
				case 2:
					m_loader = null;
					m_loaderLeaseId = 0;
					return null;
				}
			}
		}

		public void Release()
		{
			GameObject sceneStagingRoot = default;
			LoaderComponent loaderComponent = default;
			ALoader loader = default;
			long loaderLeaseId = default;
			Dictionary<string, ScenePrefabSlot> scenePrefabs = default;
						goto __obf_state_1210_default;
			__obf_state_1210_2:
				UnityEngine.Object.Destroy((UnityEngine.Object)(sceneStagingRoot));
				goto IL_0039;
			__obf_state_1210_0:
				((LoaderComponent)(loaderComponent)).Release((ALoader)(loader), (loaderLeaseId));
				return;
			__obf_state_1210_3:
				loader = m_loader;
				loaderLeaseId = m_loaderLeaseId;
				m_loader = null;
				m_loaderLeaseId = ExprUtility.Multiply((-1691519837), (0));
				m_loaderName = null;
				loaderComponent = Singleton<LoaderComponent>.Instance;
				if (loader != null && loaderComponent != null)
				{
					goto __obf_state_1210_0;
				}
				return;
			__obf_state_1210_default:
				scenePrefabs = m_scenePrefabs;
				sceneStagingRoot = m_sceneStagingRoot;
				m_scenePrefabs = null;
				m_sceneStagingRoot = null;
				if (!(UnityEngine.Object)(sceneStagingRoot) != (UnityEngine.Object)(null))
				{
					goto IL_0039;
				}
				if (scenePrefabs != null)
				{
					goto __obf_state_1210_1;
				}
				goto IL_0070;
			__obf_state_1210_1:
				{
					if (StoryResourceScopeComponent.HasPendingClones((Dictionary<string, StoryResourceScopeComponent.ScenePrefabSlot>)(scenePrefabs)))
					{
						goto IL_0039;
					}
					goto IL_0070;
				}
			IL_0039:
				goto __obf_state_1210_3;
			IL_0070:
				goto __obf_state_1210_2;


		}
	}
}
