using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellAttUpgrateParams : UIOptions
{
	public int attId;

	public string name;

	public bool bCompare;

	public string curAttr;

	public string nextAttr;

	public override void OnReset()
	{
		attId = 0;
		name = null;
		bCompare = false;
		curAttr = null;
		nextAttr = null;
	}
}
