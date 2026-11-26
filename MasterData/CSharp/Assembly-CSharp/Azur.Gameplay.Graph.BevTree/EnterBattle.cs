using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("进入战斗", 0)]
[Description("进入战斗状态")]
public class EnterBattle : CommonOneBaseAction
{
	[Name("敌人entity", 0)]
	public BBParameter<EntityWrap> targetEntity;

	[Name("进战范围", 0)]
	public BBParameter<float> radius = -1f;

	[Name("进战结果", 0)]
	[BlackboardOnly]
	public BBParameter<bool> result;

	private float lastExcuteTime;

	protected override bool OnPlay()
	{
		if (TimeManager.globalTime - lastExcuteTime < 0.3f)
		{
			return false;
		}
		lastExcuteTime = TimeManager.globalTime;
		if (entity.entity is MonsterEntity monsterEntity)
		{
			EntityHandle entityHandle = targetEntity?.value.entity;
			if (entityHandle != null && entityHandle.entity != null)
			{
				FightSetInfo fightSetInfoByEntity = BattleRelationUtil.GetFightSetInfoByEntity(entityHandle);
				WorldHelper.RequestEnterBattle(monsterEntity.data.BelongUnit.BelongGroup.FightSetInfo, fightSetInfoByEntity);
			}
			else
			{
				if (monsterEntity == null || monsterEntity.data == null || monsterEntity.data.BelongGroup == null)
				{
					return false;
				}
				bool value = monsterEntity.data.BelongGroup.TryEnterBattleWithAround(radius.value);
				if (result != null)
				{
					result.value = value;
				}
			}
		}
		return true;
	}

	protected override void OnEnd(bool interrupted)
	{
		base.OnEnd(interrupted);
		if (interrupted)
		{
			lastExcuteTime = 0f;
		}
	}
}
