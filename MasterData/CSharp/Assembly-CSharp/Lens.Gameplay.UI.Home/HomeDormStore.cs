using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.UI.Home;

public class HomeDormStore : BaseStore
{
	private HomeRoleDailyTopicData m_homeDormRoleDailyTopicData = new HomeRoleDailyTopicData();

	private ulong m_DormRoleGuid;

	public bool IsHomeDormTwoInteractionAchievementCompleteCache;

	public HomeRoleDailyTopicData HomeRoleDailyTopicData => m_homeDormRoleDailyTopicData;

	public HomeDormHeroBackGroundData homeDormHeroBackGroundData { get; private set; } = new HomeDormHeroBackGroundData();

	public override void Initialize()
	{
		m_homeDormRoleDailyTopicData.Initialize();
		homeDormHeroBackGroundData.Initialize();
	}

	public void OnSCDormHeroInfo_6217(int errorCode, SCDormHeroInfo dormHeroInfo)
	{
		if (errorCode == 0 && dormHeroInfo != null)
		{
			m_DormRoleGuid = dormHeroInfo.heroId;
			EventAdapter<EHomeDormStoreEvent>.instance.Dispatch(EHomeDormStoreEvent.HomeDormHeroChange);
		}
	}

	public void OnHomeSync(int errCode, SCHomeSync scHomeSync)
	{
		if (errCode == 0)
		{
			homeDormHeroBackGroundData.OnHomeSync(scHomeSync);
		}
	}

	public override void Clear()
	{
		m_homeDormRoleDailyTopicData.Clear();
		homeDormHeroBackGroundData.Clear();
		AzurWorld.HomeDormMgr?.OnDisposeFurniture();
		EventAdapter<EHomeDormStoreEvent>.instance?.Dispatch(EHomeDormStoreEvent.FurnitureRefresh);
		m_DormRoleGuid = 0uL;
	}

	public void OnRegisterEvent(EHomeDormStoreEvent eventMessage, IEventDispatcher<EHomeDormStoreEvent>.Listener listener)
	{
		EventAdapter<EHomeDormStoreEvent>.instance.Listen(eventMessage, listener);
	}

	public void OnUnregisterEvent(EHomeDormStoreEvent eventMessage, IEventDispatcher<EHomeDormStoreEvent>.Listener listener)
	{
		EventAdapter<EHomeDormStoreEvent>.instance.Cancel(eventMessage, listener);
	}

	public int OnGetDormRoleId()
	{
		HeroData heroData = ((m_DormRoleGuid != 0) ? AzurWorld.heroMgr.GetHero(m_DormRoleGuid) : null);
		if (heroData == null)
		{
			MJLog.LogError("Dorm Scene RoleGuid = {0} is null, return 米莎 roleId = 107002", m_DormRoleGuid);
			return 107002;
		}
		return heroData.configId;
	}

	public ulong OnGetDormRoleGuid()
	{
		return m_DormRoleGuid;
	}

	public List<int> OnGetAllFurnitureId(int roleId)
	{
		HeroData heroByConfigId = AzurWorld.heroMgr.GetHeroByConfigId(roleId);
		List<int> list = new List<int>(8);
		if (heroByConfigId == null)
		{
			return list;
		}
		int num = AzurWorld.Instance.CurWorldId / 10 * 10;
		foreach (int furniture in heroByConfigId.furnitures)
		{
			if (TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetData(furniture).sceneId == num)
			{
				list.Add(furniture);
			}
		}
		return list;
	}

	public void ReqHeroInOrOutHomeDormitory(uint buildingGuid, ulong heroGuidOfIn, ulong heroGuidOfOut, uint index, Action callback)
	{
		CSHomeDormCheckInfo cSHomeDormCheckInfo = new CSHomeDormCheckInfo();
		cSHomeDormCheckInfo.buildGuid = buildingGuid;
		cSHomeDormCheckInfo.heroIn = heroGuidOfIn;
		cSHomeDormCheckInfo.heroOut = heroGuidOfOut;
		cSHomeDormCheckInfo.dormIndex = index;
		NetManager.SendMessage(CSProtoIDType.CSProtoHomeDormCheckIn, cSHomeDormCheckInfo, (int errCode, object msgData) =>
		{
			if (errCode == 0)
			{
				callback?.Invoke();
			}
		});
	}
}
