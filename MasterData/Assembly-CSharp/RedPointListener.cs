using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.ConfigData;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;

public class RedPointListener : Singleton<RedPointListener>
{
	private List<int> m_tempUlongList = new List<int>();

	private List<ILBProcessingDelegateMissionBase> m_delegateMissionList = new List<ILBProcessingDelegateMissionBase>();

	private bool m_needRefreshDelegateRedPoint;

	private static int LocalSlotIndex = -1000;

	protected override void Init()
	{
		base.Init();
		RefreshDelegateRedPoint();
		RegisterListener();
	}

	protected override void UnInit()
	{
		base.UnInit();
		UnregisterListener();
	}

	private void RegisterListener()
	{
		Singleton<TickManager>.Instance.RegisterGlobalTick(OnTick);
		ProjectUPlayerContext obj = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
		obj.GamePlayer._0024upd(OnDelegateMissionSlotUpdate);
		obj.GamePlayer._0024tpd(OnAddNewUnlockDelegateMission);
		obj.GamePlayer._0024ppd(OnEventDistrictOpenChange);
		obj.GamePlayer._0024qpd(OnEventDistrictOpenChange);
		obj.EventOnProcessingDelegateMissionCompleted += OnProcessingDelegateMissionCompleted;
		obj.EventOnProcessingDelegateMissionEndTimeUpdate += OnProcessingDelegateMissionEndTimeUpdate;
		obj.EventOnAcceptDelegateMissionAck += OnAcceptDelegateMissionAck;
		obj.EventOnCancelDelegateMissionAck += OnCancelDelegateMissionAck;
		obj.EventOnGetCompletedDelegateMissionRewardAck += OnGetCompletedDelegateMissionReward;
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.LocalRedPointUpdate, OnLocalRedPointUpdate);
		Singleton<EventManager>.Instance._0024Wob<GameFunctionType>(EventID.FuncOpenShowEnd, OnFuncOpenShowEnd);
		Singleton<EventManager>.Instance._0024wob(EventID.WorldMap_UpdateRedPoint, OnWorldMapUpdateRedPoint);
	}

	private void UnregisterListener()
	{
		Singleton<TickManager>.Instance.UnregisterGlobalTick(OnTick);
		ProjectUPlayerContext obj = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
		obj.GamePlayer._0024Upd(OnDelegateMissionSlotUpdate);
		obj.GamePlayer._0024Tpd(OnAddNewUnlockDelegateMission);
		obj.GamePlayer._0024Ppd(OnEventDistrictOpenChange);
		obj.GamePlayer._0024Qpd(OnEventDistrictOpenChange);
		obj.EventOnProcessingDelegateMissionCompleted -= OnProcessingDelegateMissionCompleted;
		obj.EventOnProcessingDelegateMissionEndTimeUpdate -= OnProcessingDelegateMissionEndTimeUpdate;
		obj.EventOnAcceptDelegateMissionAck -= OnAcceptDelegateMissionAck;
		obj.EventOnCancelDelegateMissionAck -= OnCancelDelegateMissionAck;
		obj.EventOnGetCompletedDelegateMissionRewardAck -= OnGetCompletedDelegateMissionReward;
		Singleton<EventManager>.Instance._0024zob<int>(EventID.LocalRedPointUpdate, OnLocalRedPointUpdate);
		Singleton<EventManager>.Instance._0024zob<GameFunctionType>(EventID.FuncOpenShowEnd, OnFuncOpenShowEnd);
		Singleton<EventManager>.Instance._0024Yob(EventID.WorldMap_UpdateRedPoint, OnWorldMapUpdateRedPoint);
	}

	private void OnTick(float p1)
	{
		if (m_needRefreshDelegateRedPoint)
		{
			m_needRefreshDelegateRedPoint = false;
			RefreshDelegateRedPoint();
		}
	}

	private void OnLocalRedPointUpdate(int p1)
	{
		if (p1 == 91)
		{
			RefreshDelegateRedPoint();
		}
	}

	private void OnFuncOpenShowEnd(GameFunctionType p1)
	{
		if (p1 == GameFunctionType.GameFunctionType_DelegateMission)
		{
			RefreshDelegateRedPoint();
		}
	}

	private void OnWorldMapUpdateRedPoint()
	{
		RefreshDelegateRedPoint();
	}

	private void OnDelegateMissionSlotUpdate()
	{
		RefreshDelegateRedPoint();
	}

	private void OnAddNewUnlockDelegateMission(int p1)
	{
		m_needRefreshDelegateRedPoint = true;
	}

	private void OnProcessingDelegateMissionCompleted(int p1)
	{
		RefreshDelegateRedPoint();
	}

	private void OnCancelDelegateMissionAck(int p1)
	{
		RefreshDelegateRedPoint();
	}

	private void OnProcessingDelegateMissionEndTimeUpdate(int p1)
	{
		RefreshDelegateRedPoint();
	}

	private void OnAcceptDelegateMissionAck(int p1)
	{
		RefreshDelegateRedPoint();
	}

	private void OnGetCompletedDelegateMissionReward(int p1, List<BagItem> p2, List<BagItem> p3)
	{
		RefreshDelegateRedPoint();
	}

	private void OnEventDistrictOpenChange(DistrictType p1)
	{
		RefreshDelegateRedPoint();
	}

	private void RefreshDelegateRedPoint()
	{
		IGamePlayer gamePlayer = (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer;
		DateTime dateTime = UnnaturalTimeCalculator._0024bNb(GameStaticVar.gamePlayer._0024PUd());
		GetDelegateLocalSlotYearAndDay(out var p, out var p2);
		bool num = p != dateTime.Year || p2 != dateTime.DayOfYear;
		int p3 = 0;
		int num2 = (num ? gamePlayer._0024WQD() : 0);
		int num3 = (num ? 1 : 0);
		m_tempUlongList.Clear();
		if (!gamePlayer._0024dVD(GameFunctionType.GameFunctionType_DelegateMission, out p3))
		{
			return;
		}
		foreach (ILBProcessingDelegateMissionBase item in gamePlayer._0024yQD())
		{
			if (item._0024ZrD())
			{
				Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_DELEGATE, 1);
				return;
			}
			if (DelegateUIUtility.IsMissionAssist(item._0024WrD()))
			{
				num3--;
			}
			else
			{
				num2--;
			}
			m_tempUlongList.Add(item._0024wrD());
		}
		foreach (WaitCooperateDelegateMissionInfo item2 in gamePlayer._0024HrD())
		{
			num3--;
			m_tempUlongList.Add(item2.m_id);
		}
		foreach (ConfigDataDelegateMissionInfo value in ConfigDataLoader.Instance.GetAllConfigDataDelegateMissionInfo().Values)
		{
			if (!m_tempUlongList.Contains(value.ID) && (!value.IsDisposable || !gamePlayer._0024BrD(value.ID)) && gamePlayer._0024lyD(value.District) && !UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_MountainRiverMission, value.ID, p3: false) && gamePlayer._0024frD(value.ID, out p3) && gamePlayer._0024CrD(value.ID))
			{
				if ((DelegateUIUtility.IsMissionAssist(value) && num3 > 0) || num2 > 0)
				{
					Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_DELEGATE, 1);
					return;
				}
				if (gamePlayer._0024xaD(GameFunctionType.GameFunctionType_DelegateMission, (int)value.District, value.ID))
				{
					Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_DELEGATE, 1);
					return;
				}
			}
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_DELEGATE, 0);
	}

	private static void GetDelegateLocalSlotYearAndDay(out int p1, out int p2)
	{
		p1 = 0;
		p2 = 0;
		if (GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_DelegateMission, LocalSlotIndex, out var p3))
		{
			p1 = p3 / 1000;
			p2 = p3 % 1000;
		}
	}

	public static void SaveDelegateLocalSlotYearAndDay()
	{
		DateTime dateTime = UnnaturalTimeCalculator._0024bNb(GameStaticVar.gamePlayer._0024PUd());
		int year = dateTime.Year;
		int dayOfYear = dateTime.DayOfYear;
		if (GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_DelegateMission, LocalSlotIndex, out var p))
		{
			int num = p / 1000;
			int num2 = p % 1000;
			if (num == year && num2 == dayOfYear)
			{
				return;
			}
		}
		int p2 = year * 1000 + dayOfYear;
		GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_DelegateMission, LocalSlotIndex);
		GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_DelegateMission, LocalSlotIndex, p2);
	}
}
