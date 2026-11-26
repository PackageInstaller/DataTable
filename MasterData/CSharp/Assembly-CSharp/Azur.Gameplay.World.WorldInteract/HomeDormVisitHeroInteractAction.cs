using Azur.Gameplay.Core.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.World.WorldInteract;

public class HomeDormVisitHeroInteractAction : WorldInteractActionBase
{
	private uint m_buildingGuid;

	private ulong m_heroGuid;

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		interact.Data.overrideParam.ToListInt64(DataConst.tempListLong);
		m_buildingGuid = (uint)DataConst.tempListLong.get_Item(0);
		m_heroGuid = (ulong)DataConst.tempListLong.get_Item(1);
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		return base.CanTrigger(inRange, data);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if (reason == WorldInteractActionInvoker.InteractReason.BtnClick && m_buildingGuid != 0 && m_heroGuid != 0L)
		{
			int systemId = 53;
			if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(systemId))
			{
				AzurWorld.HomeMgr.DormModule.RequestEnterHomeDorm(m_buildingGuid, m_heroGuid, AzurWorld.HomeDormMgr.IsInDorm);
			}
		}
	}
}
