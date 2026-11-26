using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellSoulEssenceSkillItemParams : UIOptions
{
	public int id;

	public int skillEntryId;

	public int skillLv;

	public string name;

	public bool locked;

	public bool bExclusive;

	public int Profession;

	public int nextSkillLv;

	public ulong heroGuid;

	public string skillDesc;

	public bool bNeedCompare;
}
