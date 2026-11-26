using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.Modules.BigWorld.Service;

public class NpcPlaySummonKiboActionBt : BtActionTaskBase
{
	private const string IdleStateName = "Idle";

	private const float CrossFadeDuration = 0.1f;

	private const float ActionCompleteThreshold = 0.9f;

	public ulong m_selfEntityUUID;

	public AliveEntity m_selfEntity;

	private bool isPlaying;

	private bool waitTransition;

	private List<string> actionNames;

	private int actionIdx;

	protected override void OnBtReset()
	{
		status = BtTaskStatus.Resting;
		m_selfEntityUUID = 0uL;
		m_selfEntity = null;
		isPlaying = false;
		waitTransition = false;
		actionNames = null;
		actionIdx = 0;
	}

	public void Init(ulong entityUUID)
	{
		m_selfEntityUUID = entityUUID;
	}

	private void InitData()
	{
		m_selfEntity = EntityManager.GetAliveEntityByUUIDFast(m_selfEntityUUID)?.GetEntity<AliveEntity>();
		actionNames = KiboDuelAPI.GetMapData().GetNpcSummonAction();
		actionIdx = 0;
		isPlaying = false;
		waitTransition = false;
	}

	protected override void OnExecute()
	{
		InitData();
	}

	protected override void OnUpdate()
	{
		if (m_selfEntity == null || actionNames == null)
		{
			EndAction(success: false);
			return;
		}
		if (!isPlaying)
		{
			if (actionNames.Count <= 0)
			{
				EndAction(success: false);
				return;
			}
			m_selfEntity.data.animator.CrossFade(actionNames.get_Item(0), 0.1f);
			isPlaying = true;
			waitTransition = true;
			return;
		}
		float num = (float)m_selfEntity.data.animator.GetCurrentAnimatorStateInfo(0).normalizedTime;
		if (waitTransition)
		{
			if (num < 0.9f)
			{
				waitTransition = false;
			}
		}
		else if (num > 0.9f && !PlayNextAction())
		{
			isPlaying = false;
			m_selfEntity.data.animator.CrossFade("Idle", 0.1f);
			EndAction(success: true);
		}
	}

	private bool PlayNextAction()
	{
		actionIdx++;
		if (actionIdx >= actionNames.Count)
		{
			return false;
		}
		m_selfEntity.data.animator.CrossFade(actionNames.get_Item(actionIdx), 0.1f);
		waitTransition = true;
		return true;
	}

	protected override void OnStop()
	{
		KiboDuelPlaySummonAction kiboDuelPlaySummonAction = ProtoFactory.Get<KiboDuelPlaySummonAction>();
		kiboDuelPlaySummonAction.uuid = m_selfEntityUUID;
		NetManager.SendMessage(CSProtoIDType.CSProtoKiboDuelPlaySummonActionFinish, kiboDuelPlaySummonAction, null, isMask: false);
		base.OnStop();
	}
}
