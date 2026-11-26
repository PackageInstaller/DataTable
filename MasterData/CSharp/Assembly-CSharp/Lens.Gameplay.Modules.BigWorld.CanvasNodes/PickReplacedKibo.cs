using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("KiBo")]
[Description("根据筛选策略,获取一个可以被替换的奇波,并将其赋值到黑板上")]
[Name("获取可替换奇波", 0)]
public class PickReplacedKibo : ActionTask
{
	public enum ReplaceStrategy
	{
		MinHpPercent
	}

	[Name("替换策略", 0)]
	public ReplaceStrategy strategy;

	[Name("血量百分比", 0)]
	[ShowIf("strategy", 0, false)]
	public BBParameter<float> hpPercent;

	[Name("被替换奇波", 0)]
	[BlackboardOnly]
	public BBParameter<EntityWrap> replacedKiboBb;

	private List<EntityHandle> kibos;

	protected override void OnExecute()
	{
		replacedKiboBb.value = default;
		EntityHandle entityHandle = null;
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
			if (strategy == ReplaceStrategy.MinHpPercent)
			{
				float num = float.MaxValue;
				foreach (EntityHandle kibo in kibos)
				{
					KiBoEntity kiBoEntity = kibo.GetEntity<KiBoEntity>();
					if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.NestCoop_PVE)
					{
						if (kiBoEntity.data.master == entity)
						{
							float num2 = kiBoEntity.data.aliveProperty.hpPercent;
							if (num2 <= hpPercent.value && num2 < num)
							{
								num = num2;
								entityHandle = kibo;
							}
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
							float num3 = kiBoEntity.data.aliveProperty.hpPercent;
							if (num3 <= hpPercent.value && num3 < num && kiBoEntity.data.kiBoCardProperty.canBackCard)
							{
								num = num3;
								entityHandle = kibo;
							}
						}
					}
					else
					{
						float num4 = kiBoEntity.data.aliveProperty.hpPercent;
						if (num4 <= hpPercent.value && num4 < num)
						{
							num = num4;
							entityHandle = kibo;
						}
					}
				}
			}
			if (entityHandle != null)
			{
				replacedKiboBb.value = new EntityWrap
				{
					entity = entityHandle
				};
				EndAction();
			}
			else
			{
				EndAction(success: false);
			}
		}
		else
		{
			EndAction(success: false);
		}
	}
}
