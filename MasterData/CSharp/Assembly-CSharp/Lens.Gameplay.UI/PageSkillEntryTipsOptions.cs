using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageSkillEntryTipsOptions : UIOptions
{
	public int id;

	public int skillEntryId;

	public int Lv;

	public bool needCompare;

	public int previewSkillLv;

	public bool locked;

	public override void OnReset()
	{
		base.OnReset();
		id = 0;
		skillEntryId = 0;
		Lv = 0;
		needCompare = false;
		previewSkillLv = 0;
		locked = false;
	}
}
