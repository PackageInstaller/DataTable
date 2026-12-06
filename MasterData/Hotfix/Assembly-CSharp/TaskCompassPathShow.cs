using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.CharacterModule;
using GameLogic.Helper;
using GameLogic.UI;
using Pathfinding;
using UnityEngine;

public class TaskCompassPathShow : MonoBehaviour
{
	private float _INTERVAL_EFFECT_CHECK_TIME = 1.3f;

	private float _INTERVAL_EFFECT_PLAY_TIME = 0.15f;

	private float _DISTANCE_BETWEEN_EFFECT = 1.8f;

	private int _MAX_EFFECT_PER_CHECK = 15;

	private string _NAME_EFFECT = "Prefab/Effect/effect_guide_yinlu";

	public TaskCompassSegment uiSegmentBase;

	public Transform uiTrans_addTo;

	private Seeker _seeker;

	private List<Vector3> _pathPoint = new List<Vector3>();

	private bool _refreshPath;

	private float _lastEffectPlayTime;

	private List<Vector7> _listEffectPlayRequest = new List<Vector7>();

	private GameObject _nowTraceMarker;

	private Vector3 _autoMoveLastPosition = Vector3.zero;

	private NNConstraint _defaultNNC = new NNConstraint();

	private void Update()
	{
		if (!MonoSingleton<UIMgr>.Valid() || _nowTraceMarker == null)
		{
			return;
		}
		GLMisc.SetActive(uiTrans_addTo.gameObject, in_enable: true);
		if (_seeker == null)
		{
			_seeker = gameObject.SafeAddComponent<Seeker>();
			gameObject.SafeAddComponent<FunnelModifier>().unwrap = false;
			SimpleSmoothModifier simpleSmoothModifier = gameObject.SafeAddComponent<SimpleSmoothModifier>();
			if (simpleSmoothModifier != null)
			{
				simpleSmoothModifier.maxSegmentLength = 1f;
				simpleSmoothModifier.iterations = 0;
			}
			RadiusModifier radiusModifier = gameObject.SafeAddComponent<RadiusModifier>();
			if (radiusModifier != null)
			{
				radiusModifier.radius = 1f;
				radiusModifier.detail = 10f;
			}
		}
		Character target = Singleton<CharacterManager>.Get().Target;
		if (!(target == null))
		{
			Vector3 position = target.Position;
			Vector3 position2 = _nowTraceMarker.transform.position;
			Vector3.Distance(position, position2);
			if (MonoSingleton<AstarPathMgr>.Valid() && MonoSingleton<AstarPathMgr>.Get().NowGraph != null && !MonoSingleton<AstarPathMgr>.Get().NowGraph.Linecast(position, position2) && MonoSingleton<AstarPathMgr>.Get().NowGraph.PointOnNavmesh(position, _defaultNNC) != null)
			{
				processNewPathPoints(position, position2);
			}
			else
			{
				_seeker.StartPath(position, position2, onPathComplete);
			}
			if (_refreshPath)
			{
				_refreshPath = false;
			}
			refreshPathEffectShow();
			updateEffectPlay();
			_ = _pathPoint.Count;
			_ = 0;
		}
	}

	private void onPathComplete(Path in_p)
	{
		if (in_p != null && in_p.vectorPath != null)
		{
			processNewPathPoints(in_p.vectorPath);
		}
	}

	private void processNewPathPoints(List<Vector3> in_points)
	{
		if (in_points == null)
		{
			return;
		}
		bool flag = false;
		if (in_points.Count == _pathPoint.Count)
		{
			flag = true;
			for (int i = 0; i < _pathPoint.Count; i++)
			{
				if (Mathf.Abs(in_points.get_Item(i).x - _pathPoint.get_Item(i).x) > float.Epsilon || Mathf.Abs(in_points.get_Item(i).y - _pathPoint.get_Item(i).y) > float.Epsilon || Mathf.Abs(in_points.get_Item(i).z - _pathPoint.get_Item(i).z) > float.Epsilon)
				{
					flag = false;
					break;
				}
			}
		}
		if (!flag)
		{
			_refreshPath = true;
			_pathPoint.Clear();
			for (int j = 0; j < in_points.Count; j++)
			{
				_pathPoint.Add(in_points.get_Item(j));
			}
		}
	}

	private void processNewPathPoints(Vector3 in_point1, Vector3 in_point2)
	{
		bool flag = false;
		if (2 == _pathPoint.Count)
		{
			flag = true;
			for (int i = 0; i < _pathPoint.Count; i++)
			{
				Vector3 vector = ((i == 0) ? in_point1 : in_point2);
				if (Mathf.Abs(vector.x - _pathPoint.get_Item(i).x) > float.Epsilon || Mathf.Abs(vector.y - _pathPoint.get_Item(i).y) > float.Epsilon || Mathf.Abs(vector.z - _pathPoint.get_Item(i).z) > float.Epsilon)
				{
					flag = false;
					break;
				}
			}
		}
		if (!flag)
		{
			_refreshPath = true;
			_pathPoint.Clear();
			_pathPoint.Add(in_point1);
			_pathPoint.Add(in_point2);
		}
	}

	private void refreshPathEffectShow()
	{
		if (_pathPoint.Count <= 1 || Time.realtimeSinceStartup - _lastEffectPlayTime < _INTERVAL_EFFECT_CHECK_TIME)
		{
			return;
		}
		_lastEffectPlayTime = Time.realtimeSinceStartup;
		int num = 0;
		float num2 = _DISTANCE_BETWEEN_EFFECT / 4f;
		for (int i = 0; i < _pathPoint.Count - 1; i++)
		{
			Vector3 vector = _pathPoint.get_Item(i);
			Vector3 vector2 = _pathPoint.get_Item(i + 1);
			if (num >= _MAX_EFFECT_PER_CHECK || num2 < 0f)
			{
				break;
			}
			float num3 = Vector3.Distance(vector, vector2);
			if (num3 >= num2)
			{
				Vector3 vector3 = vector2 - vector;
				vector3.Normalize();
				Vector3 vector4 = vector;
				while (num < _MAX_EFFECT_PER_CHECK)
				{
					Vector3 vector5 = vector3 * num2;
					vector5 += vector4;
					float in_ = Time.realtimeSinceStartup + (float)num++ * _INTERVAL_EFFECT_PLAY_TIME;
					_listEffectPlayRequest.Add(new Vector7(vector5.x, vector5.y, vector5.z, vector3.x, vector3.y, vector3.z, in_));
					num3 -= num2;
					num2 = _DISTANCE_BETWEEN_EFFECT;
					if (num3 < num2)
					{
						num2 -= num3;
						break;
					}
					vector4 = vector5;
				}
			}
			else
			{
				num2 -= num3;
			}
		}
	}

	private void updateEffectPlay()
	{
		if (_listEffectPlayRequest.Count == 0 || !MonoSingleton<EffectMgr>.Valid())
		{
			return;
		}
		for (int i = 0; i < _listEffectPlayRequest.Count; i++)
		{
			Vector7 vector = _listEffectPlayRequest.get_Item(i);
			if (!(Time.realtimeSinceStartup > vector.v7))
			{
				continue;
			}
			_listEffectPlayRequest.RemoveAt(i);
			if (!(Time.realtimeSinceStartup - vector.v7 > _INTERVAL_EFFECT_CHECK_TIME))
			{
				CommonEffect commonEffect = MonoSingleton<EffectMgr>.Get().PlayEffect(_NAME_EFFECT, null);
				if (commonEffect != null)
				{
					commonEffect.CanRecycle = true;
					Vector3 vector2 = new Vector3(vector.v1, vector.v2, vector.v3);
					commonEffect.transform.position = vector2;
					Vector3 vector3 = new Vector3(vector.v4, vector.v5, vector.v6);
					commonEffect.transform.LookAt(vector2 + vector3);
				}
			}
			break;
		}
	}

	private bool IsNowAtTaskDestWorld()
	{
		return false;
	}
}
