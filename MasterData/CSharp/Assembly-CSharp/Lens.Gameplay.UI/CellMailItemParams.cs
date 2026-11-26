using Azur.Gameplay.UI;
using Lens.Framework.UI;

namespace Lens.Gameplay.UI;

public class CellMailItemParams : UIModuleOptions
{
	public ulong guid;

	public LUIPositionFollow choiceComp;

	public override void OnReset()
	{
		base.OnReset();
		guid = 0uL;
		choiceComp = null;
	}
}
