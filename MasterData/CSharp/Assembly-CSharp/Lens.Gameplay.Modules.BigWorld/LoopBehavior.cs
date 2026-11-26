using Azur.Core.MMap;
using Lens.Gameplay.Modules.BigWorld.Skill;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(50)]
public class LoopBehavior : SkillBehaviorBase, ISkillLoop, ISkillEvent
{
	private int m_goToFrame;

	private bool m_cancel;

	private bool m_looping;

	private int m_entityId;

	private int m_loopCnt;

	private int m_maxLoopCnt;

	private bool m_stopImm;

	private MyFloat m_duration;

	private MyFloat m_lifeSpan;

	private LoopBehaviorData.LoopType m_loopType;

	private EntityHandle m_entity;

	private ConfigLoopBehaviorData m_data;

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.PostFrameUpdate;

	public override string behaviorName { get; set; } = "LoopBehavior";

	public bool WaitToLoop { get; set; }

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_entityId = entity.entity.data.entityId;
		m_entity = entity;
		m_cancel = false;
		ConfigLoopBehaviorData data2 = data.ReadAs<ConfigLoopBehaviorData>();
		m_goToFrame = data2.goToFrame - 1;
		m_looping = false;
		m_data = data2;
		m_loopType = data2.loopType;
		if (m_loopType == LoopBehaviorData.LoopType.Count)
		{
			m_maxLoopCnt = data2.loopParam;
		}
		else
		{
			m_duration = data2.loopParam / 1000.ToFloat();
		}
	}

	public override void Start()
	{
		base.Start();
		m_cancel = false;
		if (m_looping)
		{
			if (m_loopType == LoopBehaviorData.LoopType.Count)
			{
				m_loopCnt++;
			}
		}
		else if (m_loopType == LoopBehaviorData.LoopType.Count)
		{
			m_loopCnt = 0;
		}
		else
		{
			m_lifeSpan = m_duration;
		}
		m_looping = false;
	}

	private void RefreshLoopData()
	{
	}

	public override void Update(int frame)
	{
		base.Update(frame);
		if (m_loopType == LoopBehaviorData.LoopType.Time)
		{
			m_lifeSpan -= (MyFloat)TimeManager.fixedDeltaTime;
		}
		if (m_loopType == LoopBehaviorData.LoopType.AfterWitchTime && m_entity.entity.data.entityType == EEntityType.Hero)
		{
			HeroData heroData = m_entity.entity.data as HeroData;
			if (heroData.witchTimeLeftTime <= 0f)
			{
				heroData.SetWitchTimeLeftTime(-1f);
				m_cancel = true;
			}
		}
	}

	public void UpdateTime(float deltaTime)
	{
	}

	public override void LateUpdate(int frame)
	{
		base.LateUpdate(frame);
	}

	bool ISkillLoop.Break()
	{
		return false;
	}

	public override void End()
	{
		base.End();
		m_looping = false;
	}

	public override void OnReset()
	{
		base.OnReset();
	}

	void ISkillEvent.OnEvent(ESkillEventType type, BaseSkillEventArgs args)
	{
		if (type == ESkillEventType.CancelLastingSkill && !m_stopImm)
		{
			m_cancel = true;
		}
	}

	bool ISkillLoop.CanLoop()
	{
		m_looping = false;
		if (m_cancel)
		{
			return false;
		}
		if (m_loopType == LoopBehaviorData.LoopType.Count)
		{
			if (m_loopCnt >= m_maxLoopCnt)
			{
				return m_looping;
			}
		}
		else
		{
			if (m_loopType == LoopBehaviorData.LoopType.Time)
			{
				m_looping = m_lifeSpan > 0;
				return m_looping;
			}
			if (m_loopType == LoopBehaviorData.LoopType.AfterWitchTime && m_entity.entity.data.entityType == EEntityType.Hero)
			{
				HeroData heroData = m_entity.entity.data as HeroData;
				if (heroData.witchTimeLeftTime <= 0f)
				{
					heroData.SetWitchTimeLeftTime(-1f);
					return false;
				}
			}
		}
		m_looping = true;
		return m_looping;
	}

	int ISkillLoop.Goto()
	{
		if (m_loopType == LoopBehaviorData.LoopType.AfterWitchTime)
		{
			return m_data.startFrame;
		}
		return m_goToFrame;
	}
}
