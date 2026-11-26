using Azur.Gameplay.ErrorCode;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.World.Proxy;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Flows;

public class TransPlayerStartTask : FlowTask
{
	private TransferTaskArgs m_TaskArgs;

	private bool m_Init;

	private bool m_InitializationFailed;

	private int m_Interval;

	protected override void OnStart()
	{
		m_TaskArgs = GetRunningArgs<TransferTaskArgs>();
		if (m_TaskArgs == null)
		{
			m_InitializationFailed = true;
			ErrorCode(EClientErrorCode.MissingTransferTaskArgs);
			return;
		}
		AzurWorld.positionMgr.Set(EPosLedgerSource.ClientPostTransfer, m_TaskArgs.transPos, Quaternion.Euler(m_TaskArgs.transRot));
		EntityHandle entity = EntityManager.GetEntity(m_TaskArgs.controlEntityId);
		if (entity != null && entity.IsValid())
		{
			entity.GetEntity<AliveEntity>().Transmit(ETransmitType.TransferStart, null);
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity != null && controllingEntity.IsValid())
		{
			controllingEntity.GetEntity<AliveEntity>().Transmit(ETransmitType.TransferStart, null);
		}
		if (GetRunningArgs<LoadingTypeArgs>().loadingType != ETranslateLoadingType.NearNoBlack && AzurWorld.positionMgr.TryGet(EPosLedgerSource.ClientPostTransfer, EPosLedgerUsage.Camera, out var snapshot))
		{
			CameraManager.PlayCreateVirtualPoint(snapshot.position, snapshot.rotation.eulerAngles);
		}
		m_Init = true;
		m_Interval = 0;
	}

	protected override void OnUpdate()
	{
		m_Interval++;
	}

	protected override void OnEnd()
	{
		m_Init = false;
		m_Interval = 0;
	}

	public override float GetTaskProgress()
	{
		return 0f;
	}

	public override bool IsTaskComplete()
	{
		if (!m_InitializationFailed)
		{
			if (m_Init)
			{
				return m_Interval > 5;
			}
			return false;
		}
		return true;
	}

	protected override void ResetTask()
	{
		m_Init = false;
		m_InitializationFailed = false;
		m_Interval = 0;
	}
}
