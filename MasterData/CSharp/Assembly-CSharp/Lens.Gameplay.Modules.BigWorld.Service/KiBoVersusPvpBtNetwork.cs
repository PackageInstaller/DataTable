using System.Collections.Generic;
using Gameplay.Modules.BigWorld.Core.Synchronizing;
using Lens.Framework;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Service;

public class KiBoVersusPvpBtNetwork : BaseNetwork, INetworkUpdate, INetwork
{
	private List<BtActionTaskBase> m_actionTasks = new List<BtActionTaskBase>();

	public void OnUpdate()
	{
		for (int i = 0; i < m_actionTasks.Count; i++)
		{
			BtActionTaskBase btActionTaskBase = m_actionTasks.get_Item(i);
			if (btActionTaskBase.status == BtTaskStatus.Running)
			{
				btActionTaskBase.Execute();
			}
		}
		for (int num = m_actionTasks.Count - 1; num >= 0; num--)
		{
			if (m_actionTasks.get_Item(num).status != BtTaskStatus.Running)
			{
				m_actionTasks.RemoveAt(num);
			}
		}
	}

	public void ClearPauseData()
	{
	}

	public override void Dispose()
	{
		m_actionTasks.Clear();
		m_actionTasks = null;
		base.Dispose();
	}

	public void OnMoveToPos(SCEntityMove data)
	{
		foreach (BtActionTaskBase actionTask in m_actionTasks)
		{
			if (actionTask is MoveToPosBt moveToPosBt && moveToPosBt.m_selfEntityUUID == data.uuid && moveToPosBt.status == BtTaskStatus.Running)
			{
				moveToPosBt.EndAction(success: true);
				break;
			}
		}
		MoveToPosBt moveToPosBt2 = ClassManager.Get<MoveToPosBt>();
		moveToPosBt2.Init(data);
		moveToPosBt2.Execute();
		m_actionTasks.Add(moveToPosBt2);
	}

	public void OnStopMoveToPos(SCEntityMove data)
	{
		foreach (BtActionTaskBase actionTask in m_actionTasks)
		{
			if (actionTask is MoveToPosBt moveToPosBt && moveToPosBt.m_selfEntityUUID == data.uuid)
			{
				_ = moveToPosBt.status;
				_ = 1;
				Vector3 vector = data.target.ToClientPos();
				Vector3 position = m_entity.transform.position;
				Vector3.SqrMagnitude(vector - position);
				_ = 2f;
				moveToPosBt.EndAction(success: true);
				data.Release();
				return;
			}
		}
		data.Release();
	}

	public void OnKiboPathMove(SCKiboMove data)
	{
		foreach (BtActionTaskBase actionTask in m_actionTasks)
		{
			if (actionTask is KiboPathMoveBt kiboPathMoveBt && kiboPathMoveBt.m_selfEntityUUID == data.uuid && kiboPathMoveBt.status == BtTaskStatus.Running)
			{
				kiboPathMoveBt.EndAction(success: true);
				break;
			}
		}
		KiboPathMoveBt kiboPathMoveBt2 = ClassManager.Get<KiboPathMoveBt>();
		kiboPathMoveBt2.Init(data);
		kiboPathMoveBt2.Execute();
		m_actionTasks.Add(kiboPathMoveBt2);
	}

	public void OnStopKiboPathMove(SCKiboMove data)
	{
		foreach (BtActionTaskBase actionTask in m_actionTasks)
		{
			if (actionTask is KiboPathMoveBt kiboPathMoveBt && kiboPathMoveBt.m_selfEntityUUID == data.uuid)
			{
				_ = kiboPathMoveBt.status;
				_ = 1;
				Vector3 vector = data.target.ToClientPos();
				Vector3 position = m_entity.transform.position;
				Vector3.SqrMagnitude(vector - position);
				_ = 2f;
				kiboPathMoveBt.EndAction(success: true);
				data.Release();
				return;
			}
		}
		data.Release();
	}

	public void OnPlaySummonActionStartMsg(ulong uuid)
	{
		foreach (BtActionTaskBase actionTask in m_actionTasks)
		{
			if (actionTask is NpcPlaySummonKiboActionBt npcPlaySummonKiboActionBt && npcPlaySummonKiboActionBt.m_selfEntityUUID == uuid && npcPlaySummonKiboActionBt.status == BtTaskStatus.Running)
			{
				npcPlaySummonKiboActionBt.EndAction(success: true);
				break;
			}
		}
		NpcPlaySummonKiboActionBt npcPlaySummonKiboActionBt2 = ClassManager.Get<NpcPlaySummonKiboActionBt>();
		npcPlaySummonKiboActionBt2.Init(uuid);
		npcPlaySummonKiboActionBt2.Execute();
		m_actionTasks.Add(npcPlaySummonKiboActionBt2);
	}

	public void OnCastSkill()
	{
		CastSkillBt castSkillBt = new CastSkillBt();
		castSkillBt.Execute();
		m_actionTasks.Add(castSkillBt);
	}

	public void OnProtoServerBTTreeDebugSync(ServerBTTreeState state)
	{
	}
}
