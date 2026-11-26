using System;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

public class PositionManager : BasePlay<EPlayerEvent>
{
	private PositionController m_Controller;

	protected override void OnCreate()
	{
		base.OnCreate();
		m_Controller = new PositionController();
		m_Controller.OnCreate();
	}

	protected override void OnDispose()
	{
		m_Controller?.OnDestroy();
		m_Controller = null;
		base.OnDispose();
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		m_Controller?.OnUpdate(deltaTime);
	}

	public void OnEntityCreateSeed(int entityId, Vector3 seedPos, Quaternion seedRot)
	{
		m_Controller?.Calibration.OnEntityCreateSeed(entityId, seedPos, seedRot);
	}

	public bool OnEntityReady(int entityId, EPosLedgerSource calibrationMask, Action<PositionSnapshot> onCalibrationRequired)
	{
		if (m_Controller != null)
		{
			return m_Controller.Calibration.OnEntityReady(entityId, calibrationMask, onCalibrationRequired);
		}
		return false;
	}

	public void RemoveEntitySeed(int entityId)
	{
		m_Controller?.Calibration.RemoveEntitySeed(entityId);
	}

	public void CleanupTrackedEntity(int entityId)
	{
		m_Controller?.Calibration.CleanupTrackedEntity(entityId);
	}

	public void Set(EPosLedgerSource source, Vector3 position, Quaternion rotation)
	{
		m_Controller?.Ledger.Set(source, position, rotation);
	}

	public void Set(EPosLedgerSource source, Vector3 position)
	{
		m_Controller?.Ledger.Set(source, position);
	}

	public void Invalidate(EPosLedgerSource sources)
	{
		m_Controller?.Ledger.Invalidate(sources);
	}

	public bool TryGet(EPosLedgerSource mask, out PositionSnapshot snapshot)
	{
		snapshot = default;
		if (m_Controller != null)
		{
			return m_Controller.Ledger.TryGet(mask, out snapshot);
		}
		return false;
	}

	public bool TryGet(EPosLedgerSource mask, EPosLedgerUsage usage, out PositionSnapshot snapshot)
	{
		snapshot = default;
		if (m_Controller != null)
		{
			return m_Controller.Ledger.TryGet(mask, usage, out snapshot);
		}
		return false;
	}

	public bool TryGet(EPosLedgerSource mask, EPosLedgerUsage usage, Action<PositionSnapshot> onHit)
	{
		if (m_Controller != null)
		{
			return m_Controller.Ledger.TryGet(mask, usage, onHit);
		}
		return false;
	}

	public bool TryGetLiveControlling(out Vector3 position)
	{
		position = default;
		if (m_Controller != null)
		{
			return m_Controller.Ledger.TryGetLiveControlling(out position);
		}
		return false;
	}

	public bool TryGetLiveControlling(out Vector3 position, out Quaternion rotation)
	{
		position = default;
		rotation = Quaternion.identity;
		if (m_Controller != null)
		{
			return m_Controller.Ledger.TryGetLiveControlling(out position, out rotation);
		}
		return false;
	}

	public bool TryGetBirthPosition(out Vector3 position, out Quaternion rotation)
	{
		position = default;
		rotation = Quaternion.identity;
		if (m_Controller != null)
		{
			return m_Controller.Ledger.TryGetBirthPosition(out position, out rotation);
		}
		return false;
	}

	public void ClearLedger()
	{
		m_Controller?.Ledger.Clear();
	}

	public void BindMyPlayerUnit(MyPlayerUnit unit)
	{
		m_Controller?.MyPlayer.BindMyPlayerUnit(unit);
	}

	public void UnbindMyPlayerUnit()
	{
		m_Controller?.MyPlayer.UnbindMyPlayerUnit();
	}

	public Transform GetTransferBindPoint()
	{
		return m_Controller?.Transfer.GetTransferBindPoint();
	}

	public void SetTransferPoint(Vector3 lookPos, Vector3 lookRot)
	{
		m_Controller?.Transfer.SetTransferPoint(lookPos, lookRot);
	}

	public void ClearTransferPoint()
	{
		m_Controller?.Transfer.ClearTransferPoint();
	}

	public void ClientTransferStartFlow(Vector3 pos, Vector3 rot, Action callBack = null)
	{
		EntityManager.MainPlayer?.entity?.Transmit(ETransmitType.ResetPreInputCache, null);
		m_Controller?.Transfer.ClientTransferStartFlow(pos, rot, callBack);
	}

	public void ClientTransferStartFlow(Vector3 pos, Vector3 rot, ETranslateLoadingType type, Action callBack = null)
	{
		EntityManager.MainPlayer?.entity?.Transmit(ETransmitType.ResetPreInputCache, null);
		m_Controller?.Transfer.ClientTransferStartFlow(pos, rot, type, callBack);
	}

	public void SyncPlayerState(WorldMapNotify notifydata)
	{
		m_Controller?.Transfer.SyncPlayerState(notifydata);
	}

	public void CheckPlayerPos(bool check)
	{
		m_Controller?.MyPlayer.CheckPlayerPos(check);
	}

	public void SyncMyPlayerMoveOnEnterScene(WorldMapNotify notifyData)
	{
		m_Controller?.Transfer.SyncMyPlayerMoveOnEnterScene(notifyData);
	}

	internal void PopulateClientSceneBirth(ref Vector3 position, ref Quaternion rotation)
	{
		m_Controller?.MyPlayer.PopulateClientSceneBirth(ref position, ref rotation);
	}

	internal void GetCurSceneBirthPos(ref Vector3 position, ref Quaternion rotation)
	{
		m_Controller?.MyPlayer.GetCurSceneBirthPos(ref position, ref rotation);
	}

	internal void GetTargetBirthPos(ref Vector3 position, ref Quaternion rotation)
	{
		m_Controller?.MyPlayer.GetTargetBirthPos(ref position, ref rotation);
	}

	internal void GetSceneLoadBirthPosAndRot(out Vector3 position, out Vector3 rotation)
	{
		position = Vector3.zero;
		rotation = Vector3.zero;
		m_Controller?.MyPlayer.GetSceneLoadBirthPosAndRot(out position, out rotation);
	}

	internal bool TryGetSceneLoadBirthSnapshotForCamera(out PositionSnapshot snapshot)
	{
		if (TryGet(EPosLedgerSource.ServerSync | EPosLedgerSource.ServerSceneBirth | EPosLedgerSource.ClientSceneBirth, EPosLedgerUsage.Camera, out snapshot))
		{
			return true;
		}
		GetSceneLoadBirthPosAndRot(out var position, out var rotation);
		if (TryGet(EPosLedgerSource.ServerSync | EPosLedgerSource.ServerSceneBirth | EPosLedgerSource.ClientSceneBirth, EPosLedgerUsage.Camera, out snapshot))
		{
			return true;
		}
		Set(EPosLedgerSource.ServerSceneBirth, position, Quaternion.Euler(rotation));
		return TryGet(EPosLedgerSource.ServerSync | EPosLedgerSource.ServerSceneBirth | EPosLedgerSource.ClientSceneBirth, EPosLedgerUsage.Camera, out snapshot);
	}
}
