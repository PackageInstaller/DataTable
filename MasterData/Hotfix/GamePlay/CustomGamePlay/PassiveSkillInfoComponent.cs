using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class PassiveSkillInfoComponent : BaseComponent
{
	public Dictionary<CommandID, PassiveEventListenerBase> ListenerKV = new Dictionary<CommandID, PassiveEventListenerBase>();

	public Dictionary<ESkillActionType, SkillActionBase> SkillActionTypeToClass = new Dictionary<ESkillActionType, SkillActionBase>();

	public override void OnReset()
	{
		ListenerKV.Clear();
		SkillActionTypeToClass.Clear();
	}
}
