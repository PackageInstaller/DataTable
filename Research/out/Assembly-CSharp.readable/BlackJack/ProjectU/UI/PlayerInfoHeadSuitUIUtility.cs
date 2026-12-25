using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class PlayerInfoHeadSuitUIUtility
{
	public static bool TryGetSuitByHeadPortrait(int p1, bool p2, out ConfigDataHeadFrameNameplateSuitInfo p3)
	{
		p3 = null;
		if (p1 == 0)
		{
			return false;
		}
		return TryFindSuitConfig((ConfigDataHeadFrameNameplateSuitInfo configDataHeadFrameNameplateSuitInfo) => (!p2) ? (configDataHeadFrameNameplateSuitInfo.CharId == p1) : (configDataHeadFrameNameplateSuitInfo.CustomCharId == p1), out p3);
	}

	public static bool TryGetSuitByHeadFrame(int p1, out ConfigDataHeadFrameNameplateSuitInfo p2)
	{
		p2 = null;
		if (p1 == 0)
		{
			return false;
		}
		return TryFindSuitConfig((ConfigDataHeadFrameNameplateSuitInfo configDataHeadFrameNameplateSuitInfo) => configDataHeadFrameNameplateSuitInfo.HeadFrameId == p1, out p2);
	}

	public static bool TryGetSuitByNameplate(int p1, out ConfigDataHeadFrameNameplateSuitInfo p2)
	{
		p2 = null;
		if (p1 == 0)
		{
			return false;
		}
		return TryFindSuitConfig((ConfigDataHeadFrameNameplateSuitInfo configDataHeadFrameNameplateSuitInfo) => configDataHeadFrameNameplateSuitInfo.NameplateId == p1, out p2);
	}

	public static bool TryGetSuitHeadPortraitId(ConfigDataHeadFrameNameplateSuitInfo p1, out int p2, out bool p3)
	{
		p2 = 0;
		p3 = false;
		if (p1 == null || (p1.CharId == 0 && p1.CustomCharId == 0) || (p1.CharId != 0 && p1.CustomCharId != 0))
		{
			return false;
		}
		if (p1.CustomCharId != 0)
		{
			p2 = p1.CustomCharId;
			p3 = true;
			return true;
		}
		p2 = p1.CharId;
		return true;
	}

	public static bool IsSuitConfigValid(ConfigDataHeadFrameNameplateSuitInfo p1)
	{
		if (p1 != null && (p1.CharId != 0 || p1.CustomCharId != 0) && (p1.CharId == 0 || p1.CustomCharId == 0))
		{
			if (p1.HeadFrameId == 0)
			{
				return p1.NameplateId != 0;
			}
			return true;
		}
		return false;
	}

	public static bool IsHeadPortraitAvailable(int p1, bool p2, ProjectUPlayerContext p3)
	{
		int p4;
		return IsHeadPortraitAvailable(p1, p2, p3, out p4);
	}

	public static bool IsHeadPortraitAvailable(int p1, bool p2, ProjectUPlayerContext p3, out int p4)
	{
		p4 = 0;
		if (p3 == null || p3.GamePlayer == null || p1 == 0)
		{
			return false;
		}
		if (p2)
		{
			if (ConfigDataLoader.Instance.GetConfigDataCustomizedHeadInfo(p1) != null)
			{
				return p3.GamePlayer._0024EKD().Contains(p1);
			}
			return false;
		}
		return p3.GamePlayer._0024snD(p1) != null;
	}

	public static bool IsHeadFrameAvailable(int p1, ProjectUPlayerContext p2)
	{
		int p3;
		return IsHeadFrameAvailable(p1, p2, out p3);
	}

	public static bool IsHeadFrameAvailable(int p1, ProjectUPlayerContext p2, out int p3)
	{
		p3 = 0;
		if (p2 == null || p2.GamePlayer == null || p1 == 0)
		{
			return false;
		}
		if (p2.GamePlayer._0024eKD().Contains(p1))
		{
			return true;
		}
		p3 = -13;
		return false;
	}

	public static bool IsNameplateAvailable(int p1, ProjectUPlayerContext p2)
	{
		int p3;
		return IsNameplateAvailable(p1, p2, out p3);
	}

	public static bool IsNameplateAvailable(int p1, ProjectUPlayerContext p2, out int p3)
	{
		p3 = 0;
		if (p2 == null || p2.GamePlayer == null || p1 == 0)
		{
			return false;
		}
		if (p2.GamePlayer._0024izD().EquipTitleId != p1)
		{
			return p2.GamePlayer._0024jID(p1, out p3);
		}
		return true;
	}

	public static string GetHeadPortraitName(int p1)
	{
		if (p1 == 0)
		{
			return string.Empty;
		}
		ConfigDataCustomizedHeadInfo configDataCustomizedHeadInfo = ConfigDataLoader.Instance.GetConfigDataCustomizedHeadInfo(p1);
		if (configDataCustomizedHeadInfo != null)
		{
			return configDataCustomizedHeadInfo.Name;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		if (configDataCharacterInfo != null)
		{
			return configDataCharacterInfo.Name;
		}
		return string.Empty;
	}

	public static string GetHeadFrameName(int p1)
	{
		ConfigDataHeadFrameInfo configDataHeadFrameInfo = ConfigDataLoader.Instance.GetConfigDataHeadFrameInfo(p1);
		if (configDataHeadFrameInfo != null)
		{
			return configDataHeadFrameInfo.Name;
		}
		return string.Empty;
	}

	public static string GetNameplateName(int p1)
	{
		ConfigDataNameplateInfo configDataNameplateInfo = ConfigDataLoader.Instance.GetConfigDataNameplateInfo(p1);
		if (configDataNameplateInfo != null)
		{
			return configDataNameplateInfo.Name;
		}
		return string.Empty;
	}

	public static void ShowUnavailableTip(int p1, StringTableId p2)
	{
		if (p1 != 0 && p1 != 3002)
		{
			TipWindowUITask.ShowTipWindow(p1, TipWindowUITask.TipType.Normal);
		}
		else
		{
			TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_PlayerInfoHeadSuitNotOwnedTip.GetString(), p2.GetString()));
		}
	}

	private static bool TryFindSuitConfig(Func<ConfigDataHeadFrameNameplateSuitInfo, bool> p1, out ConfigDataHeadFrameNameplateSuitInfo p2)
	{
		p2 = null;
		Dictionary<int, ConfigDataHeadFrameNameplateSuitInfo> allConfigDataHeadFrameNameplateSuitInfo = ConfigDataLoader.Instance.GetAllConfigDataHeadFrameNameplateSuitInfo();
		if (p1 == null || allConfigDataHeadFrameNameplateSuitInfo == null)
		{
			return false;
		}
		foreach (KeyValuePair<int, ConfigDataHeadFrameNameplateSuitInfo> item in allConfigDataHeadFrameNameplateSuitInfo)
		{
			if (IsSuitConfigValid(item.Value) && p1(item.Value))
			{
				p2 = item.Value;
				return true;
			}
		}
		return false;
	}
}
