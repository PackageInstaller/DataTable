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
		obj.GamePlayer._0024pJd(OnDelegateMissionSlotUpdate);
		obj.GamePlayer._0024oJd(OnAddNewUnlockDelegateMission);
		obj.GamePlayer._0024kJd(OnEventDistrictOpenChange);
		obj.GamePlayer._0024lJd(OnEventDistrictOpenChange);
		obj.EventOnProcessingDelegateMissionCompleted += OnProcessingDelegateMissionCompleted;
		obj.EventOnProcessingDelegateMissionEndTimeUpdate += OnProcessingDelegateMissionEndTimeUpdate;
		obj.EventOnAcceptDelegateMissionAck += OnAcceptDelegateMissionAck;
		obj.EventOnCancelDelegateMissionAck += OnCancelDelegateMissionAck;
		obj.EventOnGetCompletedDelegateMissionRewardAck += OnGetCompletedDelegateMissionReward;
		Singleton<EventManager>.Instance._0024nNb<int>(EventID.LocalRedPointUpdate, OnLocalRedPointUpdate);
		Singleton<EventManager>.Instance._0024nNb<GameFunctionType>(EventID.FuncOpenShowEnd, OnFuncOpenShowEnd);
		Singleton<EventManager>.Instance._0024MNb(EventID.WorldMap_UpdateRedPoint, OnWorldMapUpdateRedPoint);
	}

	private void UnregisterListener()
	{
		Singleton<TickManager>.Instance.UnregisterGlobalTick(OnTick);
		ProjectUPlayerContext obj = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
		obj.GamePlayer._0024PJd(OnDelegateMissionSlotUpdate);
		obj.GamePlayer._0024OJd(OnAddNewUnlockDelegateMission);
		obj.GamePlayer._0024KJd(OnEventDistrictOpenChange);
		obj.GamePlayer._0024LJd(OnEventDistrictOpenChange);
		obj.EventOnProcessingDelegateMissionCompleted -= OnProcessingDelegateMissionCompleted;
		obj.EventOnProcessingDelegateMissionEndTimeUpdate -= OnProcessingDelegateMissionEndTimeUpdate;
		obj.EventOnAcceptDelegateMissionAck -= OnAcceptDelegateMissionAck;
		obj.EventOnCancelDelegateMissionAck -= OnCancelDelegateMissionAck;
		obj.EventOnGetCompletedDelegateMissionRewardAck -= OnGetCompletedDelegateMissionReward;
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.LocalRedPointUpdate, OnLocalRedPointUpdate);
		Singleton<EventManager>.Instance._0024PNb<GameFunctionType>(EventID.FuncOpenShowEnd, OnFuncOpenShowEnd);
		Singleton<EventManager>.Instance._0024pNb(EventID.WorldMap_UpdateRedPoint, OnWorldMapUpdateRedPoint);
	}

	private void OnTick(float _1)
	{
		if (m_needRefreshDelegateRedPoint)
		{
			m_needRefreshDelegateRedPoint = false;
			RefreshDelegateRedPoint();
		}
	}

	private void OnLocalRedPointUpdate(int _1)
	{
		if (_1 == 91)
		{
			RefreshDelegateRedPoint();
		}
	}

	private void OnFuncOpenShowEnd(GameFunctionType _1)
	{
		if (_1 == GameFunctionType.GameFunctionType_DelegateMission)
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

	private void OnAddNewUnlockDelegateMission(int _1)
	{
		m_needRefreshDelegateRedPoint = true;
	}

	private void OnProcessingDelegateMissionCompleted(int _1)
	{
		RefreshDelegateRedPoint();
	}

	private void OnCancelDelegateMissionAck(int _1)
	{
		RefreshDelegateRedPoint();
	}

	private void OnProcessingDelegateMissionEndTimeUpdate(int _1)
	{
		RefreshDelegateRedPoint();
	}

	private void OnAcceptDelegateMissionAck(int _1)
	{
		RefreshDelegateRedPoint();
	}

	private void OnGetCompletedDelegateMissionReward(int _1, List<BagItem> _1, List<BagItem> _1)
	{
		RefreshDelegateRedPoint();
	}

	private void OnEventDistrictOpenChange(DistrictType _1)
	{
		RefreshDelegateRedPoint();
	}

	private void RefreshDelegateRedPoint()
	{
		IGamePlayer gamePlayer = (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer;
		DateTime dateTime = UnnaturalTimeCalculator._0024RMb(GameStaticVar.gamePlayer._0024Jpd());
		GetDelegateLocalSlotYearAndDay(out var , out var _2);
		bool num =  != dateTime.Year || _2 != dateTime.DayOfYear;
		int _3 = 0;
		int num2 = (num ? gamePlayer._0024EKD() : 0);
		int num3 = (num ? 1 : 0);
		m_tempUlongList.Clear();
		if (!gamePlayer._0024lpD(GameFunctionType.GameFunctionType_DelegateMission, out _3))
		{
			return;
		}
		foreach (ILBProcessingDelegateMissionBase item in gamePlayer._0024gKD())
		{
			if (item._0024HlD())
			{
				Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_DELEGATE, 1);
				return;
			}
			if (DelegateUIUtility.IsMissionAssist(item._0024ElD()))
			{
				num3--;
			}
			else
			{
				num2--;
			}
			m_tempUlongList.Add(item._0024elD());
		}
		foreach (WaitCooperateDelegateMissionInfo item2 in gamePlayer._0024PKD())
		{
			num3--;
			m_tempUlongList.Add(item2.m_id);
		}
		foreach (ConfigDataDelegateMissionInfo value in ConfigDataLoader.Instance.GetAllConfigDataDelegateMissionInfo().Values)
		{
			if (!m_tempUlongList.Contains(value.ID) && (!value.IsDisposable || !gamePlayer._0024JKD(value.ID)) && gamePlayer._0024RRD(value.District) && !UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_MountainRiverMission, value.ID, false) && gamePlayer._0024nKD(value.ID, out _3) && gamePlayer._0024KKD(value.ID))
			{
				if ((DelegateUIUtility.IsMissionAssist(value) && num3 > 0) || num2 > 0)
				{
					Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_DELEGATE, 1);
					return;
				}
				if (gamePlayer._0024lUd(GameFunctionType.GameFunctionType_DelegateMission, (int)value.District, value.ID))
				{
					Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_DELEGATE, 1);
					return;
				}
			}
		}
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_DELEGATE, 0);
	}

	private static void GetDelegateLocalSlotYearAndDay(out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		if (GameStaticVar.gamePlayer._0024PUd(GameFunctionType.GameFunctionType_DelegateMission, LocalSlotIndex, out var _2))
		{
			_1 = _2 / 1000;
			_1 = _2 % 1000;
		}
	}

	public static void SaveDelegateLocalSlotYearAndDay()
	{
		DateTime dateTime = UnnaturalTimeCalculator._0024RMb(GameStaticVar.gamePlayer._0024Jpd());
		int year = dateTime.Year;
		int dayOfYear = dateTime.DayOfYear;
		if (GameStaticVar.gamePlayer._0024PUd(GameFunctionType.GameFunctionType_DelegateMission, LocalSlotIndex, out var ))
		{
			int num =  / 1000;
			int num2 =  % 1000;
			if (num == year && num2 == dayOfYear)
			{
				return;
			}
		}
		int num3 = year * 1000 + dayOfYear;
		GameStaticVar.gamePlayer._0024pUd(GameFunctionType.GameFunctionType_DelegateMission, LocalSlotIndex);
		GameStaticVar.gamePlayer._0024OUd(GameFunctionType.GameFunctionType_DelegateMission, LocalSlotIndex, num3);
	}
}
