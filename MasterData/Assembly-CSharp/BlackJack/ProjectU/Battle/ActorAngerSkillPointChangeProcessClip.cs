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

	public static ActorAngerSkillPointChangeProcessClip Create(int _1, int _1, SkillTypeEnum _1)
	{
		ActorAngerSkillPointChangeProcessClip actorAngerSkillPointChangeProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ActorAngerSkillPointChangeProcessClip>();
		actorAngerSkillPointChangeProcessClip.m_actorId = _1;
		actorAngerSkillPointChangeProcessClip.m_skillId = _1;
		actorAngerSkillPointChangeProcessClip.m_skillType = _1;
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
		int efxId = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_SkillAngerAddEffect);
		int num = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_SkillAngerEffectDuration);
		EfxOptions efxOptions = new EfxOptions
		{
			EfxId = efxId,
			ActorId = m_actorId,
			Offset = Vector3.zero,
			AddActorContainer = false,
			AutoRelease = true
		};
		Singleton<ParticleManager>.Instance._0024yob(efxOptions);
		DelayEnd((float)num / 1000f);
	}
}
