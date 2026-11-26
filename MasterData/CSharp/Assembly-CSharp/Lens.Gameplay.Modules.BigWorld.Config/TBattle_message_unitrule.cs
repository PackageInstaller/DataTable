using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TBattle_message_unitrule
{
	public int id { get; private set; }

	public int ruleType { get; private set; }

	public int eventType { get; private set; }

	public List<int> eventParameter { get; private set; }

	public int triggerProbability { get; private set; }

	public int blockTriggerDuration { get; private set; }

	public string eventTag { get; private set; }

	public int messageTagType { get; private set; }

	public List<string> messageId { get; private set; }

	public int messageType { get; private set; }

	public int messageTime { get; private set; }

	public int priority { get; private set; }
}
