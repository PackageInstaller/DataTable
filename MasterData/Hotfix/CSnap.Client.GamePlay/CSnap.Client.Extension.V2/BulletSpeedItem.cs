using System;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client.Extension.V2;

[Serializable]
public class BulletSpeedItem : LineLifeItem
{
	[Flags]
	public enum SpeedUpdateType
	{
		StartPoint = 1,
		EndPoint = 2
	}

	public SpeedUpdateType speedUpdateType = SpeedUpdateType.StartPoint;

	public AnimationCurve startPointSpeed;

	public float startPointSpeedMultiplier = 350f;

	public AnimationCurve endPointSpeed;

	public float endPointSpeedMultiplier = 350f;

	public bool destroyWhenHit = true;

	private Vector3 _endPointPos;

	private Vector3 _startPointPos;

	private float _curStartPointMoveDistance;

	private float _curEndPointMoveDistance;

	private float _targetMoveDistance;

	private float3 _directionScaled;

	private VFXBase _owner;

	public bool ShowStartPointGroup => speedUpdateType.HasFlag(SpeedUpdateType.StartPoint);

	public bool ShowEndPointGroup => speedUpdateType.HasFlag(SpeedUpdateType.EndPoint);

	public override void OnInit(VFXBase owner, VFXBaseSpawnParam spawnParam)
	{
		_owner = owner;
		base.OnInit(owner, spawnParam);
		if (spawnParam is VFXBallisticSpawnParam vFXBallisticSpawnParam)
		{
			renderer.positionCount = 2;
			Vector3 vector = vFXBallisticSpawnParam.Position.ToVector3();
			Vector3 vector2 = (vFXBallisticSpawnParam.Position + vFXBallisticSpawnParam.DirectionUnscaled).ToVector3();
			renderer.SetPosition(0, vector);
			renderer.SetPosition(1, vector2);
			_endPointPos = vector2;
			_startPointPos = vector;
			_targetMoveDistance = math.length(vFXBallisticSpawnParam.DirectionUnscaled);
			_curStartPointMoveDistance = 0f;
			_curEndPointMoveDistance = 0f;
			_directionScaled = math.normalizesafe(vFXBallisticSpawnParam.DirectionUnscaled);
		}
	}

	public override void OnDispose()
	{
		base.OnDispose();
	}

	private (bool, bool) UpdateLineRendererPoints(float curveX, float deltaTime)
	{
		bool item = true;
		bool item2 = true;
		if ((speedUpdateType & SpeedUpdateType.StartPoint) != 0)
		{
			float num = startPointSpeed.Evaluate(curveX) * startPointSpeedMultiplier;
			if (num >= 0f && (_targetMoveDistance <= 0f || _curStartPointMoveDistance < _targetMoveDistance))
			{
				item = false;
				float num2 = Mathf.Min(num * deltaTime, _targetMoveDistance - _curStartPointMoveDistance);
				float3 float5 = _directionScaled * num2;
				_curStartPointMoveDistance += num2;
				_startPointPos.x += float5.x;
				_startPointPos.y += float5.y;
				_startPointPos.z += float5.z;
				renderer.SetPosition(0, _startPointPos);
			}
		}
		return (item, item2);
	}

	public override void OnUpdate(float deltaTime)
	{
		if (_initialized && renderer.gameObject.activeInHierarchy)
		{
			if (deltaTime > _remainLifeSpan)
			{
				deltaTime = _remainLifeSpan;
				_remainLifeSpan = 0f;
			}
			else
			{
				_remainLifeSpan -= deltaTime;
			}
			float lifePercentage = LifePercentage;
			bool flag = true;
			bool flag2 = true;
			(flag, flag2) = UpdateLineRendererPoints(lifePercentage, deltaTime);
			if (_remainLifeSpan <= 0f || (destroyWhenHit & flag & flag2))
			{
				OnDispose();
			}
		}
	}
}
