using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Utils;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;
using GF2.FixedMath;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

internal class SelectorRollSkillSafeGrid : FilterAction
{
	public SharedSkillID SkillId;

	public SharedListOfGrid Positions;

	public int HighCoverScope;

	public int HalfCoverScope;

	[Tooltip("True:只取分数最高的格子 False:有掩体的都要")]
	public bool OnlyHighestScope = true;

	public SharedListOfPropertyRole Enemies;

	public SharedListOfGrid OutputReleaseGrid;

	public SharedListOfGrid OutputMoveGrid;

	public override TaskStatus OnUpdate()
	{
		m_BattleOwner.CIDMEPDFGNC(out IKEHNJBMBPO AAKDAINNPBB);
		CGDNCFOLPIG cGDNCFOLPIG = AAKDAINNPBB?.KDDGBCHFDKJ(SkillId.Value);
		BNHJPKNHGOC bNHJPKNHGOC = cGDNCFOLPIG?.OHJJNCNJCCN.IJIKJPIEEGG ?? BNHJPKNHGOC.None;
		if (bNHJPKNHGOC != BNHJPKNHGOC.Roll && bNHJPKNHGOC != BNHJPKNHGOC.TranslateSelf2AssignArea)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"SelectorRollSkillSafeGrid skillId:{SkillId.Value} Mould不是 Roll 或 TranslateSelf2AssignArea");
			return TaskStatus.Failure;
		}
		GetAndCache(ref OutputReleaseGrid, out var t);
		GetAndCache(ref OutputMoveGrid, out var t2);
		List<EKCFANBOHEA> list = global::CBJBMMNFNCJ<List<EKCFANBOHEA>>.BPNNBLKPKGL();
		List<NCNLJOAEJGK> result = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		List<KPMGCBPIFBH> list2 = global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.BPNNBLKPKGL();
		List<uint> foreachCache = GetForeachCache(Positions);
		int maxScope = 0;
		if (Enemies.IsNone || Enemies.Value == null)
		{
			list2.AddRange(m_AIDecideStaticCache.JAEPKKLOMPN);
		}
		else
		{
			foreach (Unique item in Enemies.Value)
			{
				KPMGCBPIFBH battleObject = GetBattleObject(item);
				if (battleObject != null && !battleObject.LADOMFNPHAO)
				{
					list2.Add(battleObject);
				}
			}
		}
		foreach (uint item2 in foreachCache)
		{
			NCNLJOAEJGK nCNLJOAEJGK = m_GridMap.EFNOKNLJFLE(item2);
			if (IsInvalidGrid(nCNLJOAEJGK))
			{
				continue;
			}
			PFCALOHBMDJ oNPBCOBKFAG = new PFCALOHBMDJ(nCNLJOAEJGK, m_BattleOwner.JJFJOECBHPM);
			result.Clear();
			BattleBtUtils.GetGridsInSkillRangeAndInBound(mBattleField, cGDNCFOLPIG, nCNLJOAEJGK, fix64.Zero, ref result, (int)m_BattleOwner.AENAHKGIEBP, ignoreLayer: false);
			foreach (NCNLJOAEJGK item3 in result)
			{
				if (item3.GPNEDNDNELJ == nCNLJOAEJGK.GPNEDNDNELJ || !CNCNIMPHOAM.MLNHPLEMJGN(mBattleField.BMEPLLHOOAJ, mBattleField.GPOKKJPMEGB.BONJLMMGMMJ, mBattleField.GCHKIALMBPP, oNPBCOBKFAG, new PFCALOHBMDJ(item3, KKKHLGEPPEJ.None), cGDNCFOLPIG, m_BattleOwner.BHHDFGNPJGE, JHEMHIPNCMC: false))
				{
					continue;
				}
				int num = 0;
				foreach (KPMGCBPIFBH item4 in list2)
				{
					if (item4 == null || !BattleBtUtils.GetShieldAndDefend(m_GridMap, m_CoverQuery, item3, item4.BHHDFGNPJGE, list))
					{
						continue;
					}
					foreach (EKCFANBOHEA item5 in list)
					{
						if (item5.MAOAIACCANA)
						{
							num = ((!item5.COOBGELKIEI) ? (num + HalfCoverScope) : (num + HighCoverScope));
						}
					}
				}
				CheckResult(num, ref maxScope, item2, item3);
			}
		}
		global::CBJBMMNFNCJ<List<EKCFANBOHEA>>.ReleaseGlobal(list);
		global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(result);
		global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.ReleaseGlobal(list2);
		ReturnAndGetResult(ref OutputMoveGrid, t2);
		return ReturnAndGetResult(ref OutputReleaseGrid, t);
		bool IsInvalidGrid(NCNLJOAEJGK g)
		{
			if (g != null)
			{
				return !m_GridMap.BJLHJLFKMMM(g);
			}
			return true;
		}
	}

	private void CheckResult(int scope, ref int maxScope, uint atkGridId, NCNLJOAEJGK targetGrid)
	{
		if (OnlyHighestScope && scope > maxScope)
		{
			maxScope = scope;
			OutputMoveGrid.Value.Clear();
			OutputMoveGrid.Value.Add(atkGridId);
			OutputReleaseGrid.Value.Clear();
			OutputReleaseGrid.Value.Add(targetGrid.GPNEDNDNELJ);
		}
		else if (!OnlyHighestScope && scope > 0)
		{
			OutputMoveGrid.Value.Add(atkGridId);
			OutputReleaseGrid.Value.Add(targetGrid.GPNEDNDNELJ);
		}
	}
}
