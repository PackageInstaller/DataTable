using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class FengShenGameTaskSequenceUtil
{
	private static List<Turple<ENFengShenMainUITaskTipType, int, int>> m_tipList = new List<Turple<ENFengShenMainUITaskTipType, int, int>>();

	public static void StartTaskSequence(UIIntent p1, Action<bool> p2 = null)
	{
		if (IsNewRound())
		{
			m_tipList.Clear();
			FengShenGameUtil.ClearLocalData();
			FengShenSelectInitHeroUITask.StartUITask(p1, p2, "round");
			return;
		}
		UpdateTipLst(ENFengShenMainUITaskTipType.AssistTip, () =>
		{
			FengShenRoundInfo roundInfo = FengShenGameUtil.GetRoundInfo();
			if (roundInfo.AssistId > 0)
			{
				return roundInfo.AssistId;
			}
			for (int num = m_tipList.Count - 1; num >= 0; num--)
			{
				Turple<ENFengShenMainUITaskTipType, int, int> turple = m_tipList.get_Item(num);
				if (turple.Elem1 == ENFengShenMainUITaskTipType.AssistTip && turple.Elem2 > 0)
				{
					return turple.Elem2;
				}
			}
			return 0;
		});
		if (IsDayChange())
		{
			ChangeDay(p1, p2);
			return;
		}
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(FengShenGameMainUITask).Name);
		UIManager.Instance.StartUITask(p3, p2: true, p3: false, null, p2);
	}

	public static void StopTask(string p1, UIIntent p2)
	{
		switch (p1)
		{
		case "FengShenSelectInitHeroUITask":
			StartTaskSequence(p2, (bool flag) =>
			{
				if (flag)
				{
					UIManager.Instance.StopUITask("FengShenSelectInitHeroUITask");
				}
			});
			break;
		case "FengShenRoundDayNoticeUITask":
			StartTaskSequence(p2, (bool flag) =>
			{
				if (flag)
				{
					UIManager.Instance.StopUITask("FengShenRoundDayNoticeUITask");
				}
			});
			break;
		case "FengShenSelectAssistUITask":
			StartTaskSequenceInMain();
			break;
		}
	}

	public static void StartTaskSequenceInMain()
	{
		if (IsSelectAssistLeave())
		{
			Turple<ENFengShenMainUITaskTipType, int, int> turple = NeedShowTip(ENFengShenMainUITaskTipType.AssistTip, (Turple<ENFengShenMainUITaskTipType, int, int> p1) => p1.Elem2 != 0);
			ConfigDataCharacterInfo configDataCharacterInfo = ((turple != null) ? ConfigDataLoader.Instance.GetConfigDataCharacterInfo(turple.Elem2) : null);
			if (configDataCharacterInfo != null)
			{
				TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_FengShenTip6.GetString(), ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey)));
			}
		}
		if (IsSelectAssist())
		{
			FengShenSelectAssistUITask.StartUITask(null);
			return;
		}
		FengShenRoundInfo roundInfo = FengShenGameUtil.GetRoundInfo();
		if (roundInfo != null)
		{
			Turple<ENFengShenMainUITaskTipType, int, int> turple2 = NeedShowTip(ENFengShenMainUITaskTipType.GoldTip, (Turple<ENFengShenMainUITaskTipType, int, int> p1) => p1.Elem2 != roundInfo.Gold);
			if (turple2 != null)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(FengShenGameUtil.GetEntryInfo().CurrencyId);
				ShowRewardUITask.StartUITask(new List<BagItem>
				{
					new BagItem(configDataItemInfo.ItemType, configDataItemInfo.ID, roundInfo.Gold - turple2.Elem2)
				});
			}
		}
	}

	public static void ChangeDay(UIIntent p1, Action<bool> p2 = null)
	{
		UpdateTipLst(ENFengShenMainUITaskTipType.GoldTip, () => FengShenGameUtil.GetRoundInfo()?.Gold ?? 0);
		FengShenRoundDayNoticeUITask.StartUITask(p1, p2, "round");
	}

	private static void UpdateTipLst(ENFengShenMainUITaskTipType p1, Func<int> p2)
	{
		FengShenRoundInfo roundInfo = FengShenGameUtil.GetRoundInfo();
		if (roundInfo == null)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < m_tipList.Count; i++)
		{
			Turple<ENFengShenMainUITaskTipType, int, int> turple = m_tipList.get_Item(i);
			if (turple.Elem1 == p1)
			{
				turple.Elem2 = p2();
				flag = true;
			}
		}
		if (!flag)
		{
			m_tipList.Add(new Turple<ENFengShenMainUITaskTipType, int, int>(p1, p2(), 0));
		}
	}

	private static Turple<ENFengShenMainUITaskTipType, int, int> NeedShowTip(ENFengShenMainUITaskTipType p1, Predicate<Turple<ENFengShenMainUITaskTipType, int, int>> p2)
	{
		FengShenRoundInfo roundInfo = FengShenGameUtil.GetRoundInfo();
		if (roundInfo == null)
		{
			return null;
		}
		for (int num = m_tipList.Count - 1; num >= 0; num--)
		{
			Turple<ENFengShenMainUITaskTipType, int, int> turple = m_tipList.get_Item(num);
			if (turple.Elem1 == p1)
			{
				m_tipList.RemoveAt(num);
				if (p2(turple))
				{
					return turple;
				}
			}
		}
		return null;
	}

	private static bool IsDayChange()
	{
		FengShenRoundInfo roundInfo = FengShenGameUtil.GetRoundInfo();
		if (roundInfo == null)
		{
			return false;
		}
		if (roundInfo.Schedule <= 0)
		{
			return true;
		}
		ConfigDataFengShenScheduleInfo configDataFengShenScheduleInfo = ConfigDataLoader.Instance.GetConfigDataFengShenScheduleInfo(roundInfo.Schedule);
		if (configDataFengShenScheduleInfo != null && configDataFengShenScheduleInfo.IsBattleSchedule)
		{
			return roundInfo.IsBattleWin;
		}
		return false;
	}

	private static bool IsNewRound()
	{
		return FengShenGameUtil.GetRoundInfo() == null;
	}

	private static bool IsSelectAssist()
	{
		FengShenRoundInfo roundInfo = FengShenGameUtil.GetRoundInfo();
		if (roundInfo == null)
		{
			return false;
		}
		ConfigDataFengShenAssistListInfo assistListConfig = FengShenGameUtil.GetAssistListConfig();
		if (roundInfo.AssistId <= 0 && roundInfo.Schedule == 1 && assistListConfig != null)
		{
			return assistListConfig.SelectList.Count > 0;
		}
		return false;
	}

	private static bool IsSelectAssistLeave()
	{
		FengShenRoundInfo roundInfo = FengShenGameUtil.GetRoundInfo();
		if (roundInfo == null)
		{
			return false;
		}
		return roundInfo.AssistId <= 0;
	}
}
