using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.PlayerModule;

public class PhotoPlayerUnitAdapter : PlayerUnitAdapter
{
	private PhotoPlayManager m_PhotoPlayMgr => AzurWorld.photoMgr;

	protected override void OnCreate()
	{
		m_FormationMgr.RegisterEvent(EFormationEvent.ECallPlayerUnitSwitchToFormation, OnCallSwitchToFormationMainControl);
		m_MountMgr.RegisterEvent(EMountEvent.ERefreshMountStatus, OnSyncMountStatusServerData);
		m_MountMgr.RegisterEvent(EMountEvent.ECallPlayerUnitRideMount, OnCallRideMountByServer);
		m_MountMgr.RegisterEvent(EMountEvent.ECallPlayerUnitLeaveMount, OnCallLeaveMountByServer);
	}

	protected override void OnDispose()
	{
		m_FormationMgr.UnregisterEvent(EFormationEvent.ECallPlayerUnitSwitchToFormation, OnCallSwitchToFormationMainControl);
		m_MountMgr.UnregisterEvent(EMountEvent.ERefreshMountStatus, OnSyncMountStatusServerData);
		m_MountMgr.UnregisterEvent(EMountEvent.ECallPlayerUnitRideMount, OnCallRideMountByServer);
		m_MountMgr.UnregisterEvent(EMountEvent.ECallPlayerUnitLeaveMount, OnCallLeaveMountByServer);
	}

	protected override void RefreshFormationData(bool isForce)
	{
	}

	protected override void RefreshMountData()
	{
		m_PlayerData.mountData.mountStatus = m_PhotoPlayMgr.mountStatus;
		m_PlayerData.mountData.mountGuid = m_MountMgr.GetRideMountId();
		m_PlayerData.mountData.mountConfigId = MountUtil.GetMountConfigId(m_MountMgr.GetRideMountId());
	}
}
