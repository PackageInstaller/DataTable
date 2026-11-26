using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("KiBo")]
[Description("当我方召唤区域内有敌方奇波判断通过")]
[Name("我方召唤区域内有敌方奇波", 0)]
public class SummonAreaHasEnemy : ConditionTask
{
	private List<EntityHandle> kibos;

	private ECampType campType = ECampType.Blue;

	protected override void OnEnable()
	{
		switch (KiboDuelAPI.kiboDuelType)
		{
		case ClientKiboDuelType.KiboDuel_PVE:
			campType = ECampType.Blue;
			break;
		case ClientKiboDuelType.NestCoop_PVE:
		case ClientKiboDuelType.KiboRing_PVE:
			switch (entity.entity.data.campType)
			{
			case ECampType.Blue:
				campType = ECampType.Red;
				break;
			case ECampType.Red:
				campType = ECampType.Blue;
				break;
			}
			break;
		case ClientKiboDuelType.KiboDuel_PVP:
		case ClientKiboDuelType.NestCoop_PVP:
		case ClientKiboDuelType.KiboRing_PVP:
			campType = ((entity.entity.data.campType == KiboDuelDefine.SelfCamp) ? KiboDuelDefine.EnemyCamp : KiboDuelDefine.SelfCamp);
			break;
		}
		if (kibos == null)
		{
			kibos = new List<EntityHandle>();
		}
		else
		{
			kibos.Clear();
		}
		EntityManager.GetKiBoList(kibos, EEntityType.KiBo);
		if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.NestCoop_PVE)
		{
			EntityHandle kiBoBoss = EntityManager.GetKiBoBoss();
			if (kiBoBoss != null)
			{
				kibos.Add(kiBoBoss);
			}
		}
		if (kibos.Count <= 0)
		{
			return;
		}
		for (int num = kibos.Count - 1; num >= 0; num--)
		{
			if (kibos.get_Item(num).entity != null && (!kibos.get_Item(num).entity.IsValid() || kibos.get_Item(num).entity.data.campType != campType))
			{
				kibos.RemoveAt(num);
			}
		}
	}

	protected override bool OnCheck()
	{
		if (kibos.Count > 0)
		{
			foreach (EntityHandle kibo in kibos)
			{
				ECampType eCampType = ECampType.Red;
				switch (KiboDuelAPI.kiboDuelType)
				{
				case ClientKiboDuelType.KiboDuel_PVE:
					eCampType = ECampType.Red;
					break;
				case ClientKiboDuelType.NestCoop_PVE:
				case ClientKiboDuelType.KiboRing_PVE:
					eCampType = entity.entity.data.campType;
					break;
				case ClientKiboDuelType.KiboDuel_PVP:
				case ClientKiboDuelType.NestCoop_PVP:
				case ClientKiboDuelType.KiboRing_PVP:
					campType = entity.entity.data.campType;
					break;
				}
				if (KiboDuelAPI.IsInSummonArea(eCampType, kibo.entity.transform.position))
				{
					return true;
				}
			}
		}
		return false;
	}
}
