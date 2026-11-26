using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Dungeon.MultipleComponent;

public class HeroAllDieComponent : IDungeonComponent, IClass
{
	private Action<bool> m_AllDieCallback;

	private List<int> m_DieHeroIdList = new List<int>();

	private int m_HeroEntityID;

	private Dictionary<long, List<ulong>> m_TeamHeroDict = new Dictionary<long, List<ulong>>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		Stop();
	}

	public EDungeonComponentType GetComponentType()
	{
		return EDungeonComponentType.HeroAllDieComponent;
	}

	public void Init(IDungeonComponentData data)
	{
		if (data is HeroAllDieInitData heroAllDieInitData)
		{
			m_AllDieCallback = heroAllDieInitData.allDieCallback;
		}
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity != null && controllingHeroEntity.IsValid() && controllingHeroEntity.entity is AliveEntity aliveEntity && aliveEntity.data.isMainControl)
		{
			m_HeroEntityID = EntityManager.ControllingHeroEntity.entity.data.entityId;
			AddMainControlHandler(m_HeroEntityID);
		}
		AddRegisterEvent();
	}

	private void AddRegisterEvent()
	{
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
	}

	private void RemoveRegisterEvent()
	{
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
	}

	private bool AddMainControlHandler(int aliveEntityID)
	{
		if (aliveEntityID == 0)
		{
			return false;
		}
		EntityHandle aliveEntity = EntityManager.GetAliveEntity(aliveEntityID);
		if (aliveEntity == null || aliveEntity.entity == null)
		{
			return false;
		}
		aliveEntity.entity.handler.aliveStateChangeHandler.Add(AliveStateChangeHandler);
		return true;
	}

	private bool RemoveMainControlHandler(int aliveEntityID)
	{
		if (aliveEntityID == 0)
		{
			return false;
		}
		EntityHandle aliveEntity = EntityManager.GetAliveEntity(aliveEntityID);
		if (aliveEntity == null || aliveEntity.entity == null)
		{
			return false;
		}
		aliveEntity.entity.handler.aliveStateChangeHandler.Remove(AliveStateChangeHandler);
		return true;
	}

	private void AliveStateChangeHandler(EEntityAliveState state)
	{
		switch (state)
		{
		case EEntityAliveState.Alive:
			AliveEntity(m_HeroEntityID);
			break;
		case EEntityAliveState.Dead:
			DeadEntity(m_HeroEntityID);
			RemoveMainControlHandler(m_HeroEntityID);
			m_HeroEntityID = 0;
			break;
		case EEntityAliveState.OverHurt:
			DeadEntity(m_HeroEntityID);
			break;
		case EEntityAliveState.Dying:
			break;
		}
	}

	private void DeadEntity(int aliveEntityID)
	{
		m_DieHeroIdList.Add(aliveEntityID);
		if (CheckAllDie())
		{
			m_AllDieCallback?.Invoke(obj: true);
		}
	}

	private void AliveEntity(int aliveEntityID)
	{
		m_DieHeroIdList.Remove(aliveEntityID);
		m_AllDieCallback?.Invoke(obj: false);
	}

	private bool CheckAllDie()
	{
		foreach (KeyValuePair<int, FormationHero> formationHero in AzurWorld.playerMgr.myPlayerData.formationHeroes)
		{
			if (!m_DieHeroIdList.Contains(formationHero.Value.heroEntityId))
			{
				return false;
			}
		}
		return true;
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		if (m_HeroEntityID != 0)
		{
			ResetLastHero(m_HeroEntityID);
			m_HeroEntityID = 0;
		}
		m_HeroEntityID = EntityManager.ControllingHeroEntity.entity.data.entityId;
		AddMainControlHandler(m_HeroEntityID);
		AliveEntity(m_HeroEntityID);
	}

	private bool ResetLastHero(int heroEntityID)
	{
		if (EntityManager.GetAliveEntity(heroEntityID) == null)
		{
			return false;
		}
		RemoveMainControlHandler(heroEntityID);
		return true;
	}

	public void Execute(IDungeonComponentData data)
	{
	}

	public void Refresh(IDungeonComponentData data)
	{
	}

	public void Update(float deltaTime)
	{
	}

	public void Stop()
	{
		m_AllDieCallback = null;
		if (m_HeroEntityID != 0)
		{
			RemoveMainControlHandler(m_HeroEntityID);
		}
		m_HeroEntityID = 0;
		RemoveRegisterEvent();
	}
}
