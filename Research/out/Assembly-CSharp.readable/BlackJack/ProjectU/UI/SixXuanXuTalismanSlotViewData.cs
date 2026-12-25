using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuTalismanSlotViewData
{
	public int TalismanId;

	public ConfigDataSixXuanXuTalismanSlotInfo SlotConfig;

	public bool IsUnlocked;

	public bool IsSelected;

	public string LockDesc
	{
		get
		{
			if (SlotConfig == null)
			{
				return string.Empty;
			}
			return SlotConfig.UnlockDesc;
		}
	}

	public ConfigDataSixXuanXuTalismanInfo TalismanConfig
	{
		get
		{
			if (TalismanId > 0)
			{
				return ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(TalismanId);
			}
			return null;
		}
	}
}
