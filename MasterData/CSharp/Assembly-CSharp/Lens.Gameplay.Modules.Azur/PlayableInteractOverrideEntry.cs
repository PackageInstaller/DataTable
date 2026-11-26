using System;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public struct PlayableInteractOverrideEntry
{
	public int interactId;

	public string btnName;

	public string btnIcon;

	public int range;

	public bool playAnim;

	public string interactParam;
}
