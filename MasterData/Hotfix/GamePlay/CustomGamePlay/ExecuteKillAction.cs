#define LOG_WARNING
using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.ExecuteKill)]
public class ExecuteKillAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		World ownerWorld = OwnerWorld;
		if (!ownerWorld.IsRunningDedicatedServer())
		{
			return;
		}
		uint num = DecideTarget(Config.ActionParamB, entityId, senderId, casterId);
		uint casterEntityID = ((Config.ActionParamB.GetByIndex(0) == 0) ? senderId : entityId);
		if (Config.ActionParamB.Count > 1)
		{
			int byIndex = Config.ActionParamB.GetByIndex(1);
			TargetFilterContext targetFilterContext = new TargetFilterContext(OwnerWorld, num, entityId);
			List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
			TargetFilterUtils.GetEntityWithFilterPrefab(OwnerWorld, byIndex, targetFilterContext, list);
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] != null)
				{
					RealExecuteKill(ownerWorld, list[i].ID, casterEntityID);
				}
			}
			CollectionPool<List<Entity>, Entity>.Release(list);
		}
		else
		{
			RealExecuteKill(ownerWorld, num, casterEntityID);
		}
	}

	private void RealExecuteKill(World ownerWorld, uint target, uint casterEntityID)
	{
		Entity entity = ownerWorld.GetEntity(target);
		if (entity == null)
		{
			Log.Warning("尝试斩杀实体:" + target + " 失败，因为目标已经不存在");
			return;
		}
		new ApplyDamageInfo
		{
			TargetEntityID = target,
			CasterEntityID = casterEntityID
		};
		entity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.KillActorImmediately(EntityDeathType.Suicide);
	}
}
