using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.FixedMath;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

internal class GetSecondSkillRange : FilterAction
{
	public SharedSkillID SkillID;

	public SharedListOfGrid MoveGrids;

	public SharedListOfGrid OutputSkillRange;

	public override TaskStatus OnUpdate()
	{
		if (SkillID.IsNone || MoveGrids.Value.Count == 0)
		{
			return TaskStatus.Failure;
		}
		HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(SkillID.Value);
		if (!dataById.CHAIHIMEKDB.HasValue)
		{
			return TaskStatus.Failure;
		}
		ALGDNACNAHL second = dataById.CHAIHIMEKDB.Value;
		List<NCNLJOAEJGK> PLDNADKNAIA = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		CNCNIMPHOAM.OLKDKINAABA(mBattleField.BMEPLLHOOAJ, mBattleField.BMEPLLHOOAJ.EFNOKNLJFLE(MoveGrids.Value.get_Item(0)), fix64.Zero, in second.FCAIJKDEKHF.HALKACEDFEP, ref PLDNADKNAIA, null, (CNCNIMPHOAM.KIODIPANMDI?)null);
		GetAndCache(ref OutputSkillRange, out var t);
		List<FIAGOEOCIMH> cellMoulds = global::CBJBMMNFNCJ<List<FIAGOEOCIMH>>.BPNNBLKPKGL();
		foreach (NCNLJOAEJGK item in PLDNADKNAIA)
		{
			if (CheckMagicField(item.GPNEDNDNELJ))
			{
				OutputSkillRange.Value.Add(item.GPNEDNDNELJ);
			}
		}
		JNIOMFNJBID.EJCOJJOOHFG(cellMoulds);
		JNIOMFNJBID.EJCOJJOOHFG(PLDNADKNAIA);
		ReturnAndGetResult(ref OutputSkillRange, t);
		return TaskStatus.Success;
		bool CheckMagicField(uint gridId)
		{
			cellMoulds.Clear();
			mBattleField.FPJLEKNLJGA.ILGCKDEJLMF(gridId, cellMoulds);
			for (int i = 0; i < cellMoulds.Count; i++)
			{
				FIAGOEOCIMH fIAGOEOCIMH = cellMoulds.get_Item(i);
				if ((1 != second.GDMLLGDPGJO || !FEIGEFKHBMM.KNHLHBEEDKK(fIAGOEOCIMH.ABJMHMEFHOE, m_BattleOwner.HPMLIOLJFFH)) && (2 != second.GDMLLGDPGJO || !FEIGEFKHBMM.OOGGGLJHJKG(fIAGOEOCIMH.ABJMHMEFHOE, m_BattleOwner.HPMLIOLJFFH)))
				{
					if (second.EHKEKDPHHIF != 0 && second.EHKEKDPHHIF == fIAGOEOCIMH.HCLBCJJABAJ)
					{
						return true;
					}
					if (second.ALFNCBELBMB != 0)
					{
						LJDMKEIMDCM dataById2 = LKPKEOCIFAI.KKOOMGPLPPI.GetDataById(fIAGOEOCIMH.HCLBCJJABAJ);
						if (dataById2 != null && dataById2.MKDCIJONPHJ((long)second.ALFNCBELBMB))
						{
							return true;
						}
					}
					if (second.FODFFADPLDA != 0 && second.FODFFADPLDA == fIAGOEOCIMH.NIGNAOPNOIE)
					{
						return true;
					}
				}
			}
			return false;
		}
	}
}
