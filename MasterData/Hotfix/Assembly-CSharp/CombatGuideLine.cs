using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

public class CombatGuideLine : MonoBehaviour
{
	public static readonly float SHOW_DELAY = 0.5f;

	private static readonly float _MAX_GUIDE_EFFECT_LENGTH = 18f;

	public LineRenderer uLine;

	private Transform _transDest;

	private List<Vector3> _listPoint = new List<Vector3>();

	private List<Vector3> _listPointLocal = new List<Vector3>();

	private float _lastNotShowTime;

	private int _notFoundDestCounter;

	private void Update()
	{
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
		if (_transDest == null && _notFoundDestCounter++ < CombatGuideArrow.MAX_FIND_DEST_MARKER_COUNT && GLMisc.IsTimeIntervalOk_careAboutKey("CombatGuideLine_findTarget") && MonoSingleton<WorldSceneMgr>.Valid() && MonoSingleton<WorldSceneMgr>.Get().CurrentWorldMarkerArray != null)
		{
			WorldMarker worldMarker = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldMarkerArray[CombatGuideArrow.NAME_DEST_MARKER];
			if (worldMarker != null)
			{
				_transDest = worldMarker.CachedTrans;
			}
		}
		if (_transDest == null)
		{
			setEnable(in_enable: false);
			return;
		}
		if (GLMisc.FindNavCorner(target.Position, _transDest.position, _listPoint) && _listPoint.Count > 0)
		{
			_listPointLocal.Clear();
			_listPointLocal.Add(Vector3.zero);
			float num = 0f;
			for (int i = 0; i < _listPoint.Count; i++)
			{
				Vector3 vector = _listPoint.get_Item(i) - uLine.transform.position;
				vector.y = 0f;
				float num2 = Vector3.Distance(_listPointLocal.get_Item(_listPointLocal.Count - 1), vector);
				if (num + num2 > _MAX_GUIDE_EFFECT_LENGTH)
				{
					float num3 = _MAX_GUIDE_EFFECT_LENGTH - num;
					vector = _listPointLocal.get_Item(_listPointLocal.Count - 1) + (vector - _listPointLocal.get_Item(_listPointLocal.Count - 1)).normalized * num3;
					_listPointLocal.Add(vector);
					break;
				}
				_listPointLocal.Add(vector);
				num += num2;
			}
			uLine.positionCount = _listPointLocal.Count;
			for (int j = 0; j < uLine.positionCount; j++)
			{
				uLine.SetPosition(j, _listPointLocal.get_Item(j));
			}
			setEnable(in_enable: true);
		}
		else
		{
			uLine.positionCount = 0;
			setEnable(in_enable: false);
		}
		uLine.transform.position = new Vector3(target.Position.x, 0.1f, target.Position.z);
	}

	private void setEnable(bool in_enable)
	{
		if (uLine.enabled != in_enable)
		{
			if (in_enable && Time.realtimeSinceStartup - _lastNotShowTime > SHOW_DELAY)
			{
				uLine.enabled = true;
			}
			else
			{
				uLine.enabled = false;
			}
		}
		if (!in_enable)
		{
			_lastNotShowTime = Time.realtimeSinceStartup;
		}
	}
}
