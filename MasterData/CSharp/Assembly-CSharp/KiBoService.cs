using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

public class KiBoService : BaseService
{
	public struct SkillData
	{
		public int skillId;

		public long time;
	}

	public List<KiboDuleOpRecord> SummonDatas = new List<KiboDuleOpRecord>();

	public List<KiboDuleOpRecord> DeadDatas = new List<KiboDuleOpRecord>();

	public List<KiboDuelPlayerSkillCastRecord> SkillDatas = new List<KiboDuelPlayerSkillCastRecord>();

	public List<KiboDuelCostChangeRecord> CostChangeDatas = new List<KiboDuelCostChangeRecord>();

	public List<KiboDuleOpRecord> AI_SummonDatas = new List<KiboDuleOpRecord>();

	public List<KiboDuleOpRecord> AI_DeadDatas = new List<KiboDuleOpRecord>();

	public List<KiboDuelPlayerSkillCastRecord> AI_SkillDatas = new List<KiboDuelPlayerSkillCastRecord>();

	public List<KiboDuelCostChangeRecord> AI_CostChangeDatas = new List<KiboDuelCostChangeRecord>();

	public override void InitService()
	{
		base.InitService();
		EventManager.AddEvent(EEventType.CastSkill, OnCastSkill);
	}

	public override void Dispose()
	{
		base.Dispose();
		EventManager.RemoveEvent(EEventType.CastSkill, OnCastSkill);
	}

	private static void OnCastSkill(EEventType type, BaseEventArgs args)
	{
		if (AzurWorld.KiBoDuelSceneMgr.IsInKiBoDuel() && type == EEventType.CastSkill && args is CastSkillArgs castSkillArgs && castSkillArgs.entityId == EntityManager.ControllingHeroEntity.entity.data.entityId)
		{
			AddSkillData(castSkillArgs.skillId);
		}
	}

	public static void AddSummonData(KiBoData kiboData)
	{
		if (AzurWorld.KiBoDuelSceneMgr.IsInKiBoDuel())
		{
			KiboDuleOpRecord kiboDuleOpRecord = ProtoFactory.Get<KiboDuleOpRecord>();
			kiboDuleOpRecord.ts = (ulong)TimeUtility.NowMS;
			kiboDuleOpRecord.uuid = kiboData.UUID;
			kiboDuleOpRecord.confId = (uint)kiboData.configId;
			if (kiboData.campType == KiboDuelDefine.SelfCamp)
			{
				ServiceProxy.Instance.Get<KiBoService>().SummonDatas.Add(kiboDuleOpRecord);
			}
			else
			{
				ServiceProxy.Instance.Get<KiBoService>().AI_SummonDatas.Add(kiboDuleOpRecord);
			}
		}
	}

	public static void AddDeadData(KiBoData kiboData)
	{
		AzurWorld.KiBoDuelSceneMgr.IsInKiBoDuel();
	}

	public static void AddSkillData(int skillId)
	{
		KiboDuelPlayerSkillCastRecord kiboDuelPlayerSkillCastRecord = ProtoFactory.Get<KiboDuelPlayerSkillCastRecord>();
		kiboDuelPlayerSkillCastRecord.ts = (ulong)TimeUtility.NowMS;
		kiboDuelPlayerSkillCastRecord.skillId = (uint)skillId;
		ServiceProxy.Instance.Get<KiBoService>().SkillDatas.Add(kiboDuelPlayerSkillCastRecord);
	}

	public static void AddCostChangeData(ECampType campType, float cost)
	{
		KiboDuelCostChangeRecord kiboDuelCostChangeRecord = ProtoFactory.Get<KiboDuelCostChangeRecord>();
		kiboDuelCostChangeRecord.ts = (ulong)TimeUtility.NowMS;
		kiboDuelCostChangeRecord.value = (uint)cost;
		if (campType == KiboDuelDefine.SelfCamp)
		{
			ServiceProxy.Instance.Get<KiBoService>().CostChangeDatas.Add(kiboDuelCostChangeRecord);
		}
		else
		{
			ServiceProxy.Instance.Get<KiBoService>().AI_CostChangeDatas.Add(kiboDuelCostChangeRecord);
		}
	}

	public static KiboDuelStat GetPlayer()
	{
		KiboDuelStat kiboDuelStat = ProtoFactory.Get<KiboDuelStat>();
		KiBoService kiBoService = ServiceProxy.Instance.Get<KiBoService>();
		kiboDuelStat.costChangeRecords.AddRange(kiBoService.CostChangeDatas);
		return kiboDuelStat;
	}

	public static KiboDuelStat GetAI()
	{
		KiboDuelStat kiboDuelStat = ProtoFactory.Get<KiboDuelStat>();
		KiBoService kiBoService = ServiceProxy.Instance.Get<KiBoService>();
		kiboDuelStat.costChangeRecords.AddRange(kiBoService.AI_CostChangeDatas);
		return kiboDuelStat;
	}

	public static void Clear()
	{
		KiBoService kiBoService = ServiceProxy.Instance.Get<KiBoService>();
		kiBoService.SummonDatas.Clear();
		kiBoService.DeadDatas.Clear();
		kiBoService.SkillDatas.Clear();
		kiBoService.CostChangeDatas.Clear();
		kiBoService.AI_SummonDatas.Clear();
		kiBoService.AI_DeadDatas.Clear();
		kiBoService.AI_SkillDatas.Clear();
		kiBoService.AI_CostChangeDatas.Clear();
	}
}
