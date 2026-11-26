using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

internal sealed class PositionCalibrationComponent
{
	private struct EntitySeedRecord
	{
		public Vector3 position;

		public Quaternion rotation;
	}

	private readonly Dictionary<int, EntitySeedRecord> m_entitySeeds = new Dictionary<int, EntitySeedRecord>(16);

	private readonly PlayerManager m_PlayerMgr;

	private readonly PositionLedgerComponent m_Ledger;

	internal PositionCalibrationComponent(PlayerManager playerMgr, PositionLedgerComponent ledger)
	{
		m_PlayerMgr = playerMgr;
		m_Ledger = ledger;
	}

	internal void OnCreate()
	{
		m_PlayerMgr.RegisterEvent(EPlayerEvent.EPlayerOwnedEntityToClear, OnPlayerOwnedEntityToClear);
	}

	internal void OnDestroy()
	{
		m_PlayerMgr.UnregisterEvent(EPlayerEvent.EPlayerOwnedEntityToClear, OnPlayerOwnedEntityToClear);
		m_entitySeeds.Clear();
	}

	internal void OnEntityCreateSeed(int entityId, Vector3 seedPos, Quaternion seedRot)
	{
		m_entitySeeds.set_Item(entityId, new EntitySeedRecord
		{
			position = seedPos,
			rotation = seedRot
		});
	}

	internal bool OnEntityReady(int entityId, EPosLedgerSource calibrationMask, Action<PositionSnapshot> onCalibrationRequired)
	{
		if (!m_entitySeeds.TryGetValue(entityId, out var value))
		{
			return false;
		}
		m_entitySeeds.Remove(entityId);
		if (!m_Ledger.TryGet(calibrationMask, EPosLedgerUsage.Calibration, out var snapshot))
		{
			return false;
		}
		if ((value.position - snapshot.position).sqrMagnitude < 0.0625f)
		{
			return false;
		}
		onCalibrationRequired?.Invoke(snapshot);
		return true;
	}

	internal void RemoveEntitySeed(int entityId)
	{
		m_entitySeeds.Remove(entityId);
	}

	internal void CleanupTrackedEntity(int entityId)
	{
		if (entityId != 0)
		{
			RemoveEntitySeed(entityId);
		}
	}

	private void OnPlayerOwnedEntityToClear(EPlayerEvent id, VarList args)
	{
		CleanupTrackedEntity(args.GetInt(0));
	}
}
