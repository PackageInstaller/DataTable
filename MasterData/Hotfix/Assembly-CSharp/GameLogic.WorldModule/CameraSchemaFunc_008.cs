using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

namespace GameLogic.WorldModule;

public class CameraSchemaFunc_008 : CameraSchemaFunc
{
	private string _targetAlias = string.Empty;

	private float _maxCharFov = 20f;

	private Character[] _targets = new Character[2];

	private float _offsetVelocityX;

	private float _offsetVelocityZ;

	private float _lastMeDisToScrCenter = float.NegativeInfinity;

	private bool _camInSkillTargetLast;

	private Vector3 _camOffset;

	private bool _camInSkillTarget;

	private Vector2 _lastFreeVec = Vector2.zero;

	public override void Init(WorldCameraRouter router, CameraPath[] paths)
	{
		base.Init(router, paths);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__TargetChange>(Callback_WorldTargetChange);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__TargetChange>(Callback_WorldTargetChange);
	}

	public override void SetActive(bool active)
	{
		if (!active)
		{
			_targets[1] = null;
		}
	}

	public override void ParseParam(string extraParam)
	{
		if (!string.IsNullOrEmpty(extraParam))
		{
			string[] array = extraParam.Split(';');
			if (array.Length != 0)
			{
				_targetAlias = array[0];
			}
			if (array.Length > 1 && float.TryParse(array[1], out var result))
			{
				_maxCharFov = result;
			}
		}
	}

	public override void CalcPhase1(Transform targetTrans, ref Vector3 pos, ref Vector3 dir)
	{
		IdentifyTarget();
		Character in_targetChar = _targets[1];
		_camInSkillTarget = canInSkillTargetMode(in_targetChar);
		if (_camInSkillTarget && !_camInSkillTargetLast)
		{
			_camInSkillTarget = getCameraCenterWorldPositionOffset(MonoSingleton<GameMain>.Get().MainCamera, ref _camOffset);
		}
		_camInSkillTargetLast = _camInSkillTarget;
		if (_camInSkillTarget)
		{
			calcPhase1_skillMode(in_targetChar, ref pos);
			return;
		}
		_lastMeDisToScrCenter = float.NegativeInfinity;
		_lastFreeVec = Vector2.zero;
		calcPhase1_006Mode(targetTrans, ref pos, ref dir);
	}

	private void calcPhase1_006Mode(Transform targetTrans, ref Vector3 pos, ref Vector3 dir)
	{
		if (_targets[0] != null && _targets[1] != null)
		{
			CheckAndAimTargets(_targets, _maxCharFov, ref pos, ref dir);
		}
		else if (_targets[0] != null)
		{
			pos = _targets[0].Position;
		}
		else if (_targets[1] != null)
		{
			pos = _targets[1].Position;
		}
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

	private void IdentifyTarget()
	{
		if (!Singleton<DCombatManager>.Valid())
		{
			return;
		}
		DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(_targets[0]);
		if (validCombater == null)
		{
			return;
		}
		DCombater validCombater2 = Singleton<DCombatManager>.Get().GetValidCombater(_targets[1]);
		if (validCombater2 == null || validCombater2.InvalidOrFail || validCombater2.Cloaking)
		{
			_targets[1] = null;
		}
		DCombater skillTarget = validCombater.SkillTarget;
		if (skillTarget != null && !skillTarget.InvalidOrFail && !skillTarget.Cloaking)
		{
			if (_targetAlias == "*" || skillTarget.BindChar.Data.alias.LineSpliteContain_and(_targetAlias))
			{
				_targets[1] = skillTarget.BindChar;
			}
		}
		else if (_targets[1] == null)
		{
			Character character = FindTarget(validCombater, _targetAlias);
			if (character != null)
			{
				_targets[1] = character;
			}
		}
	}

	private void Callback_WorldTargetChange(Character target)
	{
		_targets[0] = target;
	}

	private bool canInSkillTargetMode(Character in_targetChar)
	{
		if (Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target) != null && MonoSingleton<GameMain>.Get().MainCamera != null && in_targetChar != null)
		{
			return true;
		}
		return false;
	}

	private void calcPhase1_skillMode(Character in_targetChar, ref Vector3 pos)
	{
		if (in_targetChar == null)
		{
			return;
		}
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
		Vector3 position = validCombater.BindChar.Position;
		Vector3 position2 = in_targetChar.Position;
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
