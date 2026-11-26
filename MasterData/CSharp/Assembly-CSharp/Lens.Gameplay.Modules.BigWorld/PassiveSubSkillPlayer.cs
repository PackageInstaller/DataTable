using Azur.Core.MMap;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PassiveSubSkillPlayer : ISubSkillPlayer
{
	private int m_frameCount;

	public override void Start(CustomBattleVerifyInfo verifyInfo)
	{
		if (m_running)
		{
			Stop();
		}
		m_activePreFrameUpdateBehaviors.Clear();
		m_activePostFrameUpdateBehaviors.Clear();
		m_activePostFrameTimeUpdateBehaviors.Clear();
		m_skillInterruptBehaviors.Clear();
		if (m_data.isMainControl)
		{
			SkillService skillService = ServiceProxy.Instance.Get<SkillService>();
			SkillStartInfo skillStartInfo = new SkillStartInfo
			{
				skillId = parentSkillId,
				skillIndex = 0,
				angle = 0f,
				cd = 0f,
				segment = 0,
				pos = m_entity.GetEntity<AliveEntity>().transform.position,
				targetId = 0uL,
				selfId = m_entity.GetEntity<AliveEntity>().data.UUID,
				skillVerifyInfo = verifyInfo
			};
			skillService.SendSkillStart(in skillStartInfo);
		}
		m_running = true;
		m_loop = false;
		m_stop = false;
		m_curFrame = m_targetFrame;
		detectTarget = m_data.lockTarget;
		foreach (ConfigFrameCountData item in m_playerData.frameCountDict)
		{
			m_frameCount = item.frameCount;
		}
		m_entity.GetEntity<AliveEntity>().SetPassiveSkillEffectVisible(active: true);
		RunBehaviorsAtFrame(m_curFrame, skillStart: true);
	}

	public override void Stop()
	{
		ServiceProxy.Instance.Get<SkillService>().SendSkillStop(m_entity.GetEntity<AliveEntity>().data.UUID, parentSkillId, skillVerifyInfo);
		m_entity.GetEntity<AliveEntity>().SetPassiveSkillEffectVisible(active: false);
		m_curFrame = 0;
		m_running = false;
		StopAllBehaviors();
		m_loop = false;
		m_stop = false;
	}

	public override void Update(float deltaTime)
	{
		m_currentFrameTime = m_remainder + m_entity.GetEntity<AliveEntity>().timeScale * deltaTime;
		m_isMainPlayer = false;
		if (m_isHero && EntityManager.ControllingEntity != null)
		{
			m_isMainPlayer = EntityManager.ControllingEntity.entity.data.entityId == m_data.entityId;
		}
		UpdateFrame(m_currentFrameTime, m_entity.GetEntity<AliveEntity>().timeScale * deltaTime);
	}

	protected override bool LateUpdate()
	{
		for (int i = 0; i < m_skillLoopBehaviors.Count; i++)
		{
			LateUpdateBehavior(m_skillLoopBehaviors.get_Item(i));
		}
		return m_curFrame < m_frameCount;
	}

	protected override void UpdateFrame(float time, float deltaTime)
	{
		m_remainder = time % TimeManager.fixedDeltaTime;
		int num = Mathf.RoundToInt((time - m_remainder) / TimeManager.fixedDeltaTime);
		if (num > TimeManager.maxFixedUpdateFrame)
		{
			num--;
			m_remainder += TimeManager.fixedDeltaTime;
		}
		m_isMainPlayer = false;
		if (m_isHero && EntityManager.ControllingEntity != null)
		{
			m_isMainPlayer = EntityManager.ControllingEntity.entity.data.entityId == m_data.entityId;
		}
		for (int i = 0; i < num; i++)
		{
			m_curFrame++;
			RunBehaviorsAtFrame(m_curFrame, skillStart: false);
			UpdateActiveBehaviors(m_activePreFrameUpdateBehaviors);
			UpdateActiveBehaviors(m_activePostFrameUpdateBehaviors);
			for (int j = 0; j < m_activePostFrameTimeUpdateBehaviors.Count; j++)
			{
				ISkillBehavior skillBehavior = m_activePostFrameTimeUpdateBehaviors.get_Item(j);
				if (skillBehavior.isStart)
				{
					if (BehaviorIsEnd(skillBehavior))
					{
						float deltaTime2 = (float)(i + 1) * TimeManager.fixedDeltaTime;
						skillBehavior.UpdateTime(deltaTime2, m_curFrame);
					}
					else if (i + 1 >= num)
					{
						float deltaTime3 = (float)num * TimeManager.fixedDeltaTime;
						skillBehavior.UpdateTime(deltaTime3, m_curFrame);
					}
				}
			}
			if (m_curFrame >= 0)
			{
				bool flag = CheckInterrupt();
				if (flag)
				{
					LateUpdate();
				}
				if (!(flag & (m_curFrame < m_frameCount)))
				{
					OnStopSkill();
					break;
				}
				continue;
			}
			break;
		}
	}

	protected override void UpdateBehaviors(int k, ISkillBehavior behavior)
	{
		if (behavior.startFrame > m_curFrame || behavior.endFrame < m_curFrame)
		{
			return;
		}
		if (!behavior.isStart && behavior.startFrame == m_curFrame)
		{
			if (behavior.isMainControlBehavior)
			{
				if (m_isMainPlayer)
				{
					behavior.tempIndex = k;
					behavior.isStart = true;
					behavior.Start();
				}
			}
			else
			{
				behavior.tempIndex = k;
				behavior.isStart = true;
				behavior.Start();
			}
		}
		if (behavior.isStart)
		{
			behavior.Update(m_curFrame);
		}
	}

	protected override void UpdateBehaviorsByTime(int k, ISkillBehavior behavior, float deltaTime)
	{
		if (behavior.startFrame > m_curFrame || behavior.endFrame < m_curFrame)
		{
			return;
		}
		if (!behavior.isStart && behavior.startFrame == m_curFrame)
		{
			if (behavior.isMainControlBehavior)
			{
				if (m_isMainPlayer)
				{
					behavior.tempIndex = k;
					behavior.isStart = true;
					behavior.Start();
				}
			}
			else
			{
				behavior.tempIndex = k;
				behavior.isStart = true;
				behavior.Start();
			}
		}
		if (behavior.isStart)
		{
			behavior.UpdateTime(deltaTime, m_curFrame);
		}
	}

	private void OnStopSkill()
	{
		using PassiveSkillStopTransmitArgs passiveSkillStopTransmitArgs = ClassManager.Get<PassiveSkillStopTransmitArgs>();
		passiveSkillStopTransmitArgs.skillId = parentSkillId;
		m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.PassiveSkillStop, passiveSkillStopTransmitArgs);
	}
}
