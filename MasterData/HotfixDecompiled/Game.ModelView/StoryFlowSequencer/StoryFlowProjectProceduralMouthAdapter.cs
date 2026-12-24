namespace StoryFlowSequencer
{
	internal static class StoryFlowProjectProceduralMouthAdapter
	{
		private static readonly HashSet<int> _loggedMouthResolveFailureIds = new HashSet<int>();

		internal unsafe static BakedData ResolveProceduralMouthBakedData(Transform clipTransform, int dialogueId)
		{
			int num = 0;
			DialogueText dialogueText = default;
			string text = default;
			BakedData bakedData = default;
			while (true)
			{
				BakedData bakedData2;
				switch (num)
				{
				case 4:
					StoryFlowProjectProceduralMouthAdapter.LogMouthResolveFailure((dialogueId), (string)("对话行 WwiseID 为空"));
					return null;
				case 3:
					StoryFlowProjectProceduralMouthAdapter.LogMouthResolveFailure((dialogueId), (string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("WwiseID 无数字段，无法解析分桶路径："), (string)(((DialogueText)(dialogueText)).WwiseID))));
					return null;
				default:
					num = (StoryFlowProjectProceduralMouthAdapter.TryResolveProceduralMouthDialogueCfg((Transform)(clipTransform), (dialogueId), out *(DialogueText*)((UIntPtr)(&dialogueText))) ? 8 : 6);
					break;
				case 5:
					num = ((!StoryFlowProjectProceduralMouthAdapter.TryBuildBucketedLipsyncKey((string)(((DialogueText)(dialogueText)).WwiseID), out *(string*)((UIntPtr)(&text)))) ? 3 : 2);
					break;
				case 6:
					StoryFlowProjectProceduralMouthAdapter.LogMouthResolveFailure((dialogueId), (string)("对话表查不到该 ID（所属角色行与 None 行均未命中）"));
					return null;
				case 8:
					num = ((!string.IsNullOrEmpty(((DialogueText)(dialogueText)).WwiseID)) ? 5 : 4);
					break;
				case 7:
					bakedData2 = bakedData;
					StoryFlowProjectProceduralMouthAdapter.LogMouthResolveFailure((dialogueId), (string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("口型资产加载失败 key="), (string)(text))));
					goto IL_0147;
				case 2:
					bakedData2 = StoryFlowSequencerResourceManager.LoadSync<BakedData>((string)(text));
					if ((UnityEngine.Object)(bakedData2) == (UnityEngine.Object)(null))
					{
						bakedData = bakedData2;
						num = 7;
						break;
					}
					goto IL_0147;
				case 1:
					{
						return bakedData;
					}
					IL_0147:
					bakedData = bakedData2;
					num = 1;
					break;
				}
			}
		}

		private static bool TryBuildBucketedLipsyncKey(string wwiseId, out string key)
		{
			int num = 6;
			string text = default;
			string[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					text = array[num2];
					if (text.Length >= 3)
					{
						num = 3;
						break;
					}
					goto IL_0038;
				case 0:
					key = StoryFlowSequencer.StoryFlowStringUtility.Format((string)("LipsyncPrebake/{0}/{1}/{2}.asset"), (string)(array[num2 - ExprUtility.Xor((-2097817526), (-2097817525))]), (string)(text.Substring(ExprUtility.Multiply((-1691519837), (0)), 3)), (string)(wwiseId));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
				{
					if (long.TryParse(text, out var _))
					{
						num = 0;
						break;
					}
					goto IL_0038;
				}
				case 2:
					num = ((num2 >= array.Length) ? 5 : 1);
					break;
				default:
					array = wwiseId.Split((char)(95), (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00ea;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00ea;
				case 5:
					{
						key = null;
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00ea:
					num = 2;
					break;
					IL_0038:
					num = 4;
					break;
				}
			}
		}

		private static void LogMouthResolveFailure(int dialogueId, string reason)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((HashSet<int>)(_loggedMouthResolveFailureIds)).Add((dialogueId)))
					{
						break;
					}
					return;
				case 1:
					StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("[ProceduralMouth] 口型数据解析失败 对话"), (dialogueId), (string)("："), (string)(reason))), (UnityEngine.Object)(null));
					return;
				}
				num = 1;
			}
		}

		internal unsafe static StoryFlowProceduralMouthDialogueInfo GetProceduralMouthDialogueInfo(Transform clipTransform, int dialogueId)
		{
			int num = 0;
			DialogueText dialogueText = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = (StoryFlowProjectProceduralMouthAdapter.TryResolveProceduralMouthDialogueCfg((Transform)(clipTransform), (dialogueId), out *(DialogueText*)((UIntPtr)(&dialogueText))) ? 1 : 2);
					break;
				case 2:
					return default;
				case 1:
					return new StoryFlowProceduralMouthDialogueInfo
					{
						groupId = ((DialogueText)(dialogueText)).GroupID,
						uiTypeName = ((DialogueText)(dialogueText)).UI.ToString(),
						speakerName = ((DialogueText)(dialogueText)).SpeakerName,
						dialogueText = ((DialogueText)(dialogueText)).Dialogue,
						wwiseId = ((DialogueText)(dialogueText)).WwiseID,
						memo = ((DialogueText)(dialogueText)).Memo
					};
				}
			}
		}

		private static bool TryResolveProceduralMouthDialogueCfg(Transform clipTransform, int dialogueId, out DialogueText dialogueCfg)
		{
			int num = 0;
			DialogueActorGroup dialogueActorGroup = default;
			object obj = default;
			IPCharacterEnum iPCharacterEnum = default;
			CCharacter cCharacter = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 5:
					dialogueActorGroup = (DialogueActorGroup)obj;
					iPCharacterEnum = (IPCharacterEnum)(0);
					if ((UnityEngine.Object)(dialogueActorGroup) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_009d;
				case 7:
					obj2 = ((UnityEngine.Component)(((Transform)(clipTransform)).parent)).GetComponent<DialogueActorGroup>();
					goto IL_026a;
				case 11:
					if (((Tables)(CfgManager.tables)).TbDialogue == null)
					{
						goto IL_01a7;
					}
					num = 13;
					break;
				case 6:
					dialogueCfg = ((TbDialogue)(((Tables)(CfgManager.tables)).TbDialogue)).Get((dialogueId), (IPCharacterEnum)((int)iPCharacterEnum));
					if (dialogueCfg == null && iPCharacterEnum != IPCharacterEnum.None)
					{
						num = 4;
						break;
					}
					goto IL_0049;
				case 3:
					if (CfgManager.tables != null)
					{
						num = 11;
						break;
					}
					goto IL_01a7;
				case 8:
					if (!(UnityEngine.Object)(((Transform)(clipTransform)).parent) != (UnityEngine.Object)(null))
					{
						goto IL_01a1;
					}
					num = 7;
					break;
				case 4:
					dialogueCfg = ((TbDialogue)(((Tables)(CfgManager.tables)).TbDialogue)).Get((dialogueId), (IPCharacterEnum)(ExprUtility.Multiply((-1691519837), (0))));
					goto IL_0049;
				case 10:
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((dialogueActorGroup.CharacterID));
					if (cCharacter != null)
					{
						num = 9;
						break;
					}
					goto IL_009d;
				default:
					dialogueCfg = null;
					if (dialogueId > 0)
					{
						num = 3;
						break;
					}
					goto IL_01a7;
				case 9:
					iPCharacterEnum = ((CCharacter)(cCharacter)).IpId;
					goto IL_009d;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					if ((UnityEngine.Object)(clipTransform) != (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_01a1;
				case 1:
					if (dialogueActorGroup.CharacterID > 0)
					{
						num = 10;
						break;
					}
					goto IL_009d;
				case 2:
					{
						return dialogueCfg != null;
					}
					IL_0049:
					num = 2;
					break;
					IL_01a7:
					num = 12;
					break;
					IL_01a1:
					obj2 = null;
					goto IL_026a;
					IL_009d:
					num = 6;
					break;
					IL_026a:
					obj = obj2;
					num = 5;
					break;
				}
			}
		}
	}
}
