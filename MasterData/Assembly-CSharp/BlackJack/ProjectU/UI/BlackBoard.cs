using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using JetBrains.Annotations;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BlackBoard : MonoSingleton<BlackBoard>
{
	private const int ErrorThreshold = 15000;

	private const int TimeInterval = 5;

	private float m_bannerUpdateTime;

	private DateTime m_toShowNearest = DateTime.MaxValue;

	private DateTime m_toEndNearest = DateTime.MaxValue;

	private bool m_enableOpBannerActivity;

	private bool m_isFuncOpen;

	private List<int> m_oldShowIds = new List<int>();

	private List<ILBOperationalActivityBase> m_tempActivityList = new List<ILBOperationalActivityBase>();

	private List<int> m_showBannerIds = new List<int>();

	private List<int> m_allBannerIds = new List<int>();

	private Dictionary<int, int> m_activityId2BannerId = new Dictionary<int, int>();

	public event Action<bool> EventOnBannerIdSync;

	protected override void Init()
	{
	}

	[UsedImplicitly]
	private void Update()
	{
		Update4OpBannerActivity();
	}

	protected override void UnInit()
	{
	}

	public void GetShowBannerIds(List<int> _1)
	{
		foreach (int showBannerId in m_showBannerIds)
		{
			_1.Add(showBannerId);
		}
	}

	public void EnableOpBannerActivity()
	{
		ClearCache();
		m_isFuncOpen = IsSmallBannerFunctionOpen();
		if (m_isFuncOpen)
		{
			m_enableOpBannerActivity = true;
			InitBannerIdMap();
			SyncBannerId();
			GameStaticVar.playerContext.EventOnAddNewOperationalActivityNtf += OnAddNewOp;
			GameStaticVar.playerContext.EventOnOperationalActivityUpdateNtf += OnUpdateOp;
			GameStaticVar.gamePlayer._0024qOd(OnRemoveOpActivity);
		}
	}

	public void DisableOpBannerActivity()
	{
		ClearCache();
		GameStaticVar.playerContext.EventOnAddNewOperationalActivityNtf -= OnAddNewOp;
		GameStaticVar.playerContext.EventOnOperationalActivityUpdateNtf -= OnUpdateOp;
		GameStaticVar.gamePlayer._0024QOd(OnRemoveOpActivity);
	}

	private void ClearCache()
	{
		m_enableOpBannerActivity = false;
		m_oldShowIds.Clear();
		m_tempActivityList.Clear();
		m_showBannerIds.Clear();
		m_allBannerIds.Clear();
		m_activityId2BannerId.Clear();
	}

	private void Update4OpBannerActivity()
	{
		if (!m_isFuncOpen || !m_enableOpBannerActivity)
		{
			return;
		}
		m_bannerUpdateTime += Time.deltaTime;
		if (!(m_bannerUpdateTime < 5f))
		{
			m_bannerUpdateTime = 0f;
			DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
			if (currServerTime > m_toShowNearest || currServerTime > m_toEndNearest)
			{
				SyncBannerId();
			}
		}
	}

	private void SyncBannerId()
	{
		BakOldShowIds();
		SyncBannerId(m_showBannerIds, _1: true);
		SyncBannerId(m_allBannerIds, _1: false);
		SyncRecentTimer();
		CheckRaiseEvent();
	}

	private void CheckRaiseEvent()
	{
		bool flag = false;
		bool obj = m_showBannerIds.Count > m_oldShowIds.Count;
		if (m_oldShowIds.Count != m_showBannerIds.Count)
		{
			flag = true;
		}
		else
		{
			int count = m_showBannerIds.Count;
			for (int i = 0; i < count; i++)
			{
				if (m_oldShowIds.get_Item(i) != m_showBannerIds.get_Item(i))
				{
					obj = true;
					flag = true;
					break;
				}
			}
		}
		if (flag && EventOnBannerIdSync != null)
		{
			EventOnBannerIdSync(obj);
		}
	}

	private void BakOldShowIds()
	{
		m_oldShowIds.Clear();
		m_oldShowIds.AddRange(m_showBannerIds);
	}

	private void SyncRecentTimer()
	{
		List<int> list = m_allBannerIds.Except(m_showBannerIds).ToList();
		m_toShowNearest = SyncToNearestTime(list, _1: false, (ILBOperationalActivityBase iLBOperationalActivityBase) => iLBOperationalActivityBase._0024rIe());
		m_toEndNearest = SyncToNearestTime(m_showBannerIds, _1: true, (ILBOperationalActivityBase iLBOperationalActivityBase) => iLBOperationalActivityBase._0024SIe());
	}

	private DateTime SyncToNearestTime(List<int> _1, bool _1, Func<ILBOperationalActivityBase, DateTime> _1)
	{
		m_tempActivityList.Clear();
		if (!OperateActivityUIUtil.GetValidActivity(m_tempActivityList, _1))
		{
			return DateTime.MaxValue;
		}
		Dictionary<int, ConfigDataActivitySmallBanner> allConfigDataActivitySmallBanner = ConfigDataLoader.Instance.GetAllConfigDataActivitySmallBanner();
		List<ILBOperationalActivityBase> tempActivityList = m_tempActivityList;
		DateTime dateTime = DateTime.MaxValue;
		DateTime dateTime2 = GameStaticVar.playerContext.GetCurrServerTime().AddMilliseconds(-15000.0);
		for (int i = 0; i < Enumerable.Count(_1); i++)
		{
			int activityID = allConfigDataActivitySmallBanner.get_Item(_1.get_Item(i)).ActivityId;
			ILBOperationalActivityBase iLBOperationalActivityBase = tempActivityList.FirstOrDefault((ILBOperationalActivityBase iLBOperationalActivityBase2) => iLBOperationalActivityBase2._0024pIe() == activityID);
			if (iLBOperationalActivityBase != null)
			{
				DateTime dateTime3 = _1(iLBOperationalActivityBase);
				if (dateTime3 > dateTime2 && dateTime3 < dateTime)
				{
					dateTime = dateTime3;
				}
			}
		}
		m_tempActivityList.Clear();
		return dateTime;
	}

	private void SyncBannerId(List<int> _1, bool _1)
	{
		m_tempActivityList.Clear();
		_1.Clear();
		if (!OperateActivityUIUtil.GetValidActivity(m_tempActivityList, _1))
		{
			return;
		}
		foreach (ILBOperationalActivityBase tempActivity in m_tempActivityList)
		{
			int num = tempActivity._0024pIe();
			if (IsBannerActivity(num))
			{
				_1.Add(m_activityId2BannerId.get_Item(num));
			}
		}
		_1.Sort();
		m_tempActivityList.Clear();
	}

	private bool IsSmallBannerFunctionOpen()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			int ;
			return projectUPlayerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_OperationalActivitySmallBanner, out );
		}
		return false;
	}

	private void InitBannerIdMap()
	{
		m_activityId2BannerId.Clear();
		foreach (KeyValuePair<int, ConfigDataActivitySmallBanner> item in ConfigDataLoader.Instance.GetAllConfigDataActivitySmallBanner())
		{
			int key = item.Key;
			ConfigDataActivitySmallBanner value = item.Value;
			if (m_activityId2BannerId.ContainsKey(value.ActivityId))
			{
				Debug.LogError("Banner ActivityID 重复");
			}
			else
			{
				m_activityId2BannerId.set_Item(value.ActivityId, key);
			}
		}
	}

	private void OnAddNewOp(ILBOperationalActivityBase _1)
	{
		if (IsBannerActivity(_1._0024pIe()))
		{
			SyncBannerId();
		}
	}

	private void OnUpdateOp(ILBOperationalActivityBase _1)
	{
		if (IsBannerActivity(_1._0024pIe()))
		{
			SyncBannerId();
		}
	}

	private void OnRemoveOpActivity(ILBOperationalActivityBase _1)
	{
		if (IsBannerActivity(_1._0024pIe()))
		{
			SyncBannerId();
		}
	}

	private bool IsBannerActivity(int _1)
	{
		return m_activityId2BannerId.ContainsKey(_1);
	}
}
