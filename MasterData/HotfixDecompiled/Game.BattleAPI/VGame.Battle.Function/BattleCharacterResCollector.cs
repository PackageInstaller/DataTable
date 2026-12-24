namespace VGame.Battle.Function
{
	public static class BattleCharacterResCollector
	{
		private const string SharedMalfunctionMat = "Mat/Malfunction.mat";

		public static void Collect(int characterId, int count, EBattleResStage stage, bool loadPresentation, BattleResContext ctx, BattleResSink sink, PreBattlePresentationAssets preBattleAssets = null)
		{
			if (sink != null)
			{
				switch (0)
				{
				}
				BattleCharacterResCollector.CollectRootPresentation((characterId), (count), (EBattleResStage)(((byte)stage)), ((loadPresentation ? ((byte)1) : ((byte)0))) != 0, (BattleResSink)(sink));
				BattleCharacterResCollector.CollectMapping((characterId), (count), (EBattleResStage)(((byte)stage)), ((loadPresentation ? ((byte)1) : ((byte)0))) != 0, (BattleResContext)(ctx), (BattleResSink)(sink), (PreBattlePresentationAssets)(preBattleAssets));
			}
		}

		public unsafe static void CollectGraphRefs(List<int> skillIds, List<int> passiveIds, List<int> macroIds, List<string> refTimelines)
		{
			switch (0)
			{
			}
			HashSet<int> hashSet = default;
			PooledObject<HashSet<int>> pooledObject = HashSetPool<int>.Get(out *(HashSet<int>*)((UIntPtr)(&hashSet)));
			try
			{
				switch (0)
				{
				}
				HashSet<string> hashSet2 = default;
				PooledObject<HashSet<string>> pooledObject2 = HashSetPool<string>.Get(out *(HashSet<string>*)((UIntPtr)(&hashSet2)));
				try
				{
					int num = 0;
					HashSet<int> hashSet3 = default;
					int num7 = default;
					int num2 = default;
					int num6 = default;
					int num5 = default;
					List<int> refMacro = default;
					int num4 = default;
					OneGraphResourceMapping oneGraphResourceMapping = default;
					while (true)
					{
						switch (num)
						{
						default:
							BattleCharacterResCollector.AppendDirectRefs((List<int>)(skillIds), (EGraphType)(ExprUtility.Xor((-2097817526), (-2097817525))), (HashSet<int>)(hashSet), (HashSet<string>)(hashSet2));
							BattleCharacterResCollector.AppendDirectRefs((List<int>)(passiveIds), (EGraphType)(3), (HashSet<int>)(hashSet), (HashSet<string>)(hashSet2));
							if (macroIds != null)
							{
								goto IL_0075;
							}
							break;
						case 1:
						{
							PooledObject<HashSet<int>> pooledObject3 = HashSetPool<int>.Get(out *(HashSet<int>*)((UIntPtr)(&hashSet3)));
							try
							{
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 1:
										num = ((num7 < macroIds.Count) ? 2 : 0);
										continue;
									default:
										num7 = 0;
										goto IL_0102;
									case 2:
										((HashSet<int>)(hashSet3)).Add((macroIds[num7]));
										num7 = ExprUtility.Add((num7), (ExprUtility.Xor((-2097817526), (-2097817525))));
										goto IL_0102;
									case 0:
										{
											HashSet<int>.Enumerator enumerator = hashSet.GetEnumerator();
											try
											{
												while (true)
												{
													IL_0185:
													num = 2;
													while (true)
													{
														switch (num)
														{
														default:
															num2 = ((HashSet<int>.Enumerator*)((nint)(&enumerator)))->Current;
															if (((HashSet<int>)(hashSet3)).Add((num2)))
															{
																num = 0;
																continue;
															}
															break;
														case 0:
															macroIds.Add(num2);
															break;
														case 2:
															if (((HashSet<int>.Enumerator*)((nint)(&enumerator)))->MoveNext())
															{
																num = 1;
																continue;
															}
															goto end_IL_0170;
														}
														goto IL_0185;
														continue;
														end_IL_0170:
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
												enumerator = hashSet3.GetEnumerator();
												try
												{
													while (true)
													{
														IL_0249:
														num = 1;
														while (true)
														{
															switch (num)
															{
															case 1:
																if (((HashSet<int>.Enumerator*)((nint)(&enumerator)))->MoveNext())
																{
																	num = 0;
																	continue;
																}
																goto end_IL_0238;
															}
															int num3 = ((HashSet<int>.Enumerator*)((nint)(&enumerator)))->Current;
															((HashSet<int>)(hashSet)).Add((num3));
															goto IL_0249;
															continue;
															end_IL_0238:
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
												num = 7;
												while (true)
												{
													switch (num)
													{
													case 4:
														num6 += ExprUtility.Xor((-2097817526), (-2097817525));
														goto IL_0371;
													case 0:
														num5 = refMacro[num4];
														if (((HashSet<int>)(hashSet)).Add((num5)))
														{
															num = 3;
															continue;
														}
														break;
													default:
														num6 = ExprUtility.Multiply((-1691519837), (0));
														goto IL_0371;
													case 2:
														num4 += 1;
														goto IL_03dd;
													case 8:
														if (num6 >= macroIds.Count)
														{
															goto end_IL_02bf;
														}
														num = 5;
														continue;
													case 5:
														oneGraphResourceMapping = ((CharacterResourceMapping)(ResourceMapping.characterRM)).GetGraphResourceMapping((EGraphType)(7), (macroIds[num6]));
														if (oneGraphResourceMapping != null)
														{
															num = 1;
															continue;
														}
														goto IL_0395;
													case 1:
														refMacro = oneGraphResourceMapping.refMacro;
														num4 = 0;
														goto IL_03dd;
													case 3:
														macroIds.Add(num5);
														break;
													case 6:
														{
															if (num4 < refMacro.Count)
															{
																num = 0;
																continue;
															}
															goto IL_0395;
														}
														IL_0371:
														num = 8;
														continue;
														IL_0395:
														num = 4;
														continue;
														IL_03dd:
														num = 6;
														continue;
													}
													num = 2;
													continue;
													end_IL_02bf:
													break;
												}
												break;
											}
											break;
										}
										IL_0102:
										num = 1;
										continue;
									}
									break;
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
							break;
						}
						}
						break;
						IL_0075:
						num = 1;
					}
					if (refTimelines == null)
					{
						return;
					}
					switch (0)
					{
					default:
					{
						HashSet<string> hashSet4 = default;
						PooledObject<HashSet<string>> pooledObject4 = HashSetPool<string>.Get(out *(HashSet<string>*)((UIntPtr)(&hashSet4)));
						try
						{
							num = 3;
							int num8 = default;
							string text = default;
							while (true)
							{
								switch (num)
								{
								case 2:
									((HashSet<string>)(hashSet4)).Add((string)(refTimelines[num8]));
									num8 += 1;
									goto IL_04eb;
								case 0:
									num = ((num8 >= refTimelines.Count) ? 1 : 2);
									break;
								default:
									num8 = 0;
									goto IL_04eb;
								case 1:
									{
										HashSet<string>.Enumerator enumerator2 = hashSet2.GetEnumerator();
										try
										{
											while (true)
											{
												num = 1;
												while (true)
												{
													switch (num)
													{
													default:
														text = ((HashSet<string>.Enumerator*)((nint)(&enumerator2)))->Current;
														if (((HashSet<string>)(hashSet4)).Add((string)(text)))
														{
															num = 0;
															continue;
														}
														break;
													case 0:
														refTimelines.Add(text);
														break;
													case 1:
														if (((HashSet<string>.Enumerator*)((nint)(&enumerator2)))->MoveNext())
														{
															num = 2;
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
												((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
									}
									IL_04eb:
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
						((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
						break;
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

		public unsafe static bool ScheduleRmDeserialize(string path, RMDependency dependency)
		{
			int num = 4;
			Func<string, object> func2 = default;
			CustomDeserializeJob customDeserializeJob7 = default;
			CustomDeserializeJob customDeserializeJob5 = default;
			CustomDeserializeJob customDeserializeJob2 = default;
			CustomDeserializeJob customDeserializeJob3 = default;
			Func<string, object> deserializeFunc = default;
			while (true)
			{
				CustomDeserializeJob customDeserializeJob4;
				CustomDeserializeJob customDeserializeJob6;
				Func<string, object> func;
				switch (num)
				{
				case 1:
				{
					CustomDeserializeJob customDeserializeJob8 = CustomDeserializeJob.GetFromPool();
					customDeserializeJob8.ProfilerTag = string.Intern("RMDeserializeJob");
					customDeserializeJob8.path = path;
					if (!BattleBootstrap.TryGetAnimationConfigDeserializer((string)(path), out *(Func<string, object>*)((UIntPtr)(&func2))))
					{
						customDeserializeJob7 = customDeserializeJob8;
						customDeserializeJob5 = customDeserializeJob8;
						num = 0;
					}
					else
					{
						customDeserializeJob7 = customDeserializeJob8;
						customDeserializeJob5 = customDeserializeJob8;
						num = 2;
					}
					break;
				}
				case 2:
					customDeserializeJob4 = customDeserializeJob5;
					customDeserializeJob6 = customDeserializeJob7;
					func = func2;
					goto IL_00cd;
				default:
					num = ((dependency.dataType == 2) ? 5 : 1);
					break;
				case 5:
					return (byte)(0) != 0;
				case 0:
					customDeserializeJob4 = customDeserializeJob5;
					customDeserializeJob6 = customDeserializeJob7;
					func = Singleton<GameCfgDataCache>.Instance.DeserializeData<RootMotionData>;
					goto IL_00cd;
				case 3:
					{
						CustomDeserializeJob customDeserializeJob = customDeserializeJob2;
						customDeserializeJob3.deserializeFunc = deserializeFunc;
						((DeserializeJobBase)(customDeserializeJob)).ScheduleParallel();
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_00cd:
					deserializeFunc = func;
					customDeserializeJob3 = customDeserializeJob6;
					customDeserializeJob2 = customDeserializeJob4;
					num = 3;
					break;
				}
			}
		}

		private static void CollectRootPresentation(int characterId, int count, EBattleResStage stage, bool loadPresentation, BattleResSink sink)
		{
			int num = 7;
			int num3 = default;
			CCharacter cCharacter = default;
			List<CEffectTemplate> list = default;
			int num2 = default;
			CEffectTemplate cEffectTemplate = default;
			string item = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num3 = ((CCharacter)(cCharacter)).EffectTemplate;
					list = ((TbEffectTemplate)(((Tables)(CfgManager.tables)).TbEffectTemplate)).DataList;
					num2 = 0;
					goto IL_0377;
				case 11:
				{
					string text2 = PathUtil.GetFSMPath((((CUnit)(cCharacter)).Fsm));
					((HashSet<string>)(sink.ConfigPaths)).Add((string)(text2));
					BattleCharacterResCollector.AddFsm((BattleResSink)(sink), (((CUnit)(cCharacter)).Fsm), (count * 6));
					if (!loadPresentation)
					{
						return;
					}
					num = 2;
					break;
				}
				case 4:
					cEffectTemplate = list[num2];
					if (((CEffectTemplate)(cEffectTemplate)).Id == num3)
					{
						num = 3;
						break;
					}
					goto IL_0380;
				case 0:
					if (!string.IsNullOrEmpty(((CCharacter)(cCharacter)).Camera))
					{
						num = 1;
						break;
					}
					goto IL_0129;
				case 6:
					((HashSet<string>)(sink.ListRes)).Add((string)(((CUnit)(cCharacter)).Prefab));
					if (!string.IsNullOrEmpty(((CBaseCharacter)(cCharacter)).Effect))
					{
						num = 5;
						break;
					}
					goto IL_0248;
				case 10:
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((characterId));
					if (cCharacter != null)
					{
						if (loadPresentation)
						{
							num = 9;
							break;
						}
						goto IL_028f;
					}
					return;
				default:
					if ((int)stage == 2)
					{
						return;
					}
					num = 10;
					break;
				case 5:
				{
					string text = PathUtil.GetEffectJSONPath((string)(((CBaseCharacter)(cCharacter)).Effect));
					((HashSet<string>)(sink.ConfigPaths)).Add((string)(text));
					sink.EffectJsons.Add(text);
					goto IL_0248;
				}
				case 1:
					((HashSet<string>)(sink.ListRes)).Add((string)(((CCharacter)(cCharacter)).Camera));
					goto IL_0129;
				case 9:
					((HashSet<string>)(sink.ListDependencyRes)).Add((string)("Mat/Malfunction.mat"));
					goto IL_028f;
				case 2:
					if (!string.IsNullOrEmpty(((CUnit)(cCharacter)).Prefab))
					{
						num = 6;
						break;
					}
					goto IL_0248;
				case 3:
					{
						Dictionary<ESubSkillType, Effect>.Enumerator enumerator = ((CEffectTemplate)(cEffectTemplate)).SubSkillEffectMap_Ref.GetEnumerator();
						try
						{
							while (true)
							{
								IL_02cc:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_02b7;
										}
										num = 0;
										continue;
									default:
										item = ((Effect)(enumerator.Current.Value)).EffectPrefab;
										if (!sink.HurtEffects.Contains(item))
										{
											num = 1;
											continue;
										}
										break;
									case 1:
										sink.HurtEffects.Add(item);
										break;
									}
									goto IL_02cc;
									continue;
									end_IL_02b7:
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
						goto IL_0380;
					}
					IL_0366:
					switch (num)
					{
					case 1:
						goto IL_039b;
					}
					num2 += 1;
					goto IL_0377;
					IL_0380:
					num = 0;
					goto IL_0366;
					IL_039b:
					if (num2 < list.Count)
					{
						num = 4;
						break;
					}
					return;
					IL_028f:
					num = 11;
					break;
					IL_0248:
					num = 0;
					break;
					IL_0377:
					num = 1;
					goto IL_0366;
					IL_0129:
					num = 8;
					break;
				}
			}
		}

		private unsafe static void CollectMapping(int characterId, int count, EBattleResStage stage, bool loadPresentation, BattleResContext ctx, BattleResSink sink, PreBattlePresentationAssets preBattleAssets)
		{
			int num = 13;
			bool flag3 = default;
			int num22 = default;
			bool flag5 = default;
			int num19 = default;
			OneCharacterResourceMapping oneCharacterResourceMapping = default;
			CAnimationPrefix cAnimationPrefix2 = default;
			int num2 = default;
			List<ResourceMappingPatch> list = default;
			HashSet<int> hashSet = default;
			int num5 = default;
			List<string> cameraShakeProfile = default;
			ResourceMappingPatch resourceMappingPatch = default;
			int num12 = default;
			RMDependency rMDependency = default;
			int num17 = default;
			HashSet<string> hashSet2 = default;
			object obj3 = default;
			bool flag4 = default;
			int num14 = default;
			List<RMDependency> dependencies = default;
			int num10 = default;
			List<int> battleItems = default;
			int num4 = default;
			int num15 = default;
			CBattleItem cBattleItem = default;
			object obj10 = default;
			List<string> effects = default;
			int num8 = default;
			int num11 = default;
			object obj12 = default;
			List<string> cutscenes = default;
			int num16 = default;
			object obj16 = default;
			object obj18 = default;
			object obj14 = default;
			HashSet<string> hashSet3 = default;
			object obj9 = default;
			object obj6 = default;
			object obj8 = default;
			List<int> skillGraphs = default;
			int num9 = default;
			string text = default;
			object obj2 = default;
			CPuppet cPuppet = default;
			List<int> puppets = default;
			int num7 = default;
			int num6 = default;
			while (true)
			{
				int num21;
				int num20;
				int num18;
				switch (num)
				{
				case 5:
					num = 11;
					break;
				case 12:
					flag3 = (byte)num22 != 0;
					num = ((ctx == null) ? 7 : 8);
					break;
				case 4:
					num21 = 0;
					goto IL_01cc;
				case 8:
					num20 = (ctx.PreBattleBonus ? 1 : 0);
					goto IL_01da;
				case 0:
					num18 = (ctx.DeferSkillAnims ? 1 : 0);
					goto IL_01be;
				case 1:
					flag5 = (byte)num19 != 0;
					num = ((ctx != null) ? 6 : 4);
					break;
				case 7:
					num20 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01da;
				case 6:
					num21 = (ctx.EffectPreloadDisabled ? 1 : 0);
					goto IL_01cc;
				default:
					if (sink.ProcessIds.Contains(characterId))
					{
						return;
					}
					num = 9;
					break;
				case 2:
					num18 = 0;
					goto IL_01be;
				case 11:
					oneCharacterResourceMapping = ((CharacterResourceMapping)(ResourceMapping.characterRM)).GetCharacterResourceMapping((characterId));
					if (oneCharacterResourceMapping == null)
					{
						return;
					}
					num = ((ctx != null) ? 0 : 2);
					break;
				case 10:
					((CAnimationPrefix)(cAnimationPrefix2)).PrepareAnimKeys();
					goto case 5;
				case 9:
				{
					sink.ProcessIds.Add(characterId);
					CAnimationPrefix cAnimationPrefix = ((TbAnimationPrefix)(((Tables)(CfgManager.tables)).TbAnimationPrefix)).GetOrDefault((characterId));
					if (cAnimationPrefix == null)
					{
						cAnimationPrefix2 = cAnimationPrefix;
						num = 5;
					}
					else
					{
						cAnimationPrefix2 = cAnimationPrefix;
						num = 10;
					}
					break;
				}
				case 3:
					{
						bool flag = (byte)num2 != 0;
						bool flag2 = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetOrDefault((characterId)) is CCharacter;
						ResourceMappingPatch preBattlePatch = oneCharacterResourceMapping.preBattlePatch;
						PooledObject<List<ResourceMappingPatch>> pooledObject = ListPool<ResourceMappingPatch>.Get(out *(List<ResourceMappingPatch>*)((UIntPtr)(&list)));
						try
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 4:
									BattleCharacterResCollector.AppendBonusScenePatches((OneCharacterResourceMapping)(oneCharacterResourceMapping), (BattleResContext)(ctx), (List<ResourceMappingPatch>)(list));
									goto IL_0256;
								case 2:
									list.Add(preBattlePatch);
									if (flag & flag2)
									{
										num = 4;
										break;
									}
									goto IL_0256;
								case 6:
									if ((int)stage != (1))
									{
										num = 1;
										break;
									}
									goto IL_02bf;
								default:
									if ((int)stage != 2)
									{
										num = 2;
										break;
									}
									goto IL_0256;
								case 1:
									list.Add(oneCharacterResourceMapping.allResPatch);
									if (flag2)
									{
										num = 3;
										break;
									}
									goto IL_02bf;
								case 3:
									BattleCharacterResCollector.AppendExtraPatches((OneCharacterResourceMapping)(oneCharacterResourceMapping), (characterId), (BattleResContext)(ctx), (List<ResourceMappingPatch>)(list));
									BattleCharacterResCollector.AppendEnemySkillPatches((OneCharacterResourceMapping)(oneCharacterResourceMapping), (List<ResourceMappingPatch>)(list));
									goto IL_02bf;
								case 5:
									{
										PooledObject<HashSet<int>> pooledObject2 = HashSetPool<int>.Get(out *(HashSet<int>*)((UIntPtr)(&hashSet)));
										try
										{
											num = 54;
											while (true)
											{
												int num13;
												object obj5;
												object obj7;
												object obj;
												object obj11;
												object obj13;
												object obj4;
												switch (num)
												{
												case 56:
													num5 = ExprUtility.Add((num5), (1));
													goto IL_0781;
												case 8:
													cameraShakeProfile = resourceMappingPatch.cameraShakeProfile;
													num12 = 0;
													goto IL_0beb;
												case 15:
													num13 = 0;
													goto IL_0cd8;
												case 45:
													if (rMDependency.dataType == 3)
													{
														goto IL_05ba;
													}
													goto IL_05f8;
												case 50:
													num = ((num17 < list.Count) ? 23 : 38);
													break;
												case 5:
													hashSet2 = (HashSet<string>)obj3;
													if (flag5)
													{
														num = 1;
														break;
													}
													goto IL_0b3a;
												case 41:
													flag4 = (byte)num14 != 0;
													sink.SkillOwners.Add(characterId);
													sink.SkillGroups.Add(resourceMappingPatch.skillGraphs);
													dependencies = resourceMappingPatch.dependencies;
													num10 = 0;
													goto IL_0a1f;
												case 36:
													battleItems = resourceMappingPatch.battleItems;
													num4 = ExprUtility.Multiply((-1691519837), (0));
													goto IL_04a0;
												case 4:
													BattleCharacterResCollector.AddRealId((BattleResSink)(sink), (num15));
													BattleCharacterResCollector.AddFsm((BattleResSink)(sink), (((CUnit)(cBattleItem)).Fsm), (count));
													BattleCharacterResCollector.CollectMapping((num15), (count), (EBattleResStage)(((byte)stage)), ((loadPresentation ? ((byte)1) : ((byte)0))) != 0, (BattleResContext)(ctx), (BattleResSink)(sink), (PreBattlePresentationAssets)(preBattleAssets));
													goto IL_0809;
												case 42:
													obj5 = obj10;
													obj7 = sink.ListDependencyRes;
													goto IL_0c82;
												case 7:
													num = ((num5 >= effects.Count) ? 8 : 52);
													break;
												case 44:
													obj = sink.ListRes;
													goto IL_0cca;
												case 49:
													sink.SkillList.Add(num8);
													num11 += 1;
													goto IL_08be;
												case 48:
													if (rMDependency.mappingType != (EResourceMappingType)(1))
													{
														num = 25;
														break;
													}
													goto IL_050d;
												case 13:
													num = ((num10 < dependencies.Count) ? 9 : 18);
													break;
												case 3:
													if (num4 >= battleItems.Count)
													{
														if (loadPresentation)
														{
															num = 11;
															break;
														}
														goto IL_0664;
													}
													num = 17;
													break;
												case 33:
													obj11 = obj12;
													obj13 = null;
													goto IL_0c62;
												case 25:
													if (rMDependency.mappingType == (EResourceMappingType)2)
													{
														goto IL_050d;
													}
													goto IL_0a2b;
												case 58:
													((HashSet<string>)(sink.Cutscenes)).Add((string)(cutscenes[num16]));
													num16 += ExprUtility.Xor((-2097817526), (-2097817525));
													goto IL_0c0f;
												case 17:
													num15 = battleItems[num4];
													cBattleItem = ((TbBattleItem)(((Tables)(CfgManager.tables)).TbBattleItem)).GetOrDefault((num15));
													if (cBattleItem != null)
													{
														if (loadPresentation)
														{
															num = 51;
															break;
														}
														goto IL_0946;
													}
													num = 16;
													break;
												case 9:
													rMDependency = dependencies[num10];
													if (!string.IsNullOrEmpty(rMDependency.path))
													{
														num = 34;
														break;
													}
													goto IL_05ba;
												case 55:
													num10 += 1;
													goto IL_0a1f;
												case 19:
													if (BattleCharacterResCollector.IsLogicDependency((RMDependency)(rMDependency)))
													{
														goto IL_053d;
													}
													goto IL_05ba;
												case 22:
													sink.Dependencies.Add(rMDependency);
													goto IL_05ba;
												case 47:
													obj4 = ((PreBattlePresentationAssets)obj16).ListRes;
													goto IL_0cae;
												case 23:
													resourceMappingPatch = list[num17];
													obj18 = ((resourceMappingPatch != preBattlePatch) ? null : preBattleAssets);
													num = 28;
													break;
												default:
													num17 = 0;
													goto IL_0434;
												case 51:
													((HashSet<string>)(hashSet2)).Add((string)(((CUnit)(cBattleItem)).Prefab));
													goto IL_0946;
												case 12:
													cutscenes = resourceMappingPatch.cutscenes;
													num16 = ExprUtility.Multiply((-1691519837), (0));
													goto IL_0c0f;
												case 27:
													num17 += 1;
													goto IL_0434;
												case 6:
													if (num16 < cutscenes.Count)
													{
														num = 58;
														break;
													}
													goto IL_0664;
												case 28:
												{
													object obj17 = obj18;
													if (obj17 == null)
													{
														obj14 = obj17;
														obj12 = obj17;
														num = 33;
													}
													else
													{
														obj14 = obj17;
														obj12 = obj17;
														num = 39;
													}
													break;
												}
												case 37:
												{
													object obj15 = obj10;
													hashSet3 = (HashSet<string>)obj9;
													if (obj15 == null)
													{
														obj16 = obj15;
														num = 43;
													}
													else
													{
														obj16 = obj15;
														num = 47;
													}
													break;
												}
												case 39:
													obj11 = obj12;
													obj13 = ((PreBattlePresentationAssets)obj14).Dependencies;
													goto IL_0c62;
												case 57:
													((HashSet<string>)(hashSet3)).Add((string)(rMDependency.path));
													goto IL_0a2b;
												case 16:
													Log.Error((string)(ZString.Format((string)("未找到元件配置, id: {0}"), (num15))));
													goto IL_0809;
												case 21:
													((HashSet<string>)(hashSet2)).Add((string)(cameraShakeProfile[num12]));
													num12 += 1;
													goto IL_0beb;
												case 30:
												{
													string text2 = PathUtil.GetResourceMappingRuntimePath((RMDependency)(rMDependency));
													sink.RmPaths.Add(text2);
													sink.RmByPath[text2] = rMDependency;
													goto IL_0a2b;
												}
												case 10:
													num13 = (((BattleCharacterResCollector.IsBonusScenePatch((OneCharacterResourceMapping)(oneCharacterResourceMapping), (BattleResContext)(ctx), (ResourceMappingPatch)(resourceMappingPatch)) ? 1 : 0) == 0) ? 1 : 0);
													goto IL_0cd8;
												case 0:
													num4 = ExprUtility.Add((num4), (1));
													goto IL_04a0;
												case 20:
													if (rMDependency.mappingType == (EResourceMappingType)3)
													{
														goto IL_067c;
													}
													num = 48;
													break;
												case 24:
													obj5 = obj6;
													obj7 = obj8;
													if (obj7 == null)
													{
														obj9 = obj7;
														obj10 = obj5;
														num = 42;
														break;
													}
													goto IL_0c82;
												case 29:
													num = ((num11 >= count) ? 35 : 49);
													break;
												case 11:
													effects = resourceMappingPatch.effects;
													num5 = 0;
													goto IL_0781;
												case 18:
													skillGraphs = resourceMappingPatch.skillGraphs;
													num9 = 0;
													goto IL_0793;
												case 53:
													if (text.Contains("Effects/"))
													{
														goto IL_09b0;
													}
													goto IL_0bd4;
												case 1:
													if (resourceMappingPatch != preBattlePatch)
													{
														num = 10;
														break;
													}
													goto IL_0b3a;
												case 40:
													if (rMDependency.mappingType != EResourceMappingType.Json)
													{
														num = 20;
														break;
													}
													goto IL_067c;
												case 26:
													num = ((num9 >= skillGraphs.Count) ? 36 : 2);
													break;
												case 52:
													text = effects[num5];
													if (flag3)
													{
														num = 32;
														break;
													}
													goto IL_0bd4;
												case 46:
													num = ((num12 >= cameraShakeProfile.Count) ? 12 : 21);
													break;
												case 43:
													obj4 = null;
													goto IL_0cae;
												case 2:
													num8 = skillGraphs[num9];
													num11 = ExprUtility.Multiply((-1691519837), (0));
													goto IL_08be;
												case 34:
													if (rMDependency.dataType != 4)
													{
														if (!loadPresentation)
														{
															num = 19;
															break;
														}
														goto IL_053d;
													}
													goto IL_05ba;
												case 31:
													((HashSet<string>)(hashSet2)).Add((string)(text));
													goto IL_09b0;
												case 35:
													((HashSet<int>)(hashSet)).Add((num8));
													num9 += 1;
													goto IL_0793;
												case 32:
													if (resourceMappingPatch != preBattlePatch)
													{
														num = 53;
														break;
													}
													goto IL_0bd4;
												case 14:
													obj = obj2;
													if (obj == null)
													{
														obj3 = obj;
														num = 44;
														break;
													}
													goto IL_0cca;
												case 38:
													{
														HashSet<int>.Enumerator enumerator = hashSet.GetEnumerator();
														try
														{
															while (true)
															{
																IL_0d24:
																num = 0;
																while (true)
																{
																	switch (num)
																	{
																	case 0:
																		if (!((HashSet<int>.Enumerator*)((nint)(&enumerator)))->MoveNext())
																		{
																			goto end_IL_0cf8;
																		}
																		num = 1;
																		continue;
																	}
																	int num3 = ((HashSet<int>.Enumerator*)((nint)(&enumerator)))->Current;
																	BattleCharacterResCollector.AddSkillCopies((BattleResSink)(sink), (string)(PathUtil.GetSkillGraphPath((num3))), (count));
																	goto IL_0d24;
																	continue;
																	end_IL_0cf8:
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
														if (loadPresentation)
														{
															num = 3;
															goto IL_0d92;
														}
														goto IL_0e47;
													}
													IL_0e47:
													num = 10;
													goto IL_0d92;
													IL_0d92:
													while (true)
													{
														switch (num)
														{
														case 11:
															((HashSet<string>)(sink.ListRes)).Add((string)(((CUnit)(cPuppet)).Prefab));
															goto IL_0eba;
														case 8:
															sink.AnimBlends.Add(PathUtil.GetAnimBlendPath((string)(oneCharacterResourceMapping.animBlend)));
															break;
														case 10:
															if ((int)stage != 2)
															{
																num = 0;
																continue;
															}
															goto IL_0f9f;
														case 5:
															if (!string.IsNullOrEmpty(oneCharacterResourceMapping.animBlend))
															{
																num = 8;
																continue;
															}
															break;
														case 12:
															if (!string.IsNullOrEmpty(((CBaseCharacter)(cPuppet)).Effect))
															{
																num = 6;
																continue;
															}
															goto IL_105e;
														case 1:
															puppets = oneCharacterResourceMapping.puppets;
															num7 = 0;
															goto IL_0fb7;
														case 13:
															num7 += 1;
															goto IL_0fb7;
														case 4:
															BattleCharacterResCollector.AddFsm((BattleResSink)(sink), (((CUnit)(cPuppet)).Fsm), (count * 3));
															if (loadPresentation)
															{
																num = 12;
																continue;
															}
															goto IL_105e;
														default:
															if ((int)stage != 2)
															{
																num = 5;
																continue;
															}
															break;
														case 2:
															num6 = puppets[num7];
															cPuppet = ((TbPuppet)(((Tables)(CfgManager.tables)).TbPuppet)).GetOrDefault((num6));
															if (cPuppet != null)
															{
																num = 9;
																continue;
															}
															goto IL_0e3b;
														case 15:
															if (num7 < puppets.Count)
															{
																num = 2;
																continue;
															}
															return;
														case 14:
															BattleCharacterResCollector.CollectMapping((num6), (count), (EBattleResStage)(((byte)stage)), ((loadPresentation ? ((byte)1) : ((byte)0))) != 0, (BattleResContext)(ctx), (BattleResSink)(sink), (PreBattlePresentationAssets)(preBattleAssets));
															goto IL_0e3b;
														case 9:
															BattleCharacterResCollector.AddRealId((BattleResSink)(sink), (num6));
															if ((int)stage != 2)
															{
																if (loadPresentation)
																{
																	num = 11;
																	continue;
																}
																goto IL_0eba;
															}
															goto IL_105e;
														case 0:
															if (!string.IsNullOrEmpty(oneCharacterResourceMapping.animMeta))
															{
																num = 7;
																continue;
															}
															goto IL_0f9f;
														case 7:
															sink.AnimMetas.Add(PathUtil.GetAnimMetaPath((string)(oneCharacterResourceMapping.animMeta)));
															goto IL_0f9f;
														case 6:
															{
																sink.EffectJsons.Add(PathUtil.GetEffectJSONPath((string)(((CBaseCharacter)(cPuppet)).Effect)));
																goto IL_105e;
															}
															IL_105e:
															num = 14;
															continue;
															IL_0e3b:
															num = 13;
															continue;
															IL_0eba:
															num = 4;
															continue;
															IL_0f9f:
															num = 1;
															continue;
															IL_0fb7:
															num = 15;
															continue;
														}
														break;
													}
													goto IL_0e47;
													IL_0664:
													num = 27;
													break;
													IL_0781:
													num = 7;
													break;
													IL_05f8:
													num = 40;
													break;
													IL_05ba:
													num = 55;
													break;
													IL_050d:
													num = 57;
													break;
													IL_08be:
													num = 29;
													break;
													IL_0bd4:
													num = 31;
													break;
													IL_09b0:
													num = 56;
													break;
													IL_0793:
													num = 26;
													break;
													IL_0cca:
													obj3 = obj;
													num = 5;
													break;
													IL_067c:
													num = 30;
													break;
													IL_0cd8:
													num14 = num13;
													num = 41;
													break;
													IL_0c82:
													obj9 = obj7;
													obj10 = obj5;
													num = 37;
													break;
													IL_0809:
													num = 0;
													break;
													IL_0434:
													num = 50;
													break;
													IL_04a0:
													num = 3;
													break;
													IL_0cae:
													obj2 = obj4;
													num = 14;
													break;
													IL_053d:
													if (flag4)
													{
														num = 45;
														break;
													}
													goto IL_05f8;
													IL_0a1f:
													num = 13;
													break;
													IL_0beb:
													num = 46;
													break;
													IL_0b3a:
													num = 15;
													break;
													IL_0946:
													num = 4;
													break;
													IL_0c0f:
													num = 6;
													break;
													IL_0a2b:
													num = 22;
													break;
													IL_0c62:
													obj8 = obj13;
													obj6 = obj11;
													num = 24;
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
									IL_0256:
									num = 6;
									break;
									IL_02bf:
									num = 5;
									break;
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
					IL_01be:
					num19 = num18;
					num = 1;
					break;
					IL_01da:
					num2 = num20;
					num = 3;
					break;
					IL_01cc:
					num22 = num21;
					num = 12;
					break;
				}
			}
		}

		private static void AppendBonusScenePatches(OneCharacterResourceMapping rm, BattleResContext ctx, List<ResourceMappingPatch> patchs)
		{
			if (ctx == null)
			{
				return;
			}
			int num = 2;
			int num2 = default;
			List<int> bonusSceneSkills = default;
			ResourceMappingPatch value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 >= bonusSceneSkills.Count)
					{
						return;
					}
					num = 4;
					continue;
				default:
					bonusSceneSkills = ctx.BonusSceneSkills;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 3:
					patchs.Add(value);
					goto IL_0037;
				case 4:
					if (rm.otherResPatch.TryGetValue(bonusSceneSkills[num2], out value))
					{
						num = 3;
						continue;
					}
					goto IL_0037;
				case 1:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						break;
					}
					IL_0037:
					num = 1;
					continue;
				}
				num = 0;
			}
		}

		private static bool IsBonusScenePatch(OneCharacterResourceMapping rm, BattleResContext ctx, ResourceMappingPatch patch)
		{
			int num = ((ctx != null) ? 0 : 7);
			int num2 = default;
			List<int> bonusSceneSkills = default;
			ResourceMappingPatch value = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += 1;
					goto IL_004b;
				case 1:
					if (rm.otherResPatch.TryGetValue(bonusSceneSkills[num2], out value))
					{
						num = 5;
						break;
					}
					goto IL_00d2;
				case 0:
					bonusSceneSkills = ctx.BonusSceneSkills;
					num2 = 0;
					goto IL_004b;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(1) != 0;
				case 3:
					num = ((num2 < bonusSceneSkills.Count) ? 1 : 6);
					break;
				case 5:
					if (value == patch)
					{
						num = 2;
						break;
					}
					goto IL_00d2;
				case 6:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_004b:
					num = 3;
					break;
					IL_00d2:
					num = 4;
					break;
				}
			}
		}

		private static void AppendExtraPatches(OneCharacterResourceMapping rm, int characterId, BattleResContext ctx, List<ResourceMappingPatch> patchs)
		{
			if (ctx == null)
			{
				return;
			}
			List<int> value = default;
			ResourceMappingPatch value3 = default;
			List<int> bonusSceneSkills = default;
			int num2 = default;
			ResourceMappingPatch value2 = default;
			int num3 = default;
			int num4 = default;
						goto __obf_state_6_default;
			__obf_state_6_8:
				if (!ctx.OtherSkills.TryGetValue(characterId, out value) || value == null)
				{
					return;
				}
				goto __obf_state_6_0;
			__obf_state_6_5:
				patchs.Add(value3);
				goto IL_0105;
			__obf_state_6_11:
				if (rm.otherResPatch.TryGetValue(bonusSceneSkills[num2], out value2))
				{
					goto __obf_state_6_3;
				}
				goto IL_0184;
			__obf_state_6_0:
				num3 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_011d;
			__obf_state_6_default:
				bonusSceneSkills = ctx.BonusSceneSkills;
				if (!ctx.PreBattleBonus)
				{
					goto __obf_state_6_7;
				}
				goto IL_0199;
			__obf_state_6_7:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_006f;
			__obf_state_6_9:
				if (rm.otherResPatch.TryGetValue(num4, out value3))
				{
					goto __obf_state_6_5;
				}
				goto IL_0105;
			__obf_state_6_6:
				num4 = value[num3];
				if (!bonusSceneSkills.Contains(num4))
				{
					goto __obf_state_6_9;
				}
				goto IL_0105;
			__obf_state_6_12:
				if (num2 < bonusSceneSkills.Count)
				{
					goto __obf_state_6_11;
				}
				goto IL_0199;
			__obf_state_6_3:
				patchs.Add(value2);
				goto IL_0184;
			__obf_state_6_10:
				if (num3 < value.Count)
				{
					goto __obf_state_6_6;
				}
				return;
			__obf_state_6_2:
				num3 += 1;
				goto IL_011d;
			__obf_state_6_1:
				{
					num2 = ExprUtility.Add((num2), (1));
					goto IL_006f;
				}
			IL_0184:
				goto __obf_state_6_1;
			IL_006f:
				goto __obf_state_6_12;
			IL_0105:
				goto __obf_state_6_2;
			IL_0199:
				goto __obf_state_6_8;
			IL_011d:
				goto __obf_state_6_10;


		}

		private static void AppendEnemySkillPatches(OneCharacterResourceMapping rm, List<ResourceMappingPatch> patchs)
		{
			int num2 = default;
			ResourceMappingPatch value = default;
			List<int> enemySkillGraphs = default;
						goto __obf_state_7_default;
			__obf_state_7_2:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_004a;
			__obf_state_7_3:
				if (!patchs.Contains(value))
				{
					goto __obf_state_7_4;
				}
				goto IL_0052;
			__obf_state_7_default:
				enemySkillGraphs = rm.allResPatch.enemySkillGraphs;
				num2 = 0;
				goto IL_004a;
			__obf_state_7_5:
				if (rm.otherResPatch.TryGetValue(enemySkillGraphs[num2], out value))
				{
					goto __obf_state_7_3;
				}
				goto IL_0052;
			__obf_state_7_4:
				patchs.Add(value);
				goto IL_0052;
			__obf_state_7_0:
				{
					if (num2 < enemySkillGraphs.Count)
					{
						goto __obf_state_7_5;
					}
					return;
				}
			IL_0052:
				goto __obf_state_7_2;
			IL_004a:
				goto __obf_state_7_0;


		}

		private static void AppendDirectRefs(List<int> ids, EGraphType type, HashSet<int> macroSet, HashSet<string> refTimelineSet)
		{
			if (ids == null)
			{
				return;
			}
			int num = 0;
			List<string> refTimeline = default;
			OneGraphResourceMapping oneGraphResourceMapping = default;
			int num2 = default;
			int num4 = default;
			List<int> refMacro = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					refTimeline = oneGraphResourceMapping.refTimeline;
					num2 = 0;
					goto IL_0171;
				case 5:
					if (num2 >= refTimeline.Count)
					{
						goto IL_008a;
					}
					num = 3;
					break;
				default:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0165;
				case 7:
					refMacro = oneGraphResourceMapping.refMacro;
					num3 = 0;
					goto IL_0081;
				case 9:
					oneGraphResourceMapping = ((CharacterResourceMapping)(ResourceMapping.characterRM)).GetGraphResourceMapping((EGraphType)((int)type), (ids[num4]));
					if (oneGraphResourceMapping != null)
					{
						num = 7;
						break;
					}
					goto IL_008a;
				case 1:
					num4 = ExprUtility.Add((num4), (1));
					goto IL_0165;
				case 6:
					((HashSet<int>)(macroSet)).Add((refMacro[num3]));
					num3 += 1;
					goto IL_0081;
				case 2:
					if (num4 < ids.Count)
					{
						num = 9;
						break;
					}
					return;
				case 4:
					num = ((num3 < refMacro.Count) ? 6 : 8);
					break;
				case 3:
					{
						((HashSet<string>)(refTimelineSet)).Add((string)(refTimeline[num2]));
						num2 += 1;
						goto IL_0171;
					}
					IL_008a:
					num = 1;
					break;
					IL_0171:
					num = 5;
					break;
					IL_0081:
					num = 4;
					break;
					IL_0165:
					num = 2;
					break;
				}
			}
		}

		private static bool IsLogicDependency(RMDependency dependency)
		{
						goto __obf_state_8_default;
			__obf_state_8_0:
				return (byte)(0) != 0;
			__obf_state_8_3:
				if (dependency.mappingType != (EResourceMappingType)3)
				{
					goto __obf_state_8_0;
				}
				goto IL_0053;
			__obf_state_8_default:
				if (dependency.mappingType != EResourceMappingType.Json)
				{
					goto __obf_state_8_3;
				}
				goto IL_0053;
			__obf_state_8_2:
				{
					return ((dependency.dataType == 2) ? 1 : 0) == 0;
				}
			IL_0053:
				goto __obf_state_8_2;


		}

		private static void AddFsm(BattleResSink sink, int fsmId, int count)
		{
			FSMLoadingData fSMLoadingData = new FSMLoadingData
			{
				FsmId = fsmId,
				Count = count
			};
			sink.FsmList.Add(fSMLoadingData);
			sink.FsmByPath[PathUtil.GetFSMPath((fsmId))] = fSMLoadingData;
		}

		private static void AddRealId(BattleResSink sink, int id)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!sink.RealCharacterIdList.Contains(id))
					{
						break;
					}
					return;
				case 0:
					sink.RealCharacterIdList.Add(id);
					return;
				}
				num = 0;
			}
		}

		private static void AddSkillCopies(BattleResSink sink, string path, int count)
		{
			int num = 3;
			int value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (count <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 0;
					break;
				default:
					if (string.IsNullOrEmpty(path))
					{
						return;
					}
					num = 2;
					break;
				case 0:
					num = ((!sink.SkillCopies.TryGetValue(path, out value)) ? 4 : 1);
					break;
				case 1:
					sink.SkillCopies[path] = value + count;
					return;
				case 4:
					sink.SkillCopies[path] = count;
					return;
				}
			}
		}
	}
}
