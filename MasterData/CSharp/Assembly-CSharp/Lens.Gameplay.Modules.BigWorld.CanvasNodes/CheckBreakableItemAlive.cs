using System.Collections.Generic;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity")]
[Name("BreakableItem Entity是否存活状态", 0)]
[Description("检查Entity是否是BreakableItem且目前存活")]
public class CheckBreakableItemAlive : ConditionTask
{
	public BBParameter<EntityWrap> checkEntity;

	public BBParameter<List<int>> checkEntityIdList;

	public BBParameter<bool> needAllValid;

	protected override bool OnCheck()
	{
		bool flag = false;
		if (checkEntity != null && checkEntity.value.entity != null)
		{
			flag = true;
			bool flag2 = IsBreakableItemAlive(checkEntity.value.entity);
			if (needAllValid.value)
			{
				if (!flag2)
				{
					return false;
				}
			}
			else if (flag2)
			{
				return true;
			}
		}
		if (checkEntityIdList != null && checkEntityIdList.value != null)
		{
			for (int i = 0; i < checkEntityIdList.value.Count; i++)
			{
				flag = true;
				EntityHandle entityHandle = EntityManager.GetEntity(checkEntityIdList.value.get_Item(i));
				bool flag3 = IsBreakableItemAlive(entityHandle);
				if (needAllValid.value)
				{
					if (!flag3)
					{
						return false;
					}
				}
				else if (flag3)
				{
					return true;
				}
			}
		}
		return needAllValid.value & flag;
	}

	private bool IsBreakableItemAlive(EntityHandle entityHandle)
	{
		if (entityHandle == null || entityHandle.entity == null)
		{
			return false;
		}
		if (entityHandle.entity is WorldItemEntity worldItemEntity && AzurWorld.WorldMapMgr.GetWorldMapUnit(worldItemEntity.GetWorldGuid()) is BreakableItem breakableItem)
		{
			return breakableItem.IsAlive();
		}
		return false;
	}
}
