using System;
using UnityEngine;

[Serializable]
public class AnimationMotionCurve
{
	public string clipName;

	public AnimationCurve rootCurveX;

	public AnimationCurve rootCurveZ;

	public AnimationCurve rootCurveY;

	public AnimationCurve rootCurveQuaX;

	public AnimationCurve rootCurveQuaY;

	public AnimationCurve rootCurveQuaZ;

	public AnimationCurve rootCurveQuaW;

	public AnimationCurve bipCurveX;

	public AnimationCurve bipCurveZ;

	public AnimationCurve bipCurveY;

	public AnimationCurve bipCurveQuaX;

	public AnimationCurve bipCurveQuaY;

	public AnimationCurve bipCurveQuaZ;

	public AnimationCurve bipCurveQuaW;

	public MotionCurveEvaluateOut EvaluateCurves(float time)
	{
		MotionCurveEvaluateOut result = new MotionCurveEvaluateOut
		{
			ClipName = clipName,
			RootPosition = 
			{
				x = rootCurveX.Evaluate(time)
			}
		};
		if (CommonModel.USE_ROOT_MOTION_Y)
		{
			result.RootPosition.y = rootCurveY.Evaluate(time);
		}
		result.RootPosition.z = rootCurveZ.Evaluate(time);
		result.RootQuaternion.x = rootCurveQuaX.Evaluate(time);
		result.RootQuaternion.y = rootCurveQuaY.Evaluate(time);
		result.RootQuaternion.z = rootCurveQuaZ.Evaluate(time);
		result.RootQuaternion.w = rootCurveQuaW.Evaluate(time);
		return result;
	}
}
