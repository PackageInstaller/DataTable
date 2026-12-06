using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using GameLogic.WorldModule;
using UnityEngine;

public class WorldCameraRouter : MonoBehaviour
{
	public enum RouterSchema
	{
		_000,
		_001,
		_002,
		_003,
		_004,
		_005,
		_006,
		_007,
		_008,
		_009,
		_010,
		_011,
		_012
	}

	public float pathLag = 5f;

	public bool applySettingLag = true;

	public Vector3 rotation = Vector3.zero;

	public Vector3 offset = Vector3.zero;

	public float posSmoothTime = 0.3f;

	public float rotSmoothTime = 0.3f;

	public string extraParam;

	public bool checkChange;

	public RouterSchema schema;

	public CameraPath[] paths;

	public bool useBossCloseCamera;

	public Vector2 bossNearEdge = Vector2.zero;

	public Vector2 bossFarEdge = Vector2.zero;

	public AnimationCurve bossLerp;

	private float _deltaLag;

	private float _deltaLagTo;

	private float _deltaLagVel;

	private float _deltaLagSmooth;

	private float _deltaRotateX;

	private float _deltaRotateXTo;

	private float _deltaRotateXVel;

	private float _deltaPosY;

	private float _deltaPosYTo;

	private float _deltaPosYVel;

	private float _deltaFixSmooth;

	private bool _enableOffset = true;

	private float? _oriLag;

	private Vector3? _oriOffset;

	private float? _oriPosSmoothTime;

	private float? _oriRotSmoothTime;

	private CameraSchemaFunc _schemaFunc;

	private uint _bossSerialId;

	public float DeltaLag => _deltaLag;

	public float DeltaRotateX => _deltaRotateX;

	public float DeltaPosY => _deltaPosY;

	public float Lag => pathLag + (applySettingLag ? Singleton<GameSettingManager>.Get().CameraDistanceFactor : 0f);

	private void Awake()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__BOSSAlive>(sig_BOSSAlive);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__BOSSFail>(sig_BOSSFail);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraRouterChange_lag>(sig_World__CameraRouterChange_lag);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraRouterChange_offset>(sig_World__CameraRouterChange_offset);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraRouterChange_posSmooth>(sig_World__CameraRouterChange_posSmooth);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraRouterChange_rotSmooth>(sig_World__CameraRouterChange_rotSmooth);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraRouterChange_lagRestore>(sig_World__CameraRouterChange_lagRestore);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraRouterChange_offsetRestore>(sig_World__CameraRouterChange_offsetRestore);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraRouterChange_posSmoothRestore>(sig_World__CameraRouterChange_posSmoothRestore);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraRouterChange_rotSmoothRestore>(sig_World__CameraRouterChange_rotSmoothRestore);
		_schemaFunc = ObjectCache<CameraSchemaFunc>.Get(schema.ToString());
		_schemaFunc.Init(this, paths);
		_schemaFunc.ParseParam(extraParam);
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__BOSSAlive>(sig_BOSSAlive);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__BOSSFail>(sig_BOSSFail);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraRouterChange_lag>(sig_World__CameraRouterChange_lag);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraRouterChange_offset>(sig_World__CameraRouterChange_offset);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraRouterChange_posSmooth>(sig_World__CameraRouterChange_posSmooth);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraRouterChange_rotSmooth>(sig_World__CameraRouterChange_rotSmooth);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraRouterChange_lagRestore>(sig_World__CameraRouterChange_lagRestore);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraRouterChange_offsetRestore>(sig_World__CameraRouterChange_offsetRestore);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraRouterChange_posSmoothRestore>(sig_World__CameraRouterChange_posSmoothRestore);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraRouterChange_rotSmoothRestore>(sig_World__CameraRouterChange_rotSmoothRestore);
		_schemaFunc.Dispose();
	}

	public void SetActivePath(int index)
	{
		_schemaFunc.SetActivePath(index);
		SetOffsetEnable(in_enable: true);
	}

	public void SetDeltaTime(float deltaTime)
	{
		_schemaFunc.DeltaTime = deltaTime;
	}

	public void SetManualRotation(Vector2 manualRotation)
	{
		_schemaFunc.ManualRotation = manualRotation;
	}

	public void CalcCameraCradle(Transform target, float lag, ref Vector3 pos, ref Vector3 dir, ref Vector3 dest, ref Quaternion rot)
	{
		updateDeltaChange();
		_schemaFunc.CalcPhase1(target, ref pos, ref dir);
		if (useBossCloseCamera && _bossSerialId != 0 && target != null)
		{
			DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(_bossSerialId);
			if (validCombater != null && validCombater.BindChar != null)
			{
				float num = Mathf.Max(bossNearEdge.x, bossFarEdge.x);
				float num2 = Mathf.Min(bossNearEdge.x, bossFarEdge.x);
				float num3 = bossNearEdge.y;
				if (!num.AlmostSame(num2))
				{
					float value = Vector3.Distance(target.position, validCombater.BindChar.Position);
					value = Mathf.Clamp(value, num2, num);
					float value2 = bossLerp.Evaluate((value - num2) / (num - num2));
					num3 = Mathf.Lerp(bossNearEdge.y, bossFarEdge.y, Mathf.Clamp01(value2));
				}
				pos.y += num3;
			}
		}
		_schemaFunc.CalcPhase2(target, lag, GetRotation(), GetOffset(), pos, dir, ref dest, ref rot);
	}

	public void SetActive(bool active)
	{
		_schemaFunc.SetActive(active);
	}

	public void SetModeChangeDelta(float in_lagTo, float in_lagSmooth, float in_rotateXTo, float in_posYTo, float in_fixSmooth)
	{
		_deltaLagTo = in_lagTo;
		_deltaLagSmooth = in_lagSmooth;
		_deltaRotateXTo = in_rotateXTo;
		_deltaPosYTo = in_posYTo;
		_deltaFixSmooth = in_fixSmooth;
		if (in_lagSmooth == 0f)
		{
			_deltaLag = _deltaLagTo;
		}
		if (in_fixSmooth == 0f)
		{
			_deltaRotateX = _deltaRotateXTo;
			_deltaPosY = _deltaPosYTo;
		}
	}

	public void SetOffsetEnable(bool in_enable)
	{
		_enableOffset = in_enable;
	}

	public Vector3 GetOffset()
	{
		if (_deltaPosY.AlmostZero())
		{
			if (!_enableOffset)
			{
				return Vector3.zero;
			}
			return offset;
		}
		return (_enableOffset ? offset : Vector3.zero) + new Vector3(0f, _deltaPosY, 0f);
	}

	public Vector3 GetRotation()
	{
		if (_deltaRotateX.AlmostZero())
		{
			return rotation;
		}
		return rotation + new Vector3(_deltaRotateX, 0f, 0f);
	}

	private void updateDeltaChange()
	{
		if (!_deltaLag.AlmostSame(_deltaLagTo))
		{
			_deltaLag = Mathf.SmoothDamp(_deltaLag, _deltaLagTo, ref _deltaLagVel, _deltaLagSmooth);
		}
		if (!_deltaRotateX.AlmostSame(_deltaRotateXTo))
		{
			_deltaRotateX = Mathf.SmoothDamp(_deltaRotateX, _deltaRotateXTo, ref _deltaRotateXVel, _deltaFixSmooth);
		}
		if (!_deltaPosY.AlmostSame(_deltaPosYTo))
		{
			_deltaPosY = Mathf.SmoothDamp(_deltaPosY, _deltaPosYTo, ref _deltaPosYVel, _deltaFixSmooth);
		}
	}

	private void sig_BOSSAlive(uint bossId)
	{
		_bossSerialId = bossId;
	}

	private void sig_BOSSFail(uint bossId)
	{
		_bossSerialId = 0u;
	}

	private void sig_World__CameraRouterChange_lag(float in_lag)
	{
		if (!_oriLag.HasValue)
		{
			_oriLag = pathLag;
		}
		pathLag = in_lag;
	}

	private void sig_World__CameraRouterChange_offset(Vector3 in_offset)
	{
		if (!_oriOffset.HasValue)
		{
			_oriOffset = offset;
		}
		offset = in_offset;
	}

	private void sig_World__CameraRouterChange_posSmooth(float in_posSmooth)
	{
		if (!_oriPosSmoothTime.HasValue)
		{
			_oriPosSmoothTime = posSmoothTime;
		}
		posSmoothTime = in_posSmooth;
	}

	private void sig_World__CameraRouterChange_rotSmooth(float in_rotSmooth)
	{
		if (!_oriRotSmoothTime.HasValue)
		{
			_oriRotSmoothTime = rotSmoothTime;
		}
		rotSmoothTime = in_rotSmooth;
	}

	private void sig_World__CameraRouterChange_lagRestore()
	{
		if (_oriLag.HasValue)
		{
			pathLag = _oriLag.Value;
		}
	}

	private void sig_World__CameraRouterChange_offsetRestore()
	{
		if (_oriOffset.HasValue)
		{
			offset = _oriOffset.Value;
		}
	}

	private void sig_World__CameraRouterChange_posSmoothRestore()
	{
		if (_oriPosSmoothTime.HasValue)
		{
			posSmoothTime = _oriPosSmoothTime.Value;
		}
	}

	private void sig_World__CameraRouterChange_rotSmoothRestore()
	{
		if (_oriRotSmoothTime.HasValue)
		{
			rotSmoothTime = _oriRotSmoothTime.Value;
		}
	}
}
