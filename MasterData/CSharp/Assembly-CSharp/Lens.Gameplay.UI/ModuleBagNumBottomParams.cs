using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleBagNumBottomParams : UIOptions
{
	public bool needShowNumLimit;

	public int hasNum;

	public int numLimit;

	public bool showSmelt;

	public bool showDecompose;

	public override void OnReset()
	{
		base.OnReset();
		needShowNumLimit = false;
		hasNum = 0;
		numLimit = 0;
		showSmelt = false;
		showDecompose = false;
	}
}
