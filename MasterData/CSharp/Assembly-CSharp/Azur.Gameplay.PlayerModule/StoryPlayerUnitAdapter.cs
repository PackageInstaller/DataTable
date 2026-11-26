using Azur.Gameplay.Core;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.PlayerModule;

public class StoryPlayerUnitAdapter : PlayerUnitAdapter
{
	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
	}

	protected override void RefreshFormationData(bool isForce)
	{
		int mainControlIndex = -1;
		FormationUtil.TryGetCurFormationWithHero(ref m_FormationCreateDataDic, ref mainControlIndex, m_HeroMgr.GetDefaultHeroGuid(), 199001, ECreateModule.Story);
		if (m_FormationCreateDataDic.TryGetValue(mainControlIndex, out var value))
		{
			HeroData heroData = AzurWorld.playerMgr.myPlayerData.heroData?.GetHero(value.heroConfigId);
			if (heroData != null)
			{
				ulong guid = heroData.guid;
				AzurWorld.service.entity.TryGetEntitySyncBlock(guid, out var syncBlock);
				if (syncBlock.hp <= 0)
				{
					mainControlIndex = -1;
					if (!m_FormationCreateDataDic.TryGetValue(mainControlIndex, out var value2))
					{
						value2 = ClassManager.Get<HeroCreateData>();
					}
					FormationUtil.GetClientFormationHeroCreateDataByConfigId(value.heroConfigId, ref value2);
					m_FormationCreateDataDic.set_Item(mainControlIndex, value2);
				}
			}
		}
		if (m_FormationCreateDataDic.TryGetValue(mainControlIndex, out var value3))
		{
			StateModeTypeMask stateModeTypeMask = StateModeTypeMask.HeroStory;
			value3.stateModeTypeMask = stateModeTypeMask;
		}
		m_PlayerMgr.myPlayerData.formationMainControlIndex = mainControlIndex;
		m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnFormationHeroDataRefresh, VarList.Get() < m_FormationCreateDataDic);
	}

	protected override void RefreshMountData()
	{
		ulong rideMountId = m_MountMgr.GetRideMountId();
		if (rideMountId != 0L || !MountUtil.IsRidingLocalMount())
		{
			m_PlayerData.mountData.mountStatus = m_MountMgr.GetRideMountStatus();
			m_PlayerData.mountData.mountGuid = rideMountId;
			m_PlayerData.mountData.mountConfigId = MountUtil.GetMountConfigId(rideMountId);
		}
	}

	protected override EPlayerMainControlType GetDataMainControlType()
	{
		if (m_MountMgr.GetRideMountId() != 0)
		{
			return EPlayerMainControlType.Mount;
		}
		if (MountUtil.IsRidingLocalMount())
		{
			return EPlayerMainControlType.Mount;
		}
		return EPlayerMainControlType.Formation;
	}
}
