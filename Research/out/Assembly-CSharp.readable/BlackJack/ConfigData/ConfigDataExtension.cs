namespace BlackJack.ConfigData;

public static class ConfigDataExtension
{
	public static int GetAngerPoint(this ConfigDataPassiveSkillInfo p1)
	{
		if (p1.AngerSlot > 0)
		{
			ConfigDataSkillAngerSlotInfo configDataSkillAngerSlotInfo = ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(p1.AngerSlot);
			if (configDataSkillAngerSlotInfo != null)
			{
				return configDataSkillAngerSlotInfo.AngerSkillIds.IndexOf(p1.ID);
			}
		}
		return -1;
	}

	public static int GetAngerPoint(this ConfigDataSkillInfo p1)
	{
		if (p1.AngerSlot > 0)
		{
			ConfigDataSkillAngerSlotInfo configDataSkillAngerSlotInfo = ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(p1.AngerSlot);
			if (configDataSkillAngerSlotInfo != null)
			{
				return configDataSkillAngerSlotInfo.AngerSkillIds.IndexOf(p1.ID);
			}
		}
		return -1;
	}
}
