using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class BulletEffect : MonoBehaviour
{
	protected float3 StartPosition;

	protected float3 EndPosition;

	protected float3 DirectionUnscaled;

	protected float3 DirectionScaled;

	[SerializeField]
	protected LineRenderer MyLineRenderer;

	[Header("特效起点的随机偏移使用的最大距离(m)")]
	[Range(0f, 10f)]
	public float RangeMax = 0.05f;

	[Header("特效起点的随机偏移使用的最大系数(1=100%)")]
	[Range(0f, 0.8f)]
	public float MaxRate = 0.3f;

	[Header("特效起点是否采用随机偏移")]
	public bool RandomStartPos = true;

	public virtual void SetPositions(VFXBallisticSpawnParam ballisticSpawnParam)
	{
		StartPosition = ballisticSpawnParam.Position;
		EndPosition = ballisticSpawnParam.EndPosition;
		DirectionUnscaled = EndPosition - StartPosition;
		DirectionScaled = math.normalizesafe(EndPosition - StartPosition);
		if ((bool)MyLineRenderer)
		{
			MyLineRenderer.positionCount = 2;
			SetLine();
		}
	}

	protected virtual void SetLine()
	{
		float num = UnityEngine.Random.Range(0f, RangeMax);
		float3 directionUnscaled = DirectionUnscaled;
		float num2 = math.length(directionUnscaled);
		num = ((num >= num2) ? (num2 * MaxRate) : num);
		float3 startPosition = StartPosition;
		if (RandomStartPos)
		{
			startPosition += math.normalize(directionUnscaled) * num;
		}
		Vector3 position = startPosition.ToVector3();
		MyLineRenderer.SetPosition(0, position);
		Vector3 position2 = EndPosition.ToVector3();
		MyLineRenderer.SetPosition(1, position2);
		transform.position = Vector3.zero;
	}

	public virtual void BulletEffectTick(float deltaTime)
	{
	}
}
