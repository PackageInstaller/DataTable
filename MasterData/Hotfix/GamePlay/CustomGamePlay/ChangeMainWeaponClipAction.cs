#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.GamePlay;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.ChangeMainWeaponClip)]
public class ChangeMainWeaponClipAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		bool isFixedValue = Config.ActionParamA.GetByIndex(0) == 0;
		uint num = DecideTarget(Config.ActionParamA.GetByIndex(1), entityId, senderId, casterId);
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
					RealAddMainWeaponClipAction(ownerWorld, list[i].ID, isFixedValue, Config);
				}
			}
			CollectionPool<List<Entity>, Entity>.Release(list);
		}
		else
		{
			RealAddMainWeaponClipAction(ownerWorld, num, isFixedValue, Config);
		}
	}

	private void RealAddMainWeaponClipAction(World world, uint targetId, bool isFixedValue, SkillActionConfig Config)
	{
		Entity entity = world.GetEntity(targetId);
		if (entity == null)
		{
			Log.Error($"[SkillAction] id:{Config.Id} ChangeMainWeaponClipAction Execute, TargetEntity{targetId}, roleEntity is null");
			return;
		}
		Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(entity, world);
		if (currentWeaponEntity == null)
		{
			Log.Error($"[SkillAction] id:{Config.Id} ChangeMainWeaponClipAction Execute, TargetEntity{targetId}, wpEntity is null");
			return;
		}
		FireMode fireMode = FireMode.First;
		BaseFireLogicConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue(world, currentWeaponEntity, fireMode);
		ClipDataComponent weaponClipComponent = WeaponFireUtil.GetWeaponClipComponent(world, currentWeaponEntity);
		ushort ammoCount = weaponClipComponent.GetAmmoCount(fireMode);
		ushort finalMaxClipAmmo = WeaponUtil.GetFinalMaxClipAmmo(world, currentWeaponEntity, entity, weaponFireLogicValue.ClipAmmoCount);
		float num = 0f;
		num = ((!isFixedValue) ? ((float)Config.ActionParamB.GetByIndex(0) * 0.001f * (float)(int)finalMaxClipAmmo) : ((float)Config.ActionParamB.GetByIndex(0)));
		int num2 = math.clamp((int)num, -ammoCount, finalMaxClipAmmo - ammoCount);
		weaponClipComponent.SetAmmoCount(fireMode, (ushort)(ammoCount + num2));
	}
}
