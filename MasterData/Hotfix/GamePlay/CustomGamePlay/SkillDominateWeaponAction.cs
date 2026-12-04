using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.SkillDominateWeaponState)]
public class SkillDominateWeaponAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		World ownerWorld = OwnerWorld;
		Entity entity = ownerWorld.GetEntity(entityId);
		bool isSkillDominate = Config.ActionParamA.GetByIndex(0) > 0;
		WeaponManagerUtil.SetIsSkillDominateState(ownerWorld, entity, isSkillDominate);
	}
}
