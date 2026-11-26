using System;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleRogueSkillLearnParams : UIOptions
{
	public RogueSkill skillData;

	public Action onCloseCallback;

	public override void OnReset()
	{
		base.OnReset();
		skillData = null;
	}
}
