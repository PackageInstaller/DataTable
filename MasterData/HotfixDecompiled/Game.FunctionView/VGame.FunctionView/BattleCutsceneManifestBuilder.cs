namespace VGame.FunctionView
{
	public static class BattleCutsceneManifestBuilder
	{
		[StaticField]
		private static readonly Dictionary<System.Type, FieldInfo> AnimKeyFields = new Dictionary<System.Type, FieldInfo>();

		public static void CollectPrerequisites(Cutscene template, List<string> output)
		{
			((Cutscene)(template)).GetManifestConfigDependencies((List<string>)(output));
		}

		public unsafe static CutsceneResourceManifest Build(Cutscene template)
		{
			switch (0)
			{
			default:
			{
				List<string> list = default;
				VGame.Core.Pool.PooledObject<List<string>> pooledObject = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list)));
				try
				{
					switch (0)
					{
					default:
					{
						CutsceneResourceManifest cutsceneResourceManifest = ((Cutscene)(template)).GetResourceManifest((List<string>)(list), (List<Func<ETTask>>)(null));
						HashSet<string> hashSet = default;
						VGame.Core.Pool.PooledObject<HashSet<string>> pooledObject2 = VGame.Core.Pool.HashSetPool<string>.Get(out *(HashSet<string>*)((UIntPtr)(&hashSet)));
						try
						{
							switch (0)
							{
							default:
							{
								HashSet<string> hashSet2 = default;
								VGame.Core.Pool.PooledObject<HashSet<string>> pooledObject3 = VGame.Core.Pool.HashSetPool<string>.Get(out *(HashSet<string>*)((UIntPtr)(&hashSet2)));
								try
								{
									switch (0)
									{
									default:
									{
										HashSet<Cutscene> hashSet3 = default;
										VGame.Core.Pool.PooledObject<HashSet<Cutscene>> pooledObject4 = VGame.Core.Pool.HashSetPool<Cutscene>.Get(out *(HashSet<Cutscene>*)((UIntPtr)(&hashSet3)));
										try
										{
											switch (0)
											{
											default:
												BattleCutsceneManifestBuilder.CollectClipResources((Cutscene)(template), (HashSet<Cutscene>)(hashSet3), (HashSet<string>)(hashSet), (HashSet<string>)(hashSet2));
												BattleCutsceneManifestBuilder.PromoteBaseline((CutsceneResourceManifest)(cutsceneResourceManifest), (HashSet<string>)(hashSet), (HashSet<string>)(hashSet2));
												return BattleCutsceneManifestBuilder.ToRuntimeManifest((CutsceneResourceManifest)(cutsceneResourceManifest));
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
			}
		}

		private unsafe static void PromoteBaseline(CutsceneResourceManifest manifest, HashSet<string> animKeys, HashSet<string> defer)
		{
			switch (0)
			{
			default:
			{
				List<int> list = default;
				VGame.Core.Pool.PooledObject<List<int>> pooledObject = VGame.Core.Pool.ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&list)));
				try
				{
					switch (0)
					{
					default:
					{
						using (IEnumerator<KeyValuePair<int, CutsceneResourceSegment>> enumerator = ((CutsceneResourceManifest)(manifest)).Segments.GetEnumerator())
						{
							while (true)
							{
								IL_008b:
								int num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_0062;
									}
									KeyValuePair<int, CutsceneResourceSegment> current = enumerator.Current;
									list.Add(current.Key);
									goto IL_008b;
									continue;
									end_IL_0062:
									break;
								}
								break;
							}
						}
						switch (0)
						{
						default:
						{
							List<string> list2 = default;
							VGame.Core.Pool.PooledObject<List<string>> pooledObject2 = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list2)));
							try
							{
								int num = 1;
								int num3 = default;
								CutsceneResourceSegment cutsceneResourceSegment = default;
								string text2 = default;
								int num2 = default;
								while (true)
								{
									HashSet<string>.Enumerator enumerator2;
									switch (num)
									{
									case 3:
										if (((CutsceneResourceManifest)(manifest)).TryGetSegment((list[num3]), out *(CutsceneResourceSegment*)((UIntPtr)(&cutsceneResourceSegment))))
										{
											num = 2;
											break;
										}
										goto IL_0268;
									case 2:
										if (((CutsceneResourceSegment)(cutsceneResourceSegment)).Resources != null)
										{
											num = 0;
											break;
										}
										goto IL_0268;
									default:
										num3 = 0;
										goto IL_025f;
									case 0:
										{
											list2.Clear();
											enumerator2 = ((CutsceneResourceSegment)(cutsceneResourceSegment)).Resources.GetEnumerator();
											try
											{
												while (true)
												{
													IL_01d1:
													num = 1;
													while (true)
													{
														switch (num)
														{
														case 1:
															if (!((HashSet<string>.Enumerator*)((nint)(&enumerator2)))->MoveNext())
															{
																goto end_IL_018d;
															}
															num = 0;
															continue;
														}
														string item = ((HashSet<string>.Enumerator*)((nint)(&enumerator2)))->Current;
														list2.Add(item);
														goto IL_01d1;
														continue;
														end_IL_018d:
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
											goto IL_020e;
										}
										IL_020e:
										while (true)
										{
											switch (num)
											{
											case 1:
												((CutsceneResourceManifest)(manifest)).AddBaselineResource((string)(text2));
												goto IL_0291;
											case 5:
												break;
											case 3:
												if (!((HashSet<string>)(animKeys)).Contains((string)(text2)))
												{
													goto IL_0291;
												}
												goto IL_029d;
											case 0:
												num2 += 1;
												goto IL_0306;
											case 8:
												goto end_IL_020e;
											case 4:
												text2 = list2[num2];
												if (((HashSet<string>)(defer)).Contains((string)(text2)))
												{
													num = 3;
													continue;
												}
												goto IL_029d;
											default:
												num2 = 0;
												goto IL_0306;
											case 7:
												goto IL_031e;
											case 6:
												{
													enumerator2 = animKeys.GetEnumerator();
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
																	if (((HashSet<string>.Enumerator*)((nint)(&enumerator2)))->MoveNext())
																	{
																		num = 1;
																		continue;
																	}
																	return;
																}
																break;
															}
															string text = ((HashSet<string>.Enumerator*)((nint)(&enumerator2)))->Current;
															((CutsceneResourceManifest)(manifest)).AddBaselineResource((string)(text));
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
												IL_0291:
												num = 0;
												continue;
												IL_0306:
												num = 7;
												continue;
												IL_029d:
												num = 1;
												continue;
											}
											if (num3 >= list.Count)
											{
												num = 6;
												continue;
											}
											goto IL_0159;
											IL_031e:
											if (num2 < list2.Count)
											{
												num = 4;
												continue;
											}
											goto IL_0268;
											continue;
											end_IL_020e:
											break;
										}
										num3 += 1;
										goto IL_025f;
										IL_0159:
										num = 3;
										break;
										IL_025f:
										num = 5;
										goto IL_020e;
										IL_0268:
										num = 8;
										goto IL_020e;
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
			}
		}

		private static void CollectClipResources(Cutscene source, HashSet<Cutscene> visited, HashSet<string> animKeys, HashSet<string> defer)
		{
			int num = 2;
			CutsceneGroup current = default;
			CharacterActorGroup characterActorGroup = default;
			PrefabActorGroup prefabActorGroup = default;
			CutsceneTrack current2 = default;
			string text = default;
			SubCutscene subCutscene = default;
			Slate.ActionClip current3 = default;
			LoadEffectClip loadEffectClip = default;
			CutsceneEffectClip cutsceneEffectClip = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(source) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				case 1:
					if (source.groups == null)
					{
						return;
					}
					num = 0;
					break;
				case 0:
					if (!((HashSet<Cutscene>)(visited)).Add((Cutscene)(source)))
					{
						return;
					}
					num = 3;
					break;
				case 3:
				{
					List<CutsceneGroup>.Enumerator enumerator = source.groups.GetEnumerator();
					try
					{
						while (true)
						{
							switch (0)
							{
							}
							if (!enumerator.MoveNext())
							{
								return;
							}
							num = 9;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
									{
										num = 6;
										continue;
									}
									break;
								case 5:
									characterActorGroup = current as CharacterActorGroup;
									num = (((object)characterActorGroup == null) ? 10 : 2);
									continue;
								case 6:
									if (((CutsceneGroup)(current)).isActive)
									{
										num = 5;
										continue;
									}
									break;
								case 7:
									BattleCutsceneManifestBuilder.AddPrefabGroup((PrefabActorGroup)(prefabActorGroup), (HashSet<string>)(defer));
									goto IL_00ec;
								case 0:
									((HashSet<string>)(defer)).Add((string)(characterActorGroup.SceneCharactorPath));
									goto IL_01a3;
								case 8:
									if (((CutsceneGroup)(current)).tracks != null)
									{
										num = 4;
										continue;
									}
									break;
								case 10:
									prefabActorGroup = current as PrefabActorGroup;
									if ((object)prefabActorGroup != null)
									{
										num = 7;
										continue;
									}
									goto IL_00ec;
								case 3:
									if (!((CharacterActorGroup)(characterActorGroup)).IsSceneProp)
									{
										num = 1;
										continue;
									}
									goto IL_00ec;
								case 2:
									if (!string.IsNullOrEmpty(characterActorGroup.SceneCharactorPath))
									{
										num = 0;
										continue;
									}
									goto IL_01a3;
								case 1:
									BattleCutsceneManifestBuilder.AddCharacterPrefab((characterActorGroup.CharacterID), (HashSet<string>)(defer));
									goto IL_00ec;
								case 4:
									{
										List<CutsceneTrack>.Enumerator enumerator2 = ((CutsceneGroup)(current)).tracks.GetEnumerator();
										try
										{
											while (true)
											{
												switch (0)
												{
												default:
													if (!enumerator2.MoveNext())
													{
														break;
													}
													num = 0;
													while (true)
													{
														switch (num)
														{
														case 1:
															if (((CutsceneTrack)(current2)).isTrackActive)
															{
																num = 3;
																continue;
															}
															break;
														case 3:
															if (((CutsceneTrack)(current2)).clips != null)
															{
																num = 2;
																continue;
															}
															break;
														default:
															current2 = enumerator2.Current;
															if (!(UnityEngine.Object)(current2) == (UnityEngine.Object)(null))
															{
																num = 1;
																continue;
															}
															break;
														case 2:
														{
															List<Slate.ActionClip>.Enumerator enumerator3 = ((CutsceneTrack)(current2)).clips.GetEnumerator();
															try
															{
																while (true)
																{
																	IL_046e:
																	num = 9;
																	while (true)
																	{
																		switch (num)
																		{
																		case 12:
																			((HashSet<string>)(animKeys)).Add((string)(text));
																			goto IL_0486;
																		case 11:
																			BattleCutsceneManifestBuilder.CollectClipResources((Cutscene)(subCutscene.subCutscene), (HashSet<Cutscene>)(visited), (HashSet<string>)(animKeys), (HashSet<string>)(defer));
																			break;
																		case 8:
																			text = BattleCutsceneManifestBuilder.ReadAnimationKey((current3));
																			if (!string.IsNullOrEmpty(text))
																			{
																				num = 12;
																				continue;
																			}
																			goto IL_0486;
																		case 5:
																			subCutscene = current3 as SubCutscene;
																			if ((object)subCutscene != null)
																			{
																				num = 0;
																				continue;
																			}
																			break;
																		case 6:
																			if (((Behaviour)(current3)).enabled)
																			{
																				num = 8;
																				continue;
																			}
																			break;
																		case 0:
																			if ((UnityEngine.Object)(subCutscene.subCutscene) != (UnityEngine.Object)(null))
																			{
																				num = 11;
																				continue;
																			}
																			break;
																		case 3:
																			if (!string.IsNullOrEmpty(loadEffectClip.EffectPath))
																			{
																				num = 4;
																				continue;
																			}
																			goto IL_02f7;
																		case 4:
																			((HashSet<string>)(defer)).Add((string)(loadEffectClip.EffectPath));
																			goto IL_02f7;
																		case 9:
																			if (enumerator3.MoveNext())
																			{
																				num = 1;
																				continue;
																			}
																			goto end_IL_02b7;
																		case 2:
																			loadEffectClip = current3 as LoadEffectClip;
																			if ((object)loadEffectClip != null)
																			{
																				num = 3;
																				continue;
																			}
																			goto IL_02f7;
																		case 7:
																			cutsceneEffectClip = current3 as CutsceneEffectClip;
																			num = (((object)cutsceneEffectClip == null) ? 2 : 10);
																			continue;
																		default:
																			current3 = enumerator3.Current;
																			if (!(UnityEngine.Object)(current3) == (UnityEngine.Object)(null))
																			{
																				num = 6;
																				continue;
																			}
																			break;
																		case 10:
																			{
																				BattleCutsceneManifestBuilder.AddEffectPrefabs((CutsceneEffectClip)(cutsceneEffectClip), (HashSet<string>)(defer));
																				goto IL_02f7;
																			}
																			IL_0486:
																			num = 7;
																			continue;
																			IL_02f7:
																			num = 5;
																			continue;
																		}
																		goto IL_046e;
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
																	((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
																	break;
																}
															}
															break;
														}
														}
														break;
													}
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
												((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
										break;
									}
									IL_00ec:
									num = 8;
									continue;
									IL_01a3:
									num = 3;
									continue;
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
		}

		private static void AddCharacterPrefab(int characterId, HashSet<string> defer)
		{
			CUnit value = default;
						goto __obf_state_276_default;
			__obf_state_276_0:
				if (((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).DataMap.TryGetValue(characterId, out value) && value != null)
				{
					goto __obf_state_276_4;
				}
				return;
			__obf_state_276_1:
				((HashSet<string>)(defer)).Add((string)(((CUnit)(value)).Prefab));
				return;
			__obf_state_276_4:
				if (!string.IsNullOrEmpty(((CUnit)(value)).Prefab))
				{
					goto __obf_state_276_1;
				}
				return;
			__obf_state_276_default:
				if (characterId <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_276_2;
			__obf_state_276_2:
				if (CfgManager.tables == null)
				{
					return;
				}
				goto __obf_state_276_0;


		}

		private static void AddPrefabGroup(PrefabActorGroup group, HashSet<string> defer)
		{
			int num3 = default;
			PrefabActorGroup.CamTemplateConditionedActor camTemplateConditionedActor = default;
			int num2 = default;
			int num4 = default;
						goto __obf_state_277_default;
			__obf_state_277_18:
				if (group.CamTemplateConditionActors == null)
				{
					return;
				}
				goto __obf_state_277_7;
			__obf_state_277_14:
				((HashSet<string>)(defer)).Add((string)(group.ResKey));
				goto IL_01ea;
			__obf_state_277_19:
				num3 += 1;
				goto IL_00b4;
			__obf_state_277_11:
				if (camTemplateConditionedActor.ConditionActors != null)
				{
					goto __obf_state_277_5;
				}
				goto IL_014a;
			__obf_state_277_6:
				if (!string.IsNullOrEmpty(group.ConditionActors[num3].ResKey))
				{
					goto __obf_state_277_15;
				}
				goto IL_007c;
			__obf_state_277_7:
				num2 = 0;
				goto IL_00da;
			__obf_state_277_default:
				if (!string.IsNullOrEmpty(group.ResKey))
				{
					goto __obf_state_277_14;
				}
				goto IL_01ea;
			__obf_state_277_4:
				if (group.ConditionActors != null)
				{
					goto __obf_state_277_16;
				}
				goto IL_019e;
			__obf_state_277_3:
				camTemplateConditionedActor = group.CamTemplateConditionActors[num2];
				if (!string.IsNullOrEmpty(camTemplateConditionedActor.ResKey))
				{
					goto __obf_state_277_12;
				}
				goto IL_01d2;
			__obf_state_277_1:
				num4 += 1;
				goto IL_022f;
			__obf_state_277_13:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00da;
			__obf_state_277_5:
				num4 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_022f;
			__obf_state_277_0:
				if (num4 < camTemplateConditionedActor.ConditionActors.Count)
				{
					goto __obf_state_277_2;
				}
				goto IL_014a;
			__obf_state_277_10:
				((HashSet<string>)(defer)).Add((string)(camTemplateConditionedActor.ConditionActors[num4].ResKey));
				goto IL_012c;
			__obf_state_277_2:
				if (!string.IsNullOrEmpty(camTemplateConditionedActor.ConditionActors[num4].ResKey))
				{
					goto __obf_state_277_10;
				}
				goto IL_012c;
			__obf_state_277_12:
				((HashSet<string>)(defer)).Add((string)(camTemplateConditionedActor.ResKey));
				goto IL_01d2;
			__obf_state_277_15:
				((HashSet<string>)(defer)).Add((string)(group.ConditionActors[num3].ResKey));
				goto IL_007c;
			__obf_state_277_16:
				num3 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00b4;
			__obf_state_277_8:
				if (num3 < group.ConditionActors.Count)
				{
					goto __obf_state_277_6;
				}
				goto IL_019e;
			__obf_state_277_9:
				{
					if (num2 < group.CamTemplateConditionActors.Count)
					{
						goto __obf_state_277_3;
					}
					return;
				}
			IL_007c:
				goto __obf_state_277_19;
			IL_012c:
				goto __obf_state_277_1;
			IL_014a:
				goto __obf_state_277_13;
			IL_022f:
				goto __obf_state_277_0;
			IL_01d2:
				goto __obf_state_277_11;
			IL_00b4:
				goto __obf_state_277_8;
			IL_019e:
				goto __obf_state_277_18;
			IL_00da:
				goto __obf_state_277_9;
			IL_01ea:
				goto __obf_state_277_4;


		}

		private static void AddEffectPrefabs(CutsceneEffectClip clip, HashSet<string> defer)
		{
			int num3 = default;
			List<CutsceneEffectClipData> effectClipDatas = default;
			CutsceneEffectInfo cutsceneEffectInfo = default;
			int num2 = default;
						goto __obf_state_278_default;
			__obf_state_278_3:
				num3 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0166;
			__obf_state_278_5:
				effectClipDatas = cutsceneEffectInfo.groups[num3].effectClipDatas;
				if (effectClipDatas != null)
				{
					goto __obf_state_278_4;
				}
				goto IL_01a0;
			__obf_state_278_8:
				if (num3 >= cutsceneEffectInfo.groups.Count)
				{
					return;
				}
				goto __obf_state_278_5;
			__obf_state_278_2:
				if (cutsceneEffectInfo.groups == null)
				{
					return;
				}
				goto __obf_state_278_1;
			__obf_state_278_9:
				{
					string text = PathUtil.GetCutsceneEffectJSONPath((string)(((CutsceneEffectClip)(clip)).dataPath));
					TraceRt.ViewEnter((ExprUtility.Add((661920676), (-460238809))));
					CutsceneEffectInfo cutsceneEffectInfo2 = GameCfgDataCache.Load<CutsceneEffectInfo>((string)(text));
					TraceRt.ViewExit();
					cutsceneEffectInfo = cutsceneEffectInfo2;
					if (cutsceneEffectInfo == null)
					{
						return;
					}
					goto __obf_state_278_2;
				}
			__obf_state_278_default:
				if (string.IsNullOrEmpty(((CutsceneEffectClip)(clip)).dataPath))
				{
					return;
				}
				goto __obf_state_278_9;
			__obf_state_278_4:
				num2 = 0;
				goto IL_0143;
			__obf_state_278_1:
				num3 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0166;
			__obf_state_278_6:
				if (num2 >= effectClipDatas.Count)
				{
					goto IL_01a0;
				}
				goto __obf_state_278_0;
			__obf_state_278_0:
				{
					BattleCutsceneManifestBuilder.AddEffectPrefab((CutsceneEffectClipData)(effectClipDatas[num2]), (HashSet<string>)(defer));
					num2 += 1;
					goto IL_0143;
				}
			IL_0143:
				goto __obf_state_278_6;
			IL_0166:
				goto __obf_state_278_8;
			IL_01a0:
				goto __obf_state_278_3;


		}

		private static void AddEffectPrefab(CutsceneEffectClipData clip, HashSet<string> defer)
		{
			if (clip == null)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!string.IsNullOrEmpty(clip.addressablePath))
					{
						break;
					}
					return;
				case 1:
					((HashSet<string>)(defer)).Add((string)(clip.addressablePath));
					return;
				}
				num = 1;
			}
		}

		private static string ReadAnimationKey(object clip)
		{
			FieldInfo value = default;
			System.Type type2 = default;
						goto __obf_state_279_default;
			__obf_state_279_0:
				if (value.FieldType != typeof(string))
				{
					value = null;
				}
				goto IL_008d;
			__obf_state_279_default:
				type2 = clip.GetType();
				if (!AnimKeyFields.TryGetValue(type2, out value))
				{
					goto __obf_state_279_5;
				}
				goto IL_0026;
			__obf_state_279_1:
				AnimKeyFields[type2] = value;
				goto IL_0026;
			__obf_state_279_4:
				return value.GetValue(clip) as string;
			__obf_state_279_3:
				if (!(value == null))
				{
					goto __obf_state_279_4;
				}
				return null;
			__obf_state_279_5:
				{
					value = type2.GetField("animationKey", (BindingFlags)ExprUtility.Multiply((-875938825), (1760768908)));
					if (value != null)
					{
						goto __obf_state_279_0;
					}
					goto IL_008d;
				}
			IL_008d:
				goto __obf_state_279_1;
			IL_0026:
				goto __obf_state_279_3;


		}

		private unsafe static CutsceneResourceManifest ToRuntimeManifest(CutsceneResourceManifest source)
		{
			switch (0)
			{
			default:
			{
				CutsceneResourceManifest cutsceneResourceManifest = new CutsceneResourceManifest();
				HashSet<string>.Enumerator enumerator = ((CutsceneResourceManifest)(source)).BaselineResources.GetEnumerator();
				try
				{
					string text = default;
					while (true)
					{
						IL_0066:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_003d;
							default:
								text = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
								if (BattleCutsceneManifestBuilder.IncludeInScope((string)(text)))
								{
									num = 1;
									continue;
								}
								break;
							case 1:
								((CutsceneResourceManifest)(cutsceneResourceManifest)).AddBaselineResource((string)(text));
								break;
							}
							goto IL_0066;
							continue;
							end_IL_003d:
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
					List<int> list = default;
					VGame.Core.Pool.PooledObject<List<int>> pooledObject = VGame.Core.Pool.ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&list)));
					try
					{
						switch (0)
						{
						default:
						{
							int num;
							using (IEnumerator<KeyValuePair<int, CutsceneResourceSegment>> enumerator2 = ((CutsceneResourceManifest)(source)).Segments.GetEnumerator())
							{
								while (true)
								{
									IL_0178:
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 1:
											if (enumerator2.MoveNext())
											{
												num = 0;
												continue;
											}
											goto end_IL_013b;
										}
										KeyValuePair<int, CutsceneResourceSegment> current = enumerator2.Current;
										list.Add(current.Key);
										goto IL_0178;
										continue;
										end_IL_013b:
										break;
									}
									break;
								}
							}
							num = 0;
							int num2 = default;
							CutsceneResourceSegment cutsceneResourceSegment = default;
							List<string> list2 = default;
							string text2 = default;
							while (true)
							{
								switch (num)
								{
								default:
									num2 = 0;
									goto IL_03d4;
								case 1:
									if (((CutsceneResourceManifest)(source)).TryGetSegment((list[num2]), out *(CutsceneResourceSegment*)((UIntPtr)(&cutsceneResourceSegment))))
									{
										num = 2;
										break;
									}
									goto IL_03a7;
								case 2:
									if (((CutsceneResourceSegment)(cutsceneResourceSegment)).Resources != null)
									{
										num = 3;
										break;
									}
									goto IL_03a7;
								case 3:
									{
										VGame.Core.Pool.PooledObject<List<string>> pooledObject2 = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list2)));
										try
										{
											switch (0)
											{
											default:
												enumerator = ((CutsceneResourceSegment)(cutsceneResourceSegment)).Resources.GetEnumerator();
												try
												{
													while (true)
													{
														IL_0275:
														num = 1;
														while (true)
														{
															switch (num)
															{
															case 1:
																if (((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
																{
																	num = 0;
																	continue;
																}
																goto end_IL_0260;
															case 2:
																list2.Add(text2);
																break;
															default:
																text2 = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
																if (BattleCutsceneManifestBuilder.IncludeInScope((string)(text2)))
																{
																	num = 2;
																	continue;
																}
																break;
															}
															goto IL_0275;
															continue;
															end_IL_0260:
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
												num = 0;
												while (true)
												{
													switch (num)
													{
													case 1:
														((CutsceneResourceManifest)(cutsceneResourceManifest)).AddSegment((list[num2]), (IList<string>)(list2));
														break;
													default:
														if (list2.Count > 0)
														{
															num = 1;
															continue;
														}
														break;
													}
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
												((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
										goto IL_03a7;
									}
									IL_0383:
									while (true)
									{
										switch (num)
										{
										case 0:
											break;
										default:
											goto end_IL_0383;
										case 1:
										{
											HashSet<int>.Enumerator enumerator3 = ((CutsceneResourceManifest)(source)).PooledCharacterIds.GetEnumerator();
											try
											{
												while (true)
												{
													IL_0419:
													num = 0;
													while (true)
													{
														switch (num)
														{
														case 0:
															if (!((HashSet<int>.Enumerator*)((nint)(&enumerator3)))->MoveNext())
															{
																goto end_IL_03f8;
															}
															num = 1;
															continue;
														}
														int num3 = ((HashSet<int>.Enumerator*)((nint)(&enumerator3)))->Current;
														((CutsceneResourceManifest)(cutsceneResourceManifest)).AddPooledCharacterId((num3));
														goto IL_0419;
														continue;
														end_IL_03f8:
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
											return 0 switch
											{
												_ => cutsceneResourceManifest, 
											};
										}
										}
										if (num2 >= list.Count)
										{
											num = 1;
											continue;
										}
										goto IL_01b5;
										continue;
										end_IL_0383:
										break;
									}
									num2 = ExprUtility.Add((num2), (1));
									goto IL_03d4;
									IL_01b5:
									num = 1;
									break;
									IL_03a7:
									num = 2;
									goto IL_0383;
									IL_03d4:
									num = 0;
									goto IL_0383;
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
				}
			}
			}
		}

		private static bool IncludeInScope(string path)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return SerializedPrefabMap.GetSerializeFileInfoByName((string)(path)).FileIndex == -1;
				case 2:
					return (byte)(0) != 0;
				}
				num = (string.IsNullOrEmpty(path) ? 2 : 1);
			}
		}
	}
}
