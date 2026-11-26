using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;

namespace Azur.Gameplay.World.WorldInteract;

public class HomeRanchBoxAction : WorldInteractActionBase
{
	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		return base.CanTrigger(inRange, data);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if ((uint)(reason - 1) <= 1u && int.TryParse(Data.overrideParam, out var result))
		{
			if (StoreManager.GetStore<HomeStore>().GetRanchData((uint)result) != null)
			{
				LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
				luaOptions.table.Set("blockId", result);
				UIManager.Open("pageHomeRanchNew", luaOptions);
			}
			else
			{
				WorldAdapter.ShowFlyMsg("notice_unlockArea", isWordsKey: true);
			}
		}
	}
}
