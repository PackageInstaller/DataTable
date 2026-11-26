using Azur.Gameplay.UI;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;

namespace Azur.Gameplay.World.WorldInteract;

public class CollectBuildUpLevel : WorldInteractActionBase
{
	private int m_Guid;

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		int.TryParse(Data.overrideParam, out m_Guid);
	}

	public override void OnUIBtnShow(bool canTrigger, WorldInteractData data)
	{
		base.OnUIBtnShow(canTrigger, data);
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		return base.CanTrigger(inRange, data);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if (reason == WorldInteractActionInvoker.InteractReason.BtnClick && Host.GetWorldEntity() != null && StoreManager.GetStore<HomeStore>().WorldCollectModule.OnIsHadCollectBuild(m_Guid))
		{
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.Set("collectionId", m_Guid);
			luaOptions.Set("focusOnBuildMainUIAfterClose", val: true);
			UIManager.Open("pageBuildingUpgrade", luaOptions);
		}
	}
}
