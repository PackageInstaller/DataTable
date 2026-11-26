using System;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TDialogue_battle
{
	public int id { get; private set; }

	public LangString speakerName { get; private set; }

	public LangString content { get; private set; }

	public string voice { get; private set; }

	public MyFloat rank { get; private set; }
}
