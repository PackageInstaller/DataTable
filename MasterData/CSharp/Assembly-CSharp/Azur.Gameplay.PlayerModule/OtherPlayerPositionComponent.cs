using System.Collections.Generic;
using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

internal sealed class OtherPlayerPositionComponent
{
	private readonly Dictionary<long, OtherPlayerUnit> m_boundOtherPlayerUnits = new Dictionary<long, OtherPlayerUnit>();

	private readonly PlayerManager m_PlayerMgr;

	internal OtherPlayerPositionComponent(PlayerManager playerMgr)
	{
		m_PlayerMgr = playerMgr;
	}

	internal void OnCreate()
	{
		RegisterOtherPlayerEvents();
	}

	internal void OnDestroy()
	{
		UnregisterOtherPlayerEvents();
	}

	private void RegisterOtherPlayerEvents()
	{
		m_PlayerMgr.RegisterEvent(EPlayerEvent.EPlayerUnitCreateEvent, OnOtherPlayerUnitCreate);
		m_PlayerMgr.RegisterEvent(EPlayerEvent.EPlayerUnitDispose, OnOtherPlayerUnitDispose);
		foreach (KeyValuePair<long, PlayerUnit> otherPlayerUnit in m_PlayerMgr.otherPlayerUnits)
		{
			if (otherPlayerUnit.Value is OtherPlayerUnit unit)
			{
				BindOtherPlayerUnit(unit);
			}
		}
	}

	private void UnregisterOtherPlayerEvents()
	{
		m_PlayerMgr.UnregisterEvent(EPlayerEvent.EPlayerUnitCreateEvent, OnOtherPlayerUnitCreate);
		m_PlayerMgr.UnregisterEvent(EPlayerEvent.EPlayerUnitDispose, OnOtherPlayerUnitDispose);
		foreach (KeyValuePair<long, OtherPlayerUnit> boundOtherPlayerUnit in m_boundOtherPlayerUnits)
		{
			UnbindOtherPlayerUnit(boundOtherPlayerUnit.Value);
		}
		m_boundOtherPlayerUnits.Clear();
	}

	private void OnOtherPlayerUnitCreate(EPlayerEvent id, VarList args)
	{
		uint num = (uint)args.GetInt(0);
		if (num != m_PlayerMgr.myPlayerId && m_PlayerMgr.GetPlayerUnit(num) is OtherPlayerUnit unit)
		{
			BindOtherPlayerUnit(unit);
		}
	}

	private void OnOtherPlayerUnitDispose(EPlayerEvent id, VarList args)
	{
		uint num = (uint)args.GetInt(0);
		if (m_boundOtherPlayerUnits.TryGetValue(num, out var value))
		{
			UnbindOtherPlayerUnit(value);
			m_boundOtherPlayerUnits.Remove(num);
		}
	}

	private void BindOtherPlayerUnit(OtherPlayerUnit unit)
	{
		if (unit != null)
		{
			long key = unit.playerData.playerId;
			if (!m_boundOtherPlayerUnits.ContainsKey(key))
			{
				m_boundOtherPlayerUnits.set_Item(key, unit);
				unit.AttachEvent(EPlayerInternalEvent.OnOtherPlayerPositionRefresh, OnOtherPlayerPositionRefresh);
				unit.AttachEvent(EPlayerInternalEvent.OnOtherPlayerRotationRefresh, OnOtherPlayerRotationRefresh);
			}
		}
	}

	private void UnbindOtherPlayerUnit(OtherPlayerUnit unit)
	{
		if (unit != null)
		{
			unit.RemoveEvent(EPlayerInternalEvent.OnOtherPlayerPositionRefresh, OnOtherPlayerPositionRefresh);
			unit.RemoveEvent(EPlayerInternalEvent.OnOtherPlayerRotationRefresh, OnOtherPlayerRotationRefresh);
		}
	}

	private void OnOtherPlayerRotationRefresh(long playerid, EPlayerInternalEvent prop, VarList vars)
	{
		Quaternion quaternion = vars.GetQuaternion(0);
		OtherPlayerData otherPlayerData = m_PlayerMgr.GetOtherPlayerData((uint)playerid);
		if (otherPlayerData == null)
		{
			return;
		}
		OtherPlayerFormationHero mainControlFormationHero = otherPlayerData.mainControlFormationHero;
		if (mainControlFormationHero != null)
		{
			EntityHandle heroEntity = mainControlFormationHero.GetHeroEntity();
			if (heroEntity != null && heroEntity.IsValid())
			{
				heroEntity.GetEntity<HeroEntity>().transform.rotation = quaternion;
			}
		}
	}

	private void OnOtherPlayerPositionRefresh(long playerid, EPlayerInternalEvent prop, VarList vars)
	{
		Vector3 v = vars.GetV3(0);
		OtherPlayerData otherPlayerData = m_PlayerMgr.GetOtherPlayerData((uint)playerid);
		if (otherPlayerData == null)
		{
			return;
		}
		OtherPlayerFormationHero mainControlFormationHero = otherPlayerData.mainControlFormationHero;
		if (mainControlFormationHero != null)
		{
			EntityHandle heroEntity = mainControlFormationHero.GetHeroEntity();
			if (heroEntity != null && heroEntity.IsValid())
			{
				heroEntity.GetEntity<HeroEntity>().SetPosition(v);
			}
		}
	}
}
