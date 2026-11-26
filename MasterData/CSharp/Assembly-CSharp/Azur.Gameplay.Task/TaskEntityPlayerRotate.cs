using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskEntityPlayerRotate : TaskEntityBase
{
	public override void Execute()
	{
		base.Execute();
		DoRotate();
		StepOver();
		Complate();
	}

	private void DoRotate()
	{
		TaskPlayerRotateData contentData = GetContentData<TaskPlayerRotateData>();
		if (contentData == null)
		{
			return;
		}
		AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
		if (aliveEntity == null || !aliveEntity.IsValid())
		{
			MJLog.LogError("[TaskExec][Action][PlayerRotate] 找不到当前主控角色", ELogModule.Task);
			return;
		}
		switch ((ETaskPlayerRotateMode)contentData.rotateMode)
		{
		case ETaskPlayerRotateMode.Angle:
			aliveEntity.SetRotation(Quaternion.Euler(0f, contentData.targetAngle, 0f));
			break;
		case ETaskPlayerRotateMode.Position:
			if (contentData.targetPosition != null)
			{
				RotateToward(aliveEntity, contentData.targetPosition.ToVector3());
			}
			break;
		case ETaskPlayerRotateMode.Npc:
		{
			if (TaskCameraGazeLookAtResolver.TryResolveAliveEntity(contentData.targetNpc, m_taskId, m_taskCore, requireValidHandle: true, out var alive) && alive != null)
			{
				RotateToward(aliveEntity, alive.transform.position);
			}
			else
			{
				MJLog.LogError("[TaskExec][Action][PlayerRotate] 朝向NPC解析失败", ELogModule.Task);
			}
			break;
		}
		}
	}

	private void RotateToward(AliveEntity controllingEntity, Vector3 targetPos)
	{
		Vector3 position = controllingEntity.transform.position;
		Vector3 vector = targetPos - position;
		vector.y = 0f;
		if (!(vector.sqrMagnitude <= 0.0001f))
		{
			controllingEntity.SetRotation(Quaternion.LookRotation(vector.normalized, Vector3.up));
		}
	}
}
