using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.WorldModule;

public class CameraSchemaFunc_009 : CameraSchemaFunc
{
	private Character[] _targets = new Character[2];

	private string _targetAlias = string.Empty;

	private float _p1;

	private float _p2;

	private float _p3;

	private float _p4;

	private float _p5;

	private float _p6;

	private float _p7;

	private bool _aligned;

	private float _lastLockDis;

	private float _alignAngleOffset;

	private float _over;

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
			if (array.Length > 1)
			{
				float.TryParse(array[1], out _p1);
			}
			if (array.Length > 2)
			{
				float.TryParse(array[2], out _p2);
			}
			if (array.Length > 3)
			{
				float.TryParse(array[3], out _p3);
			}
			if (array.Length > 4)
			{
				float.TryParse(array[4], out _p4);
			}
			if (array.Length > 5)
			{
				float.TryParse(array[5], out _p5);
			}
			if (array.Length > 6)
			{
				float.TryParse(array[6], out _p6);
			}
			if (array.Length > 7)
			{
				float.TryParse(array[7], out _p7);
			}
			_over = _p1;
		}
	}

	public override void CalcPhase1(Transform targetTrans, ref Vector3 pos, ref Vector3 dir)
	{
		IdentifyTarget();
		if (_targets[0] != null && _targets[1] != null)
		{
			AimTarget(ref pos, ref dir);
		}
		else if (!(_targets[0] != null))
		{
			_ = _targets[1] != null;
		}
	}

	private void AimTarget(ref Vector3 pos, ref Vector3 dir)
	{
		Camera mainCamera = MonoSingleton<GameMain>.Get().MainCamera;
		float p = _p2;
		float p2 = _p3;
		float p3 = _p4;
		float p4 = _p5;
		float p5 = _p6;
		float p6 = _p6;
		Character character = _targets[0];
		Character obj = _targets[1];
		Vector3 position = character.Position;
		Vector3 position2 = obj.Position;
		Vector3 position3 = mainCamera.transform.position;
		position.y = 0f;
		position2.y = 0f;
		position3.y = 0f;
		Vector3 forward = mainCamera.transform.forward;
		forward.y = 0f;
		float num = Vector3.Dot(forward, position - position3);
		float num2 = Vector3.Dot(forward, position2 - position3);
		float num3 = Vector3.SignedAngle(position3 - position2, position - position2, Vector3.up);
		float num4 = Mathf.Clamp(Vector3.Distance(position2, position), p3, p4);
		float num5 = Mathf.Lerp(p6, p5, (num4 - p3) / (p4 - p3));
		bool flag = false;
		if (Vector3.Distance(position2, position) < p3 && _aligned)
		{
			if (num > num2 + p2)
			{
				flag = true;
				_aligned = false;
			}
		}
		else
		{
			float num6 = _p1 - 0.5f;
			float num7 = _p1 + 0.5f;
			if (num < num6 || num > num7)
			{
				flag = true;
				if (num < num6)
				{
					_over = num6;
				}
				else
				{
					_over = num7;
				}
			}
			else if (!_aligned)
			{
				flag = true;
			}
			else if (Mathf.Abs(num3) > num5)
			{
				flag = true;
				_alignAngleOffset = ((num3 > 0f) ? (0f - num5) : num5);
			}
		}
		if (Mathf.Abs(num3) <= num5)
		{
			_lastLockDis = Vector3.Distance(position2, position3);
		}
		if (Mathf.Abs(num3) < 5f)
		{
			_aligned = true;
		}
		Vector3 normalized = (position - position2).normalized;
		normalized = Quaternion.AngleAxis(_alignAngleOffset, Vector3.up) * normalized;
		Vector3 vector = position2 + normalized * (Vector3.Distance(position, position2) + _over);
		vector.y += p;
		if (flag)
		{
			pos = vector;
			dir = (position2 - vector).normalized;
		}
	}

	public override void CalcPhase2(Transform target, float lag, Vector3 rotation, Vector3 offset, Vector3 pos, Vector3 dir, ref Vector3 dest, ref Quaternion rot)
	{
		rot = Quaternion.LookRotation(dir);
		dest = pos;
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
}
