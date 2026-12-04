using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[ConditionCheck(EConditionCheckType.CheckWeaponTypeID)]
public class ConditionCheck_WeaponTypeID : ConditionCheckBase
{
	private int condition_CheckLogic;

	private List<int> weaponIDList;

	protected override void OnInit(World world, ConditionCheckInitParam initParam)
	{
		condition_CheckLogic = initParam.CheckLogic;
		weaponIDList = initParam.ParamA;
	}

	protected override bool OnCheckCondition(World world, uint targetId, ConditionCheckContext context, int depth)
	{
		int num = condition_CheckLogic;
		Entity entity = world.GetEntity(targetId);
		if (entity == null)
		{
			return false;
		}
		if (!entity.HasTag(1001))
		{
			return false;
		}
		Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(entity, world);
		if (currentWeaponEntity == null)
		{
			return false;
		}
		MainWeaponSubType2 mainWeaponSubType = WeaponTypeUtil.GetMainWeaponSubType2(WeaponUtil.GetWeaponId(currentWeaponEntity));
		bool result = false;
		switch (num)
		{
		case 0:
			result = !weaponIDList.Contains((int)mainWeaponSubType);
			break;
		case 1:
			result = weaponIDList.Contains((int)mainWeaponSubType);
			break;
		}
		return result;
	}

	protected override void OnReset()
	{
		condition_CheckLogic = 0;
		weaponIDList = null;
	}
}
