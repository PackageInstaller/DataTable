using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[ConditionCheck(EConditionCheckType.CheckWeaponExist)]
public class ConditionCheck_WeaponExist : ConditionCheckBase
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
		bool flag = condition_CheckLogic != 0;
		Entity entity = world.GetEntity(targetId);
		if (entity == null)
		{
			return false;
		}
		if (entity.HasTag(1001))
		{
			Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(entity, world);
			if (currentWeaponEntity == null)
			{
				return !flag;
			}
			uint weaponId = currentWeaponEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
			WeaponSkin weaponSkin = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbWeaponSkin.Get((int)weaponId);
			int item = 0;
			if (weaponSkin != null)
			{
				item = weaponSkin.WeaponId;
			}
			if (flag)
			{
				return weaponIDList.Contains(item);
			}
			return !weaponIDList.Contains(item);
		}
		return !flag;
	}

	protected override void OnReset()
	{
		condition_CheckLogic = 0;
		weaponIDList = null;
	}
}
