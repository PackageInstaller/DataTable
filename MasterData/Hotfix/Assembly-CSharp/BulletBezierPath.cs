using Framework.Helper;
using PathCreation;
using UnityEngine;

public class BulletBezierPath : MonoBehaviour
{
	private static readonly float _MAX_OFFSET_TO_UPDATE_PATH = 0.1f;

	public BezierPathData BezierData;

	private DCombatBulletSkill _bulletSkill;

	private Vector3 _lastTargetPos = Vector3.zero;

	private VertexPath _vPath;

	private Vector3 _lastDir = Vector3.zero;

	private float _distanceTravelled;

	private Transform _startPosTransform;

	private bool _unlockDistanceReach;

	private void OnEnable()
	{
		reset();
		if (_bulletSkill == null)
		{
			_bulletSkill = GetComponent<DCombatBulletSkill>();
		}
	}

	private void OnDestroy()
	{
		if (_startPosTransform != null)
		{
			Object.Destroy(_startPosTransform.gameObject);
		}
	}

	public void UpdateMe(float in_deltaTime)
	{
		if (_startPosTransform == null || _bulletSkill == null || BezierData == null || in_deltaTime <= 0f)
		{
			return;
		}
		if (!_unlockDistanceReach && BezierData.UnlockDistance > 0f && _bulletSkill.TowardTarget != null && _bulletSkill.TowardTarget.Valid && _bulletSkill.TowardTarget.Alive && _bulletSkill.TowardTarget.BindChar != null && Vector3.Distance(_bulletSkill.TowardTarget.BindChar.Position, transform.position) < BezierData.UnlockDistance)
		{
			if (_lastDir == Vector3.zero)
			{
				_lastDir = (_bulletSkill.TowardTarget.BindChar.Position - transform.position).normalized;
			}
			_unlockDistanceReach = true;
		}
		Vector3 position = transform.position;
		float num = _bulletSkill.GetSpeed() * in_deltaTime;
		Vector3 position2 = transform.position;
		Quaternion rotation = transform.rotation;
		if (_unlockDistanceReach)
		{
			position2 = transform.position + _lastDir * num;
		}
		else if (_vPath != null)
		{
			_distanceTravelled += num;
			position2 = _vPath.GetPointAtDistance(_distanceTravelled, EndOfPathInstruction.Stop);
			rotation = _vPath.GetRotationAtDistance(_distanceTravelled, EndOfPathInstruction.Stop);
			_lastDir = (transform.position - position).normalized;
		}
		else
		{
			position2 = transform.position + _lastDir * num;
		}
		if (_bulletSkill.BulletData.hitStrikeTrigger == 2 && Physics.Raycast(transform.position, (position2 - transform.position).normalized, out var hitInfo, Vector3.Distance(position2, transform.position), DCombatBulletSkill.SCENE_BLOCK_MASK_SCENE_AND_TERRAIN))
		{
			position2 = hitInfo.point;
		}
		transform.position = position2;
		transform.rotation = rotation;
		if (_bulletSkill.Instigator == null || _bulletSkill.Instigator.combater == null || _bulletSkill.Instigator.combater.BindChar == null)
		{
			_vPath = null;
			return;
		}
		bool flag = _vPath == null;
		if (_bulletSkill.TowardTarget != null && _bulletSkill.TowardTarget.Valid && _bulletSkill.TowardTarget.Alive && _bulletSkill.TowardTarget.BindChar != null && Vector3.Distance(_bulletSkill.TowardTarget.BindChar.Position, _lastTargetPos) > _MAX_OFFSET_TO_UPDATE_PATH)
		{
			flag = true;
		}
		if (flag)
		{
			BezierPath bezierPath = new BezierPath(BezierData.ListPoint);
			if (bezierPath.NumAnchorPoints > 0)
			{
				if (_bulletSkill.TowardTarget != null && _bulletSkill.TowardTarget.Valid && _bulletSkill.TowardTarget.Alive && _bulletSkill.TowardTarget.BindChar != null)
				{
					int num2 = (bezierPath.NumAnchorPoints - 1) * 3;
					if (num2 < bezierPath.NumPoints)
					{
						bezierPath.SetPoint(num2, _startPosTransform.transform.InverseTransformPoint(_bulletSkill.TowardTarget.BindChar.Position) + _bulletSkill.FollowPosOffset);
						bezierPath.AutoSetAllControlPoints();
					}
				}
				_vPath = new VertexPath(bezierPath, _startPosTransform);
				_distanceTravelled = _vPath.GetClosestDistanceAlongPath(transform.position);
			}
		}
		if (_bulletSkill.TowardTarget != null && _bulletSkill.TowardTarget.Valid && _bulletSkill.TowardTarget.Alive && _bulletSkill.TowardTarget.BindChar != null)
		{
			_lastTargetPos = _bulletSkill.TowardTarget.BindChar.Position;
		}
	}

	public void SetRootPosition()
	{
		if (_bulletSkill != null && _bulletSkill.Instigator != null && _bulletSkill.Instigator.combater != null && _bulletSkill.Instigator.combater.BindChar != null)
		{
			transform.rotation = _bulletSkill.Instigator.combater.BindChar.Rotation;
		}
		if (_startPosTransform == null && MonoSingleton<EffectMgr>.Valid())
		{
			GameObject gameObject = new GameObject();
			gameObject.name = "bo_" + base.gameObject.name;
			_startPosTransform = gameObject.transform;
			_startPosTransform.parent = MonoSingleton<EffectMgr>.Get().transform;
			_startPosTransform.localScale = Vector3.one;
			_startPosTransform.rotation = transform.rotation;
			_startPosTransform.position = transform.position;
		}
		if (_startPosTransform != null)
		{
			_startPosTransform.rotation = transform.rotation;
			_startPosTransform.position = transform.position;
		}
	}

	private void reset()
	{
		_lastTargetPos = Vector3.zero;
		_vPath = null;
		_lastDir = Vector3.zero;
		_distanceTravelled = 0f;
		_unlockDistanceReach = false;
	}
}
