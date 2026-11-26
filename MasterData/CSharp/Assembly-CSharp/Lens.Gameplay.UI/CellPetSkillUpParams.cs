using System.Collections.Generic;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellPetSkillUpParams : UIOptions
{
	public int index;

	public string skillLv;

	public string skillNextLv;

	public string skillName;

	public string itemIcon;

	public List<int> skillElement;

	public override void OnReset()
	{
		index = 0;
		skillLv = null;
		skillNextLv = null;
		skillName = null;
		itemIcon = null;
		skillElement = null;
	}
}
