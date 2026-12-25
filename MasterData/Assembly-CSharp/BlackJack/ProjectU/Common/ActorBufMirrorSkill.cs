using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class ActorBufMirrorSkill : ActorBufBase
{
	public ActorBufMirrorSkill(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public static bool _0024BP(BattleActorChar p1, int p2)
	{
		if (p1 == null)
		{
			return false;
		}
		foreach (ActorBufMirrorSkill item in p1._0024ohC<ActorBufMirrorSkill>(BufFuncType.BufFuncType_MirrorSkill))
		{
			if (item._0024WlC() && item._0024cP(p2))
			{
				return true;
			}
		}
		return false;
	}

	private bool _0024cP(int p1)
	{
		return m_confInfo.FuncParams.Contains(p1);
	}

	public static MirrorSkillCastContext _0024CP(BattleActorChar p1, int p2, Grid2D p3, Grid2D p4, List<int> p5)
	{
		if (p1 == null || p1._0024iGC() || p1._0024kkC() || p1._0024oGC() == null || !_0024BP(p1, p2))
		{
			return null;
		}
		List<BattleActorChar> list = _0024eP(p1);
		if (list.Count == 0)
		{
			return null;
		}
		Grid2D p6 = p1._0024GGC();
		MirrorSkillCastContext mirrorSkillCastContext = new MirrorSkillCastContext();
		mirrorSkillCastContext.SkillId = p2;
		mirrorSkillCastContext.HasSelectGrid1 = Grid2D._0024HFb(p3, Grid2D.Null);
		mirrorSkillCastContext.HasSelectGrid2 = Grid2D._0024HFb(p4, Grid2D.Null);
		mirrorSkillCastContext.SelectGridOffset1 = (mirrorSkillCastContext.HasSelectGrid1 ? Grid2D._0024KFb(p3, p6) : Grid2D.Null);
		mirrorSkillCastContext.SelectGridOffset2 = (mirrorSkillCastContext.HasSelectGrid2 ? Grid2D._0024KFb(p4, p6) : Grid2D.Null);
		mirrorSkillCastContext.SkillParamList = ((p5 == null) ? null : new List<int>(p5));
		foreach (BattleActorChar item in list)
		{
			mirrorSkillCastContext.RelationActorIds.Add(item._0024wgC());
		}
		return mirrorSkillCastContext;
	}

	public static bool _0024dP(BattleActorChar p1, MirrorSkillCastContext p2, out ActorSkillBase p3, out BattleGrid p4, out BattleGrid p5, out int p6)
	{
		p3 = null;
		p4 = null;
		p5 = null;
		p6 = 0;
		if (p1 == null || p2 == null || p1._0024iGC() || p1._0024kkC() || p1._0024oGC() == null)
		{
			return false;
		}
		IBattleActorCompSkillEnv battleActorCompSkillEnv = ((IBattleActorCompOwner)p1)._0024StC();
		p3 = ActorSkillFactory._0024CFA(p2.SkillId, battleActorCompSkillEnv);
		if (p3 == null)
		{
			return false;
		}
		Grid2D p7 = p1._0024GGC();
		Grid2D grid2D = (p2.HasSelectGrid1 ? Grid2D._0024kFb(p7, p2.SelectGridOffset1) : Grid2D.Null);
		Grid2D grid2D2 = (p2.HasSelectGrid2 ? Grid2D._0024kFb(p7, p2.SelectGridOffset2) : Grid2D.Null);
		if (!p3._0024quC(p1._0024oGC(), grid2D, grid2D2, out p6))
		{
			p3 = null;
			return false;
		}
		p4 = (p2.HasSelectGrid1 ? battleActorCompSkillEnv._0024ZUC(grid2D) : null);
		p5 = (p2.HasSelectGrid2 ? battleActorCompSkillEnv._0024ZUC(grid2D2) : null);
		return true;
	}

	public static void _0024DP(BattleActorChar p1, MirrorSkillCastContext p2)
	{
		if (p1 == null || p2 == null || p1._0024iGC() || p1._0024kkC())
		{
			return;
		}
		FightCtx fightCtx = p1._0024ghC();
		if (fightCtx == null || fightCtx.IsMirrorSkillCasting)
		{
			return;
		}
		fightCtx.IsMirrorSkillCasting = true;
		try
		{
			IBattleActorEnv battleActorEnv = ((IBattleActorCompOwner)p1)._0024OtC();
			foreach (int relationActorId in p2.RelationActorIds)
			{
				if (p1._0024iGC() || p1._0024kkC())
				{
					break;
				}
				if (_0024dP(battleActorEnv._0024Ved(relationActorId) as BattleActorChar, p2, out var p3, out var p4, out var p5, out var _))
				{
					_0024fP(fightCtx, p3, p4, p5, p2.SkillParamList);
				}
			}
		}
		finally
		{
			fightCtx.IsMirrorSkillCasting = false;
		}
	}

	private static List<BattleActorChar> _0024eP(BattleActorChar p1)
	{
		HashSet<int> p2 = new HashSet<int>();
		List<BattleActorChar> list = new List<BattleActorChar>();
		IBattleActorEnv battleActorEnv = ((IBattleActorCompOwner)p1)._0024OtC();
		BattleActorChar battleActorChar = p1.Master;
		if (battleActorChar == null && p1.MasterID > 0)
		{
			battleActorChar = battleActorEnv._0024Ved(p1.MasterID) as BattleActorChar;
		}
		_0024EP(battleActorChar, p2, list);
		List<BattleActorChar> list2 = new List<BattleActorChar>();
		foreach (BattleActorChar item in battleActorEnv._0024QVC())
		{
			if (item != null && item.MasterID == p1._0024wgC())
			{
				list2.Add(item);
			}
		}
		list2.Sort((BattleActorChar battleActorChar2, BattleActorChar battleActorChar3) => battleActorChar2._0024wgC().CompareTo(battleActorChar3._0024wgC()));
		foreach (BattleActorChar item2 in list2)
		{
			_0024EP(item2, p2, list);
		}
		return list;
	}

	private static void _0024EP(BattleActorChar p1, HashSet<int> p2, List<BattleActorChar> p3)
	{
		if (p1 != null && !p1._0024iGC() && !p1._0024kkC() && p1._0024oGC() != null && p2.Add(p1._0024wgC()))
		{
			p3.Add(p1);
		}
	}

	private static void _0024fP(FightCtx p1, ActorSkillBase p2, BattleGrid p3, BattleGrid p4, List<int> p5)
	{
		BattleActionStage curStage = p1.CurStage;
		AttackStage attackStage = p1.AttackStage;
		CooperateAttackStage cooperateAttackStage = p1.CooperateAttackStage;
		ActorSkillBase activeSkill = p1.ActiveSkill;
		ActorSkillBase actionInitiatorActiveSkill = p1.ActionInitiatorActiveSkill;
		ActorSkillBase curSkill = p1.CurSkill;
		BattleActorChar actionInitiator = p1.ActionInitiator;
		AttackInfo activeSkillAttackInfo = p1.ActiveSkillAttackInfo;
		BattleActorChar battleActorChar = p2._0024WtC() as BattleActorChar;
		IBattleActorEnv battleActorEnv = ((IBattleActorCompOwner)battleActorChar)._0024OtC();
		BattleActorChar p6 = battleActorEnv._0024kEd() as BattleActorChar;
		try
		{
			p1.CurStage = BattleActionStage.None;
			p1.AttackStage = AttackStage.NormalAttackStage_None;
			p1.CooperateAttackStage = CooperateAttackStage.None;
			p1.ActiveSkill = p2;
			p1.ActionInitiatorActiveSkill = p2;
			p1.CurSkill = null;
			p1.ActionInitiator = battleActorChar;
			p1.ActiveSkillAttackInfo = null;
			battleActorEnv._0024KEd(battleActorChar);
			List<int> p7 = ((p5 == null) ? null : new List<int>(p5));
			p2._0024JTC(p3, p4, out var _, null, p5: false, p7);
		}
		finally
		{
			p1.CurStage = curStage;
			p1.AttackStage = attackStage;
			p1.CooperateAttackStage = cooperateAttackStage;
			p1.ActiveSkill = activeSkill;
			p1.ActionInitiatorActiveSkill = actionInitiatorActiveSkill;
			p1.CurSkill = curSkill;
			p1.ActionInitiator = actionInitiator;
			p1.ActiveSkillAttackInfo = activeSkillAttackInfo;
			battleActorEnv._0024KEd(p6);
		}
	}
}
