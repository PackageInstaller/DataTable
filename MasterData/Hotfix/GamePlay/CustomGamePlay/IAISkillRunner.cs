namespace CustomGamePlay;

public interface IAISkillRunner
{
	void OnUpdateSkill(float deltaTime);

	string GetSkillIDStr();
}
