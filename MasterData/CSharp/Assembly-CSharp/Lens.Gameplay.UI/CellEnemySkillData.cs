using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.UI;

public class CellEnemySkillData : UIModuleOptions
{
	public LangString Name { get; set; }

	public LangString Description { get; set; }

	public new uint objIndex { get; set; }

	public new int version { get; set; }

	public new void OnReset()
	{
		Name = null;
		Description = null;
	}
}
