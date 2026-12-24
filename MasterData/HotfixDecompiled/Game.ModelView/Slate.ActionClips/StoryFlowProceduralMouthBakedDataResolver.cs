namespace Slate.ActionClips
{
	public static class StoryFlowProceduralMouthBakedDataResolver
	{
		private static readonly HashSet<int> _loggedBakedDataFailureIds = new HashSet<int>();

		private static readonly HashSet<int> _loggedDialogueInfoFailureIds = new HashSet<int>();

		public static Func<Transform, int, BakedData> ResolveOverwrite { get; set; }

		public static Func<Transform, int, StoryFlowProceduralMouthDialogueInfo> DialogueInfoResolveOverwrite { get; set; }

		public static bool TryResolve(Transform clipTransform, int dialogueId, out BakedData bakedData)
		{
			Func<Transform, int, BakedData> func = default;
			Exception ex2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				default:
					bakedData = null;
					func = StoryFlowProceduralMouthBakedDataResolver.ResolveOverwrite;
					if (func != null)
					{
						num = 0;
						break;
					}
					goto IL_001a;
				case 0:
					{
						if (dialogueId <= 0)
						{
							goto IL_001a;
						}
						try
						{
							switch (0)
							{
							default:
								bakedData = func(clipTransform, dialogueId);
								break;
							}
						}
						catch (Exception ex)
						{
							num = 0;
														goto __obf_state_691_2;
							__obf_state_691_1:
								StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("[ProceduralMouth] BakedData 解析异常：dialogueId="), (dialogueId), (string)(" 委托="), (string)(func.Method.Name), (string)(" 异常="), (string)(ex2.Message))), (UnityEngine.Object)(clipTransform));
								goto IL_00df;
							__obf_state_691_default:
								ex2 = ex;
								if (((HashSet<int>)(_loggedBakedDataFailureIds)).Add((dialogueId)))
								{
									goto __obf_state_691_1;
								}
								goto IL_00df;
							__obf_state_691_2:
								{
									return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								}
							IL_00df:
								goto __obf_state_691_2;


						}
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								return (byte)(0) != 0;
							case 1:
								return ((BakedData)(bakedData)).isValid;
							}
							num = ((UnityEngine.Object)(bakedData) != (UnityEngine.Object)(null) ? 1 : 0);
						}
					}
					IL_001a:
					num = 1;
					break;
				}
			}
		}

		public static bool TryGetDialogueInfo(Transform clipTransform, int dialogueId, out StoryFlowProceduralMouthDialogueInfo info)
		{
			Func<Transform, int, StoryFlowProceduralMouthDialogueInfo> func = default;
			Exception ex2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (dialogueId <= 0)
					{
						goto IL_0022;
					}
					try
					{
						switch (0)
						{
						default:
							info = func(clipTransform, dialogueId);
							break;
						}
					}
					catch (Exception ex)
					{
						num = 0;
												goto __obf_state_692_1;
						__obf_state_692_default:
							ex2 = ex;
							if (((HashSet<int>)(_loggedDialogueInfoFailureIds)).Add((dialogueId)))
							{
								goto __obf_state_692_1;
							}
							goto IL_00af;
						__obf_state_692_1:
							StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("[ProceduralMouth] 对话信息查询异常：dialogueId="), (dialogueId), (string)(" 委托="), (string)(func.Method.Name), (string)(" 异常="), (string)(ex2.Message))), (UnityEngine.Object)(clipTransform));
							goto IL_00af;
						__obf_state_692_2:
							{
								return (byte)(0) != 0;
							}
						IL_00af:
							goto __obf_state_692_2;


					}
					return 0 switch
					{
						_ => info.groupId > 0, 
					};
				case 2:
					return (byte)(0) != 0;
				default:
					{
						info = default;
						func = StoryFlowProceduralMouthBakedDataResolver.DialogueInfoResolveOverwrite;
						if (func != null)
						{
							num = 0;
							break;
						}
						goto IL_0022;
					}
					IL_0022:
					num = 2;
					break;
				}
			}
		}
	}
}
