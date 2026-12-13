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

	public static ActorHeadAnnounceProcessClip Create(int _1, int _1, int _1, int _1, bool _1, SkillTypeEnum _1)
	{
		ActorHeadAnnounceProcessClip actorHeadAnnounceProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ActorHeadAnnounceProcessClip>();
		actorHeadAnnounceProcessClip.m_actorId = _1;
		actorHeadAnnounceProcessClip.m_skillId = _1;
		actorHeadAnnounceProcessClip.m_newSkillId = _1;
		actorHeadAnnounceProcessClip.m_newSkillParentId = _1;
		actorHeadAnnounceProcessClip.m_isNeedSceneDark = _1;
		actorHeadAnnounceProcessClip.m_skillType = _1;
		return actorHeadAnnounceProcessClip;
	}

	protected override void OnStartClip()
	{
		if (isInstant)
		{
			End();
			return;
		}
		int num = 0;
		if (m_skillType == SkillTypeEnum.PositiveSkill)
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(m_skillId);
			if (configDataSkillInfo != null)
			{
				num = configDataSkillInfo.SkillSwap;
			}
		}
		else if (m_skillType == SkillTypeEnum.PassiveSkill)
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(m_skillId);
			if (configDataPassiveSkillInfo != null)
			{
				num = configDataPassiveSkillInfo.SkillSwap;
			}
		}
		ConfigDataSkillSwapInfo configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(num);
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
		EAnnounceType eAnnounceType = ((m_skillType == SkillTypeEnum.PositiveSkill) ? EAnnounceType.SkillChange : EAnnounceType.PassiveSkillChange);
		int num2 = ((m_newSkillParentId != 0) ? m_newSkillParentId : m_newSkillId);
		BattleHelper._0024yub(sceneActor, "SkillAnnounce", null, m_isNeedSceneDark, eAnnounceType, m_skillId, num2, _1: false, ProcessType.ProcessType_None, End).Start();
	}
}
