namespace StoryFlowSequencer
{
	internal static class StoryFlowBlendShapeCompositionResolver
	{
		private const float MinOutputWeight = 0.0001f;

		private const float AdditiveContributionEpsilon = 0.0001f;

		private const string EmptyBlendShapeName = "None";

		private static readonly Dictionary<string, float> _accumulation = new Dictionary<string, float>();

		private static readonly HashSet<string> _warnedPassThroughNames = new HashSet<string>();

		private static readonly HashSet<string> _preloadNames = new HashSet<string>();

		private static readonly Dictionary<string, float> _additiveVowelWeights = new Dictionary<string, float>();

		private static readonly Dictionary<string, float> _additiveCloseWeights = new Dictionary<string, float>();

		private static readonly HashSet<string> _additiveNames = new HashSet<string>();

		private static readonly List<StoryFlowBlendShapeWeight> _additiveOutputs = new List<StoryFlowBlendShapeWeight>(16);

		private static readonly List<string> _additiveStaleNames = new List<string>(16);

		private static bool _configMissingLogged;

		internal static bool TryGetConfig(out StoryFlowBlendShapeCompositionConfig config)
		{
						goto __obf_state_51_default;
			__obf_state_51_2:
				_configMissingLogged = (byte)(1) != 0;
				StoryFlowSequencerDebug.LogError((string)("[StoryFlowBlendShapeComposition] 角色表现总配置未挂 BS 组合配置：模型 BS 绑定版本无法判定（Unknown），不选面部配置、不装配程序化口型。"), (UnityEngine.Object)(null));
				goto IL_0026;
			__obf_state_51_3:
				return (byte)(1) != 0;
			__obf_state_51_default:
				config = StoryFlowCharacterPerformConfigProvider.GetBlendShapeCompositionConfig();
				if ((UnityEngine.Object)(config) != (UnityEngine.Object)(null))
				{
					goto __obf_state_51_3;
				}
				if (!_configMissingLogged)
				{
					goto __obf_state_51_2;
				}
				goto IL_0026;
			__obf_state_51_1:
				{
					return (byte)(0) != 0;
				}
			IL_0026:
				goto __obf_state_51_1;


		}

		internal static StoryFlowFaceAssetVersion DetectBindingVersion(IReadOnlyList<SkinnedMeshRenderer> renderers, StoryFlowBlendShapeCompositionConfig config)
		{
			int num = 9;
			int num3 = default;
			List<string> newCharacterSignatureBS = default;
			int num2 = default;
			int num4 = default;
			List<string> legacyCharacterSignatureBS = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					num = ((num3 < newCharacterSignatureBS.Count) ? 4 : 15);
					break;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0185;
				case 4:
					if (StoryFlowBlendShapeCompositionResolver.HasShapeOnAny((IReadOnlyList<SkinnedMeshRenderer>)(renderers), (string)(newCharacterSignatureBS[num3])))
					{
						num = 1;
						break;
					}
					goto IL_0185;
				case 2:
					num4 = ExprUtility.Add((num4), (1));
					goto IL_00a7;
				case 14:
					num = ((!StoryFlowBlendShapeCompositionResolver.HasShapeOnAny((IReadOnlyList<SkinnedMeshRenderer>)(renderers), (string)(legacyCharacterSignatureBS[num4]))) ? 2 : 12);
					break;
				case 7:
					return (StoryFlowFaceAssetVersion)(0);
				case 11:
					if (newCharacterSignatureBS.Count != 0)
					{
						num = 8;
						break;
					}
					goto IL_01c5;
				case 0:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00d8;
				case 12:
					return (StoryFlowFaceAssetVersion)(1);
				case 10:
					return (StoryFlowFaceAssetVersion)(0);
				case 6:
					if (num4 >= legacyCharacterSignatureBS.Count)
					{
						goto IL_0179;
					}
					num = 14;
					break;
				case 3:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00a7;
				default:
					legacyCharacterSignatureBS = config.legacyCharacterSignatureBS;
					if (legacyCharacterSignatureBS != null)
					{
						num = 3;
						break;
					}
					goto IL_0179;
				case 5:
					newCharacterSignatureBS = config.newCharacterSignatureBS;
					if (newCharacterSignatureBS != null)
					{
						num = 11;
						break;
					}
					goto IL_01c5;
				case 8:
					num2 = 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00d8;
				case 15:
					{
						if (num2 < config.newCharacterMinHitCount)
						{
							num = 7;
							break;
						}
						return (StoryFlowFaceAssetVersion)2;
					}
					IL_0185:
					num = 0;
					break;
					IL_00a7:
					num = 6;
					break;
					IL_0179:
					num = 5;
					break;
					IL_00d8:
					num = 13;
					break;
					IL_01c5:
					num = 10;
					break;
				}
			}
		}

		internal static void CollectTargetRenderers(IReadOnlyList<SkinnedMeshRenderer> renderers, StoryFlowBlendShapeCompositionConfig config, List<SkinnedMeshRenderer> results)
		{
			int num = 8;
			SkinnedMeshRenderer skinnedMeshRenderer = default;
			string value = default;
			List<string> targetRendererKeywords = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((UnityEngine.Object)(skinnedMeshRenderer)).name.IndexOf(value, (StringComparison)5) >= 0)
					{
						num = 6;
						continue;
					}
					goto IL_0109;
				case 9:
					value = targetRendererKeywords[num2];
					if (!string.IsNullOrEmpty(value))
					{
						num = 5;
						continue;
					}
					goto IL_0109;
				case 2:
					num2 += 1;
					goto IL_00e3;
				case 10:
					skinnedMeshRenderer = renderers[num3];
					if (!(UnityEngine.Object)(skinnedMeshRenderer) == (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					goto IL_003f;
				case 4:
					num3 = 0;
					goto IL_00ef;
				case 1:
					if (num3 < renderers.Count)
					{
						num = 10;
						continue;
					}
					return;
				case 7:
					if (num2 < targetRendererKeywords.Count)
					{
						num = 9;
						continue;
					}
					goto IL_003f;
				case 6:
					results.Add(skinnedMeshRenderer);
					goto IL_003f;
				case 3:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00ef;
				case 0:
					{
						num2 = 0;
						goto IL_00e3;
					}
					IL_00e3:
					num = 7;
					continue;
					IL_0109:
					num = 2;
					continue;
					IL_00ef:
					num = 1;
					continue;
					IL_003f:
					num = 3;
					continue;
				}
				results.Clear();
				targetRendererKeywords = config.targetRendererKeywords;
				if (targetRendererKeywords == null)
				{
					return;
				}
				num = 4;
			}
		}

		internal unsafe static void PreloadCompositeTargets(IReadOnlyList<SkinnedMeshRenderer> renderers, StoryFlowBlendShapeCompositionConfig config)
		{
			int num = 1;
			SkinnedMeshRenderer skinnedMeshRenderer = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					skinnedMeshRenderer = renderers[num2];
					if (!(UnityEngine.Object)(skinnedMeshRenderer) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0152;
				default:
					((HashSet<string>)(_preloadNames)).Clear();
					((StoryFlowBlendShapeCompositionConfig)(config)).CollectLipSyncBaseBlendShapeNames((HashSet<string>)(_preloadNames));
					num2 = 0;
					goto IL_0140;
				case 0:
					{
						HashSet<string>.Enumerator enumerator = _preloadNames.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00b7:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
										{
											goto end_IL_0096;
										}
										num = 1;
										continue;
									}
									string text = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
									BlendShapeBridge.PreloadShape((SkinnedMeshRenderer)(skinnedMeshRenderer), (string)(text));
									goto IL_00b7;
									continue;
									end_IL_0096:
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
						goto IL_0152;
					}
					IL_0140:
					num = 0;
					goto IL_011b;
					IL_0152:
					num = 2;
					goto IL_011b;
					IL_011b:
					while (true)
					{
						switch (num)
						{
						case 0:
							goto IL_015b;
						case 1:
							((HashSet<string>)(_preloadNames)).Clear();
							return;
						}
						break;
						IL_015b:
						if (num2 >= renderers.Count)
						{
							num = 1;
							continue;
						}
						goto IL_0040;
					}
					num2 += 1;
					goto IL_0140;
					IL_0040:
					num = 2;
					break;
				}
			}
		}

		internal unsafe static bool BuildCompositeWeights(IReadOnlyList<StoryFlowBlendShapeWeight> inputs, StoryFlowBlendShapeCompositionConfig config, List<StoryFlowBlendShapeWeight> outputs, float maxWeight)
		{
			int num = 8;
			StoryFlowBlendShapeCompositionEntry storyFlowBlendShapeCompositionEntry = default;
			List<StoryFlowBlendShapeCompositionEntry> list = default;
			int num3 = default;
			int num4 = default;
			StoryFlowBlendShapeWeight storyFlowBlendShapeWeight = default;
			KeyValuePair<string, float> current = default;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					storyFlowBlendShapeCompositionEntry = list[num3];
					if (!string.IsNullOrEmpty(storyFlowBlendShapeCompositionEntry.blendShape))
					{
						num = 9;
						break;
					}
					goto IL_01f0;
				case 7:
					num = ((num4 < inputs.Count) ? 1 : 3);
					break;
				case 0:
					if (num3 < list.Count)
					{
						num = 10;
						break;
					}
					goto IL_009c;
				case 2:
					num4 += 1;
					goto IL_00f4;
				case 5:
					if (!((StoryFlowBlendShapeCompositionConfig)(config)).TryGetTargets((string)(storyFlowBlendShapeWeight.blendShape), out *(List<StoryFlowBlendShapeCompositionEntry>*)((UIntPtr)(&list))))
					{
						num = 4;
						break;
					}
					if (list != null)
					{
						num = 11;
						break;
					}
					goto IL_009c;
				case 9:
					StoryFlowBlendShapeCompositionResolver.Accumulate((string)(storyFlowBlendShapeCompositionEntry.blendShape), (storyFlowBlendShapeWeight.weight * storyFlowBlendShapeCompositionEntry.ratio));
					goto IL_01f0;
				case 11:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00a8;
				case 6:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_00a8;
				default:
					outputs.Clear();
					_accumulation.Clear();
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f4;
				case 1:
					storyFlowBlendShapeWeight = inputs[num4];
					if (!string.IsNullOrEmpty(storyFlowBlendShapeWeight.blendShape))
					{
						num = 5;
						break;
					}
					goto IL_009c;
				case 4:
					StoryFlowBlendShapeCompositionResolver.Accumulate((string)(storyFlowBlendShapeWeight.blendShape), (storyFlowBlendShapeWeight.weight));
					StoryFlowBlendShapeCompositionResolver.WarnPassThroughOnce((string)(storyFlowBlendShapeWeight.blendShape));
					goto IL_009c;
				case 3:
					{
						Dictionary<string, float>.Enumerator enumerator = _accumulation.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0274:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 0:
										outputs.Add(new StoryFlowBlendShapeWeight(current.Key, num2));
										break;
									default:
										current = enumerator.Current;
										num2 = Mathf.Clamp((current.Value), (1913848805), (maxWeight));
										if (num2 > 240918158)
										{
											num = 0;
											continue;
										}
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_0211;
									}
									goto IL_0274;
									continue;
									end_IL_0211:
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
							_accumulation.Clear();
							return outputs.Count > ExprUtility.Multiply((-1691519837), (0));
						}
					}
					IL_009c:
					num = 2;
					break;
					IL_00a8:
					num = 0;
					break;
					IL_01f0:
					num = 6;
					break;
					IL_00f4:
					num = 7;
					break;
				}
			}
		}

		internal unsafe static void ApplyCompositeWeightsAdditive(IReadOnlyList<StoryFlowBlendShapeWeight> vowelInputs, IReadOnlyList<StoryFlowBlendShapeWeight> closeInputs, StoryFlowBlendShapeCompositionConfig config, IReadOnlyList<SkinnedMeshRenderer> renderers, IReadOnlyList<Dictionary<string, StoryFlowAdditiveBlendShapeState>> rendererStates, float maxWeight, float speakingVolume, float baselineFade)
		{
			int num = 7;
			int num3 = default;
			int num4 = default;
			Dictionary<string, StoryFlowAdditiveBlendShapeState> dictionary = default;
			float num2 = default;
			int num5 = default;
			SkinnedMeshRenderer skinnedMeshRenderer = default;
			string current = default;
			int num6 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num3 >= _additiveOutputs.Count)
					{
						goto IL_008d;
					}
					num = 11;
					break;
				case 8:
					StoryFlowBlendShapeCompositionResolver.RegisterCloseTargetNames((IReadOnlyList<StoryFlowBlendShapeWeight>)(closeInputs), (StoryFlowBlendShapeCompositionConfig)(config));
					if (StoryFlowBlendShapeCompositionResolver.BuildCompositeWeights((IReadOnlyList<StoryFlowBlendShapeWeight>)(closeInputs), (StoryFlowBlendShapeCompositionConfig)(config), (List<StoryFlowBlendShapeWeight>)(_additiveOutputs), (maxWeight)))
					{
						num = 2;
						break;
					}
					goto IL_008d;
				case 3:
					if (num4 < _additiveOutputs.Count)
					{
						num = 4;
						break;
					}
					goto IL_0288;
				case 11:
					_additiveCloseWeights[_additiveOutputs[num3].blendShape] = _additiveOutputs[num3].weight;
					((HashSet<string>)(_additiveNames)).Add((string)(_additiveOutputs[num3].blendShape));
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_021c;
				case 0:
					dictionary.Clear();
					goto IL_0491;
				default:
					num2 = 1908845755 - Mathf.Clamp01((speakingVolume)) * Mathf.Clamp01((baselineFade));
					_additiveVowelWeights.Clear();
					_additiveCloseWeights.Clear();
					((HashSet<string>)(_additiveNames)).Clear();
					if (StoryFlowBlendShapeCompositionResolver.BuildCompositeWeights((IReadOnlyList<StoryFlowBlendShapeWeight>)(vowelInputs), (StoryFlowBlendShapeCompositionConfig)(config), (List<StoryFlowBlendShapeWeight>)(_additiveOutputs), (maxWeight)))
					{
						num = 5;
						break;
					}
					goto IL_0288;
				case 4:
					_additiveVowelWeights[_additiveOutputs[num4].blendShape] = _additiveOutputs[num4].weight;
					((HashSet<string>)(_additiveNames)).Add((string)(_additiveOutputs[num4].blendShape));
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_013e;
				case 10:
					num5 = 0;
					goto IL_0525;
				case 5:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_013e;
				case 2:
					num3 = 0;
					goto IL_021c;
				case 6:
					skinnedMeshRenderer = renderers[num5];
					dictionary = rendererStates[num5];
					num = ((UnityEngine.Object)(skinnedMeshRenderer) == (UnityEngine.Object)(null) ? 0 : 9);
					break;
				case 9:
					{
						HashSet<string>.Enumerator enumerator = _additiveNames.GetEnumerator();
						try
						{
							while (true)
							{
								IL_033e:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_02cd;
									}
									string text = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
									_additiveVowelWeights.TryGetValue(text, out var value);
									_additiveCloseWeights.TryGetValue(text, out var value2);
									StoryFlowBlendShapeCompositionResolver.ApplyAdditiveOne((SkinnedMeshRenderer)(skinnedMeshRenderer), (string)(text), (value), (value2), (Dictionary<string, StoryFlowAdditiveBlendShapeState>)(dictionary), (maxWeight), (num2));
									goto IL_033e;
									continue;
									end_IL_02cd:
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
						_additiveStaleNames.Clear();
						Dictionary<string, StoryFlowAdditiveBlendShapeState>.KeyCollection.Enumerator enumerator2 = dictionary.Keys.GetEnumerator();
						try
						{
							while (true)
							{
								IL_03e9:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 2:
										_additiveStaleNames.Add(current);
										break;
									case 0:
										if (enumerator2.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_03b2;
									default:
										current = enumerator2.Current;
										if (!((HashSet<string>)(_additiveNames)).Contains((string)(current)))
										{
											num = 2;
											continue;
										}
										break;
									}
									goto IL_03e9;
									continue;
									end_IL_03b2:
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
						goto IL_0452;
					}
					IL_021c:
					num = 1;
					break;
					IL_0288:
					num = 8;
					break;
					IL_013e:
					num = 3;
					break;
					IL_0491:
					num = 4;
					goto IL_0452;
					IL_0452:
					while (true)
					{
						switch (num)
						{
						case 3:
							break;
						case 1:
							goto IL_0483;
						case 0:
							StoryFlowBlendShapeCompositionResolver.ApplyAdditiveOne((SkinnedMeshRenderer)(skinnedMeshRenderer), (string)(_additiveStaleNames[num6]), (1913848805), (1913848805), (Dictionary<string, StoryFlowAdditiveBlendShapeState>)(dictionary), (maxWeight), (num2));
							num6 = ExprUtility.Add((num6), (1));
							goto IL_04fd;
						default:
							num6 = 0;
							goto IL_04fd;
						case 4:
							goto end_IL_0452;
						case 5:
							{
								_additiveStaleNames.Clear();
								return;
							}
							IL_04fd:
							num = 3;
							continue;
						}
						if (num6 >= _additiveStaleNames.Count)
						{
							goto IL_0491;
						}
						num = 0;
						continue;
						IL_0483:
						if (num5 >= renderers.Count)
						{
							num = 5;
							continue;
						}
						goto IL_0294;
						continue;
						end_IL_0452:
						break;
					}
					num5 += 1;
					goto IL_0525;
					IL_008d:
					num = 10;
					break;
					IL_0525:
					num = 1;
					goto IL_0452;
					IL_0294:
					num = 6;
					break;
				}
			}
		}

		private unsafe static void RegisterCloseTargetNames(IReadOnlyList<StoryFlowBlendShapeWeight> closeInputs, StoryFlowBlendShapeCompositionConfig config)
		{
			int num3 = default;
			int num2 = default;
			List<StoryFlowBlendShapeCompositionEntry> list = default;
						goto __obf_state_52_default;
			__obf_state_52_5:
				num3 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_005e;
			__obf_state_52_7:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_00c7;
			__obf_state_52_4:
				if (num2 >= list.Count)
				{
					goto IL_008d;
				}
				goto __obf_state_52_1;
			__obf_state_52_default:
				num3 = 0;
				goto IL_005e;
			__obf_state_52_3:
				if (num3 < closeInputs.Count)
				{
					goto __obf_state_52_2;
				}
				return;
			__obf_state_52_2:
				if (((StoryFlowBlendShapeCompositionConfig)(config)).TryGetTargets((string)(closeInputs[num3].blendShape), out *(List<StoryFlowBlendShapeCompositionEntry>*)((UIntPtr)(&list))) && list != null)
				{
					goto __obf_state_52_0;
				}
				goto IL_008d;
			__obf_state_52_0:
				num2 = 0;
				goto IL_00c7;
			__obf_state_52_1:
				if (!string.IsNullOrEmpty(list[num2].blendShape))
				{
					goto __obf_state_52_8;
				}
				goto IL_00a3;
			__obf_state_52_8:
				{
					((HashSet<string>)(_additiveNames)).Add((string)(list[num2].blendShape));
					goto IL_00a3;
				}
			IL_005e:
				goto __obf_state_52_3;
			IL_00a3:
				goto __obf_state_52_7;
			IL_00c7:
				goto __obf_state_52_4;
			IL_008d:
				goto __obf_state_52_5;


		}

		private static void ApplyAdditiveOne(SkinnedMeshRenderer renderer, string blendShape, float vowelWeight, float closeWeight, Dictionary<string, StoryFlowAdditiveBlendShapeState> state, float maxWeight, float baselineAttenuation)
		{
			int num = 4;
			float num2 = default;
			float num3 = default;
			float num4 = default;
			StoryFlowAdditiveBlendShapeState value = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					BlendShapeBridge.SetWeightByName((SkinnedMeshRenderer)(renderer), (string)(blendShape), (num2));
					goto IL_0107;
				case 3:
					state.Remove(blendShape);
					return;
				case 1:
					num3 = num4 - value.lastOwn;
					goto IL_0060;
				case 5:
					num2 = Mathf.Clamp((Mathf.Max((num3 * baselineAttenuation), (closeWeight)) + vowelWeight), (1913848805), (maxWeight));
					if (!Mathf.Approximately((num4), (num2)))
					{
						num = 6;
						break;
					}
					goto IL_0107;
				case 7:
					if (Mathf.Approximately((num4), (value.lastWritten)))
					{
						num = 1;
						break;
					}
					goto IL_0060;
				default:
					num4 = BlendShapeBridge.GetWeightByName((SkinnedMeshRenderer)(renderer), (string)(blendShape));
					num3 = num4;
					if (state.TryGetValue(blendShape, out value))
					{
						num = 7;
						break;
					}
					goto IL_0060;
				case 0:
					num = ((!(Mathf.Abs((num2 - num3)) < 240918158)) ? 2 : 3);
					break;
				case 2:
					{
						state[blendShape] = new StoryFlowAdditiveBlendShapeState
						{
							lastWritten = num2,
							lastOwn = num2 - num3
						};
						return;
					}
					IL_0060:
					num = 5;
					break;
					IL_0107:
					num = 0;
					break;
				}
			}
		}

		private static bool HasShapeOnAny(IReadOnlyList<SkinnedMeshRenderer> renderers, string shapeName)
		{
			int num = 1;
			int num2 = default;
			SkinnedMeshRenderer skinnedMeshRenderer = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((num2 >= renderers.Count) ? 8 : 6);
					break;
				case 7:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00ef;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00ef;
				case 6:
					skinnedMeshRenderer = renderers[num2];
					if ((UnityEngine.Object)(skinnedMeshRenderer) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_00a0;
				case 2:
					return (byte)(1) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					if (BlendShapeBridge.HasShape((SkinnedMeshRenderer)(skinnedMeshRenderer), (string)(shapeName)))
					{
						num = 2;
						break;
					}
					goto IL_00a0;
				default:
					num = ((!string.IsNullOrEmpty(shapeName)) ? 7 : 3);
					break;
				case 8:
					{
						return (byte)(0) != 0;
					}
					IL_00ef:
					num = 4;
					break;
					IL_00a0:
					num = 5;
					break;
				}
			}
		}

		private static void Accumulate(string blendShape, float weight)
		{
			_accumulation.TryGetValue(blendShape, out var value);
			_accumulation[blendShape] = value + weight;
		}

		private static void WarnPassThroughOnce(string blendShape)
		{
						goto __obf_state_53_default;
			__obf_state_53_1:
				if (!((HashSet<string>)(_warnedPassThroughNames)).Add((string)(blendShape)))
				{
					return;
				}
				goto __obf_state_53_2;
			__obf_state_53_default:
				if (blendShape == "None")
				{
					return;
				}
				goto __obf_state_53_1;
			__obf_state_53_2:
				StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("[StoryFlowBlendShapeComposition] 旧版 BS '"), (string)(blendShape), (string)("' 不在 BS 组合配置中，已原样透传（未做组合换算）。"))), (UnityEngine.Object)(null));
				return;


		}
	}
}
