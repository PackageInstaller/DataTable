using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.WorldModule;

public class CameraSchemaFunc_011 : CameraSchemaFunc
{
	private Character[] _targets = new Character[2];

	private string _targetAlias = string.Empty;

	private float _screenEdgeMarginX;

	private float _maxCharFov;

	private float _playerMonsterCenterRatio;

	private float _maxRotate;

	private float _oriPlayerMonsterCenterRatio;

	private float? _oriMaxCharFov;

	private float? _oriMaxRotate;

	private bool _notUse006;

	private bool _use006Func = true;

	private bool _use006FuncLast = true;

	private float _offsetYWhileOutFunc006;

	private float _offset2DLengthWhileOutFunc006;

	private float _edgeDegree = float.MaxValue;

	private bool _enableRotate = true;

	private Vector3? _frozenMePosition;

	private Vector2 _screenRectPoint1 = Vector2.zero;

	private Vector2 _screenRectPoint2 = Vector2.zero;

	private Vector2 _screenRectSmallPoint1 = Vector2.zero;

	private Vector2 _screenRectSmallPoint2 = Vector2.zero;

	public override void Init(WorldCameraRouter router, CameraPath[] paths)
	{
		base.Init(router, paths);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__TargetChange>(sig_WorldTargetChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraSchemaChange_011MCF>(sig_World__CameraSchemaChange_011MCF);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraSchemaChange_011MCFRestore>(sig_World__CameraSchemaChange_011MCFRestore);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraSchemaChange_011PMCR>(sig_World__CameraSchemaChange_011PMCR);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraSchemaChange_011PMCRRestore>(sig_World__CameraSchemaChange_011PMCRRestore);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraSchemaChange_011MR>(sig_World__CameraSchemaChange_011MR);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraSchemaChange_011MRRestore>(sig_World__CameraSchemaChange_011MRRestore);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraSchemaChange_011EnableRotate>(sig_World__CameraSchemaChange_011enableRotate);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraSchemaChange_011NotUse006>(sig_World__CameraSchemaChange_011notUse006);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraSchemaChange_011Enable>(sig_World__CameraSchemaChange_011enable);
		_screenRectPoint1 = Vector2.zero;
		_screenRectPoint2 = new Vector2(Screen.width, Screen.height);
		_screenRectSmallPoint1 = new Vector2(200f, 200f);
		_screenRectSmallPoint2 = new Vector2((float)Screen.width - _screenRectSmallPoint1.x * 2f, (float)Screen.height - _screenRectSmallPoint1.y * 2f);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__TargetChange>(sig_WorldTargetChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraSchemaChange_011MCF>(sig_World__CameraSchemaChange_011MCF);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraSchemaChange_011MCFRestore>(sig_World__CameraSchemaChange_011MCFRestore);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraSchemaChange_011PMCR>(sig_World__CameraSchemaChange_011PMCR);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraSchemaChange_011PMCRRestore>(sig_World__CameraSchemaChange_011PMCRRestore);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraSchemaChange_011MR>(sig_World__CameraSchemaChange_011MR);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraSchemaChange_011MRRestore>(sig_World__CameraSchemaChange_011MRRestore);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraSchemaChange_011EnableRotate>(sig_World__CameraSchemaChange_011enableRotate);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraSchemaChange_011NotUse006>(sig_World__CameraSchemaChange_011notUse006);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraSchemaChange_011Enable>(sig_World__CameraSchemaChange_011enable);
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
				float.TryParse(array[1], out _maxCharFov);
			}
			if (array.Length > 2)
			{
				float oriPlayerMonsterCenterRatio = _oriPlayerMonsterCenterRatio;
				float.TryParse(array[2], out _oriPlayerMonsterCenterRatio);
				if (oriPlayerMonsterCenterRatio != _oriPlayerMonsterCenterRatio)
				{
					_playerMonsterCenterRatio = _oriPlayerMonsterCenterRatio;
				}
			}
			if (array.Length > 3)
			{
				float.TryParse(array[3], out _maxRotate);
			}
			if (array.Length > 4)
			{
				float.TryParse(array[4], out _screenEdgeMarginX);
			}
		}
		_screenEdgeMarginX = Mathf.Clamp(_screenEdgeMarginX, 0f, Screen.width / 3);
		if (MonoSingleton<GameMain>.Get().MainCamera != null)
		{
			float num = Camera.VerticalToHorizontalFieldOfView(MonoSingleton<GameMain>.Get().MainCamera.fieldOfView, (float)Screen.width / (float)Screen.height);
			_edgeDegree = num / 2f * (((float)(Screen.width / 2) - _screenEdgeMarginX) / (float)(Screen.width / 2));
		}
		setMaxFov(_maxCharFov);
	}

	public override void CalcPhase1(Transform targetTrans, ref Vector3 pos, ref Vector3 dir)
	{
		identifyTarget();
		updatePlayerStateChange();
		if (!_use006Func)
		{
			cameraMove(MonoSingleton<GameMain>.Get().MainCamera, ref pos, ref dir);
		}
		else if (_targets[0] != null && _targets[1] != null)
		{
			Vector3 to = _targets[1].Position - _targets[0].Position;
			to.y = 0f;
			dir.y = 0f;
			float num = Vector3.SignedAngle(dir, to, Vector3.up);
			if (Mathf.Abs(num) > _maxCharFov)
			{
				num -= ((num > 0f) ? _maxCharFov : (0f - _maxCharFov));
				num = Mathf.Clamp(num, -1f * _maxRotate, _maxRotate);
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

	public override void CalcPhase2(Transform target, float lag, Vector3 rotation, Vector3 offset, Vector3 pos, Vector3 dir, ref Vector3 dest, ref Quaternion rot)
	{
		if (!_use006Func)
		{
			Quaternion quaternion = Quaternion.LookRotation(dir);
			Camera mainCamera = MonoSingleton<GameMain>.Get().MainCamera;
			Character character = _targets[0];
			Character character2 = _targets[1];
			if (mainCamera != null && character != null && character2 != null)
			{
				Vector2 in_p = GLMisc.GetScreenPositionFromWorldPosition(character.Position, mainCamera, pos, quaternion);
				float num = 0.01f;
				if (!GLMisc.IsPointInRect(in_p, _screenRectPoint1, _screenRectPoint2))
				{
					if (_playerMonsterCenterRatio > 0f)
					{
						_playerMonsterCenterRatio = Mathf.Max(0f, _playerMonsterCenterRatio - num);
					}
				}
				else if (_playerMonsterCenterRatio < _oriPlayerMonsterCenterRatio)
				{
					float num2 = Mathf.Min(_oriPlayerMonsterCenterRatio - _playerMonsterCenterRatio, num);
					float num3 = Vector3.Distance(character.Position, character2.Position) * num2;
					if (GLMisc.IsPointInRect(GLMisc.GetScreenPositionFromWorldPosition(character.Position + (character.Position - character2.Position).normalized * num3, mainCamera, pos, quaternion), _screenRectSmallPoint1, _screenRectSmallPoint2))
					{
						_playerMonsterCenterRatio = Mathf.Min(_oriPlayerMonsterCenterRatio, _playerMonsterCenterRatio + num);
					}
				}
			}
			dest = pos;
			rot = quaternion;
		}
		else
		{
			rot = Quaternion.LookRotation(dir);
			dest = pos + new Vector3(0f, offset.y, 0f) - rot * Vector3.forward * lag;
		}
	}

	public override void CalcPhase3(Transform target, ref Vector3 dest, ref Quaternion rot)
	{
		if (_use006Func)
		{
			base.CalcPhase3(target, ref dest, ref rot);
		}
	}

	public static void Get2DCirclePointsWithPointInCircleAndDegreeToCirclePoints(Vector3 in_circleCenter, float in_circleRadius, Vector3 in_pointInCircle, float in_angleDegree, out Vector3 circlePoint1, out Vector3 circlePoint2)
	{
		float num = Vector3.Distance(in_circleCenter, in_pointInCircle);
		float in_p = float.MaxValue;
		if (num / 2f < in_circleRadius)
		{
			in_p = Mathf.Asin(num / 2f / in_circleRadius) * 2f;
		}
		float num2 = Mathf.Abs(Misc.AbsMin(in_angleDegree, in_p)) * (float)((in_angleDegree > 0f) ? 1 : (-1));
		float num3 = Mathf.Abs(num2);
		int num4 = 1;
		if (num2 < 0f)
		{
			num4 = -1;
		}
		if (num3.AlmostZero())
		{
			circlePoint1 = in_circleCenter + (in_circleCenter - in_pointInCircle).normalized * in_circleRadius;
			circlePoint2 = in_circleCenter + (in_pointInCircle - in_circleCenter).normalized * in_circleRadius;
			return;
		}
		float num5 = in_circleRadius * Mathf.Cos(MathF.PI / 180f * num3);
		float num6 = in_circleRadius * Mathf.Sin(MathF.PI / 180f * num3);
		float num7 = Mathf.Sqrt(num * num - num6 * num6);
		float num8 = num5 + num7;
		float num9 = Mathf.Acos(Mathf.Clamp((num * num + in_circleRadius * in_circleRadius - num8 * num8) / (2f * num * in_circleRadius), -1f, 1f)) * 57.29578f;
		Vector3 normalized = (in_pointInCircle - in_circleCenter).normalized;
		normalized = Quaternion.AngleAxis((float)num4 * num9, Vector3.up) * normalized;
		circlePoint1 = in_circleCenter + normalized * in_circleRadius;
		float num10 = num5 - num7;
		float num11 = Mathf.Acos(Mathf.Clamp((in_circleRadius * in_circleRadius + num10 * num10 - num * num) / (2f * in_circleRadius * num10), -1f, 1f)) * 57.29578f;
		Vector3 normalized2 = (in_pointInCircle - in_circleCenter).normalized;
		normalized2 = Quaternion.AngleAxis((float)(-1 * num4) * num11, Vector3.up) * normalized2;
		circlePoint2 = in_circleCenter + normalized2 * in_circleRadius;
	}

	private void identifyTarget()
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

	private void cameraMove(Camera in_cam, ref Vector3 mo_pos, ref Vector3 mo_dir)
	{
		Vector3 in_from = (_frozenMePosition.HasValue ? _frozenMePosition.Value : _targets[0].Position);
		Vector3 position = _targets[1].Position;
		Vector3 vector = position;
		Vector3 vector2 = GLMisc.LerpVector3(in_from, position, _playerMonsterCenterRatio);
		Vector3 vector3 = vector2;
		Vector3 position2 = in_cam.transform.position;
		Vector3 vector4 = in_cam.transform.rotation * Vector3.forward;
		vector.y = 0f;
		vector3.y = 0f;
		position2.y = 0f;
		vector4.y = 0f;
		if (!_enableRotate)
		{
			mo_pos = vector2 + -1f * mo_dir.normalized * Mathf.Sqrt(_offsetYWhileOutFunc006 * _offsetYWhileOutFunc006 + _offset2DLengthWhileOutFunc006 * _offset2DLengthWhileOutFunc006);
			return;
		}
		float in_angleDegree = Misc.AbsMin(Vector3.SignedAngle(vector4, vector - position2, Vector3.up), _maxCharFov);
		Get2DCirclePointsWithPointInCircleAndDegreeToCirclePoints(vector3, _offset2DLengthWhileOutFunc006, vector, in_angleDegree, out var circlePoint, out var circlePoint2);
		Vector3 normalized = (position2 - vector3).normalized;
		Vector3 normalized2 = (circlePoint - vector3).normalized;
		Vector3 normalized3 = (circlePoint2 - vector3).normalized;
		float num = Vector3.Distance(vector, circlePoint);
		float num2 = Vector3.Distance(vector, circlePoint2);
		float num3 = Vector3.SignedAngle(normalized, normalized2, Vector3.up);
		float num4 = Vector3.SignedAngle(normalized, normalized3, Vector3.up);
		float value = num3;
		if (num2 > num)
		{
			value = num4;
		}
		value = Mathf.Clamp(value, 0f - _maxRotate, _maxRotate);
		Vector3 vector5 = Quaternion.AngleAxis(value, Vector3.up) * normalized;
		mo_pos = vector3 + vector5 * _offset2DLengthWhileOutFunc006;
		mo_pos.y = _offsetYWhileOutFunc006;
		mo_dir = (vector2 - mo_pos).normalized;
	}

	private void updatePlayerStateChange()
	{
		if (_targets[0] == null || _targets[1] == null || !MonoSingleton<GameMain>.Valid() || MonoSingleton<GameMain>.Get().MainCamera == null)
		{
			_use006Func = true;
		}
		else
		{
			DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(_targets[0]);
			if (validCombater == null)
			{
				_use006Func = true;
			}
			else if (validCombater.State == DCombatDefine.State.Attack && _notUse006)
			{
				_use006Func = false;
			}
			else
			{
				_use006Func = true;
			}
		}
		if (_use006Func != _use006FuncLast)
		{
			if (_use006Func)
			{
				restoreParam();
			}
			else
			{
				_offsetYWhileOutFunc006 = MonoSingleton<GameMain>.Get().MainCamera.transform.position.y;
				_offset2DLengthWhileOutFunc006 = Vector2.Distance(new Vector2(MonoSingleton<GameMain>.Get().MainCamera.transform.position.x, MonoSingleton<GameMain>.Get().MainCamera.transform.position.z), new Vector2(_targets[0].Position.x, _targets[0].Position.z));
				_offset2DLengthWhileOutFunc006 = Mathf.Max(_offset2DLengthWhileOutFunc006, 3f);
			}
		}
		_use006FuncLast = _use006Func;
	}

	private void restoreParam()
	{
		_notUse006 = false;
		Singleton<SignalManager>.Get().Find<Signal_World__CameraRouterChange_lagRestore>()?.Invoke();
		Singleton<SignalManager>.Get().Find<Signal_World__CameraRouterChange_offsetRestore>()?.Invoke();
		Singleton<SignalManager>.Get().Find<Signal_World__CameraRouterChange_posSmoothRestore>()?.Invoke();
		Singleton<SignalManager>.Get().Find<Signal_World__CameraRouterChange_rotSmoothRestore>()?.Invoke();
		Singleton<SignalManager>.Get().Find<Signal_World__CameraSchemaChange_011MCFRestore>()?.Invoke();
		Singleton<SignalManager>.Get().Find<Signal_World__CameraSchemaChange_011PMCRRestore>()?.Invoke();
		Singleton<SignalManager>.Get().Find<Signal_World__CameraSchemaChange_011MRRestore>()?.Invoke();
		Singleton<SignalManager>.Get().Find<Signal_World__CameraSchemaChange_011EnableRotate>()?.Invoke(in_enable: true);
		Singleton<SignalManager>.Get().Find<Signal_World__CameraSchemaChange_011Enable>()?.Invoke(in_enable: true);
	}

	private void setMaxFov(float in_fov)
	{
		_maxCharFov = Mathf.Min(in_fov, _edgeDegree);
	}

	private void sig_WorldTargetChange(Character target)
	{
		_targets[0] = target;
	}

	private void sig_World__CameraSchemaChange_011MCF(float in_mfc)
	{
		if (!_oriMaxCharFov.HasValue)
		{
			_oriMaxCharFov = _maxCharFov;
		}
		setMaxFov(in_mfc);
	}

	private void sig_World__CameraSchemaChange_011MCFRestore()
	{
		if (_oriMaxCharFov.HasValue)
		{
			setMaxFov(_oriMaxCharFov.Value);
		}
	}

	private void sig_World__CameraSchemaChange_011PMCR(float in_pmcr)
	{
		_playerMonsterCenterRatio = in_pmcr;
	}

	private void sig_World__CameraSchemaChange_011PMCRRestore()
	{
		_playerMonsterCenterRatio = _oriPlayerMonsterCenterRatio;
	}

	private void sig_World__CameraSchemaChange_011MR(float in_maxRotate)
	{
		if (!_oriMaxRotate.HasValue)
		{
			_oriMaxRotate = _maxRotate;
		}
		_maxRotate = in_maxRotate;
	}

	private void sig_World__CameraSchemaChange_011MRRestore()
	{
		if (_oriMaxRotate.HasValue)
		{
			_maxRotate = _oriMaxRotate.Value;
		}
	}

	private void sig_World__CameraSchemaChange_011enableRotate(bool in_enable)
	{
		_enableRotate = in_enable;
	}

	private void sig_World__CameraSchemaChange_011notUse006(bool in_notUse006)
	{
		_notUse006 = in_notUse006;
	}

	private void sig_World__CameraSchemaChange_011enable(bool in_enable)
	{
		if (in_enable)
		{
			_frozenMePosition = null;
		}
		else if (_targets[0] != null)
		{
			_frozenMePosition = _targets[0].Position;
		}
	}
}
