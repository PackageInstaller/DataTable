#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.ChangeMainWeaponCarriedClip)]
public class ChangeMainWeaponCarriedClipAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		bool isFixedValue = Config.ActionParamA.GetByIndex(0) == 0;
		uint num = DecideTarget(Config.ActionParamB, entityId, senderId, casterId);
		World ownerWorld = OwnerWorld;
		if (Config.ActionParamA.Count > 2)
		{
			int byIndex = Config.ActionParamA.GetByIndex(2);
			TargetFilterContext targetFilterContext = new TargetFilterContext(OwnerWorld, num, entityId);
			List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
			TargetFilterUtils.GetEntityWithFilterPrefab(OwnerWorld, byIndex, targetFilterContext, list);
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] != null)
				{
					RealAddMainWeaponCarriedClipAction(ownerWorld, list[i].ID, isFixedValue, Config);
				}
			}
			CollectionPool<List<Entity>, Entity>.Release(list);
		}
		else
		{
			RealAddMainWeaponCarriedClipAction(ownerWorld, num, isFixedValue, Config);
		}
	}

	private void RealAddMainWeaponCarriedClipAction(World world, uint targetId, bool isFixedValue, SkillActionConfig Config)
	{
		Entity entity = world.GetEntity(targetId);
		if (entity == null)
		{
			Log.Error($"[SkillAction] id:{Config.Id} ChangeMainWeaponCarriedClipAction Execute, TargetEntity{targetId}, roleEntity is null");
			return;
		}
		Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(entity, world);
		if (currentWeaponEntity == null)
		{
			Log.Error($"[SkillAction] id:{Config.Id} ChangeMainWeaponCarriedClipAction Execute, TargetEntity{targetId}, wpEntity is null");
			return;
		}
		FireMode fireMode = FireMode.First;
		WeaponConfigManager.Manager.GetWeaponFireLogicValue(world, currentWeaponEntity, fireMode);
		ClipDataComponent weaponClipComponent = WeaponFireUtil.GetWeaponClipComponent(world, currentWeaponEntity);
		ushort currentCarriedAmmoCount = weaponClipComponent.GetCurrentCarriedAmmoCount(fireMode);
		ushort maxCarriedAmmoCount = weaponClipComponent.GetMaxCarriedAmmoCount(fireMode);
		maxCarriedAmmoCount = WeaponUtil.GetFinalClipMaxCarriedAmmo(world, currentWeaponEntity, entity, (int)maxCarriedAmmoCount);
		float num = 0f;
		num = ((!isFixedValue) ? ((float)Config.ActionParamB.GetByIndex(0) * 0.001f * (float)(int)maxCarriedAmmoCount) : ((float)Config.ActionParamB.GetByIndex(0)));
		int num2 = math.clamp((int)num, -currentCarriedAmmoCount, maxCarriedAmmoCount - currentCarriedAmmoCount);
		weaponClipComponent.SetCurrentCarriedAmmoCount(fireMode, (ushort)(currentCarriedAmmoCount + num2));
	}
}
