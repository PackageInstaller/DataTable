using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class XYSTeamDetailHelper
{
	public static IEnumerable<KeyValuePair<int, int>> ClimbTowerAllTreasures(int _1)
	{
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024EoD(_1).GetGameTreasureCards();
	}

	public static int GetHeroPropertyValueFromTreasure(int _1, int _1, PropertiesId _1)
	{
		int num = 0;
		IEnumerable<KeyValuePair<int, int>> enumerable = ClimbTowerAllTreasures(_1);
		if (enumerable == null)
		{
			return 0;
		}
		foreach (KeyValuePair<int, int> item in enumerable)
		{
			ConfigDataClimbTowerTreasureCardInfo configDataClimbTowerTreasureCardInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardInfo(item.Key);
			if (!configDataClimbTowerTreasureCardInfo.CharId.Contains(_1) || configDataClimbTowerTreasureCardInfo.PropertiesList == null)
			{
				continue;
			}
			foreach (CommonPropertyInfo properties in configDataClimbTowerTreasureCardInfo.PropertiesList)
			{
				if (properties.Id == _1)
				{
					num += ParsePropertyValue(_1, properties.Value) * item.Value;
					break;
				}
			}
		}
		Debug.Log("法宝附加属性：" + _1.ToString() + "  " + num);
		return num;
	}

	public static int ParsePropertyValue(PropertiesId _1, int _1)
	{
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)_1);
		if (configDataPropertiesInfo == null)
		{
			return 0;
		}
		if (configDataPropertiesInfo.ShowType == PropertyShowType.PropertyShowType_ShowNum)
		{
			return _1;
		}
		if (configDataPropertiesInfo.ShowType == PropertyShowType.PropertyShowType_ShowNunPercent)
		{
			return Mathf.RoundToInt((float)_1 / 100f);
		}
		if (configDataPropertiesInfo.ShowType == PropertyShowType.PropertyShowType_ShowNunTenth)
		{
			return Mathf.RoundToInt((float)_1 / 10f);
		}
		if (configDataPropertiesInfo.ShowType == PropertyShowType.PropertyShowType_ShowThousandred)
		{
			return Mathf.RoundToInt((float)_1 / 1000f);
		}
		if (configDataPropertiesInfo.ShowType == PropertyShowType.PropertyShowType_ShowPercent)
		{
			return Mathf.RoundToInt((float)_1 / 100f);
		}
		return _1;
	}
}
