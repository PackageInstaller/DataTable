using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("设置碰触进战", 0)]
[Description("设置碰触玩家进战相关参数（只有怪物可以设置碰触进战）")]
public class SetTouchIntoBattle : CommonOneBaseAction
{
	[Name("敌人entity", 0)]
	public BBParameter<EntityWrap> targetEntity;

	[Name("进战范围", 0)]
	public BBParameter<float> radius = -1f;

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
			if (entityHandle != null)
			{
				FightSetInfo fightSetInfoByEntity = BattleRelationUtil.GetFightSetInfoByEntity(entityHandle);
				WorldHelper.RequestEnterBattle(monsterEntity.data.BelongUnit.BelongGroup.FightSetInfo, fightSetInfoByEntity);
			}
			else
			{
				monsterEntity.data.BelongGroup.TryEnterBattleWithAround(radius.value);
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
