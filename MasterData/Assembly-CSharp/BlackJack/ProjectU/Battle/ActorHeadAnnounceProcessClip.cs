using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class ActorHeadAnnounceProcessClip : ProcessClip
{
	public int m_actorId;

	public int m_skillId;

	public int m_newSkillId;

	public int m_newSkillParentId;

	public bool m_isNeedSceneDark;

	public SkillTypeEnum m_skillType;

	public static ActorHeadAnnounceProcessClip Create(int p1, int p2, int p3, int p4, bool p5, SkillTypeEnum p6)
	{
		ActorHeadAnnounceProcessClip actorHeadAnnounceProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ActorHeadAnnounceProcessClip>();
		actorHeadAnnounceProcessClip.m_actorId = p1;
		actorHeadAnnounceProcessClip.m_skillId = p2;
		actorHeadAnnounceProcessClip.m_newSkillId = p3;
		actorHeadAnnounceProcessClip.m_newSkillParentId = p4;
		actorHeadAnnounceProcessClip.m_isNeedSceneDark = p5;
		actorHeadAnnounceProcessClip.m_skillType = p6;
		return actorHeadAnnounceProcessClip;
	}

	protected override void OnStartClip()
	{
		if (isInstant)
		{
			End();
			return;
		}
		int p = 0;
		if (m_skillType == SkillTypeEnum.PositiveSkill)
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(m_skillId);
			if (configDataSkillInfo != null)
			{
				p = configDataSkillInfo.SkillSwap;
			}
		}
		else if (m_skillType == SkillTypeEnum.PassiveSkill)
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(m_skillId);
			if (configDataPassiveSkillInfo != null)
			{
				p = configDataPassiveSkillInfo.SkillSwap;
			}
		}
		ConfigDataSkillSwapInfo configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(p);
		if (configDataSkillSwapInfo == null || !configDataSkillSwapInfo.IsShowAnnounce)
		{
			End();
			return;
		}
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(m_actorId);
		if (sceneActor == null)
		{
			End();
			return;
		}
		EAnnounceType p2 = ((m_skillType == SkillTypeEnum.PositiveSkill) ? EAnnounceType.SkillChange : EAnnounceType.PassiveSkillChange);
		int p3 = ((m_newSkillParentId != 0) ? m_newSkillParentId : m_newSkillId);
		BattleHelper._0024Fvb(sceneActor, "SkillAnnounce", null, m_isNeedSceneDark, p2, m_skillId, p3, p8: false, ProcessType.ProcessType_None, End).Start();
	}
}
