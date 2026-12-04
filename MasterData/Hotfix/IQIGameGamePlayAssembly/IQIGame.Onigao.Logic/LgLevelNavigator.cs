using System.Collections.Generic;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;

namespace IQIGame.Onigao.Logic;

public class LgLevelNavigator : LogicBaseEntityComponent
{
	private static Vector3Logic InfinitePos = Vector3Logic.one * -2.1474836E+09f;

	private List<float> _smoothPath = new List<float>();

	private int _smoothPathCount;

	private int _curTargetPathIndex;

	private Vector3Logic _curTargetPos;

	private Vector3Logic _finalSpecificDesPos = InfinitePos;

	private Vector3Logic _finalDesPos = InfinitePos;

	private Vector3Logic _cacheFinalPosOnPause = InfinitePos;

	private LevelEntity _entity;

	private bool _normalNavigating;

	private bool _agentNavigating;

	private bool _setRotationOnStop;

	private int _stopRotationY;

	private int _navSpeed = 150;

	private LevelEntity _physicalCarrier;

	private float _agentModeSyncTimer;

	public override uint MaxStore => 50u;

	public bool isActive { get; private set; }

	public bool pathFinding { protected get; set; }

	public Vector3Logic destination => GetDestination();

	public bool isPhysical => _physicalCarrier != null;

	public bool isNavigating
	{
		get
		{
			if (!_normalNavigating)
			{
				return _agentNavigating;
			}
			return true;
		}
	}

	public override void Awake(BaseEntity entity)
	{
		_entity = entity as LevelEntity;
		isActive = true;
	}

	public void SwitchPhysicNavMode(LevelEntity physicalCarrier)
	{
		_physicalCarrier = physicalCarrier;
	}

	public bool IsInPhysicalArea(Vector3Logic targetPosition, out float rolePosY)
	{
		if (_physicalCarrier == null)
		{
			LogicLog.LogWarning("英雄物理移动失败，不是物理寻路模式。");
			rolePosY = 0f;
			return false;
		}
		bool flag = LgLevelEntityUtil.XYCenterRectContains(targetPosition, _physicalCarrier.position, _physicalCarrier.triggerRect.ExtendsSize(1.1f), out var errorCode);
		if (!flag)
		{
			if (errorCode == 1)
			{
				LogicLog.LogWarning("英雄物理移动失败，和物理区域的高度差距太大。");
			}
			else
			{
				LogicLog.LogWarning("英雄物理移动失败，不在物理矩形区域内。");
			}
		}
		rolePosY = _physicalCarrier.position.y;
		return flag;
	}

	public bool NavigateTo(Vector3Logic position, int speed, int stopRotationY)
	{
		bool flag = NavigateTo(position, speed);
		if (flag)
		{
			_setRotationOnStop = true;
			_stopRotationY = stopRotationY;
		}
		return flag;
	}

	public bool NavigateTo(Vector3Logic position, int speed)
	{
		SetSpeed(speed);
		isActive = true;
		if (_entity.isNavAgent)
		{
			return AgentHeadTo(position);
		}
		if (!_entity.entityConfig.obstacle.isStatic)
		{
			return StartNormalNavigating(position);
		}
		LogicLog.LogError($"Level = {_entity.region.level.cfgLevel.Id}, 实体 mcid {_entity.entityConfig?.id} 不支持寻路。是否是静态阻挡 {_entity.entityConfig.obstacle.isStatic} ObstacleId {_entity.ObstacleId}");
		return false;
	}

	public void SetSpeed(int speed)
	{
		if (speed != _navSpeed)
		{
			_navSpeed = speed;
			if (_entity.isNavAgent)
			{
				_entity.region.ChangeEntityAgentSpeed(_entity, speed, 800);
			}
		}
	}

	private bool StartNormalNavigating(Vector3Logic targetPos)
	{
		if (_finalSpecificDesPos == targetPos)
		{
			return false;
		}
		Vector3Logic position = _entity.position;
		if (!_entity.region.terrain.FindNearestPoint(targetPos, out var realEndPos))
		{
			LogicLog.LogError($"CfgRegionInstance= {_entity.region.CfgRegionInstance.Id}, entityConfig = {_entity.entityConfig.id}, 设置导航目标点错误：{targetPos}，网格中找不到该点。");
			return false;
		}
		_smoothPath.Clear();
		_smoothPathCount = _entity.region.terrain.FindPath(position, realEndPos, _smoothPath);
		if (_smoothPathCount <= 0)
		{
			_finalSpecificDesPos = InfinitePos;
			_normalNavigating = false;
			return false;
		}
		_finalSpecificDesPos = targetPos;
		_finalDesPos = realEndPos;
		_normalNavigating = true;
		_curTargetPathIndex = 0;
		PathNextPosition();
		return true;
	}

	private float GetSpeedRatio()
	{
		return (float)_navSpeed / (float)_entity.defaultMoveSpeed;
	}

	public void StopNavigation(bool resetSpeed, Vector3Logic stopPos)
	{
		if (!_entity.MoveInNavMeshAndSync(stopPos, null, GetSpeedRatio()))
		{
			LogicLog.LogError($"停止导航失败，移动到指定点{stopPos}发生错误。");
			return;
		}
		if (_normalNavigating)
		{
			_normalNavigating = false;
		}
		else if (_agentNavigating)
		{
			AgentStopAt(stopPos, instantlyStopAtOtherPos: false);
			_agentNavigating = false;
		}
		_finalSpecificDesPos = InfinitePos;
		_setRotationOnStop = false;
		_stopRotationY = 0;
		if (resetSpeed)
		{
			SetSpeed(_entity.moveSpeed);
		}
	}

	private void PathNextPosition()
	{
		_curTargetPathIndex++;
		if (_curTargetPathIndex >= _smoothPathCount)
		{
			_curTargetPathIndex = 0;
		}
		GetPosByPathIndex(_curTargetPathIndex, out var x, out var y, out var z);
		_curTargetPos.Set(x, y, z);
		Vector3Logic? pathPoint = null;
		if (_curTargetPathIndex <= _smoothPathCount - 2)
		{
			GetPosByPathIndex(_curTargetPathIndex + 1, out x, out y, out z);
			pathPoint = new Vector3Logic(x, y, z);
		}
		_entity.region.NotifySyncMove(null, LevelMoveReason.Move, LevelEntityType.Normal, _entity, _entity.position, _curTargetPos, pathPoint, GetSpeedRatio(), EntityMoveDirType.KeepVertical);
	}

	private void GetPosByPathIndex(int pathIndex, out float x, out float y, out float z)
	{
		x = (0f - _smoothPath.get_Item(pathIndex * 3)) * 100f;
		y = _smoothPath.get_Item(pathIndex * 3 + 1) * 100f;
		z = _smoothPath.get_Item(pathIndex * 3 + 2) * 100f;
	}

	private Vector3Logic GetDestination()
	{
		if (!isNavigating)
		{
			return _entity.position;
		}
		if (_agentNavigating)
		{
			return _finalDesPos;
		}
		if (_normalNavigating)
		{
			if (_smoothPathCount <= 0)
			{
				LogicLog.LogError("获取寻路目标点失败，处于常规模式，但路径点数量<=0。");
				return Vector3Logic.zero;
			}
			int num = _smoothPathCount - 1;
			return new Vector3Logic((0f - _smoothPath.get_Item(num * 3)) * 100f, _smoothPath.get_Item(num * 3 + 1) * 100f, _smoothPath.get_Item(num * 3 + 2) * 100f);
		}
		LogicLog.LogError("获取寻路目标点失败，状态非法，既不处于避障模式，也不处于常规模式。");
		return Vector3Logic.zero;
	}

	private bool AgentHeadTo(Vector3Logic targetPos)
	{
		if (_finalSpecificDesPos == targetPos)
		{
			return false;
		}
		_finalSpecificDesPos = targetPos;
		if (!_entity.region.terrain.FindNearestPoint(targetPos, out _finalDesPos))
		{
			_finalSpecificDesPos = InfinitePos;
			LogicLog.LogError($"设置导航目标点错误：{targetPos}，网格中找不到该点。");
			return false;
		}
		if (_entity == null)
		{
			LogicLog.LogError($"移动阻挡实体失败，不支持的实体类型：{_entity.GetType()}");
			return false;
		}
		bool result = (_agentNavigating = _entity.region.terrain.AgentHeadTo(_entity.ObstacleId, _finalDesPos));
		_agentModeSyncTimer = 0f;
		return result;
	}

	private void AgentStopAt(Vector3Logic targetPos, bool instantlyStopAtOtherPos)
	{
		if (_agentNavigating)
		{
			bool flag = false;
			flag = ((!instantlyStopAtOtherPos) ? _entity.region.terrain.AgentHeadTo(_entity.ObstacleId, targetPos) : _entity.region.terrain.TeleportAgentTo(_entity.ObstacleId, targetPos));
			_finalDesPos = InfinitePos;
			if (!flag)
			{
				LogicLog.LogError("停止动态阻挡实体寻路失败。");
			}
		}
	}

	public void SetActive(bool isActive)
	{
		if (this.isActive == isActive)
		{
			return;
		}
		this.isActive = isActive;
		if (_agentNavigating)
		{
			if (!isActive)
			{
				_cacheFinalPosOnPause = _finalDesPos;
				AgentStopAt(_entity.position, instantlyStopAtOtherPos: false);
			}
			else
			{
				AgentHeadTo(_cacheFinalPosOnPause);
				_cacheFinalPosOnPause = InfinitePos;
			}
		}
		Vector3Logic pathPoint = (isActive ? _curTargetPos : _entity.position);
		Vector3Logic? pathPoint2 = null;
		if (isActive && _curTargetPathIndex <= _smoothPathCount - 2)
		{
			GetPosByPathIndex(_curTargetPathIndex + 1, out var x, out var y, out var z);
			pathPoint2 = new Vector3Logic(x, y, z);
		}
		_entity.region.NotifySyncMove(null, LevelMoveReason.Move, LevelEntityType.Normal, _entity, _entity.position, pathPoint, pathPoint2, GetSpeedRatio(), EntityMoveDirType.KeepVertical);
	}

	public override void LogicOnUpdate()
	{
		if (!isActive)
		{
			return;
		}
		if (_normalNavigating)
		{
			Vector3Logic vector3Logic = (_curTargetPos - _entity.position).normalized * _navSpeed * LgLevelConst.deltaTime;
			if (vector3Logic.sqrMagnitude == 0f || (_curTargetPos - _entity.position).sqrMagnitude <= vector3Logic.sqrMagnitude)
			{
				bool flag = _curTargetPathIndex == _smoothPathCount - 1;
				Vector3Logic position = (flag ? _finalDesPos : _curTargetPos);
				_entity.UpdateMove(position);
				if (flag)
				{
					_normalNavigating = false;
					_finalDesPos = InfinitePos;
					_smoothPath.Clear();
					SetSpeed(_entity.moveSpeed);
					if (_setRotationOnStop)
					{
						_entity.SetRotationY(_stopRotationY, syncToClient: true);
						_setRotationOnStop = false;
						_stopRotationY = 0;
					}
				}
				else
				{
					PathNextPosition();
				}
			}
			else
			{
				_entity.UpdateMove(_entity.position + vector3Logic);
			}
		}
		else
		{
			if (!_agentNavigating || _entity == null)
			{
				return;
			}
			Vector3Logic agentPos = _entity.region.terrain.GetAgentPos(_entity.ObstacleId);
			if ((_finalDesPos - agentPos).sqrMagnitude <= 400f)
			{
				_entity.region.terrain.AgentHeadTo(_entity.ObstacleId, _finalDesPos);
				_entity.UpdateMoveAndSync(_finalDesPos, _finalDesPos, null, GetSpeedRatio());
				_agentNavigating = false;
				_finalDesPos = InfinitePos;
				SetSpeed(_entity.moveSpeed);
				if (_setRotationOnStop)
				{
					_entity.SetRotationY(_stopRotationY, syncToClient: true);
					_setRotationOnStop = false;
					_stopRotationY = 0;
				}
			}
			else
			{
				_agentModeSyncTimer += LgLevelConst.deltaTime;
				if (_agentModeSyncTimer >= 0.2f)
				{
					_agentModeSyncTimer = 0f;
					_entity.UpdateMoveAndSync(agentPos, agentPos, null, GetSpeedRatio());
				}
			}
		}
	}

	public override void StopComponentBehav()
	{
	}

	public override void OnRelease()
	{
		_entity = null;
		_smoothPath.Clear();
		_curTargetPathIndex = 0;
		_smoothPathCount = 0;
		_curTargetPos = default;
		_finalDesPos = InfinitePos;
		_cacheFinalPosOnPause = InfinitePos;
		_normalNavigating = false;
		_agentNavigating = false;
		_setRotationOnStop = false;
		_stopRotationY = 0;
		_navSpeed = 150;
		_physicalCarrier = null;
		isActive = false;
		pathFinding = false;
		_agentModeSyncTimer = 0f;
		_finalSpecificDesPos = InfinitePos;
	}
}
