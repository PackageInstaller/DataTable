using Azur.Gameplay.Core;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public class PlayableUnitAdapter : PlayerUnitAdapter
{
	private int m_OverrideMountId;

	private WorldMapPlayerMountStatusType m_OverrideMountState;

	private EPetCreateType m_createType;

	private int m_HeroConfigId = -1;

	private bool m_ForceIgnoreDeath;

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		FormationHero formationHero = m_PlayerData.GetFormationHero(-1);
		if (formationHero != null)
		{
			formationHero.createData.OnReset();
			formationHero.Clear();
		}
		m_HeroConfigId = -1;
		m_ForceIgnoreDeath = false;
		m_OverrideMountId = 0;
		m_OverrideMountState = WorldMapPlayerMountStatusType.WmpmstDefault;
		m_createType = EPetCreateType.BigWorld;
	}

	public void SetHeroConfigId(int configId = -1)
	{
		m_HeroConfigId = configId;
	}

	public void SetForceIgnoreDeath(bool force)
	{
		m_ForceIgnoreDeath = force;
	}

	public void SetOverrideMountData(int mountId, WorldMapPlayerMountStatusType mountState, EPetCreateType createType = EPetCreateType.None)
	{
		m_OverrideMountId = mountId;
		m_OverrideMountState = mountState;
		m_createType = createType;
	}

	protected override void RefreshFormationData(bool isForce = false)
	{
		if (m_HeroConfigId < 0)
		{
			return;
		}
		int mainControlIndex = -1;
		ulong num = 0uL;
		if (m_HeroConfigId == 0)
		{
			num = m_HeroMgr.GetDefaultHeroGuid();
			if (!m_ForceIgnoreDeath)
			{
				AzurWorld.service.entity.TryGetEntitySyncBlock(num, out var syncBlock);
				if (syncBlock.hp <= 0)
				{
					AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
					if (aliveEntity != null && aliveEntity.isAlive)
					{
						num = aliveEntity.data.UUID;
					}
				}
			}
		}
		FormationUtil.TryGetCurFormationWithHero(ref m_FormationCreateDataDic, ref mainControlIndex, num, m_HeroConfigId, ECreateModule.Playable);
		if (m_FormationCreateDataDic.TryGetValue(mainControlIndex, out var value))
		{
			HeroData heroData = AzurWorld.playerMgr.myPlayerData.heroData?.GetHero(value.heroConfigId);
			if (heroData != null)
			{
				AzurWorld.service.entity.TryGetEntitySyncBlock(heroData.guid, out var syncBlock2);
				if (syncBlock2.hp <= 0)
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
		if (m_FormationCreateDataDic.TryGetValue(-1, out var value3))
		{
			value3.createModule = ECreateModule.Playable;
		}
		m_PlayerData.formationMainControlIndex = mainControlIndex;
		m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnFormationHeroDataRefresh, VarList.Get() < m_FormationCreateDataDic);
	}

	protected override void RefreshMountData()
	{
		if (m_OverrideMountId != 0)
		{
			m_PlayerData.mountData.mountConfigId = m_OverrideMountId;
			m_PlayerData.mountData.mountGuid = 1uL;
			m_PlayerData.mountData.mountStatus = m_OverrideMountState;
			m_PlayerData.mountData.petCreateType = m_createType;
		}
	}
}
