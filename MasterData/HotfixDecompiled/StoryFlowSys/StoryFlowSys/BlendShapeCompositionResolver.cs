namespace StoryFlowSys
{
	public static class BlendShapeCompositionResolver
	{
		public struct AdditiveBsState
		{
			public float lastWritten;

			public float lastOwn;

			public float velocity;
		}

		public class AdditiveReleaseSmoothing
		{
			public float smoothTime;

			public float deltaTime;

			public float maxResidual;
		}

		private static readonly HashSet<string> s_warnedKeys = new HashSet<string>();

		private static readonly List<SkinnedMeshRenderer> s_validatedSet = new List<SkinnedMeshRenderer>();

		private static readonly List<SkinnedMeshRenderer> s_validateBuffer = new List<SkinnedMeshRenderer>();

		private static readonly HashSet<string> s_missingTargetKeys = new HashSet<string>();

		private static readonly List<SkinnedMeshRenderer> s_versionRendererBuffer = new List<SkinnedMeshRenderer>();

		private static readonly Dictionary<string, float> s_additiveVowel = new Dictionary<string, float>();

		private static readonly Dictionary<string, float> s_additiveClose = new Dictionary<string, float>();

		private static readonly HashSet<string> s_additiveNames = new HashSet<string>();

		private static readonly List<(SkinnedMeshRenderer, string)> s_additiveStaleKeys = new List<(SkinnedMeshRenderer, string)>();

		public static void ResetValidationCache()
		{
			((HashSet<string>)(s_warnedKeys)).Clear();
			s_validatedSet.Clear();
		}

		private static void WarnOnce(string key, string message)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((HashSet<string>)(s_warnedKeys)).Add((string)(key)))
					{
						return;
					}
					break;
				case 1:
					StoryDebug.LogWarning((string)(message), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				num = 1;
			}
		}

		private unsafe static void ValidateTargetsOnce(BlendShapeCompositionConfig config, IList<SkinnedMeshRenderer> renderers)
		{
			if (renderers == null)
			{
				return;
			}
			HashSet<string> hashSet = default;
			int num2 = default;
			SkinnedMeshRenderer skinnedMeshRenderer = default;
			string text = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if ((UnityEngine.Object)(config) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					break;
				case 3:
					if (((HashSet<string>)(hashSet)).Count != 0)
					{
						num = 0;
						break;
					}
					return;
				case 2:
					if (BlendShapeCompositionResolver.IsCachedSet((IList<SkinnedMeshRenderer>)(renderers)))
					{
						return;
					}
					num = 5;
					break;
				case 5:
					BlendShapeCompositionResolver.CacheSet((IList<SkinnedMeshRenderer>)(renderers));
					hashSet = ((BlendShapeCompositionConfig)(config)).CollectLipSyncBaseBSNames();
					if (hashSet != null)
					{
						num = 3;
						break;
					}
					return;
				default:
					if (renderers.Count == 0)
					{
						return;
					}
					num = 4;
					break;
				case 0:
				{
					List<string> list = new List<string>();
					HashSet<string>.Enumerator enumerator = hashSet.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0199:
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 0:
									num2 += 1;
									goto IL_0215;
								case 5:
									if (BlendShapeBridge.HasShape((SkinnedMeshRenderer)(skinnedMeshRenderer), (string)(text)))
									{
										num = 4;
										continue;
									}
									goto IL_018d;
								case 1:
									skinnedMeshRenderer = renderers[num2];
									if (!(UnityEngine.Object)(skinnedMeshRenderer) == (UnityEngine.Object)(null))
									{
										num = 5;
										continue;
									}
									goto IL_018d;
								default:
									text = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
									if (!string.IsNullOrEmpty(text))
									{
										num = 8;
										continue;
									}
									break;
								case 2:
									list.Add(text);
									break;
								case 7:
									if (num2 >= renderers.Count)
									{
										goto IL_0187;
									}
									num = 1;
									continue;
								case 8:
									flag = (byte)(0) != 0;
									num2 = 0;
									goto IL_0215;
								case 3:
									if (((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										num = 6;
										continue;
									}
									goto end_IL_00de;
								case 4:
									{
										flag = (byte)(1) != 0;
										goto IL_0187;
									}
									IL_0187:
									if (!flag)
									{
										num = 2;
										continue;
									}
									break;
									IL_0215:
									num = 7;
									continue;
									IL_018d:
									num = 0;
									continue;
								}
								goto IL_0199;
								continue;
								end_IL_00de:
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
									goto __obf_state_1_1;
					__obf_state_1_default:
						if (list.Count > ExprUtility.Multiply((-1691519837), (0)))
						{
							goto __obf_state_1_1;
						}
						return;
					__obf_state_1_1:
						list.Sort(string.CompareOrdinal);
						if (((HashSet<string>)(s_missingTargetKeys)).Add((string)(StoryFlowStringUtility.Join((string)(","), (IEnumerable<string>)(list)))))
						{
							goto __obf_state_1_2;
						}
						return;
					__obf_state_1_2:
						StoryDebug.LogWarning((string)(StoryFlowStringUtility.Format((string)("[BSComposition] 配置映射出的 {0} 个基础 BS 在所有目标 SMR 上都不存在，这些权重写入会被丢弃：{1}"), (list.Count), (string)(StoryFlowStringUtility.Join((string)(", "), (IEnumerable<string>)(list))))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;


				}
				}
			}
		}

		private static bool IsCachedSet(IList<SkinnedMeshRenderer> renderers)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 = 0;
					goto IL_008a;
				case 3:
					num = (((object)s_validatedSet[num2] != renderers[num2]) ? 4 : 0);
					break;
				default:
					num = ((s_validatedSet.Count == renderers.Count) ? 7 : 6);
					break;
				case 6:
					return (byte)(0) != 0;
				case 2:
					num = ((num2 < renderers.Count) ? 3 : 5);
					break;
				case 4:
					return (byte)(0) != 0;
				case 0:
					num2 += 1;
					goto IL_008a;
				case 5:
					{
						return (byte)(1) != 0;
					}
					IL_008a:
					num = 2;
					break;
				}
			}
		}

		private static void CacheSet(IList<SkinnedMeshRenderer> renderers)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					s_validatedSet.Clear();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 2:
					if (num2 < renderers.Count)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					s_validatedSet.Add(renderers[num2]);
					num2 += 1;
					break;
				}
				num = 2;
			}
		}

		public static FaceBindingVersion DetectBindingVersion(IReadOnlyList<SkinnedMeshRenderer> renderers, BlendShapeCompositionConfig config)
		{
			int num = 16;
			int num3 = default;
			int num4 = default;
			List<string> newCharacterSignatureBS = default;
			int num2 = default;
			List<string> legacyCharacterSignatureBS = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					return (FaceBindingVersion)ExprUtility.Xor((-2097817526), (-2097817525));
				case 3:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00de;
				case 4:
					if (BlendShapeCompositionResolver.HasShapeOnAny((IReadOnlyList<SkinnedMeshRenderer>)(renderers), (string)(newCharacterSignatureBS[num4])))
					{
						num = 15;
						break;
					}
					goto IL_01fe;
				case 17:
					return (FaceBindingVersion)(0);
				case 13:
					num2 += 1;
					goto IL_0106;
				default:
					num = ((!(UnityEngine.Object)(config) == (UnityEngine.Object)(null) && renderers != null) ? 6 : 0);
					break;
				case 14:
					if (num3 < config.newCharacterMinHitCount)
					{
						num = 17;
						break;
					}
					return (FaceBindingVersion)2;
				case 0:
					return (FaceBindingVersion)(0);
				case 15:
					num3 += 1;
					goto IL_01fe;
				case 8:
					return (FaceBindingVersion)(0);
				case 5:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0106;
				case 7:
					num = ((num4 < newCharacterSignatureBS.Count) ? 4 : 14);
					break;
				case 11:
					num4 += 1;
					goto IL_00de;
				case 6:
					legacyCharacterSignatureBS = config.legacyCharacterSignatureBS;
					if (legacyCharacterSignatureBS != null)
					{
						num = 5;
						break;
					}
					goto IL_01e6;
				case 2:
					if (num2 < legacyCharacterSignatureBS.Count)
					{
						num = 1;
						break;
					}
					goto IL_01e6;
				case 9:
					if (newCharacterSignatureBS.Count != 0)
					{
						num = 3;
						break;
					}
					goto IL_0258;
				case 10:
					newCharacterSignatureBS = config.newCharacterSignatureBS;
					if (newCharacterSignatureBS != null)
					{
						num = 9;
						break;
					}
					goto IL_0258;
				case 1:
					{
						num = (BlendShapeCompositionResolver.HasShapeOnAny((IReadOnlyList<SkinnedMeshRenderer>)(renderers), (string)(legacyCharacterSignatureBS[num2])) ? 12 : 13);
						break;
					}
					IL_0258:
					num = 8;
					break;
					IL_00de:
					num = 7;
					break;
					IL_01fe:
					num = 11;
					break;
					IL_01e6:
					num = 10;
					break;
					IL_0106:
					num = 2;
					break;
				}
			}
		}

		public static FaceBindingVersion DetectBindingVersion(GameObject actor, BlendShapeCompositionConfig config)
		{
					goto __obf_state_2_default;
			__obf_state_2_default:
				if (!(UnityEngine.Object)(actor) == (UnityEngine.Object)(null))
				{
					goto __obf_state_2_3;
				}
				goto IL_004e;
			__obf_state_2_3:
				if (!(UnityEngine.Object)(config) == (UnityEngine.Object)(null))
				{
					goto __obf_state_2_0;
				}
				goto IL_004e;
			__obf_state_2_1:
				return (FaceBindingVersion)(0);
			__obf_state_2_0:
				{
					((GameObject)(actor)).GetComponentsInChildren((((byte)(1))) != 0, (List<SkinnedMeshRenderer>)(s_versionRendererBuffer));
					FaceBindingVersion result = BlendShapeCompositionResolver.DetectBindingVersion((IReadOnlyList<SkinnedMeshRenderer>)(s_versionRendererBuffer), (BlendShapeCompositionConfig)(config));
					s_versionRendererBuffer.Clear();
					return result;
				}
			IL_004e:
				goto __obf_state_2_1;


		}

		private static bool HasShapeOnAny(IReadOnlyList<SkinnedMeshRenderer> renderers, string shapeName)
		{
			int num = 8;
			int num2 = default;
			SkinnedMeshRenderer skinnedMeshRenderer = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num2 = 0;
					goto IL_009a;
				case 1:
					if (BlendShapeBridge.HasShape((SkinnedMeshRenderer)(skinnedMeshRenderer), (string)(shapeName)))
					{
						num = 3;
						break;
					}
					goto IL_00c6;
				default:
					num = ((!string.IsNullOrEmpty(shapeName)) ? 6 : 7);
					break;
				case 4:
					skinnedMeshRenderer = renderers[num2];
					if ((UnityEngine.Object)(skinnedMeshRenderer) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_00c6;
				case 2:
					num = ((num2 >= renderers.Count) ? 0 : 4);
					break;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_009a;
				case 3:
					return (byte)(1) != 0;
				case 0:
					{
						return (byte)(0) != 0;
					}
					IL_00c6:
					num = 5;
					break;
					IL_009a:
					num = 2;
					break;
				}
			}
		}

		public unsafe static void PreloadCompositeTargets(BlendShapeCompositionConfig config, IEnumerable<SkinnedMeshRenderer> renderers)
		{
			int num = 1;
			HashSet<string> hashSet = default;
			SkinnedMeshRenderer current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					hashSet = ((BlendShapeCompositionConfig)(config)).CollectLipSyncBaseBSNames();
					if (hashSet == null)
					{
						return;
					}
					num = 0;
					break;
				default:
					if ((UnityEngine.Object)(config) == (UnityEngine.Object)(null) || renderers == null)
					{
						return;
					}
					num = 2;
					break;
				case 0:
				{
					using IEnumerator<SkinnedMeshRenderer> enumerator = renderers.GetEnumerator();
					while (true)
					{
						switch (0)
						{
						}
						if (!enumerator.MoveNext())
						{
							return;
						}
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
								{
									goto IL_00a8;
								}
								break;
							case 1:
							{
								HashSet<string>.Enumerator enumerator2 = hashSet.GetEnumerator();
								try
								{
									while (true)
									{
										IL_010b:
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
												goto end_IL_00c1;
											}
											string text = ((HashSet<string>.Enumerator*)((nint)(&enumerator2)))->Current;
											BlendShapeBridge.PreloadShape((SkinnedMeshRenderer)(current), (string)(text));
											goto IL_010b;
											continue;
											end_IL_00c1:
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
								break;
							}
							}
							break;
							IL_00a8:
							num = 1;
						}
					}
				}
				}
			}
		}

		public unsafe static bool ApplyCompositeWeights(BlendShapeCompositionConfig config, IEnumerable<BlendShapeWeightInput> inputs, IEnumerable<SkinnedMeshRenderer> renderers, List<BlendShapeWeightOutput> previousOutputs, out List<BlendShapeWeightOutput> currentOutputs, float maxWeight = 100f)
		{
			int num = 2;
			SkinnedMeshRenderer current = default;
			SkinnedMeshRenderer current2 = default;
			SkinnedMeshRenderer current4 = default;
			while (true)
			{
				switch (num)
				{
				default:
					currentOutputs = new List<BlendShapeWeightOutput>();
					num = ((!(UnityEngine.Object)(config) == (UnityEngine.Object)(null) && inputs != null && renderers != null) ? 1 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				case 1:
				{
					s_validateBuffer.Clear();
					using (IEnumerator<SkinnedMeshRenderer> enumerator = renderers.GetEnumerator())
					{
						while (true)
						{
							IL_00a1:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									s_validateBuffer.Add(current);
									break;
								default:
									current = enumerator.Current;
									if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
									{
										num = 0;
										continue;
									}
									break;
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_007f;
									}
									num = 2;
									continue;
								}
								goto IL_00a1;
								continue;
								end_IL_007f:
								break;
							}
							break;
						}
					}
					num = 2;
					while (true)
					{
						switch (num)
						{
						default:
							BlendShapeCompositionResolver.ValidateTargetsOnce((BlendShapeCompositionConfig)(config), (IList<SkinnedMeshRenderer>)(s_validateBuffer));
							if (BlendShapeCompositionResolver.BuildCompositeWeights((BlendShapeCompositionConfig)(config), (IEnumerable<BlendShapeWeightInput>)(inputs), out currentOutputs, (1913848805), (maxWeight), (((byte)(0))) != 0))
							{
								if (previousOutputs != null)
								{
									num = 0;
									continue;
								}
								break;
							}
							num = 1;
							continue;
						case 1:
							return (byte)(0) != 0;
						case 0:
						{
							using (IEnumerator<SkinnedMeshRenderer> enumerator = renderers.GetEnumerator())
							{
								while (true)
								{
									switch (0)
									{
									default:
										if (!enumerator.MoveNext())
										{
											break;
										}
										num = 0;
										while (true)
										{
											switch (num)
											{
											default:
												current2 = enumerator.Current;
												if (!(UnityEngine.Object)(current2) == (UnityEngine.Object)(null))
												{
													goto IL_01ac;
												}
												break;
											case 1:
											{
												List<BlendShapeWeightOutput>.Enumerator enumerator2 = previousOutputs.GetEnumerator();
												try
												{
													while (true)
													{
														IL_01ed:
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
																goto end_IL_01d3;
															}
															BlendShapeBridge.SetWeightByName((SkinnedMeshRenderer)(current2), (string)(enumerator2.Current.targetName), (1913848805));
															goto IL_01ed;
															continue;
															end_IL_01d3:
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
												break;
											}
											}
											break;
											IL_01ac:
											num = 1;
										}
										continue;
									}
									break;
								}
							}
							break;
						}
						}
						break;
					}
					switch (0)
					{
					default:
					{
						using (IEnumerator<SkinnedMeshRenderer> enumerator = renderers.GetEnumerator())
						{
							while (true)
							{
								switch (0)
								{
								default:
									if (!enumerator.MoveNext())
									{
										break;
									}
									num = 0;
									while (true)
									{
										switch (num)
										{
										default:
											current4 = enumerator.Current;
											if (!(UnityEngine.Object)(current4) == (UnityEngine.Object)(null))
											{
												goto IL_02d8;
											}
											break;
										case 1:
										{
											List<BlendShapeWeightOutput>.Enumerator enumerator2 = currentOutputs.GetEnumerator();
											try
											{
												while (true)
												{
													IL_0320:
													num = 0;
													while (true)
													{
														switch (num)
														{
														case 0:
															if (enumerator2.MoveNext())
															{
																num = 1;
																continue;
															}
															goto end_IL_030f;
														}
														BlendShapeWeightOutput current3 = enumerator2.Current;
														BlendShapeBridge.SetWeightByName((SkinnedMeshRenderer)(current4), (string)(current3.targetName), (current3.weight));
														goto IL_0320;
														continue;
														end_IL_030f:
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
											break;
										}
										}
										break;
										IL_02d8:
										num = 1;
									}
									continue;
								}
								break;
							}
						}
						return 0 switch
						{
							_ => (byte)(1) != 0, 
						};
					}
					}
				}
				}
			}
		}

		public unsafe static bool ApplyCompositeWeightsAdditive(BlendShapeCompositionConfig config, IEnumerable<BlendShapeWeightInput> vowelInputs, IEnumerable<BlendShapeWeightInput> closeInputs, IList<SkinnedMeshRenderer> renderers, Dictionary<(SkinnedMeshRenderer, string), AdditiveBsState> state, out List<BlendShapeWeightOutput> currentOutputs, float maxWeight = 100f, float speakingVolume = 0f, float baselineFade = 0f, AdditiveReleaseSmoothing release = null)
		{
			int num = 5;
			List<BlendShapeWeightOutput> list = default;
			float num2 = default;
			BlendShapeWeightInput current2 = default;
			List<BlendShapeCompositionEntry> list2 = default;
			BlendShapeCompositionEntry current3 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 0:
					release.maxResidual = 1913848805;
					goto IL_0084;
				case 2:
					if (BlendShapeCompositionResolver.BuildCompositeWeights((BlendShapeCompositionConfig)(config), (IEnumerable<BlendShapeWeightInput>)(vowelInputs), out *(List<BlendShapeWeightOutput>*)((UIntPtr)(&list)), (1913848805), (maxWeight), (((byte)(0))) != 0))
					{
						num = 1;
						continue;
					}
					goto IL_021b;
				case 6:
					num = (((UnityEngine.Object)(config) == (UnityEngine.Object)(null) || renderers == null || state == null) ? 4 : 3);
					continue;
				case 3:
					BlendShapeCompositionResolver.ValidateTargetsOnce((BlendShapeCompositionConfig)(config), (IList<SkinnedMeshRenderer>)(renderers));
					num2 = 1908845755 - Mathf.Clamp01((speakingVolume)) * Mathf.Clamp01((baselineFade));
					s_additiveVowel.Clear();
					s_additiveClose.Clear();
					((HashSet<string>)(s_additiveNames)).Clear();
					if (vowelInputs != null)
					{
						num = 2;
						continue;
					}
					goto IL_021b;
				default:
					currentOutputs = new List<BlendShapeWeightOutput>();
					if (release != null)
					{
						num = 0;
						continue;
					}
					goto IL_0084;
				case 1:
					{
						List<BlendShapeWeightOutput>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0174:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0163;
										}
										num = 0;
										continue;
									}
									BlendShapeWeightOutput current = enumerator.Current;
									s_additiveVowel[current.targetName] = current.weight;
									((HashSet<string>)(s_additiveNames)).Add((string)(current.targetName));
									goto IL_0174;
									continue;
									end_IL_0163:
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
						num = 1;
						goto IL_0201;
					}
					IL_021b:
					if (closeInputs == null)
					{
						break;
					}
					num = 0;
					goto IL_0201;
					IL_0201:
					switch (num)
					{
					case 0:
						goto IL_0237;
					}
					currentOutputs.AddRange(list);
					goto IL_021b;
					IL_0237:
					using (IEnumerator<BlendShapeWeightInput> enumerator2 = closeInputs.GetEnumerator())
					{
						while (true)
						{
							IL_03a1:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (!enumerator2.MoveNext())
									{
										goto end_IL_0369;
									}
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 2:
											goto IL_0299;
										case 0:
											goto IL_02b4;
										}
										current2 = enumerator2.Current;
										if (string.IsNullOrEmpty(current2.sourceName))
										{
											break;
										}
										num = 2;
										continue;
										IL_02b4:
										List<BlendShapeCompositionEntry>.Enumerator enumerator3 = list2.GetEnumerator();
										try
										{
											while (true)
											{
												IL_02ff:
												num = 2;
												while (true)
												{
													switch (num)
													{
													default:
														current3 = enumerator3.Current;
														if (!string.IsNullOrEmpty(current3.blendShape))
														{
															num = 0;
															continue;
														}
														break;
													case 2:
														if (!enumerator3.MoveNext())
														{
															goto end_IL_02c6;
														}
														num = 1;
														continue;
													case 0:
														((HashSet<string>)(s_additiveNames)).Add((string)(current3.blendShape));
														break;
													}
													goto IL_02ff;
													continue;
													end_IL_02c6:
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
										IL_0299:
										if (((BlendShapeCompositionConfig)(config)).TryGetTargets((string)(current2.sourceName), out *(List<BlendShapeCompositionEntry>*)((UIntPtr)(&list2))))
										{
											num = 0;
											continue;
										}
										goto IL_03aa;
									}
									break;
								default:
									if (current2.sourceName != "None")
									{
										num = 0;
										continue;
									}
									break;
								case 0:
									{
										BlendShapeCompositionResolver.WarnOnce((string)(StoryFlowStringUtility.Concat((string)("src:"), (string)(current2.sourceName))), (string)(StoryFlowStringUtility.Format((string)("[BSComposition] 闭嘴 BS '{0}' 不在 BlendShapeCompositionConfig 中，说话时 idle 基线不会针对它衰减（可能与口型叠加成闭嘴）。"), (string)(current2.sourceName))));
										break;
									}
									IL_03aa:
									num = 1;
									continue;
								}
								goto IL_03a1;
								continue;
								end_IL_0369:
								break;
							}
							break;
						}
					}
					break;
					IL_0084:
					num = 6;
					continue;
				}
				break;
			}
			List<BlendShapeWeightOutput> list3 = default;
			if (closeInputs != null)
			{
				num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						goto end_IL_040f;
					}
					if (BlendShapeCompositionResolver.BuildCompositeWeights((BlendShapeCompositionConfig)(config), (IEnumerable<BlendShapeWeightInput>)(closeInputs), out *(List<BlendShapeWeightOutput>*)((UIntPtr)(&list3)), (1913848805), (maxWeight), (((byte)(0))) != 0))
					{
						num = 0;
						continue;
					}
					goto IL_0563;
					continue;
					end_IL_040f:
					break;
				}
				List<BlendShapeWeightOutput>.Enumerator enumerator = list3.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0482:
						num = 0;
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
								goto end_IL_0471;
							}
							BlendShapeWeightOutput current4 = enumerator.Current;
							s_additiveClose[current4.targetName] = current4.weight;
							((HashSet<string>)(s_additiveNames)).Add((string)(current4.targetName));
							goto IL_0482;
							continue;
							end_IL_0471:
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
				num = 3;
				goto IL_050f;
			}
			goto IL_0563;
			IL_050f:
			SkinnedMeshRenderer skinnedMeshRenderer = default;
			int num3 = default;
			KeyValuePair<(SkinnedMeshRenderer, string), AdditiveBsState> current5 = default;
			(SkinnedMeshRenderer, string) key = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					skinnedMeshRenderer = renderers[num3];
					if (!(UnityEngine.Object)(skinnedMeshRenderer) == (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					goto IL_0661;
				case 0:
					num3 = 0;
					goto IL_066a;
				case 1:
					{
						HashSet<string>.Enumerator enumerator4 = s_additiveNames.GetEnumerator();
						try
						{
							while (true)
							{
								IL_05bf:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!((HashSet<string>.Enumerator*)((nint)(&enumerator4)))->MoveNext())
										{
											goto end_IL_059c;
										}
										num = 1;
										continue;
									}
									string text = ((HashSet<string>.Enumerator*)((nint)(&enumerator4)))->Current;
									s_additiveVowel.TryGetValue(text, out var value);
									s_additiveClose.TryGetValue(text, out var value2);
									BlendShapeCompositionResolver.ApplyAdditiveOne((SkinnedMeshRenderer)(skinnedMeshRenderer), (string)(text), (value), (value2), (Dictionary<(SkinnedMeshRenderer, string), BlendShapeCompositionResolver.AdditiveBsState>)(state), (maxWeight), (num2), (BlendShapeCompositionResolver.AdditiveReleaseSmoothing)(release));
									goto IL_05bf;
									continue;
									end_IL_059c:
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
						goto IL_0661;
					}
					IL_066a:
					num = 1;
					goto IL_064c;
					IL_0661:
					num = 0;
					goto IL_064c;
					IL_064c:
					while (true)
					{
						switch (num)
						{
						case 1:
							break;
						default:
							goto end_IL_064c;
						case 2:
						{
							s_additiveStaleKeys.Clear();
							Dictionary<(SkinnedMeshRenderer, string), AdditiveBsState>.Enumerator enumerator5 = state.GetEnumerator();
							try
							{
								while (true)
								{
									IL_071e:
									num = 2;
									while (true)
									{
										switch (num)
										{
										case 2:
											if (!enumerator5.MoveNext())
											{
												goto end_IL_06cb;
											}
											num = 0;
											continue;
										default:
											current5 = enumerator5.Current;
											if (!((HashSet<string>)(s_additiveNames)).Contains((string)(current5.Key.Item2)))
											{
												num = 1;
												continue;
											}
											break;
										case 1:
											s_additiveStaleKeys.Add(current5.Key);
											break;
										}
										goto IL_071e;
										continue;
										end_IL_06cb:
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
									((IDisposable)enumerator5/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 2:
									state.Remove(key);
									goto IL_0879;
								default:
									num4 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_07e1;
								case 4:
									num4 += ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_07e1;
								case 6:
									BlendShapeCompositionResolver.ApplyAdditiveOne((SkinnedMeshRenderer)(key.Item1), (string)(key.Item2), (1913848805), (1913848805), (Dictionary<(SkinnedMeshRenderer, string), BlendShapeCompositionResolver.AdditiveBsState>)(state), (maxWeight), (num2), (BlendShapeCompositionResolver.AdditiveReleaseSmoothing)(release));
									goto IL_0879;
								case 5:
									num = ((num4 < s_additiveStaleKeys.Count) ? 0 : 3);
									break;
								case 0:
									key = s_additiveStaleKeys[num4];
									num = ((!(UnityEngine.Object)(key.Item1) == (UnityEngine.Object)(null)) ? 6 : 2);
									break;
								case 3:
									{
										return currentOutputs.Count > 0;
									}
									IL_07e1:
									num = 5;
									break;
									IL_0879:
									num = 4;
									break;
								}
							}
						}
						}
						if (num3 >= renderers.Count)
						{
							num = 2;
							continue;
						}
						goto IL_055a;
						continue;
						end_IL_064c:
						break;
					}
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_066a;
					IL_055a:
					num = 2;
					continue;
				}
				break;
			}
			currentOutputs.AddRange(list3);
			goto IL_0563;
			IL_0563:
			num = 0;
			goto IL_050f;
		}

		private unsafe static void ApplyAdditiveOne(SkinnedMeshRenderer smr, string name, float own, float closeValue, Dictionary<(SkinnedMeshRenderer, string), AdditiveBsState> state, float maxWeight, float baselineAtten = 1f, AdditiveReleaseSmoothing release = null)
		{
			int num = 6;
			int num15 = default;
			AdditiveBsState value = default;
			int num13 = default;
			float velocity = default;
			int num5 = default;
			float num12 = default;
			float num3 = default;
			float num18 = default;
			float num11 = default;
			(SkinnedMeshRenderer, string) key = default;
			bool flag = default;
			int num7 = default;
			int num9 = default;
			float num2 = default;
			float num10 = default;
			while (true)
			{
				int num16;
				float num17;
				int num8;
				int num4;
				int num6;
				switch (num)
				{
				case 11:
					num16 = num15;
					num17 = value.lastWritten;
					goto IL_02c1;
				case 2:
				{
					int num14 = num13;
					velocity = value.velocity;
					if (!(release.deltaTime > 1913848805))
					{
						num15 = num14;
						num = 11;
					}
					else
					{
						num15 = num14;
						num = 10;
					}
					break;
				}
				case 8:
					if (num5 == 0)
					{
						num = 15;
						break;
					}
					goto IL_0072;
				case 14:
					num12 = Mathf.Clamp((Mathf.Max((num3 * baselineAtten), (closeValue)) + own), (1913848805), (maxWeight));
					num = ((release != null) ? 0 : 7);
					break;
				case 10:
					num16 = num15;
					num17 = Mathf.SmoothDamp((value.lastWritten), (num12), ref *(float*)((UIntPtr)(&velocity)), (release.smoothTime), (1745069271), (release.deltaTime));
					goto IL_02c1;
				case 13:
					if (Mathf.Approximately((num18), (value.lastWritten)))
					{
						num = 16;
						break;
					}
					goto IL_00ba;
				case 4:
					num8 = num13;
					release.maxResidual = num11;
					goto IL_02df;
				case 9:
					num4 = num13;
					if (!Mathf.Approximately((num18), (num2)))
					{
						num5 = num4;
						num = 12;
						break;
					}
					goto IL_02fb;
				case 16:
					num3 = num18 - value.lastOwn;
					goto IL_00ba;
				default:
					key = (smr, name);
					num18 = BlendShapeBridge.GetWeightByName((SkinnedMeshRenderer)(smr), (string)(name));
					num3 = num18;
					flag = state.TryGetValue(key, out value);
					if (flag)
					{
						num = 13;
						break;
					}
					goto IL_00ba;
				case 15:
					if (Mathf.Abs((num2 - num3)) < 240918158)
					{
						num = 17;
						break;
					}
					goto IL_0072;
				case 3:
					num8 = num7 & (flag ? 1 : 0);
					num2 = num12;
					velocity = 1913848805;
					if (num8 != 0)
					{
						num13 = num8;
						num = 2;
						break;
					}
					goto IL_02df;
				case 1:
					num8 = num9;
					num2 = num10;
					num2 = Mathf.Clamp((num2), (1913848805), (maxWeight));
					num11 = Mathf.Abs((num12 - num2));
					if (num11 > release.maxResidual)
					{
						num13 = num8;
						num = 4;
						break;
					}
					goto IL_02df;
				case 0:
					num6 = ((release.smoothTime > 1913848805) ? 1 : 0);
					goto IL_0289;
				case 7:
					num6 = 0;
					goto IL_0289;
				case 12:
					num4 = num5;
					BlendShapeBridge.SetWeightByName((SkinnedMeshRenderer)(smr), (string)(name), (num2));
					goto IL_02fb;
				case 17:
					state.Remove(key);
					return;
				case 5:
					{
						state[key] = new AdditiveBsState
						{
							lastWritten = num2,
							lastOwn = ExprUtility.Subtract((num2), (num3)),
							velocity = velocity
						};
						return;
					}
					IL_0289:
					num7 = num6;
					num = 3;
					break;
					IL_02c1:
					num10 = num17;
					num9 = num16;
					num = 1;
					break;
					IL_02fb:
					num5 = num4;
					num = 8;
					break;
					IL_02df:
					num13 = num8;
					num = 9;
					break;
					IL_0072:
					num = 5;
					break;
					IL_00ba:
					num = 14;
					break;
				}
			}
		}

		public unsafe static bool BuildCompositeWeights(BlendShapeCompositionConfig config, IEnumerable<BlendShapeWeightInput> inputs, out List<BlendShapeWeightOutput> outputs, float minWeight = 0f, float maxWeight = 100f, bool normalize = false)
		{
			int num = 2;
			BlendShapeWeightInput current = default;
			List<BlendShapeCompositionEntry> list = default;
			float num2 = default;
			BlendShapeCompositionEntry current2 = default;
			KeyValuePair<string, float> current3 = default;
			float num3 = default;
			float num4 = default;
			float num5 = default;
			int num6 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				default:
					outputs = new List<BlendShapeWeightOutput>();
					num = ((!(UnityEngine.Object)(config) == (UnityEngine.Object)(null) && inputs != null) ? 0 : 1);
					break;
				case 0:
				{
					Dictionary<string, float> dictionary = new Dictionary<string, float>();
					using (IEnumerator<BlendShapeWeightInput> enumerator = inputs.GetEnumerator())
					{
						while (true)
						{
							IL_02c7:
							num = 4;
							while (true)
							{
								switch (num)
								{
								case 5:
									BlendShapeCompositionResolver.WarnOnce((string)(StoryFlowStringUtility.Concat((string)("src:"), (string)(current.sourceName))), (string)(StoryFlowStringUtility.Format((string)("[BSComposition] 老 BS '{0}' 不在 BlendShapeCompositionConfig 中，已原样透传（未做组合转换）。若该名字在目标模型上也不存在，则会表现为口型无效。"), (string)(current.sourceName))));
									break;
								case 1:
									dictionary[current.sourceName] += current.weight;
									goto IL_02af;
								case 0:
									dictionary[current.sourceName] = current.weight;
									goto IL_02af;
								case 4:
									if (!enumerator.MoveNext())
									{
										goto end_IL_01f6;
									}
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 1:
											goto IL_00b1;
										case 2:
											goto IL_00dd;
										}
										current = enumerator.Current;
										if (string.IsNullOrEmpty(current.sourceName))
										{
											break;
										}
										num = 1;
										continue;
										IL_00dd:
										List<BlendShapeCompositionEntry>.Enumerator enumerator2 = list.GetEnumerator();
										try
										{
											while (true)
											{
												IL_01a7:
												num = 3;
												while (true)
												{
													switch (num)
													{
													case 2:
														num2 = current.weight * current2.ratio;
														num = ((!dictionary.ContainsKey(current2.blendShape)) ? 1 : 4);
														continue;
													default:
														current2 = enumerator2.Current;
														if (!string.IsNullOrEmpty(current2.blendShape))
														{
															num = 2;
															continue;
														}
														break;
													case 3:
														if (enumerator2.MoveNext())
														{
															num = 0;
															continue;
														}
														goto end_IL_00f1;
													case 1:
														dictionary[current2.blendShape] = num2;
														break;
													case 4:
														dictionary[current2.blendShape] += num2;
														break;
													}
													goto IL_01a7;
													continue;
													end_IL_00f1:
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
										break;
										IL_00b1:
										if (((BlendShapeCompositionConfig)(config)).TryGetTargets((string)(current.sourceName), out *(List<BlendShapeCompositionEntry>*)((UIntPtr)(&list))))
										{
											num = 2;
											continue;
										}
										goto IL_02bb;
									}
									break;
								default:
									num = ((!dictionary.ContainsKey(current.sourceName)) ? 0 : 1);
									continue;
								case 3:
									{
										if (current.sourceName != "None")
										{
											num = 5;
											continue;
										}
										break;
									}
									IL_02bb:
									num = 2;
									continue;
									IL_02af:
									num = 3;
									continue;
								}
								goto IL_02c7;
								continue;
								end_IL_01f6:
								break;
							}
							break;
						}
					}
					num = 1;
					while (true)
					{
						switch (num)
						{
						default:
							num = ((dictionary.Count != 0) ? 0 : 2);
							break;
						case 2:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						case 0:
							{
								Dictionary<string, float>.Enumerator enumerator3 = dictionary.GetEnumerator();
								try
								{
									while (true)
									{
										IL_03f9:
										num = 0;
										while (true)
										{
											switch (num)
											{
											case 1:
												outputs.Add(new BlendShapeWeightOutput(current3.Key, num3));
												break;
											case 0:
												if (!enumerator3.MoveNext())
												{
													goto end_IL_037a;
												}
												num = 2;
												continue;
											default:
												current3 = enumerator3.Current;
												num3 = Mathf.Clamp((current3.Value), (minWeight), (maxWeight));
												if (Mathf.Abs((num3)) > 240918158)
												{
													num = 1;
													continue;
												}
												break;
											}
											goto IL_03f9;
											continue;
											end_IL_037a:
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
								if (normalize)
								{
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 0:
											goto end_IL_043b;
										}
										if (outputs.Count > 0)
										{
											num = 0;
											continue;
										}
										goto IL_05f1;
										continue;
										end_IL_043b:
										break;
									}
									num4 = 1913848805;
									List<BlendShapeWeightOutput>.Enumerator enumerator4 = outputs.GetEnumerator();
									try
									{
										while (true)
										{
											IL_04aa:
											num = 1;
											while (true)
											{
												switch (num)
												{
												case 1:
													if (!enumerator4.MoveNext())
													{
														goto end_IL_0499;
													}
													num = 0;
													continue;
												}
												num4 = Mathf.Max((num4), (enumerator4.Current.weight));
												goto IL_04aa;
												continue;
												end_IL_0499:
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
									num = 0;
									goto IL_051d;
								}
								goto IL_05f1;
							}
							IL_05f1:
							num = 1;
							goto IL_051d;
							IL_051d:
							while (true)
							{
								switch (num)
								{
								case 3:
									num5 = maxWeight / num4;
									num6 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_054f;
								case 2:
								{
									BlendShapeWeightOutput blendShapeWeightOutput = outputs[num6];
									outputs[num6] = new BlendShapeWeightOutput(blendShapeWeightOutput.targetName, Mathf.Clamp((ExprUtility.Multiply((blendShapeWeightOutput.weight), (num5))), (minWeight), (maxWeight)));
									num6 += ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_054f;
								}
								case 4:
									if (num6 < outputs.Count)
									{
										num = 2;
										continue;
									}
									break;
								default:
									if (num4 > 240918158)
									{
										num = 3;
										continue;
									}
									break;
								case 1:
									{
										return outputs.Count > ExprUtility.Multiply((-1691519837), (0));
									}
									IL_054f:
									num = 4;
									continue;
								}
								break;
							}
							goto IL_05f1;
						}
					}
				}
				}
			}
		}
	}
}
