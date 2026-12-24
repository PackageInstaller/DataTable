namespace VGame.FunctionView.Biz.Story
{
	public static class StoryCharacterPreloadUtil
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PreloadAsync>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ALoader loader;

			public IReadOnlyCollection<int> characterIds;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 0 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e6;
						case 1:
							if (characterIds != null)
							{
								num2 = 3;
								continue;
							}
							break;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							if (characterIds.Count != 0)
							{
								num2 = 5;
								continue;
							}
							break;
						default:
							if (loader != null)
							{
								num2 = 1;
								continue;
							}
							break;
						case 5:
							eTTask = ((ETTask)(StoryCharacterPreloadUtil.PrewarmPoolsAsync((ALoader)(loader), (IReadOnlyCollection<int>)(characterIds), (PoolEvictPolicy)(1)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00e6;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								IEnumerator<int> enumerator = characterIds.GetEnumerator();
								try
								{
									while (true)
									{
										IL_01eb:
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											case 0:
												if (!enumerator.MoveNext())
												{
													goto end_IL_0188;
												}
												num2 = 1;
												continue;
											}
											DialogueUtil.GetObjectFromPool((enumerator.Current), (((byte)(0))) != 0, (ExprUtility.Xor((-2097817526), (-2097817525))), (((byte)(1))) != 0);
											goto IL_01eb;
											continue;
											end_IL_0188:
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
								switch (0)
								{
								default:
									Log.LogInfo((string)("[Story] 角色预热完成，数量：{0}"), (characterIds.Count));
									break;
								}
								break;
							}
							IL_00e6:
							num2 = 6;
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
		private struct <PreloadForLogicAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ALoader loader;

			public Scene scene;

			public int logicID;

			private VGame.Core.Pool.PooledObject<HashSet<int>> <__ids>5__2;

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
						goto IL_0079;
					}
					int num2 = 0;
					HashSet<int> hashSet = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (loader != null)
							{
								goto IL_006f;
							}
							goto end_IL_002d;
						case 1:
							<__ids>5__2 = VGame.Core.Pool.HashSetPool<int>.Get(out *(HashSet<int>*)((UIntPtr)(&hashSet)));
							break;
						}
						goto IL_0079;
						IL_006f:
						num2 = 1;
						continue;
						end_IL_002d:
						break;
					}
					goto end_IL_0024;
					IL_0079:
					try
					{
						num2 = ((num == 0) ? 1 : 0);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 4:
								eTTask = ((ETTask)(StoryCharacterPreloadUtil.PreloadAsync((ALoader)(loader), (IReadOnlyCollection<int>)(hashSet)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_0126;
							default:
								StoryCharacterPreloadUtil.CollectCharacterIds((Scene)(scene), (logicID), (HashSet<int>)(hashSet));
								if (((HashSet<int>)(hashSet)).Count == 0)
								{
									break;
								}
								num2 = 4;
								continue;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0126;
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0126:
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
							case 0:
								((IDisposable)<__ids>5__2/*cast due to constrained. prefix*/).Dispose();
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
					end_IL_0024:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<__ids>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__ids>5__2 = default;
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
		private struct <PreloadForStoriesAsync>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoryComponent storyComp;

			public List<int> storyIds;

			public IReadOnlyCollection<int> preloadCharacterIds;

			private VGame.Core.Pool.PooledObject<HashSet<int>> <__poolIds>5__2;

			private HashSet<int> <poolIds>5__3;

			private ALoader <loader>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = 0;
					ETTask eTTask = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							<__poolIds>5__2 = VGame.Core.Pool.HashSetPool<int>.Get(out <poolIds>5__3);
							break;
						case 2:
							if (storyComp == null)
							{
								goto end_IL_002b;
							}
							num2 = 4;
							continue;
						case 1:
							if (storyIds.Count != 0)
							{
								num2 = 3;
								continue;
							}
							goto end_IL_002b;
						case 4:
							if (storyIds == null)
							{
								goto end_IL_002b;
							}
							num2 = 1;
							continue;
						default:
							if ((uint)num > (uint)(1))
							{
								num2 = 2;
								continue;
							}
							break;
						}
						try
						{
							if (num != 0)
							{
								num2 = 1;
								while (true)
								{
									switch (num2)
									{
									default:
										if (num != (1))
										{
											goto IL_00f9;
										}
										num2 = 0;
										break;
									case 0:
									{
										List<int>.Enumerator enumerator = storyIds.GetEnumerator();
										try
										{
											while (true)
											{
												IL_013b:
												num2 = 0;
												while (true)
												{
													switch (num2)
													{
													case 0:
														if (!enumerator.MoveNext())
														{
															goto end_IL_0128;
														}
														num2 = 1;
														continue;
													}
													int current = enumerator.Current;
													StoryCharacterPreloadUtil.CollectPooledCharacterIds((StoryInfo)(StoryResourcesCollector.GetStoryInfo((StoryComponent)(storyComp), (current))), (HashSet<int>)(<poolIds>5__3));
													goto IL_013b;
													continue;
													end_IL_0128:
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
										num2 = 11;
										break;
									}
									}
									break;
									IL_00f9:
									num2 = 0;
								}
							}
							else
							{
								num2 = 2;
							}
							while (true)
							{
								int num4;
								switch (num2)
								{
								case 9:
									<loader>5__4 = StoryResourcesCollector.GetStoryLoader((StoryComponent)(storyComp), (storyIds[ExprUtility.Multiply((-1691519837), (0))]));
									eTTask = ((ETTask)(StoryCharacterPreloadUtil.PreloadAsync((ALoader)(<loader>5__4), (IReadOnlyCollection<int>)(preloadCharacterIds)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 3;
										continue;
									}
									goto IL_03d6;
								case 3:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 4:
									num4 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_0469;
								case 1:
									((ETTask)(eTTask)).GetResult();
									eTTask = ((ETTask)(StoryCharacterPreloadUtil.PrewarmPoolsAsync((ALoader)(<loader>5__4), (IReadOnlyCollection<int>)(<poolIds>5__3), (PoolEvictPolicy)(0)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 5;
										continue;
									}
									goto IL_02d0;
								case 7:
									if (((HashSet<int>)(<poolIds>5__3)).Count == 0)
									{
										break;
									}
									goto IL_0292;
								case 6:
									num4 = ((preloadCharacterIds.Count > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
									goto IL_0469;
								default:
									num2 = ((preloadCharacterIds != null) ? 6 : 4);
									continue;
								case 8:
									if (num3 == 0)
									{
										num2 = 7;
										continue;
									}
									goto IL_0292;
								case 0:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_02d0;
								case 5:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 2:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_03d6;
								case 10:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_0469:
									num3 = num4;
									num2 = 8;
									continue;
									IL_0292:
									num2 = 9;
									continue;
									IL_03d6:
									num2 = 1;
									continue;
									IL_02d0:
									num2 = 10;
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
								default:
									if (num < 0)
									{
										goto IL_04af;
									}
									break;
								case 1:
									((IDisposable)<__poolIds>5__2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
								break;
								IL_04af:
								num2 = 1;
							}
						}
						break;
						continue;
						end_IL_002b:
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
					<__poolIds>5__2 = default;
					<poolIds>5__3 = null;
					<loader>5__4 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<__poolIds>5__2 = default;
				<poolIds>5__3 = null;
				<loader>5__4 = null;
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
		private struct <PrewarmPoolsAsync>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ALoader loader;

			public IReadOnlyCollection<int> characterIds;

			public PoolEvictPolicy policy;

			private VGame.Core.Pool.PooledObject<HashSet<string>> <__prefabPaths>5__2;

			private HashSet<string> <prefabPaths>5__3;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__tasks>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = 2;
					string text = default;
					ETTask eTTask = default;
					List<ETTask> list = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if ((uint)num > (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 3;
								continue;
							}
							break;
						case 1:
							if (characterIds != null)
							{
								num2 = 4;
								continue;
							}
							goto end_IL_002b;
						case 0:
							<__prefabPaths>5__2 = VGame.Core.Pool.HashSetPool<string>.Get(out <prefabPaths>5__3);
							break;
						case 3:
							if (loader != null)
							{
								num2 = 1;
								continue;
							}
							goto end_IL_002b;
						case 4:
							if (characterIds.Count != 0)
							{
								num2 = 0;
								continue;
							}
							goto end_IL_002b;
						}
						try
						{
							if (num != 0)
							{
								num2 = 0;
								while (true)
								{
									switch (num2)
									{
									case 1:
										goto end_IL_00db;
									}
									if (num != (1))
									{
										num2 = 1;
										continue;
									}
									goto IL_031d;
									continue;
									end_IL_00db:
									break;
								}
								IEnumerator<int> enumerator = characterIds.GetEnumerator();
								try
								{
									while (true)
									{
										IL_01b1:
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											case 1:
												((ALoader)(loader)).AddLoadTask<GameObject>((string)(text));
												break;
											case 3:
												if (((HashSet<string>)(<prefabPaths>5__3)).Add((string)(text)))
												{
													num2 = 1;
													continue;
												}
												break;
											case 0:
												if (enumerator.MoveNext())
												{
													num2 = 2;
													continue;
												}
												goto end_IL_012e;
											default:
												text = DialogueUtil.GetCharacterPrefabPath((enumerator.Current));
												if (!string.IsNullOrEmpty(text))
												{
													num2 = 3;
													continue;
												}
												break;
											}
											goto IL_01b1;
											continue;
											end_IL_012e:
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
										if (num < 0)
										{
											enumerator?.Dispose();
										}
										break;
									}
								}
								num2 = 0;
							}
							else
							{
								num2 = 4;
							}
							while (true)
							{
								switch (num2)
								{
								case 2:
									((ETTask)(eTTask)).GetResult();
									<__tasks>5__4 = VGame.Core.Pool.ListPool<ETTask>.Get(out *(List<ETTask>*)((UIntPtr)(&list)));
									break;
								case 4:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_021e;
								default:
									if (((HashSet<string>)(<prefabPaths>5__3)).Count == 0)
									{
										goto end_IL_0201;
									}
									num2 = 1;
									continue;
								case 1:
									eTTask = ((ETTask)(((ALoader)(loader)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 3;
										continue;
									}
									goto IL_021e;
								case 3:
									{
										num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
										return;
									}
									IL_021e:
									num2 = 2;
									continue;
								}
								goto IL_031d;
								continue;
								end_IL_0201:
								break;
							}
							goto end_IL_00d2;
							IL_031d:
							try
							{
								num2 = 0;
								while (true)
								{
									switch (num2)
									{
									default:
										if (num != (1))
										{
											goto IL_0351;
										}
										num2 = 0;
										break;
									case 1:
									{
										HashSet<string>.Enumerator enumerator2 = <prefabPaths>5__3.GetEnumerator();
										try
										{
											while (true)
											{
												IL_039d:
												num2 = 1;
												while (true)
												{
													switch (num2)
													{
													case 1:
														if (((HashSet<string>.Enumerator*)((nint)(&enumerator2)))->MoveNext())
														{
															num2 = 0;
															continue;
														}
														goto end_IL_0373;
													}
													string text2 = ((HashSet<string>.Enumerator*)((nint)(&enumerator2)))->Current;
													list.Add(GameObjectPoolHelper.InitPoolAsync((string)(text2), (ExprUtility.Xor((-2097817526), (-2097817525))), (PoolInflationType)(ExprUtility.Multiply((-1691519837), (0))), (PoolEvictPolicy)((int)policy), (1625819369)));
													goto IL_039d;
													continue;
													end_IL_0373:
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
													if (num < ExprUtility.Multiply((-1691519837), (0)))
													{
														goto IL_0433;
													}
													break;
												case 0:
													((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
													break;
												}
												break;
												IL_0433:
												num2 = 0;
											}
										}
										num2 = 1;
										break;
									}
									}
									break;
									IL_0351:
									num2 = 1;
								}
								while (true)
								{
									switch (num2)
									{
									case 0:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_04c8;
									default:
										eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 2;
											continue;
										}
										goto IL_04c8;
									case 2:
										num = (<>1__state = 1);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
										return;
									case 3:
										{
											((ETTask)(eTTask)).GetResult();
											Log.LogInfo((string)("[CharacterPool] 角色池预热完成，数量：{0}"), (((HashSet<string>)(<prefabPaths>5__3)).Count));
											break;
										}
										IL_04c8:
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
										((IDisposable)<__tasks>5__4/*cast due to constrained. prefix*/).Dispose();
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
							end_IL_00d2:;
						}
						finally
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										goto IL_05e4;
									}
									break;
								case 0:
									((IDisposable)<__prefabPaths>5__2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
								break;
								IL_05e4:
								num2 = 0;
							}
						}
						break;
						continue;
						end_IL_002b:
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
					<__prefabPaths>5__2 = default;
					<prefabPaths>5__3 = null;
					<__tasks>5__4 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__prefabPaths>5__2 = default;
				<prefabPaths>5__3 = null;
				<__tasks>5__4 = default;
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

		public static void CollectCharacterIds(Scene scene, int logicID, HashSet<int> output)
		{
			if (scene == null || output == null)
			{
				return;
			}
			int num = 5;
			DisplayComponent displayComponent2 = default;
			DisplayContext displayContext = default;
			object obj2 = default;
			Scene scene2 = default;
			int num3 = default;
			int num4 = default;
			DisplaySlotContext displaySlotContext = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					obj = ((DisplayComponent)(displayComponent2)).GetContext((logicID));
					goto IL_00b1;
				case 0:
					displayContext = (DisplayContext)obj2;
					if (displayContext != null)
					{
						num = 2;
						continue;
					}
					break;
				case 1:
				{
					DisplayComponent displayComponent = ((Entity)(scene2)).GetComponent<DisplayComponent>();
					if (displayComponent == null)
					{
						displayComponent2 = displayComponent;
						num = 4;
					}
					else
					{
						displayComponent2 = displayComponent;
						num = 3;
					}
					continue;
				}
				default:
					scene2 = ((Entity)(scene)).ClientScene();
					if (scene2 == null)
					{
						return;
					}
					num = 1;
					continue;
				case 4:
					obj = null;
					goto IL_00b1;
				case 2:
					{
						Dictionary<int, DisplaySlotContext>.Enumerator enumerator = ((DisplayContext)(displayContext)).Slots.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00fa:
								num = 4;
								while (true)
								{
									int num2;
									switch (num)
									{
									case 5:
										((HashSet<int>)(output)).Add((num3));
										break;
									case 3:
										num3 = num4;
										if (num3 > 0)
										{
											num = 5;
											continue;
										}
										break;
									case 4:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00d9;
										}
										num = 0;
										continue;
									case 1:
										num2 = -1;
										goto IL_0192;
									default:
									{
										DisplaySlotContext value = enumerator.Current.Value;
										if (value == null)
										{
											displaySlotContext = value;
											num = 1;
										}
										else
										{
											displaySlotContext = value;
											num = 2;
										}
										continue;
									}
									case 2:
										{
											num2 = ((DisplaySlotContext)(displaySlotContext)).CharacterID;
											goto IL_0192;
										}
										IL_0192:
										num4 = num2;
										num = 3;
										continue;
									}
									goto IL_00fa;
									continue;
									end_IL_00d9:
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
						break;
					}
					IL_00b1:
					obj2 = obj;
					num = 0;
					continue;
				}
				break;
			}
			num = 2;
			StoryComponent storyComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((StoryComponent)(storyComponent)).CollectSlotCharacterIds((HashSet<int>)(output));
					return;
				case 3:
				{
					StoryComponent storyComponent2 = ((Entity)(scene2)).GetComponent<StoryComponent>();
					if (storyComponent2 == null)
					{
						storyComponent = storyComponent2;
						num = 1;
					}
					else
					{
						storyComponent = storyComponent2;
						num = 0;
					}
					break;
				}
				case 1:
					return;
				default:
					if (StoryCharacterPreloadUtil.IsStoryLogic((logicID)))
					{
						num = 3;
						break;
					}
					return;
				}
			}
		}

		private static bool IsStoryLogic(int logicID)
		{
			int num = 6;
			TbStoryLogic tbStoryLogic = default;
			Tables tables2 = default;
			object obj3 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				object obj4;
				switch (num)
				{
				case 4:
					return ((TbStoryLogic)(tbStoryLogic)).DataMap.ContainsKey(logicID);
				default:
				{
					Tables tables = CfgManager.tables;
					if (tables == null)
					{
						tables2 = tables;
						num = 5;
					}
					else
					{
						tables2 = tables;
						num = 1;
					}
					break;
				}
				case 7:
					obj2 = ((TbStoryLogic)(tbStoryLogic)).DataMap;
					goto IL_00c8;
				case 5:
					obj4 = null;
					goto IL_00bc;
				case 1:
					obj4 = ((Tables)(tables2)).TbStoryLogic;
					goto IL_00bc;
				case 3:
					tbStoryLogic = (TbStoryLogic)obj3;
					if (tbStoryLogic == null)
					{
						obj2 = null;
						goto IL_00c8;
					}
					num = 7;
					break;
				case 0:
					num = ((obj != null) ? 4 : 2);
					break;
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_00c8:
					obj = obj2;
					num = 0;
					break;
					IL_00bc:
					obj3 = obj4;
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PreloadForLogicAsync>d__2))]
		public unsafe static ETTask PreloadForLogicAsync(Scene scene, int logicID, ALoader loader)
		{
			<PreloadForLogicAsync>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.logicID = logicID;
			obj.loader = loader;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryCharacterPreloadUtil.<PreloadForLogicAsync>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PreloadAsync>d__3))]
		public unsafe static ETTask PreloadAsync(ALoader loader, IReadOnlyCollection<int> characterIds)
		{
			<PreloadAsync>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.loader = loader;
			obj.characterIds = characterIds;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryCharacterPreloadUtil.<PreloadAsync>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PrewarmPoolsAsync>d__4))]
		public unsafe static ETTask PrewarmPoolsAsync(ALoader loader, IReadOnlyCollection<int> characterIds, PoolEvictPolicy policy = PoolEvictPolicy.Resident)
		{
			<PrewarmPoolsAsync>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.loader = loader;
			obj.characterIds = characterIds;
			obj.policy = policy;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryCharacterPreloadUtil.<PrewarmPoolsAsync>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PreloadForStoriesAsync>d__5))]
		public unsafe static ETTask PreloadForStoriesAsync(StoryComponent storyComp, List<int> storyIds, IReadOnlyCollection<int> preloadCharacterIds)
		{
			<PreloadForStoriesAsync>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.storyComp = storyComp;
			obj.storyIds = storyIds;
			obj.preloadCharacterIds = preloadCharacterIds;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryCharacterPreloadUtil.<PreloadForStoriesAsync>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void CollectPooledCharacterIds(StoryInfo info, HashSet<int> output)
		{
			if (info == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				List<TriggerGroupInfo>.Enumerator enumerator = info.triggerGroups.GetEnumerator();
				try
				{
					DialogueNode dialogueNode = default;
					Node node2 = default;
					CutsceneNodeBase cutsceneNodeBase = default;
					while (true)
					{
						switch (0)
						{
						}
						if (!enumerator.MoveNext())
						{
							return;
						}
						switch (0)
						{
						}
						List<TriggerGraph>.Enumerator enumerator2 = enumerator.Current.graphs.GetEnumerator();
						try
						{
							while (true)
							{
								switch (0)
								{
								default:
								{
									if (!enumerator2.MoveNext())
									{
										break;
									}
									switch (0)
									{
									}
									List<Node>.Enumerator enumerator3 = ((Graph)(enumerator2.Current)).allNodes.GetEnumerator();
									try
									{
										while (true)
										{
											IL_014d:
											int num = 3;
											while (true)
											{
												Node node;
												switch (num)
												{
												case 2:
													dialogueNode = node2 as DialogueNode;
													if (dialogueNode != null)
													{
														num = 0;
														continue;
													}
													break;
												default:
													node = enumerator3.Current;
													cutsceneNodeBase = node as CutsceneNodeBase;
													if (cutsceneNodeBase != null)
													{
														node2 = node;
														num = 1;
														continue;
													}
													goto IL_0177;
												case 0:
													StoryCharacterPreloadUtil.CollectSlotOverrideCharacterIds((List<CharacterSlot>)(dialogueNode.characterSlots), (HashSet<int>)(output));
													break;
												case 1:
													node = node2;
													if (cutsceneNodeBase.cutsceneResourceManifest != null)
													{
														node2 = node;
														num = 4;
														continue;
													}
													goto IL_0177;
												case 3:
													if (enumerator3.MoveNext())
													{
														num = 5;
														continue;
													}
													goto end_IL_00ae;
												case 4:
													{
														node = node2;
														((HashSet<int>)(output)).UnionWith((IEnumerable<int>)(((CutsceneResourceManifest)(cutsceneNodeBase.cutsceneResourceManifest)).PooledCharacterIds));
														goto IL_0177;
													}
													IL_0177:
													node2 = node;
													num = 2;
													continue;
												}
												goto IL_014d;
												continue;
												end_IL_00ae:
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
											((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									continue;
								}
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

		public static void Release(IReadOnlyCollection<int> characterIds)
		{
			if (characterIds == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				using IEnumerator<int> enumerator = characterIds.GetEnumerator();
				while (true)
				{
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
							return;
						}
						break;
					}
					DialogueUtil.ReleaseObjectCache((enumerator.Current));
				}
			}
			}
		}

		public static void CollectSlotOverrideCharacterIds(List<CharacterSlot> slots, HashSet<int> output)
		{
			if (slots == null || output == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				List<CharacterSlot>.Enumerator enumerator = slots.GetEnumerator();
				try
				{
					int num2 = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								((HashSet<int>)(output)).Add((num2));
								break;
							default:
							{
								CharacterSlot current = enumerator.Current;
								num2 = DialogueUtil.GetCharacterID((IPCharacterEnum)((int)current.CharacterEnum), (AvatarType)((int)current.AvatarType), (NpcCharacterEnum)((int)current.NpcCharacterEnum));
								if (num2 > 0)
								{
									num = 1;
									continue;
								}
								break;
							}
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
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
		}

		public static void AddCharacterPrefabPaths(IReadOnlyCollection<int> characterIds, List<string> lstRes)
		{
			if (characterIds == null || lstRes == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				using IEnumerator<int> enumerator = characterIds.GetEnumerator();
				string text = default;
				while (true)
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						default:
							text = DialogueUtil.GetCharacterPrefabPath((enumerator.Current));
							if (!string.IsNullOrEmpty(text))
							{
								num = 3;
								continue;
							}
							break;
						case 0:
							if (enumerator.MoveNext())
							{
								num = 2;
								continue;
							}
							return;
						case 1:
							lstRes.Add(text);
							break;
						case 3:
							if (!lstRes.Contains(text))
							{
								num = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
			}
			}
		}
	}
}
