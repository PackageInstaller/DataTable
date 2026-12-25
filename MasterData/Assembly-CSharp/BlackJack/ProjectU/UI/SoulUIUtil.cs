using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using ProjectU.LogicComp.DataStruct;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public static class SoulUIUtil
{
	public enum SoulsItemState
	{
		Normal,
		Recommend,
		Tong
	}

	private static List<ConfigDataSoulSuitInfo> s_soulSuitFilterLst = null;

	private static List<SoulItemInfo> s_soulItems = new List<SoulItemInfo>(3);

	public static void ShowSuitText(CommonUIStateController p1, Text p2, string p3, bool p4)
	{
		p2.text = p3;
		if (string.IsNullOrEmpty(p3))
		{
			p1.SetActiveSafely(p2: false);
		}
		else
		{
			p1.SetToUIStateExtra(p4 ? "Normal" : "Grey", p2: true);
		}
	}

	public static bool IsActiveSoulSuit(List<SoulItemInfo> p1, SoulItemInfo p2)
	{
		return IsActiveSoulSuit(p1, p2.Config.SuitGroupId);
	}

	public static bool IsActiveSoulSuit(List<SoulItemInfo> p1, int p2)
	{
		for (int i = 0; i < p1.Count; i++)
		{
			if (p1.get_Item(i) != null && p1.get_Item(i).Config.SuitGroupId == p2)
			{
				return true;
			}
		}
		return false;
	}

	public static int GetSoulSuitProp(List<SoulItemInfo> p1, SoulItemInfo p2, ref int p3)
	{
		int num = CommonActorCompWeapon._0024iv(p1, ref p3);
		if (num <= 0)
		{
			p3 = 0;
			if (p2 != null)
			{
				num = GetSuitId(p2);
			}
		}
		else
		{
			if (p2 == null)
			{
				return num;
			}
			bool flag = true;
			ConfigDataSoulSuitInfo configDataSoulSuitInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(num);
			if (configDataSoulSuitInfo != null)
			{
				if (configDataSoulSuitInfo.Group != p2.Config.SuitGroupId)
				{
					flag = false;
				}
			}
			else
			{
				flag = false;
			}
			if (!flag)
			{
				p3 = 0;
				num = GetSuitId(p2);
			}
		}
		return num;
	}

	public static int GetSuitId(SoulItemInfo p1)
	{
		ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.m_itemId);
		foreach (KeyValuePair<int, ConfigDataSoulSuitInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSoulSuitInfo())
		{
			if (item.Value.Group == p1.Config.SuitGroupId)
			{
				return item.Key;
			}
		}
		return 0;
	}

	public static void ClearConfigDataCacheForGM()
	{
		s_soulSuitFilterLst = null;
	}

	public static List<ConfigDataSoulSuitInfo> SoulSuitFilterLst()
	{
		if (s_soulSuitFilterLst == null)
		{
			s_soulSuitFilterLst = new List<ConfigDataSoulSuitInfo>();
			foreach (KeyValuePair<int, ConfigDataSoulStoneInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSoulStoneInfo())
			{
				int soulNameId = item.Value.SoulNameId;
				ConfigDataSoulSuitInfo configDataSoulSuitInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(soulNameId);
				if (configDataSoulSuitInfo != null && !configDataSoulSuitInfo.IsHide && !s_soulSuitFilterLst.Contains(configDataSoulSuitInfo))
				{
					s_soulSuitFilterLst.Add(configDataSoulSuitInfo);
				}
			}
			s_soulSuitFilterLst.Sort((ConfigDataSoulSuitInfo p1, ConfigDataSoulSuitInfo p2) =>
			{
				int num = p1.SortPriority - p2.SortPriority;
				return (num != 0) ? num : (p1.ID - p2.ID);
			});
		}
		return s_soulSuitFilterLst;
	}

	public static List<SoulItemInfo> ConvertSoulPlanToItems(SoulPlanInfo p1)
	{
		s_soulItems.Clear();
		if (p1.m_soulInstanceIds == null)
		{
			return s_soulItems;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		for (int i = 0; i < p1.m_soulInstanceIds.Length; i++)
		{
			s_soulItems.Add(projectUPlayerContext.GamePlayer._0024LiD<SoulItemInfo>(p1.m_soulInstanceIds[i]));
		}
		return s_soulItems;
	}

	public static List<SoulItemInfo> ConvertSoulPlanToItems(long[] p1)
	{
		s_soulItems.Clear();
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		for (int i = 0; i < p1.Length; i++)
		{
			s_soulItems.Add(projectUPlayerContext.GamePlayer._0024LiD<SoulItemInfo>(p1[i]));
		}
		return s_soulItems;
	}

	public static bool GetRandomPropScope(int p1, PropertiesId p2, ref int p3, ref int p4)
	{
		ConfigDataSoulStoneInfo cfg = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(p1);
		if (cfg == null)
		{
			return false;
		}
		IEnumerable<KeyValuePair<int, ConfigDataSoulRandomPropertyInfo>> enumerable = from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataSoulRandomPropertyInfo()
			where keyValuePair.Value.GroupId == cfg.RandomPropertyGroupId && keyValuePair.Value.PropertyId == p2 && keyValuePair.Value.Weight > 0
			select keyValuePair;
		p3 = int.MaxValue;
		p4 = 0;
		foreach (KeyValuePair<int, ConfigDataSoulRandomPropertyInfo> item in enumerable)
		{
			if (item.Value.PropertyValue > p4)
			{
				p4 = item.Value.PropertyValue;
			}
			if (item.Value.PropertyValue < p3)
			{
				p3 = item.Value.PropertyValue;
			}
		}
		if (p3 > p4)
		{
			return false;
		}
		return true;
	}

	public static bool IsPropFull(SoulItemInfo p1, PropertiesId p2, int p3)
	{
		int num = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024Yud(p1, (int)p2);
		return p3 >= num;
	}

	public static SoulsItemState GetSoulItemState(WeaponInfo p1, ConfigDataSoulSuitInfo p2, int p3 = 0)
	{
		SoulsItemState result = SoulsItemState.Normal;
		if (p1 == null)
		{
			return result;
		}
		if (IsActiveSoulSuit((from keyValuePair in GameStaticVar.gamePlayer._0024snD(p1.CharacterId)._0024iNd()
			select keyValuePair.Value).ToList(), p2.Group))
		{
			result = SoulsItemState.Tong;
		}
		else
		{
			ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1.CharacterId);
			if (configDataCharacterBaseInfo != null)
			{
				for (int num = 0; num < configDataCharacterBaseInfo.RecommendSoul.Count; num++)
				{
					ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(configDataCharacterBaseInfo.RecommendSoul.get_Item(num));
					if (configDataSoulStoneInfo != null && configDataSoulStoneInfo.SuitGroupId == p2.Group)
					{
						result = SoulsItemState.Recommend;
						break;
					}
				}
			}
		}
		return result;
	}

	public static bool IsFixSoul(int p1)
	{
		return ConfigDataLoader.Instance.GetAllConfigDataFixSoulStoneInfo().ContainsKey(p1);
	}

	public static string GetSoulCircleBg(int p1)
	{
		if (IsFixSoul(p1))
		{
			return "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/Hunshi_01.png@Hunshi_01";
		}
		return "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/Frame_00_1.png@Frame_00_1";
	}

	public static string GetSoulTagBg(int p1)
	{
		if (IsFixSoul(p1))
		{
			return "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/Hunshi_02.png@Hunshi_02";
		}
		return "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/Border_SoulNameBG.png@Border_SoulNameBG";
	}

	public static void GetSoulAllPossiblePropIds(int p1, ref List<int> p2)
	{
		if (p2 == null)
		{
			p2 = new List<int>();
		}
		p2.Clear();
		foreach (KeyValuePair<int, List<ConfigDataSoulRandomPropertyInfo>> item in ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(p1).SubGroup2Info)
		{
			foreach (ConfigDataSoulRandomPropertyInfo item2 in item.Value)
			{
				int propertyId = (int)item2.PropertyId;
				if (!p2.Contains(propertyId))
				{
					p2.Add(propertyId);
				}
			}
		}
	}
}
