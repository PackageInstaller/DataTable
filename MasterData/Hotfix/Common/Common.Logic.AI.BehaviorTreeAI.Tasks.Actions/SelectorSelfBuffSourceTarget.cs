using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Battle.Define;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class SelectorSelfBuffSourceTarget : FilterAction
{
	public SharedUInt Buff;

	public List<EBuffTag> BuffTags;

	public SharedListOfPropertyRole OutputTarget;

	public override TaskStatus OnUpdate()
	{
		GetAndCache(ref OutputTarget, out var t);
		OutputTarget.Value.Clear();
		m_BattleOwner.CIDMEPDFGNC(out PAHBFDAMEIH AAKDAINNPBB);
		if (AAKDAINNPBB != null)
		{
			if (AAKDAINNPBB.ELGKOHNMLAJ((int)Buff.Value, out var OCHPJOOGPJG) && !OCHPJOOGPJG.LADOMFNPHAO && !OCHPJOOGPJG.CHOJAILHNIJ.LADOMFNPHAO)
			{
				OutputTarget.Value.Add(OCHPJOOGPJG.OLGAMPAGFCE);
			}
			if (BuffTags != null && BuffTags.Count > 0)
			{
				ulong num = 0uL;
				foreach (EBuffTag buffTag in BuffTags)
				{
					num |= (ulong)buffTag;
				}
				List<EGIAOLOPOLM> list = global::CBJBMMNFNCJ<List<EGIAOLOPOLM>>.BPNNBLKPKGL();
				AAKDAINNPBB.OCLCEHELBIM(num, list);
				foreach (EGIAOLOPOLM item in list)
				{
					if (!item.CHOJAILHNIJ.LADOMFNPHAO)
					{
						OutputTarget.Value.Add(item.OLGAMPAGFCE);
					}
				}
				JNIOMFNJBID.EJCOJJOOHFG(list);
			}
		}
		return ReturnAndGetResult(ref OutputTarget, t);
	}
}
