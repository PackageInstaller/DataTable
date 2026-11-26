using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class cellSkillEntryItemParams : UIOptions
{
	public int skillLv;

	public string originSkillDesc;

	public string skillDesc;

	public bool bLock;

	public bool bSel;

	public bool bNeedCompare;

	public bool isLower;

	public bool isUpper;

	public override void OnReset()
	{
		base.OnReset();
		skillLv = 0;
		skillDesc = "";
		bSel = false;
		isLower = false;
		isUpper = false;
	}
}
