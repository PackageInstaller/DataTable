using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class SelectorRandomTarget : FilterAction
{
	public SharedListOfPropertyRole InputRole;

	public SharedUInt RandomNum;

	public SharedListOfPropertyRole OutputRole;

	public override TaskStatus OnUpdate()
	{
		GetAndCache(ref OutputRole, out var t);
		OutputRole.Value.Clear();
		List<Unique> list = global::CBJBMMNFNCJ<List<Unique>>.BPNNBLKPKGL();
		list.AddRange(InputRole.Value);
		FilterMultiPartBodyByRandom(InputRole.Value, list);
		for (int i = 0; i < RandomNum.Value; i++)
		{
			if (list.Count <= 0)
			{
				break;
			}
			int index = m_AIDecideStaticCache.APIOBIJCHEJ.CFAGEAGKLIM(15).MCHDLFOLIFB(0, list.Count - 1);
			OutputRole.Value.Add(list.get_Item(index));
			list.RemoveAt(index);
		}
		list.Clear();
		global::CBJBMMNFNCJ<List<Unique>>.ReleaseGlobal(list);
		return ReturnAndGetResult(ref OutputRole, t);
	}

	private void FilterMultiPartBodyByRandom(List<Unique> targets, List<Unique> tempList)
	{
		tempList.Clear();
		tempList.AddRange(targets);
		Dictionary<long, List<long>> dictionary = global::CBJBMMNFNCJ<Dictionary<long, List<long>>>.BPNNBLKPKGL();
		foreach (Unique target in targets)
		{
			KPMGCBPIFBH kPMGCBPIFBH = mBattleField.IDHPIPJFOED.DNBBMBFIJIP(target);
			if (kPMGCBPIFBH.OCKGAKBIJOF<KLKCECHCDCL>())
			{
				if (!dictionary.ContainsKey(kPMGCBPIFBH.GPNEDNDNELJ))
				{
					dictionary.set_Item(kPMGCBPIFBH.GPNEDNDNELJ, new List<long>());
				}
				dictionary.get_Item(kPMGCBPIFBH.GPNEDNDNELJ).Add(Unique.MEKONCAOKFG(target));
			}
			if (kPMGCBPIFBH.CIDMEPDFGNC(out EFCPCOHNMBL AAKDAINNPBB))
			{
				if (!dictionary.ContainsKey(AAKDAINNPBB.HHEACJPMMED.ID))
				{
					dictionary.set_Item(AAKDAINNPBB.HHEACJPMMED.ID, new List<long>());
				}
				dictionary.get_Item(AAKDAINNPBB.HHEACJPMMED.ID).Add(Unique.MEKONCAOKFG(target));
			}
		}
		foreach (KeyValuePair<long, List<long>> item in dictionary)
		{
			if (item.Value.Count > RandomNum.Value)
			{
				for (int num = item.Value.Count - (int)RandomNum.Value; num > 0; num--)
				{
					int index = m_AIDecideStaticCache.APIOBIJCHEJ.CFAGEAGKLIM(14).MCHDLFOLIFB(0, item.Value.Count);
					tempList.Remove(Unique.MEKONCAOKFG(item.Value.get_Item(index)));
					item.Value.RemoveAt(index);
				}
			}
		}
	}
}
