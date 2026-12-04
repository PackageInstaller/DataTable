using System;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class LgEntityLinearMove : LogicBaseEntityComponent
{
	private LevelEntity _entity;

	private float _initSpeedPFrame;

	private Vector3Logic _stopPoint;

	private EntityMoveDirType _dirType;

	private Vector3Logic _startPoint;

	private Vector3Logic _moveDir;

	private float _accelerationPFrame;

	private int _startFrame = -1;

	private int _stopFrame = -1;

	public override uint MaxStore => 50u;

	public Vector3Logic stopPoint => _stopPoint;

	public override void Awake(BaseEntity entity)
	{
		_entity = entity as LevelEntity;
	}

	public void MoveTo(Vector3Logic stopPoint, int initSpeed, EntityMoveDirType dirType)
	{
		if (_entity.region.terrain.FindNearestPoint(stopPoint, out var realEndPos))
		{
			_stopPoint = realEndPos;
			_dirType = dirType;
			_initSpeedPFrame = (float)initSpeed / 30f;
			_startPoint = _entity.position;
			Vector3Logic vector3Logic = _stopPoint - _startPoint;
			_moveDir = vector3Logic.normalized;
			float magnitude = vector3Logic.magnitude;
			_accelerationPFrame = (0f - _initSpeedPFrame) * _initSpeedPFrame / (magnitude * 2f);
			int num = (int)Math.Ceiling(_initSpeedPFrame / (0f - _accelerationPFrame));
			_startFrame = _entity.region.level.levelFrame;
			_stopFrame = _entity.region.level.levelFrame + num;
			_entity.OccupiedBy(EntityOccupationStatus.BeingPush, 1);
		}
		else
		{
			_entity.RemoveComponent<LgEntityLinearMove>();
		}
	}

	public override void LogicOnUpdate()
	{
		int levelFrame = _entity.region.level.levelFrame;
		bool flag = false;
		if (levelFrame < _stopFrame)
		{
			int num = levelFrame - _startFrame;
			float num2 = _initSpeedPFrame * (float)num + 0.5f * _accelerationPFrame * (float)num * (float)num;
			if (num2 >= 0f)
			{
				Vector3Logic vector3Logic = _startPoint + _moveDir * num2;
				Vector3Logic vector3Logic2 = _stopPoint - vector3Logic;
				flag = vector3Logic2 == Vector3Logic.zero;
				if (!flag)
				{
					if (Vector3Logic.Dot(vector3Logic2.normalized, _moveDir) >= 0.99939f)
					{
						float num3 = _initSpeedPFrame + _accelerationPFrame * (float)num;
						MoveTo(vector3Logic, num3 * 30f);
					}
					else
					{
						flag = true;
					}
				}
			}
		}
		else if (_stopFrame != -1)
		{
			flag = true;
		}
		if (flag)
		{
			StopMoveAt(_stopPoint);
		}
	}

	private void MoveTo(Vector3Logic targetPoint, float curSpeed)
	{
		if (!_entity.MoveInNavMeshAndSync(targetPoint, stopPoint, curSpeed / (float)_entity.defaultMoveSpeed, _dirType) && targetPoint != _stopPoint)
		{
			StopMoveAt(_stopPoint);
		}
	}

	private void StopMoveAt(Vector3Logic stopPoint)
	{
		MoveTo(stopPoint, _entity.moveSpeed);
		_entity.RemoveComponent<LgEntityLinearMove>();
	}

	public override void StopComponentBehav()
	{
	}

	public override void OnRelease()
	{
		_entity.ReleaseOccupation(EntityOccupationStatus.BeingPush);
		_entity = null;
		_startPoint = default;
		_stopPoint = default;
		_moveDir = default;
		_initSpeedPFrame = 0f;
		_accelerationPFrame = 0f;
		_startFrame = -1;
		_stopFrame = -1;
		_dirType = EntityMoveDirType.None;
	}
}
