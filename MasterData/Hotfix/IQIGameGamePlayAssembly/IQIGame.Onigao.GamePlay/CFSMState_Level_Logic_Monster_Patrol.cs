using System;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class CFSMState_Level_Logic_Monster_Patrol : CFSMState<LevelEntity, CFSMLevel_Logic_MonsterData>
{
	private LgEntityPatrolComponent _patrolCom;

	private float? _activeDelay;

	public override void OnInit()
	{
	}

	public override void OnEnter(int prevStateId)
	{
		BaseCFSMState state = fsm.GetState(prevStateId);
		_activeDelay = ((state is CFSMState_Level_Logic_Monster_Alert) ? 1f : 0f);
	}

	private void RestorePatrolState()
	{
		EntityParamPatrolPath entityParamPatrolPath = null;
		if (entity.entityConfig.paramMap.TryGetValue(EntityDynamicParamType.PatrolPath, out var value))
		{
			entityParamPatrolPath = value as EntityParamPatrolPath;
		}
		if (entityParamPatrolPath != null && entityParamPatrolPath.patrolPath != null && entityParamPatrolPath.patrolPath.Count > 0)
		{
			_patrolCom = entity.GetComponent<LgEntityPatrolComponent>();
			if (_patrolCom == null)
			{
				_patrolCom = entity.AddComponent<LgEntityPatrolComponent>();
				_patrolCom.StartPatrol();
			}
			else
			{
				_patrolCom.SetActive(value: true);
			}
		}
		else if (data.dirBeforeChase.HasValue)
		{
			int rotationY = (int)Math.Round(Vector3Logic.DirectionToEulerXy(data.dirBeforeChase.Value).y);
			entity.SetRotationY(rotationY, syncToClient: true);
		}
		data.dirBeforeChase = null;
	}

	public override void OnUpdate(float deltaTime)
	{
		if (_activeDelay.HasValue)
		{
			_activeDelay -= deltaTime;
			if (_activeDelay <= 0f)
			{
				_activeDelay = null;
				RestorePatrolState();
			}
		}
	}

	public override void OnExit()
	{
		_patrolCom?.SetActive(value: false);
		_patrolCom = null;
		_activeDelay = null;
	}

	public override void OnReset()
	{
		base.OnReset();
		_patrolCom = null;
		_activeDelay = null;
	}
}
