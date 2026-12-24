namespace VGame.Battle.Function
{
	public static class BattleBootstrap
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadBattleConfigResAsync>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public bool loadBattleSetting;

			public Action<float> onProgress;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0044;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(BattleBootstrap.<LoadBattleConfigResAsync>d__4*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						default:
						{
							ALoader aLoader = ((LoaderComponent)(Singleton<LoaderComponent>.Instance)).Get((string)("Common"), (((byte)(0))) != 0, (((byte)(0))) != 0);
							BattleBootstrap.EnqueueBattleConfigLoads((ALoader)(aLoader), ((loadBattleSetting ? ((byte)1) : ((byte)0))) != 0);
							eTTask = ((ETTask)(((ALoader)(aLoader)).StartLoadTaskAsync((Action<float>)(onProgress)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0044;
						}
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								BattleBootstrap.PreloadAnimationInfo();
								break;
							}
							IL_0044:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadResourceMappingAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Action<float> onProgress;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							ALoader aLoader = ((LoaderComponent)(Singleton<LoaderComponent>.Instance)).Get((string)("Common"), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((ALoader)(aLoader)).AddLoadTask((string)(ResourceMapping.CHARACTER_RESOURCE_MAPPING_PATH));
							BattleBootstrap.EnqueueAnimationInfoLoad((ALoader)(aLoader));
							eTTask = ((ETTask)(((ALoader)(aLoader)).StartLoadTaskAsync((Action<float>)(onProgress)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0103;
						}
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0103;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(BattleBootstrap.<LoadResourceMappingAsync>d__2*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								BattleBootstrap.PreloadAnimationInfo();
								ResourceMapping.characterRM = SerializeHelper.Deserialize<CharacterResourceMapping>((string)(ResourceMapping.CHARACTER_RESOURCE_MAPPING_PATH), (((byte)(1))) != 0);
								break;
							}
							IL_0103:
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
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public static void InitProcessLogic(Func<string, object> loadAsset)
		{
						goto __obf_state_4_default;
			__obf_state_4_2:
				ResourceMappingData.TYPE_DEF.Add(ExprUtility.Xor((-2097817526), (-2097817525)), typeof(RootMotionData));
				goto IL_001a;
			__obf_state_4_default:
				ET.Game.AddSingleton<LogicTimerComponent>();
				ET.Game.AddSingleton<GameCfgDataCache>();
				((Entity)(((Root)(Singleton<Root>.Instance)).Scene)).AddComponent<SceneEntryComponent>((((byte)(0))) != 0);
				((Entity)(((Root)(Singleton<Root>.Instance)).Scene)).AddComponent<NumericWatcherComponent>((((byte)(0))) != 0);
				((Entity)(((Root)(Singleton<Root>.Instance)).Scene)).AddComponent<ClientSceneManagerComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				SerializeInitialization.Initialize((Func<string, object>)(loadAsset));
				if (!ResourceMappingData.TYPE_DEF.ContainsKey(ExprUtility.Xor((-2097817526), (-2097817525))))
				{
					goto __obf_state_4_2;
				}
				goto IL_001a;
			__obf_state_4_1:
				{
					fsSerializer.todoConnectionType = ScriptUtil.DeserializeConnectionType;
					return;
				}
			IL_001a:
				goto __obf_state_4_1;


		}

		public static void InitClientFinish()
		{
			int num = 1;
			Array values = default;
			int[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					values = Enum.GetValues(typeof(cfg.action.EActionType));
					array = new int[values.Length];
					num2 = 0;
					goto IL_007b;
				case 3:
					array[num2] = (int)values.GetValue(num2);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_007b;
				case 0:
					num = ((num2 < values.Length) ? 3 : 2);
					break;
				case 2:
					{
						string[] names = Enum.GetNames(typeof(cfg.action.EActionType));
						UniScriptInitialization.InitializeFSM((array), (names));
						UniScriptRuntimeInit.RegisterTypeConverter();
						UniScriptInitialization.Initialize();
						((Entity)(((Root)(Singleton<Root>.Instance)).Scene)).AddComponent<EntityDispatcherComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					IL_007b:
					num = 0;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<LoadResourceMappingAsync>d__2))]
		public unsafe static ETTask LoadResourceMappingAsync(Action<float> onProgress = null)
		{
			<LoadResourceMappingAsync>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.onProgress = onProgress;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleBootstrap.<LoadResourceMappingAsync>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public unsafe static void EnqueueBattleConfigLoads(ALoader loader, bool loadBattleSetting)
		{
			int num = 2;
			HashSet<int> hashSet = default;
			PassiveSkill passiveSkill = default;
			List<int> list = default;
			OnePSkillResourceMapping onePSkillResourceMapping = default;
			int current2 = default;
			HashSet<int> hashSet3 = default;
			HashSet<string> hashSet4 = default;
			OneGraphResourceMapping oneGraphResourceMapping = default;
			int num2 = default;
			List<int> list2 = default;
			OneGraphResourceMapping oneGraphResourceMapping2 = default;
			int current3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					BattleBootstrap.EnqueueAnimationInfoLoad((ALoader)(loader));
					((ALoader)(loader)).AddLoadTask((string)(PathUtil.GetBehaviorTreePath((333))));
					if (loadBattleSetting)
					{
						num = 0;
						break;
					}
					goto IL_0058;
				case 0:
					((ALoader)(loader)).AddLoadTask((string)(BattleScriptComponent.BattleSettingPath));
					goto IL_0058;
				case 1:
					{
						PooledObject<HashSet<int>> pooledObject = HashSetPool<int>.Get(out *(HashSet<int>*)((UIntPtr)(&hashSet)));
						try
						{
							switch (0)
							{
							default:
							{
								HashSet<string> hashSet2 = new HashSet<string>();
								List<CBoard>.Enumerator enumerator = ((TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).DataList.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0124:
										num = 2;
										while (true)
										{
											switch (num)
											{
											case 2:
												if (!enumerator.MoveNext())
												{
													goto end_IL_00d4;
												}
												num = 1;
												continue;
											case 0:
												((HashSet<int>)(hashSet)).Add((((cfg.buff.BuffGraph)(((PassiveSkill)(passiveSkill)).GraphId)).GraphId));
												break;
											default:
											{
												CBoard current = enumerator.Current;
												((HashSet<string>)(hashSet2)).Add((string)(((CBoard)(current)).FileName));
												passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((((CBoard)(current)).BoardSkillID), (1));
												if (passiveSkill != null)
												{
													num = 0;
													continue;
												}
												break;
											}
											}
											goto IL_0124;
											continue;
											end_IL_00d4:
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
									HashSet<string>.Enumerator enumerator2 = hashSet2.GetEnumerator();
									try
									{
										while (true)
										{
											IL_021e:
											num = 1;
											while (true)
											{
												switch (num)
												{
												case 1:
													if (!((HashSet<string>.Enumerator*)((nint)(&enumerator2)))->MoveNext())
													{
														goto end_IL_01f4;
													}
													num = 0;
													continue;
												}
												string text = ((HashSet<string>.Enumerator*)((nint)(&enumerator2)))->Current;
												((ALoader)(loader)).AddLoadTask((string)(BoardData.GetConfLoadPath((string)(text))));
												goto IL_021e;
												continue;
												end_IL_01f4:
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
									switch (0)
									{
									default:
									{
										PooledObject<List<int>> pooledObject2 = ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&list)));
										try
										{
											num = 0;
											while (true)
											{
												switch (num)
												{
												case 1:
													onePSkillResourceMapping = ((CharacterResourceMapping)(ResourceMapping.characterRM)).GetPSkillResourceMapping((list[num2]));
													if (onePSkillResourceMapping != null)
													{
														num = 2;
														break;
													}
													goto IL_040f;
												default:
													list.AddRange(hashSet);
													num2 = ExprUtility.Multiply((-1691519837), (0));
													goto IL_03f4;
												case 2:
													{
														List<int>.Enumerator enumerator3 = onePSkillResourceMapping.refPSkillsGraphs.GetEnumerator();
														try
														{
															while (true)
															{
																IL_03a2:
																num = 1;
																while (true)
																{
																	switch (num)
																	{
																	default:
																		current2 = enumerator3.Current;
																		if (!((HashSet<int>)(hashSet)).Contains((current2)))
																		{
																			num = 2;
																			continue;
																		}
																		break;
																	case 1:
																		if (!enumerator3.MoveNext())
																		{
																			goto end_IL_033b;
																		}
																		num = 0;
																		continue;
																	case 2:
																		((HashSet<int>)(hashSet)).Add((current2));
																		list.Add(current2);
																		break;
																	}
																	goto IL_03a2;
																	continue;
																	end_IL_033b:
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
														goto IL_040f;
													}
													IL_03f4:
													num = 1;
													goto IL_03df;
													IL_040f:
													num = 0;
													goto IL_03df;
													IL_03df:
													while (true)
													{
														switch (num)
														{
														case 1:
															goto IL_0421;
														case 2:
														{
															PooledObject<HashSet<int>> pooledObject3 = HashSetPool<int>.Get(out *(HashSet<int>*)((UIntPtr)(&hashSet3)));
															try
															{
																switch (0)
																{
																default:
																{
																	PooledObject<HashSet<string>> pooledObject4 = HashSetPool<string>.Get(out *(HashSet<string>*)((UIntPtr)(&hashSet4)));
																	try
																	{
																		switch (0)
																		{
																		default:
																		{
																			HashSet<int>.Enumerator enumerator4 = hashSet.GetEnumerator();
																			try
																			{
																				while (true)
																				{
																					IL_04f9:
																					num = 2;
																					while (true)
																					{
																						switch (num)
																						{
																						default:
																						{
																							int num3 = ((HashSet<int>.Enumerator*)((nint)(&enumerator4)))->Current;
																							((ALoader)(loader)).AddLoadTask((string)(PathUtil.GetBuffGraphPath((num3))));
																							oneGraphResourceMapping = ((CharacterResourceMapping)(ResourceMapping.characterRM)).GetGraphResourceMapping((EGraphType)(3), (num3));
																							if (oneGraphResourceMapping != null)
																							{
																								num = 0;
																								continue;
																							}
																							break;
																						}
																						case 0:
																							((HashSet<int>)(hashSet3)).AddRange((IEnumerable<int>)(oneGraphResourceMapping.refMacro));
																							((HashSet<string>)(hashSet4)).AddRange((IEnumerable<string>)(oneGraphResourceMapping.refTimeline));
																							break;
																						case 2:
																							if (((HashSet<int>.Enumerator*)((nint)(&enumerator4)))->MoveNext())
																							{
																								num = 1;
																								continue;
																							}
																							goto end_IL_0498;
																						}
																						goto IL_04f9;
																						continue;
																						end_IL_0498:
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
																					((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
																					break;
																				}
																			}
																			switch (0)
																			{
																			default:
																			{
																				num2 = 0;
																				PooledObject<List<int>> pooledObject5 = ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&list2)));
																				try
																				{
																					num = 2;
																					while (true)
																					{
																						switch (num)
																						{
																						case 0:
																							oneGraphResourceMapping2 = ((CharacterResourceMapping)(ResourceMapping.characterRM)).GetGraphResourceMapping((EGraphType)(7), (list2[num2]));
																							if (oneGraphResourceMapping2 != null)
																							{
																								num = 1;
																								break;
																							}
																							goto IL_06e9;
																						default:
																							list2.AddRange(hashSet3);
																							goto IL_070d;
																						case 1:
																							{
																								List<int>.Enumerator enumerator3 = oneGraphResourceMapping2.refMacro.GetEnumerator();
																								try
																								{
																									while (true)
																									{
																										IL_0643:
																										num = 0;
																										while (true)
																										{
																											switch (num)
																											{
																											case 0:
																												if (enumerator3.MoveNext())
																												{
																													num = 2;
																													continue;
																												}
																												goto end_IL_062e;
																											case 1:
																												((HashSet<int>)(hashSet3)).Add((current3));
																												list2.Add(current3);
																												break;
																											default:
																												current3 = enumerator3.Current;
																												if (!((HashSet<int>)(hashSet3)).Contains((current3)))
																												{
																													num = 1;
																													continue;
																												}
																												break;
																											}
																											goto IL_0643;
																											continue;
																											end_IL_062e:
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
																								goto IL_06e9;
																							}
																							IL_070d:
																							num = 0;
																							goto IL_06d4;
																							IL_06e9:
																							num = 1;
																							goto IL_06d4;
																							IL_06d4:
																							while (true)
																							{
																								switch (num)
																								{
																								case 0:
																									goto IL_0716;
																								case 2:
																								{
																									List<int>.Enumerator enumerator3 = list2.GetEnumerator();
																									try
																									{
																										while (true)
																										{
																											IL_0795:
																											num = 0;
																											while (true)
																											{
																												switch (num)
																												{
																												case 0:
																													if (enumerator3.MoveNext())
																													{
																														num = 1;
																														continue;
																													}
																													goto end_IL_0741;
																												}
																												int current4 = enumerator3.Current;
																												((ALoader)(loader)).AddLoadTask((string)(PathUtil.GetMacroGraphPath((current4), (((byte)(1))) != 0)));
																												goto IL_0795;
																												continue;
																												end_IL_0741:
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
																									switch (0)
																									{
																									default:
																										enumerator2 = hashSet4.GetEnumerator();
																										try
																										{
																											while (true)
																											{
																												num = 0;
																												while (true)
																												{
																													switch (num)
																													{
																													case 0:
																														if (!((HashSet<string>.Enumerator*)((nint)(&enumerator2)))->MoveNext())
																														{
																															return;
																														}
																														num = 1;
																														continue;
																													}
																													break;
																												}
																												string text2 = ((HashSet<string>.Enumerator*)((nint)(&enumerator2)))->Current;
																												((ALoader)(loader)).AddLoadTask((string)(PathUtil.GetTimelineReferencePath((string)(text2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0)));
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
																								}
																								break;
																								IL_0716:
																								if (num2 >= list2.Count)
																								{
																									num = 2;
																									continue;
																								}
																								goto IL_05c6;
																							}
																							num2 += ExprUtility.Xor((-2097817526), (-2097817525));
																							goto IL_070d;
																							IL_05c6:
																							num = 0;
																							break;
																						}
																					}
																				}
																				finally
																				{
																					switch (0)
																					{
																					default:
																						((IDisposable)pooledObject5/*cast due to constrained. prefix*/).Dispose();
																						break;
																					}
																				}
																			}
																			}
																		}
																		}
																	}
																	finally
																	{
																		switch (0)
																		{
																		default:
																			((IDisposable)pooledObject4/*cast due to constrained. prefix*/).Dispose();
																			break;
																		}
																	}
																}
																}
															}
															finally
															{
																switch (0)
																{
																default:
																	((IDisposable)pooledObject3/*cast due to constrained. prefix*/).Dispose();
																	break;
																}
															}
														}
														}
														break;
														IL_0421:
														if (num2 >= list.Count)
														{
															num = 2;
															continue;
														}
														goto IL_031b;
													}
													num2 += 1;
													goto IL_03f4;
													IL_031b:
													num = 1;
													break;
												}
											}
										}
										finally
										{
											switch (0)
											{
											default:
												((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
									}
									}
								}
								}
							}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_0058:
					num = 1;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<LoadBattleConfigResAsync>d__4))]
		public unsafe static ETTask LoadBattleConfigResAsync(bool loadBattleSetting, Action<float> onProgress = null)
		{
			<LoadBattleConfigResAsync>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.loadBattleSetting = loadBattleSetting;
			obj.onProgress = onProgress;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleBootstrap.<LoadBattleConfigResAsync>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void EnqueueAnimationInfoLoad(ALoader loader)
		{
			((ALoader)(loader)).AddLoadTask((string)(PathUtil.GetAnimMetaPath((string)("AnimInfoDataMap"))));
		}

		private static void PreloadAnimationInfo()
		{
			int num = 0;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					throw new InvalidOperationException(ZString.Concat((string)("Animation duration configuration failed to preload: "), (string)(text)));
				}
				text = PathUtil.GetAnimMetaPath((string)("AnimInfoDataMap"));
				if (GameCfgDataCache.Load<Dictionary<string, AnimInfoData>>((string)(text)) == null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public static bool TryGetAnimationConfigDeserializer(string path, out Func<string, object> deserialize)
		{
			int num = 1;
			string fileNameWithoutExtension = default;
			string path2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					deserialize = null;
					num = (string.IsNullOrEmpty(path) ? 2 : 6);
					break;
				case 9:
					fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path2);
					if (!fileNameWithoutExtension.Equals("AnimInfoDataMap", (StringComparison)5))
					{
						num = 7;
						break;
					}
					goto IL_015b;
				case 8:
					deserialize = Singleton<GameCfgDataCache>.Instance.DeserializeData<Dictionary<string, AnimInfoData>>;
					goto IL_00c6;
				case 0:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 3:
					deserialize = Singleton<GameCfgDataCache>.Instance.DeserializeData<Dictionary<int, AnimationMeta>>;
					goto IL_00c6;
				case 6:
				{
					path2 = path.Replace((char)(92), (char)47);
					string path3 = PathUtil.GetAnimMetaPath((string)("AnimInfoDataMap"));
					num = ((!string.Equals(Path.GetDirectoryName(path2), Path.GetDirectoryName(path3), (StringComparison)5)) ? 0 : 9);
					break;
				}
				case 4:
					if (!fileNameWithoutExtension.Equals("AnimInfoDataMap_s", (StringComparison)5))
					{
						num = 3;
						break;
					}
					goto IL_015b;
				case 7:
					if (!fileNameWithoutExtension.Equals("AnimInfoDataMap_d", (StringComparison)5))
					{
						num = 4;
						break;
					}
					goto IL_015b;
				case 5:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_00c6:
					num = 5;
					break;
					IL_015b:
					num = 8;
					break;
				}
			}
		}
	}
}
