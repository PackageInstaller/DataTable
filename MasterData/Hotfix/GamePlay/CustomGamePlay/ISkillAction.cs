using cfg.common;

namespace CustomGamePlay;

public interface ISkillAction
{
	void Execute(uint entityId, uint senderID, uint casterId, SkillActionConfig skillActionConfig, FSkillActionExecuteParam executeParam);
}
