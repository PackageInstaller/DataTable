using Framework.Helper;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

namespace GameLogic.WorldModule;

public class CameraSchemaFunc_007 : CameraSchemaFunc
{
	private float _offsetVelocityX;

	private float _offsetVelocityZ;

	private float _lastMeDisToScrCenter = float.NegativeInfinity;

	private bool _camInSkillTargetLast;

	private Vector3 _camOffset;

	private bool _camInSkillTarget;

	private Vector2 _lastFreeVec = Vector2.zero;

	public override void CalcPhase1(Transform target, ref Vector3 pos, ref Vector3 dir)
	{
		_camInSkillTarget = canInSkillTargetMode();
		if (_camInSkillTarget && !_camInSkillTargetLast)
		{
			_camInSkillTarget = getCameraCenterWorldPositionOffset(MonoSingleton<GameMain>.Get().MainCamera, ref _camOffset);
		}
		_camInSkillTargetLast = _camInSkillTarget;
		if (_camInSkillTarget)
		{
			calcPhase1_skillMode(ref pos);
			return;
		}
		_lastMeDisToScrCenter = float.NegativeInfinity;
		_lastFreeVec = Vector2.zero;
		calcPhase1_003Mode(target, ref pos, ref dir);
	}

	public override void CalcPhase2(Transform target, float lag, Vector3 rotation, Vector3 offset, Vector3 pos, Vector3 dir, ref Vector3 dest, ref Quaternion rot)
	{
		if (_camInSkillTarget)
		{
			dest = pos;
		}
		else
		{
			base.CalcPhase2(target, lag, rotation, offset, pos, dir, ref dest, ref rot);
		}
	}

	public override void CalcPhase3(Transform target, ref Vector3 dest, ref Quaternion rot)
	{
		if (!_camInSkillTarget)
		{
			base.CalcPhase3(target, ref dest, ref rot);
		}
	}

	private bool canInSkillTargetMode()
	{
		DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target);
		if (Singleton<DCombatCameraManager>.Get().CameraMode == EnumCameraMode.SkillTarget && validCombater != null && validCombater.BindChar != null && validCombater.SkillTarget != null && validCombater.SkillTarget.BindChar != null && MonoSingleton<GameMain>.Get().MainCamera != null)
		{
			return true;
		}
		return false;
	}

	private void calcPhase1_003Mode(Transform target, ref Vector3 pos, ref Vector3 dir)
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

	private void calcPhase1_skillMode(ref Vector3 pos)
	{
		DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target);
		Camera mainCamera = MonoSingleton<GameMain>.Get().MainCamera;
		if (!(mainCamera != null))
		{
			return;
		}
		float num = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LEVELCAMERA_SKILL_OffsetRatioMin);
		float num2 = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LEVELCAMERA_SKILL_OffsetRatioMax);
		VecInt2 vecInt = new VecInt2((int)GUIRoot.BASE_PIXEL_X, (int)GUIRoot.BASE_PIXEL_Y_MAX);
		if (MonoSingleton<UIMgr>.Valid())
		{
			vecInt = MonoSingleton<UIMgr>.Get().GetScreenSize();
		}
		if (vecInt.x <= 0 || vecInt.y <= 0)
		{
			return;
		}
		float num3 = (float)vecInt.x * num;
		Vector2 vector = new Vector2(0.5f * (float)vecInt.x, 0.5f * (float)vecInt.y);
		Vector2 in_rectCorner = new Vector2(num2 * (float)vecInt.x, num2 * (float)vecInt.x);
		Vector2 in_rectCorner2 = new Vector2((float)vecInt.x - in_rectCorner.x, (float)vecInt.y - in_rectCorner.y);
		DCombater skillTarget = validCombater.SkillTarget;
		Vector3 position = validCombater.BindChar.Position;
		Vector3 position2 = skillTarget.BindChar.Position;
		Vector3 screenPositionFromWorldPosition = GLMisc.GetScreenPositionFromWorldPosition(mainCamera, position);
		Vector3 screenPositionFromWorldPosition2 = GLMisc.GetScreenPositionFromWorldPosition(mainCamera, position2);
		Vector2 vector2 = screenPositionFromWorldPosition;
		Vector2 vector3 = screenPositionFromWorldPosition2;
		float num4 = Vector2.Distance(vector2, vector);
		bool flag = num4 <= num3;
		bool flag2 = GLMisc.IsPointInRect(vector3, in_rectCorner, in_rectCorner2);
		if (flag && flag2)
		{
			_lastMeDisToScrCenter = float.NegativeInfinity;
			if (num4 <= num3 * 0.9f)
			{
				_lastFreeVec = vector - vector2;
			}
			pos = mainCamera.transform.position;
			return;
		}
		Vector2 vector4 = vector2 + (vector3 - vector2).normalized * num3;
		if (_lastFreeVec != Vector2.zero)
		{
			vector4 = vector2 + _lastFreeVec.normalized * num3;
		}
		if (!vector4.AlmostSame(vector))
		{
			Vector3 position3 = new Vector3(vector4.x, vector4.y, Mathf.Lerp(screenPositionFromWorldPosition.z, screenPositionFromWorldPosition2.z, Vector2.Distance(vector4, vector2) / Vector2.Distance(vector3, vector2)));
			Vector3 vector5 = mainCamera.ScreenToWorldPoint(position3) + _camOffset;
			pos = vector5;
			_lastMeDisToScrCenter.AlmostSame(float.NegativeInfinity);
			_lastMeDisToScrCenter = num4;
		}
	}

	private bool getCameraCenterWorldPositionOffset(Camera in_cam, ref Vector3 out_offset)
	{
		if (in_cam != null)
		{
			Ray ray = in_cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
			new Plane(Vector3.up, Vector3.zero).Raycast(ray, out var enter);
			out_offset = in_cam.transform.position - ray.GetPoint(enter);
			return true;
		}
		return false;
	}
}
