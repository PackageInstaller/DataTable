using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
[TaskDescription("筛选绝对阵营/相对阵营 非实体召唤兽")]
internal class FilterNoEntitySummonStageSide : FilterPropertyRoleAction
{
	public SharedBool RVA;

	public SharedStageSide AbstractFilterStageSide;

	public SharedUInt RelativelyFilterStageSide;

	public SharedListOfPropertyRole Output;

	[Tooltip("不包含自己")]
	public bool DontContainSelf;

	public override TaskStatus OnUpdate()
	{
		TaskStatus taskStatus = base.OnUpdate();
		if (taskStatus != TaskStatus.Success)
		{
			return taskStatus;
		}
		JHIPCCLDIPC jHIPCCLDIPC = mBattleField;
		StageSide stageSide = m_BattleOwner.HPMLIOLJFFH;
		List<Unique> list = global::CBJBMMNFNCJ<List<Unique>>.BPNNBLKPKGL();
		List<KPMGCBPIFBH> list2 = global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.BPNNBLKPKGL();
		StageSide jHFANBOIACB = FEIGEFKHBMM.GIDOKNDIBFL(stageSide) | FEIGEFKHBMM.HJFNNPONCIM(stageSide);
		jHIPCCLDIPC.IDHPIPJFOED.AFMOPCJIFLJ(jHFANBOIACB, list2, (KPMGCBPIFBH o) => o.OCKGAKBIJOF<PILEAFKLJDG>() && !o.ABNKINHJJGO && o.HDAEKGAKDGL);
		foreach (KPMGCBPIFBH item in list2)
		{
			list.Add(item.LHDLJFHBFHA);
		}
		GetAndCache(ref Output, out var t);
		Output.Value.Clear();
		foreach (Unique item2 in list)
		{
			StageSide? stageSide2 = GetBattleObject(item2)?.HPMLIOLJFFH;
			if (!stageSide2.HasValue)
			{
				continue;
			}
			if (RVA.Value)
			{
				if (stageSide2 == AbstractFilterStageSide.Value)
				{
					Output.Value.Add(item2);
				}
				continue;
			}
			switch (RelativelyFilterStageSide.Value)
			{
			case 1u:
				if (FEIGEFKHBMM.KNHLHBEEDKK(stageSide2.Value, stageSide))
				{
					Output.Value.Add(item2);
				}
				break;
			case 2u:
				if (FEIGEFKHBMM.OOGGGLJHJKG(stageSide2.Value, stageSide))
				{
					Output.Value.Add(item2);
				}
				break;
			}
		}
		if (DontContainSelf)
		{
			for (int num = 0; num < Output.Value.Count; num++)
			{
				if (Output.Value.get_Item(num).Equals(m_BattleOwner.LHDLJFHBFHA))
				{
					Output.Value.RemoveAt(num);
					break;
				}
			}
		}
		JNIOMFNJBID.EJCOJJOOHFG(list);
		JNIOMFNJBID.EJCOJJOOHFG(list2);
		return ReturnAndGetResult(ref Output, t);
	}

	public FilterNoEntitySummonStageSide()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/) < /*Error near IL_0003: ldloc 53 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
