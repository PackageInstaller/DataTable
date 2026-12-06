using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SkillPathData : ScriptableObject
{
	[Serializable]
	public class AnimationCurveData
	{
		[Serializable]
		private class KeyframeValue
		{
			public float m_Time;

			public float m_Value;

			public float m_InTangent;

			public float m_OutTangent;

			public WeightedMode m_WeightedMode;

			public float m_InWeight;

			public float m_OutWeight;
		}

		[SerializeField]
		private List<KeyframeValue> _buffer = new List<KeyframeValue>();

		[SerializeField]
		private WrapMode _preWrapMode;

		[SerializeField]
		private WrapMode _postWrapMode;

		public AnimationCurveData()
		{
		}

		public AnimationCurveData(AnimationCurve in_curve)
		{
			_preWrapMode = in_curve.preWrapMode;
			_postWrapMode = in_curve.postWrapMode;
			_buffer.Clear();
			for (int i = 0; i < in_curve.keys.Length; i++)
			{
				_buffer.Add(new KeyframeValue());
				_buffer.get_Item(i).m_Time = in_curve.keys[i].time;
				_buffer.get_Item(i).m_Value = in_curve.keys[i].value;
				_buffer.get_Item(i).m_InTangent = in_curve.keys[i].inTangent;
				_buffer.get_Item(i).m_OutTangent = in_curve.keys[i].outTangent;
				_buffer.get_Item(i).m_WeightedMode = in_curve.keys[i].weightedMode;
				_buffer.get_Item(i).m_InWeight = in_curve.keys[i].inWeight;
				_buffer.get_Item(i).m_OutWeight = in_curve.keys[i].outWeight;
			}
		}

		public AnimationCurve GetCurve()
		{
			if (_buffer == null)
			{
				return null;
			}
			Keyframe[] array = new Keyframe[_buffer.Count];
			for (int i = 0; i < _buffer.Count; i++)
			{
				array[i] = new Keyframe(_buffer.get_Item(i).m_Time, _buffer.get_Item(i).m_Value, _buffer.get_Item(i).m_InTangent, _buffer.get_Item(i).m_OutTangent, _buffer.get_Item(i).m_InWeight, _buffer.get_Item(i).m_OutWeight);
				array[i].weightedMode = _buffer.get_Item(i).m_WeightedMode;
			}
			return new AnimationCurve(array)
			{
				preWrapMode = _preWrapMode,
				postWrapMode = _postWrapMode
			};
		}
	}

	[Serializable]
	public class PathPointValue
	{
		public Vector3 localPosition;

		public string customName;

		public int index;

		public float percentage;

		public float normalisedPercentage;

		public Vector3 worldPosition;

		public bool splitControlPoints;

		public Vector3 forwardControlPoint;

		public Vector3 backwardControlPoint;

		public Vector3 forwardControlPointWorld(Vector3 in_pos)
		{
			return forwardControlPoint + in_pos;
		}

		public Vector3 backwardControlPointWorld(Vector3 in_pos)
		{
			return backwardControlPoint + in_pos;
		}
	}

	[SerializeField]
	private List<PathPointValue> _listPathPointData = new List<PathPointValue>();

	public CameraPath.Interpolation PathInterpo;

	public float PathLength;

	public float PathHermiteTension;

	public float PathHermiteBias;

	public float TimeLength;

	[SerializeField]
	private AnimationCurveData _curveSpeedData = new AnimationCurveData();

	public Vector3 RotateBaseSpeed;

	[SerializeField]
	private AnimationCurveData _curveRotateDataX = new AnimationCurveData();

	[SerializeField]
	private AnimationCurveData _curveRotateDataY = new AnimationCurveData();

	[SerializeField]
	private AnimationCurveData _curveRotateDataZ = new AnimationCurveData();

	public List<PathPointValue> ListPathPointData => _listPathPointData;

	public AnimationCurve CurveSpeed => _curveSpeedData.GetCurve();

	public AnimationCurve CurveRotateX => _curveRotateDataX.GetCurve();

	public AnimationCurve CurveRotateY => _curveRotateDataY.GetCurve();

	public AnimationCurve CurveRotateZ => _curveRotateDataZ.GetCurve();

	private int numberOfCurves => _listPathPointData.Count - 1;

	public bool FillData(CameraPath in_path, float in_timeLength, AnimationCurve in_speedCurve, Vector3 in_rotateSpeed, AnimationCurve in_rotateX, AnimationCurve in_rotateY, AnimationCurve in_rotateZ)
	{
		if (in_path == null || in_path.numberOfPoints == 0 || in_speedCurve == null || in_rotateX == null || in_rotateY == null || in_rotateZ == null || in_timeLength <= 0f)
		{
			return false;
		}
		_listPathPointData.Clear();
		for (int i = 0; i < in_path.numberOfPoints; i++)
		{
			CameraPathControlPoint cameraPathControlPoint = in_path[i];
			if (cameraPathControlPoint != null)
			{
				_listPathPointData.Add(new PathPointValue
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
		_curveSpeedData = new AnimationCurveData(in_speedCurve);
		RotateBaseSpeed = in_rotateSpeed;
		_curveRotateDataX = new AnimationCurveData(in_rotateX);
		_curveRotateDataY = new AnimationCurveData(in_rotateY);
		_curveRotateDataZ = new AnimationCurveData(in_rotateZ);
		return true;
	}

	private PathPointValue GetPoint(int in_index)
	{
		int num = Mathf.Clamp(in_index, 0, numberOfCurves);
		if (0 <= num && num < _listPathPointData.Count)
		{
			return _listPathPointData.get_Item(num);
		}
		return new PathPointValue();
	}

	public Vector3 GetPathPosition(float percentage, Vector3 in_pos)
	{
		if (_listPathPointData.Count < 2 || numberOfCurves <= 0)
		{
			return Vector3.zero;
		}
		float num = 1f / (float)numberOfCurves;
		int num2 = Mathf.FloorToInt(percentage / num);
		float num3 = Mathf.Clamp01((percentage - (float)num2 * num) * (float)numberOfCurves);
		PathPointValue point = GetPoint(num2);
		PathPointValue point2 = GetPoint(num2 + 1);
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
			PathPointValue point4 = GetPoint(num2 - 1);
			return CPMath.CalculateHermite(q: GetPoint(num2 + 2).worldPosition, p: point4.worldPosition, a: point.worldPosition, b: point2.worldPosition, t: num3, tension: PathHermiteTension, bias: PathHermiteBias);
		}
		case CameraPath.Interpolation.CatmullRom:
		{
			PathPointValue point3 = GetPoint(num2 - 1);
			return CPMath.CalculateCatmullRom(q: GetPoint(num2 + 2).worldPosition, p: point3.worldPosition, a: point.worldPosition, b: point2.worldPosition, t: num3);
		}
		case CameraPath.Interpolation.SmoothStep:
			return Vector3.Lerp(point.worldPosition, point2.worldPosition, CPMath.SmoothStep(num3));
		case CameraPath.Interpolation.Linear:
			return Vector3.Lerp(point.worldPosition, point2.worldPosition, num3);
		default:
			return Vector3.zero;
		}
	}
}
