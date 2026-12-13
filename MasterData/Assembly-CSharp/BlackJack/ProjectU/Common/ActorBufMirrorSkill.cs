using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class ActorBufMirrorSkill : ActorBufBase
{
	public ActorBufMirrorSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public static bool _0024BP(BattleActorChar _1, int _1)
	{
		if (_1 == null)
		{
			return false;
		}
		foreach (ActorBufMirrorSkill item in _1._0024sgC<ActorBufMirrorSkill>(BufFuncType.BufFuncType_MirrorSkill))
		{
			if (item._0024zkC() && item._0024cP(_1))
			{
				return true;
			}
		}
		return false;
	}

	private bool _0024cP(int _1)
	{
		return m_confInfo.FuncParams.Contains(_1);
	}

	public static MirrorSkillCastContext _0024CP(BattleActorChar _1, int _1, Grid2D _1, Grid2D _1, List<int> _1)
	{
		if (_1 == null || _1._0024MFC() || _1._0024ojC() || _1._0024SFC() == null || !_0024BP(_1, _1))
		{
			return null;
		}
		List<BattleActorChar> list = _0024eP(_1);
		if (list.Count == 0)
		{
			return null;
		}
		Grid2D grid2D = _1._0024lFC();
		MirrorSkillCastContext mirrorSkillCastContext = new MirrorSkillCastContext();
		mirrorSkillCastContext.SkillId = _1;
		mirrorSkillCastContext.HasSelectGrid1 = Grid2D._0024Bfb(_1, Grid2D.Null);
		mirrorSkillCastContext.HasSelectGrid2 = Grid2D._0024Bfb(_1, Grid2D.Null);
		mirrorSkillCastContext.SelectGridOffset1 = (mirrorSkillCastContext.HasSelectGrid1 ? Grid2D._0024Efb(_1, grid2D) : Grid2D.Null);
		mirrorSkillCastContext.SelectGridOffset2 = (mirrorSkillCastContext.HasSelectGrid2 ? Grid2D._0024Efb(_1, grid2D) : Grid2D.Null);
		mirrorSkillCastContext.SkillParamList = ((_1 == null) ? null : new List<int>(_1));
		foreach (BattleActorChar item in list)
		{
			mirrorSkillCastContext.RelationActorIds.Add(item._0024AFC());
		}
		return mirrorSkillCastContext;
	}

	public static bool _0024dP(BattleActorChar _1, MirrorSkillCastContext _1, out ActorSkillBase _1, out BattleGrid _1, out BattleGrid _1, out int _1)
	{
		_1 = null;
		_1 = null;
		_1 = null;
		_1 = 0;
		if (_1 == null || _1 == null || _1._0024MFC() || _1._0024ojC() || _1._0024SFC() == null)
		{
			return false;
		}
		IBattleActorCompSkillEnv battleActorCompSkillEnv = ((IBattleActorCompOwner)_1)._0024usC();
		_1 = ActorSkillFactory._0024xfA(_1.SkillId, battleActorCompSkillEnv);
		if (_1 == null)
		{
			return false;
		}
		Grid2D grid2D = _1._0024lFC();
		Grid2D grid2D2 = (_1.HasSelectGrid1 ? Grid2D._0024efb(grid2D, _1.SelectGridOffset1) : Grid2D.Null);
		Grid2D grid2D3 = (_1.HasSelectGrid2 ? Grid2D._0024efb(grid2D, _1.SelectGridOffset2) : Grid2D.Null);
		if (!_1._0024qtC(_1._0024SFC(), grid2D2, grid2D3, out _1))
		{
			_1 = null;
			return false;
		}
		_1 = (_1.HasSelectGrid1 ? battleActorCompSkillEnv._0024zTC(grid2D2) : null);
		_1 = (_1.HasSelectGrid2 ? battleActorCompSkillEnv._0024zTC(grid2D3) : null);
		return true;
	}

	public static void _0024DP(BattleActorChar _1, MirrorSkillCastContext _1)
	{
		if (_1 == null || _1 == null || _1._0024MFC() || _1._0024ojC())
		{
			return;
		}
		FightCtx fightCtx = _1._0024kgC();
		if (fightCtx == null || fightCtx.IsMirrorSkillCasting)
		{
			return;
		}
		fightCtx.IsMirrorSkillCasting = true;
		try
		{
			IBattleActorEnv battleActorEnv = ((IBattleActorCompOwner)_1)._0024qsC();
			foreach (int relationActorId in _1.RelationActorIds)
			{
				if (_1._0024MFC() || _1._0024ojC())
				{
					break;
				}
				if (_0024dP(battleActorEnv._0024Tdd(relationActorId) as BattleActorChar, _1, out var _2, out var _3, out var _4, out var _))
				{
					_0024fP(fightCtx, _2, _3, _4, _1.SkillParamList);
				}
			}
		}
		finally
		{
			fightCtx.IsMirrorSkillCasting = false;
		}
	}

	private static List<BattleActorChar> _0024eP(BattleActorChar _1)
	{
		HashSet<int> hashSet = new HashSet<int>();
		List<BattleActorChar> list = new List<BattleActorChar>();
		IBattleActorEnv battleActorEnv = ((IBattleActorCompOwner)_1)._0024qsC();
		BattleActorChar battleActorChar = _1.Master;
		if (battleActorChar == null && _1.MasterID > 0)
		{
			battleActorChar = battleActorEnv._0024Tdd(_1.MasterID) as BattleActorChar;
		}
		_0024EP(battleActorChar, hashSet, list);
		List<BattleActorChar> list2 = new List<BattleActorChar>();
		foreach (BattleActorChar item in battleActorEnv._0024qUC())
		{
			if (item != null && item.MasterID == _1._0024AFC())
			{
				list2.Add(item);
			}
		}
		list2.Sort((BattleActorChar battleActorChar2, BattleActorChar battleActorChar3) => battleActorChar2._0024AFC().CompareTo(battleActorChar3._0024AFC()));
		foreach (BattleActorChar item2 in list2)
		{
			_0024EP(item2, hashSet, list);
		}
		return list;
	}

	private static void _0024EP(BattleActorChar _1, HashSet<int> _1, List<BattleActorChar> _1)
	{
		if (_1 != null && !_1._0024MFC() && !_1._0024ojC() && _1._0024SFC() != null && _1.Add(_1._0024AFC()))
		{
			_1.Add(_1);
		}
	}

	private static void _0024fP(FightCtx _1, ActorSkillBase _1, BattleGrid _1, BattleGrid _1, List<int> _1)
	{
		BattleActionStage curStage = _1.CurStage;
		AttackStage attackStage = _1.AttackStage;
		CooperateAttackStage cooperateAttackStage = _1.CooperateAttackStage;
		ActorSkillBase activeSkill = _1.ActiveSkill;
		ActorSkillBase actionInitiatorActiveSkill = _1.ActionInitiatorActiveSkill;
		ActorSkillBase curSkill = _1.CurSkill;
		BattleActorChar actionInitiator = _1.ActionInitiator;
		AttackInfo activeSkillAttackInfo = _1.ActiveSkillAttackInfo;
		BattleActorChar battleActorChar = _1._0024ysC() as BattleActorChar;
		IBattleActorEnv battleActorEnv = ((IBattleActorCompOwner)battleActorChar)._0024qsC();
		BattleActorChar battleActorChar2 = battleActorEnv._0024iDd() as BattleActorChar;
		try
		{
			_1.CurStage = BattleActionStage.None;
			_1.AttackStage = AttackStage.NormalAttackStage_None;
			_1.CooperateAttackStage = CooperateAttackStage.None;
			_1.ActiveSkill = _1;
			_1.ActionInitiatorActiveSkill = _1;
			_1.CurSkill = null;
			_1.ActionInitiator = battleActorChar;
			_1.ActiveSkillAttackInfo = null;
			battleActorEnv._0024IDd(battleActorChar);
			List<int> list = ((_1 == null) ? null : new List<int>(_1));
			_1._0024lSC(_1, _1, out var _, null, _1: false, list);
		}
		finally
		{
			_1.CurStage = curStage;
			_1.AttackStage = attackStage;
			_1.CooperateAttackStage = cooperateAttackStage;
			_1.ActiveSkill = activeSkill;
			_1.ActionInitiatorActiveSkill = actionInitiatorActiveSkill;
			_1.CurSkill = curSkill;
			_1.ActionInitiator = actionInitiator;
			_1.ActiveSkillAttackInfo = activeSkillAttackInfo;
			battleActorEnv._0024IDd(battleActorChar2);
		}
	}
}
