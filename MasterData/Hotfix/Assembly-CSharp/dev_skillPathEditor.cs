using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class dev_skillPathEditor : MonoBehaviour
{
	public static readonly string SAVE_PATH = "/GameData/Resources/" + SkillPath.SKILL_PATH_RESOURCE_PATH;

	public float TimeLength = 1f;

	public AnimationCurve CurveSpeed;

	public Vector3 RotateBaseSpeed;

	public AnimationCurve CurveRotateX;

	public AnimationCurve CurveRotateY;

	public AnimationCurve CurveRotateZ;

	private CameraPath _path;

	private Transform _transIndicator;

	private float _simulateBegin;

	private Dictionary<float, float> _dictTimePercent = new Dictionary<float, float>();

	private Dictionary<float, Vector3> _dictTimeDegree = new Dictionary<float, Vector3>();

	public static float SIMULATE_SAMPLE_INTERVAL => SkillPath.SIMULATE_SAMPLE_INTERVAL;

	public CameraPath Path => _path;

	private void Start()
	{
		_path = GetComponent<CameraPath>();
		_transIndicator = transform.GetChild(0);
	}

	public void UpdateMe()
	{
		if (_transIndicator == null || _simulateBegin == 0f)
		{
			return;
		}
		float num = Time.realtimeSinceStartup - _simulateBegin;
		if (num < TimeLength)
		{
			float key = (float)Mathf.RoundToInt(num / SIMULATE_SAMPLE_INTERVAL) * SIMULATE_SAMPLE_INTERVAL;
			if (_dictTimePercent.ContainsKey(key) && _path != null)
			{
				float percentage = _dictTimePercent.get_Item(key);
				_transIndicator.transform.position = _path.GetPathPosition(percentage);
			}
			if (_dictTimeDegree.ContainsKey(key))
			{
				_transIndicator.transform.eulerAngles = _dictTimeDegree.get_Item(key);
			}
		}
		else
		{
			_simulateBegin = 0f;
			if (_path != null)
			{
				_transIndicator.transform.position = _path.GetPathPosition(1f);
			}
		}
	}

	public void Simulate()
	{
		if (!(_transIndicator == null))
		{
			_simulateBegin = Time.realtimeSinceStartup;
			_transIndicator.transform.position = Vector3.zero;
			_transIndicator.transform.rotation = Quaternion.identity;
			SkillPath.CalculatePathSpeedParameter(_dictTimePercent, TimeLength, _path.pathLength, CurveSpeed);
			SkillPath.CalculateRotateSpeedParameter(_dictTimeDegree, TimeLength, CurveRotateX, CurveRotateY, CurveRotateZ, RotateBaseSpeed);
		}
	}
}
