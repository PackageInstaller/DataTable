using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class BattleCompFight4SixXuanXu : BattleCompFight4PVE, IBattleCompFightLingMaiGuanZhu, IBattleCompFightBase, IBattleCompBase, IBattleFightBase, IBattleEventProcessor
{
	private sealed class TalismanTaskRuntimeInfo
	{
		public int m_slotIndex;

		public int m_originalTalismanId;

		public int m_currentTalismanId;

		public int m_deriveTalismanId;

		public int m_restoreTalismanId;

		public ConfigDataSixXuanXuTalismanTaskInfo m_taskInfo;

		public int m_progress;

		public bool m_isCompleted;

		public readonly Dictionary<int, int> m_actorProgress = new Dictionary<int, int>();

		public void _0024dqA()
		{
			m_taskInfo = null;
			m_deriveTalismanId = 0;
			_0024DqA();
		}

		public void _0024DqA()
		{
			m_progress = 0;
			m_actorProgress.Clear();
		}
	}

	private const int _0024lt = 10000;

	private readonly int _0024Lt;

	private readonly int _0024mt;

	private readonly List<int> _0024Mt;

	private ConfigDataSixXuanXuMutationInfo _0024nt;

	private int _0024Nt;

	private bool _0024ot;

	private ActorSign _0024Ot = ActorSign.ActorSign_None;

	private int _0024pt = 10000;

	private int _0024Pt;

	private bool _0024qt;

	private bool _0024Qt;

	private IBattleCompStat _0024rt;

	private readonly List<LingMaiDamageRateInfo> _0024Rt = new List<LingMaiDamageRateInfo>();

	private LingMaiDamageRateInfo _0024st;

	private bool _0024St;

	private readonly List<ConfigDataTalismanEffectInfo> _0024tt = new List<ConfigDataTalismanEffectInfo>();

	private readonly List<int> _0024Tt = new List<int>();

	private readonly Dictionary<int, int> _0024ut = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _0024Ut = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _0024vt = new Dictionary<int, int>();

	private readonly HashSet<int> _0024Vt = new HashSet<int>();

	private readonly Dictionary<KeyValuePair<int, int>, int> _0024wt = new Dictionary<KeyValuePair<int, int>, int>();

	private readonly HashSet<KeyValuePair<KeyValuePair<int, int>, ContextState>> _0024Wt = new HashSet<KeyValuePair<KeyValuePair<int, int>, ContextState>>();

	private readonly Dictionary<BattleEventOnActorOnHit, ContextState> _0024xt = new Dictionary<BattleEventOnActorOnHit, ContextState>();

	private readonly List<SixXuanXuTalismanRateInfo> _0024Xt = new List<SixXuanXuTalismanRateInfo>();

	private readonly Dictionary<int, int> _0024yt = new Dictionary<int, int>();

	private int _0024Yt;

	private readonly List<SixXuanXuTalismanRateInfo> _0024zt = new List<SixXuanXuTalismanRateInfo>();

	private int _0024Zt;

	private bool _0024aT;

	private readonly List<SixXuanXuTalismanRateInfo> _0024AT = new List<SixXuanXuTalismanRateInfo>();

	private bool _0024bT;

	private int _0024BT;

	private int _0024cT;

	private int _0024CT;

	private int _0024dT;

	private readonly List<SixXuanXuTalismanRateInfo> _0024DT = new List<SixXuanXuTalismanRateInfo>();

	private readonly List<SixXuanXuTalismanRateInfo> _0024eT = new List<SixXuanXuTalismanRateInfo>();

	private int _0024ET;

	private int _0024fT;

	private int _0024FT;

	private CareerType? _0024gT;

	private int _0024GT;

	private readonly List<SixXuanXuTalismanRateInfo> _0024hT = new List<SixXuanXuTalismanRateInfo>();

	private bool _0024HT;

	private readonly Dictionary<int, int> _0024iT = new Dictionary<int, int>();

	private readonly List<int> _0024IT = new List<int>();

	private readonly Dictionary<int, int> _0024jT = new Dictionary<int, int>();

	private readonly List<TalismanTaskRuntimeInfo> _0024JT = new List<TalismanTaskRuntimeInfo>();

	public BattleCompFight4SixXuanXu(IBattleCompOwner _1, uint _1, int _1, int _1, List<int> _1)
		: base(_1, _1)
	{
		_0024Lt = _1;
		_0024mt = _1;
		_0024Mt = ((_1 != null) ? new List<int>(_1) : null);
	}

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		_0024rt = m_owner._0024ZCd();
		_0024vOA();
		_0024VOA();
		return true;
	}

	public override bool _0024iUC()
	{
		if (!base._0024iUC())
		{
			return false;
		}
		m_owner._0024wCd()._0024EBd((BattleTeamPlayer battleTeamPlayer) =>
		{
			if (battleTeamPlayer != null && battleTeamPlayer._0024oHA() == ControllerId.ControllerId_AttackPlayer0)
			{
				_0024HpA();
			}
		});
		return true;
	}

	public override void _0024jUC()
	{
		_0024xt.Clear();
		m_owner._0024wCd()._0024fBd((BattleTeamPlayer battleTeamPlayer) =>
		{
			if (battleTeamPlayer != null && battleTeamPlayer._0024oHA() == ControllerId.ControllerId_AttackPlayer0)
			{
				_0024HpA();
			}
		});
		base._0024jUC();
	}

	public override void _0024KUC(BattleEvent _1)
	{
		base._0024KUC(_1);
		switch (_1._0024GYA())
		{
		case BattleEventType.BattleEventType_OnBattleTurnStart:
			if (_1 is BattleEventOnBattleTurnStart battleEventOnBattleTurnStart)
			{
				_0024wOA(battleEventOnBattleTurnStart.Turn);
			}
			break;
		case BattleEventType.BattleEventType_UseSkill:
			if (_1 is BattleEventOnActorUseSkill battleEventOnActorUseSkill)
			{
				_0024KpA(battleEventOnActorUseSkill.Actor, battleEventOnActorUseSkill.SkillId);
				_0024WPA(battleEventOnActorUseSkill.Actor, battleEventOnActorUseSkill.SkillId);
			}
			break;
		case BattleEventType.BattleEventType_OnActorActionEnd:
			if (_1 is BattleEventOnActorActionEnd battleEventOnActorActionEnd)
			{
				_0024WOA(battleEventOnActorActionEnd.Actor);
				_0024yPA(battleEventOnActorActionEnd.Actor);
			}
			break;
		case BattleEventType.BattleEventType_OnActorDie:
			if (_1 is BattleEventOnActorDie battleEventOnActorDie)
			{
				_0024LpA(battleEventOnActorDie.DeadActor, battleEventOnActorDie.AttackActor);
				_0024VPA(battleEventOnActorDie.DeadActor, battleEventOnActorDie.AttackActor);
			}
			break;
		case BattleEventType.BattleEventType_OnActorOnHit:
			if (_1 is BattleEventOnActorOnHit battleEventOnActorOnHit)
			{
				_0024xt.TryGetValue(battleEventOnActorOnHit, out var value);
				_0024xt.Remove(battleEventOnActorOnHit);
				_0024mpA(battleEventOnActorOnHit.Actor, battleEventOnActorOnHit.DamageInfo, value);
			}
			break;
		}
	}

	public override void _0024kYC(BattleActorChar _1, ActorSkillBase _1, DamageInfo _1, bool _1, bool _1)
	{
		if (!_0024ot || !_1 || _1 == null || _1.m_sourceInfo == null || _1.m_sourceInfo.m_srcType != DamageSourceType.Skill || !_0024fpA(_1))
		{
			return;
		}
		int damage = _1.m_damage;
		int num = _0024KYC(_1);
		List<SixXuanXuTalismanRateInfo> list = (_1 ? null : new List<SixXuanXuTalismanRateInfo>());
		int num2 = _0024UOA(_1, _1, _1, _1, num, list);
		if (!_1)
		{
			int num3 = num - _0024qpA(list);
			_0024XpA(_1, list);
			if (list.Count > 0)
			{
				m_compProcessQueue._0024lAb(list, num3, num2);
			}
			if (_0024rt != null)
			{
				_0024rt._0024aGd(num2);
			}
			_0024cpA(_1, num, num2, _1: true);
			_0024XPA(_1, num2);
		}
		if (num2 != 10000)
		{
			Fix64 fix = (Fix64)damage * ((Fix64)num2 / Formula.Fix64_10000);
			_1.m_damage = (int)((!(fix > Fix64.Zero)) ? 1 : ((long)fix));
			DebugUtility._0024qdb("SixXuanXu LingMai damage modify, entryId:{0}, actorId:{1}, skillId:{2}, rate:{3}, damage:{4}->{5}, randomSeed:{6}, lastResult:{7}", _0024Lt, _1._0024AFC(), _1?._0024XsC() ?? 0, num2, damage, _1.m_damage, m_compBasicCtx._0024HDC(), m_compBasicCtx._0024FDC());
		}
	}

	public override int _0024KYC(BattleActorChar _1)
	{
		if (!_0024fpA(_1))
		{
			return 10000;
		}
		return _0024pt;
	}

	public override int _0024lYC(BattleActorChar _1)
	{
		List<int> _2;
		return _0024LYC(_1, out _2);
	}

	public override int _0024LYC(BattleActorChar _1, out List<int> _1)
	{
		return _0024OYC(_1, null, null, _1: true, out _1);
	}

	public override int _0024mYC(BattleActorChar _1, ActorSkillBase _1, BattleGrid _1, BattleGrid _1, out List<int> _1)
	{
		return _0024uOA(_1, _1, null, _1: true, _1, _1, out _1);
	}

	public override int _0024MYC()
	{
		return _0024ET + 1;
	}

	public override List<LingMaiDamageRateInfo> _0024nYC()
	{
		return _0024Rt;
	}

	public override List<int> _0024NYC()
	{
		if (_0024Mt != null)
		{
			return _0024Mt;
		}
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public int _0024oYC(BattleActorChar _1, ActorSkillBase _1, DamageInfo _1, bool _1)
	{
		List<int> _2;
		return _0024OYC(_1, _1, _1, _1, out _2);
	}

	public int _0024OYC(BattleActorChar _1, ActorSkillBase _1, DamageInfo _1, bool _1, out List<int> _1)
	{
		return _0024uOA(_1, _1, _1, _1, null, null, out _1);
	}

	private int _0024uOA(BattleActorChar _1, ActorSkillBase _1, DamageInfo _1, bool _1, BattleGrid _1, BattleGrid _1, out List<int> _1)
	{
		_1 = new List<int>();
		if (!_0024fpA(_1))
		{
			return 10000;
		}
		List<SixXuanXuTalismanRateInfo> list = new List<SixXuanXuTalismanRateInfo>();
		int num = _0024KYC(_1);
		int result = _0024UOA(_1, _1, _1, _1, num, list, _1, _1);
		foreach (SixXuanXuTalismanRateInfo item in list)
		{
			_0024ypA(_1, item.m_talismanId);
		}
		_0024xpA(_1, _1);
		return result;
	}

	private int _0024UOA(BattleActorChar _1, ActorSkillBase _1, DamageInfo _1, bool _1, int _1, List<SixXuanXuTalismanRateInfo> _1 = null, BattleGrid _1 = null, BattleGrid _1 = null)
	{
		return _0024PpA(_1, _1, _1, _1, _0024Pt, _1, _1: false, _1, _1, _1, _1: true);
	}

	private void _0024vOA()
	{
		if (_0024Lt <= 0)
		{
			DebugUtility._0024Qdb("SixXuanXu LingMai target sign init fail, invalid entryId:{0}", _0024Lt);
			return;
		}
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(_0024Lt);
		if (configDataSixXuanXuEntryInfo == null)
		{
			DebugUtility._0024Qdb("SixXuanXu LingMai target sign init fail, entry config not found, entryId:{0}", _0024Lt);
			return;
		}
		_0024Ot = configDataSixXuanXuEntryInfo.ActorSign;
		_0024Nt = configDataSixXuanXuEntryInfo.BaseAddDamageRate;
		_0024ot = _0024Ot != ActorSign.ActorSign_Unknow && _0024Ot != ActorSign.ActorSign_None;
		DebugUtility._0024qdb("SixXuanXu LingMai target sign init, entryId:{0}, targetSign:{1}, enable:{2}, baseAddDamageRate:{3}, randomSeed:{4}, lastResult:{5}", _0024Lt, _0024Ot, _0024ot, _0024Nt, m_compBasicCtx._0024HDC(), m_compBasicCtx._0024FDC());
	}

	private void _0024VOA()
	{
		if (_0024mt <= 0)
		{
			DebugUtility._0024Qdb("SixXuanXu mutation init fail, invalid levelId:{0}", _0024mt);
			return;
		}
		ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(_0024mt);
		if (configDataSixXuanXuLevelInfo == null)
		{
			DebugUtility._0024Qdb("SixXuanXu mutation init fail, level config not found, levelId:{0}", _0024mt);
		}
		else if (configDataSixXuanXuLevelInfo.MutationId > 0)
		{
			_0024nt = ConfigDataLoader.Instance.GetConfigDataSixXuanXuMutationInfo(configDataSixXuanXuLevelInfo.MutationId);
			if (_0024nt == null)
			{
				DebugUtility._0024Qdb("SixXuanXu mutation init fail, mutation config not found, levelId:{0}, mutationId:{1}", _0024mt, configDataSixXuanXuLevelInfo.MutationId);
				return;
			}
			DebugUtility._0024qdb("SixXuanXu mutation init, levelId:{0}, mutationId:{1}, attackAssistId:{2}, defendAssistId:{3}, battleEffectCount:{4}", _0024mt, _0024nt.ID, _0024nt.AttackBatteAssistId, _0024nt.DefendBatteAssistId, (_0024nt.BattleEffectIdList != null) ? _0024nt.BattleEffectIdList.Count : 0);
		}
	}

	private void _0024wOA(int _1)
	{
		_0024vPA(_1);
		_0024yOA();
		if (_0024ot)
		{
			_0024IpA(_1);
			DebugUtility._0024qdb("SixXuanXu LingMai reset on battle turn start, entryId:{0}, turn:{1}, rate:{2}, randomSeed:{3}, lastResult:{4}", _0024Lt, _1, _0024pt, m_compBasicCtx._0024HDC(), m_compBasicCtx._0024FDC());
		}
	}

	private void _0024WOA(BattleActorChar _1)
	{
		if (!_0024ot || _1 == null || _1._0024gFC() != BattleTeamType.TeamA)
		{
			return;
		}
		BattleActorChar battleActorChar = _0024ZOA(_1);
		if (!_0024zOA(_1, battleActorChar))
		{
			BattleTeamBase battleTeamBase = _1._0024GFC();
			if (!_0024Qt)
			{
				_0024xOA(_1);
			}
			_0024YOA(_1);
			_0024DpA(battleActorChar);
			_0024St = false;
			if (battleTeamBase != null && battleTeamBase._0024lHA())
			{
				DebugUtility._0024qdb("SixXuanXu LingMai batch wait force action, entryId:{0}, actorId:{1}, rate:{2}, randomSeed:{3}, lastResult:{4}", _0024Lt, _1._0024AFC(), _0024pt, m_compBasicCtx._0024HDC(), m_compBasicCtx._0024FDC());
			}
			else
			{
				_0024epA();
				_0024XOA(_1);
			}
		}
	}

	private void _0024xOA(BattleActorChar _1)
	{
		ActorSign actorSign = _0024FpA(_1);
		_0024Qt = true;
		_0024qt = actorSign == _0024Ot;
		DebugUtility._0024qdb("SixXuanXu LingMai batch start, entryId:{0}, actorId:{1}, actorSign:{2}, targetSign:{3}, isTarget:{4}, rate:{5}, increaseCount:{6}, randomSeed:{7}, lastResult:{8}", _0024Lt, _1._0024AFC(), actorSign, _0024Ot, _0024qt, _0024pt, _0024Pt, m_compBasicCtx._0024HDC(), m_compBasicCtx._0024FDC());
	}

	private void _0024XOA(BattleActorChar _1)
	{
		int num = _0024pt;
		int num2 = _0024EpA(_1);
		bool flag = false;
		if (_0024qt)
		{
			if (!_0024oPA(_1))
			{
				_0024Pt++;
				_0024pt = 10000 + _0024Pt * _0024GpA(_1);
				flag = true;
			}
		}
		else
		{
			_0024pt = 10000;
			_0024Pt = 0;
			_0024ppA();
		}
		_0024FPA(_1, _0024qt & flag);
		_0024JpA(_1, _0024qt, flag, _0024Pt, num2);
		if (flag)
		{
			_0024wPA(_1);
		}
		_0024jpA();
		DebugUtility._0024qdb("SixXuanXu LingMai batch end, entryId:{0}, actorId:{1}, isTarget:{2}, oldRate:{3}, newRate:{4}, increaseCount:{5}, randomSeed:{6}, lastResult:{7}", _0024Lt, _1?._0024AFC() ?? 0, _0024qt, num, _0024pt, _0024Pt, m_compBasicCtx._0024HDC(), m_compBasicCtx._0024FDC());
		_0024Qt = false;
		_0024qt = false;
		_0024IT.Clear();
	}

	private void _0024yOA()
	{
		_0024pt = 10000;
		_0024Pt = 0;
		_0024Qt = false;
		_0024qt = false;
		_0024Rt.Clear();
		_0024st = null;
		_0024St = false;
		_0024gPA();
	}

	private void _0024YOA(BattleActorChar _1)
	{
		if (!_0024St)
		{
			int num = 10000;
			int num2 = 10000;
			if (_0024fpA(_1))
			{
				num = _0024KYC(_1);
				num2 = _0024UOA(_1, null, null, _1: true, num);
			}
			_0024cpA(_1, num, num2, _1: false);
			_0024XPA(_1, num2);
		}
	}

	private static bool _0024zOA(BattleActorChar _1, BattleActorChar _1)
	{
		if (_1 == null || _1 == null || _1 == _1)
		{
			return false;
		}
		if (_1._0024aI() == null && _1._0024aI() == null)
		{
			return false;
		}
		return _0024bpA(_1, _1);
	}

	private BattleActorChar _0024ZOA(BattleActorChar _1)
	{
		BattleActorChar battleActorChar = _0024apA(_1);
		if (battleActorChar != null)
		{
			return battleActorChar;
		}
		BattleActorChar battleActorChar2 = _0024nzC() as BattleActorChar;
		if (_0024bpA(_1, battleActorChar2))
		{
			return battleActorChar2;
		}
		return _1;
	}

	private BattleActorChar _0024apA(BattleActorChar _1)
	{
		if (_1 == null)
		{
			return null;
		}
		BattleActorChar battleActorChar = _0024nzC() as BattleActorChar;
		if (_0024ApA(battleActorChar) && _0024bpA(_1, battleActorChar))
		{
			return battleActorChar;
		}
		if (_0024ApA(_1))
		{
			return _1;
		}
		for (BattleActorChar battleActorChar2 = _1._0024aI(); battleActorChar2 != null; battleActorChar2 = battleActorChar2._0024aI())
		{
			if (_0024ApA(battleActorChar2))
			{
				return battleActorChar2;
			}
		}
		foreach (BattleActorChar item in m_compActorContainer._0024qUC())
		{
			if (_0024ApA(item) && _0024bpA(_1, item))
			{
				return item;
			}
		}
		return null;
	}

	private static bool _0024ApA(BattleActorChar _1)
	{
		if (_1 != null && !_1._0024MFC() && !_1._0024ojC())
		{
			return !_1._0024di();
		}
		return false;
	}

	private static bool _0024bpA(BattleActorChar _1, BattleActorChar _1)
	{
		if (_1 == null || _1 == null)
		{
			return false;
		}
		return _0024BpA(_1) == _0024BpA(_1);
	}

	private static BattleActorChar _0024BpA(BattleActorChar _1)
	{
		BattleActorChar battleActorChar = _1;
		for (BattleActorChar battleActorChar2 = battleActorChar?._0024aI(); battleActorChar2 != null; battleActorChar2 = battleActorChar._0024aI())
		{
			battleActorChar = battleActorChar2;
		}
		return battleActorChar;
	}

	private void _0024cpA(BattleActorChar _1, int _1, int _1, bool _1)
	{
		if (_1 != null)
		{
			bool flag = _0024St;
			_0024St |= _1;
			BattleActorChar battleActorChar = _0024CpA(_1);
			if (_0024st == null)
			{
				_0024st = new LingMaiDamageRateInfo(battleActorChar._0024MIC(), _1, _1);
				_0024Rt.Add(_0024st);
			}
			else if (!flag || _1 > _0024st.m_finalRate)
			{
				_0024st.m_baseRate = _1;
				_0024st.m_finalRate = _1;
			}
		}
	}

	private BattleActorChar _0024CpA(BattleActorChar _1)
	{
		BattleActorChar battleActorChar = _1.Master ?? _1;
		BattleActorChar battleActorChar2 = _0024dpA(battleActorChar);
		if (battleActorChar2 != null)
		{
			return battleActorChar2;
		}
		return _0024ZOA(battleActorChar);
	}

	private static BattleActorChar _0024dpA(BattleActorChar _1)
	{
		BattleActorChar result = null;
		for (BattleActorChar battleActorChar = _1?._0024aI(); battleActorChar != null; battleActorChar = battleActorChar._0024aI())
		{
			if (battleActorChar._0024di())
			{
				result = battleActorChar;
			}
		}
		return result;
	}

	private void _0024DpA(BattleActorChar _1)
	{
		if (_0024st != null && _1 != null)
		{
			BattleActorChar battleActorChar = _1.Master ?? _1;
			battleActorChar = _0024ZOA(battleActorChar);
			_0024st.m_charId = battleActorChar._0024MIC();
		}
	}

	private void _0024epA()
	{
		_0024st = null;
		_0024St = false;
	}

	private int _0024EpA(BattleActorChar _1)
	{
		if (_1 == null || !_0024qt)
		{
			return 0;
		}
		int num = _0024KYC(_1);
		return _0024PpA(_1, null, null, num, _0024Pt, true, true) - num;
	}

	private bool _0024fpA(BattleActorChar _1)
	{
		if (_1 == null || _1._0024gFC() != BattleTeamType.TeamA)
		{
			return false;
		}
		return _0024pYC(_1);
	}

	public override bool _0024pYC(BattleActorChar _1)
	{
		if (_1 != null)
		{
			return _0024FpA(_1) == _0024Ot;
		}
		return false;
	}

	private ActorSign _0024FpA(BattleActorChar _1)
	{
		if (_1 == null)
		{
			return ActorSign.ActorSign_None;
		}
		if (_1.Master != null)
		{
			return _1.Master._0024cFC();
		}
		return _1._0024cFC();
	}

	private int _0024gpA(BattleActorChar _1, List<SixXuanXuTalismanRateInfo> _1 = null)
	{
		if (_1 == null)
		{
			return 0;
		}
		int num = 0;
		foreach (ActorBufLingMaiGuanZhu item in _1._0024sgC<ActorBufLingMaiGuanZhu>(BufFuncType.BufFuncType_LingMaiGuanZhu))
		{
			if (item != null && item._0024zkC())
			{
				int num2 = item._0024AP();
				num += num2;
				int num3 = _0024wpA(item);
				_0024rpA(_1, num3, num2);
			}
		}
		return num;
	}

	private int _0024GpA(BattleActorChar _1)
	{
		return _0024Nt + _0024opA(_1);
	}

	private void _0024PYC(BattleEvent _1)
	{
		BattleEventOnActorOnHit battleEventOnActorOnHit = _1 as BattleEventOnActorOnHit;
		if (m_compEventPipe != null && battleEventOnActorOnHit != null)
		{
			DamageInfo damageInfo = battleEventOnActorOnHit.DamageInfo;
			if (damageInfo != null && damageInfo.m_sourceInfo != null && damageInfo.m_sourceInfo.m_srcType == DamageSourceType.Skill)
			{
				BattleActorBase battleActorBase = damageInfo.m_directSrcActor ?? damageInfo.m_srcActor;
				if (battleActorBase != null)
				{
					foreach (ContextState item in battleActorBase._0024kgC().ContextStateStack)
					{
						ActorSkillBase triggeredSkill = item.TriggeredSkill;
						if (triggeredSkill != null && triggeredSkill._0024ysC() == battleActorBase && triggeredSkill._0024XsC() == damageInfo.m_sourceInfo.m_srcParam1)
						{
							if (triggeredSkill._0024NCA())
							{
								_0024xt.set_Item(battleEventOnActorOnHit, item);
							}
							break;
						}
					}
				}
			}
		}
		_0024vZC(_1);
	}

	void IBattleCompFightBase._0024vZC(BattleEvent _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $PYC
		this._0024PYC(_1);
	}

	private void _0024hpA(BattleTeamPlayer _1)
	{
		if (_1 != null && _1._0024oHA() == ControllerId.ControllerId_AttackPlayer0)
		{
			_0024HpA();
		}
	}

	private void _0024HpA()
	{
		_0024SPA();
		_0024SpA();
		_0024YpA();
		_0024zpA();
		_0024BPA(TalismanTriggerTimeType.TalismanTriggerTimeType_FormationConfirm, null, null, null);
	}

	public static void _0024ipA(List<int> _1)
	{
	}

	private void _0024IpA(int _1)
	{
		_0024BT = _0024cT;
		_0024cT = 0;
		_0024CT = _0024dT;
		_0024dT = 0;
		_0024DT.Clear();
		_0024RpA(_0024DT, _0024eT);
		_0024eT.Clear();
		_0024OpA();
		_0024Ut.Clear();
		_0024jT.Clear();
		_0024iT.Clear();
		_0024ET = 0;
		_0024Zt = 0;
		_0024aT = false;
		_0024AT.Clear();
		_0024jpA();
		_0024gT = null;
		_0024GT = 0;
		_0024hT.Clear();
		_0024HT = false;
		_0024IT.Clear();
		_0024gPA();
	}

	private void _0024jpA()
	{
		_0024fT = 0;
		_0024FT = 0;
		_0024Vt.Clear();
		_0024wt.Clear();
		_0024Wt.Clear();
	}

	private void _0024JpA(BattleActorChar _1, bool _1, bool _1, int _1, int _1)
	{
		if (_1 == null || _1._0024gFC() != BattleTeamType.TeamA)
		{
			return;
		}
		if (_1.Master != null)
		{
			_0024gT = _1.Master._0024eFC();
		}
		else
		{
			_0024gT = _1._0024eFC();
		}
		_0024GT = 0;
		_0024hT.Clear();
		if (_1)
		{
			if (_1)
			{
				_0024BPA(TalismanTriggerTimeType.TalismanTriggerTimeType_AddDamageRate, _1, null, null);
				_0024cPA(_1, _1);
			}
			_0024BPA(TalismanTriggerTimeType.TalismanTriggerTimeType_BatchActionEnd, _1, null, null, 0, _1);
		}
		_0024DPA();
		_0024Zt = 0;
		_0024aT = false;
		_0024AT.Clear();
		_0024HT = false;
		_0024ET++;
	}

	private void _0024kpA(DamageInfo _1)
	{
		if (_1 != null)
		{
			_0024HT = true;
		}
	}

	private void _0024KpA(BattleActorChar _1, int _1)
	{
		if (_0024ot && _1 != null && _1._0024gFC() == BattleTeamType.TeamA && _1 > 0)
		{
			_0024IT.Add(_1);
			_0024lpA(_1, _1);
		}
	}

	private void _0024lpA(BattleActorChar _1, int _1)
	{
		for (int i = 0; i < _0024tt.Count; i++)
		{
			ConfigDataTalismanEffectInfo configDataTalismanEffectInfo = _0024tt.get_Item(i);
			foreach (TalismanTriggerTime item in configDataTalismanEffectInfo.TriggerTiming)
			{
				if (item.TriggerTime != TalismanTriggerTimeType.TalismanTriggerTimeType_CastSkillCount || item.P1 <= 0 || !_0024KPA(configDataTalismanEffectInfo, _1, _1, null))
				{
					continue;
				}
				int value = 0;
				_0024jT.TryGetValue(configDataTalismanEffectInfo.ID, out value);
				value++;
				if (value < item.P1)
				{
					_0024jT.set_Item(configDataTalismanEffectInfo.ID, value);
					continue;
				}
				int value2 = 0;
				_0024Ut.TryGetValue(configDataTalismanEffectInfo.ID, out value2);
				if (item.P2 > 0 && value2 >= item.P2)
				{
					_0024jT.set_Item(configDataTalismanEffectInfo.ID, value);
					continue;
				}
				int value3 = 0;
				_0024vt.TryGetValue(configDataTalismanEffectInfo.ID, out value3);
				if (item.P3 > 0 && value3 >= item.P3)
				{
					_0024jT.set_Item(configDataTalismanEffectInfo.ID, value);
					continue;
				}
				value -= item.P1;
				_0024jT.set_Item(configDataTalismanEffectInfo.ID, value);
				_0024CPA(configDataTalismanEffectInfo, _0024Tt.get_Item(i), _1, _1._0024thC(_1), null, 0, 0, item.P2, item.P3, true);
				_0024Ut.set_Item(configDataTalismanEffectInfo.ID, value2 + 1);
				_0024vt.set_Item(configDataTalismanEffectInfo.ID, value3 + 1);
			}
		}
	}

	private void _0024LpA(BattleActorChar _1, BattleActorChar _1)
	{
		_0024NpA(_1);
		if (_1 != null && _1 != null && _1._0024gFC() == BattleTeamType.TeamA && !BattleTeamTypeRelationship._0024hyA(_1, _1))
		{
			BattleActorChar battleActorChar = _1.Master ?? _1;
			int num = battleActorChar._0024AFC();
			if (_0024fT == num)
			{
				_0024FT++;
			}
			else
			{
				_0024fT = num;
				_0024FT = 1;
			}
			_0024BPA(TalismanTriggerTimeType.TalismanTriggerTimeType_EnemyDead, battleActorChar, null, null);
		}
	}

	private void _0024mpA(BattleActorChar _1, DamageInfo _1, ContextState _1)
	{
		if (_1 == null)
		{
			return;
		}
		bool flag = _0024MpA(_1);
		if (flag)
		{
			_0024npA(_1);
		}
		if (_1.m_srcActor is BattleActorChar battleActorChar && battleActorChar._0024gFC() == BattleTeamType.TeamA)
		{
			if (flag)
			{
				_0024kpA(_1);
			}
			_0024BPA(TalismanTriggerTimeType.TalismanTriggerTimeType_OnActorOnHit, battleActorChar, null, _1, 0, 0, _1);
		}
	}

	private static bool _0024MpA(DamageInfo _1)
	{
		if (_1 != null)
		{
			if (_1.m_damage <= 0)
			{
				return _1.m_shieldDamage > 0;
			}
			return true;
		}
		return false;
	}

	private void _0024npA(BattleActorChar _1)
	{
		if (_1 != null && _1._0024gFC() == BattleTeamType.TeamA)
		{
			int key = _1._0024AFC();
			int value = 0;
			_0024iT.TryGetValue(key, out value);
			_0024iT.set_Item(key, value + 1);
		}
	}

	private void _0024NpA(BattleActorChar _1)
	{
		if (_1 != null)
		{
			_0024iT.Remove(_1._0024AFC());
		}
	}

	private int _0024opA(BattleActorChar _1)
	{
		int num = _0024BT;
		foreach (ConfigDataTalismanEffectInfo item in _0024tt)
		{
			if (!_0024qPA(item))
			{
				num += _0024GPA(item, TalismanBattleEffectType.TalismanBattleEffectType_BaseAddDamageRate, _1, null, null, 0);
			}
		}
		return num;
	}

	private void _0024OpA()
	{
		for (int i = 0; i < _0024tt.Count; i++)
		{
			ConfigDataTalismanEffectInfo configDataTalismanEffectInfo = _0024tt.get_Item(i);
			if (!_0024qPA(configDataTalismanEffectInfo))
			{
				int num = _0024GPA(configDataTalismanEffectInfo, TalismanBattleEffectType.TalismanBattleEffectType_NextTurnInitAddDamageRate, null, null, null, 0);
				if (num != 0)
				{
					_0024CT += num;
					_0024rpA(_0024DT, _0024Tt.get_Item(i), num);
				}
			}
		}
	}

	private void _0024ppA()
	{
		_0024CT = 0;
		_0024DT.Clear();
	}

	private int _0024PpA(BattleActorChar _1, ActorSkillBase _1, DamageInfo _1, int _1, int _1, bool _1, bool _1 = false, List<SixXuanXuTalismanRateInfo> _1 = null, BattleGrid _1 = null, BattleGrid _1 = null, bool _1 = false)
	{
		if (_1 == null)
		{
			return _1;
		}
		if (_0024QpA(_1, _1, _1, _1, _1, _1, out var _2, out var _3))
		{
			_0024spA(_1, _3, _2 - _1);
			return _2;
		}
		int num = _1;
		int num2 = 0;
		num += _0024gpA(_1, _1);
		for (int i = 0; i < _0024tt.Count; i++)
		{
			ConfigDataTalismanEffectInfo configDataTalismanEffectInfo = _0024tt.get_Item(i);
			int num3 = _0024Tt.get_Item(i);
			if (_0024qPA(configDataTalismanEffectInfo) || !_0024kPA(configDataTalismanEffectInfo, _1, _1, _1))
			{
				continue;
			}
			foreach (BattleEffect battleEffect in configDataTalismanEffectInfo.BattleEffectList)
			{
				switch (battleEffect.EffectType)
				{
				case TalismanBattleEffectType.TalismanBattleEffectType_SingleAddDamageRate:
				{
					int num4 = _0024hPA(configDataTalismanEffectInfo, battleEffect, _1, _1, _1, _1, _1, _1);
					if (num4 != 0)
					{
						num += num4;
						_0024rpA(_1, num3, num4);
					}
					break;
				}
				case TalismanBattleEffectType.TalismanBattleEffectType_MaxDamageRate:
					if (battleEffect.P1 > 0 && (num2 <= 0 || battleEffect.P1 < num2))
					{
						num2 = battleEffect.P1;
					}
					break;
				}
			}
		}
		int num5 = _0024ePA(_1);
		if (num5 != 0)
		{
			num += num5;
			_0024RpA(_1, _0024zt);
			if (_1)
			{
				_0024RpA(_1, _0024AT, -1);
			}
		}
		if (_0024GT != 0)
		{
			num += _0024GT;
			_0024RpA(_1, _0024hT);
		}
		if (_1 && _0024CT != 0)
		{
			num += _0024CT;
			_0024RpA(_1, _0024DT);
		}
		if (num2 > 0 && num > num2)
		{
			num = num2;
		}
		if (num == _1)
		{
			_1?.Clear();
		}
		if (_1)
		{
			_0024RpA(_1, _0024Xt);
		}
		return num;
	}

	private int _0024qpA(List<SixXuanXuTalismanRateInfo> _1)
	{
		if (_1 == null || _0024Xt.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (SixXuanXuTalismanRateInfo item in _0024Xt)
		{
			foreach (SixXuanXuTalismanRateInfo item2 in _1)
			{
				if (item2.m_talismanId == item.m_talismanId)
				{
					num += item.m_modifyDamageRate;
					break;
				}
			}
		}
		return num;
	}

	private bool _0024QpA(BattleActorChar _1, ActorSkillBase _1, DamageInfo _1, int _1, BattleGrid _1, BattleGrid _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		for (int i = 0; i < _0024tt.Count; i++)
		{
			ConfigDataTalismanEffectInfo configDataTalismanEffectInfo = _0024tt.get_Item(i);
			if (_0024qPA(configDataTalismanEffectInfo) || !_0024kPA(configDataTalismanEffectInfo, _1, _1, _1))
			{
				continue;
			}
			foreach (BattleEffect battleEffect in configDataTalismanEffectInfo.BattleEffectList)
			{
				if (battleEffect.EffectType == TalismanBattleEffectType.TalismanBattleEffectType_SetDamageRate)
				{
					_1 = _0024hPA(configDataTalismanEffectInfo, battleEffect, _1, _1, _1, _1, _1, _1);
					_1 = _0024Tt.get_Item(i);
					return true;
				}
			}
		}
		return false;
	}

	private static void _0024rpA(List<SixXuanXuTalismanRateInfo> _1, int _1, int _1)
	{
		if (_1 == null || _1 <= 0 || _1 == 0)
		{
			return;
		}
		for (int i = 0; i < _1.Count; i++)
		{
			SixXuanXuTalismanRateInfo sixXuanXuTalismanRateInfo = _1.get_Item(i);
			if (sixXuanXuTalismanRateInfo.m_talismanId == _1)
			{
				sixXuanXuTalismanRateInfo.m_modifyDamageRate += _1;
				if (sixXuanXuTalismanRateInfo.m_modifyDamageRate == 0)
				{
					_1.RemoveAt(i);
				}
				return;
			}
		}
		_1.Add(new SixXuanXuTalismanRateInfo(_1, _1));
	}

	private static void _0024RpA(List<SixXuanXuTalismanRateInfo> _1, List<SixXuanXuTalismanRateInfo> _1, int _1 = 1)
	{
		if (_1 == null || _1 == null)
		{
			return;
		}
		foreach (SixXuanXuTalismanRateInfo item in _1)
		{
			_0024rpA(_1, item.m_talismanId, item.m_modifyDamageRate * _1);
		}
	}

	private static void _0024spA(List<SixXuanXuTalismanRateInfo> _1, int _1, int _1)
	{
		if (_1 != null)
		{
			_1.Clear();
			_0024rpA(_1, _1, _1);
		}
	}

	private void _0024SpA()
	{
		_0024vt.Clear();
		_0024tpA();
	}

	private void _0024tpA()
	{
		_0024tt.Clear();
		_0024Tt.Clear();
		_0024ut.Clear();
		_0024TpA();
		if (_0024Mt == null)
		{
			return;
		}
		foreach (int item in _0024Mt)
		{
			ConfigDataSixXuanXuTalismanInfo configDataSixXuanXuTalismanInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(item);
			if (configDataSixXuanXuTalismanInfo == null)
			{
				DebugUtility._0024Qdb("SixXuanXu talisman config not found, talismanId:{0}", item);
			}
			else
			{
				if (configDataSixXuanXuTalismanInfo.BattleEffectIdList == null)
				{
					continue;
				}
				foreach (int battleEffectId in configDataSixXuanXuTalismanInfo.BattleEffectIdList)
				{
					_0024upA(item, battleEffectId);
				}
			}
		}
	}

	private void _0024TpA()
	{
		if (_0024nt == null || _0024nt.BattleEffectIdList == null)
		{
			return;
		}
		foreach (int battleEffectId in _0024nt.BattleEffectIdList)
		{
			_0024upA(0, battleEffectId);
		}
	}

	private void _0024upA(int _1, int _1)
	{
		ConfigDataTalismanEffectInfo configDataTalismanEffectInfo = ConfigDataLoader.Instance.GetConfigDataTalismanEffectInfo(_1);
		if (configDataTalismanEffectInfo == null)
		{
			DebugUtility._0024Qdb("SixXuanXu talisman effect config not found, talismanId:{0}, effectId:{1}", _1, _1);
		}
		else if (_0024ZpA(configDataTalismanEffectInfo))
		{
			_0024tt.Add(configDataTalismanEffectInfo);
			_0024Tt.Add(_1);
			_0024UpA(_1, configDataTalismanEffectInfo);
		}
	}

	private void _0024UpA(int _1, ConfigDataTalismanEffectInfo _1)
	{
		if (_1 <= 0 || _1 == null || _1.BattleAssistId <= 0)
		{
			return;
		}
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(_1.BattleAssistId);
		if (configDataBattleAssistInfo == null)
		{
			return;
		}
		foreach (BattleAssistEffectInfo item in configDataBattleAssistInfo.AssistEffect)
		{
			_0024vpA(_1, item.BuffId);
		}
	}

	private void _0024vpA(int _1, int _1)
	{
		_0024VpA(_1, _1, new HashSet<int>());
	}

	private void _0024VpA(int _1, int _1, HashSet<int> _1)
	{
		if (_1 <= 0 || _1 <= 0 || _1 == null || !_1.Add(_1))
		{
			return;
		}
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(_1);
		if (configDataActorBufInfo == null)
		{
			return;
		}
		if (configDataActorBufInfo.FuncType == BufFuncType.BufFuncType_Batch)
		{
			foreach (int funcParam in configDataActorBufInfo.FuncParams)
			{
				_0024VpA(_1, funcParam, _1);
			}
			return;
		}
		if (!_0024ut.ContainsKey(_1))
		{
			_0024ut.Add(_1, _1);
		}
		if ((configDataActorBufInfo.FuncType == BufFuncType.BufFuncType_AttachBufImm || configDataActorBufInfo.FuncType == BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkill || configDataActorBufInfo.FuncType == BufFuncType.BufFuncType_AttachBufAfterCastSkill || configDataActorBufInfo.FuncType == BufFuncType.BufFuncType_AttachBufBeforeCastSkill) && configDataActorBufInfo.FuncParams.Count > 3)
		{
			_0024VpA(_1, configDataActorBufInfo.FuncParams.get_Item(3), _1);
		}
	}

	private int _0024wpA(ActorBufBase _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		ActorBufBase actorBufBase = _0024WpA(_1);
		if (!_0024ut.TryGetValue(actorBufBase._0024wK(), out var value))
		{
			return 0;
		}
		HashSet<ActorBufBase> hashSet = new HashSet<ActorBufBase>();
		ActorBufBase actorBufBase2 = actorBufBase;
		while (actorBufBase2 != null && hashSet.Add(actorBufBase2))
		{
			ActorBufBase actorBufBase3 = _0024WpA(actorBufBase2);
			if (actorBufBase3.SrcType == BufSrcType.BattleAssist)
			{
				if (_0024ut.TryGetValue(actorBufBase3._0024wK(), out var value2) && value2 == value)
				{
					return value;
				}
				return 0;
			}
			actorBufBase2 = actorBufBase3._0024Cl();
		}
		return 0;
	}

	private static ActorBufBase _0024WpA(ActorBufBase _1)
	{
		ActorBufBase actorBufBase = _1;
		while (actorBufBase._0024zK() != null)
		{
			actorBufBase = actorBufBase._0024zK();
		}
		return actorBufBase;
	}

	private void _0024xpA(BattleActorChar _1, List<int> _1)
	{
		if (_1 == null || _1 == null)
		{
			return;
		}
		foreach (ActorBufBase item in _1._0024PgC())
		{
			int num = _0024wpA(item);
			if (num > 0 && item._0024zkC())
			{
				_0024ypA(_1, num);
			}
		}
	}

	private void _0024XpA(BattleActorChar _1, List<SixXuanXuTalismanRateInfo> _1)
	{
		if (_1 == null || _1 == null)
		{
			return;
		}
		foreach (ActorBufBase item in _1._0024PgC())
		{
			int num = _0024wpA(item);
			if (num <= 0 || !item._0024zkC())
			{
				continue;
			}
			bool flag = false;
			foreach (SixXuanXuTalismanRateInfo item2 in _1)
			{
				if (item2 != null && item2.m_talismanId == num)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				_1.Add(new SixXuanXuTalismanRateInfo(num, 0));
			}
		}
	}

	private static void _0024ypA(List<int> _1, int _1)
	{
		if (_1 != null && _1 > 0 && !_1.Contains(_1))
		{
			_1.Add(_1);
		}
	}

	private void _0024YpA()
	{
		if (_0024nt == null)
		{
			return;
		}
		IBattleCompAssist battleCompAssist = m_owner._0024add();
		if (battleCompAssist != null)
		{
			if (_0024nt.AttackBatteAssistId > 0)
			{
				battleCompAssist._0024ucd(BattleCamp.Attack, new List<int> { _0024nt.AttackBatteAssistId }, _1: false);
			}
			if (_0024nt.DefendBatteAssistId > 0)
			{
				battleCompAssist._0024ucd(BattleCamp.Defend, new List<int> { _0024nt.DefendBatteAssistId }, _1: false);
			}
		}
	}

	private void _0024zpA()
	{
		List<int> list = new List<int>();
		foreach (ConfigDataTalismanEffectInfo item in _0024tt)
		{
			if (item.BattleAssistId > 0 && !list.Contains(item.BattleAssistId))
			{
				list.Add(item.BattleAssistId);
			}
		}
		if (list.Count != 0)
		{
			m_owner._0024add()?._0024ucd(BattleCamp.Attack, list, _1: false);
		}
	}

	private bool _0024ZpA(ConfigDataTalismanEffectInfo _1)
	{
		foreach (TalismanEffectCond talismanEffectCondition in _1.TalismanEffectConditionList)
		{
			switch (talismanEffectCondition.CondType)
			{
			case TalismanEffectConditionType.TalismanEffectConditionType_FormationSameSign:
				if (!_0024aPA(talismanEffectCondition))
				{
					return false;
				}
				break;
			case TalismanEffectConditionType.TalismanEffectConditionType_FormationCareerCount:
				if (!_0024APA(talismanEffectCondition))
				{
					return false;
				}
				break;
			case TalismanEffectConditionType.TalismanEffectConditionType_FormationCareerTypeCompare:
				if (!_0024bPA(talismanEffectCondition))
				{
					return false;
				}
				break;
			}
		}
		return true;
	}

	private bool _0024aPA(TalismanEffectCond _1)
	{
		List<ConfigDataCharacterInfo> list = _0024RPA();
		if (list == null || list.Count == 0)
		{
			return false;
		}
		ActorSign actorSign = (ActorSign)_1.P1;
		if (actorSign == ActorSign.ActorSign_Any)
		{
			actorSign = list.get_Item(0).ActorSign;
		}
		foreach (ConfigDataCharacterInfo item in list)
		{
			if (item.ActorSign != actorSign)
			{
				return false;
			}
		}
		return true;
	}

	private bool _0024APA(TalismanEffectCond _1)
	{
		List<ConfigDataCharacterInfo> list = _0024RPA();
		if (list == null)
		{
			return false;
		}
		int num = 0;
		CareerType p = (CareerType)_1.P1;
		foreach (ConfigDataCharacterInfo item in list)
		{
			if (p == CareerType.CareerType_All || item.Career == p)
			{
				num++;
			}
		}
		return num >= _1.P2;
	}

	private bool _0024bPA(TalismanEffectCond _1)
	{
		List<ConfigDataCharacterInfo> list = _0024RPA();
		if (list == null || list.Count == 0)
		{
			return false;
		}
		HashSet<CareerType> hashSet = new HashSet<CareerType>();
		foreach (ConfigDataCharacterInfo item in list)
		{
			hashSet.Add(item.Career);
		}
		return PropertyCompare._0024mf(_1.P1, hashSet.Count, _1.P2);
	}

	private void _0024BPA(TalismanTriggerTimeType _1, BattleActorChar _1, ActorSkillBase _1, DamageInfo _1, int _1 = 0, int _1 = 0, ContextState _1 = null)
	{
		for (int i = 0; i < _0024tt.Count; i++)
		{
			ConfigDataTalismanEffectInfo configDataTalismanEffectInfo = _0024tt.get_Item(i);
			if (_0024QPA(configDataTalismanEffectInfo, _1) && _0024kPA(configDataTalismanEffectInfo, _1, _1, _1))
			{
				_0024CPA(configDataTalismanEffectInfo, _0024Tt.get_Item(i), _1, _1, _1, _1, _1, -1, 0, _1: false, _1);
			}
		}
	}

	private void _0024cPA(BattleActorChar _1, int _1)
	{
		for (int i = 0; i < _0024tt.Count; i++)
		{
			ConfigDataTalismanEffectInfo configDataTalismanEffectInfo = _0024tt.get_Item(i);
			foreach (TalismanTriggerTime item in configDataTalismanEffectInfo.TriggerTiming)
			{
				if (item.TriggerTime != TalismanTriggerTimeType.TalismanTriggerTimeType_AddDamageRateCount || _1 < item.P1)
				{
					continue;
				}
				int p = item.P2;
				int value = 0;
				_0024Ut.TryGetValue(configDataTalismanEffectInfo.ID, out value);
				if (p <= 0 || value < p)
				{
					int p2 = item.P3;
					int value2 = 0;
					_0024vt.TryGetValue(configDataTalismanEffectInfo.ID, out value2);
					if ((p2 <= 0 || value2 < p2) && _0024kPA(configDataTalismanEffectInfo, _1, null, null))
					{
						_0024CPA(configDataTalismanEffectInfo, _0024Tt.get_Item(i), _1, null, null, _1);
						_0024Ut.set_Item(configDataTalismanEffectInfo.ID, value + 1);
						_0024vt.set_Item(configDataTalismanEffectInfo.ID, value2 + 1);
					}
				}
			}
		}
	}

	private void _0024CPA(ConfigDataTalismanEffectInfo _1, int _1, BattleActorChar _1, ActorSkillBase _1, DamageInfo _1, int _1, int _1 = 0, int _1 = -1, int _1 = 0, bool _1 = false, ContextState _1 = null)
	{
		for (int i = 0; i < _1.BattleEffectList.Count; i++)
		{
			BattleEffect battleEffect = _1.BattleEffectList.get_Item(i);
			switch (battleEffect.EffectType)
			{
			case TalismanBattleEffectType.TalismanBattleEffectType_NextAddDamageRate:
			{
				KeyValuePair<int, int> key = new KeyValuePair<int, int>(_1.ID, i);
				int value2 = 0;
				if (battleEffect.P2 > 0)
				{
					_0024wt.TryGetValue(key, out value2);
					if (value2 >= battleEffect.P2)
					{
						break;
					}
					if (_1 != null && _1.TriggeredSkill != null && _1.TriggeredSkill._0024NCA())
					{
						KeyValuePair<KeyValuePair<int, int>, ContextState> item = new KeyValuePair<KeyValuePair<int, int>, ContextState>(key, _1);
						if (!_0024Wt.Add(item))
						{
							break;
						}
					}
				}
				int num2 = _0024hPA(_1, battleEffect, _1, _1, _1, _1);
				if (battleEffect.P2 > 0)
				{
					_0024wt.set_Item(key, value2 + 1);
				}
				_0024Yt += num2;
				_0024Zt += num2;
				if (num2 != 0)
				{
					_0024aT = true;
					_0024rpA(_0024zt, _1, num2);
					_0024rpA(_0024AT, _1, num2);
				}
				_0024bT = true;
				break;
			}
			case TalismanBattleEffectType.TalismanBattleEffectType_NextTurnBaseAddDamageRate:
				_0024cT += _0024hPA(_1, battleEffect, _1, _1, _1, _1);
				break;
			case TalismanBattleEffectType.TalismanBattleEffectType_NextTurnInitAddDamageRate:
			{
				int num = _0024hPA(_1, battleEffect, _1, _1, _1, _1);
				_0024dT += num;
				_0024rpA(_0024eT, _1, num);
				break;
			}
			case TalismanBattleEffectType.TalismanBattleEffectType_BaseAddDamageRate:
				_0024BT += _0024hPA(_1, battleEffect, _1, _1, _1, _1);
				break;
			case TalismanBattleEffectType.TalismanBattleEffectType_AttachBuf:
				_0024PPA(_1, battleEffect);
				break;
			case TalismanBattleEffectType.TalismanBattleEffectType_AddDamageCount:
				if ((_1 < 0) ? _0024EPA(_1, battleEffect) : _0024fPA(_1, _1, _1, _1))
				{
					_0024Pt++;
					int value = 0;
					_0024yt.TryGetValue(_1, out value);
					_0024yt.set_Item(_1, value + 1);
				}
				break;
			case TalismanBattleEffectType.TalismanBattleEffectType_InheritModifyDamageRate:
				_0024dPA(_1, _1);
				break;
			}
		}
	}

	private void _0024dPA(int _1, int _1)
	{
		_0024GT = _1;
		_0024hT.Clear();
		_0024rpA(_0024hT, _1, _1);
	}

	private void _0024DPA()
	{
		if (_0024aT)
		{
			_0024Yt = _0024Zt;
			_0024zt.Clear();
			_0024RpA(_0024zt, _0024AT);
			_0024bT = false;
		}
		else if (_0024Yt == 0)
		{
			_0024zt.Clear();
			_0024bT = false;
		}
		else if (_0024bT)
		{
			_0024bT = false;
		}
		else
		{
			_0024Yt = 0;
			_0024zt.Clear();
		}
	}

	private int _0024ePA(bool _1)
	{
		if (!_1)
		{
			return _0024Yt;
		}
		return _0024Yt - _0024Zt;
	}

	private bool _0024EPA(ConfigDataTalismanEffectInfo _1, BattleEffect _1)
	{
		int p = _1.P1;
		if (p <= 0)
		{
			return false;
		}
		return _0024fPA(_1, p, 0, _1: false);
	}

	private bool _0024fPA(ConfigDataTalismanEffectInfo _1, int _1, int _1, bool _1)
	{
		if (!_1 && _0024Vt.Contains(_1.ID))
		{
			return false;
		}
		int value = 0;
		_0024Ut.TryGetValue(_1.ID, out value);
		if (_1 > 0 && value >= _1)
		{
			return false;
		}
		int value2 = 0;
		_0024vt.TryGetValue(_1.ID, out value2);
		if (_1 > 0 && value2 >= _1)
		{
			return false;
		}
		if (!_1)
		{
			_0024Vt.Add(_1.ID);
		}
		_0024Ut.set_Item(_1.ID, value + 1);
		return true;
	}

	private void _0024FPA(BattleActorChar _1, bool _1)
	{
		_0024Xt.Clear();
		if (((_1 != null) & _1) && _0024yt.Count > 0)
		{
			int num = _0024GpA(_1);
			foreach (KeyValuePair<int, int> item in _0024yt)
			{
				_0024rpA(_0024Xt, item.Key, item.Value * num);
			}
		}
		_0024yt.Clear();
	}

	private void _0024gPA()
	{
		_0024Xt.Clear();
		_0024yt.Clear();
	}

	private int _0024GPA(ConfigDataTalismanEffectInfo _1, TalismanBattleEffectType _1, BattleActorChar _1, ActorSkillBase _1, DamageInfo _1, int _1)
	{
		int num = 0;
		if (!_0024kPA(_1, _1, _1, _1))
		{
			return num;
		}
		foreach (BattleEffect battleEffect in _1.BattleEffectList)
		{
			if (battleEffect.EffectType == _1)
			{
				num += _0024hPA(_1, battleEffect, _1, _1, _1, _1);
			}
		}
		return num;
	}

	private int _0024hPA(ConfigDataTalismanEffectInfo _1, BattleEffect _1, BattleActorChar _1, ActorSkillBase _1, DamageInfo _1, int _1, BattleGrid _1 = null, BattleGrid _1 = null)
	{
		int num = _0024HPA(_1, _1, _1, _1, _1);
		return _1.P1 * num;
	}

	private int _0024HPA(ConfigDataTalismanEffectInfo _1, BattleActorChar _1, DamageInfo _1, BattleGrid _1, BattleGrid _1)
	{
		int num = 1;
		foreach (BattleEffectCoef item in _1.BattleEffectCoef)
		{
			switch (item.EffectType)
			{
			case TalismanBattleEffectCoefType.TalismanBattleEffectCoefType_FormationCareer:
				num *= _0024jPA(item);
				break;
			case TalismanBattleEffectCoefType.TalismanBattleEffectCoefType_TargetDistance:
				num *= _0024JPA(item, _1, _1, _1, _1);
				break;
			case TalismanBattleEffectCoefType.TalismanBattleEffectCoefType_ActorTakeDamageCount:
				num *= _0024iPA(item, _1);
				break;
			case TalismanBattleEffectCoefType.TalismanBattleEffectCoefType_NearbyActorCount:
				num *= _0024IPA(item, _1);
				break;
			}
		}
		return num;
	}

	private int _0024iPA(BattleEffectCoef _1, BattleActorChar _1)
	{
		if (_1 == null || _1.P1 <= 0)
		{
			return 0;
		}
		int value = 0;
		_0024iT.TryGetValue(_1._0024AFC(), out value);
		if (value <= _1.P1)
		{
			return value;
		}
		return _1.P1;
	}

	private int _0024IPA(BattleEffectCoef _1, BattleActorChar _1)
	{
		if (_1 == null || _1.P2 <= 0)
		{
			return 0;
		}
		int num;
		switch (_1.P1)
		{
		case 1:
			num = _1._0024xFC(_1.P2);
			break;
		case 2:
			num = _1._0024XFC(_1.P2);
			break;
		case 3:
			num = _1._0024xFC(_1.P2) + _1._0024XFC(_1.P2);
			break;
		default:
			return 0;
		}
		if (_1.P3 > 0 && num > _1.P3)
		{
			num = _1.P3;
		}
		return num;
	}

	private int _0024jPA(BattleEffectCoef _1)
	{
		List<ConfigDataCharacterInfo> list = _0024RPA();
		if (list == null)
		{
			return 0;
		}
		int num = 0;
		CareerType p = (CareerType)_1.P1;
		foreach (ConfigDataCharacterInfo item in list)
		{
			if (p == CareerType.CareerType_All || item.Career == p)
			{
				num++;
			}
		}
		return num;
	}

	private int _0024JPA(BattleEffectCoef _1, BattleActorChar _1, DamageInfo _1, BattleGrid _1, BattleGrid _1)
	{
		if (_1 == null || _1.P1 <= 0)
		{
			return 0;
		}
		Grid2D grid2D = _1._0024lFC();
		BattleActorChar battleActorChar = ((_1 != null) ? (_1.m_destActor as BattleActorChar) : null);
		int num;
		if (battleActorChar != null)
		{
			num = Grid2D._0024afb(grid2D, battleActorChar._0024lFC());
		}
		else
		{
			bool flag = false;
			num = 0;
			if (_1 != null)
			{
				num = Grid2D._0024afb(grid2D, _1._0024DH());
				flag = true;
			}
			if (_1 != null)
			{
				int num2 = Grid2D._0024afb(grid2D, _1._0024DH());
				if (!flag || num2 > num)
				{
					num = num2;
				}
				flag = true;
			}
			if (!flag)
			{
				return 0;
			}
		}
		int num3 = num / _1.P1;
		if (_1.P2 > 0 && num3 > _1.P2)
		{
			num3 = _1.P2;
		}
		return num3;
	}

	private bool _0024kPA(ConfigDataTalismanEffectInfo _1, BattleActorChar _1, ActorSkillBase _1, DamageInfo _1)
	{
		int num = _1?._0024XsC() ?? 0;
		return _0024KPA(_1, _1, num, _1);
	}

	private bool _0024KPA(ConfigDataTalismanEffectInfo _1, BattleActorChar _1, int _1, DamageInfo _1)
	{
		foreach (BattleEffectCond battleEffectCondition in _1.BattleEffectConditionList)
		{
			if (!_0024lPA(battleEffectCondition, _1, _0024IT, _1, _1))
			{
				return false;
			}
		}
		return true;
	}

	private bool _0024lPA(BattleEffectCond _1, BattleActorChar _1, List<int> _1, int _1, DamageInfo _1)
	{
		int num = _0024ET + 1;
		switch (_1.CondType)
		{
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_Career:
			if (_1 != null)
			{
				return _1._0024eFC() == (CareerType)_1.P1;
			}
			return false;
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_ActionGreatAndEqual:
			return num >= _1.P1;
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_ActionCompare:
			return PropertyCompare._0024mf(_1.P1, num, _1.P2);
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_BattleTurnCompare:
			return PropertyCompare._0024mf(_1.P1, _0024izC() + 1, _1.P2);
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_BufIsActive:
			return _0024OPA(_1, _1.P1);
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_LastAction:
			return _0024pPA(_1);
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_PreActionCareer:
			if (_0024gT.HasValue)
			{
				return _0024gT.Value == (CareerType)_1.P1;
			}
			return false;
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_DamageFlag:
			if (_1 != null)
			{
				return (_1.m_damageFlag & _1.P1) != 0;
			}
			return false;
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_MoveDistanceGreatAndEqual:
			return _0024NPA(_1) >= _1.P1;
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_FirstAction:
			return num == 1;
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_IsAngerSkill:
			return _0024LPA(_1, _1);
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_OneActionKillCount:
			return PropertyCompare._0024mf(_1.P2, _0024FT, _1.P1);
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_OddAction:
			return num % 2 == 1;
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_EvenAction:
			return num % 2 == 0;
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_NoDamage:
			return !_0024HT;
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_IsSkillGroup:
			return _0024MPA(_1, _1, (SkillGroup)_1.P1);
		default:
			return true;
		}
	}

	private bool _0024LPA(List<int> _1, int _1)
	{
		if (_1 > 0)
		{
			return _0024mPA(_1);
		}
		if (_1 != null)
		{
			foreach (int item in _1)
			{
				if (_0024mPA(item))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool _0024mPA(int _1)
	{
		ConfigDataSkillInfo configDataSkillInfo = ((_1 > 0) ? ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1) : null);
		if (configDataSkillInfo != null)
		{
			return configDataSkillInfo.AngerSlot > 0;
		}
		return false;
	}

	private bool _0024MPA(List<int> _1, int _1, SkillGroup _1)
	{
		if (_1 > 0)
		{
			return _0024nPA(_1, _1);
		}
		if (_1 != null)
		{
			foreach (int item in _1)
			{
				if (_0024nPA(item, _1))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool _0024nPA(int _1, SkillGroup _1)
	{
		ConfigDataSkillInfo configDataSkillInfo = ((_1 > 0) ? ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1) : null);
		if (configDataSkillInfo == null)
		{
			return false;
		}
		return ConfigDataLoader.Instance.GetConfigDataSkillGroupSet(configDataSkillInfo.SkillGroupSet)?.SkillGroupList.ContainsForSkillGroup(_1) ?? false;
	}

	private int _0024NPA(BattleActorChar _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		FightCtx fightCtx = _0024qzC();
		bool flag = fightCtx != null && (_1._0024HFC() || _1._0024iFC()) && fightCtx.CurStage == BattleActionStage.PostActionExec;
		if ((fightCtx == null || fightCtx.ActiveSkill == null) | flag)
		{
			BattleGrid battleGrid = _1._0024TFC();
			BattleGrid battleGrid2 = _1._0024SFC();
			if (battleGrid == null || battleGrid2 == null)
			{
				return 0;
			}
			return Grid2D._0024afb(battleGrid._0024DH(), battleGrid2._0024DH());
		}
		MovePassThroughInfo movePassThroughInfo = _0024QzC();
		if (movePassThroughInfo == null || movePassThroughInfo.m_actorId != _1._0024AFC() || movePassThroughInfo.m_path.Count == 0)
		{
			return 0;
		}
		return movePassThroughInfo.m_path.Count - 1;
	}

	private bool _0024oPA(BattleActorChar _1)
	{
		foreach (ConfigDataTalismanEffectInfo item in _0024tt)
		{
			if (!_0024QPA(item, TalismanTriggerTimeType.TalismanTriggerTimeType_BeforeAddDamageRate) || !_0024kPA(item, _1, null, null))
			{
				continue;
			}
			foreach (BattleEffect battleEffect in item.BattleEffectList)
			{
				if (battleEffect.EffectType == TalismanBattleEffectType.TalismanBattleEffectType_SkipAddDamageRate)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool _0024OPA(BattleActorChar _1, int _1)
	{
		if (_1 == null || _1 <= 0)
		{
			return false;
		}
		return _1._0024mgC(_1)?._0024zkC() ?? false;
	}

	private bool _0024pPA(BattleActorChar _1)
	{
		BattleTeamBase battleTeamBase = ((_1 != null) ? _1._0024GFC() : _0024rPA());
		if (battleTeamBase == null)
		{
			return false;
		}
		foreach (BattleActorBase item in battleTeamBase._0024JHA())
		{
			if (item is BattleActorChar battleActorChar && battleActorChar != _1 && !battleActorChar._0024MFC() && battleActorChar._0024HFC())
			{
				return false;
			}
		}
		return true;
	}

	private void _0024PPA(BattleActorChar _1, BattleEffect _1)
	{
		if (_1 == null || _1.P1 <= 0)
		{
			return;
		}
		if (_1.TargetType == 1)
		{
			foreach (BattleActorBase item in _1._0024GFC()._0024JHA())
			{
				item?._0024EGC(_1.P1, 1, -1, BufSrcType.BuffApply, _1, null, null, null);
			}
			return;
		}
		_1._0024EGC(_1.P1, 1, -1, BufSrcType.BuffApply, _1, null, null, null);
	}

	private bool _0024qPA(ConfigDataTalismanEffectInfo _1)
	{
		if (_1.TriggerTiming != null)
		{
			return _1.TriggerTiming.Count > 0;
		}
		return false;
	}

	private bool _0024QPA(ConfigDataTalismanEffectInfo _1, TalismanTriggerTimeType _1)
	{
		foreach (TalismanTriggerTime item in _1.TriggerTiming)
		{
			if (item.TriggerTime == _1)
			{
				return true;
			}
		}
		return false;
	}

	private BattleTeamBase _0024rPA()
	{
		if (!(m_owner is BattleBase battleBase))
		{
			return null;
		}
		return battleBase._0024lUC(ControllerId.ControllerId_AttackPlayer0);
	}

	private List<ConfigDataCharacterInfo> _0024RPA()
	{
		List<ConfigDataCharacterInfo> list = new List<ConfigDataCharacterInfo>();
		if (m_compFormationSetup == null)
		{
			return null;
		}
		List<int> list2 = m_compFormationSetup._0024SxC(ControllerId.ControllerId_AttackPlayer0);
		if (list2 == null)
		{
			return null;
		}
		foreach (int item in list2)
		{
			if (item > 0)
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item);
				if (configDataCharacterInfo != null)
				{
					list.Add(configDataCharacterInfo);
				}
			}
		}
		return list;
	}

	private void _0024qYC(BattleActorChar _1)
	{
		_0024tzC(_1);
		_0024sPA(_1);
	}

	void IBattleCompFightBase._0024tzC(BattleActorChar _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qYC
		this._0024qYC(_1);
	}

	private void _0024sPA(BattleActorChar _1)
	{
		if (_1 == null || _1._0024gFC() != BattleTeamType.TeamA)
		{
			return;
		}
		BattleActorChar battleActorChar = _0024ZOA(_1);
		if (_0024zOA(_1, battleActorChar))
		{
			return;
		}
		_0024qzC().SkillMoveDistanceByActor.TryGetValue(_1._0024AFC(), out var value);
		int num = _1._0024CjC() + value;
		bool flag = false;
		foreach (TalismanTaskRuntimeInfo item in _0024JT)
		{
			if (item.m_taskInfo != null && item.m_taskInfo.TaskType == TalismanTaskType.TalismanTaskType_ActorMoveDistanceCount)
			{
				flag |= _0024YPA(item, _1, num);
			}
		}
		if (flag)
		{
			_0024cqA();
		}
	}

	private void _0024SPA()
	{
		_0024JT.Clear();
		if (_0024Mt == null)
		{
			return;
		}
		for (int i = 0; i < _0024Mt.Count; i++)
		{
			int num = _0024Mt.get_Item(i);
			TalismanTaskRuntimeInfo talismanTaskRuntimeInfo = new TalismanTaskRuntimeInfo
			{
				m_slotIndex = i,
				m_originalTalismanId = num
			};
			if (_0024tPA(talismanTaskRuntimeInfo, num))
			{
				_0024JT.Add(talismanTaskRuntimeInfo);
			}
		}
		DebugUtility._0024qdb("SixXuanXu talisman task init, taskCount:{0}", _0024JT.Count);
	}

	private bool _0024tPA(TalismanTaskRuntimeInfo _1, int _1)
	{
		if (_1 == null)
		{
			return false;
		}
		_1._0024dqA();
		_1.m_currentTalismanId = _1;
		ConfigDataSixXuanXuTalismanInfo configDataSixXuanXuTalismanInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(_1);
		if (configDataSixXuanXuTalismanInfo == null || configDataSixXuanXuTalismanInfo.TaskId <= 0)
		{
			return false;
		}
		ConfigDataSixXuanXuTalismanTaskInfo configDataSixXuanXuTalismanTaskInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanTaskInfo(configDataSixXuanXuTalismanInfo.TaskId);
		if (!_0024TPA(configDataSixXuanXuTalismanInfo, configDataSixXuanXuTalismanTaskInfo))
		{
			return false;
		}
		_1.m_taskInfo = configDataSixXuanXuTalismanTaskInfo;
		_1.m_deriveTalismanId = configDataSixXuanXuTalismanInfo.DeriveTalisman;
		return true;
	}

	private bool _0024TPA(ConfigDataSixXuanXuTalismanInfo _1, ConfigDataSixXuanXuTalismanTaskInfo _1)
	{
		if (_1 == null || _1 == null || _1.TaskType == TalismanTaskType.TalismanTaskType_Unknow || _1.ProgressScope == TalismanTaskProgressScope.TalismanTaskProgressScope_Unknow || !_0024uPA(_1) || _1.DeriveTalisman <= 0 || _1.DeriveTalisman == _1.ID)
		{
			DebugUtility._0024Qdb("SixXuanXu talisman task config invalid, talismanId:{0}, taskId:{1}", _1?.ID ?? 0, _1?.ID ?? 0);
			return false;
		}
		ConfigDataSixXuanXuTalismanInfo configDataSixXuanXuTalismanInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(_1.DeriveTalisman);
		if (configDataSixXuanXuTalismanInfo == null || !configDataSixXuanXuTalismanInfo.IsDeriveTalisman)
		{
			DebugUtility._0024Qdb("SixXuanXu talisman task target invalid, talismanId:{0}, taskId:{1}, deriveTalismanId:{2}", _1.ID, _1.ID, _1.DeriveTalisman);
			return false;
		}
		return true;
	}

	private bool _0024uPA(ConfigDataSixXuanXuTalismanTaskInfo _1)
	{
		if (_1 == null || _1.Params == null)
		{
			return false;
		}
		switch (_1.TaskType)
		{
		case TalismanTaskType.TalismanTaskType_KillCount:
		case TalismanTaskType.TalismanTaskType_LingMaiIncreaseCount:
		case TalismanTaskType.TalismanTaskType_ActorActionEndWithoutMoveCount:
			if (_1.Params.Count >= 1)
			{
				return _1.Params.get_Item(0) > 0;
			}
			return false;
		case TalismanTaskType.TalismanTaskType_ActorMoveDistanceCount:
			if (_1.Params.Count >= 2 && _0024UPA(_1.Params.get_Item(0)))
			{
				return _1.Params.get_Item(1) >= 0;
			}
			return false;
		case TalismanTaskType.TalismanTaskType_CastSkillGroupCount:
		{
			if (_1.Params.Count < 3 || _1.Params.get_Item(0) <= 0 || !_0024UPA(_1.Params.get_Item(1)) || _1.Params.get_Item(2) < 0)
			{
				return false;
			}
			ConfigDataSkillGroupSet configDataSkillGroupSet = ConfigDataLoader.Instance.GetConfigDataSkillGroupSet(_1.Params.get_Item(0));
			if (configDataSkillGroupSet != null && configDataSkillGroupSet.SkillGroupList != null)
			{
				return configDataSkillGroupSet.SkillGroupList.Count > 0;
			}
			return false;
		}
		case TalismanTaskType.TalismanTaskType_LingMaiGuanZhuCompare:
			if (_1.Params.Count >= 2 && _0024UPA(_1.Params.get_Item(0)))
			{
				return _1.Params.get_Item(1) >= 0;
			}
			return false;
		default:
			return false;
		}
	}

	private static bool _0024UPA(int _1)
	{
		if (_1 >= 0)
		{
			return _1 <= 4;
		}
		return false;
	}

	private void _0024vPA(int _1)
	{
		bool flag = false;
		foreach (TalismanTaskRuntimeInfo item in _0024JT)
		{
			if (item.m_restoreTalismanId > 0)
			{
				int restoreTalismanId = item.m_restoreTalismanId;
				if (_0024bqA(item, restoreTalismanId))
				{
					item.m_isCompleted = false;
					item.m_restoreTalismanId = 0;
					_0024tPA(item, restoreTalismanId);
					flag = true;
					DebugUtility._0024qdb("SixXuanXu talisman task restore, turn:{0}, talismanId:{1}, taskId:{2}", _1, restoreTalismanId, (item.m_taskInfo != null) ? item.m_taskInfo.ID : 0);
				}
			}
		}
		if (flag)
		{
			_0024cqA();
		}
		_0024BqA(TalismanTaskProgressScope.TalismanTaskProgressScope_OneAction);
		_0024BqA(TalismanTaskProgressScope.TalismanTaskProgressScope_BattleTurn);
	}

	private void _0024VPA(BattleActorChar _1, BattleActorChar _1)
	{
		if (_1 != null && _1 != null && _1._0024gFC() == BattleTeamType.TeamA && !BattleTeamTypeRelationship._0024hyA(_1, _1))
		{
			_0024zPA(TalismanTaskType.TalismanTaskType_KillCount, 1);
		}
	}

	private void _0024wPA(BattleActorChar _1)
	{
		if (_1 != null && _1._0024gFC() == BattleTeamType.TeamA)
		{
			_0024zPA(TalismanTaskType.TalismanTaskType_LingMaiIncreaseCount, 1);
		}
	}

	private void _0024WPA(BattleActorChar _1, int _1)
	{
		if (_1 == null || _1._0024gFC() != BattleTeamType.TeamA || _1 <= 0)
		{
			return;
		}
		bool flag = false;
		foreach (TalismanTaskRuntimeInfo item in _0024JT)
		{
			ConfigDataSixXuanXuTalismanTaskInfo taskInfo = item.m_taskInfo;
			if (taskInfo != null && taskInfo.TaskType == TalismanTaskType.TalismanTaskType_CastSkillGroupCount && _0024xPA(_1, taskInfo.Params.get_Item(0)))
			{
				int progress = item.m_progress;
				item.m_progress++;
				int num = taskInfo.Params.get_Item(1);
				int num2 = taskInfo.Params.get_Item(2);
				DebugUtility._0024qdb("SixXuanXu talisman task progress, taskId:{0}, talismanId:{1}, progress:{2}, compare:{3}, target:{4}", taskInfo.ID, item.m_currentTalismanId, item.m_progress, num, num2);
				bool flag2 = PropertyCompare._0024mf(num, item.m_progress, num2);
				flag |= _0024ZPA(item, progress, flag2);
			}
		}
		if (flag)
		{
			_0024cqA();
		}
	}

	private bool _0024xPA(int _1, int _1)
	{
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
		if (configDataSkillInfo == null)
		{
			return false;
		}
		ConfigDataSkillGroupSet configDataSkillGroupSet = ConfigDataLoader.Instance.GetConfigDataSkillGroupSet(configDataSkillInfo.SkillGroupSet);
		ConfigDataSkillGroupSet configDataSkillGroupSet2 = ConfigDataLoader.Instance.GetConfigDataSkillGroupSet(_1);
		if (configDataSkillGroupSet == null || configDataSkillGroupSet.SkillGroupList == null || configDataSkillGroupSet2 == null || configDataSkillGroupSet2.SkillGroupList == null || configDataSkillGroupSet2.SkillGroupList.Count == 0)
		{
			return false;
		}
		foreach (SkillGroup skillGroup in configDataSkillGroupSet2.SkillGroupList)
		{
			if (!configDataSkillGroupSet.SkillGroupList.ContainsForSkillGroup(skillGroup))
			{
				return false;
			}
		}
		return true;
	}

	private void _0024XPA(BattleActorChar _1, int _1)
	{
		if (_1 == null || _1._0024gFC() != BattleTeamType.TeamA)
		{
			return;
		}
		bool flag = false;
		foreach (TalismanTaskRuntimeInfo item in _0024JT)
		{
			ConfigDataSixXuanXuTalismanTaskInfo taskInfo = item.m_taskInfo;
			if (taskInfo != null && taskInfo.TaskType == TalismanTaskType.TalismanTaskType_LingMaiGuanZhuCompare)
			{
				int progress = item.m_progress;
				item.m_progress = _1;
				int num = taskInfo.Params.get_Item(0);
				int num2 = taskInfo.Params.get_Item(1);
				int num3 = num2;
				DebugUtility._0024qdb("SixXuanXu talisman task progress, taskId:{0}, talismanId:{1}, rate:{2}, compare:{3}, target:{4}", taskInfo.ID, item.m_currentTalismanId, _1, num, num2);
				bool flag2 = PropertyCompare._0024mf(num, _1, num3);
				flag |= _0024ZPA(item, progress, flag2);
			}
		}
		if (flag)
		{
			_0024cqA();
		}
	}

	private void _0024yPA(BattleActorChar _1)
	{
		if (_1 == null || _1._0024gFC() != BattleTeamType.TeamA)
		{
			return;
		}
		BattleActorChar battleActorChar = _0024ZOA(_1);
		if (_0024zOA(_1, battleActorChar))
		{
			return;
		}
		int num = _1._0024EjC();
		bool flag = false;
		foreach (TalismanTaskRuntimeInfo item in _0024JT)
		{
			ConfigDataSixXuanXuTalismanTaskInfo taskInfo = item.m_taskInfo;
			if (taskInfo != null && taskInfo.TaskType == TalismanTaskType.TalismanTaskType_ActorActionEndWithoutMoveCount && num <= 0)
			{
				int progress = item.m_progress;
				item.m_progress++;
				DebugUtility._0024qdb("SixXuanXu talisman task progress, taskId:{0}, talismanId:{1}, progress:{2}/{3}", taskInfo.ID, item.m_currentTalismanId, item.m_progress, taskInfo.Params.get_Item(0));
				bool flag2 = item.m_progress >= taskInfo.Params.get_Item(0);
				flag |= _0024ZPA(item, progress, flag2);
			}
		}
		if (flag)
		{
			_0024cqA();
		}
		BattleTeamBase battleTeamBase = _1._0024GFC();
		if (battleTeamBase == null || !battleTeamBase._0024lHA())
		{
			_0024BqA(TalismanTaskProgressScope.TalismanTaskProgressScope_OneAction);
		}
	}

	private bool _0024YPA(TalismanTaskRuntimeInfo _1, BattleActorChar _1, int _1)
	{
		if (_1 == null || _1.m_taskInfo == null || _1 == null || _1 < 0)
		{
			return false;
		}
		int progress = _1.m_progress;
		int num = _1._0024AFC();
		int value = 0;
		_1.m_actorProgress.TryGetValue(num, out value);
		value += _1;
		_1.m_actorProgress.set_Item(num, value);
		_1.m_progress = Math.Max(_1.m_progress, value);
		ConfigDataSixXuanXuTalismanTaskInfo taskInfo = _1.m_taskInfo;
		int num2 = taskInfo.Params.get_Item(0);
		int num3 = taskInfo.Params.get_Item(1);
		DebugUtility._0024qdb("SixXuanXu talisman task progress, taskId:{0}, talismanId:{1}, actorId:{2}, distance:{3}, compare:{4}, target:{5}", taskInfo.ID, _1.m_currentTalismanId, num, value, num2, num3);
		bool flag = PropertyCompare._0024mf(num2, value, num3);
		return _0024ZPA(_1, progress, flag);
	}

	private void _0024zPA(TalismanTaskType _1, int _1)
	{
		if (_1 <= 0)
		{
			return;
		}
		bool flag = false;
		foreach (TalismanTaskRuntimeInfo item in _0024JT)
		{
			ConfigDataSixXuanXuTalismanTaskInfo taskInfo = item.m_taskInfo;
			if (taskInfo != null && taskInfo.TaskType == _1)
			{
				int num = taskInfo.Params.get_Item(0);
				int progress = item.m_progress;
				item.m_progress = Math.Min(num, item.m_progress + _1);
				DebugUtility._0024qdb("SixXuanXu talisman task progress, taskId:{0}, talismanId:{1}, progress:{2}/{3}", taskInfo.ID, item.m_currentTalismanId, item.m_progress, num);
				bool flag2 = item.m_progress >= num;
				flag |= _0024ZPA(item, progress, flag2);
			}
		}
		if (flag)
		{
			_0024cqA();
		}
	}

	private bool _0024ZPA(TalismanTaskRuntimeInfo _1, int _1, bool _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 && _0024AqA(_1))
		{
			return true;
		}
		if (_1 != _1.m_progress)
		{
			_0024aqA(_1, _1: false);
		}
		return false;
	}

	private void _0024aqA(TalismanTaskRuntimeInfo _1, bool _1)
	{
		if (_1 != null)
		{
			m_compProcessQueue._0024LAb(_1.m_originalTalismanId, _1.m_progress, _1);
		}
	}

	public override int _0024QYC(int _1)
	{
		bool _2;
		return _0024rYC(_1, out _2);
	}

	public override int _0024rYC(int _1, out bool _1)
	{
		_1 = false;
		foreach (TalismanTaskRuntimeInfo item in _0024JT)
		{
			if (item.m_originalTalismanId == _1 || item.m_currentTalismanId == _1)
			{
				_1 = item.m_isCompleted;
				return item.m_progress;
			}
		}
		return 0;
	}

	private bool _0024AqA(TalismanTaskRuntimeInfo _1)
	{
		if (_1 == null || _1.m_taskInfo == null || _1.m_deriveTalismanId <= 0)
		{
			return false;
		}
		int currentTalismanId = _1.m_currentTalismanId;
		int deriveTalismanId = _1.m_deriveTalismanId;
		ConfigDataSixXuanXuTalismanTaskInfo taskInfo = _1.m_taskInfo;
		if (!_0024bqA(_1, deriveTalismanId))
		{
			return false;
		}
		if (taskInfo.RestoreTiming == TalismanTaskRestoreTiming.TalismanTaskRestoreTiming_NextBattleTurnStart && _1.m_restoreTalismanId <= 0)
		{
			_1.m_restoreTalismanId = currentTalismanId;
		}
		_1.m_isCompleted = true;
		_0024aqA(_1, _1: true);
		_0024tPA(_1, deriveTalismanId);
		DebugUtility._0024qdb("SixXuanXu talisman task complete, taskId:{0}, talismanId:{1}, deriveTalismanId:{2}, nextTaskId:{3}", taskInfo.ID, currentTalismanId, deriveTalismanId, (_1.m_taskInfo != null) ? _1.m_taskInfo.ID : 0);
		return true;
	}

	private bool _0024bqA(TalismanTaskRuntimeInfo _1, int _1)
	{
		if (_1 == null || _0024Mt == null || _1.m_slotIndex < 0 || _1.m_slotIndex >= _0024Mt.Count || _1 <= 0)
		{
			return false;
		}
		_0024Mt.set_Item(_1.m_slotIndex, _1);
		return true;
	}

	private void _0024BqA(TalismanTaskProgressScope _1)
	{
		foreach (TalismanTaskRuntimeInfo item in _0024JT)
		{
			if (item.m_taskInfo != null && item.m_taskInfo.ProgressScope == _1)
			{
				int progress = item.m_progress;
				item._0024DqA();
				if (progress != item.m_progress)
				{
					_0024aqA(item, _1: false);
				}
			}
		}
	}

	private void _0024cqA()
	{
		HashSet<int> hashSet = _0024CqA();
		_0024tpA();
		HashSet<int> hashSet2 = _0024CqA();
		IBattleCompAssist battleCompAssist = m_owner._0024add();
		BattleTeamBase battleTeamBase = _0024rPA();
		if (battleCompAssist == null || battleTeamBase == null)
		{
			return;
		}
		foreach (int item in hashSet)
		{
			if (!hashSet2.Contains(item))
			{
				battleCompAssist._0024vcd(battleTeamBase, item);
			}
		}
		foreach (int item2 in hashSet2)
		{
			if (!hashSet.Contains(item2))
			{
				battleCompAssist._0024Ucd(battleTeamBase, item2);
			}
		}
	}

	private HashSet<int> _0024CqA()
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (ConfigDataTalismanEffectInfo item in _0024tt)
		{
			if (item != null && item.BattleAssistId > 0)
			{
				hashSet.Add(item.BattleAssistId);
			}
		}
		return hashSet;
	}
}
