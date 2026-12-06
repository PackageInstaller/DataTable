using System.Collections.Generic;
using Framework.Helper;
using Framework.Resource;
using UnityEngine;

public class SkillPath : MonoBehaviour
{
	public static readonly string SKILL_PATH_RESOURCE_PATH = "SkillPath/";

	public static readonly float SIMULATE_SAMPLE_INTERVAL = 0.01f;

	public string SkillPathAsset = string.Empty;

	private float _timeLength;

	private AnimationCurve _curveSpeed;

	private Vector3 _rotateBaseSpeed;

	private AnimationCurve _curveRotateX;

	private AnimationCurve _curveRotateY;

	private AnimationCurve _curveRotateZ;

	private float _pathLength;

	private bool inited;

	private SkillPathData _spd;

	private Dictionary<float, float> _dictTimePercent = new Dictionary<float, float>();

	private Dictionary<float, Vector3> _dictTimeDegree = new Dictionary<float, Vector3>();

	private float _simulateBegin = -1f;

	private bool _isBulletCarrier;

	private Vector3 _oriLocalPos;

	private void Awake()
	{
		_oriLocalPos = transform.localPosition;
	}

	private void OnEnable()
	{
		init();
		if (!(_spd == null))
		{
			_simulateBegin = 0f;
		}
	}

	private void OnDisable()
	{
		if (!(_spd == null))
		{
			_simulateBegin = -1f;
			transform.localPosition = _oriLocalPos;
		}
	}

	public void Tick(float deltaTime)
	{
		if (_spd == null || _simulateBegin == -1f)
		{
			return;
		}
		_simulateBegin += deltaTime;
		float simulateBegin = _simulateBegin;
		if (simulateBegin < _timeLength)
		{
			float key = (float)Mathf.RoundToInt(simulateBegin / SIMULATE_SAMPLE_INTERVAL) * SIMULATE_SAMPLE_INTERVAL;
			if (_dictTimePercent.ContainsKey(key))
			{
				float percentage = _dictTimePercent.get_Item(key);
				Vector3 pathPosition = _spd.GetPathPosition(percentage, transform.localPosition);
				if (_isBulletCarrier)
				{
					Vector3 position = transform.position;
					Vector3 vector = transform.TransformPoint(pathPosition);
					int num = DCombatBulletSkill.SCENE_BLOCK_MASK_SCENE_AND_TERRAIN;
					if (gameObject.layer == 26)
					{
						num ^= 0x1000000;
					}
					if (Physics.Raycast(position, (vector - position).normalized, out var hitInfo, Vector3.Distance(position, vector), num))
					{
						transform.localPosition = transform.InverseTransformPoint(hitInfo.point);
					}
					else
					{
						transform.localPosition = pathPosition;
					}
				}
				else
				{
					transform.localPosition = pathPosition;
				}
			}
			if (_dictTimeDegree.ContainsKey(key))
			{
				transform.localEulerAngles = _dictTimeDegree.get_Item(key);
			}
		}
		else
		{
			_simulateBegin = 0f;
			transform.localPosition = _spd.GetPathPosition(1f, transform.localPosition);
		}
	}

	public void SetAsBulletCarrier()
	{
		_isBulletCarrier = true;
	}

	private void init()
	{
		if (inited)
		{
			return;
		}
		inited = true;
		string path = SKILL_PATH_RESOURCE_PATH + SkillPathAsset;
		_spd = Singleton<AssetsManager>.Get().Load<SkillPathData>(path);
		if (!(_spd == null))
		{
			if (_spd.TimeLength <= 0f)
			{
				_spd = null;
				return;
			}
			_timeLength = _spd.TimeLength;
			_curveSpeed = _spd.CurveSpeed;
			_rotateBaseSpeed = _spd.RotateBaseSpeed;
			_curveRotateX = _spd.CurveRotateX;
			_curveRotateY = _spd.CurveRotateY;
			_curveRotateZ = _spd.CurveRotateZ;
			_pathLength = _spd.PathLength;
			CalculatePathSpeedParameter(_dictTimePercent, _timeLength, _pathLength, _curveSpeed);
			CalculateRotateSpeedParameter(_dictTimeDegree, _timeLength, _curveRotateX, _curveRotateY, _curveRotateZ, _rotateBaseSpeed);
			_simulateBegin = 0f;
		}
	}

	public static void CalculatePathSpeedParameter(Dictionary<float, float> mo_dict, float in_dataTimeLength, float in_dataPathLength, AnimationCurve in_curve)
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

	public static void CalculateRotateSpeedParameter(Dictionary<float, Vector3> mo_dict, float in_dataTimeLength, AnimationCurve in_curveX, AnimationCurve in_curveY, AnimationCurve in_curveZ, Vector3 in_rotateBaseSpeed)
	{
		if (mo_dict == null || in_dataTimeLength <= 0f || in_curveX == null || in_curveY == null || in_curveZ == null)
		{
			return;
		}
		mo_dict.Clear();
		if (!(in_dataTimeLength <= 0f))
		{
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			for (int i = 0; (float)i < in_dataTimeLength / SIMULATE_SAMPLE_INTERVAL; i++)
			{
				float in_time = (float)i * SIMULATE_SAMPLE_INTERVAL;
				float num4 = (float)(i + 1) * SIMULATE_SAMPLE_INTERVAL;
				num = getRotate(in_curveX, in_time, num4, num, in_rotateBaseSpeed.x);
				num2 = getRotate(in_curveY, in_time, num4, num2, in_rotateBaseSpeed.y);
				num3 = getRotate(in_curveZ, in_time, num4, num3, in_rotateBaseSpeed.z);
				mo_dict.Add(num4, new Vector3(num, num2, num3));
			}
		}
	}

	private static float getRotate(AnimationCurve in_curve, float in_time1, float in_time2, float in_lastValue, float in_scale)
	{
		float num = in_lastValue;
		if (in_curve != null && in_curve.length > 0)
		{
			float num2 = in_curve.Evaluate(in_time1) * in_scale;
			float num3 = in_curve.Evaluate(in_time2) * in_scale;
			float num4 = (num2 + num3) / 2f * SIMULATE_SAMPLE_INTERVAL;
			num += num4;
			if (num > 360f)
			{
				num -= 360f;
			}
			else if (num < -360f)
			{
				num += 360f;
			}
		}
		return num;
	}
}
