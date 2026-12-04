using CSnap.Math;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class BulletLineEffect : BulletEffect
{
	[Header("生命周期时长")]
	public float SettingLineLifeSpan = 0.5f;

	[Header("速度曲线-生命周期时间百分比(横轴为0-1)")]
	public AnimationCurve SpeedCurve;

	[Header("速度曲线的采样之后的值再乘的倍数")]
	public float SpeedCurveMulti = 350f;

	private Vector3 _nowPos;

	private float _curMoveDistance;

	private float _targetMoveDistance;

	private float _remainLifeSpan;

	public override void SetPositions(VFXBallisticSpawnParam ballisticSpawnParam)
	{
		base.SetPositions(ballisticSpawnParam);
		if ((bool)MyLineRenderer)
		{
			_nowPos = MyLineRenderer.GetPosition(0);
			_remainLifeSpan = SettingLineLifeSpan;
			_targetMoveDistance = math.length(ballisticSpawnParam.DirectionUnscaled);
			_curMoveDistance = 0f;
		}
	}

	public override void BulletEffectTick(float deltaTime)
	{
		base.BulletEffectTick(deltaTime);
		if ((bool)MyLineRenderer && _remainLifeSpan > 0f && (float)MyLineRenderer.positionCount > 0f)
		{
			float num = 0f;
			num = ((_remainLifeSpan != SettingLineLifeSpan) ? Mathf.Clamp01(1f - _remainLifeSpan / SettingLineLifeSpan) : 0f);
			float num2 = SpeedCurve.Evaluate(num) * SpeedCurveMulti;
			float num3 = ((deltaTime > _remainLifeSpan) ? _remainLifeSpan : deltaTime);
			if (num2 != 0f)
			{
				float3 float5 = DirectionScaled * num2 * num3;
				_curMoveDistance += num2 * num3;
				MyLineRenderer.SetPosition(0, _nowPos);
				_nowPos.x += float5.x;
				_nowPos.y += float5.y;
				_nowPos.z += float5.z;
			}
			_remainLifeSpan -= deltaTime;
			if (_remainLifeSpan <= 0f || _curMoveDistance > _targetMoveDistance)
			{
				MyLineRenderer.positionCount = 0;
			}
		}
	}
}
