using System;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TBattle_message
{
	public int id { get; private set; }

	public int character { get; private set; }

	public int characterType { get; private set; }

	public int messageType { get; private set; }

	public int dialogueId { get; private set; }

	public int messageTime { get; private set; }
}
