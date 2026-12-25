using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class AdventureEventSweepUtils
{
	private static Dictionary<int, int> s_cashDir = new Dictionary<int, int>();

	public static bool CanSweepAdventure(RandomEvent p1, out int p2)
	{
		s_cashDir.Clear();
		s_cashDir.set_Item(p1.WayPointId, p1.EventId);
		return GameStaticVar.gamePlayer._0024oXD(s_cashDir, out p2);
	}

	public static bool CanSweepAdventure(List<RandomEvent> p1, out int p2)
	{
		if (p1 == null || p1.Count <= 0)
		{
			p2 = 0;
			return false;
		}
		s_cashDir.Clear();
		foreach (RandomEvent item in p1)
		{
			s_cashDir.set_Item(item.WayPointId, item.EventId);
		}
		return GameStaticVar.gamePlayer._0024oXD(s_cashDir, out p2);
	}

	public static string CheckAdventureWayPointEventBagFull(List<AdventureEventSweepItemUIController> p1)
	{
		foreach (AdventureEventSweepItemUIController item in p1)
		{
			List<int> list = CommonLogicUtil.CheckAdventureWayPointEventBagFull(item.Config.RewardDropId);
			if (list.Count > 0)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(list.get_Item(0));
				return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_WayPointEventItemFullTip), ConfigDataUtils._0024Shb(configDataItemInfo.ItemNameStrKey), ConfigDataUtils._0024Shb(item.Config.NameStrKey), ConfigDataUtils._0024Shb(configDataItemInfo.ItemNameStrKey));
			}
		}
		return string.Empty;
	}

	public static Dictionary<int, int> GetSweepAdventureNetParam(List<AdventureEventSweepItemUIController> p1)
	{
		s_cashDir.Clear();
		foreach (AdventureEventSweepItemUIController item in p1)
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
		List<RandomEvent> list = GameStaticVar.gamePlayer._0024QED();
		List<RandomEvent> list2 = new List<RandomEvent>();
		list2.Clear();
		int p = 0;
		foreach (RandomEvent item in list)
		{
			if (CanSweepAdventure(item, out p) || p == 2005)
			{
				list2.Add(item);
			}
		}
		return list2;
	}

	public static bool isFuncOpen(bool p1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_WorldMapFortuitous, p1))
		{
			return false;
		}
		if (GameStaticVar.gamePlayer._0024QED().Count > 0)
		{
			return true;
		}
		if (p1)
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
		List<RandomEvent> list = GameStaticVar.gamePlayer._0024QED();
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
		int p = 402060006;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p);
		int num = GameStaticVar.gamePlayer._0024Sud(p, configDataItemInfo.ItemType);
		int bagMaxCount = configDataItemInfo.BagMaxCount;
		return num >= bagMaxCount;
	}

	public static bool isShiLunZhiYuTask(ConfigDataWayPointEventInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		return p1.FuncTypeParam2 == 101;
	}
}
