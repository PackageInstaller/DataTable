using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class StuckedChangeMoveDirBehavior : SteeringBehavior
{
	private float changeDirAngle = 90f;

	private float checkStuckInternal = 1f;

	private float curCheckTime;

	private Vector3 recordPos;

	private float maxMoveDis;

	private float stuckedDisThreshold = 3f;

	private int stuckedBy3CFrameCnt;

	private int stuckedFrameCntThreshold = 10;

	private float stuckMoveTime;

	private float moveTime = 1f;

	private bool isStucked;

	private Vector3 changeToDir;

	public override void Init(EntityHandle entity, DoMoveSystem _system)
	{
		base.Init(entity, _system);
		Priority = 102;
	}

	public override void OnReset()
	{
		base.OnReset();
		maxMoveDis = 0f;
		curCheckTime = 0f;
		stuckedBy3CFrameCnt = 0;
		isStucked = false;
		stuckMoveTime = 0f;
		changeToDir = Vector3.zero;
	}

	public override void Decorate(DoMoveState state)
	{
		if (!IsStuck())
		{
			return;
		}
		if (stuckMoveTime == 0f)
		{
			Vector3 currentDirection = state.CurrentDirection;
			int num = Random.Range(0, 2);
			if (num == 0)
			{
				num = -1;
			}
			Quaternion quaternion = Quaternion.Euler(0f, (float)num * changeDirAngle, 0f);
			changeToDir = quaternion * currentDirection;
			changeToDir.y = 0f;
		}
		stuckMoveTime += m_entity.GetEntity<AliveEntity>().deltaTimeFrame;
		if (stuckMoveTime > moveTime)
		{
			stuckMoveTime = 0f;
			changeToDir = Vector3.zero;
			isStucked = false;
		}
		else if (changeToDir != Vector3.zero)
		{
			state.TargetDirection = changeToDir;
			state.TargetVelocity = changeToDir * state.TargetVelocity.magnitude;
		}
	}

	private bool IsStuck()
	{
		if (isStucked)
		{
			return true;
		}
		if (curCheckTime == 0f)
		{
			recordPos = m_entity.GetEntity<AliveEntity>().transform.position;
			maxMoveDis = 0f;
			curCheckTime += m_entity.GetEntity<AliveEntity>().deltaTimeFrame;
			stuckedBy3CFrameCnt = 0;
		}
		else
		{
			if (m_entity.GetEntity<AliveEntity>().characterMovement.collisionFlags != CollisionFlags.None || m_entity.GetEntity<AliveEntity>().data.characterControlProperty.restrictMoveType != CharacterControlProperty.RestrictMoveType.None)
			{
				stuckedBy3CFrameCnt++;
			}
			float num = Vector3.Distance(recordPos, m_entity.GetEntity<AliveEntity>().transform.position);
			if (num > maxMoveDis)
			{
				maxMoveDis = num;
			}
			curCheckTime += m_entity.GetEntity<AliveEntity>().deltaTimeFrame;
			if (curCheckTime >= checkStuckInternal)
			{
				curCheckTime = 0f;
				if (maxMoveDis < stuckedDisThreshold && stuckedBy3CFrameCnt > stuckedFrameCntThreshold)
				{
					isStucked = true;
					return true;
				}
			}
		}
		return false;
	}
}
