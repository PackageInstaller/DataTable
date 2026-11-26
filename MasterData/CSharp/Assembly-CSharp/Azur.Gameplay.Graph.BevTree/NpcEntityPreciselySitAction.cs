using System.Collections.Generic;
using Azur.Gameplay.CommonAction;
using Azur.Gameplay.STP;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("NpcEntity 精确坐下检查", 0)]
[Description("NpcEntity 精确坐下检查")]
public class NpcEntityPreciselySitAction : CommonOneBaseAction
{
	[Name("STPID", 0)]
	public BBParameter<int> stpId;

	[Name("ActionData列表", 0)]
	public BBParameter<List<CommonActionDataBase>> actionDataList;

	protected override bool OnPlay()
	{
		if (actionDataList == null || actionDataList.value == null || actionDataList.value.Count == 0)
		{
			return false;
		}
		if (!(actionDataList.value.get_Item(0) is EntityPlayAnimationActionData entityPlayAnimationActionData))
		{
			return false;
		}
		if (!AzurWorld.STPMgr.TryGetSpecialIdleInAnimName(entityPlayAnimationActionData.animName, out var idleAnimName))
		{
			return true;
		}
		if (idleAnimName.Contains("_sit_"))
		{
			STPUnit sTPUnit = AzurWorld.STPMgr.GetSTPUnit(stpId.value);
			if (sTPUnit != null)
			{
				if (!(entity.entity is WorldEntity worldEntity))
				{
					return false;
				}
				worldEntity.SafeSetPosition(sTPUnit.Position);
			}
		}
		return true;
	}
}
