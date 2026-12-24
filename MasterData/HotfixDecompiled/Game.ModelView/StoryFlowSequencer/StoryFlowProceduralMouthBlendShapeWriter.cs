namespace StoryFlowSequencer
{
	internal sealed class StoryFlowProceduralMouthBlendShapeWriter : IStoryFlowProceduralMouthBsWriter
	{
		private const float MaxBlendShapeWeight = 100f;

		private const float SpeakingBaselineFade = 1f;

		private readonly bool _isNewBinding;

		private readonly SkinnedMeshRenderer _faceRenderer;

		private readonly List<SkinnedMeshRenderer> _blendShapeTargets;

		private readonly List<Dictionary<string, StoryFlowAdditiveBlendShapeState>> _additiveStates;

		private Dictionary<string, float> _directWrittenWeights;

		private Dictionary<string, float> _directFrameWeights;

		private readonly List<StoryFlowBlendShapeWeight> _vowelInputs;

		private readonly List<StoryFlowBlendShapeWeight> _closeInputs;

		private StoryFlowProceduralMouthBlendShapeWriter(bool isNewBinding, SkinnedMeshRenderer faceRenderer, List<SkinnedMeshRenderer> blendShapeTargets)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					_additiveStates.Add(new Dictionary<string, StoryFlowAdditiveBlendShapeState>());
					num2 += 1;
					goto IL_003e;
				case 2:
					if (num2 >= blendShapeTargets.Count)
					{
						return;
					}
					num = 1;
					continue;
				case 3:
					{
						_additiveStates = new List<Dictionary<string, StoryFlowAdditiveBlendShapeState>>(blendShapeTargets.Count);
						num2 = 0;
						goto IL_003e;
					}
					IL_003e:
					num = 2;
					continue;
				}
				_directWrittenWeights = new Dictionary<string, float>();
				_directFrameWeights = new Dictionary<string, float>();
				_vowelInputs = new List<StoryFlowBlendShapeWeight>(8);
				_closeInputs = new List<StoryFlowBlendShapeWeight>(1);
				base..ctor();
				_isNewBinding = isNewBinding;
				_faceRenderer = faceRenderer;
				_blendShapeTargets = blendShapeTargets;
				if (blendShapeTargets != null)
				{
					num = 3;
					continue;
				}
				return;
			}
		}

		public unsafe static IStoryFlowProceduralMouthBsWriter TryCreate(GameObject actor)
		{
			int num = 2;
			StoryFlowBlendShapeCompositionConfig storyFlowBlendShapeCompositionConfig = default;
			List<SkinnedMeshRenderer> list = default;
			List<SkinnedMeshRenderer> list2 = default;
			SkinnedMeshRenderer skinnedMeshRenderer = default;
			StoryFlowFaceAssetVersion storyFlowFaceAssetVersion = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (!StoryFlowBlendShapeCompositionResolver.TryGetConfig(out *(StoryFlowBlendShapeCompositionConfig*)((UIntPtr)(&storyFlowBlendShapeCompositionConfig))))
					{
						return null;
					}
					num = 0;
					break;
				case 6:
					list = new List<SkinnedMeshRenderer>(((GameObject)(actor)).GetComponentsInChildren<SkinnedMeshRenderer>((((byte)(1))) != 0));
					if (list.Count != 0)
					{
						num = 5;
						break;
					}
					return null;
				case 4:
					StoryFlowBlendShapeCompositionResolver.PreloadCompositeTargets((IReadOnlyList<SkinnedMeshRenderer>)(list2), (StoryFlowBlendShapeCompositionConfig)(storyFlowBlendShapeCompositionConfig));
					return new StoryFlowProceduralMouthBlendShapeWriter((byte)(1) != 0, null, list2);
				case 0:
					list2 = new List<SkinnedMeshRenderer>();
					StoryFlowBlendShapeCompositionResolver.CollectTargetRenderers((IReadOnlyList<SkinnedMeshRenderer>)(list), (StoryFlowBlendShapeCompositionConfig)(storyFlowBlendShapeCompositionConfig), (List<SkinnedMeshRenderer>)(list2));
					if (list2.Count == 0)
					{
						return null;
					}
					num = 4;
					break;
				case 3:
					skinnedMeshRenderer = StoryFlowProceduralMouthBlendShapeWriter.FindFaceRenderer((List<SkinnedMeshRenderer>)(list));
					if (!(UnityEngine.Object)(skinnedMeshRenderer) != (UnityEngine.Object)(null))
					{
						return null;
					}
					num = 8;
					break;
				case 5:
					storyFlowFaceAssetVersion = StoryFlowFaceAssetVersionRoute.GetFaceAssetVersion((GameObject)(actor));
					if (storyFlowFaceAssetVersion != StoryFlowFaceAssetVersion.Unknown)
					{
						num = 1;
						break;
					}
					return null;
				case 1:
					num = ((storyFlowFaceAssetVersion == (StoryFlowFaceAssetVersion)2) ? 7 : 3);
					break;
				default:
					if ((UnityEngine.Object)(actor) == (UnityEngine.Object)(null))
					{
						return null;
					}
					num = 6;
					break;
				case 8:
					return new StoryFlowProceduralMouthBlendShapeWriter((byte)(0) != 0, skinnedMeshRenderer, null);
				}
			}
		}

		public unsafe void ApplyFrame(in StoryFlowMouthBsWriteFrame frame)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((StoryFlowProceduralMouthBlendShapeWriter)(this)).ApplyAdditiveFrame(in *(StoryFlowMouthBsWriteFrame*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frame)));
					return;
				default:
					num = (_isNewBinding ? 0 : 1);
					break;
				case 1:
					((StoryFlowProceduralMouthBlendShapeWriter)(this)).ApplyDirectFrame(in *(StoryFlowMouthBsWriteFrame*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frame)));
					return;
				}
			}
		}

		public unsafe void ReleaseWeights()
		{
			StoryFlowMouthBsWriteFrame storyFlowMouthBsWriteFrame = default;
			((StoryFlowProceduralMouthBlendShapeWriter)(this)).ApplyFrame(in *(StoryFlowMouthBsWriteFrame*)((UIntPtr)(&storyFlowMouthBsWriteFrame)));
		}

		private void ApplyDirectFrame(in StoryFlowMouthBsWriteFrame frame)
		{
			int num = 4;
			int num2 = default;
			StoryFlowMouthBsWeightInput storyFlowMouthBsWeightInput = default;
			IReadOnlyList<StoryFlowMouthBsWeightInput> vowelWeights = default;
			KeyValuePair<string, float> current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!string.IsNullOrEmpty(frame.closeWeight.bsName))
					{
						num = 2;
						break;
					}
					goto IL_018a;
				case 2:
					_directFrameWeights[frame.closeWeight.bsName] = frame.closeWeight.weight;
					goto IL_018a;
				default:
					_directFrameWeights.Clear();
					if (frame.hasMouthContent)
					{
						num = 7;
						break;
					}
					goto IL_018a;
				case 3:
					num2 += 1;
					goto IL_00d3;
				case 5:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00d3;
				case 8:
				{
					_directFrameWeights.TryGetValue(storyFlowMouthBsWeightInput.bsName, out var value);
					_directFrameWeights[storyFlowMouthBsWeightInput.bsName] = value + storyFlowMouthBsWeightInput.weight;
					goto IL_0038;
				}
				case 9:
					if (num2 < vowelWeights.Count)
					{
						num = 1;
						break;
					}
					goto IL_0041;
				case 7:
					vowelWeights = frame.vowelWeights;
					if (vowelWeights != null)
					{
						num = 5;
						break;
					}
					goto IL_0041;
				case 1:
					storyFlowMouthBsWeightInput = vowelWeights[num2];
					if (!string.IsNullOrEmpty(storyFlowMouthBsWeightInput.bsName))
					{
						num = 8;
						break;
					}
					goto IL_0038;
				case 6:
					{
						Dictionary<string, float>.Enumerator enumerator = _directWrittenWeights.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01d0:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 3:
										if (Mathf.Approximately((BlendShapeBridge.GetWeightByName((SkinnedMeshRenderer)(_faceRenderer), (string)(current.Key))), (current.Value)))
										{
											num = 0;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (!_directFrameWeights.ContainsKey(current.Key))
										{
											num = 3;
											continue;
										}
										break;
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_01ac;
										}
										num = 1;
										continue;
									case 0:
										BlendShapeBridge.SetWeightByName((SkinnedMeshRenderer)(_faceRenderer), (string)(current.Key), (1913848805));
										break;
									}
									goto IL_01d0;
									continue;
									end_IL_01ac:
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
						enumerator = _directFrameWeights.GetEnumerator();
						try
						{
							while (true)
							{
								IL_02d6:
								num = 1;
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
										goto end_IL_02c5;
									}
									KeyValuePair<string, float> current2 = enumerator.Current;
									BlendShapeBridge.SetWeightByName((SkinnedMeshRenderer)(_faceRenderer), (string)(current2.Key), (current2.Value));
									goto IL_02d6;
									continue;
									end_IL_02c5:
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
						Dictionary<string, float> directWrittenWeights = _directWrittenWeights;
						_directWrittenWeights = _directFrameWeights;
						_directFrameWeights = directWrittenWeights;
						return;
					}
					IL_018a:
					num = 6;
					break;
					IL_0041:
					num = 0;
					break;
					IL_0038:
					num = 3;
					break;
					IL_00d3:
					num = 9;
					break;
				}
			}
		}

		private unsafe void ApplyAdditiveFrame(in StoryFlowMouthBsWriteFrame frame)
		{
			int num2 = default;
			IReadOnlyList<StoryFlowMouthBsWeightInput> vowelWeights = default;
			StoryFlowBlendShapeCompositionConfig storyFlowBlendShapeCompositionConfig = default;
						goto __obf_state_48_default;
			__obf_state_48_8:
				if (num2 >= vowelWeights.Count)
				{
					goto IL_00f6;
				}
				goto __obf_state_48_5;
			__obf_state_48_7:
				_vowelInputs.Add(new StoryFlowBlendShapeWeight(vowelWeights[num2].bsName, vowelWeights[num2].weight));
				goto IL_00c0;
			__obf_state_48_3:
				_vowelInputs.Clear();
				vowelWeights = frame.vowelWeights;
				if (vowelWeights != null)
				{
					goto __obf_state_48_0;
				}
				goto IL_00f6;
			__obf_state_48_2:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00b5;
			__obf_state_48_9:
				_closeInputs.Add(new StoryFlowBlendShapeWeight(frame.closeWeight.bsName, frame.closeWeight.weight));
				goto IL_018b;
			__obf_state_48_default:
				if (!StoryFlowBlendShapeCompositionResolver.TryGetConfig(out *(StoryFlowBlendShapeCompositionConfig*)((UIntPtr)(&storyFlowBlendShapeCompositionConfig))))
				{
					return;
				}
				goto __obf_state_48_3;
			__obf_state_48_1:
				_closeInputs.Clear();
				if (!string.IsNullOrEmpty(frame.closeWeight.bsName))
				{
					goto __obf_state_48_9;
				}
				goto IL_018b;
			__obf_state_48_0:
				num2 = 0;
				goto IL_00b5;
			__obf_state_48_5:
				if (!string.IsNullOrEmpty(vowelWeights[num2].bsName))
				{
					goto __obf_state_48_7;
				}
				goto IL_00c0;
			__obf_state_48_6:
				{
					StoryFlowBlendShapeCompositionResolver.ApplyCompositeWeightsAdditive((IReadOnlyList<StoryFlowBlendShapeWeight>)(_vowelInputs), (IReadOnlyList<StoryFlowBlendShapeWeight>)(_closeInputs), (StoryFlowBlendShapeCompositionConfig)(storyFlowBlendShapeCompositionConfig), (IReadOnlyList<SkinnedMeshRenderer>)(_blendShapeTargets), (IReadOnlyList<Dictionary<string, StoryFlowAdditiveBlendShapeState>>)(_additiveStates), (-1148162845), (frame.speakingVolume), (1908845755));
					return;
				}
			IL_00c0:
				goto __obf_state_48_2;
			IL_018b:
				goto __obf_state_48_6;
			IL_00b5:
				goto __obf_state_48_8;
			IL_00f6:
				goto __obf_state_48_1;


		}

		private static SkinnedMeshRenderer FindFaceRenderer(List<SkinnedMeshRenderer> renderers)
		{
			int num2 = default;
						goto __obf_state_49_default;
			__obf_state_49_2:
				if (((UnityEngine.Object)(renderers[num2])).name.Contains("Face"))
				{
					goto __obf_state_49_1;
				}
				goto IL_00b3;
			__obf_state_49_4:
				if ((UnityEngine.Object)(renderers[num2]) != (UnityEngine.Object)(null))
				{
					goto __obf_state_49_2;
				}
				goto IL_00b3;
			__obf_state_49_3:
				if (num2 < renderers.Count)
				{
					goto __obf_state_49_4;
				}
				return null;
			__obf_state_49_default:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0098;
			__obf_state_49_5:
				num2 += 1;
				goto IL_0098;
			__obf_state_49_1:
				{
					return renderers[num2];
				}
			IL_0098:
				goto __obf_state_49_3;
			IL_00b3:
				goto __obf_state_49_5;


		}

		unsafe void IStoryFlowProceduralMouthBsWriter.ApplyFrame(in StoryFlowMouthBsWriteFrame frame)
		{
			((StoryFlowProceduralMouthBlendShapeWriter)(this)).ApplyFrame(in *(StoryFlowMouthBsWriteFrame*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frame)));
		}
	}
}
