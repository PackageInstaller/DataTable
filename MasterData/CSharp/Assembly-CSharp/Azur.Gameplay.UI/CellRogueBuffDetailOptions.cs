using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;

namespace Azur.Gameplay.UI;

public class CellRogueBuffDetailOptions : UIModuleOptions
{
	public ERogueBuffItemType type;

	public TDRogueActivity cfg;

	public string description;

	public override void OnReset()
	{
		base.OnReset();
		type = ERogueBuffItemType.None;
		cfg = default;
		description = string.Empty;
	}
}
