using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class LgEntityPatrolComponent : LogicBaseEntityComponent
{
	private LevelEntity _entity;

	private EntityParamPatrolPath _patrolParam;

	private int _curPatrolIndex = -1;

	private int _waitForNextPathFrame = -1;

	private int _waitTotalFrame;

	private bool _isActive;

	private IReadOnlyList<Vector3Int> _patrolPath;

	private IReadOnlyList<int> _patrolWaitTime;

	public override uint MaxStore => 50u;

	public override void Awake(BaseEntity entity)
	{
		_entity = entity as LevelEntity;
		if (_entity.entityConfig.paramMap.TryGetValue(EntityDynamicParamType.PatrolPath, out var value))
		{
			_patrolParam = value as EntityParamPatrolPath;
		}
		ConfirmPatrolPath();
		_curPatrolIndex = -1;
		if (_patrolParam != null && _patrolPath != null && _patrolPath.Count > 1)
		{
			float num = 2.1474836E+09f;
			for (int i = 0; i < _patrolPath.Count; i++)
			{
				float sqrMagnitude = ((Vector3Logic)_patrolPath.get_Item(i) - _entity.position).sqrMagnitude;
				if (sqrMagnitude > 400f && sqrMagnitude < num)
				{
					num = sqrMagnitude;
					_curPatrolIndex = i;
				}
			}
		}
		else
		{
			LogicLog.LogError($"开启了巡逻但却没有配置巡逻路径，entity：{_entity.entityConfig.id}");
		}
	}

	private void ConfirmPatrolPath()
	{
		if (_patrolParam == null || _patrolParam.patrolPath.Count <= 1)
		{
			return;
		}
		if (!_patrolParam.randomPatrol || _patrolParam.patrolPath.Count <= 2)
		{
			_patrolPath = _patrolParam.patrolPath;
			_patrolWaitTime = _patrolParam.patrolWaitTime ?? new List<int>();
			return;
		}
		if (_patrolPath == null)
		{
			_patrolPath = new List<Vector3Int>();
		}
		if (_patrolWaitTime == null)
		{
			_patrolWaitTime = new List<int>();
		}
		List<Vector3Int> list = _patrolPath as List<Vector3Int>;
		List<int> list2 = _patrolWaitTime as List<int>;
		list.Clear();
		list2.Clear();
		FixedRandom random = _entity.region.level.random;
		int num = random.randomInt(_patrolParam.patrolPath.Count - 1);
		int num2 = random.randomInt(_patrolParam.patrolPath.Count - (num + 1)) + (num + 1);
		for (int i = num; i <= num2; i++)
		{
			list.Add(_patrolParam.patrolPath.get_Item(i));
			list2.Add(_patrolParam.patrolWaitTime.get_Item(i));
		}
	}

	public void StartPatrol()
	{
		_isActive = true;
		if (_curPatrolIndex != -1)
		{
			HeadToPatrolPoint();
		}
	}

	private void HeadToPatrolPoint()
	{
		_entity.StartNavigation(_patrolPath.get_Item(_curPatrolIndex));
	}

	public override void LogicOnUpdate()
	{
		if (!_isActive || _entity.isFreeze || _curPatrolIndex == -1)
		{
			return;
		}
		if (!_entity.navigator.isNavigating && _waitForNextPathFrame == -1)
		{
			int num = ((_curPatrolIndex < _patrolWaitTime.Count) ? _patrolWaitTime.get_Item(_curPatrolIndex) : 0);
			_curPatrolIndex++;
			if (_curPatrolIndex >= _patrolPath.Count)
			{
				_curPatrolIndex = 0;
				ConfirmPatrolPath();
			}
			if (num == -1)
			{
				num = _entity.region.level.random.randomInt(3000);
			}
			_waitTotalFrame = (int)((float)num / 1000f * 30f);
			_waitForNextPathFrame = 0;
		}
		else if (_waitForNextPathFrame != -1)
		{
			_waitForNextPathFrame++;
			if (_waitForNextPathFrame >= _waitTotalFrame)
			{
				_waitForNextPathFrame = -1;
				HeadToPatrolPoint();
			}
		}
	}

	public void SetActive(bool value)
	{
		_isActive = value;
		_entity?.navigator.SetActive(value);
	}

	public override void StopComponentBehav()
	{
		if (_entity.navigator.isNavigating)
		{
			_entity.StopNavigation();
		}
	}

	public override void OnRelease()
	{
		_entity = null;
		_patrolParam = null;
		_curPatrolIndex = -1;
		_waitForNextPathFrame = -1;
		_waitTotalFrame = 0;
		_isActive = false;
		_patrolPath = null;
		_patrolWaitTime = null;
	}
}
