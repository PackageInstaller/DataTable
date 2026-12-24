namespace VGame.FunctionView.Biz.Story
{
	public static class StoryResPreloadUtil
	{
		internal sealed class ScenePrewarmBatch
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <PrewarmAfterAsync>d__3 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public StoryResourceScopeComponent scope;

				public ETTask previous;

				public SceneLoaderComponent sceneLoader;

				public UILoadingComponent loading;

				public Transform parent;

				private long <scopeId>5__2;

				private VGame.Core.Pool.PooledObject<List<string>> <__paths>5__3;

				private object <>u__1;

				private List<string>.Enumerator <>7__wrap3;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					try
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if ((uint)num > (uint)(1))
								{
									goto IL_003c;
								}
								break;
							case 1:
								<scopeId>5__2 = ((Entity)(scope)).InstanceId;
								break;
							}
							break;
							IL_003c:
							num2 = 1;
						}
						try
						{
							num2 = ((num != 0) ? 4 : 0);
							List<string> list = default;
							ETTask eTTask = default;
							string current = default;
							GameObject gameObject = default;
							while (true)
							{
								switch (num2)
								{
								case 2:
									<__paths>5__3 = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list)));
									break;
								default:
									if (num != ExprUtility.Xor((-2097817526), (-2097817525)))
									{
										num2 = 3;
										continue;
									}
									break;
								case 3:
									eTTask = ((ETTask)(previous)).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 6;
										continue;
									}
									goto IL_00b5;
								case 5:
									if (!((Entity)(sceneLoader)).IsDisposed)
									{
										num2 = 1;
										continue;
									}
									goto end_IL_0083;
								case 6:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 1:
									if (((UILoadingComponent)(loading)).IsLoadingCoverVisible())
									{
										num2 = 2;
										continue;
									}
									goto end_IL_0083;
								case 7:
									((ETTask)(eTTask)).GetResult();
									if (((Entity)(scope)).InstanceId == <scopeId>5__2)
									{
										num2 = 5;
										continue;
									}
									goto end_IL_0083;
								case 0:
									{
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_00b5;
									}
									IL_00b5:
									num2 = 7;
									continue;
								}
								try
								{
									num2 = 0;
									while (true)
									{
										switch (num2)
										{
										case 1:
											((StoryResourceScopeComponent)(scope)).CollectPendingScenePrefabs((List<string>)(list));
											<>7__wrap3 = list.GetEnumerator();
											break;
										default:
											if (num != ExprUtility.Xor((-2097817526), (-2097817525)))
											{
												goto IL_0261;
											}
											break;
										}
										break;
										IL_0261:
										num2 = 1;
									}
									try
									{
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											case 4:
												if (!((Entity)(sceneLoader)).IsDisposed)
												{
													num2 = 5;
													break;
												}
												goto end_IL_0272;
											case 10:
												((ETTask)(eTTask)).GetResult();
												goto IL_02de;
											default:
												if (num != (1))
												{
													goto IL_02de;
												}
												num2 = 9;
												break;
											case 2:
												if (((SceneLoaderComponent)(sceneLoader)).TryGetValue((string)(current), out *(GameObject*)((UIntPtr)(&gameObject))))
												{
													num2 = 1;
													break;
												}
												goto IL_03a6;
											case 5:
												if (!((UILoadingComponent)(loading)).IsLoadingCoverVisible())
												{
													goto end_IL_0272;
												}
												num2 = 2;
												break;
											case 7:
												if (<>7__wrap3.MoveNext())
												{
													num2 = 6;
													break;
												}
												goto IL_04ff;
											case 6:
												current = <>7__wrap3.Current;
												if (((Entity)(scope)).InstanceId != <scopeId>5__2)
												{
													goto end_IL_0272;
												}
												num2 = 4;
												break;
											case 9:
												eTTask = (ETTask)<>u__1;
												<>u__1 = null;
												num = (<>1__state = -1);
												goto IL_034e;
											case 1:
												if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
												{
													goto IL_02de;
												}
												goto IL_03a6;
											case 3:
												eTTask = ((ETTask)(((StoryResourceScopeComponent)(scope)).PrewarmScenePrefabAsync((string)(current), (Transform)(parent), (Func<GameObject, Transform, ETTask<GameObject>>)(new Func<GameObject, Transform, ETTask<GameObject>>(InstantiateScenePrefab))))).GetAwaiter();
												if (!((ETTask)(eTTask)).IsCompleted)
												{
													num2 = 8;
													break;
												}
												goto IL_034e;
											case 8:
												{
													num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
													<>u__1 = eTTask;
													((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
													return;
												}
												IL_03a6:
												num2 = 3;
												break;
												IL_034e:
												num2 = 10;
												break;
												IL_02de:
												num2 = 7;
												break;
											}
											continue;
											end_IL_0272:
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
												((IDisposable)<>7__wrap3/*cast due to constrained. prefix*/).Dispose();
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
									goto end_IL_0208;
									IL_04ff:
									switch (0)
									{
									default:
										<>7__wrap3 = default;
										break;
									}
									goto IL_0578;
									end_IL_0208:;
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
												goto IL_0547;
											}
											break;
										case 0:
											((IDisposable)<__paths>5__3/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_0547:
										num2 = 0;
									}
								}
								break;
								IL_0578:
								switch (0)
								{
								default:
									<__paths>5__3 = default;
									break;
								}
								break;
								continue;
								end_IL_0083:
								break;
							}
						}
						catch (Exception ex)
						{
							switch (0)
							{
							default:
								Log.Error((Exception)(ex));
								break;
							}
						}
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

			private ETTask tail = ETTask.CompletedTask;

			internal unsafe void StartPrepared<T>(StoryComponent storyComp, List<T> stories, Func<T, int> getStoryId, List<T> loadingStories)
			{
				if (storyComp == null || ((Entity)(storyComp)).IsDisposed || stories == null || stories.Count == 0 || loadingStories?.Count == stories.Count)
				{
					return;
				}
				HashSet<int> hashSet = default;
				using (VGame.Core.Pool.HashSetPool<int>.Get(out *(HashSet<int>*)((UIntPtr)(&hashSet))))
				{
					if (loadingStories != null)
					{
						foreach (T loadingStory in loadingStories)
						{
							((HashSet<int>)(hashSet)).Add((getStoryId(loadingStory)));
						}
					}
					foreach (T story2 in stories)
					{
						int num = getStoryId(story2);
						if (((HashSet<int>)(hashSet)).Add((num)))
						{
							VGame.Model.Story story = ((StoryComponent)(storyComp)).GetPrepareStory((num), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((StoryResPreloadUtil.ScenePrewarmBatch)(this)).Start((StoryComponent)(storyComp), (StoryResourceScopeComponent)((story != null) ? ((Entity)(story)).GetComponent<StoryResourceScopeComponent>() : null));
						}
					}
				}
			}

			internal void Start(StoryComponent storyComp, StoryResourceScopeComponent scope)
			{
				if (scope == null)
				{
					return;
				}
				int num = 5;
				Transform transform = default;
				object obj4 = default;
				YIUIComponent yIUIComponent = default;
				GlobalComponent globalComponent = default;
				UILoadingComponent uILoadingComponent = default;
				object obj2 = default;
				while (true)
				{
					object obj3;
					object obj;
					switch (num)
					{
					case 3:
						if (!UnityEngine.Application.isPlaying)
						{
							return;
						}
						num = 9;
						break;
					case 0:
						transform = (Transform)obj4;
						if (!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						return;
					case 9:
					{
						YIUIComponent instance2 = YIUIComponent.Instance;
						if (instance2 == null)
						{
							yIUIComponent = instance2;
							num = 4;
						}
						else
						{
							yIUIComponent = instance2;
							num = 10;
						}
						break;
					}
					case 8:
						obj3 = ((GlobalComponent)(globalComponent)).Global;
						goto IL_0175;
					default:
						if (((Entity)(scope)).IsDisposed || storyComp == null)
						{
							return;
						}
						num = 1;
						break;
					case 7:
						obj3 = null;
						goto IL_0175;
					case 4:
						obj = null;
						goto IL_014e;
					case 6:
					{
						GlobalComponent instance = GlobalComponent.Instance;
						if (instance == null)
						{
							globalComponent = instance;
							num = 7;
						}
						else
						{
							globalComponent = instance;
							num = 8;
						}
						break;
					}
					case 1:
						if (((Entity)(storyComp)).IsDisposed)
						{
							return;
						}
						num = 3;
						break;
					case 11:
						uILoadingComponent = (UILoadingComponent)obj2;
						if (!((UILoadingComponent)(uILoadingComponent)).IsLoadingCoverVisible())
						{
							return;
						}
						num = 6;
						break;
					case 10:
						obj = ((Entity)(yIUIComponent)).GetComponent<UILoadingComponent>();
						goto IL_014e;
					case 2:
						{
							Scene scene = ((Entity)(storyComp)).ClientScene();
							TraceRt.ViewEnter((312287292));
							SceneLoaderComponent sceneLoaderComponent = ((Entity)(scene)).GetOrAddComponent<SceneLoaderComponent>();
							TraceRt.ViewExit();
							SceneLoaderComponent sceneLoaderComponent2 = sceneLoaderComponent;
							tail = StoryResPreloadUtil.ScenePrewarmBatch.PrewarmAfterAsync((ETTask)(tail), (StoryResourceScopeComponent)(scope), (SceneLoaderComponent)(sceneLoaderComponent2), (UILoadingComponent)(uILoadingComponent), (Transform)(transform));
							return;
						}
						IL_0175:
						obj4 = obj3;
						num = 0;
						break;
						IL_014e:
						obj2 = obj;
						num = 11;
						break;
					}
				}
			}

			[AsyncStateMachine(typeof(<PrewarmAfterAsync>d__3))]
			private unsafe static ETTask PrewarmAfterAsync(ETTask previous, StoryResourceScopeComponent scope, SceneLoaderComponent sceneLoader, UILoadingComponent loading, Transform parent)
			{
				<PrewarmAfterAsync>d__3 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.previous = previous;
				obj.scope = scope;
				obj.sceneLoader = sceneLoader;
				obj.loading = loading;
				obj.parent = parent;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryResPreloadUtil.ScenePrewarmBatch.<PrewarmAfterAsync>d__3*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}

			internal ETTask JoinAsync()
			{
				ETTask result = tail;
				tail = ETTask.CompletedTask;
				return result;
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CStoryLogicParam, int> <>9__2_0;

			public static Func<PlayStoryData, int> <>9__3_0;

			public static Func<CStoryLogicParam, int> <>9__4_0;

			internal int <PreloadStoriesIntoOwnedLoaderAsync>b__2_0(CStoryLogicParam story)
			{
				return ((CStoryLogicParam)(story)).StoryID;
			}

			internal int <PreloadStoriesIntoOwnedLoaderAsync>b__3_0(PlayStoryData story)
			{
				return story.StoryID;
			}

			internal int <RefreshStoriesIntoOwnedLoaderAsync>b__4_0(CStoryLogicParam story)
			{
				return ((CStoryLogicParam)(story)).StoryID;
			}

			internal void <.cctor>b__16_0(DialogueUtil.PreloadResourceList resources)
			{
				resources.Clear();
				((HashSet<string>)(((DialogueUtil.PreloadResourceList)(resources)).SpritePaths)).Clear();
				((DialogueUtil.PreloadResourceList)(resources)).ScenePrefabPaths.Clear();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GatherAndLoadOwnedAsync>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoryComponent storyComp;

			public int storyID;

			public StoryInfo info;

			public LogicStartArgs args;

			public List<Func<ETTask>> customTasks;

			public ALoader loader;

			public ScenePrewarmBatch scenePrewarm;

			public List<int> preloadCharacterIds;

			private DialogueUtil.PreloadResourceList <lstResA>5__2;

			private VGame.Core.Pool.PooledObject<DialogueUtil.PreloadResourceList> <>7__wrap2;

			private StoryResourceScopeComponent <scope>5__4;

			private long <scopeId>5__5;

			private object <>u__1;

			private VGame.Core.Pool.PooledObject<List<string>> <>7__wrap5;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					ETTask eTTask = default;
					List<string> list = default;
					List<string> list2 = default;
					switch (num)
					{
					default:
						switch (0)
						{
						}
						<>7__wrap2 = ((VGame.Core.Pool.ObjectPool<DialogueUtil.PreloadResourceList>)(preloadResourceListPool)).Get(out <lstResA>5__2);
						goto case 0;
					case 0:
						try
						{
							int num2 = ((num != 0) ? 18 : 8);
							ref <GatherAndLoadOwnedAsync>d__6 reference3 = default;
							VGame.Model.Story story = default;
							ref <GatherAndLoadOwnedAsync>d__6 reference6 = default;
							long num4 = default;
							StoryResourceScopeComponent storyResourceScopeComponent = default;
							ref <GatherAndLoadOwnedAsync>d__6 reference = default;
							object obj = default;
							StoryResourceScopeComponent storyResourceScopeComponent3 = default;
							ref <GatherAndLoadOwnedAsync>d__6 reference5 = default;
							VGame.Model.Story story2 = default;
							ScenePrewarmBatch scenePrewarmBatch2 = default;
							while (true)
							{
								ref <GatherAndLoadOwnedAsync>d__6 reference2;
								object obj2;
								VGame.Model.Story story3;
								ref <GatherAndLoadOwnedAsync>d__6 reference4;
								long num3;
								switch (num2)
								{
								case 12:
									((ETTask)(eTTask)).GetResult();
									if (((DialogueUtil.PreloadResourceList)(<lstResA>5__2)).ScenePrefabPaths.Count > 0)
									{
										num2 = 14;
										continue;
									}
									goto case 10;
								case 4:
									reference2 = ref reference3;
									obj2 = ((Entity)(story)).GetComponent<StoryResourceScopeComponent>();
									goto IL_03fb;
								case 3:
								{
									reference6.<scopeId>5__5 = num4;
									StoryResourceScopeComponent storyResourceScopeComponent2 = <scope>5__4;
									if (storyResourceScopeComponent2 == null)
									{
										storyResourceScopeComponent = storyResourceScopeComponent2;
										num2 = 19;
									}
									else
									{
										storyResourceScopeComponent = storyResourceScopeComponent2;
										num2 = 9;
									}
									continue;
								}
								case 0:
									story3 = ((StoryComponent)(storyComp)).GetStory((storyID));
									goto IL_03d1;
								case 17:
									eTTask = ((ETTask)(StoryResPreloadUtil.LoadIntoAsync((ALoader)(loader), (List<string>)(<lstResA>5__2), (string)(ZString.Format((string)("story={0} logic={1} phase=Dependencies"), (storyID), (args.LogicID))), (List<int>)(null)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 2;
										continue;
									}
									goto IL_0140;
								case 10:
									num2 = 11;
									continue;
								case 7:
								{
									reference.<scope>5__4 = (StoryResourceScopeComponent)obj;
									StoryResourceScopeComponent storyResourceScopeComponent4 = <scope>5__4;
									if (storyResourceScopeComponent4 == null)
									{
										storyResourceScopeComponent3 = storyResourceScopeComponent4;
										reference5 = ref this;
										num2 = 1;
									}
									else
									{
										storyResourceScopeComponent3 = storyResourceScopeComponent4;
										reference5 = ref this;
										num2 = 16;
									}
									continue;
								}
								case 19:
									num2 = 17;
									continue;
								default:
									StoryResourcesCollector.GatherStoryDependencies((StoryComponent)(storyComp), (storyID), (StoryInfo)(info), (args), (List<string>)(<lstResA>5__2), (List<Func<ETTask>>)(customTasks));
									story3 = ((StoryComponent)(storyComp)).GetPrepareStory((storyID), (((byte)(0))) != 0);
									if (story3 == null)
									{
										story2 = story3;
										num2 = 0;
										continue;
									}
									goto IL_03d1;
								case 15:
									((StoryResPreloadUtil.ScenePrewarmBatch)(scenePrewarmBatch2)).Start((StoryComponent)(storyComp), (StoryResourceScopeComponent)(<scope>5__4));
									goto case 10;
								case 16:
									reference4 = ref reference5;
									num3 = ((Entity)(storyResourceScopeComponent3)).InstanceId;
									goto IL_042b;
								case 5:
								{
									ScenePrewarmBatch scenePrewarmBatch = scenePrewarm;
									if (scenePrewarmBatch == null)
									{
										scenePrewarmBatch2 = scenePrewarmBatch;
										num2 = 10;
									}
									else
									{
										scenePrewarmBatch2 = scenePrewarmBatch;
										num2 = 15;
									}
									continue;
								}
								case 1:
									reference4 = ref reference5;
									num3 = 0;
									goto IL_042b;
								case 2:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 20:
									story = story2;
									if (story == null)
									{
										reference3 = ref this;
										num2 = 13;
									}
									else
									{
										reference3 = ref this;
										num2 = 4;
									}
									continue;
								case 13:
									reference2 = ref reference3;
									obj2 = null;
									goto IL_03fb;
								case 9:
									((StoryResourceScopeComponent)(storyResourceScopeComponent)).RegisterScenePrefabs((IReadOnlyList<string>)(((DialogueUtil.PreloadResourceList)(<lstResA>5__2)).ScenePrefabPaths));
									goto case 19;
								case 14:
									if (<scopeId>5__5 != 0L)
									{
										num2 = 6;
										continue;
									}
									goto case 10;
								case 8:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0140;
								case 6:
									if (((Entity)(<scope>5__4)).InstanceId == <scopeId>5__5)
									{
										num2 = 5;
										continue;
									}
									goto case 10;
								case 11:
									{
										<scope>5__4 = null;
										break;
									}
									IL_03fb:
									obj = obj2;
									reference = ref reference2;
									num2 = 7;
									continue;
									IL_0140:
									num2 = 12;
									continue;
									IL_03d1:
									story2 = story3;
									num2 = 20;
									continue;
									IL_042b:
									num4 = num3;
									reference6 = ref reference4;
									num2 = 3;
									continue;
								}
								break;
							}
						}
						finally
						{
							int num2 = 1;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										goto IL_0497;
									}
									break;
								case 0:
									((IDisposable)<>7__wrap2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
								break;
								IL_0497:
								num2 = 0;
							}
						}
						switch (0)
						{
						}
						<lstResA>5__2 = null;
						<>7__wrap2 = default;
						<>7__wrap5 = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list)));
						goto case 1;
					case 1:
						try
						{
							int num2 = 2;
							while (true)
							{
								switch (num2)
								{
								default:
									num2 = ((num != (1)) ? 4 : 0);
									continue;
								case 0:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_061b;
								case 4:
									StoryResourcesCollector.GatherCutsceneManifestConfigs((StoryInfo)(info), (List<string>)(list));
									eTTask = ((ETTask)(StoryResPreloadUtil.LoadIntoAsync((ALoader)(loader), (List<string>)(list), (string)(ZString.Format((string)("story={0} logic={1} phase=Manifest"), (storyID), (args.LogicID))), (List<int>)(null)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 1;
										continue;
									}
									goto IL_061b;
								case 1:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 3:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_061b:
									num2 = 3;
									continue;
								}
								break;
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
									((IDisposable)<>7__wrap5/*cast due to constrained. prefix*/).Dispose();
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
						switch (0)
						{
						}
						<>7__wrap5 = default;
						<>7__wrap5 = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list2)));
						break;
					case 2:
						break;
					}
					try
					{
						int num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 1:
								num = (<>1__state = 2);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_07fd;
							default:
								num2 = ((num == 2) ? 0 : 4);
								continue;
							case 4:
								StoryResourcesCollector.GatherCutsceneDependencies((storyID), (StoryInfo)(info), (args), (List<string>)(list2), (List<Func<ETTask>>)(customTasks));
								eTTask = ((ETTask)(StoryResPreloadUtil.LoadIntoAsync((ALoader)(loader), (List<string>)(list2), (string)(ZString.Format((string)("story={0} logic={1} phase=Cutscene"), (storyID), (args.LogicID))), (List<int>)(preloadCharacterIds)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_07fd;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_07fd:
								num2 = 3;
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
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									goto IL_085c;
								}
								break;
							case 1:
								((IDisposable)<>7__wrap5/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_085c:
							num2 = 1;
						}
					}
					switch (0)
					{
					default:
						<>7__wrap5 = default;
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
		private struct <LoadIntoAsync>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ALoader loader;

			public List<string> lstRes;

			public string context;

			public List<int> preloadCharacterIds;

			private string <details>5__2;

			private Stopwatch <watch>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					if (num == 0)
					{
						goto IL_0254;
					}
					int num2 = 5;
					object obj10 = default;
					object obj12 = default;
					object obj14 = default;
					List<string> list = default;
					object obj17 = default;
					object obj16 = default;
					object obj15 = default;
					object obj5 = default;
					object obj7 = default;
					ALoader aLoader = default;
					object obj = default;
					object obj2 = default;
					object obj3 = default;
					int num3 = default;
					while (true)
					{
						object obj9;
						object obj11;
						object obj13;
						int num4;
						object obj4;
						object obj6;
						object obj8;
						switch (num2)
						{
						default:
							if (loader != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_0065;
						case 1:
							obj9 = obj10;
							obj11 = obj12;
							obj13 = obj14;
							num4 = list.Count;
							goto IL_023f;
						case 2:
							if (lstRes.Count == 0)
							{
								goto IL_0065;
							}
							num2 = 3;
							continue;
						case 3:
						{
							long num5 = Interlocked.Increment(ref loadRequestId);
							<details>5__2 = ZString.Format((string)("request={0} {1} loader={2} lease={3} count={4}"), (num5), (string)(context), (string)(loader.Name), (loader.LeaseId), (lstRes.Count));
							<watch>5__3 = Stopwatch.StartNew();
							Log.Info((string)(ZString.Format((string)("[Story][Preload][Start] {0}"), (string)(<details>5__2))));
							break;
						}
						case 8:
						{
							object obj18 = obj17;
							object obj19 = obj16;
							object obj20 = obj15;
							List<string> list2 = lstRes;
							if (list2 == null)
							{
								list = list2;
								obj14 = obj20;
								obj12 = obj19;
								obj10 = obj18;
								num2 = 10;
							}
							else
							{
								list = list2;
								obj14 = obj20;
								obj12 = obj19;
								obj10 = obj18;
								num2 = 1;
							}
							continue;
						}
						case 7:
							obj4 = obj5;
							obj6 = obj7;
							obj8 = null;
							goto IL_0205;
						case 4:
							if (lstRes != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_0065;
						case 9:
						{
							string text = context;
							ALoader aLoader2 = loader;
							if (aLoader2 == null)
							{
								aLoader = aLoader2;
								obj7 = text;
								obj5 = "[Story][Preload][Skip] {0} loader={1} count={2}";
								num2 = 7;
							}
							else
							{
								aLoader = aLoader2;
								obj7 = text;
								obj5 = "[Story][Preload][Skip] {0} loader={1} count={2}";
								num2 = 0;
							}
							continue;
						}
						case 10:
							obj9 = obj10;
							obj11 = obj12;
							obj13 = obj14;
							num4 = 0;
							goto IL_023f;
						case 0:
							obj4 = obj5;
							obj6 = obj7;
							obj8 = aLoader.Name;
							goto IL_0205;
						case 6:
							{
								Log.Info((string)(ZString.Format((string)(obj), (string)(obj2), (string)(obj3), (num3))));
								goto end_IL_0030;
							}
							IL_0065:
							num2 = 9;
							continue;
							IL_0205:
							obj15 = obj8;
							obj16 = obj6;
							obj17 = obj4;
							num2 = 8;
							continue;
							IL_023f:
							num3 = num4;
							obj3 = obj13;
							obj2 = obj11;
							obj = obj9;
							num2 = 6;
							continue;
						}
						goto IL_0254;
						continue;
						end_IL_0030:
						break;
					}
					goto end_IL_0024;
					IL_0254:
					try
					{
						if (num != 0)
						{
							num2 = 3;
							DialogueUtil.PreloadResourceList preloadResourceList = default;
							object obj23 = default;
							while (true)
							{
								object obj22;
								switch (num2)
								{
								case 1:
									obj22 = ((DialogueUtil.PreloadResourceList)(preloadResourceList)).SpritePaths;
									goto IL_02c1;
								case 2:
									obj22 = null;
									goto IL_02c1;
								default:
								{
									DialogueUtil.PreloadResourceList obj21 = lstRes as DialogueUtil.PreloadResourceList;
									if (obj21 == null)
									{
										preloadResourceList = obj21;
										num2 = 2;
									}
									else
									{
										preloadResourceList = obj21;
										num2 = 1;
									}
									continue;
								}
								case 0:
									break;
									IL_02c1:
									obj23 = obj22;
									num2 = 0;
									continue;
								}
								break;
							}
							HashSet<string> hashSet = (HashSet<string>)obj23;
							List<string>.Enumerator enumerator = lstRes.GetEnumerator();
							try
							{
								string current = default;
								while (true)
								{
									IL_0366:
									num2 = 1;
									while (true)
									{
										switch (num2)
										{
										case 2:
											if (((HashSet<string>)(hashSet)).Contains((string)(current)))
											{
												num2 = 0;
												continue;
											}
											goto IL_0374;
										case 0:
											((ALoader)(loader)).AddLoadTask<Sprite>((string)(current));
											break;
										default:
											current = enumerator.Current;
											if (hashSet != null)
											{
												num2 = 2;
												continue;
											}
											goto IL_0374;
										case 3:
											((ALoader)(loader)).AddLoadTask((string)(current));
											break;
										case 1:
											{
												if (enumerator.MoveNext())
												{
													num2 = 4;
													continue;
												}
												goto end_IL_02e7;
											}
											IL_0374:
											num2 = 3;
											continue;
										}
										goto IL_0366;
										continue;
										end_IL_02e7:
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
							num2 = 0;
							string text2 = default;
							while (true)
							{
								switch (num2)
								{
								default:
									if (preloadCharacterIds != null)
									{
										goto IL_03fc;
									}
									break;
								case 1:
								{
									List<int>.Enumerator enumerator2 = preloadCharacterIds.GetEnumerator();
									try
									{
										while (true)
										{
											IL_046b:
											num2 = 1;
											while (true)
											{
												switch (num2)
												{
												case 1:
													if (enumerator2.MoveNext())
													{
														num2 = 0;
														continue;
													}
													goto end_IL_0424;
												default:
													text2 = DialogueUtil.GetCharacterPrefabPath((enumerator2.Current));
													if (!string.IsNullOrEmpty(text2))
													{
														num2 = 2;
														continue;
													}
													break;
												case 2:
													((ALoader)(loader)).AddLoadTask<GameObject>((string)(text2));
													break;
												}
												goto IL_046b;
												continue;
												end_IL_0424:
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
												if (num < ExprUtility.Multiply((-1691519837), (0)))
												{
													goto IL_04b9;
												}
												break;
											case 1:
												((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
												break;
											}
											break;
											IL_04b9:
											num2 = 1;
										}
									}
									break;
								}
								}
								break;
								IL_03fc:
								num2 = 1;
							}
							num2 = 3;
						}
						else
						{
							num2 = 0;
						}
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_056d;
							default:
								eTTask = ((ETTask)(((ALoader)(loader)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_056d;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									Log.Info((string)(ZString.Format((string)("[Story][Preload][BatchCompleted] {0} elapsedMs={1}"), (string)(<details>5__2), (((Stopwatch)(<watch>5__3)).ElapsedMilliseconds))));
									break;
								}
								IL_056d:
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
						default:
						{
							Exception ex2 = ex;
							Log.Error((string)(ZString.Format((string)("[Story][Preload][Failed] {0} elapsedMs={1} currentLease={2} paths={3} error={4}"), (string)(<details>5__2), (((Stopwatch)(<watch>5__3)).ElapsedMilliseconds), (loader.LeaseId), (string)(ZString.Join((string)(","), (List<string>)(lstRes))), (Exception)(ex2))));
							throw;
						}
						}
					}
					end_IL_0024:;
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					<details>5__2 = null;
					<watch>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<details>5__2 = null;
				<watch>5__3 = null;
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
		private struct <LoadOwnedStoriesAsync>d__5<T> : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoryComponent storyComp;

			public List<T> stories;

			public Func<T, int> getStoryId;

			public bool refresh;

			public LogicStartArgs args;

			public ScenePrewarmBatch scenePrewarm;

			public List<int> preloadCharacterIds;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__loadTasks>5__2;

			private VGame.Core.Pool.PooledObject<List<Func<ETTask>>> <__customTasks>5__3;

			private List<Func<ETTask>> <customTasks>5__4;

			private object <>7__wrap4;

			private int <>7__wrap5;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				try
				{
					if ((uint)num <= (uint)(1))
					{
						goto IL_004a;
					}
					List<ETTask> list = default;
					if (storyComp != null && stories != null && stories.Count != 0)
					{
						<__loadTasks>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out *(List<ETTask>*)((UIntPtr)(&list)));
						goto IL_004a;
					}
					goto end_IL_0007;
					IL_004a:
					try
					{
						if ((uint)num > (uint)(1))
						{
							<__customTasks>5__3 = VGame.Core.Pool.ListPool<Func<ETTask>>.Get(out <customTasks>5__4);
						}
						try
						{
							ETTask awaiter;
							if (num != 0)
							{
								if (num == ExprUtility.Xor((-2097817526), (-2097817525)))
								{
									awaiter = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_02d7;
								}
								<>7__wrap4 = null;
								<>7__wrap5 = 0;
								try
								{
									List<T>.Enumerator enumerator = stories.GetEnumerator();
									try
									{
										while (enumerator.MoveNext())
										{
											T current = enumerator.Current;
											int num2 = getStoryId(current);
											StoryInfo storyInfo = (refresh ? StoryResourcesCollector.GetStoryInfo((StoryComponent)(storyComp), (num2)) : StoryResourcesCollector.ResolveStoryInfo((StoryComponent)(storyComp), (num2)));
											if (!refresh || storyInfo != null)
											{
												ALoader aLoader = StoryResourcesCollector.GetStoryLoader((StoryComponent)(storyComp), (num2));
												if (aLoader != null)
												{
													list.Add(StoryResPreloadUtil.GatherAndLoadOwnedAsync((StoryComponent)(storyComp), (num2), (StoryInfo)(storyInfo), (args), (ALoader)(aLoader), (List<Func<ETTask>>)(<customTasks>5__4), (StoryResPreloadUtil.ScenePrewarmBatch)(scenePrewarm), (List<int>)(preloadCharacterIds)));
												}
												preloadCharacterIds = null;
											}
										}
									}
									finally
									{
										if (num < ExprUtility.Multiply((-1691519837), (0)))
										{
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
										}
									}
								}
								catch (object obj)
								{
									<>7__wrap4 = obj;
								}
								if (list.Count <= 0)
								{
									goto IL_0234;
								}
								awaiter = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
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
							goto IL_0234;
							IL_0234:
							object obj2 = <>7__wrap4;
							if (obj2 != null)
							{
								ExceptionDispatchInfo.Capture((obj2 as Exception) ?? throw obj2).Throw();
							}
							<>7__wrap4 = null;
							awaiter = ((ETTask)(StoryResPreloadUtil.RunCustomTasksAsync((List<Func<ETTask>>)(<customTasks>5__4)))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num = (<>1__state = 1);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_02d7;
							IL_02d7:
							((ETTask)(awaiter)).GetResult();
						}
						finally
						{
							if (num < ExprUtility.Multiply((-1691519837), (0)))
							{
								((IDisposable)<__customTasks>5__3/*cast due to constrained. prefix*/).Dispose();
							}
						}
					}
					finally
					{
						if (num < ExprUtility.Multiply((-1691519837), (0)))
						{
							((IDisposable)<__loadTasks>5__2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					end_IL_0007:;
				}
				catch (Exception ex)
				{
					<>1__state = -2;
					<__loadTasks>5__2 = default;
					<__customTasks>5__3 = default;
					<customTasks>5__4 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
				}
				<>1__state = -2;
				<__loadTasks>5__2 = default;
				<__customTasks>5__3 = default;
				<customTasks>5__4 = null;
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
		private struct <PreloadStoryGraphsAsync>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoryComponent storyComp;

			public IEnumerable<int> storyIds;

			public ALoader loader;

			private VGame.Core.Pool.PooledObject<List<string>> <__lstRes>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					if (num == 0)
					{
						goto IL_00a7;
					}
					int num2 = 1;
					List<string> list = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							<__lstRes>5__2 = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list)));
							break;
						case 2:
							if (loader == null)
							{
								goto end_IL_002d;
							}
							num2 = 3;
							continue;
						case 0:
							if (storyIds != null)
							{
								num2 = 2;
								continue;
							}
							goto end_IL_002d;
						default:
							if (storyComp == null)
							{
								goto end_IL_002d;
							}
							num2 = 0;
							continue;
						}
						goto IL_00a7;
						continue;
						end_IL_002d:
						break;
					}
					goto end_IL_0024;
					IL_00a7:
					try
					{
						if (num != 0)
						{
							switch (0)
							{
							}
							IEnumerator<int> enumerator = storyIds.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0120:
									num2 = 0;
									while (true)
									{
										switch (num2)
										{
										case 0:
											if (!enumerator.MoveNext())
											{
												goto end_IL_00e3;
											}
											num2 = 1;
											continue;
										}
										int current = enumerator.Current;
										list.Add(((StoryComponent)(storyComp)).GetStoryGraphPath((current)));
										goto IL_0120;
										continue;
										end_IL_00e3:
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
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										enumerator?.Dispose();
									}
									break;
								}
							}
							num2 = 2;
						}
						else
						{
							num2 = 0;
						}
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								eTTask = ((ETTask)(StoryResPreloadUtil.LoadIntoAsync((ALoader)(loader), (List<string>)(list), (string)(ZString.Format((string)("phase=Graphs paths={0}"), (string)(ZString.Join((string)(","), (List<string>)(list))))), (List<int>)(null)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_0198;
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0198;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0198:
								num2 = 3;
								continue;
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
							case 1:
								((IDisposable)<__lstRes>5__2/*cast due to constrained. prefix*/).Dispose();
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
					end_IL_0024:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<__lstRes>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__lstRes>5__2 = default;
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
		private struct <RunCustomTasksAsync>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public List<Func<ETTask>> customTasks;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__running>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					if (num == 0)
					{
						goto IL_0095;
					}
					int num2 = 1;
					List<ETTask> list = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (customTasks == null)
							{
								goto end_IL_002d;
							}
							num2 = 2;
							continue;
						case 0:
							<__running>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out *(List<ETTask>*)((UIntPtr)(&list)));
							break;
						case 2:
							if (customTasks.Count == 0)
							{
								goto end_IL_002d;
							}
							num2 = 0;
							continue;
						}
						goto IL_0095;
						continue;
						end_IL_002d:
						break;
					}
					goto end_IL_0024;
					IL_0095:
					try
					{
						if (num != 0)
						{
							switch (0)
							{
							}
							List<Func<ETTask>>.Enumerator enumerator = customTasks.GetEnumerator();
							try
							{
								while (true)
								{
									IL_00ed:
									num2 = 1;
									while (true)
									{
										switch (num2)
										{
										case 1:
											if (!enumerator.MoveNext())
											{
												goto end_IL_00d1;
											}
											num2 = 0;
											continue;
										}
										Func<ETTask> current = enumerator.Current;
										list.Add(current());
										goto IL_00ed;
										continue;
										end_IL_00d1:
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
							num2 = 0;
						}
						else
						{
							num2 = 3;
						}
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_01fb;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01fb;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_01fb:
								num2 = 2;
								continue;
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
									goto IL_0274;
								}
								break;
							case 0:
								((IDisposable)<__running>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_0274:
							num2 = 0;
						}
					}
					end_IL_0024:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<__running>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__running>5__2 = default;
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

		private static long loadRequestId;

		private static readonly VGame.Core.Pool.ObjectPool<DialogueUtil.PreloadResourceList> preloadResourceListPool = new VGame.Core.Pool.ObjectPool<DialogueUtil.PreloadResourceList>(null, (DialogueUtil.PreloadResourceList resources) =>
		{
			resources.Clear();
			((HashSet<string>)(((DialogueUtil.PreloadResourceList)(resources)).SpritePaths)).Clear();
			((DialogueUtil.PreloadResourceList)(resources)).ScenePrefabPaths.Clear();
		});

		public static ETTask PreloadStoriesIntoOwnedLoaderAsync(StoryComponent storyComp, List<CStoryLogicParam> stories, LogicStartArgs args)
		{
			int num = 0;
			StoryComponent storyComponent = default;
			List<CStoryLogicParam> list = default;
			LogicStartArgs logicStartArgs = default;
			Func<CStoryLogicParam, int> func = default;
			while (true)
			{
				StoryComponent storyComponent2;
				List<CStoryLogicParam> list2;
				LogicStartArgs logicStartArgs2;
				Func<CStoryLogicParam, int> func2;
				switch (num)
				{
				case 1:
					storyComponent2 = storyComponent;
					list2 = list;
					logicStartArgs2 = logicStartArgs;
					func2 = (<>c.<>9__2_0 = (CStoryLogicParam story) => ((CStoryLogicParam)(story)).StoryID);
					goto IL_005a;
				default:
					storyComponent2 = storyComp;
					list2 = stories;
					logicStartArgs2 = args;
					func2 = <>c.<>9__2_0;
					if (func2 == null)
					{
						func = func2;
						logicStartArgs = logicStartArgs2;
						list = list2;
						storyComponent = storyComponent2;
						num = 1;
						break;
					}
					goto IL_005a;
				case 2:
					{
						return StoryResPreloadUtil.LoadOwnedStoriesAsync((StoryComponent)(storyComponent), (List<CStoryLogicParam>)(list), (logicStartArgs), (Func<CStoryLogicParam, int>)(func), (StoryResPreloadUtil.ScenePrewarmBatch)(null), (((byte)(0))) != 0, (List<int>)(null));
					}
					IL_005a:
					func = func2;
					logicStartArgs = logicStartArgs2;
					list = list2;
					storyComponent = storyComponent2;
					num = 2;
					break;
				}
			}
		}

		public static ETTask PreloadStoriesIntoOwnedLoaderAsync(StoryComponent storyComp, List<PlayStoryData> stories, LogicStartArgs args)
		{
			int num = 2;
			Func<PlayStoryData, int> func = default;
			LogicStartArgs logicStartArgs = default;
			List<PlayStoryData> list = default;
			StoryComponent storyComponent = default;
			while (true)
			{
				StoryComponent storyComponent2;
				List<PlayStoryData> list2;
				LogicStartArgs logicStartArgs2;
				Func<PlayStoryData, int> func2;
				switch (num)
				{
				default:
					storyComponent2 = storyComp;
					list2 = stories;
					logicStartArgs2 = args;
					func2 = <>c.<>9__3_0;
					if (func2 == null)
					{
						func = func2;
						logicStartArgs = logicStartArgs2;
						list = list2;
						storyComponent = storyComponent2;
						num = 0;
						break;
					}
					goto IL_005a;
				case 0:
					storyComponent2 = storyComponent;
					list2 = list;
					logicStartArgs2 = logicStartArgs;
					func2 = (<>c.<>9__3_0 = (PlayStoryData story) => story.StoryID);
					goto IL_005a;
				case 1:
					{
						return StoryResPreloadUtil.LoadOwnedStoriesAsync((StoryComponent)(storyComponent), (List<PlayStoryData>)(list), (logicStartArgs), (Func<PlayStoryData, int>)(func), (StoryResPreloadUtil.ScenePrewarmBatch)(null), (((byte)(0))) != 0, (List<int>)(null));
					}
					IL_005a:
					func = func2;
					logicStartArgs = logicStartArgs2;
					list = list2;
					storyComponent = storyComponent2;
					num = 1;
					break;
				}
			}
		}

		public static ETTask RefreshStoriesIntoOwnedLoaderAsync(StoryComponent storyComp, List<CStoryLogicParam> stories, LogicStartArgs args)
		{
			int num = 2;
			Func<CStoryLogicParam, int> func = default;
			LogicStartArgs logicStartArgs = default;
			List<CStoryLogicParam> list = default;
			StoryComponent storyComponent = default;
			while (true)
			{
				StoryComponent storyComponent2;
				List<CStoryLogicParam> list2;
				LogicStartArgs logicStartArgs2;
				Func<CStoryLogicParam, int> func2;
				switch (num)
				{
				default:
					storyComponent2 = storyComp;
					list2 = stories;
					logicStartArgs2 = args;
					func2 = <>c.<>9__4_0;
					if (func2 == null)
					{
						func = func2;
						logicStartArgs = logicStartArgs2;
						list = list2;
						storyComponent = storyComponent2;
						num = 1;
						break;
					}
					goto IL_005a;
				case 1:
					storyComponent2 = storyComponent;
					list2 = list;
					logicStartArgs2 = logicStartArgs;
					func2 = (<>c.<>9__4_0 = (CStoryLogicParam story) => ((CStoryLogicParam)(story)).StoryID);
					goto IL_005a;
				case 0:
					{
						return StoryResPreloadUtil.LoadOwnedStoriesAsync((StoryComponent)(storyComponent), (List<CStoryLogicParam>)(list), (logicStartArgs), (Func<CStoryLogicParam, int>)(func), (StoryResPreloadUtil.ScenePrewarmBatch)(null), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (List<int>)(null));
					}
					IL_005a:
					func = func2;
					logicStartArgs = logicStartArgs2;
					list = list2;
					storyComponent = storyComponent2;
					num = 0;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<LoadOwnedStoriesAsync>d__5<>))]
		internal unsafe static ETTask LoadOwnedStoriesAsync<T>(StoryComponent storyComp, List<T> stories, LogicStartArgs args, Func<T, int> getStoryId, ScenePrewarmBatch scenePrewarm, bool refresh = false, List<int> preloadCharacterIds = null)
		{
			<LoadOwnedStoriesAsync>d__5<T> stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.storyComp = storyComp;
			stateMachine.stories = stories;
			stateMachine.args = args;
			stateMachine.getStoryId = getStoryId;
			stateMachine.scenePrewarm = scenePrewarm;
			stateMachine.refresh = refresh;
			stateMachine.preloadCharacterIds = preloadCharacterIds;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&stateMachine.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GatherAndLoadOwnedAsync>d__6))]
		private unsafe static ETTask GatherAndLoadOwnedAsync(StoryComponent storyComp, int storyID, StoryInfo info, LogicStartArgs args, ALoader loader, List<Func<ETTask>> customTasks, ScenePrewarmBatch scenePrewarm, List<int> preloadCharacterIds)
		{
			<GatherAndLoadOwnedAsync>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.storyComp = storyComp;
			obj.storyID = storyID;
			obj.info = info;
			obj.args = args;
			obj.loader = loader;
			obj.customTasks = customTasks;
			obj.scenePrewarm = scenePrewarm;
			obj.preloadCharacterIds = preloadCharacterIds;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryResPreloadUtil.<GatherAndLoadOwnedAsync>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static ETTask<GameObject> InstantiateScenePrefab(GameObject prefab, Transform parent)
		{
			return ResManager.InstantiatePrefabAsync((GameObject)(prefab), (Transform)(parent), (((byte)(0))) != 0);
		}

		[AsyncStateMachine(typeof(<PreloadStoryGraphsAsync>d__9))]
		public unsafe static ETTask PreloadStoryGraphsAsync(StoryComponent storyComp, IEnumerable<int> storyIds, ALoader loader)
		{
			<PreloadStoryGraphsAsync>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.storyComp = storyComp;
			obj.storyIds = storyIds;
			obj.loader = loader;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryResPreloadUtil.<PreloadStoryGraphsAsync>d__9*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadIntoAsync>d__10))]
		private unsafe static ETTask LoadIntoAsync(ALoader loader, List<string> lstRes, string context, List<int> preloadCharacterIds = null)
		{
			<LoadIntoAsync>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.loader = loader;
			obj.lstRes = lstRes;
			obj.context = context;
			obj.preloadCharacterIds = preloadCharacterIds;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryResPreloadUtil.<LoadIntoAsync>d__10*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RunCustomTasksAsync>d__11))]
		private unsafe static ETTask RunCustomTasksAsync(List<Func<ETTask>> customTasks)
		{
			<RunCustomTasksAsync>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.customTasks = customTasks;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryResPreloadUtil.<RunCustomTasksAsync>d__11*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static bool GetIfNeedDisposeStory(StoryComponent storyComp)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					int num2 = ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).StandbyStoryID;
					num = (((StoryComponent)(storyComp)).IsLogicRunning((num2)) ? 3 : 4);
					break;
				}
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = (StoryResPreloadUtil.IsReviewAdditionStoryRunning((StoryComponent)(storyComp)) ? 2 : 0);
					break;
				case 0:
					return (byte)(1) != 0;
				}
			}
		}

		private static bool IsReviewAdditionStoryRunning(StoryComponent storyComp)
		{
			object obj = storyComp?.StoryList;
			int num = 8;
			VGame.Model.Story story = default;
			List<VGame.Model.Story> list = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 6:
					story = list[num2];
					if (story != null)
					{
						num = 9;
						break;
					}
					goto IL_003b;
				case 5:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00e8;
				case 7:
					if (((StoryReviewSession)(((Story)(story)).ReviewSession)).IsAdditionStory)
					{
						num = 3;
						break;
					}
					goto IL_003b;
				case 9:
					if (((Story)(story)).ReviewSession != null)
					{
						num = 7;
						break;
					}
					goto IL_003b;
				default:
					list = (List<VGame.Model.Story>)obj;
					num = ((list != null) ? 4 : 2);
					break;
				case 3:
					return (byte)(1) != 0;
				case 4:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00e8;
				case 1:
					num = ((num2 >= list.Count) ? 0 : 6);
					break;
				case 0:
					{
						return (byte)(0) != 0;
					}
					IL_003b:
					num = 5;
					break;
					IL_00e8:
					num = 1;
					break;
				}
			}
		}

		public static bool IsPhoneStory(this StoryComponent storyComp, int storyId)
		{
			try
			{
				int num = 0;
				StoryInfo storyInfo3 = default;
				StoryInfo storyInfo2 = default;
				int result = default;
				while (true)
				{
					StoryInfo storyInfo;
					int num2;
					switch (num)
					{
					case 4:
					{
						StoryInfo storyInfo4 = storyInfo3;
						if (storyInfo4 == null)
						{
							storyInfo2 = storyInfo4;
							num = 5;
						}
						else
						{
							storyInfo2 = storyInfo4;
							num = 1;
						}
						break;
					}
					default:
						storyInfo = StoryResourcesCollector.GetStoryInfo((StoryComponent)(storyComp), (storyId));
						if (storyInfo == null)
						{
							storyInfo3 = storyInfo;
							num = 3;
							break;
						}
						goto IL_0096;
					case 5:
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_00bc;
					case 1:
						num2 = ((storyInfo2.storytype == (EStorytype)(1)) ? 1 : 0);
						goto IL_00bc;
					case 3:
						storyInfo = StoryResourcesCollector.ResolveStoryInfo((StoryComponent)(storyComp), (storyId));
						goto IL_0096;
					case 2:
						{
							return (byte)result != 0;
						}
						IL_00bc:
						result = num2;
						num = 2;
						break;
						IL_0096:
						storyInfo3 = storyInfo;
						num = 4;
						break;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					Log.LogError((string)("[Story] 查询手机剧情类型失败 StoryID:{0}，{1}"), (storyId), (Exception)(ex2));
					return (byte)(0) != 0;
				}
				}
			}
		}

		public static void GatherCutsceneManifestConfigs(StoryInfo info, List<string> configs)
		{
			StoryResourcesCollector.GatherCutsceneManifestConfigs((StoryInfo)(info), (List<string>)(configs));
		}
	}
}
