using System;
using System.Collections.Generic;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class CameraBehaviorComponent : CameraComponent
{
	public enum BehaviorEnum
	{
		EDis = 1,
		EOffset,
		EDamping,
		ERotateX,
		ERotateY,
		EDutch,
		EFOV,
		EVerticalUpperLimit,
		EVerticalLowerLimit,
		EScreenX,
		EScreenY,
		ECameraOffset,
		EVerticalSpeed,
		EHorizontalSpeed
	}

	private int behaviorIndex;

	private Dictionary<int, CameraChangeData> behaviorDatas = new Dictionary<int, CameraChangeData>
	{
		{
			1,
			new CameraChangeData
			{
				over = true
			}
		},
		{
			2,
			new CameraChangeData
			{
				over = true
			}
		},
		{
			3,
			new CameraChangeData
			{
				over = true
			}
		},
		{
			4,
			new CameraChangeData
			{
				over = true
			}
		},
		{
			5,
			new CameraChangeData
			{
				over = true
			}
		},
		{
			6,
			new CameraChangeData
			{
				over = true
			}
		},
		{
			7,
			new CameraChangeData
			{
				over = true
			}
		},
		{
			8,
			new CameraChangeData
			{
				over = true
			}
		},
		{
			9,
			new CameraChangeData
			{
				over = true
			}
		},
		{
			12,
			new CameraChangeData
			{
				over = true
			}
		},
		{
			10,
			new CameraChangeData
			{
				over = true
			}
		},
		{
			11,
			new CameraChangeData
			{
				over = true
			}
		},
		{
			13,
			new CameraChangeData
			{
				over = true
			}
		},
		{
			14,
			new CameraChangeData
			{
				over = true
			}
		}
	};

	public override void Init(NewCameraTacticsBase owner, object option)
	{
		base.Init(owner, option);
		behaviorIndex = 0;
	}

	public override void Update()
	{
		base.Update();
		UpdateDis();
		UpdateOffset();
		UpdateDamping();
		UpdateVerticalUpperLimit();
		UpdateVerticalLowerLimit();
		UpdateRotateX();
		UpdateRotateY();
		UpdateDutch();
		UpdateFOV();
		UpdateCameraOffset();
		UpdateScreenX();
		UpdateScreenY();
		UpdateVerticalSpeed();
		UpdateHorizontalSpeed();
	}

	public int PlayBehavior(BehaviorEnum type, bool isAbsolute, float target, MyCurve fadeCurve, float time, bool unscaleTime, Action<bool> callback = null)
	{
		if (!CanPlayBehavior(type))
		{
			return -1;
		}
		float num = 0f;
		switch (type)
		{
		case BehaviorEnum.EDis:
			if (m_Owner.transposer == null)
			{
				return -1;
			}
			num = m_Owner.transposer.m_CameraDistance;
			break;
		case BehaviorEnum.ERotateX:
			if (m_Owner.pov == null)
			{
				return -1;
			}
			num = m_Owner.pov.m_HorizontalAxis.Value;
			break;
		case BehaviorEnum.ERotateY:
			if (m_Owner.pov == null)
			{
				return -1;
			}
			num = m_Owner.pov.m_VerticalAxis.Value;
			break;
		case BehaviorEnum.EDutch:
			num = m_Owner.cineMachineCamera.m_Lens.Dutch;
			break;
		case BehaviorEnum.EFOV:
			num = m_Owner.cineMachineCamera.m_Lens.FieldOfView;
			break;
		case BehaviorEnum.EVerticalLowerLimit:
			if (m_Owner.pov == null)
			{
				return -1;
			}
			num = m_Owner.pov.m_VerticalAxis.m_MinValue;
			break;
		case BehaviorEnum.EVerticalUpperLimit:
			if (m_Owner.pov == null)
			{
				return -1;
			}
			num = m_Owner.pov.m_VerticalAxis.m_MaxValue;
			break;
		case BehaviorEnum.EScreenX:
			if (m_Owner.transposer == null)
			{
				return -1;
			}
			num = m_Owner.transposer.m_ScreenX;
			break;
		case BehaviorEnum.EScreenY:
			if (m_Owner.transposer == null)
			{
				return -1;
			}
			num = m_Owner.transposer.m_ScreenY;
			break;
		case BehaviorEnum.EHorizontalSpeed:
			if (m_Owner.pov == null)
			{
				return -1;
			}
			num = m_Owner.pov.m_HorizontalAxis.m_MaxSpeed;
			break;
		case BehaviorEnum.EVerticalSpeed:
			if (m_Owner.pov == null)
			{
				return -1;
			}
			num = m_Owner.pov.m_VerticalAxis.m_MaxSpeed;
			break;
		}
		float num2 = 0f;
		num2 = ((!isAbsolute) ? (num + target) : target);
		behaviorDatas.set_Item((int)type, new CameraChangeData
		{
			behaviorIndex = behaviorIndex,
			origionIntData = num,
			targetIntData = num2,
			remainTime = 0f,
			maxTime = time,
			curves = fadeCurve,
			callback = callback,
			unscaleTime = unscaleTime
		});
		return behaviorIndex++;
	}

	public int PlayBehavior(BehaviorEnum type, bool isAbsolute, Vector3 target, MyCurve fadeCurve, float time, bool unscaleTime, Action<bool> callback = null)
	{
		if (!CanPlayBehavior(type))
		{
			return -1;
		}
		Vector3 vector = Vector3.zero;
		switch (type)
		{
		case BehaviorEnum.EOffset:
			if (m_Owner.transposer == null)
			{
				return -1;
			}
			vector = m_Owner.transposer.m_TrackedObjectOffset;
			break;
		case BehaviorEnum.EDamping:
			if (m_Owner.transposer == null)
			{
				return -1;
			}
			vector = new Vector3(m_Owner.transposer.m_XDamping, m_Owner.transposer.m_YDamping, m_Owner.transposer.m_ZDamping);
			break;
		case BehaviorEnum.ECameraOffset:
			vector = m_Owner.cinemachineCameraOffset.m_Offset;
			break;
		}
		Vector3 zero = Vector3.zero;
		zero = ((!isAbsolute) ? (vector + target) : target);
		behaviorDatas.set_Item((int)type, new CameraChangeData
		{
			behaviorIndex = behaviorIndex,
			origionV3Data = vector,
			targetV3Data = zero,
			remainTime = 0f,
			maxTime = time,
			curves = fadeCurve,
			callback = callback
		});
		return behaviorIndex++;
	}

	public void ResetBehavior(BehaviorEnum type, MyCurve fadeCurve, float time, bool unscaleTime, Action<bool> callback = null)
	{
		if (!CanPlayBehavior(type))
		{
			return;
		}
		if (type == BehaviorEnum.EOffset || type == BehaviorEnum.EDamping || type == BehaviorEnum.ECameraOffset)
		{
			Vector3 vector = Vector3.zero;
			Vector3 vector2 = Vector3.zero;
			switch (type)
			{
			case BehaviorEnum.EOffset:
				if (m_Owner.transposer == null)
				{
					return;
				}
				vector = m_Owner.transposer.m_TrackedObjectOffset;
				vector2 = m_Owner.DefaultOffset;
				break;
			case BehaviorEnum.EDamping:
				if (m_Owner.transposer == null)
				{
					return;
				}
				vector = new Vector3(m_Owner.transposer.m_XDamping, m_Owner.transposer.m_YDamping, m_Owner.transposer.m_ZDamping);
				vector2 = m_Owner.DefaultDamping;
				break;
			case BehaviorEnum.ECameraOffset:
				vector = m_Owner.cinemachineCameraOffset.m_Offset;
				vector2 = m_Owner.DefaultCameraOffset;
				break;
			}
			if (vector2 == vector)
			{
				behaviorDatas.get_Item((int)type).over = true;
				return;
			}
			behaviorDatas.set_Item((int)type, new CameraChangeData
			{
				behaviorIndex = behaviorIndex,
				origionV3Data = vector,
				targetV3Data = vector2,
				remainTime = 0f,
				maxTime = time,
				curves = fadeCurve,
				callback = callback,
				unscaleTime = unscaleTime
			});
			return;
		}
		float num = 0f;
		float num2 = 0f;
		switch (type)
		{
		case BehaviorEnum.EDis:
			if (m_Owner.transposer == null)
			{
				return;
			}
			num = m_Owner.transposer.m_CameraDistance;
			num2 = m_Owner.DefaultDis;
			break;
		case BehaviorEnum.EDutch:
			num = m_Owner.cineMachineCamera.m_Lens.Dutch;
			num2 = m_Owner.DefaultDutch;
			break;
		case BehaviorEnum.EScreenX:
			if (m_Owner.transposer == null)
			{
				return;
			}
			num = m_Owner.transposer.m_ScreenX;
			num2 = m_Owner.DefaultScreenX;
			break;
		case BehaviorEnum.EScreenY:
			if (m_Owner.transposer == null)
			{
				return;
			}
			num = m_Owner.transposer.m_ScreenY;
			num2 = m_Owner.DefaultScreenY;
			break;
		case BehaviorEnum.EFOV:
			num = m_Owner.cineMachineCamera.m_Lens.FieldOfView;
			num2 = m_Owner.DefaultFOV;
			break;
		case BehaviorEnum.EVerticalLowerLimit:
			if (m_Owner.pov == null)
			{
				return;
			}
			num = m_Owner.pov.m_VerticalAxis.m_MinValue;
			num2 = m_Owner.DefaultMinY;
			break;
		case BehaviorEnum.EVerticalUpperLimit:
			if (m_Owner.pov == null)
			{
				return;
			}
			num = m_Owner.pov.m_VerticalAxis.m_MaxValue;
			num2 = m_Owner.DefaultMaxY;
			break;
		case BehaviorEnum.EHorizontalSpeed:
			if (m_Owner.pov == null)
			{
				return;
			}
			num = m_Owner.pov.m_HorizontalAxis.m_MaxSpeed;
			num2 = m_Owner.DefaultHorizontalMaxSpeed;
			break;
		case BehaviorEnum.EVerticalSpeed:
			if (m_Owner.pov == null)
			{
				return;
			}
			num = m_Owner.pov.m_VerticalAxis.m_MaxSpeed;
			num2 = m_Owner.DefaultVerticalMaxSpeed;
			break;
		}
		if (Mathf.Approximately(num2, num))
		{
			behaviorDatas.get_Item((int)type).over = true;
			return;
		}
		behaviorDatas.set_Item((int)type, new CameraChangeData
		{
			behaviorIndex = behaviorIndex,
			origionIntData = num,
			targetIntData = num2,
			remainTime = 0f,
			maxTime = time,
			curves = fadeCurve,
			callback = callback,
			unscaleTime = unscaleTime
		});
	}

	public void ResetAllBehavior(MyCurve fadeCurve, float time, bool unscaleTime, Action<bool> callback = null)
	{
		ResetBehavior(BehaviorEnum.EOffset, fadeCurve, time, unscaleTime, callback);
		ResetBehavior(BehaviorEnum.EDamping, fadeCurve, time, unscaleTime, callback);
		ResetBehavior(BehaviorEnum.EDis, fadeCurve, time, unscaleTime, callback);
		ResetBehavior(BehaviorEnum.EDutch, fadeCurve, time, unscaleTime, callback);
		ResetBehavior(BehaviorEnum.EFOV, fadeCurve, time, unscaleTime, callback);
		ResetBehavior(BehaviorEnum.EVerticalLowerLimit, fadeCurve, time, unscaleTime, callback);
		ResetBehavior(BehaviorEnum.EVerticalUpperLimit, fadeCurve, time, unscaleTime, callback);
		ResetBehavior(BehaviorEnum.ECameraOffset, fadeCurve, time, unscaleTime, callback);
		ResetBehavior(BehaviorEnum.EScreenX, fadeCurve, time, unscaleTime, callback);
		ResetBehavior(BehaviorEnum.EScreenY, fadeCurve, time, unscaleTime, callback);
		ResetBehavior(BehaviorEnum.EHorizontalSpeed, fadeCurve, time, unscaleTime, callback);
		ResetBehavior(BehaviorEnum.EVerticalSpeed, fadeCurve, time, unscaleTime, callback);
	}

	public void StopBehavior(BehaviorEnum type, int behaviorHandle = -1)
	{
		if (behaviorDatas.ContainsKey((int)type))
		{
			CameraChangeData cameraChangeData = behaviorDatas.get_Item((int)type);
			if (behaviorHandle < 0)
			{
				cameraChangeData.callback?.Invoke(obj: false);
				cameraChangeData.callback = null;
				cameraChangeData.over = true;
			}
			else if (behaviorHandle == cameraChangeData.behaviorIndex)
			{
				cameraChangeData.callback?.Invoke(obj: false);
				cameraChangeData.callback = null;
				cameraChangeData.over = true;
			}
		}
	}

	public void StopAllBehavior()
	{
		foreach (CameraChangeData value in behaviorDatas.Values)
		{
			value.callback?.Invoke(obj: false);
			value.callback = null;
			value.over = true;
		}
	}

	private bool CanPlayBehavior(BehaviorEnum behaviorType)
	{
		ECameraType cameraType = m_Owner.cameraType;
		if (CameraManager.IsBattleCamera(cameraType))
		{
			return true;
		}
		if (cameraType == ECameraType.LookAt || cameraType == ECameraType.LookAtBossBigCourage)
		{
			return CanLookAtBehavior(behaviorType);
		}
		return true;
	}

	private bool CanLookAtBehavior(BehaviorEnum behaviorType)
	{
		if (behaviorType == BehaviorEnum.ERotateX || behaviorType == BehaviorEnum.ERotateY || behaviorType == BehaviorEnum.EVerticalLowerLimit || behaviorType == BehaviorEnum.EVerticalUpperLimit)
		{
			return false;
		}
		return true;
	}

	public bool IsOver()
	{
		foreach (CameraChangeData value in behaviorDatas.Values)
		{
			if (!value.over)
			{
				return false;
			}
		}
		return true;
	}

	private void UpdateDis()
	{
		int key = 1;
		CameraChangeData cameraChangeData = behaviorDatas.get_Item(key);
		if (!cameraChangeData.over)
		{
			if (cameraChangeData.unscaleTime)
			{
				cameraChangeData.remainTime += TimeManager.globalDeltaTime;
			}
			else
			{
				cameraChangeData.remainTime += TimeManager.globalDeltaTime;
			}
			if (cameraChangeData.remainTime >= cameraChangeData.maxTime)
			{
				m_Owner.transposer.m_CameraDistance = cameraChangeData.targetIntData;
				cameraChangeData.callback?.Invoke(obj: true);
				cameraChangeData.callback = null;
				cameraChangeData.over = true;
			}
			else
			{
				float num = cameraChangeData.remainTime / cameraChangeData.maxTime;
				MyFloat myFloat = cameraChangeData.curves.Evaluate(num);
				MyFloat myFloat2 = cameraChangeData.origionIntData + (cameraChangeData.targetIntData - cameraChangeData.origionIntData) * myFloat;
				m_Owner.transposer.m_CameraDistance = myFloat2;
			}
		}
	}

	private void UpdateDamping()
	{
		CameraChangeData cameraChangeData = behaviorDatas.get_Item(3);
		if (!cameraChangeData.over && !CameraManager.IsCameraTypeDampingOverridden(m_Owner.cameraType))
		{
			if (cameraChangeData.unscaleTime)
			{
				cameraChangeData.remainTime += TimeManager.globalDeltaTime;
			}
			else
			{
				cameraChangeData.remainTime += TimeManager.globalDeltaTime;
			}
			if (cameraChangeData.remainTime >= cameraChangeData.maxTime)
			{
				m_Owner.transposer.m_XDamping = cameraChangeData.targetV3Data.x;
				m_Owner.transposer.m_YDamping = cameraChangeData.targetV3Data.y;
				m_Owner.transposer.m_ZDamping = cameraChangeData.targetV3Data.z;
				cameraChangeData.callback?.Invoke(obj: true);
				cameraChangeData.callback = null;
				cameraChangeData.over = true;
			}
			else
			{
				float num = cameraChangeData.remainTime / cameraChangeData.maxTime;
				MyFloat myFloat = cameraChangeData.curves.Evaluate(num);
				Vector3 vector = cameraChangeData.origionV3Data + (cameraChangeData.targetV3Data - cameraChangeData.origionV3Data) * myFloat;
				m_Owner.transposer.m_XDamping = vector.x;
				m_Owner.transposer.m_YDamping = vector.y;
				m_Owner.transposer.m_ZDamping = vector.z;
			}
		}
	}

	private void UpdateOffset()
	{
		CameraChangeData cameraChangeData = behaviorDatas.get_Item(2);
		if (!cameraChangeData.over)
		{
			if (cameraChangeData.unscaleTime)
			{
				cameraChangeData.remainTime += TimeManager.globalDeltaTime;
			}
			else
			{
				cameraChangeData.remainTime += TimeManager.globalDeltaTime;
			}
			if (cameraChangeData.remainTime >= cameraChangeData.maxTime)
			{
				m_Owner.transposer.m_TrackedObjectOffset = cameraChangeData.targetV3Data;
				cameraChangeData.callback?.Invoke(obj: true);
				cameraChangeData.callback = null;
				cameraChangeData.over = true;
			}
			else
			{
				float num = cameraChangeData.remainTime / cameraChangeData.maxTime;
				MyFloat myFloat = cameraChangeData.curves.Evaluate(num);
				m_Owner.transposer.m_TrackedObjectOffset = Vector3.Lerp(cameraChangeData.origionV3Data, cameraChangeData.targetV3Data, myFloat);
			}
		}
	}

	private void UpdateCameraOffset()
	{
		CameraChangeData cameraChangeData = behaviorDatas.get_Item(12);
		if (!cameraChangeData.over)
		{
			if (cameraChangeData.unscaleTime)
			{
				cameraChangeData.remainTime += TimeManager.globalDeltaTime;
			}
			else
			{
				cameraChangeData.remainTime += TimeManager.globalDeltaTime;
			}
			if (cameraChangeData.remainTime >= cameraChangeData.maxTime)
			{
				m_Owner.cinemachineCameraOffset.m_Offset = cameraChangeData.targetV3Data;
				cameraChangeData.callback?.Invoke(obj: true);
				cameraChangeData.callback = null;
				cameraChangeData.over = true;
			}
			else
			{
				float num = cameraChangeData.remainTime / cameraChangeData.maxTime;
				MyFloat myFloat = cameraChangeData.curves.Evaluate(num);
				m_Owner.cinemachineCameraOffset.m_Offset = Vector3.Lerp(cameraChangeData.origionV3Data, cameraChangeData.targetV3Data, myFloat);
			}
		}
	}

	private void UpdateRotateX()
	{
		int key = 4;
		CameraChangeData cameraChangeData = behaviorDatas.get_Item(key);
		if (cameraChangeData.over)
		{
			return;
		}
		if (cameraChangeData.unscaleTime)
		{
			cameraChangeData.remainTime += TimeManager.globalDeltaTime;
		}
		else
		{
			cameraChangeData.remainTime += TimeManager.globalDeltaTime;
		}
		if (cameraChangeData.remainTime >= cameraChangeData.maxTime)
		{
			m_Owner.pov.m_HorizontalAxis.Value = cameraChangeData.targetIntData;
			cameraChangeData.callback?.Invoke(obj: true);
			cameraChangeData.callback = null;
			cameraChangeData.over = true;
			return;
		}
		if (Mathf.Abs(m_Owner.pov.m_HorizontalAxis.m_InputAxisValue) > (Application.isPlaying ? BattleConfigManager.Data.cameraResetMouseIgnoreSpeed : BattleConfigData.EditorData.cameraResetMouseIgnoreSpeed))
		{
			cameraChangeData.callback?.Invoke(obj: false);
			cameraChangeData.callback = null;
			cameraChangeData.over = true;
			return;
		}
		m_Owner.pov.m_HorizontalAxis.m_InputAxisValue = 0f;
		float num = cameraChangeData.remainTime / cameraChangeData.maxTime;
		MyFloat myFloat = cameraChangeData.curves.Evaluate(num);
		float num2 = cameraChangeData.targetIntData - cameraChangeData.origionIntData;
		if (num2 > 180f)
		{
			num2 -= 360f;
		}
		else if (num2 < -180f)
		{
			num2 += 360f;
		}
		MyFloat myFloat2 = cameraChangeData.origionIntData + num2 * myFloat;
		m_Owner.pov.m_HorizontalAxis.Value = myFloat2;
	}

	private void UpdateRotateY()
	{
		int key = 5;
		CameraChangeData cameraChangeData = behaviorDatas.get_Item(key);
		if (cameraChangeData.over)
		{
			return;
		}
		if (cameraChangeData.unscaleTime)
		{
			cameraChangeData.remainTime += TimeManager.globalDeltaTime;
		}
		else
		{
			cameraChangeData.remainTime += TimeManager.globalDeltaTime;
		}
		if (cameraChangeData.remainTime >= cameraChangeData.maxTime)
		{
			m_Owner.pov.m_VerticalAxis.Value = cameraChangeData.targetIntData;
			cameraChangeData.callback?.Invoke(obj: true);
			cameraChangeData.callback = null;
			cameraChangeData.over = true;
			return;
		}
		if (Mathf.Abs(m_Owner.pov.m_VerticalAxis.m_InputAxisValue) > (Application.isPlaying ? BattleConfigManager.Data.cameraResetMouseIgnoreSpeed : BattleConfigData.EditorData.cameraResetMouseIgnoreSpeed))
		{
			cameraChangeData.callback?.Invoke(obj: false);
			cameraChangeData.callback = null;
			cameraChangeData.over = true;
			return;
		}
		m_Owner.pov.m_VerticalAxis.m_InputAxisValue = 0f;
		float num = cameraChangeData.remainTime / cameraChangeData.maxTime;
		MyFloat myFloat = cameraChangeData.curves.Evaluate(num);
		float num2 = cameraChangeData.targetIntData - cameraChangeData.origionIntData;
		if (num2 > 180f)
		{
			num2 -= 360f;
		}
		else if (num2 < -180f)
		{
			num2 += 360f;
		}
		MyFloat myFloat2 = cameraChangeData.origionIntData + num2 * myFloat;
		m_Owner.pov.m_VerticalAxis.Value = myFloat2;
	}

	private void UpdateScreenX()
	{
		int key = 10;
		CameraChangeData cameraChangeData = behaviorDatas.get_Item(key);
		if (!cameraChangeData.over)
		{
			if (cameraChangeData.unscaleTime)
			{
				cameraChangeData.remainTime += TimeManager.globalDeltaTime;
			}
			else
			{
				cameraChangeData.remainTime += TimeManager.globalDeltaTime;
			}
			if (cameraChangeData.remainTime >= cameraChangeData.maxTime)
			{
				m_Owner.transposer.m_ScreenX = cameraChangeData.targetIntData;
				cameraChangeData.callback?.Invoke(obj: true);
				cameraChangeData.over = true;
			}
			else
			{
				float num = cameraChangeData.remainTime / cameraChangeData.maxTime;
				MyFloat myFloat = cameraChangeData.curves.Evaluate(num);
				MyFloat myFloat2 = cameraChangeData.origionIntData + (cameraChangeData.targetIntData - cameraChangeData.origionIntData) * myFloat;
				m_Owner.transposer.m_ScreenX = myFloat2;
			}
		}
	}

	private void UpdateScreenY()
	{
		int key = 11;
		CameraChangeData cameraChangeData = behaviorDatas.get_Item(key);
		if (!cameraChangeData.over)
		{
			if (cameraChangeData.unscaleTime)
			{
				cameraChangeData.remainTime += TimeManager.globalDeltaTime;
			}
			else
			{
				cameraChangeData.remainTime += TimeManager.globalDeltaTime;
			}
			if (cameraChangeData.remainTime >= cameraChangeData.maxTime)
			{
				m_Owner.transposer.m_ScreenY = cameraChangeData.targetIntData;
				cameraChangeData.callback?.Invoke(obj: true);
				cameraChangeData.over = true;
			}
			else
			{
				float num = cameraChangeData.remainTime / cameraChangeData.maxTime;
				MyFloat myFloat = cameraChangeData.curves.Evaluate(num);
				MyFloat myFloat2 = cameraChangeData.origionIntData + (cameraChangeData.targetIntData - cameraChangeData.origionIntData) * myFloat;
				m_Owner.transposer.m_ScreenY = myFloat2;
			}
		}
	}

	private void UpdateVerticalSpeed()
	{
		int key = 13;
		CameraChangeData cameraChangeData = behaviorDatas.get_Item(key);
		if (!cameraChangeData.over)
		{
			if (cameraChangeData.unscaleTime)
			{
				cameraChangeData.remainTime += TimeManager.globalDeltaTime;
			}
			else
			{
				cameraChangeData.remainTime += TimeManager.globalDeltaTime;
			}
			if (cameraChangeData.remainTime >= cameraChangeData.maxTime)
			{
				m_Owner.pov.m_VerticalAxis.m_MaxSpeed = cameraChangeData.targetIntData;
				cameraChangeData.callback?.Invoke(obj: true);
				cameraChangeData.over = true;
			}
			else
			{
				float num = cameraChangeData.remainTime / cameraChangeData.maxTime;
				MyFloat myFloat = cameraChangeData.curves.Evaluate(num);
				MyFloat myFloat2 = cameraChangeData.origionIntData + (cameraChangeData.targetIntData - cameraChangeData.origionIntData) * myFloat;
				m_Owner.pov.m_VerticalAxis.m_MaxSpeed = myFloat2;
			}
		}
	}

	private void UpdateHorizontalSpeed()
	{
		int key = 14;
		CameraChangeData cameraChangeData = behaviorDatas.get_Item(key);
		if (!cameraChangeData.over)
		{
			if (cameraChangeData.unscaleTime)
			{
				cameraChangeData.remainTime += TimeManager.globalDeltaTime;
			}
			else
			{
				cameraChangeData.remainTime += TimeManager.globalDeltaTime;
			}
			if (cameraChangeData.remainTime >= cameraChangeData.maxTime)
			{
				m_Owner.pov.m_HorizontalAxis.m_MaxSpeed = cameraChangeData.targetIntData;
				cameraChangeData.callback?.Invoke(obj: true);
				cameraChangeData.over = true;
			}
			else
			{
				float num = cameraChangeData.remainTime / cameraChangeData.maxTime;
				MyFloat myFloat = cameraChangeData.curves.Evaluate(num);
				MyFloat myFloat2 = cameraChangeData.origionIntData + (cameraChangeData.targetIntData - cameraChangeData.origionIntData) * myFloat;
				m_Owner.pov.m_HorizontalAxis.m_MaxSpeed = myFloat2;
			}
		}
	}

	private void UpdateDutch()
	{
		int key = 6;
		CameraChangeData cameraChangeData = behaviorDatas.get_Item(key);
		if (!cameraChangeData.over)
		{
			if (cameraChangeData.unscaleTime)
			{
				cameraChangeData.remainTime += TimeManager.globalDeltaTime;
			}
			else
			{
				cameraChangeData.remainTime += TimeManager.globalDeltaTime;
			}
			if (cameraChangeData.remainTime >= cameraChangeData.maxTime)
			{
				m_Owner.cineMachineCamera.m_Lens.Dutch = cameraChangeData.targetIntData;
				cameraChangeData.callback?.Invoke(obj: true);
				cameraChangeData.callback = null;
				cameraChangeData.over = true;
			}
			else
			{
				float num = cameraChangeData.remainTime / cameraChangeData.maxTime;
				MyFloat myFloat = cameraChangeData.curves.Evaluate(num);
				MyFloat myFloat2 = cameraChangeData.origionIntData + (cameraChangeData.targetIntData - cameraChangeData.origionIntData) * myFloat;
				m_Owner.cineMachineCamera.m_Lens.Dutch = myFloat2;
			}
		}
	}

	private void UpdateFOV()
	{
		int key = 7;
		CameraChangeData cameraChangeData = behaviorDatas.get_Item(key);
		if (!cameraChangeData.over)
		{
			if (cameraChangeData.unscaleTime)
			{
				cameraChangeData.remainTime += TimeManager.globalDeltaTime;
			}
			else
			{
				cameraChangeData.remainTime += TimeManager.globalDeltaTime;
			}
			if (cameraChangeData.remainTime >= cameraChangeData.maxTime)
			{
				m_Owner.cineMachineCamera.m_Lens.FieldOfView = cameraChangeData.targetIntData;
				cameraChangeData.callback?.Invoke(obj: true);
				cameraChangeData.callback = null;
				cameraChangeData.over = true;
			}
			else
			{
				float num = cameraChangeData.remainTime / cameraChangeData.maxTime;
				MyFloat myFloat = cameraChangeData.curves.Evaluate(num);
				MyFloat myFloat2 = cameraChangeData.origionIntData + (cameraChangeData.targetIntData - cameraChangeData.origionIntData) * myFloat;
				m_Owner.cineMachineCamera.m_Lens.FieldOfView = myFloat2;
			}
		}
	}

	private void UpdateVerticalUpperLimit()
	{
		int key = 8;
		CameraChangeData cameraChangeData = behaviorDatas.get_Item(key);
		if (!cameraChangeData.over)
		{
			if (cameraChangeData.unscaleTime)
			{
				cameraChangeData.remainTime += TimeManager.globalDeltaTime;
			}
			else
			{
				cameraChangeData.remainTime += TimeManager.globalDeltaTime;
			}
			if (cameraChangeData.remainTime >= cameraChangeData.maxTime)
			{
				m_Owner.pov.m_VerticalAxis.m_MaxValue = cameraChangeData.targetIntData;
				cameraChangeData.callback?.Invoke(obj: true);
				cameraChangeData.callback = null;
				cameraChangeData.over = true;
			}
			else
			{
				float num = cameraChangeData.remainTime / cameraChangeData.maxTime;
				MyFloat myFloat = cameraChangeData.curves.Evaluate(num);
				MyFloat myFloat2 = cameraChangeData.origionIntData + (cameraChangeData.targetIntData - cameraChangeData.origionIntData) * myFloat;
				m_Owner.pov.m_VerticalAxis.m_MaxValue = myFloat2;
			}
		}
	}

	private void UpdateVerticalLowerLimit()
	{
		int key = 9;
		CameraChangeData cameraChangeData = behaviorDatas.get_Item(key);
		if (!cameraChangeData.over)
		{
			if (cameraChangeData.unscaleTime)
			{
				cameraChangeData.remainTime += TimeManager.globalDeltaTime;
			}
			else
			{
				cameraChangeData.remainTime += TimeManager.globalDeltaTime;
			}
			if (cameraChangeData.remainTime >= cameraChangeData.maxTime)
			{
				m_Owner.pov.m_VerticalAxis.m_MinValue = cameraChangeData.targetIntData;
				cameraChangeData.callback?.Invoke(obj: true);
				cameraChangeData.callback = null;
				cameraChangeData.over = true;
			}
			else
			{
				float num = cameraChangeData.remainTime / cameraChangeData.maxTime;
				MyFloat myFloat = cameraChangeData.curves.Evaluate(num);
				MyFloat myFloat2 = cameraChangeData.origionIntData + (cameraChangeData.targetIntData - cameraChangeData.origionIntData) * myFloat;
				m_Owner.pov.m_VerticalAxis.m_MinValue = myFloat2;
			}
		}
	}
}
