using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class SelectorRandomGridOrTarget : FilterAction
{
	public SharedListOfPropertyRole InputRole;

	public SharedListOfGrid InputGrids;

	public SharedUInt RandomNum;

	public bool IsSelectGrid = true;

	public SharedListOfPropertyRole OutputRole;

	public SharedListOfGrid OutputGrids;

	public override TaskStatus OnUpdate()
	{
		if (IsSelectGrid)
		{
			GetAndCache(ref OutputGrids, out var t);
			RandomInput(GetForeachCache(InputGrids), OutputGrids.Value);
			return ReturnAndGetResult(ref OutputGrids, t);
		}
		GetAndCache(ref OutputRole, out var t2);
		List<Unique> list = global::CBJBMMNFNCJ<List<Unique>>.BPNNBLKPKGL();
		if (!IsSelectGrid)
		{
			FilterMultiPartBodyByRandom(GetForeachCache(InputRole), list);
		}
		RandomInput(list, OutputRole.Value);
		JNIOMFNJBID.EJCOJJOOHFG(list);
		return ReturnAndGetResult(ref OutputRole, t2);
	}

	private void RandomInput<T>(IReadOnlyCollection<T> input, List<T> output)
	{
		if (input == null || input.Count <= 0)
		{
			NKPCJIMOOLG.HCACLDKOOCC(FriendlyName + " input is null or empty");
			return;
		}
		List<T> list = global::CBJBMMNFNCJ<List<T>>.BPNNBLKPKGL();
		list.Clear();
		list.AddRange(input);
		for (int i = 0; i < RandomNum.Value && i < list.Count; i++)
		{
			int num = list.Count - i - 1;
			int index = m_AIDecideStaticCache.APIOBIJCHEJ.CFAGEAGKLIM(14).MCHDLFOLIFB(0, num);
			T val = list.get_Item(index);
			output.Add(val);
			list.set_Item(index, list.get_Item(num));
			list.set_Item(num, val);
		}
		list.Clear();
		JNIOMFNJBID.EJCOJJOOHFG(list);
	}

	private void FilterMultiPartBodyByRandom(List<Unique> targets, List<Unique> tempList)
	{
		tempList.Clear();
		tempList.AddRange(targets);
		global::BNCEPBILNNN<long, List<long>> bNCEPBILNNN = global::CBJBMMNFNCJ<global::BNCEPBILNNN<long, List<long>>>.BPNNBLKPKGL();
		foreach (Unique target in targets)
		{
			KPMGCBPIFBH kPMGCBPIFBH = mBattleField.IDHPIPJFOED.DNBBMBFIJIP(target);
			if (kPMGCBPIFBH.OCKGAKBIJOF<KLKCECHCDCL>())
			{
				if (!bNCEPBILNNN.TryGetValue(kPMGCBPIFBH.GPNEDNDNELJ, out var IMBDBDFDNLH))
				{
					IMBDBDFDNLH = global::CBJBMMNFNCJ<List<long>>.BPNNBLKPKGL();
					bNCEPBILNNN.set_Item(kPMGCBPIFBH.GPNEDNDNELJ, IMBDBDFDNLH);
				}
				IMBDBDFDNLH.Add(Unique.MEKONCAOKFG(target));
			}
			if (kPMGCBPIFBH.CIDMEPDFGNC(out EFCPCOHNMBL AAKDAINNPBB))
			{
				if (!bNCEPBILNNN.TryGetValue(AAKDAINNPBB.HHEACJPMMED.ID, out var IMBDBDFDNLH2))
				{
					IMBDBDFDNLH2 = global::CBJBMMNFNCJ<List<long>>.BPNNBLKPKGL();
					bNCEPBILNNN.set_Item(AAKDAINNPBB.HHEACJPMMED.ID, IMBDBDFDNLH2);
				}
				IMBDBDFDNLH2.Add(Unique.MEKONCAOKFG(target));
			}
		}
		using (global::BNCEPBILNNN<long, List<long>>.OKOALALABEE oKOALALABEE = bNCEPBILNNN.GGGLCIHLBOA())
		{
			while (oKOALALABEE.MoveNext())
			{
				KeyValuePair<long, List<long>> current2 = oKOALALABEE.CPBCCELOMJJ;
				if (current2.Value.Count > RandomNum.Value)
				{
					for (int num = current2.Value.Count - (int)RandomNum.Value; num > 0; num--)
					{
						int index = m_AIDecideStaticCache.APIOBIJCHEJ.CFAGEAGKLIM(14).MCHDLFOLIFB(0, current2.Value.Count);
						tempList.Remove(Unique.MEKONCAOKFG(current2.Value.get_Item(index)));
						current2.Value.RemoveAt(index);
					}
				}
			}
		}
		using (global::BNCEPBILNNN<long, List<long>>.OKOALALABEE oKOALALABEE = bNCEPBILNNN.GGGLCIHLBOA())
		{
			while (oKOALALABEE.MoveNext())
			{
				JNIOMFNJBID.EJCOJJOOHFG(oKOALALABEE.CPBCCELOMJJ.Value);
			}
		}
		JNIOMFNJBID.EJCOJJOOHFG(bNCEPBILNNN);
	}
}
