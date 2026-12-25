using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class ActorAngerSkillPointChangeProcessClip : ProcessClip
{
	public int m_actorId;

	public int m_skillId;

	public SkillTypeEnum m_skillType;

	public static ActorAngerSkillPointChangeProcessClip Create(int p1, int p2, SkillTypeEnum p3)
	{
		ActorAngerSkillPointChangeProcessClip actorAngerSkillPointChangeProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ActorAngerSkillPointChangeProcessClip>();
		actorAngerSkillPointChangeProcessClip.m_actorId = p1;
		actorAngerSkillPointChangeProcessClip.m_skillId = p2;
		actorAngerSkillPointChangeProcessClip.m_skillType = p3;
		return actorAngerSkillPointChangeProcessClip;
	}

	protected override void OnStartClip()
	{
		if (isInstant)
		{
			End();
			return;
		}
		if (BattleSceneActorManager.Instance.GetSceneActor(m_actorId) == null)
		{
			End();
			return;
		}
		int efxId = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_SkillAngerAddEffect);
		int num = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_SkillAngerEffectDuration);
		EfxOptions p = new EfxOptions
		{
			EfxId = efxId,
			ActorId = m_actorId,
			Offset = Vector3.zero,
			AddActorContainer = false,
			AutoRelease = true
		};
		Singleton<ParticleManager>.Instance._0024epb(p);
		DelayEnd((float)num / 1000f);
	}
}
