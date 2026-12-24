namespace StoryFlowSequencer
{
	[CreateAssetMenu(menuName = "StoryFlowSequencer/BS组合配置", fileName = "StoryFlowBlendShapeCompositionConfig")]
	public sealed class StoryFlowBlendShapeCompositionConfig : ScriptableObject
	{
		[UnityEngine.Header("口型组合 (phoneme -> 基础 BS)")]
		public List<StoryFlowBlendShapeCompositionGroup> phonemeCompositions = new List<StoryFlowBlendShapeCompositionGroup>();

		[UnityEngine.Header("闭嘴 idle 组合")]
		public List<StoryFlowBlendShapeCompositionGroup> closeMouthCompositions = new List<StoryFlowBlendShapeCompositionGroup>();

		[UnityEngine.Header("通用表情组合")]
		public List<StoryFlowBlendShapeCompositionGroup> genericCompositions = new List<StoryFlowBlendShapeCompositionGroup>();

		[UnityEngine.Header("新旧绑定判定")]
		[Tooltip("旧版绑定的标志 BS：模型上存在其中任意一个即判为旧版")]
		public List<string> legacyCharacterSignatureBS = new List<string> { "Ao2", "Aa3", "I1", "UO", "U1", "Mouth_Smile4", "Mouth_M", "Mouth_W", "Mouth_UnHappy" };

		[Tooltip("新版绑定的标志 BS：不含旧版标志 BS 且命中数不少于下限时判为新版")]
		public List<string> newCharacterSignatureBS = new List<string>();

		[Tooltip("判定新版时 newCharacterSignatureBS 至少需要命中的个数")]
		public int newCharacterMinHitCount = 3;

		[UnityEngine.Header("新版绑定口型写出目标")]
		[Tooltip("新版绑定模型上接收口型组合写出的 SkinnedMeshRenderer：名称包含任一关键字（忽略大小写）")]
		public List<string> targetRendererKeywords = new List<string> { "Face", "Oral" };

		public unsafe bool TryGetTargets(string targetName, out List<StoryFlowBlendShapeCompositionEntry> entries)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!StoryFlowBlendShapeCompositionConfig.TryFindInList((List<StoryFlowBlendShapeCompositionGroup>)(closeMouthCompositions), (string)(targetName), out entries))
					{
						num = 0;
						break;
					}
					goto IL_0052;
				case 4:
					if (!StoryFlowBlendShapeCompositionConfig.TryFindInList((List<StoryFlowBlendShapeCompositionGroup>)(phonemeCompositions), (string)(targetName), out entries))
					{
						num = 1;
						break;
					}
					goto IL_0052;
				case 5:
					return (byte)(0) != 0;
				case 0:
					return StoryFlowBlendShapeCompositionConfig.TryFindInList((List<StoryFlowBlendShapeCompositionGroup>)(genericCompositions), (string)(targetName), out entries);
				default:
					entries = null;
					num = ((!string.IsNullOrEmpty(targetName)) ? 4 : 5);
					break;
				case 3:
					{
						return (byte)(1) != 0;
					}
					IL_0052:
					num = 3;
					break;
				}
			}
		}

		public void CollectLipSyncBaseBlendShapeNames(HashSet<string> results)
		{
			StoryFlowBlendShapeCompositionConfig.CollectFromList((List<StoryFlowBlendShapeCompositionGroup>)(phonemeCompositions), (HashSet<string>)(results));
			StoryFlowBlendShapeCompositionConfig.CollectFromList((List<StoryFlowBlendShapeCompositionGroup>)(closeMouthCompositions), (HashSet<string>)(results));
		}

		private static bool TryFindInList(List<StoryFlowBlendShapeCompositionGroup> list, string targetName, out List<StoryFlowBlendShapeCompositionEntry> entries)
		{
			int num = 1;
			StoryFlowBlendShapeCompositionGroup storyFlowBlendShapeCompositionGroup = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (storyFlowBlendShapeCompositionGroup.targetName == targetName)
					{
						num = 5;
						break;
					}
					goto IL_0032;
				case 5:
					entries = storyFlowBlendShapeCompositionGroup.entries;
					return (byte)(1) != 0;
				case 7:
					num2 += 1;
					goto IL_0071;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((num2 >= list.Count) ? 2 : 8);
					break;
				default:
					entries = null;
					num = ((list != null) ? 4 : 3);
					break;
				case 4:
					num2 = 0;
					goto IL_0071;
				case 8:
					storyFlowBlendShapeCompositionGroup = list[num2];
					if (storyFlowBlendShapeCompositionGroup != null)
					{
						num = 0;
						break;
					}
					goto IL_0032;
				case 2:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0071:
					num = 6;
					break;
					IL_0032:
					num = 7;
					break;
				}
			}
		}

		private static void CollectFromList(List<StoryFlowBlendShapeCompositionGroup> list, HashSet<string> results)
		{
			if (list == null)
			{
				return;
			}
			string blendShape = default;
			StoryFlowBlendShapeCompositionGroup storyFlowBlendShapeCompositionGroup = default;
			int num2 = default;
			int num3 = default;
						goto __obf_state_242_default;
			__obf_state_242_5:
				blendShape = storyFlowBlendShapeCompositionGroup.entries[num2].blendShape;
				if (!string.IsNullOrEmpty(blendShape))
				{
					goto __obf_state_242_8;
				}
				goto IL_00b6;
			__obf_state_242_default:
				num3 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00d5;
			__obf_state_242_7:
				if (storyFlowBlendShapeCompositionGroup.entries != null)
				{
					goto __obf_state_242_6;
				}
				goto IL_0166;
			__obf_state_242_1:
				storyFlowBlendShapeCompositionGroup = list[num3];
				if (storyFlowBlendShapeCompositionGroup != null)
				{
					goto __obf_state_242_7;
				}
				goto IL_0166;
			__obf_state_242_0:
				if (num3 < list.Count)
				{
					goto __obf_state_242_1;
				}
				return;
			__obf_state_242_4:
				num3 = ExprUtility.Add((num3), (1));
				goto IL_00d5;
			__obf_state_242_6:
				num2 = 0;
				goto IL_00aa;
			__obf_state_242_3:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00aa;
			__obf_state_242_9:
				if (num2 < storyFlowBlendShapeCompositionGroup.entries.Count)
				{
					goto __obf_state_242_5;
				}
				goto IL_0166;
			__obf_state_242_8:
				{
					((HashSet<string>)(results)).Add((string)(blendShape));
					goto IL_00b6;
				}
			IL_00aa:
				goto __obf_state_242_9;
			IL_00d5:
				goto __obf_state_242_0;
			IL_00b6:
				goto __obf_state_242_3;
			IL_0166:
				goto __obf_state_242_4;


		}
	}
}
