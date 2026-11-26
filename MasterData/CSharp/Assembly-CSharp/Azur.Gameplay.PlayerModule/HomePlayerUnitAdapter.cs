using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.PlayerModule;

public class HomePlayerUnitAdapter : PlayerUnitAdapter
{
	protected override void OnCreate()
	{
		m_HeroMgr.RegisterEvent(EHeroEvent.ESyncHeroWearPet, OnSyncHeroWearPet);
		EventAdapter<EPetStoreEvent>.instance.Listen(EPetStoreEvent.refreshWearPetSkin, OnRefreshWearPetSkin);
	}

	protected override void OnDispose()
	{
		m_HeroMgr.UnregisterEvent(EHeroEvent.ESyncHeroWearPet, OnSyncHeroWearPet);
		EventAdapter<EPetStoreEvent>.instance.Cancel(EPetStoreEvent.refreshWearPetSkin, OnRefreshWearPetSkin);
	}

	protected override EPlayerMainControlType GetDataMainControlType()
	{
		if (AzurWorld.playerMgr.myPlayerData.isKiBoTransformMainControl)
		{
			return EPlayerMainControlType.KiBoTransform;
		}
		if (m_MountMgr.GetRideMountId() != 0)
		{
			return EPlayerMainControlType.Mount;
		}
		return EPlayerMainControlType.Formation;
	}

	protected override void RefreshFormationData(bool isForce)
	{
		bool ignorePet = AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.HomeDorm;
		FormationUtil.GetDefaultFormationCreateDataList(ref m_FormationCreateDataDic, isConfig: false, ignorePet, isServerPos: true);
		m_PlayerMgr.myPlayerData.formationMainControlIndex = 0;
		m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnFormationHeroDataRefresh, VarList.Get() < m_FormationCreateDataDic);
	}

	protected override void RefreshMountData()
	{
		m_PlayerData.mountData.mountStatus = m_MountMgr.GetRideMountStatus();
		m_PlayerData.mountData.mountGuid = m_MountMgr.GetRideMountId();
		m_PlayerData.mountData.mountConfigId = MountUtil.GetMountConfigId(m_MountMgr.GetRideMountId());
	}
}
