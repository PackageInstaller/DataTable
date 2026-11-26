using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TWeapon
{
	public int id { get; private set; }

	public LangString name { get; private set; }

	public int weaponSkill { get; private set; }

	public List<string> avatar { get; private set; }

	public int avatarCount { get; private set; }
}
