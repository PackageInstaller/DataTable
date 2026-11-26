using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.World.WorldInteract;

public class RogueShopAction : WorldInteractActionBase
{
	private int m_ShopIndex;

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		int.TryParse(Data.overrideParam.Split(',')[1], out m_ShopIndex);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if ((uint)(reason - 1) <= 1u)
		{
			WorldEntity worldEntity = Host.GetWorldEntity();
			if (worldEntity != null)
			{
				uint shopIndex = (uint)m_ShopIndex;
				int worldGuid = worldEntity.GetWorldGuid();
				AzurWorld.rogueMgr.netReq.ReqRogueLikeShopInfo(shopIndex, (uint)worldGuid);
			}
		}
	}
}
