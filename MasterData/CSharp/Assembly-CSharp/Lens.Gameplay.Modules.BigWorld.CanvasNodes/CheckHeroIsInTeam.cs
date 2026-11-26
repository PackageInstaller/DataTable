using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonsterBattle/Condition")]
[Description("")]
[Name("检查当前是否有对应ConfigId的英雄", 0)]
public class CheckHeroIsInTeam : ConditionTask
{
	private bool result;

	public int configId;

	protected override string info => $"检查编队是否有ConfigId为{configId}的英雄";

	protected override string OnInit()
	{
		result = false;
		return base.OnInit();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (IsIn())
		{
			result = true;
		}
		else
		{
			EntityManager.entityBirthHandler.Add(OnEntityBirth);
		}
	}

	private void OnEntityBirth(EntityHandle obj)
	{
		if (obj?.entity is HeroEntity heroEntity && heroEntity.data.configId == configId && IsIn())
		{
			result = true;
		}
	}

	private bool IsIn()
	{
		foreach (FormationHero value in AzurWorld.playerMgr.myPlayerData.formationHeroes.Values)
		{
			EntityHandle aliveEntity = EntityManager.GetAliveEntity(value.heroEntityId);
			if (aliveEntity?.entity != null && aliveEntity.entity is HeroEntity heroEntity && heroEntity.data.configId == configId)
			{
				return true;
			}
		}
		return false;
	}

	protected override void OnDisable()
	{
		EntityManager.entityBirthHandler.Remove(OnEntityBirth);
		base.OnDisable();
	}

	protected override bool OnCheck()
	{
		bool flag = result;
		if (flag)
		{
			result = false;
		}
		return flag;
	}
}
