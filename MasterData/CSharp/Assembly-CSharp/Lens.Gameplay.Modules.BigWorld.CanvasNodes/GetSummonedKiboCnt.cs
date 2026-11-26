using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("KiBo")]
[Description("获取当前玩家场上奇波数量,并将数量赋值到黑板上")]
[Name("获取当前玩家场上奇波数量", 0)]
public class GetSummonedKiboCnt : ActionTask
{
	[Name("场上奇波数量", 0)]
	public BBParameter<int> kiboCnt = 0;

	private List<EntityHandle> kibos;

	protected override void OnExecute()
	{
		int num = 0;
		if (entity != null && entity.IsValid())
		{
			if (kibos == null)
			{
				kibos = new List<EntityHandle>();
			}
			else
			{
				kibos.Clear();
			}
			EntityManager.GetKiBoList(kibos, EEntityType.KiBo);
			foreach (EntityHandle kibo in kibos)
			{
				KiBoEntity kiBoEntity = kibo.GetEntity<KiBoEntity>();
				if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.NestCoop_PVE)
				{
					if (kiBoEntity.data.master == entity)
					{
						num++;
					}
					continue;
				}
				ECampType campType = entity.entity.data.campType;
				if (kiBoEntity.data.campType != campType)
				{
					continue;
				}
				if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE)
				{
					if (kiBoEntity.data.kiBoCardProperty.state == KiBoCardProperty.State.Battle)
					{
						num++;
					}
				}
				else
				{
					num++;
				}
			}
		}
		kiboCnt.value = num;
		EndAction();
	}
}
