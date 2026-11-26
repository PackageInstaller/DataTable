using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("KiBo")]
[Description("当某方本阵血量低于n%时判断通过，参数n可配置")]
[Name("某方本阵血量百分比", 0)]
public class EnemyBaseTownerHpPercent : ConditionTask
{
	[Name("血量百分比,百分位", 0)]
	public BBParameter<float> hpPercent = 0f;

	public ECampType campType = ECampType.Blue;

	private List<EntityHandle> kibos;

	protected override string info
	{
		get
		{
			string text = "";
			if (campType == KiboDuelDefine.SelfCamp)
			{
				text = "蓝";
			}
			else
			{
				if (campType != KiboDuelDefine.EnemyCamp)
				{
					return "阵营配置错误！！！";
				}
				text = "红";
			}
			return $"当{text}方本阵血量低于{hpPercent.value}%时判断通过";
		}
	}

	protected override bool OnCheck()
	{
		switch (KiboDuelAPI.kiboDuelType)
		{
		case ClientKiboDuelType.KiboDuel_PVE:
			campType = ECampType.Blue;
			break;
		case ClientKiboDuelType.NestCoop_PVE:
			campType = entity.entity.data.campType;
			break;
		case ClientKiboDuelType.KiboDuel_PVP:
			campType = ((entity.entity.data.campType == KiboDuelDefine.EnemyCamp) ? KiboDuelDefine.SelfCamp : KiboDuelDefine.EnemyCamp);
			break;
		}
		BaseTowerEntity baseTowerEntity = GetEnemyBaseTowner()?.GetEntity<BaseTowerEntity>();
		if (baseTowerEntity == null || !baseTowerEntity.IsValid() || baseTowerEntity.data.aliveState != EEntityAliveState.Alive)
		{
			return false;
		}
		if (baseTowerEntity.data.aliveProperty.hp / baseTowerEntity.data.aliveProperty.maxHp < hpPercent.value / 100f)
		{
			return true;
		}
		return false;
	}

	private EntityHandle GetEnemyBaseTowner()
	{
		EntityHandle result = null;
		if (kibos == null)
		{
			kibos = new List<EntityHandle>();
		}
		else
		{
			kibos.Clear();
		}
		EntityManager.GetKiBoList(kibos, EEntityType.BaseTower);
		foreach (EntityHandle kibo in kibos)
		{
			if (kibo.entity.data.campType == campType)
			{
				result = kibo;
				break;
			}
		}
		return result;
	}
}
