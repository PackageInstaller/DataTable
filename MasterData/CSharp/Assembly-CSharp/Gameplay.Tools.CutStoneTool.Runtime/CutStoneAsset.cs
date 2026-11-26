using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Gameplay.Tools.CutStoneTool.Runtime;

[Serializable]
public class CutStoneAsset : ScriptableObject
{
	public AnimationCurve positionCurveX;

	public AnimationCurve positionCurveY;

	public AnimationCurve positionCurveZ;

	public AnimationCurve rotationCurveX;

	public AnimationCurve rotationCurveY;

	public AnimationCurve rotationCurveZ;

	public AnimationCurve rotationCurveW;

	public AnimationCurve scaleCurveX;

	public AnimationCurve scaleCurveY;

	public AnimationCurve scaleCurveZ;

	public Matrix4x4 hammerLocalToWorldMatrix;

	public Matrix4x4 hammerWorldToLocalMatrix;

	public Matrix4x4 hitPointLocalToWorldMatrix;

	public Matrix4x4 hitPointWorldToLocalMatrix;

	public bool loop;

	public float duration;

	public List<Matrix4x4> l2wMatrixs = new List<Matrix4x4>();

	public List<Matrix4x4> w2lMatrixs = new List<Matrix4x4>();

	public Matrix4x4 bindPoseMatrix;

	public int hitPointAnimationFrameIndex;

	public ECollectType collectType;

	private Vector3 EvaluatePositionAtTime(float time)
	{
		if (positionCurveX.keys.Length == 0)
		{
			return Vector3.zero;
		}
		return new Vector3(positionCurveX.Evaluate(time), positionCurveY.Evaluate(time), positionCurveZ.Evaluate(time));
	}

	private Quaternion EvaluateRotationAtTime(float time)
	{
		if (rotationCurveX.keys.Length == 0)
		{
			return Quaternion.identity;
		}
		return new Quaternion(rotationCurveX.Evaluate(time), rotationCurveY.Evaluate(time), rotationCurveZ.Evaluate(time), rotationCurveW.Evaluate(time));
	}

	private Vector3 EvaluateScaleAtTime(float time)
	{
		if (positionCurveX.keys.Length == 0)
		{
			return Vector3.zero;
		}
		return new Vector3(scaleCurveX.Evaluate(time), scaleCurveY.Evaluate(time), scaleCurveZ.Evaluate(time));
	}

	public Matrix4x4 GetMatrixByTime(float time)
	{
		Vector3 pos = EvaluatePositionAtTime(time);
		Quaternion q = EvaluateRotationAtTime(time);
		Vector3 s = EvaluateScaleAtTime(time);
		return Matrix4x4.TRS(pos, q, s);
	}
}
