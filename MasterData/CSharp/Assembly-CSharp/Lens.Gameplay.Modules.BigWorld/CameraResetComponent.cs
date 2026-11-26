using Azur.Gameplay.Table;
using Lens.Framework.Managers;

namespace Lens.Gameplay.Modules.BigWorld;

public class CameraResetComponent : CameraComponent
{
	private NewCameraTacticsBase m_camera;

	private float m_resetDis = BattleConfigManager.Data.resetDistance;

	private float m_resetLeftAngle = BattleConfigManager.Data.resetLeftAngle;

	private float m_resetRightAngle = BattleConfigManager.Data.resetRightAngle;

	private float m_resetUpAngle = BattleConfigManager.Data.resetUpAngle;

	private float m_resetDownAngle = BattleConfigManager.Data.resetDownAngle;

	private float m_resetTime = (float)BattleConfigManager.Data.resetTime * 0.001f;

	private MyCurve m_resetCurve = BattleConfigManager.Data.resetCurve;

	private int m_resetDisHandle = -1;

	private int m_resetHorizionHandle = -1;

	private int m_resetVertivalHandle = -1;

	private bool m_isInReset
	{
		get
		{
			if (m_resetDisHandle != -1 && m_resetHorizionHandle != -1)
			{
				return m_resetVertivalHandle != -1;
			}
			return false;
		}
	}

	public override void Init(NewCameraTacticsBase owner, object option)
	{
		base.Init(owner, option);
		m_camera = owner;
		EventManager.AddEvent(EEventType.Jump, OnStopEvent);
	}

	public override void OnEnter()
	{
		base.OnEnter();
		EventManager.AddEvent(EEventType.CastSkill, OnSkillEvent);
	}

	public override void OnExit()
	{
		base.OnExit();
		StopReset();
		EventManager.RemoveEvent(EEventType.CastSkill, OnSkillEvent);
	}

	public override void Update()
	{
		base.Update();
		if (!m_isInReset)
		{
			return;
		}
		AliveEntity entity = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
		if (entity != null)
		{
			EFsmStateType currentStateType = entity.state.GetCurrentStateType();
			if (currentStateType == EFsmStateType.Hit || currentStateType == EFsmStateType.HeavyHit || currentStateType == EFsmStateType.KnockUp || currentStateType == EFsmStateType.KnockBack || currentStateType == EFsmStateType.Move || currentStateType == EFsmStateType.Run || currentStateType == EFsmStateType.FastRun || currentStateType == EFsmStateType.FastRunTurnBack)
			{
				StopReset();
			}
		}
	}

	private void StartReset()
	{
		if (LockUtility.TargetSelectionManualPreference != LockUtility.ETargetSelectionManualPreference.CameraDirection)
		{
			PlayRotateX();
			PlayRotateY();
		}
	}

	private void OnSkillEvent(EEventType type, BaseEventArgs args)
	{
		if (!(args is CastSkillArgs castSkillArgs) || CameraManager.resetFinalIgnore || m_isInReset || !EntityManager.IsControlEntity(castSkillArgs.entityId))
		{
			return;
		}
		AliveEntity entity = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
		if (entity != null && CameraManager.IsCurrentCamera(m_camera.cameraType) && entity.data.lockTarget != null)
		{
			TDSkillsubLogic data = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(castSkillArgs.skillId);
			if (!(data == null) && (data.directionType == 2 || data.directionType == 3))
			{
				StartReset();
			}
		}
	}

	private void OnStopEvent(EEventType type, BaseEventArgs args)
	{
		if (m_isInReset)
		{
			StopReset();
		}
	}

	private void StopReset()
	{
		m_camera.StopBehavior(CameraBehaviorComponent.BehaviorEnum.ERotateX, m_resetHorizionHandle);
		m_camera.StopBehavior(CameraBehaviorComponent.BehaviorEnum.ERotateY, m_resetVertivalHandle);
	}

	private void PlayRotateX()
	{
		AliveEntity entity = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return;
		}
		float y = entity.data.transform.rotation.eulerAngles.y;
		float num = m_camera.pov.m_HorizontalAxis.Value - y;
		if (num < -180f)
		{
			num += 360f;
		}
		if (num > 180f)
		{
			num -= 360f;
		}
		float num2 = 0f;
		if (num > m_resetRightAngle)
		{
			num2 = m_resetRightAngle;
		}
		else
		{
			if (!(num < m_resetLeftAngle))
			{
				return;
			}
			num2 = m_resetLeftAngle;
		}
		num2 += y;
		m_resetHorizionHandle = m_camera.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.ERotateX, isAbsolute: true, num2, m_resetCurve, m_resetTime, unscaleTime: false, (bool succ) =>
		{
			m_resetHorizionHandle = -1;
		});
	}

	private void PlayRotateY()
	{
		float value = m_camera.pov.m_VerticalAxis.Value;
		float num = 0f;
		if (value > m_resetUpAngle)
		{
			num = m_resetUpAngle;
		}
		else
		{
			if (!(value < m_resetDownAngle))
			{
				return;
			}
			num = m_resetDownAngle;
		}
		m_resetVertivalHandle = m_camera.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.ERotateY, isAbsolute: true, num, m_resetCurve, m_resetTime, unscaleTime: false, (bool succ) =>
		{
			m_resetVertivalHandle = -1;
		});
	}
}
