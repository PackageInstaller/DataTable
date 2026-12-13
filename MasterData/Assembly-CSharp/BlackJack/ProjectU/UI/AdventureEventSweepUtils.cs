using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class AdventureEventSweepUtils
{
	private static Dictionary<int, int> s_cashDir = new Dictionary<int, int>();

	public static bool CanSweepAdventure(RandomEvent _1, out int _1)
	{
		s_cashDir.Clear();
		s_cashDir.set_Item(_1.WayPointId, _1.EventId);
		return GameStaticVar.gamePlayer._0024UrD(s_cashDir, out _1);
	}

	public static bool CanSweepAdventure(List<RandomEvent> _1, out int _1)
	{
		if (_1 == null || _1.Count <= 0)
		{
			_1 = 0;
			return false;
		}
		s_cashDir.Clear();
		foreach (RandomEvent item in _1)
		{
			s_cashDir.set_Item(item.WayPointId, item.EventId);
		}
		return GameStaticVar.gamePlayer._0024UrD(s_cashDir, out _1);
	}

	public static string CheckAdventureWayPointEventBagFull(List<AdventureEventSweepItemUIController> _1)
	{
		foreach (AdventureEventSweepItemUIController item in _1)
		{
			List<int> list = CommonLogicUtil.CheckAdventureWayPointEventBagFull(item.Config.RewardDropId);
			if (list.Count > 0)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(list.get_Item(0));
				return string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_WayPointEventItemFullTip), ConfigDataUtils._0024kGb(configDataItemInfo.ItemNameStrKey), ConfigDataUtils._0024kGb(item.Config.NameStrKey), ConfigDataUtils._0024kGb(configDataItemInfo.ItemNameStrKey));
			}
		}
		return string.Empty;
	}

	public static Dictionary<int, int> GetSweepAdventureNetParam(List<AdventureEventSweepItemUIController> _1)
	{
		s_cashDir.Clear();
		foreach (AdventureEventSweepItemUIController item in _1)
		{
			if (item.RandEvt != null)
			{
				s_cashDir.set_Item(item.RandEvt.WayPointId, item.RandEvt.EventId);
			}
		}
		return s_cashDir;
	}

	public static List<RandomEvent> GetSweepList()
	{
		List<RandomEvent> list = GameStaticVar.gamePlayer._0024rYd();
		List<RandomEvent> list2 = new List<RandomEvent>();
		list2.Clear();
		int  = 0;
		foreach (RandomEvent item in list)
		{
			if (CanSweepAdventure(item, out ) ||  == 2005)
			{
				list2.Add(item);
			}
		}
		return list2;
	}

	public static bool isFuncOpen(bool _1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_WorldMapFortuitous, _1))
		{
			return false;
		}
		if (GameStaticVar.gamePlayer._0024rYd().Count > 0)
		{
			return true;
		}
		if (_1)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_NoAdventureEvent);
		}
		return false;
	}

	public static int UsedRandomEventCnt()
	{
		if (OldWorldClassicUtil.OldWorldClassicOpen)
		{
			return 0;
		}
		List<RandomEvent> list = GameStaticVar.gamePlayer._0024rYd();
		int num = list.Count;
		if (IsNiLunZhiHuangFull())
		{
			foreach (RandomEvent item in list)
			{
				if (isShiLunZhiYuTask(item.Config))
				{
					num--;
				}
			}
		}
		return num;
	}

	public static bool IsNiLunZhiHuangFull()
	{
		int num = 402060006;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(num);
		int num2 = GameStaticVar.gamePlayer._0024MOd(num, configDataItemInfo.ItemType);
		int bagMaxCount = configDataItemInfo.BagMaxCount;
		return num2 >= bagMaxCount;
	}

	public static bool isShiLunZhiYuTask(ConfigDataWayPointEventInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		return _1.FuncTypeParam2 == 101;
	}
}
