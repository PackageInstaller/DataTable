using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;

namespace Lens.Gameplay.Modules.BigWorld;

public class MountControlUtility
{
	public static void SetDodgeCoolDown(EntityHandle handle, EFsmStateType stateType)
	{
		AliveEntity entity = handle.GetEntity<AliveEntity>();
		if (entity.data.entityType != EEntityType.Mount)
		{
			return;
		}
		MountEntity obj = entity as MountEntity;
		CoolDown dodgeCoolDown = obj.data.dodgeCoolDown;
		BaseMountProperty mountProperty = obj.data.mountProperty;
		List<int> list = mountProperty?.moveType;
		List<float> list2 = mountProperty?.sprintCd;
		if (list == null || list2 == null)
		{
			return;
		}
		try
		{
			int index = -1;
			switch (stateType)
			{
			case EFsmStateType.SprintW:
				index = list.FindIndex((int x) => 1 << x == 8);
				break;
			case EFsmStateType.MountSprint:
				index = list.FindIndex((int x) => 1 << x == 2);
				break;
			case EFsmStateType.FlySprint:
				index = list.FindIndex((int x) => 1 << x == 4);
				break;
			case EFsmStateType.GlideSprint:
				index = list.FindIndex((int x) => 1 << x == 32);
				break;
			case EFsmStateType.HookFlySprint:
				index = list.FindIndex((int x) => 1 << x == 64);
				break;
			}
			float num = list2.get_Item(index);
			dodgeCoolDown.SetCoolDown(num);
			dodgeCoolDown.Cast();
		}
		catch (Exception arg)
		{
			MJLog.LogError("坐骑配置的movetype 和cd关系不匹配{0}", arg);
			throw;
		}
	}
}
