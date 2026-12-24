namespace StoryFlowSequencer
{
	public static class StoryFlowSequencerConfigManager
	{
		public static Func<IEnumerable<string>> GetAnchorNamesOverwrite { get; set; }

		public static Func<string, string> GetAnchorBoneNameMappingOverwrite { get; set; }

		public static Func<IReadOnlyList<StoryFlowPlacementSlotOption>> GetPlacementSlotOptionsOverwrite { get; set; }

		public static Func<int, string> GetCharacterPrefabPathOverwrite { get; set; }

		public static Func<int, string> GetCharacterAssetNameOverwrite { get; set; }

		public static Func<int, string> GetFaceDetailAssetKeyOverwrite { get; set; }

		public static Func<int, string> GetFaceDetailDisplayNameOverwrite { get; set; }

		public static Func<IReadOnlyList<StoryFlowFaceDetailOption>> GetFaceDetailOptionsOverwrite { get; set; }

		public static Func<int, string> GetBodyAnimationAssetKeyOverwrite { get; set; }

		public static Func<int, string> GetBodyAnimationDisplayNameOverwrite { get; set; }

		public static Func<IReadOnlyList<StoryFlowBodyAnimationOption>> GetBodyAnimationOptionsOverwrite { get; set; }

		public static Func<int, StoryFlowHandheldConfig?> GetHandheldConfigOverwrite { get; set; }

		public static Func<int, string> GetHandheldDisplayNameOverwrite { get; set; }

		public static Func<IReadOnlyList<StoryFlowHandheldOption>> GetHandheldOptionsOverwrite { get; set; }

		public static Func<int, int[]> GetBodyHandheldMappingOverwrite { get; set; }

		public static Func<GameObject, int, string> GetFaceUpperAnimationAssetKeyOverwrite { get; set; }

		public static Action<GameObject, int, List<string>> CollectFaceUpperAnimationDependencyKeysOverwrite { get; set; }

		public static Func<int, string> GetFaceUpperAnimationDisplayNameOverwrite { get; set; }

		public static Func<IReadOnlyList<StoryFlowAnimationAssetOption>> GetFaceUpperAnimationOptionsOverwrite { get; set; }

		public static Func<GameObject, int, string> GetFaceMouthAnimationAssetKeyOverwrite { get; set; }

		public static Action<GameObject, int, List<string>> CollectFaceMouthAnimationDependencyKeysOverwrite { get; set; }

		public static Func<int, string> GetFaceMouthAnimationDisplayNameOverwrite { get; set; }

		public static Func<IReadOnlyList<StoryFlowAnimationAssetOption>> GetFaceMouthAnimationOptionsOverwrite { get; set; }

		public static Func<int, string> GetBreathingAnimationAssetKeyOverwrite { get; set; }

		public static Func<int, string> GetBreathingAnimationDisplayNameOverwrite { get; set; }

		public static Func<IReadOnlyList<StoryFlowAnimationAssetOption>> GetBreathingAnimationOptionsOverwrite { get; set; }

		public static Func<int, string> GetPlacementPresetAssetKeyOverwrite { get; set; }

		public static Func<int, string> GetPlacementPresetDisplayNameOverwrite { get; set; }

		public static Func<IReadOnlyList<StoryFlowAnimationAssetOption>> GetPlacementPresetOptionsOverwrite { get; set; }

		public static string GetCharacterAssetName(int characterId)
		{
						goto __obf_state_211_default;
			__obf_state_211_default:
				if (characterId > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_211_0;
				}
				goto IL_0051;
			__obf_state_211_0:
				if (StoryFlowSequencerConfigManager.GetCharacterAssetNameOverwrite == null)
				{
					goto IL_0051;
				}
				goto __obf_state_211_2;
			__obf_state_211_2:
				{
					return StoryFlowSequencerConfigManager.GetCharacterAssetNameOverwrite(characterId);
				}
			IL_0051:
				return null;


		}

		public static string GetFaceDetailAssetKey(int faceDetailId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (StoryFlowSequencerConfigManager.GetFaceDetailAssetKeyOverwrite == null)
					{
						return null;
					}
					break;
				case 0:
					return StoryFlowSequencerConfigManager.GetFaceDetailAssetKeyOverwrite(faceDetailId);
				}
				num = 0;
			}
		}

		public static string GetFaceDetailDisplayName(int faceDetailId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (StoryFlowSequencerConfigManager.GetFaceDetailDisplayNameOverwrite == null)
					{
						return null;
					}
					break;
				case 0:
					return StoryFlowSequencerConfigManager.GetFaceDetailDisplayNameOverwrite(faceDetailId);
				}
				num = 0;
			}
		}

		public static IReadOnlyList<StoryFlowFaceDetailOption> GetFaceDetailOptions()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return StoryFlowSequencerConfigManager.GetFaceDetailOptionsOverwrite();
				}
				if (StoryFlowSequencerConfigManager.GetFaceDetailOptionsOverwrite != null)
				{
					num = 1;
					continue;
				}
				return Array.Empty<StoryFlowFaceDetailOption>();
			}
		}

		public static string GetBodyAnimationAssetKey(int bodyAnimationId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (StoryFlowSequencerConfigManager.GetBodyAnimationAssetKeyOverwrite == null)
					{
						return null;
					}
					break;
				case 0:
					return StoryFlowSequencerConfigManager.GetBodyAnimationAssetKeyOverwrite(bodyAnimationId);
				}
				num = 0;
			}
		}

		public static string GetBodyAnimationDisplayName(int bodyAnimationId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (StoryFlowSequencerConfigManager.GetBodyAnimationDisplayNameOverwrite == null)
					{
						return null;
					}
					break;
				case 0:
					return StoryFlowSequencerConfigManager.GetBodyAnimationDisplayNameOverwrite(bodyAnimationId);
				}
				num = 0;
			}
		}

		public static IReadOnlyList<StoryFlowBodyAnimationOption> GetBodyAnimationOptions()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return StoryFlowSequencerConfigManager.GetBodyAnimationOptionsOverwrite();
				}
				if (StoryFlowSequencerConfigManager.GetBodyAnimationOptionsOverwrite != null)
				{
					num = 0;
					continue;
				}
				return Array.Empty<StoryFlowBodyAnimationOption>();
			}
		}

		public static StoryFlowHandheldConfig? GetHandheldConfig(int handheldId)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return null;
				case 0:
					return StoryFlowSequencerConfigManager.GetHandheldConfigOverwrite(handheldId);
				}
				num = ((StoryFlowSequencerConfigManager.GetHandheldConfigOverwrite == null) ? 1 : 0);
			}
		}

		public static string GetHandheldDisplayName(int handheldId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (StoryFlowSequencerConfigManager.GetHandheldDisplayNameOverwrite == null)
					{
						return null;
					}
					break;
				case 0:
					return StoryFlowSequencerConfigManager.GetHandheldDisplayNameOverwrite(handheldId);
				}
				num = 0;
			}
		}

		public static IReadOnlyList<StoryFlowHandheldOption> GetHandheldOptions()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (StoryFlowSequencerConfigManager.GetHandheldOptionsOverwrite != null)
					{
						break;
					}
					return Array.Empty<StoryFlowHandheldOption>();
				case 0:
					return StoryFlowSequencerConfigManager.GetHandheldOptionsOverwrite();
				}
				num = 0;
			}
		}

		public static int[] GetBodyHandheldMapping(int bodyAnimationId)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (StoryFlowSequencerConfigManager.GetBodyHandheldMappingOverwrite == null)
					{
						return null;
					}
					break;
				case 1:
					return StoryFlowSequencerConfigManager.GetBodyHandheldMappingOverwrite(bodyAnimationId);
				}
				num = 1;
			}
		}

		public static string GetFaceUpperAnimationAssetKey(GameObject actor, int configId)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (StoryFlowSequencerConfigManager.GetFaceUpperAnimationAssetKeyOverwrite == null)
					{
						return null;
					}
					break;
				case 1:
					return StoryFlowSequencerConfigManager.GetFaceUpperAnimationAssetKeyOverwrite(actor, configId);
				}
				num = 1;
			}
		}

		public static void CollectFaceUpperAnimationDependencyKeys(GameObject actor, int configId, List<string> keys)
		{
			int num = 2;
			Action<GameObject, int, List<string>> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					action(actor, configId, keys);
					return;
				}
				Action<GameObject, int, List<string>> action2 = StoryFlowSequencerConfigManager.CollectFaceUpperAnimationDependencyKeysOverwrite;
				if (action2 == null)
				{
					action = action2;
					num = 0;
				}
				else
				{
					action = action2;
					num = 1;
				}
			}
		}

		public static string GetFaceUpperAnimationDisplayName(int configId)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (StoryFlowSequencerConfigManager.GetFaceUpperAnimationDisplayNameOverwrite == null)
					{
						return null;
					}
					break;
				case 1:
					return StoryFlowSequencerConfigManager.GetFaceUpperAnimationDisplayNameOverwrite(configId);
				}
				num = 1;
			}
		}

		public static IReadOnlyList<StoryFlowAnimationAssetOption> GetFaceUpperAnimationOptions()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return StoryFlowSequencerConfigManager.GetFaceUpperAnimationOptionsOverwrite();
				}
				if (StoryFlowSequencerConfigManager.GetFaceUpperAnimationOptionsOverwrite != null)
				{
					num = 1;
					continue;
				}
				return Array.Empty<StoryFlowAnimationAssetOption>();
			}
		}

		public static string GetFaceMouthAnimationAssetKey(GameObject actor, int configId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (StoryFlowSequencerConfigManager.GetFaceMouthAnimationAssetKeyOverwrite == null)
					{
						return null;
					}
					break;
				case 0:
					return StoryFlowSequencerConfigManager.GetFaceMouthAnimationAssetKeyOverwrite(actor, configId);
				}
				num = 0;
			}
		}

		public static void CollectFaceMouthAnimationDependencyKeys(GameObject actor, int configId, List<string> keys)
		{
			int num = 2;
			Action<GameObject, int, List<string>> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					action(actor, configId, keys);
					return;
				}
				Action<GameObject, int, List<string>> action2 = StoryFlowSequencerConfigManager.CollectFaceMouthAnimationDependencyKeysOverwrite;
				if (action2 == null)
				{
					action = action2;
					num = 1;
				}
				else
				{
					action = action2;
					num = 0;
				}
			}
		}

		public static string GetFaceMouthAnimationDisplayName(int configId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (StoryFlowSequencerConfigManager.GetFaceMouthAnimationDisplayNameOverwrite == null)
					{
						return null;
					}
					break;
				case 0:
					return StoryFlowSequencerConfigManager.GetFaceMouthAnimationDisplayNameOverwrite(configId);
				}
				num = 0;
			}
		}

		public static IReadOnlyList<StoryFlowAnimationAssetOption> GetFaceMouthAnimationOptions()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (StoryFlowSequencerConfigManager.GetFaceMouthAnimationOptionsOverwrite != null)
					{
						break;
					}
					return Array.Empty<StoryFlowAnimationAssetOption>();
				case 0:
					return StoryFlowSequencerConfigManager.GetFaceMouthAnimationOptionsOverwrite();
				}
				num = 0;
			}
		}

		public static string GetBreathingAnimationAssetKey(int configId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (StoryFlowSequencerConfigManager.GetBreathingAnimationAssetKeyOverwrite == null)
					{
						return null;
					}
					break;
				case 0:
					return StoryFlowSequencerConfigManager.GetBreathingAnimationAssetKeyOverwrite(configId);
				}
				num = 0;
			}
		}

		public static string GetBreathingAnimationDisplayName(int configId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (StoryFlowSequencerConfigManager.GetBreathingAnimationDisplayNameOverwrite == null)
					{
						return null;
					}
					break;
				case 0:
					return StoryFlowSequencerConfigManager.GetBreathingAnimationDisplayNameOverwrite(configId);
				}
				num = 0;
			}
		}

		public static IReadOnlyList<StoryFlowAnimationAssetOption> GetBreathingAnimationOptions()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (StoryFlowSequencerConfigManager.GetBreathingAnimationOptionsOverwrite != null)
					{
						break;
					}
					return Array.Empty<StoryFlowAnimationAssetOption>();
				case 0:
					return StoryFlowSequencerConfigManager.GetBreathingAnimationOptionsOverwrite();
				}
				num = 0;
			}
		}

		public static string GetPlacementPresetAssetKey(int presetId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (StoryFlowSequencerConfigManager.GetPlacementPresetAssetKeyOverwrite == null)
					{
						return null;
					}
					break;
				case 0:
					return StoryFlowSequencerConfigManager.GetPlacementPresetAssetKeyOverwrite(presetId);
				}
				num = 0;
			}
		}

		public static string GetPlacementPresetDisplayName(int presetId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (StoryFlowSequencerConfigManager.GetPlacementPresetDisplayNameOverwrite == null)
					{
						return null;
					}
					break;
				case 0:
					return StoryFlowSequencerConfigManager.GetPlacementPresetDisplayNameOverwrite(presetId);
				}
				num = 0;
			}
		}

		public static IReadOnlyList<StoryFlowAnimationAssetOption> GetPlacementPresetOptions()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (StoryFlowSequencerConfigManager.GetPlacementPresetOptionsOverwrite != null)
					{
						break;
					}
					return Array.Empty<StoryFlowAnimationAssetOption>();
				case 0:
					return StoryFlowSequencerConfigManager.GetPlacementPresetOptionsOverwrite();
				}
				num = 0;
			}
		}

		public static IReadOnlyList<StoryFlowPlacementSlotOption> GetPlacementSlotOptions()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (StoryFlowSequencerConfigManager.GetPlacementSlotOptionsOverwrite == null)
					{
						return null;
					}
					break;
				case 1:
					return StoryFlowSequencerConfigManager.GetPlacementSlotOptionsOverwrite();
				}
				num = 1;
			}
		}

		public static string GetCharacterPrefabPath(int characterId)
		{
						goto __obf_state_212_default;
			__obf_state_212_0:
				if (StoryFlowSequencerConfigManager.GetCharacterPrefabPathOverwrite != null)
				{
					goto __obf_state_212_2;
				}
				goto IL_0032;
			__obf_state_212_default:
				if (characterId > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_212_0;
				}
				goto IL_0032;
			__obf_state_212_2:
				{
					return StoryFlowSequencerConfigManager.GetCharacterPrefabPathOverwrite(characterId);
				}
			IL_0032:
				return null;


		}

		public static IEnumerable<string> GetAnchorNames()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (StoryFlowSequencerConfigManager.GetAnchorNamesOverwrite == null)
					{
						return null;
					}
					break;
				case 1:
					return StoryFlowSequencerConfigManager.GetAnchorNamesOverwrite();
				}
				num = 1;
			}
		}

		public static string GetAnchorBoneNameMapping(string anchorName)
		{
			int num = 3;
			object result = default;
			while (true)
			{
				string text;
				switch (num)
				{
				default:
					if (!string.IsNullOrEmpty(anchorName))
					{
						num = 2;
						break;
					}
					goto IL_0068;
				case 0:
					text = string.Empty;
					goto IL_007f;
				case 2:
					if (StoryFlowSequencerConfigManager.GetAnchorBoneNameMappingOverwrite == null)
					{
						goto IL_0068;
					}
					num = 1;
					break;
				case 1:
					text = StoryFlowSequencerConfigManager.GetAnchorBoneNameMappingOverwrite(anchorName);
					if (text == null)
					{
						result = text;
						num = 0;
						break;
					}
					goto IL_007f;
				case 4:
					{
						return (string)result;
					}
					IL_0068:
					return string.Empty;
					IL_007f:
					result = text;
					num = 4;
					break;
				}
			}
		}
	}
}
