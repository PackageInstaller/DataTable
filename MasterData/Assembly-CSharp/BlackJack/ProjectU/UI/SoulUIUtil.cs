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

	public static void ShowSuitText(CommonUIStateController _1, Text _1, string _1, bool _1)
	{
		_1.text = _1;
		if (string.IsNullOrEmpty(_1))
		{
			_1.SetActiveSafely(_1: false);
		}
		else
		{
			_1.SetToUIStateExtra(_1 ? "Normal" : "Grey", true);
		}
	}

	public static bool IsActiveSoulSuit(List<SoulItemInfo> _1, SoulItemInfo _1)
	{
		return IsActiveSoulSuit(_1, _1.Config.SuitGroupId);
	}

	public static bool IsActiveSoulSuit(List<SoulItemInfo> _1, int _1)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			if (_1.get_Item(i) != null && _1.get_Item(i).Config.SuitGroupId == _1)
			{
				return true;
			}
		}
		return false;
	}

	public static int GetSoulSuitProp(List<SoulItemInfo> _1, SoulItemInfo _1, ref int _1)
	{
		int num = CommonActorCompWeapon._0024Gv(_1, ref _1);
		if (num <= 0)
		{
			_1 = 0;
			if (_1 != null)
			{
				num = GetSuitId(_1);
			}
		}
		else
		{
			if (_1 == null)
			{
				return num;
			}
			bool flag = true;
			ConfigDataSoulSuitInfo configDataSoulSuitInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(num);
			if (configDataSoulSuitInfo != null)
			{
				if (configDataSoulSuitInfo.Group != _1.Config.SuitGroupId)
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
				_1 = 0;
				num = GetSuitId(_1);
			}
		}
		return num;
	}

	public static int GetSuitId(SoulItemInfo _1)
	{
		ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.m_itemId);
		foreach (KeyValuePair<int, ConfigDataSoulSuitInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSoulSuitInfo())
		{
			if (item.Value.Group == _1.Config.SuitGroupId)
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
			s_soulSuitFilterLst.Sort((ConfigDataSoulSuitInfo configDataSoulSuitInfo2, ConfigDataSoulSuitInfo configDataSoulSuitInfo3) =>
			{
				int num = configDataSoulSuitInfo2.SortPriority - configDataSoulSuitInfo3.SortPriority;
				return (num != 0) ? num : (configDataSoulSuitInfo2.ID - configDataSoulSuitInfo3.ID);
			});
		}
		return s_soulSuitFilterLst;
	}

	public static List<SoulItemInfo> ConvertSoulPlanToItems(SoulPlanInfo _1)
	{
		s_soulItems.Clear();
		if (_1.m_soulInstanceIds == null)
		{
			return s_soulItems;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		for (int i = 0; i < _1.m_soulInstanceIds.Length; i++)
		{
			s_soulItems.Add(projectUPlayerContext.GamePlayer._0024JhD<SoulItemInfo>(_1.m_soulInstanceIds[i]));
		}
		return s_soulItems;
	}

	public static List<SoulItemInfo> ConvertSoulPlanToItems(long[] _1)
	{
		s_soulItems.Clear();
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		for (int i = 0; i < _1.Length; i++)
		{
			s_soulItems.Add(projectUPlayerContext.GamePlayer._0024JhD<SoulItemInfo>(_1[i]));
		}
		return s_soulItems;
	}

	public static bool GetRandomPropScope(int _1, PropertiesId _1, ref int _1, ref int _1)
	{
		ConfigDataSoulStoneInfo cfg = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(_1);
		if (cfg == null)
		{
			return false;
		}
		IEnumerable<KeyValuePair<int, ConfigDataSoulRandomPropertyInfo>> enumerable = from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataSoulRandomPropertyInfo()
			where keyValuePair.Value.GroupId == cfg.RandomPropertyGroupId && keyValuePair.Value.PropertyId == _1 && keyValuePair.Value.Weight > 0
			select keyValuePair;
		_1 = int.MaxValue;
		_1 = 0;
		foreach (KeyValuePair<int, ConfigDataSoulRandomPropertyInfo> item in enumerable)
		{
			if (item.Value.PropertyValue > _1)
			{
				_1 = item.Value.PropertyValue;
			}
			if (item.Value.PropertyValue < _1)
			{
				_1 = item.Value.PropertyValue;
			}
		}
		if (_1 > _1)
		{
			return false;
		}
		return true;
	}

	public static bool IsPropFull(SoulItemInfo _1, PropertiesId _1, int _1)
	{
		int num = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024Wtd(_1, (int)_1);
		return _1 >= num;
	}

	public static SoulsItemState GetSoulItemState(WeaponInfo _1, ConfigDataSoulSuitInfo _1, int _1 = 0)
	{
		SoulsItemState result = SoulsItemState.Normal;
		if (_1 == null)
		{
			return result;
		}
		if (IsActiveSoulSuit((from keyValuePair in GameStaticVar.gamePlayer._0024qmD(_1.CharacterId)._0024gMd()
			select keyValuePair.Value).ToList(), _1.Group))
		{
			result = SoulsItemState.Tong;
		}
		else
		{
			ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1.CharacterId);
			if (configDataCharacterBaseInfo != null)
			{
				for (int num = 0; num < configDataCharacterBaseInfo.RecommendSoul.Count; num++)
				{
					ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(configDataCharacterBaseInfo.RecommendSoul.get_Item(num));
					if (configDataSoulStoneInfo != null && configDataSoulStoneInfo.SuitGroupId == _1.Group)
					{
						result = SoulsItemState.Recommend;
						break;
					}
				}
			}
		}
		return result;
	}

	public static bool IsFixSoul(int _1)
	{
		return ConfigDataLoader.Instance.GetAllConfigDataFixSoulStoneInfo().ContainsKey(_1);
	}

	public static string GetSoulCircleBg(int _1)
	{
		if (IsFixSoul(_1))
		{
			return "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/Hunshi_01.png@Hunshi_01";
		}
		return "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/Frame_00_1.png@Frame_00_1";
	}

	public static string GetSoulTagBg(int _1)
	{
		if (IsFixSoul(_1))
		{
			return "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/Hunshi_02.png@Hunshi_02";
		}
		return "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/Border_SoulNameBG.png@Border_SoulNameBG";
	}

	public static void GetSoulAllPossiblePropIds(int _1, ref List<int> _1)
	{
		if (_1 == null)
		{
			_1 = new List<int>();
		}
		_1.Clear();
		foreach (KeyValuePair<int, List<ConfigDataSoulRandomPropertyInfo>> item in ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(_1).SubGroup2Info)
		{
			foreach (ConfigDataSoulRandomPropertyInfo item2 in item.Value)
			{
				int propertyId = (int)item2.PropertyId;
				if (!_1.Contains(propertyId))
				{
					_1.Add(propertyId);
				}
			}
		}
	}
}
