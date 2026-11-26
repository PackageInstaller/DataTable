using Azur.Core.MMap;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(20)]
public class JumpStrikeBehavior : SkillBehaviorBase, ISkillLoop
{
	private EntityHandle m_entity;

	private ConfigJumpStrikeBehaviorData m_data;

	private MyFloat m_fallSpeed = 0;

	private MyFloat m_accelerateTime = 0;

	private MyFloat m_currentTime = 0;

	private MyFloat m_currentSpeed = 0;

	private ConfigMyCurve m_speedCurve;

	private bool m_break;

	private bool m_finished;

	private bool m_ignoreSlide;

	private int m_moveModeId;

	private int STUCK_FRAME_THRESHOLD = 6;

	private const float STUCK_DISTANCE_SQR = 0.0001f;

	private Vector3 m_lastPosition;

	private int m_stuckFrames;

	public override string behaviorName { get; set; } = "JumpStrikeBehavior";

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.PreFrameUpdate;

	public bool WaitToLoop { get; set; }

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_entity = entity;
		m_data = data.ReadAs<ConfigJumpStrikeBehaviorData>();
		m_fallSpeed = m_data.fallSpeed;
		m_accelerateTime = m_data.accelerateTime;
		m_speedCurve = m_data.speedCurve;
	}

	public override void Start()
	{
		base.Start();
		m_break = false;
		m_finished = false;
		m_currentTime = 0;
		m_currentSpeed = 0;
		if (m_moveModeId != -1)
		{
			m_entity.GetEntity<AliveEntity>().state.UnSetStateMoveRotateMode(EFsmStateType.Skill, m_moveModeId);
			m_moveModeId = -1;
		}
		m_moveModeId = m_entity.GetEntity<AliveEntity>().state.SetStateMoveRotateMode(ESettingType.JumpStrike, EFsmStateType.Skill, MoveRotateModeBehaviorData.ECombineType.Cover, EFsmCharacterVelocityType.Translate);
		m_ignoreSlide = m_entity.GetEntity<AliveEntity>().data.moveProperty.IgnoreSlide;
		m_entity.GetEntity<AliveEntity>().data.moveProperty.SetIgnoreSlide(_ignoreSlide: false);
		if (m_entity.GetEntity<AliveEntity>().data.isMainControl)
		{
			m_lastPosition = m_entity.GetEntity<AliveEntity>().characterMovement.updatedPosition;
			m_stuckFrames = 0;
			STUCK_FRAME_THRESHOLD = Mathf.Min(6, endFrame - startFrame);
		}
	}

	public override void Update(int frame)
	{
		base.Update(frame);
		if (m_finished)
		{
			return;
		}
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity.data.characterControlProperty.IsRealGrounded() || entity.data.characterControlProperty.IsInWater())
		{
			m_break = true;
		}
		if (m_entity.GetEntity<AliveEntity>().data.isMainControl)
		{
			Vector3 updatedPosition = entity.characterMovement.updatedPosition;
			if ((updatedPosition - m_lastPosition).sqrMagnitude < 0.0001f)
			{
				m_stuckFrames++;
				if (m_stuckFrames >= STUCK_FRAME_THRESHOLD)
				{
					m_break = true;
				}
			}
			else
			{
				m_stuckFrames = 0;
			}
			m_lastPosition = updatedPosition;
		}
		m_currentTime += (MyFloat)TimeManager.fixedDeltaTime;
		m_currentSpeed = m_speedCurve.Evaluate(m_currentTime / m_accelerateTime) * m_fallSpeed;
		entity.characterMovement.velocity = m_currentSpeed * Vector3.down;
		entity.data.skillProperty.translateSpeed += entity.characterMovement.velocity;
		SkillProperty skillProperty = entity.data.skillProperty;
		skillProperty.accumulatedVelocity = skillProperty.accumulatedVelocity;
		entity.data.skillProperty.hasTranslate = true;
	}

	public void UpdateTime(float deltaTime)
	{
	}

	public override void LateUpdate(int frame)
	{
		base.LateUpdate(frame);
	}

	public override void End()
	{
		base.End();
		m_entity.GetEntity<AliveEntity>().data.moveProperty.SetIgnoreSlide(m_ignoreSlide);
		if (m_moveModeId != -1)
		{
			m_entity.GetEntity<AliveEntity>()?.state?.UnSetStateMoveRotateMode(EFsmStateType.Skill, m_moveModeId);
			m_moveModeId = -1;
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		m_entity = null;
		m_data = default;
	}

	public int Goto()
	{
		return m_data.startFrame;
	}

	public bool CanLoop()
	{
		if (m_finished)
		{
			return false;
		}
		return true;
	}

	public bool Break()
	{
		if (m_finished)
		{
			return false;
		}
		if (m_break)
		{
			m_finished = true;
			return true;
		}
		return m_break;
	}
}
