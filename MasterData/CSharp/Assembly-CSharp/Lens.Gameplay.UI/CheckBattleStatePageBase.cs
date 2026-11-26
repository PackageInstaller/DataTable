using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.UI;

public abstract class CheckBattleStatePageBase : Page, ICheckable
{
	public virtual bool Check(UIOptions op)
	{
		if (BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			if (!HomeConst.NoticeOpenPageInBattle.TryGetValue(name, out var value))
			{
				value = HomeConst.NoticeOpenPageInBattle.get_Item("default");
			}
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get(value));
			return false;
		}
		return true;
	}
}
