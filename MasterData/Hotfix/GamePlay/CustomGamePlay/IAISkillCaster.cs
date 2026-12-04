namespace CustomGamePlay;

public interface IAISkillCaster : IAISkillRunner
{
	bool ReleaseSkill(FAISkillReleaseData skillNotifyData);

	bool StopSkill(string skillName);

	bool StopSkillByHash(int hash);
}
