using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class OperationalNoticeUtil
{
	private static List<LBShareOperationalActivityBase> m_tmpList = new List<LBShareOperationalActivityBase>(4);

	public static bool HaveNotice()
	{
		return GetNotice(0uL) != null;
	}

	public static bool HaveGotNoticeReward()
	{
		List<LBShareOperationalActivityBase> allNotices = GetAllNotices();
		if (allNotices.Count < 1)
		{
			return false;
		}
		foreach (LBShareOperationalActivityBase item in allNotices)
		{
			if (item != null && !item._0024Oke())
			{
				return false;
			}
		}
		return true;
	}

	public static bool NeedShowNoticeReward(ulong p1)
	{
		LBShareOperationalActivityBase notice = GetNotice(p1);
		ConfigDataShareActivityInfo configDataShareActivityInfo = ((notice == null) ? null : GetNoticeConfig(p1));
		if (configDataShareActivityInfo != null && configDataShareActivityInfo.ShareRewardMailTemplateId > 0)
		{
			return !notice._0024Oke();
		}
		return false;
	}

	public static bool NeedShowNoticeReward(ILBShareOperationalActivityBase p1)
	{
		if (p1 != null && NeedShowNoticeReward(p1._0024Eke()))
		{
			return Application.platform != RuntimePlatform.WindowsPlayer;
		}
		return false;
	}

	public static void OpenNotHaveSharedNotices(Action<bool> p1 = null)
	{
		List<LBShareOperationalActivityBase> notices = GetAllNotices();
		for (int num = notices.Count - 1; num >= 0; num--)
		{
			LBShareOperationalActivityBase lBShareOperationalActivityBase = notices.get_Item(num);
			if (lBShareOperationalActivityBase == null || lBShareOperationalActivityBase._0024Oke())
			{
				notices.RemoveAt(num);
			}
		}
		if (notices.Count < 1)
		{
			if (p1 != null)
			{
				p1(obj: true);
			}
			return;
		}
		List<int> list = new List<int>();
		foreach (LBShareOperationalActivityBase item in notices)
		{
			ConfigDataShareActivityInfo noticeConfig = GetNoticeConfig(item._0024Eke());
			int p2 = noticeConfig?.ID ?? (-1);
			bool flag = GameStaticVar.gamePlayer._0024xaD(GameFunctionType.GameFunctionType_ShareActivity, p2);
			if (noticeConfig != null && noticeConfig.VedioId > 0 && !flag)
			{
				GameStaticVar.gamePlayer._0024ZaD(GameFunctionType.GameFunctionType_ShareActivity, p2);
				list.Add(noticeConfig.VedioId);
			}
		}
		PlayVideosSequentially(list, 0, () =>
		{
			OperationalNoticeUITask operationalNoticeUITask = OperationalNoticeUITask.StartTask(notices, (bool flag2) =>
			{
			});
			if (operationalNoticeUITask != null)
			{
				operationalNoticeUITask.m_closeCb = p1;
			}
		});
	}

	private static void PlayVideosSequentially(List<int> p1, int p2, Action p3)
	{
		if (p2 >= p1.Count)
		{
			CommonUITask.Instance.m_videoCtrl.CanSkip = true;
			if (p3 != null)
			{
				p3();
			}
			return;
		}
		CommonUITask.Instance.m_videoCtrl.CanSkip = false;
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(p1.get_Item(p2));
		if (configDataCutInVideo != null)
		{
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
			{
				PlayVideosSequentially(p1, p2 + 1, p3);
			}, p3: false);
		}
		else
		{
			PlayVideosSequentially(p1, p2 + 1, p3);
		}
	}

	public static void OpenNotice(UIIntent p1)
	{
		if (HaveNotice())
		{
			OperationalNoticeUITask.StartTask(GetAllNotices(), null, p1);
		}
	}

	public static LBShareOperationalActivityBase GetNotice(ulong p1 = 0uL)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return null;
		}
		foreach (ILBOperationalActivityBase item in projectUPlayerContext.GamePlayer._0024vZD())
		{
			if (item != null && item._0024Fke() != null && item._0024Fke().ShowPlayerLevel <= projectUPlayerContext.GamePlayer._0024wjD() && item._0024kke(projectUPlayerContext.GetCurrServerTime()) && !item._0024Jke(projectUPlayerContext.GetCurrServerTime()) && item._0024Fke().ActivityType == OperationalActivityType.OperationalActivityType_ShareActivity && (p1 == 0L || p1 == item._0024Eke()))
			{
				return item as LBShareOperationalActivityBase;
			}
		}
		return null;
	}

	public static ConfigDataShareActivityInfo GetNoticeConfig(ulong p1)
	{
		LBShareOperationalActivityBase notice = GetNotice(p1);
		if (notice == null)
		{
			return null;
		}
		int num = ((notice._0024Fke().OperationalActivityParms != null && notice._0024Fke().OperationalActivityParms.Count > 0) ? notice._0024Fke().OperationalActivityParms.get_Item(0).P1 : (-1));
		if (num < 0)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataShareActivityInfo(num);
	}

	public static List<LBShareOperationalActivityBase> GetAllNotices()
	{
		m_tmpList.Clear();
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return m_tmpList;
		}
		foreach (ILBOperationalActivityBase item2 in projectUPlayerContext.GamePlayer._0024vZD())
		{
			if (item2 != null && item2._0024Fke() != null && item2._0024Fke().ShowPlayerLevel <= projectUPlayerContext.GamePlayer._0024wjD() && item2._0024kke(projectUPlayerContext.GetCurrServerTime()) && !item2._0024Jke(projectUPlayerContext.GetCurrServerTime()) && item2._0024Fke().ActivityType == OperationalActivityType.OperationalActivityType_ShareActivity && item2 is LBShareOperationalActivityBase item)
			{
				m_tmpList.Add(item);
			}
		}
		m_tmpList.Sort(NoticeSortFun);
		return m_tmpList;
	}

	private static int NoticeSortFun(LBShareOperationalActivityBase p1, LBShareOperationalActivityBase p2)
	{
		if (p1 == null || p2 == null)
		{
			return 0;
		}
		int num = (p1._0024Oke() ? 1 : 0);
		int num2 = (p2._0024Oke() ? 1 : 0);
		if (num != num2)
		{
			return num - num2;
		}
		if (p1._0024Gke() == p2._0024Gke())
		{
			return p1._0024eke() - p2._0024eke();
		}
		if (!(p1._0024Gke() > p2._0024Gke()))
		{
			return 1;
		}
		return -1;
	}
}
