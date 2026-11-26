using Lens.Gameplay.Modules.BigWorld.Skill;

namespace Lens.Gameplay.Modules.BigWorld;

public interface ISkillEvent
{
	void OnEvent(ESkillEventType type, BaseSkillEventArgs args);
}
