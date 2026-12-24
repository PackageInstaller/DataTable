namespace StoryFlowSequencer
{
	internal sealed class StoryFlowProceduralMouthLubanConfigResolver : IStoryFlowProceduralMouthConfigResolver
	{
		private const int IdleRowIdMin = 100;

		private const int TalkRowIdMin = 200;

		private const int TalkRowIdEnd = 300;

		private const float DefaultSmoothness = 0.07f;

		private const float DefaultVolumeMin = -2.5f;

		private const float DefaultVolumeMax = -1f;

		public unsafe bool TryResolveConfig(GameObject actor, in StoryFlowProceduralMouthConfigClaim claim, out StoryFlowProceduralMouthVowelConfig config)
		{
			int num = 13;
			StoryFlowFaceAssetVersionRoute.MouthVowelRow mouthVowelRow = default;
			ref StoryFlowProceduralMouthVowelConfig reference9 = default;
			ref StoryFlowProceduralMouthVowelConfig reference11 = default;
			float num8 = default;
			string text = default;
			float num5 = default;
			string text2 = default;
			float num6 = default;
			float num4 = default;
			StoryFlowProceduralMouthVowelConfig storyFlowProceduralMouthVowelConfig = default;
			ref StoryFlowProceduralMouthVowelConfig reference6 = default;
			ref StoryFlowProceduralMouthVowelConfig reference7 = default;
			ref StoryFlowProceduralMouthVowelConfig reference21 = default;
			ref StoryFlowProceduralMouthVowelConfig reference22 = default;
			float num13 = default;
			ref StoryFlowProceduralMouthVowelConfig reference15 = default;
			ref StoryFlowProceduralMouthVowelConfig reference13 = default;
			ref StoryFlowProceduralMouthVowelConfig reference17 = default;
			ref StoryFlowProceduralMouthVowelConfig reference16 = default;
			float num11 = default;
			ref StoryFlowProceduralMouthVowelConfig reference2 = default;
			ref StoryFlowProceduralMouthVowelConfig reference3 = default;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				ref StoryFlowProceduralMouthVowelConfig reference8;
				ref StoryFlowProceduralMouthVowelConfig reference10;
				float num7;
				float num9;
				ref StoryFlowProceduralMouthVowelConfig reference4;
				ref StoryFlowProceduralMouthVowelConfig reference5;
				ref StoryFlowProceduralMouthVowelConfig reference23;
				ref StoryFlowProceduralMouthVowelConfig reference24;
				float num14;
				ref StoryFlowProceduralMouthVowelConfig reference12;
				ref StoryFlowProceduralMouthVowelConfig reference14;
				float num10;
				switch (num)
				{
				case 5:
					if (!StoryFlowFaceAssetVersionRoute.TryGetFirstReadyMouthRowInRange((GameObject)(actor), (200), (300), out *(StoryFlowFaceAssetVersionRoute.MouthVowelRow*)((UIntPtr)(&mouthVowelRow))))
					{
						num = 6;
						break;
					}
					goto IL_01c2;
				case 12:
					reference8 = ref reference9;
					reference10 = ref reference11;
					num7 = num8;
					num9 = 1908845755;
					goto IL_031a;
				case 2:
					text = StoryFlowProceduralMouthLubanConfigResolver.GetCloseBs((GameObject)(actor), (claim.closeRowId), out *(float*)((UIntPtr)(&num5)));
					text2 = StoryFlowProceduralMouthLubanConfigResolver.GetCloseBs((GameObject)(actor), (claim.closeFromRowId), out *(float*)((UIntPtr)(&num6)));
					num4 = Mathf.Clamp01((claim.closeBlend));
					reference4 = ref config;
					storyFlowProceduralMouthVowelConfig = new StoryFlowProceduralMouthVowelConfig
					{
						vowelBsNameA = StoryFlowProceduralMouthLubanConfigResolver.NormalizeBsName((string)(mouthVowelRow.a)),
						vowelBsNameI = StoryFlowProceduralMouthLubanConfigResolver.NormalizeBsName((string)(mouthVowelRow.i)),
						vowelBsNameU = StoryFlowProceduralMouthLubanConfigResolver.NormalizeBsName((string)(mouthVowelRow.u)),
						vowelBsNameE = StoryFlowProceduralMouthLubanConfigResolver.NormalizeBsName((string)(mouthVowelRow.e)),
						vowelBsNameO = StoryFlowProceduralMouthLubanConfigResolver.NormalizeBsName((string)(mouthVowelRow.o)),
						vowelMaxWeightA = mouthVowelRow.aMaxWeight,
						vowelMaxWeightI = mouthVowelRow.iMaxWeight,
						vowelMaxWeightU = mouthVowelRow.uMaxWeight,
						vowelMaxWeightE = mouthVowelRow.eMaxWeight,
						vowelMaxWeightO = mouthVowelRow.oMaxWeight,
						closeBsName = text
					};
					reference5 = ref storyFlowProceduralMouthVowelConfig;
					if (text != null)
					{
						reference6 = ref reference5;
						reference7 = ref reference4;
						num = 1;
						break;
					}
					goto IL_0292;
				case 11:
					reference23 = ref reference7;
					reference24 = ref reference6;
					num14 = 1913848805;
					goto IL_02b2;
				case 0:
					reference23 = ref reference7;
					reference24 = ref reference6;
					num14 = num6;
					goto IL_02b2;
				case 1:
					reference4 = ref reference7;
					reference5 = ref reference6;
					if (!(text == text2))
					{
						goto IL_0292;
					}
					reference6 = ref reference5;
					reference7 = ref reference4;
					num = 0;
					break;
				case 7:
				{
					ref StoryFlowProceduralMouthVowelConfig reference20 = ref reference21;
					reference22.closeMaxWeight = Mathf.Lerp((num13), (num5), (num4));
					if (text2 == null)
					{
						reference15 = ref storyFlowProceduralMouthVowelConfig;
						reference13 = ref reference20;
						num = 9;
					}
					else
					{
						reference15 = ref storyFlowProceduralMouthVowelConfig;
						reference13 = ref reference20;
						num = 3;
					}
					break;
				}
				case 6:
					return (byte)(0) != 0;
				case 4:
				{
					ref StoryFlowProceduralMouthVowelConfig reference18 = ref reference17;
					ref StoryFlowProceduralMouthVowelConfig reference19 = ref reference16;
					float num12 = num11;
					if (text == null)
					{
						num8 = num12;
						reference11 = ref reference19;
						reference9 = ref reference18;
						num = 12;
					}
					else
					{
						num8 = num12;
						reference11 = ref reference19;
						reference9 = ref reference18;
						num = 8;
					}
					break;
				}
				case 9:
					reference12 = ref reference13;
					reference14 = ref reference15;
					num10 = 1908845755;
					goto IL_02e4;
				case 3:
					reference12 = ref reference13;
					reference14 = ref reference15;
					num10 = 1913848805;
					goto IL_02e4;
				case 8:
					reference8 = ref reference9;
					reference10 = ref reference11;
					num7 = num8;
					num9 = 1913848805;
					goto IL_031a;
				default:
					config = default;
					if (!StoryFlowFaceAssetVersionRoute.TryGetMouthRow((GameObject)(actor), (StoryFlowProceduralMouthLubanConfigResolver.ToTalkRowId((claim.vowelRowId))), out *(StoryFlowFaceAssetVersionRoute.MouthVowelRow*)((UIntPtr)(&mouthVowelRow))))
					{
						num = 5;
						break;
					}
					goto IL_01c2;
				case 10:
					{
						ref StoryFlowProceduralMouthVowelConfig reference = ref reference2;
						reference3.faceMouthYield = Mathf.Lerp((num2), (num3), (num4));
						storyFlowProceduralMouthVowelConfig.smoothness = 302929883;
						storyFlowProceduralMouthVowelConfig.volumeMin = -285188539;
						storyFlowProceduralMouthVowelConfig.volumeMax = 943836882;
						reference = storyFlowProceduralMouthVowelConfig;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_02e4:
					num11 = num10;
					reference16 = ref reference14;
					reference17 = ref reference12;
					num = 4;
					break;
					IL_01c2:
					num = 2;
					break;
					IL_0292:
					reference6 = ref reference5;
					reference7 = ref reference4;
					num = 11;
					break;
					IL_031a:
					num3 = num9;
					num2 = num7;
					reference3 = ref reference10;
					reference2 = ref reference8;
					num = 10;
					break;
					IL_02b2:
					num13 = num14;
					reference22 = ref reference24;
					reference21 = ref reference23;
					num = 7;
					break;
				}
			}
		}

		private static int ToTalkRowId(int rowId)
		{
						goto __obf_state_50_default;
			__obf_state_50_2:
				if (rowId < 200)
				{
					goto __obf_state_50_1;
				}
				goto IL_00c1;
			__obf_state_50_4:
				if (rowId >= 300)
				{
					goto IL_003c;
				}
				return rowId;
			__obf_state_50_3:
				if (rowId >= 200)
				{
					goto __obf_state_50_4;
				}
				goto IL_003c;
			__obf_state_50_1:
				return ExprUtility.Add((rowId), (ExprUtility.Add((-2060908889), (2060908989))));
			__obf_state_50_default:
				if (rowId >= ExprUtility.Add((-2060908889), (2060908989)))
				{
					goto __obf_state_50_2;
				}
				goto IL_00c1;
			__obf_state_50_0:
				{
					return 0;
				}
			IL_00c1:
				goto __obf_state_50_3;
			IL_003c:
				goto __obf_state_50_0;


		}

		private unsafe static string GetCloseBs(GameObject actor, int rowId, out float maxWeight)
		{
			int num = 1;
			StoryFlowFaceAssetVersionRoute.MouthVowelRow mouthVowelRow = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
					maxWeight = 1913848805;
					if (StoryFlowFaceAssetVersionRoute.TryGetMouthRow((GameObject)(actor), (rowId), out *(StoryFlowFaceAssetVersionRoute.MouthVowelRow*)((UIntPtr)(&mouthVowelRow))))
					{
						num = 0;
						break;
					}
					goto IL_0043;
				case 2:
					obj2 = StoryFlowProceduralMouthLubanConfigResolver.NormalizeBsName((string)(mouthVowelRow.closeBs));
					if (obj2 != null)
					{
						obj = obj2;
						num = 3;
						break;
					}
					goto IL_008b;
				case 0:
					if (!mouthVowelRow.isReady)
					{
						goto IL_0043;
					}
					num = 2;
					break;
				case 3:
					obj2 = obj;
					maxWeight = mouthVowelRow.closeMaxWeight;
					goto IL_008b;
				case 4:
					{
						return (string)obj;
					}
					IL_0043:
					return null;
					IL_008b:
					obj = obj2;
					num = 4;
					break;
				}
			}
		}

		private static string NormalizeBsName(string bsName)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (bsName.Equals("None", (StringComparison)5))
					{
						goto IL_0016;
					}
					return bsName;
				default:
					{
						if (!string.IsNullOrEmpty(bsName))
						{
							break;
						}
						goto IL_0016;
					}
					IL_0016:
					return null;
				}
				num = 0;
			}
		}

		unsafe bool IStoryFlowProceduralMouthConfigResolver.TryResolveConfig(GameObject actor, in StoryFlowProceduralMouthConfigClaim claim, out StoryFlowProceduralMouthVowelConfig config)
		{
			return ((StoryFlowProceduralMouthLubanConfigResolver)(this)).TryResolveConfig((GameObject)(actor), in *(StoryFlowProceduralMouthConfigClaim*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref claim)), out config);
		}
	}
}
