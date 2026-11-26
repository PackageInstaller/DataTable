using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("KiBo")]
[Description("当某方对战设施血量低于n%时判断通过，参数n可配置，并会将某方对战设施的位置保存到黑板上")]
[Name("某方对战设施血量百分比", 0)]
public class EnemyTownerHpPercent : ConditionTask
{
	[Name("血量百分比,百分位", 0)]
	public BBParameter<float> hpPercent = 0f;

	[Name("血量低于百分比的对战设施位置", 0)]
	public BBParameter<Vector3> townerPos = Vector3.zero;

	private List<EntityHandle> baseTowners;

	private List<EntityHandle> defenseTowers;

	private List<EntityHandle> towners;

	public ECampType campType = ECampType.Blue;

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
			return $"当{text}方对战设施血量血量低于{hpPercent.value}%时判断通过,并保存对战设施的位置";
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
			campType = ((entity.entity.data.campType == KiboDuelDefine.SelfCamp) ? KiboDuelDefine.EnemyCamp : KiboDuelDefine.SelfCamp);
			break;
		}
		KiBoVersusBaseEntity kiBoVersusBaseEntity = GetEnemyTargetTowner()?.GetEntity<KiBoVersusBaseEntity>();
		if (kiBoVersusBaseEntity == null || !kiBoVersusBaseEntity.IsValid() || kiBoVersusBaseEntity.data.aliveState != EEntityAliveState.Alive)
		{
			return false;
		}
		townerPos.value = kiBoVersusBaseEntity.transform.position;
		return true;
	}

	private EntityHandle GetEnemyTargetTowner()
	{
		EntityHandle result = null;
		if (baseTowners == null)
		{
			baseTowners = new List<EntityHandle>();
		}
		else
		{
			baseTowners.Clear();
		}
		if (defenseTowers == null)
		{
			defenseTowers = new List<EntityHandle>();
		}
		else
		{
			defenseTowers.Clear();
		}
		towners?.Clear();
		EntityManager.GetKiBoList(baseTowners, EEntityType.BaseTower);
		foreach (EntityHandle baseTowner in baseTowners)
		{
			if (baseTowner.entity.data.campType == campType)
			{
				if (towners == null)
				{
					towners = new List<EntityHandle>();
				}
				towners.Add(baseTowner);
			}
		}
		EntityManager.GetKiBoList(defenseTowers, EEntityType.DefenseTower);
		foreach (EntityHandle defenseTower in defenseTowers)
		{
			if (defenseTower.entity.data.campType == campType)
			{
				if (towners == null)
				{
					towners = new List<EntityHandle>();
				}
				towners.Add(defenseTower);
			}
		}
		if (towners != null && towners.Count > 0)
		{
			AliveProperty aliveProperty = towners.get_Item(0).GetEntity<AliveEntity>().data.aliveProperty;
			float num = aliveProperty.hp / aliveProperty.maxHp;
			foreach (EntityHandle towner in towners)
			{
				AliveProperty aliveProperty2 = towner.GetEntity<AliveEntity>().data.aliveProperty;
				float num2 = aliveProperty2.hp / aliveProperty2.maxHp;
				if (num2 < hpPercent.value / 100f && num > num2)
				{
					result = towner;
					num = num2;
				}
			}
		}
		return result;
	}
}
