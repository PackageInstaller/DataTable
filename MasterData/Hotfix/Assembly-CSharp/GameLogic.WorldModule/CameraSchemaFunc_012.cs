using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.WorldModule;

public class CameraSchemaFunc_012 : CameraSchemaFunc
{
	private float _rectUp = 300f;

	private float _rectDown = 150f;

	private float _rectLeft = 150f;

	private float _rectRight = 150f;

	private Vector2 _screenRectMax = new Vector2(GUIRoot.BASE_PIXEL_X, GUIRoot.BASE_PIXEL_Y_MAX);

	private bool _enable012 = true;

	private DCombater _me;

	private DCombater _myTarget;

	private bool _lastIsLongPress;

	private List<Vector2> _listIntersect = new List<Vector2>();

	public override void Init(WorldCameraRouter router, CameraPath[] paths)
	{
		base.Init(router, paths);
		if (MonoSingleton<RenderMgr>.Valid())
		{
			_screenRectMax = new Vector2(MonoSingleton<RenderMgr>.Get().WidthMainRT, MonoSingleton<RenderMgr>.Get().HeightMainRT);
		}
		List<int> list = GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_CAMERA_012_OFFSET).ParseIntFromStr_noCache();
		if (list.Count > 0)
		{
			_rectUp = list.get_Item(0);
		}
		if (list.Count > 1)
		{
			_rectDown = list.get_Item(1);
		}
		if (list.Count > 2)
		{
			_rectLeft = list.get_Item(2);
		}
		if (list.Count > 3)
		{
			_rectRight = list.get_Item(3);
		}
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraSchemaChange_012Enable>(sig_World__CameraSchemaChange_012Enable);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraSchemaChange_012Enable>(sig_World__CameraSchemaChange_012Enable);
	}

	public override void CalcPhase1(Transform target, ref Vector3 pos, ref Vector3 dir)
	{
		bool flag = false;
		DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target);
		if (validCombater != null && validCombater.CurState != null && validCombater.CurState is DCombaterStateAttack { AttackType: 10 })
		{
			flag = true;
		}
		if (_lastIsLongPress != flag)
		{
			if (flag)
			{
				Singleton<SignalManager>.Get().Find<Signal_World__CameraRouterChange_lag>()?.Invoke(GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_CAMERA_012_LONG_PRESS_LAG).ToFloat10000());
			}
			else
			{
				Singleton<SignalManager>.Get().Find<Signal_World__CameraRouterChange_lagRestore>()?.Invoke();
			}
		}
		_lastIsLongPress = flag;
		checkSkillModeCamera();
		calcPhase1_003(target, ref pos, ref dir);
	}

	public override void CalcPhase2(Transform target, float lag, Vector3 rotation, Vector3 offset, Vector3 pos, Vector3 dir, ref Vector3 dest, ref Quaternion rot)
	{
		if (_me != null)
		{
			float num = 0.5f;
			Camera mainCamera = MonoSingleton<GameMain>.Get().MainCamera;
			Vector3 in_camPositionCalculate = dest;
			Quaternion in_camRotationCalculate = rot;
			Vector3 screenPositionFromWorldPosition = GLMisc.GetScreenPositionFromWorldPosition(_me.BindChar.Position, mainCamera, in_camPositionCalculate, in_camRotationCalculate);
			Vector3 vector = GLMisc.GetScreenPositionFromWorldPosition(_myTarget.BindChar.Position, mainCamera, in_camPositionCalculate, in_camRotationCalculate);
			if (GLMisc.IsPointInRect(screenPositionFromWorldPosition, Vector2.zero, _screenRectMax))
			{
				if (!GLMisc.IsPointInRect(vector, Vector2.zero, _screenRectMax))
				{
					_listIntersect.Clear();
					if (GLMisc.LineSegementRectIntersect(screenPositionFromWorldPosition, vector, Vector2.zero, _screenRectMax, _listIntersect) && _listIntersect.Count == 1)
					{
						vector = _listIntersect.get_Item(0);
					}
				}
				Vector2 vector2 = new Vector2(screenPositionFromWorldPosition.x, screenPositionFromWorldPosition.y);
				Vector2 vector3 = new Vector2(vector.x, vector.y);
				Vector2 b = vector2 + (vector3 - vector2).normalized * Vector2.Distance(vector2, vector3) * num;
				Vector2 in_rectCorner = new Vector2(b.x + _rectRight, b.y + _rectUp);
				Vector2 in_rectCorner2 = new Vector2(b.x - _rectLeft, b.y - _rectDown);
				if (!GLMisc.IsPointInRect(vector2, in_rectCorner, in_rectCorner2))
				{
					_listIntersect.Clear();
					if (GLMisc.LineSegementRectIntersect(vector2, vector3, in_rectCorner, in_rectCorner2, _listIntersect) && _listIntersect.Count > 0)
					{
						float num2 = float.MaxValue;
						for (int i = 0; i < _listIntersect.Count; i++)
						{
							num2 = Mathf.Min(Vector2.Distance(vector2, _listIntersect.get_Item(i)), num2);
						}
						num = (Vector2.Distance(vector2, b) - num2) / Vector2.Distance(vector2, vector3);
					}
				}
				pos = _me.BindChar.Position + (_myTarget.BindChar.Position - _me.BindChar.Position).normalized * Vector3.Distance(_me.BindChar.Position, _myTarget.BindChar.Position) * num;
			}
		}
		base.CalcPhase2(target, lag, rotation, offset, pos, dir, ref dest, ref rot);
	}

	private void checkSkillModeCamera()
	{
		_me = null;
		_myTarget = null;
		if (_enable012)
		{
			DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target);
			if (validCombater != null && validCombater.BindChar != null && MonoSingleton<DCombatFramePlayer>.Valid() && MonoSingleton<DCombatFramePlayer>.Get().MarkTarget != null && MonoSingleton<DCombatFramePlayer>.Get().MarkTarget.BindChar != null && validCombater.CurState != null && validCombater.CurState is DCombaterStateAttack dCombaterStateAttack && MonoSingleton<GameMain>.Valid() && MonoSingleton<GameMain>.Get().MainCamera != null && (dCombaterStateAttack.AttackType == 5 || dCombaterStateAttack.AttackType == 0 || dCombaterStateAttack.AttackType == 1))
			{
				_me = validCombater;
				_myTarget = MonoSingleton<DCombatFramePlayer>.Get().MarkTarget;
			}
		}
	}

	private void calcPhase1_003(Transform target, ref Vector3 pos, ref Vector3 dir)
	{
		if (_states.Count == 0)
		{
			return;
		}
		Vector3 position = target.position;
		for (int i = 0; i < _states.Count; i++)
		{
			State state = _states.get_Item(i);
			state.NearestPercent = state.Path.GetNearestPoint(position, ignoreNormalisation: false, 3);
			state.NearestPoint = state.Path.GetPathPosition(state.NearestPercent, ignoreNormalisation: false);
			state.NearestPointDir = state.Path.GetPathDirection(state.NearestPercent).normalized;
			state.DistanceToTarget = (state.NearestPoint - position).sqrMagnitude;
		}
		_states.Sort((State l, State r) => (!(l.DistanceToTarget - r.DistanceToTarget < 0f)) ? 1 : (-1));
		pos = _states.get_Item(0).NearestPoint;
		dir = _states.get_Item(0).NearestPointDir;
		if (_states.Count >= 2)
		{
			Vector3 lhs = _states.get_Item(0).NearestPoint - position;
			Vector3 rhs = _states.get_Item(1).NearestPoint - position;
			lhs.y = (rhs.y = 0f);
			if (Vector3.Dot(lhs, rhs) < 0f)
			{
				float magnitude = lhs.magnitude;
				float magnitude2 = rhs.magnitude;
				float num = magnitude / (magnitude + magnitude2);
				pos = pos * (1f - num) + _states.get_Item(1).NearestPoint * num;
				dir = dir * (1f - num) + _states.get_Item(1).NearestPointDir * num;
			}
		}
		pos.x = position.x;
		pos.z = position.z;
	}

	private void sig_World__CameraSchemaChange_012Enable(bool in_enable)
	{
		_enable012 = in_enable;
	}
}
