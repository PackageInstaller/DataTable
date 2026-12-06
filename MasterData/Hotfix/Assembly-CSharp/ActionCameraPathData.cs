using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

[Serializable]
public class ActionCameraPathData : SerializedScriptableObject
{
	public static readonly float SIMULATE_SAMPLE_INTERVAL = 0.01f;

	public float TimeLength;

	public CameraPath.Interpolation PathInterpo;

	public float PathLength;

	public float PathHermiteTension;

	public float PathHermiteBias;

	[SerializeField]
	public List<SkillPathData.PathPointValue> ListPathPointData = new List<SkillPathData.PathPointValue>();

	[SerializeField]
	public AnimationCurve CurveSpeed = new AnimationCurve();

	[SerializeField]
	public AnimationCurve CurveLag = new AnimationCurve();

	[SerializeField]
	public Dictionary<float, float> DictPathTimePercent = new Dictionary<float, float>();

	public float PosSmooth;

	public float RotSmooth;

	public Vector3 PathStartPosition;

	private int numberOfCurves => ListPathPointData.Count - 1;

	public bool FillData(CameraPath in_path, float in_timeLength, AnimationCurve in_speedCurve, AnimationCurve in_lagCurve, float in_posSmooth, float in_rotSmooth)
	{
		if (in_path == null || in_path.numberOfPoints == 0 || in_timeLength <= 0f || in_speedCurve == null || in_lagCurve == null)
		{
			return false;
		}
		ListPathPointData.Clear();
		for (int i = 0; i < in_path.numberOfPoints; i++)
		{
			CameraPathControlPoint cameraPathControlPoint = in_path[i];
			if (cameraPathControlPoint != null)
			{
				ListPathPointData.Add(new SkillPathData.PathPointValue
				{
					localPosition = cameraPathControlPoint.localPosition,
					customName = cameraPathControlPoint.customName,
					index = cameraPathControlPoint.index,
					percentage = cameraPathControlPoint.percentage,
					normalisedPercentage = cameraPathControlPoint.normalisedPercentage,
					worldPosition = cameraPathControlPoint.worldPosition,
					splitControlPoints = cameraPathControlPoint.splitControlPoints,
					forwardControlPoint = cameraPathControlPoint.forwardControlPoint,
					backwardControlPoint = cameraPathControlPoint.backwardControlPoint
				});
			}
		}
		PathInterpo = in_path.interpolation;
		PathLength = in_path.pathLength;
		PathHermiteTension = in_path.hermiteTension;
		PathHermiteBias = in_path.hermiteBias;
		TimeLength = in_timeLength;
		PosSmooth = in_posSmooth;
		RotSmooth = in_rotSmooth;
		PathStartPosition = in_path.GetPathPosition(0f);
		CurveSpeed = new AnimationCurve(in_speedCurve.keys);
		CurveSpeed.preWrapMode = in_speedCurve.preWrapMode;
		CurveSpeed.postWrapMode = in_speedCurve.postWrapMode;
		CalculatePathParameter(DictPathTimePercent, TimeLength, PathLength, CurveSpeed);
		CurveLag = new AnimationCurve(in_lagCurve.keys);
		CurveLag.preWrapMode = in_lagCurve.preWrapMode;
		CurveLag.postWrapMode = in_lagCurve.postWrapMode;
		return true;
	}

	public static void CalculatePathParameter(Dictionary<float, float> mo_dict, float in_dataTimeLength, float in_dataPathLength, AnimationCurve in_curve)
	{
		if (mo_dict == null || in_curve == null || in_curve.length == 0 || in_dataTimeLength <= 0f || in_dataPathLength <= 0f)
		{
			return;
		}
		mo_dict.Clear();
		float num = 0f;
		for (int i = 0; (float)i < in_dataTimeLength / SIMULATE_SAMPLE_INTERVAL; i++)
		{
			float time = (float)i * SIMULATE_SAMPLE_INTERVAL;
			float time2 = (float)(i + 1) * SIMULATE_SAMPLE_INTERVAL;
			float num2 = in_curve.Evaluate(time);
			float num3 = in_curve.Evaluate(time2);
			float num4 = (num2 + num3) / 2f * SIMULATE_SAMPLE_INTERVAL;
			num += num4;
		}
		if (num != 0f)
		{
			float num5 = in_dataPathLength / num;
			num = 0f;
			for (int j = 0; (float)j < in_dataTimeLength / SIMULATE_SAMPLE_INTERVAL; j++)
			{
				float time3 = (float)j * SIMULATE_SAMPLE_INTERVAL;
				float num6 = (float)(j + 1) * SIMULATE_SAMPLE_INTERVAL;
				float num7 = in_curve.Evaluate(time3);
				float num8 = in_curve.Evaluate(num6);
				float num9 = (num7 + num8) / 2f * SIMULATE_SAMPLE_INTERVAL * num5;
				num += num9;
				float value = num / in_dataPathLength;
				mo_dict.Add(num6, value);
			}
		}
	}

	public Vector3 GetPathPosition(float percentage, Vector3 in_pos)
	{
		if (ListPathPointData.Count < 2 || numberOfCurves <= 0)
		{
			return Vector3.zero;
		}
		float num = 1f / (float)numberOfCurves;
		int num2 = Mathf.FloorToInt(percentage / num);
		float num3 = Mathf.Clamp01((percentage - (float)num2 * num) * (float)numberOfCurves);
		SkillPathData.PathPointValue point = getPoint(num2);
		SkillPathData.PathPointValue point2 = getPoint(num2 + 1);
		if (point == null || point2 == null)
		{
			return Vector3.zero;
		}
		switch (PathInterpo)
		{
		case CameraPath.Interpolation.Bezier:
			return CPMath.CalculateBezier(num3, point.worldPosition, point.forwardControlPointWorld(in_pos), point2.backwardControlPointWorld(in_pos), point2.worldPosition);
		case CameraPath.Interpolation.Hermite:
		{
			SkillPathData.PathPointValue point4 = getPoint(num2 - 1);
			return CPMath.CalculateHermite(q: getPoint(num2 + 2).worldPosition, p: point4.worldPosition, a: point.worldPosition, b: point2.worldPosition, t: num3, tension: PathHermiteTension, bias: PathHermiteBias);
		}
		case CameraPath.Interpolation.CatmullRom:
		{
			SkillPathData.PathPointValue point3 = getPoint(num2 - 1);
			return CPMath.CalculateCatmullRom(q: getPoint(num2 + 2).worldPosition, p: point3.worldPosition, a: point.worldPosition, b: point2.worldPosition, t: num3);
		}
		case CameraPath.Interpolation.SmoothStep:
			return Vector3.Lerp(point.worldPosition, point2.worldPosition, CPMath.SmoothStep(num3));
		case CameraPath.Interpolation.Linear:
			return Vector3.Lerp(point.worldPosition, point2.worldPosition, num3);
		default:
			return Vector3.zero;
		}
	}

	private SkillPathData.PathPointValue getPoint(int in_index)
	{
		int num = Mathf.Clamp(in_index, 0, numberOfCurves);
		if (0 <= num && num < ListPathPointData.Count)
		{
			return ListPathPointData.get_Item(num);
		}
		return new SkillPathData.PathPointValue();
	}
}
