namespace BlackJack.ConfigData;

public static class ConfigDataExtension
{
	public static int GetAngerPoint(this ConfigDataPassiveSkillInfo _1)
	{
		if (_1.AngerSlot > 0)
		{
			ConfigDataSkillAngerSlotInfo configDataSkillAngerSlotInfo = ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(_1.AngerSlot);
			if (configDataSkillAngerSlotInfo != null)
			{
				return configDataSkillAngerSlotInfo.AngerSkillIds.IndexOf(_1.ID);
			}
		}
		return -1;
	}

	public static int GetAngerPoint(this ConfigDataSkillInfo _1)
	{
		if (_1.AngerSlot > 0)
		{
			ConfigDataSkillAngerSlotInfo configDataSkillAngerSlotInfo = ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(_1.AngerSlot);
			if (configDataSkillAngerSlotInfo != null)
			{
				return configDataSkillAngerSlotInfo.AngerSkillIds.IndexOf(_1.ID);
			}
		}
		return -1;
	}
}
