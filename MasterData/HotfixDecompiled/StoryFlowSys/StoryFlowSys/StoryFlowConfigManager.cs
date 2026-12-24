namespace StoryFlowSys
{
	public static class StoryFlowConfigManager
	{
		public static bool HasRegister;

		public static Func<int, string> GetStationTemplateFileNameByIDOverwrite { get; set; }

		public static Func<int, float> GetCharacterHeightByCharacterIDOverwrite { get; set; }

		public static Func<int, StationTemplateType> GetStationTemplateTypeByIDOverwrite { get; set; }

		public static Func<int, string> GetDerCamGroupTagOverwrite { get; set; }

		public static Func<string, string> GetBoneNameMappingOverwrite { get; set; }

		public static Func<int, string> GetCameraNameByIDOverwrite { get; set; }

		public static Func<AnimTransPlayableConfig> GetAnimTransPlayableConfigOverwrite { get; set; }

		public static AnimTransPlayableConfig GetAnimTransPlayableConfig()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return StoryFlowConfigManager.GetAnimTransPlayableConfigOverwrite();
				}
				if (StoryFlowConfigManager.GetAnimTransPlayableConfigOverwrite != null)
				{
					num = 1;
					continue;
				}
				return null;
			}
		}

		public static string GetStationTemplateFileNameByID(int templateID)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return StoryFlowConfigManager.GetStationTemplateFileNameByIDOverwrite(templateID);
				}
				if (StoryFlowConfigManager.GetStationTemplateFileNameByIDOverwrite != null)
				{
					num = 1;
					continue;
				}
				return "";
			}
		}

		public static float GetCharacterHeightByCharacterID(int characterID)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (StoryFlowConfigManager.GetCharacterHeightByCharacterIDOverwrite != null)
					{
						break;
					}
					return -1069793968;
				case 0:
					return StoryFlowConfigManager.GetCharacterHeightByCharacterIDOverwrite(characterID);
				}
				num = 0;
			}
		}

		public static StationTemplateType GetStationTemplateTypeByID(int templateID)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return StoryFlowConfigManager.GetStationTemplateTypeByIDOverwrite(templateID);
				case 1:
					return (StationTemplateType)(21);
				}
				num = ((StoryFlowConfigManager.GetStationTemplateTypeByIDOverwrite != null) ? 2 : 1);
			}
		}

		public static string GetDerCamGroupTag(int baseTemplateID)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return StoryFlowConfigManager.GetDerCamGroupTagOverwrite(baseTemplateID);
				}
				if (StoryFlowConfigManager.GetDerCamGroupTagOverwrite != null)
				{
					num = 1;
					continue;
				}
				return "";
			}
		}

		public static string GetBoneNameMapping(string boneName)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return StoryFlowConfigManager.GetBoneNameMappingOverwrite(boneName);
				}
				if (StoryFlowConfigManager.GetBoneNameMappingOverwrite != null)
				{
					num = 0;
					continue;
				}
				return "";
			}
		}

		public static string GetCameraNameByID(int CamID)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (StoryFlowConfigManager.GetCameraNameByIDOverwrite != null)
					{
						break;
					}
					return "";
				case 0:
					return StoryFlowConfigManager.GetCameraNameByIDOverwrite(CamID);
				}
				num = 0;
			}
		}
	}
}
