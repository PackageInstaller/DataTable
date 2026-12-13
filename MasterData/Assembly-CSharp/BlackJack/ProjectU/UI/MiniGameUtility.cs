using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class MiniGameUtility
{
	public static readonly int m_leftxCorSpeed = 190;

	public static readonly int m_leftyCorSpeed = 80;

	public static readonly int m_rightxCorSpeed = -190;

	public static readonly int m_rightyCorSpeed = 80;

	public static readonly int m_downxCorSpeed = 90;

	public static readonly int m_downyCorSpeed = 70;

	public static readonly int m_yCorSpeedRandomUpperLimit = 5;

	public static readonly int m_yCorSpeedRandomLowerLimit = -5;

	public static readonly int m_startPosRandomUpperLimit = 20;

	public static readonly int m_startPosRandomLowerLimit = -10;

	public static void UpdateCookingMenuRedPoint()
	{
		foreach (int allUnlockFoodId in GameStaticVar.gamePlayer._0024HVD<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook).GetAllUnlockFoodIds())
		{
			PlayerPrefs.HasKey($"{GameStaticVar.gamePlayer._0024PeD()}_{allUnlockFoodId}");
		}
	}

	public static int GetAutoCookEnergyCount(int _1, int _1)
	{
		ConfigDataFoodInfo configDataFoodInfo = ConfigDataLoader.Instance.GetConfigDataFoodInfo(_1);
		return _1 * (configDataFoodInfo.NormalEnergyVal + GameStaticVar.gamePlayer._0024fwD(_1));
	}

	public static HomeBuildingBubbleInfo GetCookingBubbleStatus()
	{
		HomeBuildingBubbleInfo empty = HomeBuildingBubbleInfo.Empty;
		empty.m_buildingType = HomeBuildingType.HomeBuildingType_Cook;
		foreach (int allUnlockFoodId in GameStaticVar.gamePlayer._0024HVD<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook).GetAllUnlockFoodIds())
		{
			if (HomeUpgradeUtility.IsNeedMaterialSufficient(ConfigDataLoader.Instance.GetConfigDataFoodInfo(allUnlockFoodId).Materials, out var _) && allUnlockFoodId > empty.m_id)
			{
				empty.m_id = allUnlockFoodId;
				empty.m_status = HomeBubbleStatus.CanUp;
			}
		}
		return empty;
	}

	public static bool IsMiniGameOpen(bool _1 = false)
	{
		bool flag = UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_HomeCookingGame, _1);
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_HomeCooking, _1))
		{
			return !flag;
		}
		return false;
	}

	public static bool IsAnyCookingGameAchievementReceivable()
	{
		foreach (ILBGamePlayerProcessingMissionBase item in GameStaticVar.gamePlayer._0024TRD(MissionType.MissionType_HomeCooking))
		{
			if (item._0024hBe())
			{
				return true;
			}
		}
		return false;
	}

	public static int CalcMaxAutoCookableDish(ConfigDataFoodInfo _1, CookingHomeBuilding _1)
	{
		new Dictionary<int, int>();
		List<ItemInfo> list = new List<ItemInfo>();
		int i = 0;
		for (int num = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_CookingFoodCountLimit); i < num; i++)
		{
			list.AddRange(_1.Materials);
			if (!GameStaticVar.gamePlayer._0024ucD(list))
			{
				break;
			}
		}
		if (_1.DeliciousFoodId == 0)
		{
			int num2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_HomeCookingDelicousDailyLimit) - _1.DailyCookingDeliciousCount;
			if (i > num2)
			{
				i = num2;
			}
		}
		return i;
	}

	private static bool IsAnyValueLowerThanRequireAmount(Dictionary<int, int> _1, List<ItemInfo> _1)
	{
		foreach (ItemInfo item in _1)
		{
			if (_1.get_Item(item.ItemId) - item.Count < 0)
			{
				return true;
			}
		}
		return false;
	}

	public static Vector2 ConvertScreenPositionIntoRectangelPosition(Vector2 _1, RectTransform _1)
	{
		Camera uiSceneGroup1Camera = SceneManager.Instance.m_uiSceneGroup1Camera;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(_1, _1, uiSceneGroup1Camera, out var localPoint);
		return localPoint;
	}

	public static List<ConfigDataIngredientInfo> GetIngredientInfosByDishId(List<ItemInfo> _1)
	{
		List<ConfigDataIngredientInfo> list = new List<ConfigDataIngredientInfo>();
		foreach (ItemInfo item in _1)
		{
			list.Add(ConfigDataLoader.Instance.GetConfigDataIngredientInfo(item.ItemId));
		}
		return list;
	}

	public static List<ConfigDataIngredientInfo> GetIngredientInfosByDishId(List<int> _1)
	{
		List<ConfigDataIngredientInfo> list = new List<ConfigDataIngredientInfo>();
		foreach (int item in _1)
		{
			list.Add(ConfigDataLoader.Instance.GetConfigDataIngredientInfo(item));
		}
		return list;
	}

	public static List<ConfigDataCookingSeasoningInfo> GetAllSeasoningInfo()
	{
		List<ConfigDataCookingSeasoningInfo> list = new List<ConfigDataCookingSeasoningInfo>();
		foreach (object item2 in ConfigDataLoader.Instance.GetAllConfigDataCookingSeasoningInfoEx())
		{
			if (item2 is ConfigDataCookingSeasoningInfo item)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public static Dictionary<int, int> GetValueWeightCollection(List<ItemInfo> _1, List<int> _1, int _1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int num = 100 - _1;
		for (int i = 0; i < _1.Count; i++)
		{
			dictionary.Add(_1.get_Item(i).ItemId, num / _1.Count);
		}
		for (int j = 0; j < _1.Count; j++)
		{
			dictionary.Add(_1.get_Item(j), _1 / _1.Count);
		}
		return dictionary;
	}

	public static int GetRandomId(System.Random _1, Dictionary<int, int> _1)
	{
		return _1.GetRandomBumberByAccumulateWeight(_1);
	}

	public static bool CheckAllIngredientsCollected(List<bool> _1)
	{
		foreach (bool item in _1)
		{
			if (!item)
			{
				return false;
			}
		}
		return true;
	}

	public static void ClearAllIngredientStatus(List<bool> _1)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			_1.set_Item(i, false);
		}
	}

	public static Vector3 GetRandomizedSpeed(Location _1)
	{
		switch (_1)
		{
		case Location.Left:
			return new Vector3(m_leftxCorSpeed, m_leftyCorSpeed + UnityEngine.Random.Range(m_yCorSpeedRandomLowerLimit, m_startPosRandomUpperLimit), 0f);
		case Location.Right:
			return new Vector3(m_rightxCorSpeed, m_rightyCorSpeed + UnityEngine.Random.Range(m_yCorSpeedRandomLowerLimit, m_startPosRandomUpperLimit), 0f);
		case Location.Down:
			return new Vector3(m_downxCorSpeed, m_downyCorSpeed, 0f);
		default:
			Debug.Log("MiniGameUtility :: GetRandomizedSpeed : posIndex passed in is {0}", _1);
			return Vector3.zero;
		}
	}

	public static Vector3 GetRandomizedStartPosition(Vector3 _1)
	{
		return _1 + new Vector3(UnityEngine.Random.Range(m_startPosRandomLowerLimit, m_yCorSpeedRandomUpperLimit), UnityEngine.Random.Range(m_startPosRandomLowerLimit, m_startPosRandomUpperLimit), 0f);
	}

	public static List<ConfigDataFoodInfo> ConvertFoodIdToCfgList(IEnumerable<int> _1)
	{
		List<ConfigDataFoodInfo> list = new List<ConfigDataFoodInfo>();
		foreach (int item in _1)
		{
			ConfigDataFoodInfo configDataFoodInfo = ConfigDataLoader.Instance.GetConfigDataFoodInfo(item);
			if (configDataFoodInfo != null)
			{
				list.Add(configDataFoodInfo);
			}
		}
		return list;
	}

	public static List<int> SortIdList(IEnumerable<int> _1)
	{
		List<int> list = _1.ToList();
		list.Sort((int num, int num2) => num - num2);
		return list;
	}
}
