using CustomGamePlay;

namespace CSnap.Client;

public interface IPassiveSkillVisualEffectHandler
{
	void OnPassiveSkillAdd_VisualEffect(PassiveSkillAddMsgArgs msgArgs);

	void OnPassiveSkillRemove_VisualEffect(PassiveSkillRemoveMsgArgs msgArgs);
}
