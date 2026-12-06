using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.WorldModule;

public class CameraSchemaFunc_002 : CameraSchemaFunc
{
	private string _targetAlias = string.Empty;

	private float _maxRotSpeed = 180f;

	private float _horizontalFov;

	private bool _horizontalFovExist;

	private Character[] _targets = new Character[2];

	private bool _checkTargetByInput;

	private bool _checkTargetByNew;

	private bool _showTarget;

	private CommonEffect _targetEffect;

	private float _rotX;

	private float _rotXChange;

	private float _rotXSmoothSpeed;

	private float _posYChange;

	private float _inputTimeDelay;

	private float[] _rotSpeedFactor = new float[2];

	public override void Init(WorldCameraRouter router, CameraPath[] paths)
	{
		base.Init(router, paths);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraRotFactorChange>(Callback_CameraRotFactorChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraRotXChange>(Callback_CameraRotXChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraPosYChange>(Callback_CameraPosYChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__TargetChange>(Callback_WorldTargetChange);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraRotFactorChange>(Callback_CameraRotFactorChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraRotXChange>(Callback_CameraRotXChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraPosYChange>(Callback_CameraPosYChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__TargetChange>(Callback_WorldTargetChange);
	}

	public override void SetActive(bool active)
	{
		if (!active)
		{
			if (_targetEffect != null)
			{
				_targetEffect.Term();
			}
			_checkTargetByInput = false;
			_checkTargetByNew = false;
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
		}
	}

	public override void CalcPhase1(Transform targetTrans, ref Vector3 pos, ref Vector3 dir)
	{
		IdentifyTarget();
		if (_targets[0] != null)
		{
			pos = _targets[0].Position;
			if (ManualRotation.y != 0f)
			{
				dir.y = 0f;
				dir = Quaternion.LookRotation(dir) * Quaternion.Euler(new Vector3(0f, ManualRotation.y * DeltaTime, 0f)) * Vector3.forward;
			}
			else if (GLMisc.InCity())
			{
				dir = pos - MonoSingleton<WorldCameraCradle>.Get().Position;
			}
			dir.y = 0f;
		}
		if (_targets[1] != null)
		{
			if (ManualRotation != Vector2.zero)
			{
				_checkTargetByNew = false;
			}
			else if (Singleton<GameSettingManager>.Get().CameraAutoAssist)
			{
				if (!_horizontalFovExist)
				{
					Camera mainCamera = MonoSingleton<GameMain>.Get().MainCamera;
					if (mainCamera != null)
					{
						_horizontalFov = Mathf.Atan(Mathf.Tan(mainCamera.fieldOfView * (MathF.PI / 180f) * 0.5f) * mainCamera.aspect) * 57.29578f;
						_horizontalFovExist = true;
					}
				}
				if (_checkTargetByNew)
				{
					Vector3 position = MonoSingleton<WorldCameraCradle>.Get().Position;
					position.y = 0f;
					Vector3 cradleDir = MonoSingleton<WorldCameraCradle>.Get().Rotation * Vector3.forward;
					cradleDir.y = 0f;
					if (CheckTargetInView(position, cradleDir, _horizontalFov * 0.6f))
					{
						_checkTargetByNew = false;
					}
					else
					{
						dir = AimAtTarget(position, 3f);
						_showTarget = true;
					}
				}
				else if (_checkTargetByInput)
				{
					_inputTimeDelay += DeltaTime;
					Vector3 position2 = MonoSingleton<WorldCameraCradle>.Get().Position;
					position2.y = 0f;
					Vector3 cradleDir2 = MonoSingleton<WorldCameraCradle>.Get().Rotation * Vector3.forward;
					cradleDir2.y = 0f;
					if (!CheckTargetInView(position2, cradleDir2, _horizontalFov * 0.6f))
					{
						dir = AimAtTarget(position2, _rotSpeedFactor[0]);
						Singleton<SignalManager>.Get().Find<Signal_World__CameraSmoothPause>()?.Invoke(0.2f);
						_showTarget = true;
					}
					else if (CheckTargetInFront(position2))
					{
						dir = AimAtTarget(position2, _rotSpeedFactor[1]);
						Singleton<SignalManager>.Get().Find<Signal_World__CameraSmoothPause>()?.Invoke(0.2f);
						_showTarget = true;
					}
					else if ((double)_inputTimeDelay > 0.5)
					{
						_checkTargetByInput = false;
					}
				}
			}
		}
		if (_showTarget && _targets[1] != null)
		{
			if (_targetEffect != null)
			{
				_targetEffect.Term();
			}
			_targetEffect = _targets[1].ActiveModel?.PlayEffect("Prefab/Effect/monster_locking", "v_body", inScene: false);
			_showTarget = false;
		}
	}

	public override void CalcPhase2(Transform target, float pathLag, Vector3 rotation, Vector3 offset, Vector3 pos, Vector3 dir, ref Vector3 dest, ref Quaternion rot)
	{
		Vector3 euler = rotation;
		if (ManualRotation.x != 0f)
		{
			float x = euler.x;
			x -= _rotX + ManualRotation.x * DeltaTime;
			x = Mathf.Clamp(x, -10f, 40f);
			_rotX = rotation.x - x;
			euler.x = x;
			_rotXChange = _rotX;
		}
		else
		{
			_rotX = Mathf.SmoothDamp(_rotX, _rotXChange, ref _rotXSmoothSpeed, 1f);
			euler.x -= _rotX;
		}
		rot = Quaternion.LookRotation(dir) * Quaternion.Euler(euler);
		offset.y += _posYChange;
		dest = pos + offset - rot * Vector3.forward * pathLag;
	}

	private void IdentifyTarget()
	{
		if (GLMisc.InCity())
		{
			return;
		}
		DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(_targets[0]);
		if (validCombater == null)
		{
			return;
		}
		DCombater validCombater2 = Singleton<DCombatManager>.Get().GetValidCombater(_targets[1]);
		if (validCombater2 == null || !validCombater2.Valid || validCombater2.Cloaking)
		{
			_targets[1] = null;
		}
		DCombater skillTarget = validCombater.SkillTarget;
		if (skillTarget != null && !skillTarget.InvalidOrFail && !skillTarget.Cloaking)
		{
			if (validCombater2 != skillTarget)
			{
				SetTarget1(skillTarget.BindChar);
			}
		}
		else if (_targets[1] == null)
		{
			Character character = FindTarget(validCombater, _targetAlias);
			if (character != null)
			{
				SetTarget1(character);
			}
		}
	}

	private bool CheckTargetInView(Vector3 cradlePos, Vector3 cradleDir, float fov)
	{
		Vector3 to = _targets[1].Position - cradlePos;
		to.y = 0f;
		float num = Vector3.SignedAngle(cradleDir, to, Vector3.up);
		if (num >= 0f - fov)
		{
			return num <= fov;
		}
		return false;
	}

	private bool CheckTargetInFront(Vector3 cradlePos)
	{
		Vector3 vector = _targets[0].Position - cradlePos;
		vector.y = 0f;
		Vector3 to = _targets[1].Position - _targets[0].Position;
		to.y = 0f;
		float num = Vector3.SignedAngle(vector, to, Vector3.up);
		if (!(num >= 76f))
		{
			return num <= -76f;
		}
		return true;
	}

	private Vector3 AimAtTarget(Vector3 cradlePos, float speedFactor)
	{
		Vector3 vector = _targets[0].Position - cradlePos;
		vector.y = 0f;
		float num = Mathf.Min(_maxRotSpeed * speedFactor * DeltaTime, 60f);
		Quaternion quaternion = Quaternion.identity;
		if (num != 0f)
		{
			Vector3 to = _targets[1].Position - _targets[0].Position;
			to.y = 0f;
			float num2 = Vector3.SignedAngle(vector, to, Vector3.up);
			num2 = ((!(num2 < 0f)) ? num : (0f - num));
			quaternion = Quaternion.AngleAxis(num2, Vector3.up);
		}
		return quaternion * vector;
	}

	private void SetTarget1(Character target1)
	{
		if (_targets[1] != target1)
		{
			if (_targets[1] == null)
			{
				_checkTargetByNew = true;
			}
			_targets[1] = target1;
			if (_targets[1] != null)
			{
				_showTarget = true;
			}
		}
	}

	private void Callback_CameraRotFactorChange(float factor0, float factor1)
	{
		_checkTargetByInput = true;
		_inputTimeDelay = 0f;
		_rotSpeedFactor[0] = factor0;
		_rotSpeedFactor[1] = factor1;
	}

	private void Callback_CameraRotXChange(float x)
	{
		_rotXChange = x;
	}

	private void Callback_CameraPosYChange(float z)
	{
		_posYChange = z;
	}

	private void Callback_WorldTargetChange(Character target)
	{
		_targets[0] = target;
	}
}
