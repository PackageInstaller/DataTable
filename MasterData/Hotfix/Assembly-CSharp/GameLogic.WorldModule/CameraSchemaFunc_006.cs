using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.WorldModule;

public class CameraSchemaFunc_006 : CameraSchemaFunc
{
	private string _targetAlias = string.Empty;

	private float _maxCharFov = 20f;

	private float maxRotate = 6f;

	private float immediateRotate = 180f;

	private Character[] _targets = new Character[2];

	public override void Init(WorldCameraRouter router, CameraPath[] paths)
	{
		base.Init(router, paths);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__TargetChange>(Callback_WorldTargetChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__RemoveCombaterFromTarget>(Callback_RemoveCombaterFromTarget);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__TargetChange>(Callback_WorldTargetChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__RemoveCombaterFromTarget>(Callback_RemoveCombaterFromTarget);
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
			if (array.Length > 2)
			{
				float.TryParse(array[2], out maxRotate);
			}
			if (array.Length > 3)
			{
				float.TryParse(array[3], out immediateRotate);
			}
		}
	}

	public override void CalcPhase1(Transform targetTrans, ref Vector3 pos, ref Vector3 dir)
	{
		IdentifyTarget();
		if (_targets[0] != null && _targets[1] != null)
		{
			Vector3 to = _targets[1].Position - _targets[0].Position;
			to.y = 0f;
			dir.y = 0f;
			float num = Vector3.SignedAngle(dir, to, Vector3.up);
			if (Mathf.Abs(num) > _maxCharFov)
			{
				num -= ((num > 0f) ? _maxCharFov : (0f - _maxCharFov));
				if (Mathf.Abs(num) > immediateRotate)
				{
					Singleton<SignalManager>.Get().Find<Signal_World__SetPositionImmediate>()?.Invoke();
				}
				else
				{
					num = Mathf.Clamp(num, 0f - maxRotate, maxRotate);
				}
				dir = Quaternion.AngleAxis(num, Vector3.up) * dir;
			}
			pos = _targets[0].Position;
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
		if (skillTarget != null && !skillTarget.InvalidOrFail && !skillTarget.Cloaking && (_targetAlias == "*" || skillTarget.BindChar.Data.alias.LineSpliteContain_or(_targetAlias, '|')))
		{
			_targets[1] = skillTarget.BindChar;
		}
		if (!(_targets[1] == null) || string.IsNullOrEmpty(_targetAlias))
		{
			return;
		}
		string[] array = _targetAlias.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			Character character = FindTarget(validCombater, array[i]);
			if (character != null)
			{
				_targets[1] = character;
				break;
			}
		}
	}

	private void Callback_WorldTargetChange(Character target)
	{
		_targets[0] = target;
	}

	private void Callback_RemoveCombaterFromTarget(DCombater combater)
	{
		if (combater != null && combater.BindChar != null && _targets[1] == combater.BindChar)
		{
			_targets[1] = null;
		}
	}
}
