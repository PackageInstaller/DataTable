using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

[Serializable]
public class MoveAsset : PlayableBehaviour
{
	[Tooltip("起始位置")]
	public Vector3 StartPosition;

	[Tooltip("结束位置")]
	public Vector3 EndPosition;

	[Range(0f, 1f)]
	[Tooltip("中点百分比，范围 0 ~ 1")]
	public float middlePoint = 0.5f;

	[Tooltip("贝塞尔曲线的弯曲方向")]
	public Vector3 curveDirection;

	[Tooltip("贝塞尔曲线的弯曲强度")]
	public float curveIntensity;

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
		if (playerData == null)
		{
			Debug.LogError("请在Move轨上绑定控制物体");
			return;
		}
		GameObject obj = playerData as GameObject;
		Vector3 p = Vector3.Lerp(StartPosition, EndPosition, middlePoint);
		p += curveDirection * Vector3.Distance(StartPosition, EndPosition) * curveIntensity;
		float t = (float)(playable.GetTime() / playable.GetDuration());
		obj.transform.position = CalculateCubicBezierPoint(t, StartPosition, p, EndPosition);
	}

	private static Vector3 CalculateCubicBezierPoint(float t, Vector3 p0, Vector3 p1, Vector3 p2)
	{
		float num = 1f - t;
		float num2 = t * t;
		return num * num * p0 + 2f * num * t * p1 + num2 * p2;
	}
}
