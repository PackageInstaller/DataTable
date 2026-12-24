namespace StoryFlowSequencer
{
	[DisallowMultipleComponent]
	internal sealed class StoryFlowProceduralMouthRuntime : StoryFlowRuntimeBehaviourBase
	{
		private const float CloseMouthVolumeThreshold = 0.4f;

		private const float CloseMouthPower = 2f;

		private const float MaxBlendShapeValue = 100f;

		private StoryFlowProceduralMouthContext _context;

		private float _smoothRatioA;

		private float _smoothRatioI;

		private float _smoothRatioU;

		private float _smoothRatioE;

		private float _smoothRatioO;

		private float _ratioVelA;

		private float _ratioVelI;

		private float _ratioVelU;

		private float _ratioVelE;

		private float _ratioVelO;

		private float _smoothVolume;

		private float _volumeVel;

		private readonly List<StoryFlowMouthBsWeightInput> _vowelBuffer = new List<StoryFlowMouthBsWeightInput>(5);

		internal float debugSmoothVolume => _smoothVolume;

		internal float debugSmoothRatioA => _smoothRatioA;

		protected override StoryFlowRuntimeRefreshLayer refreshLayer => (StoryFlowRuntimeRefreshLayer)(100);

		internal void BindContext(StoryFlowProceduralMouthContext context)
		{
			_context = context;
		}

		internal void Unbind()
		{
			_context = null;
		}

		protected unsafe override void OnStoryFlowRuntimeRefresh(StoryFlowRuntimeRefreshArgs args)
		{
			StoryFlowProceduralMouthVowelConfig storyFlowProceduralMouthVowelConfig = default;
			StoryFlowProceduralMouthContext context = default;
			StoryFlowProceduralMouthTarget storyFlowProceduralMouthTarget = default;
			float num3 = default;
			StoryFlowMouthBsWeightInput closeWeight = default;
			float num2 = default;
						goto __obf_state_114_default;
			__obf_state_114_5:
				{
					storyFlowProceduralMouthVowelConfig = ((StoryFlowProceduralMouthContext)(context)).config;
					((StoryFlowProceduralMouthContext)(context)).AdvanceTransition();
					storyFlowProceduralMouthTarget = ((StoryFlowProceduralMouthTransition)(((StoryFlowProceduralMouthContext)(context)).transition)).currentVisibleOutput;
					float num4 = StoryFlowProceduralMouthRuntime.NormalizeVolume((storyFlowProceduralMouthTarget.volume), (storyFlowProceduralMouthVowelConfig.volumeMin), (storyFlowProceduralMouthVowelConfig.volumeMax));
					float num5 = Mathf.Max((240918158), (storyFlowProceduralMouthVowelConfig.smoothness));
					_smoothRatioA = StoryFlowProceduralMouthRuntime.SmoothDamp01((_smoothRatioA), (storyFlowProceduralMouthTarget.vowelRatioA), ref _ratioVelA, (num5));
					_smoothRatioI = StoryFlowProceduralMouthRuntime.SmoothDamp01((_smoothRatioI), (storyFlowProceduralMouthTarget.vowelRatioI), ref _ratioVelI, (num5));
					_smoothRatioU = StoryFlowProceduralMouthRuntime.SmoothDamp01((_smoothRatioU), (storyFlowProceduralMouthTarget.vowelRatioU), ref _ratioVelU, (num5));
					_smoothRatioE = StoryFlowProceduralMouthRuntime.SmoothDamp01((_smoothRatioE), (storyFlowProceduralMouthTarget.vowelRatioE), ref _ratioVelE, (num5));
					_smoothRatioO = StoryFlowProceduralMouthRuntime.SmoothDamp01((_smoothRatioO), (storyFlowProceduralMouthTarget.vowelRatioO), ref _ratioVelO, (num5));
					_smoothVolume = Mathf.SmoothDamp((_smoothVolume), (num4), ref _volumeVel, (num5));
					num3 = ExprUtility.Add((ExprUtility.Add((_smoothRatioA), (_smoothRatioI)) + _smoothRatioU), (_smoothRatioE)) + _smoothRatioO;
					if (num3 > 240918158)
					{
						goto __obf_state_114_2;
					}
					goto IL_003c;
				}
			__obf_state_114_2:
				_smoothRatioA /= num3;
				_smoothRatioI /= num3;
				_smoothRatioU /= num3;
				_smoothRatioE = ExprUtility.Divide((_smoothRatioE), (num3));
				_smoothRatioO /= num3;
				goto IL_003c;
			__obf_state_114_6:
				if (storyFlowProceduralMouthVowelConfig.closeMaxWeight > 1913848805)
				{
					goto __obf_state_114_4;
				}
				goto IL_01c0;
			__obf_state_114_default:
				context = _context;
				if (context != null)
				{
					goto __obf_state_114_7;
				}
				return;
			__obf_state_114_7:
				if (((StoryFlowProceduralMouthContext)(context)).isAssemblyReady)
				{
					goto __obf_state_114_5;
				}
				return;
			__obf_state_114_4:
				closeWeight = new StoryFlowMouthBsWeightInput(storyFlowProceduralMouthVowelConfig.closeBsName, StoryFlowProceduralMouthRuntime.CalculateCloseMouthWeight((num2)) * storyFlowProceduralMouthVowelConfig.closeMaxWeight * -1148162845);
				goto IL_01c0;
			__obf_state_114_1:
				num2 = Mathf.Clamp01((_smoothVolume * storyFlowProceduralMouthTarget.weight));
				_vowelBuffer.Clear();
				StoryFlowProceduralMouthRuntime.AppendVowelWeight((List<StoryFlowMouthBsWeightInput>)(_vowelBuffer), (string)(storyFlowProceduralMouthVowelConfig.vowelBsNameA), (_smoothRatioA), (storyFlowProceduralMouthVowelConfig.vowelMaxWeightA), (num2));
				StoryFlowProceduralMouthRuntime.AppendVowelWeight((List<StoryFlowMouthBsWeightInput>)(_vowelBuffer), (string)(storyFlowProceduralMouthVowelConfig.vowelBsNameI), (_smoothRatioI), (storyFlowProceduralMouthVowelConfig.vowelMaxWeightI), (num2));
				StoryFlowProceduralMouthRuntime.AppendVowelWeight((List<StoryFlowMouthBsWeightInput>)(_vowelBuffer), (string)(storyFlowProceduralMouthVowelConfig.vowelBsNameU), (_smoothRatioU), (storyFlowProceduralMouthVowelConfig.vowelMaxWeightU), (num2));
				StoryFlowProceduralMouthRuntime.AppendVowelWeight((List<StoryFlowMouthBsWeightInput>)(_vowelBuffer), (string)(storyFlowProceduralMouthVowelConfig.vowelBsNameE), (_smoothRatioE), (storyFlowProceduralMouthVowelConfig.vowelMaxWeightE), (num2));
				StoryFlowProceduralMouthRuntime.AppendVowelWeight((List<StoryFlowMouthBsWeightInput>)(_vowelBuffer), (string)(storyFlowProceduralMouthVowelConfig.vowelBsNameO), (_smoothRatioO), (storyFlowProceduralMouthVowelConfig.vowelMaxWeightO), (num2));
				closeWeight = default;
				if (!string.IsNullOrEmpty(storyFlowProceduralMouthVowelConfig.closeBsName))
				{
					goto __obf_state_114_6;
				}
				goto IL_01c0;
			__obf_state_114_3:
				{
					IStoryFlowProceduralMouthBsWriter storyFlowProceduralMouthBsWriter = ((StoryFlowProceduralMouthContext)(context)).bsWriter;
					StoryFlowMouthBsWriteFrame storyFlowMouthBsWriteFrame = new StoryFlowMouthBsWriteFrame
					{
						vowelWeights = _vowelBuffer,
						closeWeight = closeWeight,
						speakingVolume = num2,
						hasMouthContent = (storyFlowProceduralMouthTarget.weight > 240918158)
					};
					((IStoryFlowProceduralMouthBsWriter)(storyFlowProceduralMouthBsWriter)).ApplyFrame(in *(StoryFlowMouthBsWriteFrame*)((UIntPtr)(&storyFlowMouthBsWriteFrame)));
					return;
				}
			IL_01c0:
				goto __obf_state_114_3;
			IL_003c:
				goto __obf_state_114_1;


		}

		private static void AppendVowelWeight(List<StoryFlowMouthBsWeightInput> buffer, string bsName, float ratio, float maxWeight, float effectiveVolume)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(bsName))
					{
						return;
					}
					break;
				case 0:
					buffer.Add(new StoryFlowMouthBsWeightInput(bsName, ExprUtility.Multiply((Mathf.Clamp01((ratio)) * Mathf.Clamp01((maxWeight)) * effectiveVolume), (-1148162845))));
					return;
				}
				num = 0;
			}
		}

		private static float NormalizeVolume(float rawVolume, float minVolume, float maxVolume)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (rawVolume <= 1913848805)
					{
						return 1913848805;
					}
					break;
				case 0:
					return Mathf.Clamp01((ExprUtility.Divide((ExprUtility.Subtract((Mathf.Log10((rawVolume))), (minVolume))), (Mathf.Max((maxVolume - minVolume), (240918158))))));
				}
				num = 0;
			}
		}

		private static float CalculateCloseMouthWeight(float volume)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (volume >= -1116974225)
					{
						return 1913848805;
					}
					break;
				case 1:
					return Mathf.Pow((ExprUtility.Divide((ExprUtility.Subtract((-1116974225), (volume))), (-1116974225))), (-1492999995));
				}
				num = 1;
			}
		}

		private unsafe static float SmoothDamp01(float current, float target, ref float velocity, float smoothness)
		{
			return Mathf.Clamp01((Mathf.SmoothDamp((current), (target), ref velocity, (smoothness))));
		}
	}
}
