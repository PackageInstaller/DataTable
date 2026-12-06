using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class CameraPath : MonoBehaviour
{
	public enum PointModes
	{
		Transform,
		ControlPoints,
		FOV,
		Events,
		Speed,
		Delay,
		Ease,
		Orientations,
		Tilt,
		AddPathPoints,
		RemovePathPoints,
		AddOrientations,
		RemoveOrientations,
		TargetOrientation,
		AddFovs,
		RemoveFovs,
		AddTilts,
		RemoveTilts,
		AddEvents,
		RemoveEvents,
		AddSpeeds,
		RemoveSpeeds,
		AddDelays,
		RemoveDelays,
		Options
	}

	public enum Interpolation
	{
		Linear,
		SmoothStep,
		CatmullRom,
		Hermite,
		Bezier
	}

	public delegate void RecalculateCurvesHandler();

	public delegate void PathPointAddedHandler(CameraPathControlPoint point);

	public delegate void PathPointRemovedHandler(CameraPathControlPoint point);

	public delegate void CheckStartPointCullHandler(float percentage);

	public delegate void CheckEndPointCullHandler(float percentage);

	public delegate void CleanUpListsHandler();

	public static float CURRENT_VERSION_NUMBER = 3.61f;

	public float version = CURRENT_VERSION_NUMBER;

	[SerializeField]
	private List<CameraPathControlPoint> _points = new List<CameraPathControlPoint>();

	[SerializeField]
	private Interpolation _interpolation = Interpolation.Bezier;

	[SerializeField]
	private bool initialised;

	[SerializeField]
	private float _storedTotalArcLength;

	[SerializeField]
	private float[] _storedArcLengths;

	[SerializeField]
	private float[] _storedArcLengthsFull;

	[SerializeField]
	private Vector3[] _storedPoints;

	[SerializeField]
	private float[] _normalisedPercentages;

	[SerializeField]
	private float _storedPointResolution = 0.1f;

	[SerializeField]
	private int _storedValueArraySize;

	[SerializeField]
	private Vector3[] _storedPathDirections;

	[SerializeField]
	private float _directionWidth = 0.05f;

	[SerializeField]
	private CameraPathControlPoint[] _pointALink;

	[SerializeField]
	private CameraPathControlPoint[] _pointBLink;

	[SerializeField]
	private CameraPathOrientationList _orientationList;

	[SerializeField]
	private CameraPathFOVList _fovList;

	[SerializeField]
	private CameraPathTiltList _tiltList;

	[SerializeField]
	private CameraPathSpeedList _speedList;

	[SerializeField]
	private CameraPathEventList _eventList;

	[SerializeField]
	private CameraPathDelayList _delayList;

	[SerializeField]
	private bool _addOrientationsWithPoints = true;

	[SerializeField]
	private bool _looped;

	[SerializeField]
	private bool _normalised = true;

	[SerializeField]
	private Bounds _pathBounds;

	public float hermiteTension;

	public float hermiteBias;

	public GameObject editorPreview;

	public int selectedPoint;

	public PointModes pointMode;

	public float addPointAtPercent;

	[SerializeField]
	private float _aspect = 1.7778f;

	[SerializeField]
	private int _previewResolution = 800;

	public float drawDistance = 1000f;

	[SerializeField]
	private int _displayHeight = 225;

	public Texture2D previewOverlay;

	public bool ruleOfThirds;

	public Color ruleOfThirdsColour = Color.magenta;

	public Texture2D ruleOfThirdsOverlay;

	[SerializeField]
	private CameraPath _nextPath;

	[SerializeField]
	private bool _interpolateNextPath;

	public bool showGizmos = true;

	public Color selectedPathColour = CameraPathColours.WHITE;

	public Color unselectedPathColour = CameraPathColours.GREY;

	public Color selectedPointColour = CameraPathColours.RED;

	public Color unselectedPointColour = CameraPathColours.GREEN;

	public Color textColour = Color.white;

	public bool showOrientationIndicators;

	public float orientationIndicatorUnitLength = 2.5f;

	public Color orientationIndicatorColours = CameraPathColours.PURPLE;

	public bool autoSetStoedPointRes = true;

	public bool enableUndo = true;

	public bool showPreview = true;

	public bool enablePreviews = true;

	public CameraPathControlPoint this[int index]
	{
		get
		{
			int count = _points.Count;
			if (_looped)
			{
				if (shouldInterpolateNextPath)
				{
					if (index == count)
					{
						index = 0;
					}
					else
					{
						if (index > count)
						{
							return _nextPath[index % count];
						}
						if (index < 0)
						{
							Debug.LogError("Index out of range");
						}
					}
				}
				else
				{
					index %= count;
				}
			}
			else
			{
				if (index < 0)
				{
					Debug.LogError("Index can't be minus");
				}
				if (index >= _points.Count)
				{
					if (index >= _points.Count && shouldInterpolateNextPath)
					{
						return nextPath[index % count];
					}
					Debug.LogError("Index out of range");
				}
			}
			return _points.get_Item(index);
		}
	}

	public int numberOfPoints
	{
		get
		{
			if (_points.Count == 0)
			{
				return 0;
			}
			int num = (_looped ? (_points.Count + 1) : _points.Count);
			if (shouldInterpolateNextPath)
			{
				num++;
			}
			return num;
		}
	}

	public int realNumberOfPoints => _points.Count;

	public int numberOfCurves
	{
		get
		{
			if (_points.Count < 2)
			{
				return 0;
			}
			return numberOfPoints - 1;
		}
	}

	public bool loop
	{
		get
		{
			return _looped;
		}
		set
		{
			if (_looped != value)
			{
				_looped = value;
				RecalculateStoredValues();
			}
		}
	}

	public float pathLength => _storedTotalArcLength;

	public CameraPathOrientationList orientationList => _orientationList;

	public CameraPathFOVList fovList => _fovList;

	public CameraPathTiltList tiltList => _tiltList;

	public CameraPathSpeedList speedList => _speedList;

	public CameraPathEventList eventList => _eventList;

	public CameraPathDelayList delayList => _delayList;

	public Bounds bounds => _pathBounds;

	public int storedValueArraySize => _storedValueArraySize;

	public CameraPathControlPoint[] pointALink => _pointALink;

	public CameraPathControlPoint[] pointBLink => _pointBLink;

	public Vector3[] storedPoints => _storedPoints;

	public bool normalised
	{
		get
		{
			return _normalised;
		}
		set
		{
			_normalised = value;
		}
	}

	public Interpolation interpolation
	{
		get
		{
			return _interpolation;
		}
		set
		{
			if (value != _interpolation)
			{
				_interpolation = value;
				RecalculateStoredValues();
			}
		}
	}

	public CameraPath nextPath
	{
		get
		{
			return _nextPath;
		}
		set
		{
			if (value != _nextPath)
			{
				if (value == this)
				{
					Debug.LogError("Do not link a path to itself! The Universe would crumble and it would be your fault!! If you want to loop a path, just toggle the loop option...");
					return;
				}
				_nextPath = value;
				_nextPath.GetComponent<CameraPathAnimator>().playOnStart = false;
				RecalculateStoredValues();
			}
		}
	}

	public bool interpolateNextPath
	{
		get
		{
			return _interpolateNextPath;
		}
		set
		{
			if (_interpolateNextPath != value)
			{
				_interpolateNextPath = value;
				RecalculateStoredValues();
			}
		}
	}

	public bool shouldInterpolateNextPath
	{
		get
		{
			if (nextPath != null)
			{
				return interpolateNextPath;
			}
			return false;
		}
	}

	public float storedPointResolution
	{
		get
		{
			return _storedPointResolution;
		}
		set
		{
			_storedPointResolution = Mathf.Clamp(value, _storedTotalArcLength / 10000f, 10f);
		}
	}

	public float directionWidth
	{
		get
		{
			return _directionWidth;
		}
		set
		{
			_directionWidth = value;
		}
	}

	public int displayHeight
	{
		get
		{
			return _displayHeight;
		}
		set
		{
			_displayHeight = Mathf.Clamp(value, 100, 500);
		}
	}

	public float aspect
	{
		get
		{
			return _aspect;
		}
		set
		{
			_aspect = Mathf.Clamp(value, 0.1f, 10f);
		}
	}

	public int previewResolution
	{
		get
		{
			return _previewResolution;
		}
		set
		{
			_previewResolution = Mathf.Clamp(value, 1, 1024);
		}
	}

	public event RecalculateCurvesHandler RecalculateCurvesEvent;

	public event PathPointAddedHandler PathPointAddedEvent;

	public event PathPointRemovedHandler PathPointRemovedEvent;

	public event CheckStartPointCullHandler CheckStartPointCullEvent;

	public event CheckEndPointCullHandler CheckEndPointCullEvent;

	public event CleanUpListsHandler CleanUpListsEvent;

	public float StoredArcLength(int curve)
	{
		if (_storedArcLengths.Length == 0)
		{
			return 0.01f;
		}
		curve = ((!_looped) ? Mathf.Clamp(curve, 0, numberOfCurves - 1) : (curve % (numberOfCurves - 1)));
		curve = Mathf.Clamp(curve, 0, _storedArcLengths.Length - 1);
		return _storedArcLengths[curve];
	}

	public int StoredValueIndex(float percentage)
	{
		int num = storedValueArraySize - 1;
		return Mathf.Clamp(Mathf.RoundToInt((float)num * percentage), 0, num);
	}

	public CameraPathControlPoint AddPoint(Vector3 position)
	{
		CameraPathControlPoint cameraPathControlPoint = gameObject.AddComponent<CameraPathControlPoint>();
		cameraPathControlPoint.hideFlags = HideFlags.HideInInspector;
		cameraPathControlPoint.localPosition = position;
		_points.Add(cameraPathControlPoint);
		if (_addOrientationsWithPoints)
		{
			orientationList.AddOrientation(cameraPathControlPoint);
		}
		RecalculateStoredValues();
		PathPointAddedEvent(cameraPathControlPoint);
		return cameraPathControlPoint;
	}

	public void AddPoint(CameraPathControlPoint point)
	{
		_points.Add(point);
		RecalculateStoredValues();
		PathPointAddedEvent(point);
	}

	public void InsertPoint(CameraPathControlPoint point, int index)
	{
		_points.Insert(index, point);
		RecalculateStoredValues();
		PathPointAddedEvent(point);
	}

	public CameraPathControlPoint InsertPoint(int index)
	{
		CameraPathControlPoint cameraPathControlPoint = gameObject.AddComponent<CameraPathControlPoint>();
		cameraPathControlPoint.hideFlags = HideFlags.HideInInspector;
		_points.Insert(index, cameraPathControlPoint);
		RecalculateStoredValues();
		PathPointAddedEvent(cameraPathControlPoint);
		return cameraPathControlPoint;
	}

	public void RemovePoint(int index)
	{
		RemovePoint(this[index]);
	}

	public bool RemovePoint(string pointName)
	{
		foreach (CameraPathControlPoint point in _points)
		{
			if (point.displayName == pointName)
			{
				RemovePoint(point);
				return true;
			}
		}
		return false;
	}

	public void RemovePoint(Vector3 pointPosition)
	{
		foreach (CameraPathControlPoint point in _points)
		{
			if (point.worldPosition == pointPosition)
			{
				RemovePoint(point);
			}
		}
		float nearestPoint = GetNearestPoint(pointPosition, ignoreNormalisation: true);
		RemovePoint(GetNearestPointIndex(nearestPoint));
	}

	public void RemovePoint(CameraPathControlPoint point)
	{
		if (_points.Count >= 3)
		{
			PathPointRemovedEvent(point);
			int num = _points.IndexOf(point);
			if (num == 0)
			{
				float pathPercentage = GetPathPercentage(1);
				CheckStartPointCullEvent(pathPercentage);
			}
			if (num == realNumberOfPoints - 1)
			{
				float pathPercentage2 = GetPathPercentage(realNumberOfPoints - 2);
				CheckEndPointCullEvent(pathPercentage2);
			}
			_points.Remove(point);
			RecalculateStoredValues();
		}
	}

	private float ParsePercentage(float percentage)
	{
		if (percentage == 0f)
		{
			return 0f;
		}
		if (percentage == 1f)
		{
			return 1f;
		}
		percentage = ((!_looped) ? Mathf.Clamp01(percentage) : (percentage % 1f));
		if (_normalised)
		{
			int num = storedValueArraySize - 1;
			float num2 = 1f / (float)num;
			int num3 = Mathf.Clamp(Mathf.FloorToInt((float)num * percentage), 0, num);
			int num4 = Mathf.Clamp(num3 + 1, 0, num);
			float num5 = (float)num3 * num2;
			float num6 = (float)num4 * num2;
			float num7 = _normalisedPercentages[num3];
			float num8 = _normalisedPercentages[num4];
			if (num7 == num8)
			{
				return num7;
			}
			float t = (percentage - num5) / (num6 - num5);
			percentage = Mathf.Lerp(num7, num8, t);
		}
		return percentage;
	}

	public float CalculateNormalisedPercentage(float percentage)
	{
		if (realNumberOfPoints < 2)
		{
			return percentage;
		}
		if (percentage <= 0f)
		{
			return 0f;
		}
		if (percentage >= 1f)
		{
			return 1f;
		}
		if (_storedTotalArcLength == 0f)
		{
			return percentage;
		}
		float num = percentage * _storedTotalArcLength;
		int num2 = 0;
		int num3 = storedValueArraySize - 2;
		int num4 = 0;
		while (num2 < num3)
		{
			num4 = num2 + (num3 - num2) / 2;
			if (_storedArcLengthsFull[num4] < num)
			{
				num2 = num4 + 1;
			}
			else
			{
				num3 = num4;
			}
		}
		if (_storedArcLengthsFull[num4] > num && num4 > 0)
		{
			num4--;
		}
		float num5 = _storedArcLengthsFull[num4];
		float result = (float)num4 / (float)(storedValueArraySize - 1);
		if (num5 == num)
		{
			return result;
		}
		return ((float)num4 + (num - num5) / (_storedArcLengthsFull[num4 + 1] - num5)) / (float)storedValueArraySize;
	}

	public float DeNormalisePercentage(float normalisedPercent)
	{
		int num = _normalisedPercentages.Length;
		for (int i = 0; i < num; i++)
		{
			if (_normalisedPercentages[i] > normalisedPercent)
			{
				if (i == 0)
				{
					return 0f;
				}
				float a = (float)(i - 1) / (float)num;
				float b = (float)i / (float)num;
				float num2 = _normalisedPercentages[i - 1];
				float num3 = _normalisedPercentages[i];
				float t = (normalisedPercent - num2) / (num3 - num2);
				return Mathf.Lerp(a, b, t);
			}
		}
		return 1f;
	}

	public int GetPointNumber(float percentage)
	{
		percentage = ParsePercentage(percentage);
		float num = 1f / (float)numberOfCurves;
		return Mathf.Clamp(Mathf.FloorToInt(percentage / num), 0, _points.Count - 1);
	}

	public Vector3 GetPathPosition(float percentage)
	{
		return GetPathPosition(percentage, ignoreNormalisation: false);
	}

	public Vector3 GetPathPosition(float percentage, bool ignoreNormalisation)
	{
		if (realNumberOfPoints < 2)
		{
			Debug.LogError("Not enough points to define a curve");
			if (realNumberOfPoints == 1)
			{
				return _points.get_Item(0).worldPosition;
			}
			return Vector3.zero;
		}
		if (!ignoreNormalisation)
		{
			percentage = ParsePercentage(percentage);
		}
		float num = 1f / (float)numberOfCurves;
		int num2 = Mathf.FloorToInt(percentage / num);
		float num3 = Mathf.Clamp01((percentage - (float)num2 * num) * (float)numberOfCurves);
		CameraPathControlPoint point = GetPoint(num2);
		CameraPathControlPoint point2 = GetPoint(num2 + 1);
		if (point == null || point2 == null)
		{
			return Vector3.zero;
		}
		switch (interpolation)
		{
		case Interpolation.Bezier:
			return CPMath.CalculateBezier(num3, point.worldPosition, point.forwardControlPointWorld, point2.backwardControlPointWorld, point2.worldPosition);
		case Interpolation.Hermite:
		{
			CameraPathControlPoint point4 = GetPoint(num2 - 1);
			return CPMath.CalculateHermite(q: GetPoint(num2 + 2).worldPosition, p: point4.worldPosition, a: point.worldPosition, b: point2.worldPosition, t: num3, tension: hermiteTension, bias: hermiteBias);
		}
		case Interpolation.CatmullRom:
		{
			CameraPathControlPoint point3 = GetPoint(num2 - 1);
			return CPMath.CalculateCatmullRom(q: GetPoint(num2 + 2).worldPosition, p: point3.worldPosition, a: point.worldPosition, b: point2.worldPosition, t: num3);
		}
		case Interpolation.SmoothStep:
			return Vector3.Lerp(point.worldPosition, point2.worldPosition, CPMath.SmoothStep(num3));
		case Interpolation.Linear:
			return Vector3.Lerp(point.worldPosition, point2.worldPosition, num3);
		default:
			return Vector3.zero;
		}
	}

	public Quaternion GetPathRotation(float percentage, bool ignoreNormalisation)
	{
		if (!ignoreNormalisation)
		{
			percentage = ParsePercentage(percentage);
		}
		return orientationList.GetOrientation(percentage);
	}

	public Vector3 GetPathDirection(float percentage)
	{
		return GetPathDirection(percentage, normalisePercent: true);
	}

	public Vector3 GetPathDirection(float percentage, bool normalisePercent)
	{
		int num = storedValueArraySize - 1;
		int num2 = Mathf.Clamp(Mathf.FloorToInt((float)num * percentage), 0, num);
		int num3 = Mathf.Clamp(Mathf.CeilToInt((float)num * percentage), 0, num);
		if (num2 == num3)
		{
			return _storedPathDirections[num2];
		}
		float num4 = (float)num2 / (float)num;
		float num5 = (float)num3 / (float)num;
		float t = (percentage - num4) / (num5 - num4);
		Vector3 a = _storedPathDirections[num2];
		Vector3 b = _storedPathDirections[num3];
		return Vector3.Lerp(a, b, t);
	}

	public float GetPathTilt(float percentage)
	{
		percentage = ParsePercentage(percentage);
		return _tiltList.GetTilt(percentage);
	}

	public float GetPathFOV(float percentage)
	{
		percentage = ParsePercentage(percentage);
		return _fovList.GetValue(percentage, CameraPathFOVList.ProjectionType.FOV);
	}

	public float GetPathOrthographicSize(float percentage)
	{
		percentage = ParsePercentage(percentage);
		return _fovList.GetValue(percentage, CameraPathFOVList.ProjectionType.Orthographic);
	}

	public float GetPathSpeed(float percentage)
	{
		percentage = ParsePercentage(percentage);
		return _speedList.GetSpeed(percentage) * _delayList.CheckEase(percentage);
	}

	public float GetPathEase(float percentage)
	{
		percentage = ParsePercentage(percentage);
		return _delayList.CheckEase(percentage);
	}

	public void CheckEvents(float percentage)
	{
		percentage = ParsePercentage(percentage);
		_eventList.CheckEvents(percentage);
		_delayList.CheckEvents(percentage);
	}

	public float GetPathPercentage(CameraPathControlPoint point)
	{
		return (float)_points.IndexOf(point) / (float)numberOfCurves;
	}

	public float GetPathPercentage(int pointIndex)
	{
		return (float)pointIndex / (float)numberOfCurves;
	}

	public int GetNearestPointIndex(float percentage)
	{
		percentage = ParsePercentage(percentage);
		return Mathf.RoundToInt((float)numberOfCurves * percentage);
	}

	public int GetLastPointIndex(float percentage, bool isNormalised)
	{
		if (isNormalised)
		{
			percentage = ParsePercentage(percentage);
		}
		return Mathf.FloorToInt((float)numberOfCurves * percentage);
	}

	public int GetNextPointIndex(float percentage, bool isNormalised)
	{
		if (isNormalised)
		{
			percentage = ParsePercentage(percentage);
		}
		return Mathf.CeilToInt((float)numberOfCurves * percentage);
	}

	public float GetCurvePercentage(CameraPathControlPoint pointA, CameraPathControlPoint pointB, float percentage)
	{
		float num = GetPathPercentage(pointA);
		float num2 = GetPathPercentage(pointB);
		if (num == num2)
		{
			return num;
		}
		if (num > num2)
		{
			float num3 = num2;
			num2 = num;
			num = num3;
		}
		return Mathf.Clamp01((percentage - num) / (num2 - num));
	}

	public float GetCurvePercentage(CameraPathPoint pointA, CameraPathPoint pointB, float percentage)
	{
		float num = pointA.percent;
		float num2 = pointB.percent;
		if (num > num2)
		{
			float num3 = num2;
			num2 = num;
			num = num3;
		}
		return Mathf.Clamp01((percentage - num) / (num2 - num));
	}

	public float GetCurvePercentage(CameraPathPoint point)
	{
		float num = GetPathPercentage(point.cpointA);
		float num2 = GetPathPercentage(point.cpointB);
		if (num > num2)
		{
			float num3 = num2;
			num2 = num;
			num = num3;
		}
		point.curvePercentage = Mathf.Clamp01((point.percent - num) / (num2 - num));
		return point.curvePercentage;
	}

	public float GetOutroEasePercentage(CameraPathDelay point)
	{
		float num = point.percent;
		float num2 = _delayList.GetPoint(point.index + 1).percent;
		if (num > num2)
		{
			float num3 = num2;
			num2 = num;
			num = num3;
		}
		return Mathf.Lerp(num, num2, point.outroEndEasePercentage);
	}

	public float GetIntroEasePercentage(CameraPathDelay point)
	{
		float percent = _delayList.GetPoint(point.index - 1).percent;
		float percent2 = point.percent;
		return Mathf.Lerp(percent, percent2, 1f - point.introStartEasePercentage);
	}

	public float GetPathPercentage(CameraPathControlPoint pointA, CameraPathControlPoint pointB, float curvePercentage)
	{
		float pathPercentage = GetPathPercentage(pointA);
		float pathPercentage2 = GetPathPercentage(pointB);
		return Mathf.Lerp(pathPercentage, pathPercentage2, curvePercentage);
	}

	public float GetPathPercentage(float pointA, float pointB, float curvePercentage)
	{
		return Mathf.Lerp(pointA, pointB, curvePercentage);
	}

	public int GetStoredPoint(float percentage)
	{
		percentage = ParsePercentage(percentage);
		return Mathf.Clamp(Mathf.FloorToInt((float)storedValueArraySize * percentage), 0, storedValueArraySize - 1);
	}

	private void Awake()
	{
		Init();
	}

	private void Start()
	{
		if (!Application.isPlaying && version != CURRENT_VERSION_NUMBER)
		{
			if (version > CURRENT_VERSION_NUMBER)
			{
				Debug.LogError("Camera Path v." + version + ": Great scot! This data is from the future! (version:" + CURRENT_VERSION_NUMBER + ") - need to avoid contact to ensure the survival of the universe...");
			}
			else
			{
				version = CURRENT_VERSION_NUMBER;
			}
		}
	}

	private void OnValidate()
	{
		InitialiseLists();
		if (!Application.isPlaying)
		{
			RecalculateStoredValues();
		}
	}

	private void OnDestroy()
	{
		Clear();
		if (CleanUpListsEvent != null)
		{
			CleanUpListsEvent();
		}
	}

	public void RecalculateStoredValues()
	{
		if (!_normalised)
		{
			_storedTotalArcLength = 0f;
			_storedArcLengths = new float[0];
			_storedArcLengthsFull = new float[0];
			_storedPoints = new Vector3[0];
			_normalisedPercentages = new float[0];
			_storedPathDirections = new Vector3[0];
			return;
		}
		if (autoSetStoedPointRes && _storedTotalArcLength > 0f)
		{
			_storedPointResolution = _storedTotalArcLength / 1000f;
		}
		for (int i = 0; i < realNumberOfPoints; i++)
		{
			CameraPathControlPoint cameraPathControlPoint = _points.get_Item(i);
			cameraPathControlPoint.percentage = GetPathPercentage(i);
			cameraPathControlPoint.normalisedPercentage = CalculateNormalisedPercentage(_points.get_Item(i).percentage);
			cameraPathControlPoint.givenName = "Point " + i;
			cameraPathControlPoint.fullName = name + " Point " + i;
			cameraPathControlPoint.index = i;
			cameraPathControlPoint.hideFlags = HideFlags.HideInInspector;
		}
		if (_points.Count < 2)
		{
			return;
		}
		_storedTotalArcLength = 0f;
		for (int j = 0; j < numberOfCurves; j++)
		{
			CameraPathControlPoint point = GetPoint(j);
			CameraPathControlPoint point2 = GetPoint(j + 1);
			float num = 0f;
			num += Vector3.Distance(point.worldPosition, point.forwardControlPointWorld);
			num += Vector3.Distance(point.forwardControlPointWorld, point2.backwardControlPointWorld);
			num += Vector3.Distance(point2.backwardControlPointWorld, point2.worldPosition);
			_storedTotalArcLength += num;
		}
		if (_storedTotalArcLength < Mathf.Epsilon)
		{
			return;
		}
		_storedValueArraySize = Mathf.Max(Mathf.RoundToInt(_storedTotalArcLength / _storedPointResolution), 1);
		float num2 = 1f / (float)(_storedValueArraySize * 10);
		float num3 = 0f;
		float num4 = _storedTotalArcLength / (float)(_storedValueArraySize - 1);
		List<Vector3> list = new List<Vector3>();
		List<Vector3> list2 = new List<Vector3>();
		List<float> list3 = new List<float>();
		List<float> list4 = new List<float>();
		List<float> list5 = new List<float>();
		float num5 = 0f;
		float num6 = num4;
		float num7 = 0f;
		Vector3 vector = GetPathPosition(0f, ignoreNormalisation: true);
		list.Add(vector);
		float percentage;
		float percentage2;
		if (!_looped)
		{
			percentage = 0f;
			percentage2 = Mathf.Clamp(num3 + _directionWidth, 0f, 1f);
		}
		else
		{
			percentage = (num3 - _directionWidth + 1f) % 1f;
			percentage2 = (num3 + _directionWidth) % 1f;
		}
		Vector3 normalized = (GetPathPosition(percentage2, ignoreNormalisation: true) - GetPathPosition(percentage, ignoreNormalisation: true)).normalized;
		list2.Add(normalized);
		list3.Add(0f);
		for (; num3 < 1f; num3 += num2)
		{
			Vector3 pathPosition = GetPathPosition(num3, ignoreNormalisation: true);
			float num8 = Vector3.Distance(vector, pathPosition);
			if (num5 + num8 >= num6)
			{
				float t = Mathf.Clamp01((num6 - num5) / num8);
				float item = Mathf.Lerp(num3, num3 + num2, t);
				list3.Add(item);
				list.Add(pathPosition);
				float percentage3;
				float percentage4;
				if (!_looped)
				{
					percentage3 = Mathf.Clamp(num3 - _directionWidth, 0f, 1f);
					percentage4 = Mathf.Clamp(num3 + _directionWidth, 0f, 1f);
				}
				else
				{
					percentage3 = (num3 - _directionWidth + 1f) % 1f;
					percentage4 = (num3 + _directionWidth) % 1f;
				}
				Vector3 pathPosition2 = GetPathPosition(percentage3, ignoreNormalisation: true);
				Vector3 pathPosition3 = GetPathPosition(percentage4, ignoreNormalisation: true);
				Vector3 normalized2 = (vector - pathPosition2 + (pathPosition3 - vector)).normalized;
				list2.Add(normalized2);
				list4.Add(num5);
				list5.Add(num7);
				num5 = num6;
				num6 += num4;
			}
			num5 += num8;
			num7 += num8;
			vector = pathPosition;
		}
		list3.Add(1f);
		list.Add(GetPathPosition(1f, ignoreNormalisation: true));
		if (!_looped)
		{
			percentage = Mathf.Clamp(num3 - _directionWidth, 0f, 1f);
			percentage2 = 1f;
		}
		else
		{
			percentage = (num3 - _directionWidth + 1f) % 1f;
			percentage2 = (num3 + _directionWidth) % 1f;
		}
		Vector3 pathPosition4 = GetPathPosition(percentage, ignoreNormalisation: true);
		Vector3 normalized3 = (GetPathPosition(percentage2, ignoreNormalisation: true) - pathPosition4).normalized;
		list2.Add(normalized3);
		_storedValueArraySize = list3.Count;
		_normalisedPercentages = list3.ToArray();
		_storedTotalArcLength = num7;
		_storedPoints = list.ToArray();
		_storedPathDirections = list2.ToArray();
		_storedArcLengths = list4.ToArray();
		_storedArcLengthsFull = list5.ToArray();
		if (RecalculateCurvesEvent != null)
		{
			RecalculateCurvesEvent();
		}
	}

	public float GetNearestPoint(Vector3 fromPostition, int testPoint = 10)
	{
		return GetNearestPoint(fromPostition, ignoreNormalisation: false, testPoint);
	}

	public float GetNearestPoint(Vector3 fromPostition, bool ignoreNormalisation, int testPoint = 10)
	{
		return GetNearestPoint(fromPostition, ignoreNormalisation, 4, testPoint);
	}

	public float GetNearestPoint(Vector3 fromPostition, bool ignoreNormalisation, int refinments, int testPoint = 10)
	{
		float num = 1f / (float)testPoint;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = float.PositiveInfinity;
		float num5 = float.PositiveInfinity;
		for (float num6 = 0f; num6 < 1f; num6 += num)
		{
			float num7 = Vector3.SqrMagnitude(GetPathPosition(num6, ignoreNormalisation) - fromPostition);
			if (num4 > num7)
			{
				num2 = num6;
				num4 = num7;
			}
		}
		num3 = num2;
		num5 = num4;
		for (int i = 0; i < refinments; i++)
		{
			float num8 = num / 1.8f;
			float num9 = num2 - num8;
			float num10 = num2 + num8;
			float num11 = num / (float)testPoint;
			for (float num12 = num9; num12 < num10; num12 += num11)
			{
				float num13 = num12 % 1f;
				if (num13 < 0f)
				{
					num13++;
				}
				float num14 = Vector3.SqrMagnitude(GetPathPosition(num13, ignoreNormalisation) - fromPostition);
				if (num4 > num14)
				{
					num3 = num2;
					num5 = num4;
					num2 = num13;
					num4 = num14;
				}
				else if (num5 > num14)
				{
					num3 = num13;
					num5 = num14;
				}
			}
			num = num11;
		}
		float num15 = num4 + num5;
		num15 = ((num15 == 0f) ? float.Epsilon : num15);
		float t = num4 / num15;
		return Mathf.Clamp01(Mathf.Lerp(num2, num3, t));
	}

	public float GetNearestPointNear(Vector3 fromPostition, float prevPercentage, Vector3 prevPosition, bool ignoreNormalisation, int refinments)
	{
		int num = 10;
		float num2 = 1f / (float)num;
		float num3 = prevPercentage;
		float b = num3;
		float num4 = Vector3.SqrMagnitude(prevPosition - fromPostition);
		float num5 = num4;
		for (int i = 0; i < refinments; i++)
		{
			float num6 = num2 / 1.8f;
			float num7 = num3 - num6;
			float num8 = num3 + num6;
			float num9 = num2 / (float)num;
			for (float num10 = num7; num10 < num8; num10 += num9)
			{
				float num11 = num10 % 1f;
				if (num11 < 0f)
				{
					num11++;
				}
				float num12 = Vector3.SqrMagnitude(GetPathPosition(num11, ignoreNormalisation) - fromPostition);
				if (num4 > num12)
				{
					b = num3;
					num5 = num4;
					num3 = num11;
					num4 = num12;
				}
				else if (num5 > num12)
				{
					b = num11;
					num5 = num12;
				}
			}
			num2 = num9;
		}
		float t = num4 / (num4 + num5);
		return Mathf.Clamp01(Mathf.Lerp(num3, b, t));
	}

	public void Clear()
	{
		_points.Clear();
	}

	public CameraPathControlPoint GetPoint(int index)
	{
		return this[GetPointIndex(index)];
	}

	public int GetPointIndex(int index)
	{
		if (_points.Count == 0)
		{
			return -1;
		}
		if (!_looped)
		{
			return Mathf.Clamp(index, 0, numberOfCurves);
		}
		if (index >= numberOfCurves)
		{
			index -= numberOfCurves;
		}
		if (index < 0)
		{
			index += numberOfCurves;
		}
		return index;
	}

	public int GetCurveIndex(int startPointIndex)
	{
		if (_points.Count == 0)
		{
			return -1;
		}
		if (!_looped)
		{
			return Mathf.Clamp(startPointIndex, 0, numberOfCurves - 1);
		}
		if (startPointIndex >= numberOfCurves - 1)
		{
			startPointIndex = startPointIndex - numberOfCurves - 1;
		}
		if (startPointIndex < 0)
		{
			startPointIndex = startPointIndex + numberOfCurves - 1;
		}
		return startPointIndex;
	}

	private void Init()
	{
		InitialiseLists();
		if (!initialised)
		{
			CameraPathControlPoint cameraPathControlPoint = gameObject.AddComponent<CameraPathControlPoint>();
			CameraPathControlPoint cameraPathControlPoint2 = gameObject.AddComponent<CameraPathControlPoint>();
			CameraPathControlPoint cameraPathControlPoint3 = gameObject.AddComponent<CameraPathControlPoint>();
			CameraPathControlPoint cameraPathControlPoint4 = gameObject.AddComponent<CameraPathControlPoint>();
			cameraPathControlPoint.hideFlags = HideFlags.HideInInspector;
			cameraPathControlPoint2.hideFlags = HideFlags.HideInInspector;
			cameraPathControlPoint3.hideFlags = HideFlags.HideInInspector;
			cameraPathControlPoint4.hideFlags = HideFlags.HideInInspector;
			cameraPathControlPoint.localPosition = new Vector3(-20f, 0f, -20f);
			cameraPathControlPoint2.localPosition = new Vector3(20f, 0f, -20f);
			cameraPathControlPoint3.localPosition = new Vector3(20f, 0f, 20f);
			cameraPathControlPoint4.localPosition = new Vector3(-20f, 0f, 20f);
			cameraPathControlPoint.forwardControlPoint = new Vector3(0f, 0f, -20f);
			cameraPathControlPoint2.forwardControlPoint = new Vector3(40f, 0f, -20f);
			cameraPathControlPoint3.forwardControlPoint = new Vector3(0f, 0f, 20f);
			cameraPathControlPoint4.forwardControlPoint = new Vector3(-40f, 0f, 20f);
			AddPoint(cameraPathControlPoint);
			AddPoint(cameraPathControlPoint2);
			AddPoint(cameraPathControlPoint3);
			AddPoint(cameraPathControlPoint4);
			initialised = true;
		}
	}

	private void InitialiseLists()
	{
		if (_orientationList == null)
		{
			_orientationList = gameObject.AddComponent<CameraPathOrientationList>();
		}
		if (_fovList == null)
		{
			_fovList = gameObject.AddComponent<CameraPathFOVList>();
		}
		if (_tiltList == null)
		{
			_tiltList = gameObject.AddComponent<CameraPathTiltList>();
		}
		if (_speedList == null)
		{
			_speedList = gameObject.AddComponent<CameraPathSpeedList>();
		}
		if (_eventList == null)
		{
			_eventList = gameObject.AddComponent<CameraPathEventList>();
		}
		if (_delayList == null)
		{
			_delayList = gameObject.AddComponent<CameraPathDelayList>();
		}
		_orientationList.Init(this);
		_fovList.Init(this);
		_tiltList.Init(this);
		_speedList.Init(this);
		_eventList.Init(this);
		_delayList.Init(this);
	}
}
