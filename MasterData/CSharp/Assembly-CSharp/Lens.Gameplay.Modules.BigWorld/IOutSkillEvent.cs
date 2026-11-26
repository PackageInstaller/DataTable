using Lens.Gameplay.Modules.BigWorld.Skill;

namespace Lens.Gameplay.Modules.BigWorld;

public interface IOutSkillEvent
{
	void OnOutEvent(ESkillEventType type, BaseSkillEventArgs args);
}
