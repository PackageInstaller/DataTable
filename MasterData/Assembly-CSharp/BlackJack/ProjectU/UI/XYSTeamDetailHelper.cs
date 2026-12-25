using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class XYSTeamDetailHelper
{
	public static IEnumerable<KeyValuePair<int, int>> ClimbTowerAllTreasures(int p1)
	{
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024GpD(p1).GetGameTreasureCards();
	}

	public static int GetHeroPropertyValueFromTreasure(int p1, int p2, PropertiesId p3)
	{
		int num = 0;
		IEnumerable<KeyValuePair<int, int>> enumerable = ClimbTowerAllTreasures(p1);
		if (enumerable == null)
		{
			return 0;
		}
		foreach (KeyValuePair<int, int> item in enumerable)
		{
			ConfigDataClimbTowerTreasureCardInfo configDataClimbTowerTreasureCardInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardInfo(item.Key);
			if (!configDataClimbTowerTreasureCardInfo.CharId.Contains(p2) || configDataClimbTowerTreasureCardInfo.PropertiesList == null)
			{
				continue;
			}
			foreach (CommonPropertyInfo properties in configDataClimbTowerTreasureCardInfo.PropertiesList)
			{
				if (properties.Id == p3)
				{
					num += ParsePropertyValue(p3, properties.Value) * item.Value;
					break;
				}
			}
		}
		Debug.Log("法宝附加属性：" + p3.ToString() + "  " + num);
		return num;
	}

	public static int ParsePropertyValue(PropertiesId p1, int p2)
	{
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)p1);
		if (configDataPropertiesInfo == null)
		{
			return 0;
		}
		if (configDataPropertiesInfo.ShowType == PropertyShowType.PropertyShowType_ShowNum)
		{
			return p2;
		}
		if (configDataPropertiesInfo.ShowType == PropertyShowType.PropertyShowType_ShowNunPercent)
		{
			return Mathf.RoundToInt((float)p2 / 100f);
		}
		if (configDataPropertiesInfo.ShowType == PropertyShowType.PropertyShowType_ShowNunTenth)
		{
			return Mathf.RoundToInt((float)p2 / 10f);
		}
		if (configDataPropertiesInfo.ShowType == PropertyShowType.PropertyShowType_ShowThousandred)
		{
			return Mathf.RoundToInt((float)p2 / 1000f);
		}
		if (configDataPropertiesInfo.ShowType == PropertyShowType.PropertyShowType_ShowPercent)
		{
			return Mathf.RoundToInt((float)p2 / 100f);
		}
		return p2;
	}
}
