using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("KiBo")]
[Description("某方本对战设施受到攻击时，最先受到攻击的设施位置保存到黑板上，该状态持续N秒，N可配置")]
[Name("某方对战设施受到攻击", 0)]
public class TownerBeHit : ConditionTask
{
	[Name("持续时间（秒）", 0)]
	public BBParameter<float> continueTime = 0f;

	[Name("被攻击的对战设施位置", 0)]
	public BBParameter<Vector3> townerPos = Vector3.zero;

	public ECampType campType = ECampType.Red;

	private List<EntityHandle> baseTowners;

	private List<EntityHandle> defenseTowers;

	private List<EntityHandle> towners;

	private EntityHandle damagedTowner;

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
			return "当" + text + "方本对战设施受到攻击时 最先受到攻击的设施位置保存到黑板上";
		}
	}

	protected override void OnEnable()
	{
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
		switch (KiboDuelAPI.kiboDuelType)
		{
		case ClientKiboDuelType.KiboDuel_PVE:
			campType = ECampType.Red;
			break;
		case ClientKiboDuelType.NestCoop_PVE:
		case ClientKiboDuelType.KiboRing_PVE:
			campType = entity.entity.data.campType;
			break;
		case ClientKiboDuelType.KiboDuel_PVP:
		case ClientKiboDuelType.NestCoop_PVP:
		case ClientKiboDuelType.KiboRing_PVP:
			campType = entity.entity.data.campType;
			break;
		}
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
		if (towners == null || towners.Count <= 0)
		{
			return;
		}
		foreach (EntityHandle towner in towners)
		{
			towner.GetEntity<AliveEntity>().handler.onCommonDamageRecordHandler.Add(OnTownerTakenDamage);
		}
	}

	protected override void OnDisable()
	{
		if (towners == null || towners.Count <= 0)
		{
			return;
		}
		foreach (EntityHandle towner in towners)
		{
			towner.GetEntity<AliveEntity>().handler.onCommonDamageRecordHandler.Remove(OnTownerTakenDamage);
		}
	}

	private void OnTownerTakenDamage(DamageRecord record)
	{
		damagedTowner = record.TargetEntity;
		onDamageTime = TimeManager.globalTime;
	}

	protected override bool OnCheck()
	{
		if (damagedTowner == null || !damagedTowner.IsValid() || damagedTowner.GetEntity<AliveEntity>().data.aliveState != EEntityAliveState.Alive)
		{
			return false;
		}
		if (TimeManager.globalTime - onDamageTime >= continueTime.value)
		{
			return false;
		}
		townerPos.value = damagedTowner.entity.data.transform.position;
		return true;
	}
}
