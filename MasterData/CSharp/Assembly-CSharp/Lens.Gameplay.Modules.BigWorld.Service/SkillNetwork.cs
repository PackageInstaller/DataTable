using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.WorldElapse;
using Gameplay.Modules.BigWorld.Core.Enum;
using Gameplay.Modules.BigWorld.Core.Synchronizing;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Service;

public class SkillNetwork : BaseNetwork
{
	public override void InitNetwork(EntityHandle entityHandle)
	{
		base.InitNetwork(entityHandle);
		m_entity.handler.skillEventHandler.RegisterSkillStartHandler(OnSkillStartEvent);
		m_entity.handler.skillEventHandler.RegisterSkillStopHandler(OnSkillStopEvent);
	}

	public override void Dispose()
	{
		if (m_entity != null)
		{
			m_entity.handler.skillEventHandler.RemoveSkillStartHandle(OnSkillStartEvent);
			m_entity.handler.skillEventHandler.RemoveSkillStopHandler(OnSkillStopEvent);
			base.Dispose();
		}
	}

	private void OnSkillStopEvent(SkillStopInfo info)
	{
		if (CanSendMessage())
		{
			ServiceProxy.Instance.Get<SkillService>().SendSkillStop(m_entity.data.UUID, info.skillId, info.verifyInfo);
		}
	}

	private bool CanSendMessage()
	{
		if (AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.Monster) && !KiboDuelAPI.IsInKiBoDuel())
		{
			return false;
		}
		if (m_entity.data.playerNetworkState == EPlayerNetworkState.LocalControlled)
		{
			return true;
		}
		return false;
	}

	private void OnSkillStartEvent(SkillStartInfo info)
	{
		if (CanSendMessage())
		{
			m_entity.moveNetwork?.ForceSyncMove();
			ServiceProxy.Instance.Get<SkillService>().SendSkillStart(in info);
		}
	}

	public void OnSyncSkillStart(SkillStartInfo skillStartInfo)
	{
		m_entity.handler.SkillSyncEventHandler.BroadCastSkillStartEvent(skillStartInfo);
	}

	public void OnSyncSkillStart(SyncSSkillStart skillStart)
	{
		SkillInfo skill = skillStart.skill;
		ulong num = (ulong)TimeUtility.NowMillisecond;
		float num2 = ((skill.cdTimeP > num) ? ((float)(skill.cdTimeP - num) / 1000f) : 0f);
		m_entity.handler.SkillSyncEventHandler.BroadCastSkillStartEvent(new SkillStartInfo
		{
			skillId = (int)skill.skillId,
			skillIndex = (int)skill.index,
			angle = (float)skill.angle / 100f,
			cd = num2,
			segment = (int)skill.segment,
			pos = new Vector3((float)skill.posx / 100f, (float)skill.posy / 100f, (float)skill.posz / 100f),
			targetId = skill.lockId,
			selfId = m_entity.data.UUID,
			needTimelinePerformance = skill.playTimeline
		});
		SkillProperty.Skill skill2 = m_entity.data.skillProperty.GetSkill((int)skill.skillId, ignoreMapped: true);
		if (skill2 != null)
		{
			SkillCDManager.SetSkillCoolTime(m_entity.data, skill2.id, num2);
		}
	}

	public void OnSyncSkillStop(SyncSkillStop stop)
	{
		m_entity.handler.SkillSyncEventHandler.BroadCastSkillStopEvent(new SkillStopInfo
		{
			skillId = (int)stop.skillId
		});
	}

	public void CastJointStrikeSkill(EntityHandle targetEntity)
	{
		HeroEntity obj = m_entity as HeroEntity;
		SkillUtility.CastJointStrikeSkill(pet: obj.data.petEntity.GetEntity<PetEntity>().BindHandle, hero: obj.BindHandle, lockTarget: targetEntity);
	}

	public void TeamCombineAttackTimerBegin(uint index, ulong begin, ulong end)
	{
		if (m_entity is MonsterEntity monsterEntity)
		{
			monsterEntity.GetSystem<WeaknessPointToBreakSystem>().TeamCombineAttackTimerBegin(index, begin, end);
		}
	}

	public void TeamCombineAttackTimerEnd()
	{
		if (m_entity is MonsterEntity monsterEntity)
		{
			monsterEntity.GetSystem<WeaknessPointToBreakSystem>().TeamCombineAttackTimerEnd();
		}
	}
}
