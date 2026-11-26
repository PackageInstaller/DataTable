using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("KiBo")]
[Description("某方本阵受到攻击时判定通过，该状态持续N秒，N可配置")]
[Name("某方本阵受到攻击", 0)]
public class BaseTowerBeHit : ConditionTask
{
	[Name("持续时间（秒）", 0)]
	public BBParameter<float> continueTime = 0f;

	public ECampType campType = ECampType.Red;

	private List<EntityHandle> kibos;

	private EntityHandle baseTowerEntity;

	private float onDamageTime;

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
			return $"{text}方本阵受到攻击时判定通过，该状态持续{continueTime.value}秒";
		}
	}

	protected override void OnEnable()
	{
		if (kibos == null)
		{
			kibos = new List<EntityHandle>();
		}
		else
		{
			kibos.Clear();
		}
		switch (KiboDuelAPI.kiboDuelType)
		{
		case ClientKiboDuelType.KiboDuel_PVE:
			campType = ECampType.Red;
			break;
		case ClientKiboDuelType.NestCoop_PVE:
			campType = entity.entity.data.campType;
			break;
		case ClientKiboDuelType.KiboDuel_PVP:
		case ClientKiboDuelType.NestCoop_PVP:
			campType = entity.entity.data.campType;
			break;
		}
		EntityManager.GetKiBoList(kibos, EEntityType.BaseTower);
		foreach (EntityHandle kibo in kibos)
		{
			if (kibo.entity.data.campType == campType)
			{
				baseTowerEntity = kibo;
				break;
			}
		}
		if (baseTowerEntity != null && baseTowerEntity.IsValid())
		{
			baseTowerEntity.GetEntity<AliveEntity>().handler.onCommonDamageRecordHandler.Add(OnBaseTownerTakenDamage);
		}
	}

	protected override void OnDisable()
	{
		if (baseTowerEntity != null && baseTowerEntity.IsValid())
		{
			baseTowerEntity.GetEntity<AliveEntity>().handler.onCommonDamageRecordHandler.Remove(OnBaseTownerTakenDamage);
		}
	}

	private void OnBaseTownerTakenDamage(DamageRecord record)
	{
		onDamageTime = TimeManager.globalTime;
	}

	protected override bool OnCheck()
	{
		if (baseTowerEntity == null || !baseTowerEntity.IsValid() || baseTowerEntity.GetEntity<AliveEntity>().data.aliveState != EEntityAliveState.Alive)
		{
			return false;
		}
		if (TimeManager.globalTime - onDamageTime >= continueTime.value)
		{
			return false;
		}
		return true;
	}
}
