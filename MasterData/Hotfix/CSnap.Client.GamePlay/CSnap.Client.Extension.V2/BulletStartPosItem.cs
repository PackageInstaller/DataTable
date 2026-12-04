using System;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client.Extension.V2;

[Serializable]
public class BulletStartPosItem : LineExtensionItemBase
{
	public bool randomStartPos = true;

	public float maxOffset = 0.05f;

	public float maxFactor = 0.3f;

	private float3 _startPosition;

	private float3 _endPosition;

	private float3 _directionUnscaled;

	public override void OnInit(VFXBase owner, VFXBaseSpawnParam spawnParam)
	{
		base.OnInit(owner, spawnParam);
		if (spawnParam is VFXBallisticSpawnParam vFXBallisticSpawnParam)
		{
			_startPosition = vFXBallisticSpawnParam.Position;
			_endPosition = vFXBallisticSpawnParam.EndPosition;
			_directionUnscaled = _endPosition - _startPosition;
			renderer.positionCount = 2;
			float3 startPosition = _startPosition;
			if (randomStartPos)
			{
				float num = UnityEngine.Random.Range(0f, maxOffset);
				float3 directionUnscaled = _directionUnscaled;
				float num2 = math.length(directionUnscaled);
				num = ((num >= num2) ? (num2 * maxFactor) : num);
				startPosition += math.normalize(directionUnscaled) * num;
			}
			Vector3 position = startPosition.ToVector3();
			Vector3 position2 = _endPosition.ToVector3();
			renderer.SetPosition(0, position);
			if (GameExportDefine.CurrentQuality < QualityForDevice.Low)
			{
				renderer.SetPosition(1, position2);
			}
			else
			{
				renderer.SetPosition(1, position);
			}
			owner.transform.position = Vector3.zero;
		}
	}
}
