using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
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
			if (item != null && !item._0024NCe())
			{
				return false;
			}
		}
		return true;
	}

	public static bool NeedShowNoticeReward(ulong _1)
	{
		LBShareOperationalActivityBase notice = GetNotice(_1);
		if (notice != null)
		{
			return !notice._0024NCe();
		}
		return false;
	}

	public static bool NeedShowNoticeReward(ILBShareOperationalActivityBase _1)
	{
		if (_1 != null && !_1._0024NCe())
		{
			return Application.platform != RuntimePlatform.WindowsPlayer;
		}
		return false;
	}

	public static void OpenNotHaveSharedNotices(Action<bool> _1 = null)
	{
		List<LBShareOperationalActivityBase> notices = GetAllNotices();
		for (int num = notices.Count - 1; num >= 0; num--)
		{
			LBShareOperationalActivityBase lBShareOperationalActivityBase = notices.get_Item(num);
			if (lBShareOperationalActivityBase == null || lBShareOperationalActivityBase._0024NCe())
			{
				notices.RemoveAt(num);
			}
		}
		if (notices.Count < 1)
		{
			if (_1 != null)
			{
				_1(obj: true);
			}
			return;
		}
		List<int> list = new List<int>();
		foreach (LBShareOperationalActivityBase item in notices)
		{
			ConfigDataShareActivityInfo noticeConfig = GetNoticeConfig(item._0024DCe());
			int num2 = noticeConfig?.ID ?? (-1);
			bool flag = GameStaticVar.gamePlayer._0024lUd(GameFunctionType.GameFunctionType_ShareActivity, num2);
			if (noticeConfig != null && noticeConfig.VedioId > 0 && !flag)
			{
				GameStaticVar.gamePlayer._0024NUd(GameFunctionType.GameFunctionType_ShareActivity, num2);
				list.Add(noticeConfig.VedioId);
			}
		}
		PlayVideosSequentially(list, 0, () =>
		{
			OperationalNoticeUITask operationalNoticeUITask = OperationalNoticeUITask.StartTask(notices, delegate
			{
			});
			if (operationalNoticeUITask != null)
			{
				operationalNoticeUITask.m_closeCb = _1;
			}
		});
	}

	private static void PlayVideosSequentially(List<int> _1, int _1, Action _1)
	{
		if (_1 >= _1.Count)
		{
			CommonUITask.Instance.m_videoCtrl.CanSkip = true;
			if (_1 != null)
			{
				_1();
			}
			return;
		}
		CommonUITask.Instance.m_videoCtrl.CanSkip = false;
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(_1.get_Item(_1));
		if (configDataCutInVideo != null)
		{
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
			{
				PlayVideosSequentially(_1, _1 + 1, _1);
			}, _1: false);
		}
		else
		{
			PlayVideosSequentially(_1, _1 + 1, _1);
		}
	}

	public static void OpenNotice()
	{
		if (HaveNotice())
		{
			OperationalNoticeUITask.StartTask(GetAllNotices());
		}
	}

	public static LBShareOperationalActivityBase GetNotice(ulong _1 = 0uL)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return null;
		}
		foreach (ILBOperationalActivityBase item in projectUPlayerContext.GamePlayer._0024BTD())
		{
			if (item != null && item._0024ECe() != null && item._0024ECe().ShowPlayerLevel <= projectUPlayerContext.GamePlayer._0024VdD() && item._0024jCe(projectUPlayerContext.GetCurrServerTime()) && !item._0024ICe(projectUPlayerContext.GetCurrServerTime()) && item._0024ECe().ActivityType == OperationalActivityType.OperationalActivityType_ShareActivity && (_1 == 0L || _1 == item._0024DCe()))
			{
				return item as LBShareOperationalActivityBase;
			}
		}
		return null;
	}

	public static ConfigDataShareActivityInfo GetNoticeConfig(ulong _1)
	{
		LBShareOperationalActivityBase notice = GetNotice(_1);
		if (notice == null)
		{
			return null;
		}
		int num = ((notice._0024ECe().OperationalActivityParms != null && notice._0024ECe().OperationalActivityParms.Count > 0) ? notice._0024ECe().OperationalActivityParms.get_Item(0).P1 : (-1));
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
		foreach (ILBOperationalActivityBase item2 in projectUPlayerContext.GamePlayer._0024BTD())
		{
			if (item2 != null && item2._0024ECe() != null && item2._0024ECe().ShowPlayerLevel <= projectUPlayerContext.GamePlayer._0024VdD() && item2._0024jCe(projectUPlayerContext.GetCurrServerTime()) && !item2._0024ICe(projectUPlayerContext.GetCurrServerTime()) && item2._0024ECe().ActivityType == OperationalActivityType.OperationalActivityType_ShareActivity && item2 is LBShareOperationalActivityBase item)
			{
				m_tmpList.Add(item);
			}
		}
		m_tmpList.Sort(NoticeSortFun);
		return m_tmpList;
	}

	private static int NoticeSortFun(LBShareOperationalActivityBase _1, LBShareOperationalActivityBase _1)
	{
		if (_1 == null || _1 == null)
		{
			return 0;
		}
		int num = (_1._0024NCe() ? 1 : 0);
		int num2 = (_1._0024NCe() ? 1 : 0);
		if (num != num2)
		{
			return num - num2;
		}
		if (_1._0024FCe() == _1._0024FCe())
		{
			return _1._0024dCe() - _1._0024dCe();
		}
		if (!(_1._0024FCe() > _1._0024FCe()))
		{
			return 1;
		}
		return -1;
	}
}
