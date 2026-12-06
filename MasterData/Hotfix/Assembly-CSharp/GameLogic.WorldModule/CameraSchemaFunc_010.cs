using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.WorldModule;

public class CameraSchemaFunc_010 : CameraSchemaFunc
{
	private enum EnumCameraMoveMode
	{
		None,
		Align,
		Follow,
		RotateScreenEdge,
		RotateMaxAngle
	}

	private static readonly float _EDGE_RATIO_MIN = 0.01f;

	private static readonly float _EDGE_RATIO_MAX = 0.4f;

	private Character[] _targets = new Character[2];

	private string _targetAlias = string.Empty;

	private float _meViewPortEdgeRatioY;

	private float _meViewPortEdgeRatioX;

	private float _offsetY;

	private float _maxAbsAnglePlayerLockCamera;

	private float _minDisCamLock;

	private float _maxRotate;

	private float _lockHeightFar;

	private float _lockHeightNear;

	private float _lockHeightFarDis;

	private float _lockHeightNearDis;

	private float? _edgeAbsDegreeX;

	private float? _edgeAbsDegreeY;

	private bool _lastStateIsAttack;

	private bool _enableRotate = true;

	private float? _oriMaxRotate;

	private float? _oriMeViewPortEdgeRatioY;

	private float? _oriMeViewPortEdgeRatioX;

	private float? _oriMaxAbsAnglePlayerLockCamera;

	private Vector3? _frozenMePosition;

	private bool _needAlign = true;

	private EnumCameraMoveMode _modeLast;

	public override void Init(WorldCameraRouter router, CameraPath[] paths)
	{
		base.Init(router, paths);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__TargetChange>(sig_World__TargetChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraSchemaChange_010MR>(sig_World__CameraSchemaChange_010MR);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraSchemaChange_010MRRestore>(sig_World__CameraSchemaChange_010MRRestore);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraSchemaChange_010EnableRotate>(sig_World__CameraSchemaChange_010enableRotate);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraSchemaChange_010Enable>(sig_World__CameraSchemaChange_010enable);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraSchemaChange_010VPERY>(sig_World__CameraSchemaChange_010VPERY);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraSchemaChange_010VPERYRestore>(sig_World__CameraSchemaChange_010VPERYRestore);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraSchemaChange_010VPERX>(sig_World__CameraSchemaChange_010VPERX);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraSchemaChange_010VPERXRestore>(sig_World__CameraSchemaChange_010VPERXRestore);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraSchemaChange_010MPLC>(sig_World__CameraSchemaChange_010MPLC);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraSchemaChange_010MPLCRestore>(sig_World__CameraSchemaChange_010MPLCRestore);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__TargetChange>(sig_World__TargetChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraSchemaChange_010MR>(sig_World__CameraSchemaChange_010MR);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraSchemaChange_010MRRestore>(sig_World__CameraSchemaChange_010MRRestore);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraSchemaChange_010EnableRotate>(sig_World__CameraSchemaChange_010enableRotate);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraSchemaChange_010Enable>(sig_World__CameraSchemaChange_010enable);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraSchemaChange_010VPERY>(sig_World__CameraSchemaChange_010VPERY);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraSchemaChange_010VPERYRestore>(sig_World__CameraSchemaChange_010VPERYRestore);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraSchemaChange_010VPERX>(sig_World__CameraSchemaChange_010VPERX);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraSchemaChange_010VPERXRestore>(sig_World__CameraSchemaChange_010VPERXRestore);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraSchemaChange_010MPLC>(sig_World__CameraSchemaChange_010MPLC);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraSchemaChange_010MPLCRestore>(sig_World__CameraSchemaChange_010MPLCRestore);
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
		if (string.IsNullOrEmpty(extraParam))
		{
			return;
		}
		string[] array = extraParam.Split(';');
		if (array.Length != 0)
		{
			_targetAlias = array[0];
		}
		if (array.Length > 1)
		{
			float.TryParse(array[1], out var result);
			if (_meViewPortEdgeRatioY != Mathf.Clamp(result, _EDGE_RATIO_MIN, _EDGE_RATIO_MAX))
			{
				_edgeAbsDegreeY = null;
			}
			_meViewPortEdgeRatioY = Mathf.Clamp(result, _EDGE_RATIO_MIN, _EDGE_RATIO_MAX);
		}
		if (array.Length > 2)
		{
			float.TryParse(array[2], out var result2);
			if (_meViewPortEdgeRatioX != Mathf.Clamp(result2, _EDGE_RATIO_MIN, _EDGE_RATIO_MAX))
			{
				_edgeAbsDegreeX = null;
			}
			_meViewPortEdgeRatioX = Mathf.Clamp(result2, _EDGE_RATIO_MIN, _EDGE_RATIO_MAX);
		}
		if (array.Length > 3)
		{
			float.TryParse(array[3], out _offsetY);
		}
		if (array.Length > 4)
		{
			float.TryParse(array[4], out _maxAbsAnglePlayerLockCamera);
		}
		if (array.Length > 5)
		{
			float.TryParse(array[5], out _minDisCamLock);
		}
		if (array.Length > 6)
		{
			float.TryParse(array[6], out _maxRotate);
		}
		if (array.Length > 7)
		{
			float.TryParse(array[7], out _lockHeightFar);
		}
		if (array.Length > 8)
		{
			float.TryParse(array[8], out _lockHeightNear);
		}
		if (array.Length > 9)
		{
			float.TryParse(array[9], out _lockHeightFarDis);
		}
		if (array.Length > 10)
		{
			float.TryParse(array[10], out _lockHeightNearDis);
		}
	}

	public override void CalcPhase1(Transform targetTrans, ref Vector3 pos, ref Vector3 dir)
	{
		identifyTarget();
		if (use010InsteadOf006())
		{
			Camera mainCamera = MonoSingleton<GameMain>.Get().MainCamera;
			if (!_edgeAbsDegreeX.HasValue)
			{
				float num = Camera.VerticalToHorizontalFieldOfView(mainCamera.fieldOfView, (float)Screen.width / (float)Screen.height);
				_edgeAbsDegreeX = num / 2f * ((0.5f - _meViewPortEdgeRatioX) / 0.5f);
				_edgeAbsDegreeY = mainCamera.fieldOfView / 2f * ((0.5f - _meViewPortEdgeRatioY) / 0.5f);
			}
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
		if (use010InsteadOf006())
		{
			cameraMove(MonoSingleton<GameMain>.Get().MainCamera, ref dest, ref rot);
		}
		else
		{
			base.CalcPhase2(target, lag, rotation, offset, pos, dir, ref dest, ref rot);
		}
	}

	private void cameraMove(Camera cam, ref Vector3 dest, ref Quaternion rot)
	{
		Character character = _targets[0];
		Character obj = _targets[1];
		Vector3 vector = (_frozenMePosition.HasValue ? _frozenMePosition.Value : character.Position);
		Vector3 position = obj.Position;
		Vector3 vector2 = dest;
		vector.y = 0f;
		position.y = 0f;
		vector2.y = 0f;
		if (vector == position)
		{
			vector += new Vector3(0f, 0f, 0.01f);
		}
		Vector3 viewPortPointFromWorldPosition = GLMisc.GetViewPortPointFromWorldPosition(cam, character.Position, dest, rot);
		float num = Vector3.SignedAngle(vector2 - position, vector - position, Vector3.up);
		float num2 = Vector3.SignedAngle(position - vector2, vector - vector2, Vector3.up);
		EnumCameraMoveMode enumCameraMoveMode = EnumCameraMoveMode.None;
		if (_needAlign)
		{
			enumCameraMoveMode = EnumCameraMoveMode.Align;
			if (Mathf.Abs(num) < 1f && (Vector3.Distance(position, vector2) < _minDisCamLock || Mathf.Abs(_meViewPortEdgeRatioY - viewPortPointFromWorldPosition.y) < 0.05f))
			{
				_needAlign = false;
			}
		}
		else if (Mathf.Abs(num) > _maxAbsAnglePlayerLockCamera)
		{
			if (_enableRotate)
			{
				enumCameraMoveMode = EnumCameraMoveMode.RotateMaxAngle;
			}
		}
		else if (Mathf.Abs(num2) > _edgeAbsDegreeX.Value)
		{
			if (_enableRotate)
			{
				enumCameraMoveMode = EnumCameraMoveMode.RotateScreenEdge;
			}
		}
		else if (Mathf.Abs(num) < 90f)
		{
			enumCameraMoveMode = EnumCameraMoveMode.Follow;
		}
		_ = _modeLast;
		_modeLast = enumCameraMoveMode;
		Vector3 vector3 = getCamPos2dBasedOnCharPosOnCamLockAtScreenEdgeY(vector, position);
		switch (enumCameraMoveMode)
		{
		case EnumCameraMoveMode.Follow:
		{
			Vector3 in_posMe2d2 = Vector3.Project(vector - vector2, position - vector2) + vector2;
			vector3 = getCamPos2dBasedOnCharPosOnCamLockAtScreenEdgeY(in_posMe2d2, position);
			break;
		}
		case EnumCameraMoveMode.RotateScreenEdge:
		case EnumCameraMoveMode.RotateMaxAngle:
		{
			float? num3 = null;
			float? num4 = null;
			if (Mathf.Abs(num) > _maxAbsAnglePlayerLockCamera)
			{
				num3 = _maxAbsAnglePlayerLockCamera * (float)((num > 0f) ? 1 : (-1));
			}
			if (Mathf.Abs(num2) > _edgeAbsDegreeX.Value)
			{
				float num5 = Vector3.Distance(vector2, position);
				float num6 = Vector3.Distance(vector, position);
				if (!num6.AlmostZero())
				{
					float num7 = Mathf.Asin(num5 * Mathf.Sin(_edgeAbsDegreeX.Value * (MathF.PI / 180f)) / num6) * 57.29578f;
					num7 = 180f - num7;
					float num8 = 180f - _edgeAbsDegreeX.Value - num7;
					num4 = num8 * (float)((!(num2 > 0f)) ? 1 : (-1));
				}
			}
			float? num9 = null;
			if (num3.HasValue && num4.HasValue)
			{
				num9 = ((!(Mathf.Abs(num - num3.Value) > Mathf.Abs(num - num4.Value))) ? num4 : num3);
			}
			else if (num3.HasValue)
			{
				num9 = num3;
			}
			else if (num4.HasValue)
			{
				num9 = num4;
			}
			if (num9.HasValue)
			{
				float num10 = num - num9.Value;
				if (_maxRotate > 0f)
				{
					num10 = Mathf.Clamp(num10, 0f - _maxRotate, _maxRotate);
				}
				Vector3 normalized = (vector2 - position).normalized;
				normalized = Quaternion.AngleAxis(num10, Vector3.up) * normalized;
				Vector3 in_posMe2d = Vector3.Project(vector - vector2, position - vector2) + vector2;
				Vector3 camPos2dBasedOnCharPosOnCamLockAtScreenEdgeY = getCamPos2dBasedOnCharPosOnCamLockAtScreenEdgeY(in_posMe2d, position);
				float num11 = Vector3.Distance(position, camPos2dBasedOnCharPosOnCamLockAtScreenEdgeY);
				vector3 = position + normalized * num11;
			}
			break;
		}
		}
		Vector3 vector4 = vector3;
		vector4.y += _offsetY;
		float y = 0f;
		if (_lockHeightFarDis > _lockHeightNearDis)
		{
			float value = Vector3.Distance(vector4, position);
			y = Mathf.Lerp(_lockHeightNear, _lockHeightFar, (Mathf.Clamp(value, _lockHeightNearDis, _lockHeightFarDis) - _lockHeightNearDis) / (_lockHeightFarDis - _lockHeightNearDis));
		}
		Vector3 normalized2 = (position + new Vector3(0f, y, 0f) - vector4).normalized;
		rot = Quaternion.LookRotation(normalized2);
		dest = vector4;
	}

	private Vector3 getCamPos2dBasedOnCharPosOnCamLockAtScreenEdgeY(Vector3 in_posMe2d, Vector3 in_posLock2d)
	{
		float? num = null;
		float num2 = Vector3.Distance(in_posMe2d, in_posLock2d);
		float num3 = num2;
		float num4 = _offsetY * _offsetY - num2 * _offsetY / Mathf.Tan(_edgeAbsDegreeY.Value * (MathF.PI / 180f));
		if (num3 * num3 / 4f - num4 > 0f)
		{
			num = -1f * num3 / 2f + Mathf.Sqrt(num3 * num3 / 4f - num4);
		}
		float num5 = _minDisCamLock;
		if (num.HasValue && num > 0f)
		{
			num5 = Mathf.Max(num5, num.Value + num2);
		}
		return in_posLock2d + (in_posMe2d - in_posLock2d).normalized * num5;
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
		if (_lastStateIsAttack && validCombater.State != DCombatDefine.State.Attack)
		{
			restoreParam();
		}
		_lastStateIsAttack = validCombater.State == DCombatDefine.State.Attack;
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

	private bool use010InsteadOf006()
	{
		if (_targets[0] != null && _targets[1] != null && MonoSingleton<GameMain>.Valid() && MonoSingleton<GameMain>.Get().MainCamera != null)
		{
			return true;
		}
		return false;
	}

	private void restoreParam()
	{
		sig_World__CameraSchemaChange_010MRRestore();
		sig_World__CameraSchemaChange_010enableRotate(in_enable: true);
		sig_World__CameraSchemaChange_010enable(in_enable: true);
	}

	private void sig_World__TargetChange(Character target)
	{
		_targets[0] = target;
	}

	private void sig_World__CameraSchemaChange_010MR(float in_maxRotate)
	{
		if (!_oriMaxRotate.HasValue)
		{
			_oriMaxRotate = _maxRotate;
		}
		_maxRotate = in_maxRotate;
	}

	private void sig_World__CameraSchemaChange_010MRRestore()
	{
		if (_oriMaxRotate.HasValue)
		{
			_maxRotate = _oriMaxRotate.Value;
		}
	}

	private void sig_World__CameraSchemaChange_010enableRotate(bool in_enable)
	{
		_enableRotate = in_enable;
	}

	private void sig_World__CameraSchemaChange_010enable(bool in_enable)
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

	private void sig_World__CameraSchemaChange_010VPERY(float in_ratio)
	{
		if (!_oriMeViewPortEdgeRatioY.HasValue)
		{
			_oriMeViewPortEdgeRatioY = _meViewPortEdgeRatioY;
		}
		_meViewPortEdgeRatioY = Mathf.Clamp(in_ratio, _EDGE_RATIO_MIN, _EDGE_RATIO_MAX);
		_edgeAbsDegreeY = null;
	}

	private void sig_World__CameraSchemaChange_010VPERYRestore()
	{
		if (_oriMeViewPortEdgeRatioY.HasValue)
		{
			_meViewPortEdgeRatioY = _oriMeViewPortEdgeRatioY.Value;
			_edgeAbsDegreeY = null;
		}
	}

	private void sig_World__CameraSchemaChange_010VPERX(float in_ratio)
	{
		if (!_oriMeViewPortEdgeRatioX.HasValue)
		{
			_oriMeViewPortEdgeRatioX = _meViewPortEdgeRatioX;
		}
		_meViewPortEdgeRatioX = Mathf.Clamp(in_ratio, _EDGE_RATIO_MIN, _EDGE_RATIO_MAX);
		_edgeAbsDegreeX = null;
	}

	private void sig_World__CameraSchemaChange_010VPERXRestore()
	{
		if (_oriMeViewPortEdgeRatioX.HasValue)
		{
			_meViewPortEdgeRatioX = _oriMeViewPortEdgeRatioX.Value;
			_edgeAbsDegreeX = null;
		}
	}

	private void sig_World__CameraSchemaChange_010MPLC(float in_maxPLC)
	{
		if (!_oriMaxAbsAnglePlayerLockCamera.HasValue)
		{
			_oriMaxAbsAnglePlayerLockCamera = _maxAbsAnglePlayerLockCamera;
		}
		_maxAbsAnglePlayerLockCamera = in_maxPLC;
	}

	private void sig_World__CameraSchemaChange_010MPLCRestore()
	{
		if (_oriMaxAbsAnglePlayerLockCamera.HasValue)
		{
			_maxAbsAnglePlayerLockCamera = _oriMaxAbsAnglePlayerLockCamera.Value;
		}
	}
}
