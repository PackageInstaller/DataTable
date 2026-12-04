using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Server;

[Name("Bot 大小龙坐标点", 0)]
[Category("行为树/Bot")]
public class BTAT_PosDragon : BT_ActionTask
{
	public BBParameter<Vector3> Position;

	protected override void OnExecute()
	{
		Position.value = Vector3.zero;
		World attachedEntityWorld = Context.AttachedEntityWorld;
		MonsterLevelPVPBossSingletonComponent singletonComponent = attachedEntityWorld.GetSingletonComponent<MonsterLevelPVPBossSingletonComponent>(createNew: false);
		if (singletonComponent == null)
		{
			EndAction(success: false);
			return;
		}
		if (!LevelUtils.HasDragonCanFight(attachedEntityWorld))
		{
			EndAction(success: false);
			return;
		}
		LevelModuleDataImpl_Ai moduleDataImpl = LevelUtils.GetModuleDataImpl<LevelModuleDataImpl_Ai>(Context.AttachedEntityWorld, EModuleCfgType.AI);
		if (moduleDataImpl == null)
		{
			EndAction(success: false);
			return;
		}
		if (moduleDataImpl.BigBossAlreadySpawn && !moduleDataImpl.BigBossAlreadyDead && singletonComponent.BigBossEntityId != 0)
		{
			Entity entity = attachedEntityWorld.GetEntity(singletonComponent.BigBossEntityId);
			if (entity != null && !PawnUtil.IsDead(entity))
			{
				float3 foot = AIViewUtility.GetFoot(entity);
				Position.value = foot.ToVector3();
				EndAction(success: true);
				return;
			}
		}
		if (moduleDataImpl.LittleBossAlreadySpawn && !moduleDataImpl.LittleBossAlreadyDead && singletonComponent.LittleBossEntityId != 0)
		{
			Entity entity2 = attachedEntityWorld.GetEntity(singletonComponent.LittleBossEntityId);
			if (entity2 != null && !PawnUtil.IsDead(entity2))
			{
				float3 foot2 = AIViewUtility.GetFoot(entity2);
				Position.value = foot2.ToVector3();
				EndAction(success: true);
				return;
			}
		}
		EndAction(success: false);
	}
}
