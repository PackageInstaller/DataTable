using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.ModifyWeaponBulletId)]
public class ModifyWeaponBulletIdAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		int byIndex = Config.ActionParamA.GetByIndex(0);
		uint id = DecideTarget(Config.ActionParamB, entityId, senderId, casterId);
		World ownerWorld = OwnerWorld;
		Entity entity = ownerWorld.GetEntity(id);
		if (ownerWorld.GetEntity(id).HasTag(1001))
		{
			uint currentWeaponEntityId = entity.GetComponent<PlayerCurrentWeaponComponent, Game>().CurrentWeaponEntityId;
			ownerWorld.GetEntity(currentWeaponEntityId).GetComponent<WeaponCurrentStateComponent, Game>().CurrentMainBulletId = byIndex;
		}
	}
}
