using System;
using UnityEngine;

namespace DarkSpace;

[Serializable]
public class DzCameraActionEvent
{
	[Serializable]
	public enum CameraAction
	{
		无操作,
		跟随目标,
		位置变化,
		角度变化,
		视角距离变化,
		解锁目标表现,
		锁定目标表现,
		镜头特效表现
	}

	public enum OJBEHDDKKKO
	{
		顺序执行,
		固定时间
	}

	[Serializable]
	public enum CameraFollowType
	{
		玩家,
		车,
		房间中心,
		动态目标,
		Npc,
		怪物,
		交互物,
		进战传参
	}

	[Serializable]
	public enum DzCameraAnimationType
	{
		St曲线,
		Vt曲线
	}

	[Serializable]
	public enum DzTransformType
	{
		偏移值,
		目标值
	}

	[Serializable]
	public enum EnterBattleParamType
	{
		Attacker,
		Defender
	}

	[SerializeField]
	private CameraAction cameraActionType;

	[SerializeField]
	private OJBEHDDKKKO cameraExecuteType;

	[Min(0f)]
	[SerializeField]
	private float startExecuteTime;

	[SerializeField]
	private CameraFollowType followType;

	[SerializeField]
	private float distance;

	[SerializeField]
	private uint followId;

	[SerializeField]
	private EnterBattleParamType cameraEnterBattleParamType;

	[SerializeField]
	private AnimationCurve animationCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[SerializeField]
	[Min(0.1f)]
	private float animationTimeLength = 1f;

	[SerializeField]
	private DzCameraAnimationType animationType;

	[SerializeField]
	private Vector3 targetPos;

	[SerializeField]
	private Vector3 posOffSet;

	[SerializeField]
	private Vector3 targetRot;

	[SerializeField]
	private Vector3 rotOffSet;

	[SerializeField]
	private DzTransformType dzCameraTransformType;

	private float _curveLength = 1f;

	private float _lastExciteTime;

	private float maxEndTime = 5f;

	public Action UnLockAction { get; private set; }

	public CameraAction CameraActionType => cameraActionType;

	public OJBEHDDKKKO CameraExecuteType => cameraExecuteType;

	public float TaskStartTime
	{
		get
		{
			if (cameraExecuteType != OJBEHDDKKKO.顺序执行)
			{
				return startExecuteTime;
			}
			return 0f;
		}
	}

	public CameraFollowType FollowType => followType;

	public float Distance => distance;

	public float TaskEndTime
	{
		get
		{
			if (CameraActionType != CameraAction.无操作)
			{
				return maxEndTime;
			}
			return startExecuteTime + animationTimeLength;
		}
	}

	public uint FollowId
	{
		get
		{
			return followId;
		}
		set
		{
			followId = value;
		}
	}

	public EnterBattleParamType CameraEnterBattleParamType => cameraEnterBattleParamType;

	public DzCameraAnimationType AnimationType => animationType;

	public Vector3 TargetPos
	{
		get
		{
			return targetPos;
		}
		set
		{
			targetPos = value;
		}
	}

	public Vector3 PosOffSet
	{
		get
		{
			return posOffSet;
		}
		set
		{
			posOffSet = value;
		}
	}

	public Vector3 TargetRot
	{
		get
		{
			return targetRot;
		}
		set
		{
			targetRot = value;
		}
	}

	public Vector3 RotOffSet
	{
		get
		{
			return rotOffSet;
		}
		set
		{
			rotOffSet = value;
		}
	}

	public DzTransformType DzCameraTransformType
	{
		get
		{
			return dzCameraTransformType;
		}
		set
		{
			dzCameraTransformType = value;
		}
	}

	private bool HKJIPGKFMOJ()
	{
		if (CameraActionType != CameraAction.锁定目标表现 && CameraActionType != CameraAction.解锁目标表现)
		{
			return CameraActionType != CameraAction.无操作;
		}
		return false;
	}

	private bool BAMFFIAJLLF()
	{
		if (OAMCHBOKMAI())
		{
			if (FollowType != CameraFollowType.怪物 && FollowType != CameraFollowType.Npc)
			{
				return FollowType == CameraFollowType.交互物;
			}
			return true;
		}
		return false;
	}

	private bool OAMCHBOKMAI()
	{
		return CameraActionType == CameraAction.跟随目标;
	}

	private bool OFIEOAMNNAB()
	{
		if (HKJIPGKFMOJ())
		{
			return CameraActionType == CameraAction.位置变化;
		}
		return false;
	}

	private void HDIIBKMJFFC()
	{
		if (animationCurve.keys.Length != 0)
		{
			_curveLength = animationCurve.keys[animationCurve.length - 1].time - animationCurve.keys[0].time;
		}
	}

	private bool FCFPEGFGKMG()
	{
		if (HKJIPGKFMOJ() && CameraActionType == CameraAction.位置变化)
		{
			return DzCameraTransformType == DzTransformType.偏移值;
		}
		return false;
	}

	private bool KNDIFOGOKPH()
	{
		if (CameraActionType != CameraAction.无操作)
		{
			return CameraExecuteType == OJBEHDDKKKO.固定时间;
		}
		return false;
	}

	private bool BGPDMNIBBHP()
	{
		return dzCameraTransformType == DzTransformType.目标值;
	}

	public void ECEMDEHOEKN(Action NFODJNOAHHA)
	{
		UnLockAction = NFODJNOAHHA;
	}

	private bool IIMMIPFOBFK()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xB1*/;
	}

	public float FMDOBPFKHJH(float OEGHJFJAFMD)
	{
		if (_lastExciteTime > OEGHJFJAFMD)
		{
			_lastExciteTime = 0f;
		}
		float num = animationCurve.Evaluate(_lastExciteTime / animationTimeLength * _curveLength);
		float num2 = animationCurve.Evaluate(OEGHJFJAFMD / animationTimeLength * _curveLength);
		if (AnimationType.Equals(DzCameraAnimationType.St曲线))
		{
			_lastExciteTime = OEGHJFJAFMD;
			return num2 - num;
		}
		return (num + num2) * (OEGHJFJAFMD - _lastExciteTime) / 2f;
	}

	private bool EIOBFDCODMF()
	{
		if (animationType == DzCameraAnimationType.St曲线 && CameraActionType != CameraAction.锁定目标表现)
		{
			return CameraActionType != CameraAction.解锁目标表现;
		}
		return false;
	}

	private bool ONPPHDEAOMH()
	{
		return CameraActionType == CameraAction.视角距离变化;
	}

	private bool EBMOJMEMHIE()
	{
		if (OAMCHBOKMAI())
		{
			return FollowType == CameraFollowType.进战传参;
		}
		return false;
	}

	private bool OPKPLBIGJCH()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xB1*/;
	}

	private bool LLCMCNLNCKO()
	{
		if (CameraActionType != CameraAction.位置变化)
		{
			return CameraActionType == CameraAction.角度变化;
		}
		return true;
	}
}
