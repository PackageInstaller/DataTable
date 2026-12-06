using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

public class CombatGuideArrow : MonoBehaviour
{
	public static readonly string NAME_DEST_MARKER = "Task_end_Marker";

	public static readonly int MAX_FIND_DEST_MARKER_COUNT = 1000;

	public Transform uTrans_circle;

	public Transform uTrans_arrow;

	private List<Transform> _listEndMarker = new List<Transform>();

	private List<Vector3> _listPoint = new List<Vector3>();

	private Transform _transDest;

	private float _lastNotShowTime;

	private float _arrowVelocity;

	private int _notFoundDestCounter;

	private bool _inLevel;

	private void Awake()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_World__LoadEnd>(sig_World__LoadEnd);
		Singleton<SignalManager>.Get().Subscribe<Signal_Dungeon__EndConditionResult>(sig_Dungeon__EndConditionResult);
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__LoadEnd>(sig_World__LoadEnd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Dungeon__EndConditionResult>(sig_Dungeon__EndConditionResult);
	}

	private void Update()
	{
		if (!_inLevel)
		{
			setEnable(in_enable: false);
			return;
		}
		if (Singleton<DCombatCameraManager>.Get().CameraModeFightStatus)
		{
			setEnable(in_enable: false);
			return;
		}
		Character target = Singleton<CharacterManager>.Get().Target;
		if (target == null)
		{
			setEnable(in_enable: false);
			return;
		}
		if (_transDest == null)
		{
			if (_notFoundDestCounter++ < MAX_FIND_DEST_MARKER_COUNT && GLMisc.IsTimeIntervalOk_careAboutKey("CombatGuideLine_findTarget"))
			{
				for (int i = 0; i < _listEndMarker.Count; i++)
				{
					if (_listEndMarker.get_Item(i) != null && _listEndMarker.get_Item(i).gameObject.activeSelf)
					{
						_transDest = _listEndMarker.get_Item(i);
						break;
					}
				}
			}
		}
		else if (!_transDest.gameObject.activeSelf)
		{
			_transDest = null;
			return;
		}
		if (_transDest == null)
		{
			setEnable(in_enable: false);
			return;
		}
		transform.position = target.Position;
		if (GLMisc.FindNavCorner(target.Position, _transDest.position, _listPoint) && _listPoint.Count > 0)
		{
			transform.rotation = Quaternion.LookRotation(_listPoint.get_Item(0) - transform.position);
			transform.eulerAngles = new Vector3(0f, transform.eulerAngles.y, 0f);
			setEnable(in_enable: true);
		}
		else
		{
			setEnable(in_enable: false);
		}
		if (uTrans_circle.gameObject.activeSelf)
		{
			float target2 = 0.3f;
			float num = Mathf.SmoothDamp(uTrans_arrow.localPosition.y, target2, ref _arrowVelocity, 1f);
			GLMisc.SetLocalY(uTrans_arrow, num);
			if (num > 0.2f)
			{
				GLMisc.SetLocalY(uTrans_arrow, 0f);
				_arrowVelocity = 0f;
			}
		}
	}

	private void setEnable(bool in_enable)
	{
		if (uTrans_circle.gameObject.activeSelf != in_enable)
		{
			if (in_enable && Time.realtimeSinceStartup - _lastNotShowTime > CombatGuideLine.SHOW_DELAY)
			{
				uTrans_circle.gameObject.SetActive(value: true);
				GLMisc.SetLocalY(uTrans_arrow, 0f);
				_arrowVelocity = 0f;
			}
			else
			{
				uTrans_circle.gameObject.SetActive(value: false);
			}
		}
		if (!in_enable)
		{
			_lastNotShowTime = Time.realtimeSinceStartup;
		}
	}

	private void sig_World__LoadEnd(int id, WorldSceneMgr.WorldSceneInitParam initParam)
	{
		_inLevel = true;
		_listEndMarker.Clear();
		if (!MonoSingleton<WorldSceneMgr>.Valid() || !(MonoSingleton<WorldSceneMgr>.Get().CurrentWorldMarkerArray != null))
		{
			return;
		}
		WorldMarkerArray currentWorldMarkerArray = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldMarkerArray;
		if (!(currentWorldMarkerArray != null))
		{
			return;
		}
		string[] allKey = currentWorldMarkerArray.GetAllKey();
		if (allKey == null)
		{
			return;
		}
		foreach (string text in allKey)
		{
			if (!text.IsNullOrEmpty() && text.Contains(NAME_DEST_MARKER))
			{
				WorldMarker worldMarker = currentWorldMarkerArray[text];
				if (worldMarker != null && worldMarker.CachedTrans != null)
				{
					_listEndMarker.Add(worldMarker.CachedTrans);
				}
			}
		}
	}

	private void sig_Dungeon__EndConditionResult(bool win, int conditionFlag)
	{
		_inLevel = false;
	}
}
