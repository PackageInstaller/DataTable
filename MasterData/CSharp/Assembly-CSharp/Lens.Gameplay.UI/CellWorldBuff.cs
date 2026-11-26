using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellWorldBuff : UIModule
{
	protected class Const
	{
		public static string icon = "icon";
	}

	public override void Created()
	{
	}

	public void SetBuffId(int buffId)
	{
		TDWorldBuff data = TDBaseTable<TDWorldBuffTable, TDWorldBuff, int>.GetData(buffId);
		if (data != null)
		{
			bind.SetString(Const.icon, data.buffIcon[0]);
		}
	}
}
