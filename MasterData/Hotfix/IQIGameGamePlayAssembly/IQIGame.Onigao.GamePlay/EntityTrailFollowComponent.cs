using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class EntityTrailFollowComponent : TReusableEvtComponent
{
	public readonly float delay = 0.5f;

	public readonly int maxTrailPoints = 20;

	private TViewEntity _target;

	private Vector3 _offsetRelativeToForward;

	private bool _stopOnArrive;

	private EntityAnimationComponent _animCom;

	private List<Vector3> _positionsRecord = new List<Vector3>();

	private List<float> _timesRecord = new List<float>();

	private float _currentTime;

	public float smoothSpeed;

	public override uint MaxStore => 10u;

	public bool isFollowing => _target != null;

	public override void OnPoolReset()
	{
		Clear();
		_animCom = null;
	}

	private void Clear()
	{
		_target = null;
		_offsetRelativeToForward = default;
		_positionsRecord.Clear();
		_timesRecord.Clear();
		_currentTime = 0f;
		_stopOnArrive = false;
		smoothSpeed = 0f;
	}

	public void StartFollow(TViewEntity target, Vector3 offsetRelativeToForward)
	{
		StartFollow(target, offsetRelativeToForward, stopOnArrive: false, breakIfRunning: false);
	}

	public void StartFollow(TViewEntity target, Vector3 offsetRelativeToForward, bool stopOnArrive)
	{
		StartFollow(target, offsetRelativeToForward, stopOnArrive, breakIfRunning: false);
	}

	public void StartFollow(TViewEntity target, Vector3 offsetRelativeToForward, bool stopOnArrive, bool breakIfRunning)
	{
		if (_target == null || breakIfRunning)
		{
			_target = target;
			_offsetRelativeToForward = offsetRelativeToForward;
			_stopOnArrive = stopOnArrive;
			smoothSpeed = _entity.cfgEntity.MonsterChaseSpeed.CentimetreToMetre();
			if (smoothSpeed <= 0f)
			{
				LogGame.LogError($"实体[{_entity.cfgEntity.Id}] MonsterChaseSpeed配置为0。");
				smoothSpeed = 5f;
			}
			_animCom = _entity.GetComponent<EntityAnimationComponent>(ETComponentType.EntityAnimation);
			_animCom?.ResetAnim();
			InitializeQueue();
		}
	}

	public void Stop()
	{
		if (isFollowing)
		{
			Clear();
		}
	}

	public override void OnUpdate(float deltaTime)
	{
		if (_target == null)
		{
			return;
		}
		_animCom.SetMoveSpeed(1f);
		_currentTime += deltaTime;
		RecordTargetPosition();
		Vector3 delayedPosition = GetDelayedPosition();
		if (_stopOnArrive && (_entity.transform.position - delayedPosition).sqrMagnitude < 0.01f)
		{
			_animCom.SetMoveSpeed(0f);
			Stop();
			return;
		}
		_entity.transform.LookAt(delayedPosition);
		if (_positionsRecord.Count > 0)
		{
			_entity.transform.position = Vector3.Lerp(_entity.transform.position, delayedPosition, smoothSpeed * deltaTime);
		}
	}

	private void InitializeQueue()
	{
		_positionsRecord.Clear();
		_timesRecord.Clear();
		for (int i = 0; i < maxTrailPoints; i++)
		{
			_positionsRecord.Add(_target.transform.position);
			_timesRecord.Add(_currentTime);
		}
	}

	private void RecordTargetPosition()
	{
		Vector3 item = _target.transform.position + _target.transform.rotation * _offsetRelativeToForward;
		_positionsRecord.Add(item);
		_timesRecord.Add(_currentTime);
		_positionsRecord.RemoveAt(0);
		_timesRecord.RemoveAt(0);
	}

	private Vector3 GetDelayedPosition()
	{
		if (_positionsRecord.Count == 0)
		{
			return _entity.transform.position;
		}
		float num = _currentTime - delay;
		if (num <= _timesRecord.get_Item(0))
		{
			return _positionsRecord.get_Item(0);
		}
		if (num >= _timesRecord.get_Item(_timesRecord.Count - 1))
		{
			return _positionsRecord.get_Item(_positionsRecord.Count - 1);
		}
		for (int i = 1; i < _timesRecord.Count; i++)
		{
			if (_timesRecord.get_Item(i) >= num)
			{
				float t = (num - _timesRecord.get_Item(i - 1)) / (_timesRecord.get_Item(i) - _timesRecord.get_Item(i - 1));
				return Vector3.Lerp(_positionsRecord.get_Item(i - 1), _positionsRecord.get_Item(i), t);
			}
		}
		return _positionsRecord.get_Item(_positionsRecord.Count - 1);
	}
}
