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

		public void _0024AqA()
		{
			m_taskInfo = null;
			m_deriveTalismanId = 0;
			_0024bqA();
		}

		public void _0024bqA()
		{
			m_progress = 0;
			m_actorProgress.Clear();
		}
	}

	private const int _0024ht = 10000;

	private readonly int _0024Ht;

	private readonly int _0024it;

	private readonly List<int> _0024It;

	private ConfigDataSixXuanXuMutationInfo _0024jt;

	private int _0024Jt;

	private bool _0024kt;

	private ActorSign _0024Kt = ActorSign.ActorSign_None;

	private int _0024lt = 10000;

	private int _0024Lt;

	private bool _0024mt;

	private bool _0024Mt;

	private IBattleCompStat _0024nt;

	private readonly List<LingMaiDamageRateInfo> _0024Nt = new List<LingMaiDamageRateInfo>();

	private LingMaiDamageRateInfo _0024ot;

	private bool _0024Ot;

	private readonly List<ConfigDataTalismanEffectInfo> _0024pt = new List<ConfigDataTalismanEffectInfo>();

	private readonly List<int> _0024Pt = new List<int>();

	private readonly Dictionary<int, int> _0024qt = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _0024Qt = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _0024rt = new Dictionary<int, int>();

	private readonly HashSet<int> _0024Rt = new HashSet<int>();

	private readonly Dictionary<KeyValuePair<int, int>, int> _0024st = new Dictionary<KeyValuePair<int, int>, int>();

	private readonly HashSet<KeyValuePair<KeyValuePair<int, int>, ContextState>> _0024St = new HashSet<KeyValuePair<KeyValuePair<int, int>, ContextState>>();

	private readonly Dictionary<BattleEventOnActorOnHit, ContextState> _0024tt = new Dictionary<BattleEventOnActorOnHit, ContextState>();

	private readonly List<SixXuanXuTalismanRateInfo> _0024Tt = new List<SixXuanXuTalismanRateInfo>();

	private readonly Dictionary<int, int> _0024ut = new Dictionary<int, int>();

	private int _0024Ut;

	private readonly List<SixXuanXuTalismanRateInfo> _0024vt = new List<SixXuanXuTalismanRateInfo>();

	private int _0024Vt;

	private bool _0024wt;

	private readonly List<SixXuanXuTalismanRateInfo> _0024Wt = new List<SixXuanXuTalismanRateInfo>();

	private bool _0024xt;

	private int _0024Xt;

	private int _0024yt;

	private int _0024Yt;

	private int _0024zt;

	private readonly List<SixXuanXuTalismanRateInfo> _0024Zt = new List<SixXuanXuTalismanRateInfo>();

	private readonly List<SixXuanXuTalismanRateInfo> _0024aT = new List<SixXuanXuTalismanRateInfo>();

	private int _0024AT;

	private int _0024bT;

	private int _0024BT;

	private CareerType? _0024cT;

	private int _0024CT;

	private readonly List<SixXuanXuTalismanRateInfo> _0024dT = new List<SixXuanXuTalismanRateInfo>();

	private bool _0024DT;

	private readonly Dictionary<int, int> _0024eT = new Dictionary<int, int>();

	private readonly List<int> _0024ET = new List<int>();

	private readonly Dictionary<int, int> _0024fT = new Dictionary<int, int>();

	private readonly List<TalismanTaskRuntimeInfo> _0024FT = new List<TalismanTaskRuntimeInfo>();

	public BattleCompFight4SixXuanXu(IBattleCompOwner _1, uint _1, int _1, int _1, List<int> _1)
		: base(_1, _1)
	{
		_0024Ht = _1;
		_0024it = _1;
		_0024It = ((_1 != null) ? new List<int>(_1) : null);
	}

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		_0024nt = m_owner._0024XyC();
		_0024SOA();
		_0024tOA();
		return true;
	}

	public override bool _0024FqC()
	{
		if (!base._0024FqC())
		{
			return false;
		}
		m_owner._0024uyC()._0024CxC((BattleTeamPlayer battleTeamPlayer) =>
		{
			if (battleTeamPlayer != null && battleTeamPlayer._0024rHA() == ControllerId.ControllerId_AttackPlayer0)
			{
				_0024fpA();
			}
		});
		return true;
	}

	public override void _0024GqC()
	{
		_0024tt.Clear();
		m_owner._0024uyC()._0024dxC((BattleTeamPlayer battleTeamPlayer) =>
		{
			if (battleTeamPlayer != null && battleTeamPlayer._0024rHA() == ControllerId.ControllerId_AttackPlayer0)
			{
				_0024fpA();
			}
		});
		base._0024GqC();
	}

	public override void _0024iqC(BattleEvent _1)
	{
		base._0024iqC(_1);
		switch (_1._0024FYA())
		{
		case BattleEventType.BattleEventType_OnBattleTurnStart:
			if (_1 is BattleEventOnBattleTurnStart battleEventOnBattleTurnStart)
			{
				_0024TOA(battleEventOnBattleTurnStart.Turn);
			}
			break;
		case BattleEventType.BattleEventType_UseSkill:
			if (_1 is BattleEventOnActorUseSkill battleEventOnActorUseSkill)
			{
				_0024ipA(battleEventOnActorUseSkill.Actor, battleEventOnActorUseSkill.SkillId);
				_0024uPA(battleEventOnActorUseSkill.Actor, battleEventOnActorUseSkill.SkillId);
			}
			break;
		case BattleEventType.BattleEventType_OnActorActionEnd:
			if (_1 is BattleEventOnActorActionEnd battleEventOnActorActionEnd)
			{
				_0024uOA(battleEventOnActorActionEnd.Actor);
				_0024VPA(battleEventOnActorActionEnd.Actor);
			}
			break;
		case BattleEventType.BattleEventType_OnActorDie:
			if (_1 is BattleEventOnActorDie battleEventOnActorDie)
			{
				_0024jpA(battleEventOnActorDie.DeadActor, battleEventOnActorDie.AttackActor);
				_0024tPA(battleEventOnActorDie.DeadActor, battleEventOnActorDie.AttackActor);
			}
			break;
		case BattleEventType.BattleEventType_OnActorOnHit:
			if (_1 is BattleEventOnActorOnHit battleEventOnActorOnHit)
			{
				_0024tt.TryGetValue(battleEventOnActorOnHit, out var value);
				_0024tt.Remove(battleEventOnActorOnHit);
				_0024JpA(battleEventOnActorOnHit.Actor, battleEventOnActorOnHit.DamageInfo, value);
			}
			break;
		}
	}

	public override void _0024iuC(BattleActorChar _1, ActorSkillBase _1, DamageInfo _1, bool _1, bool _1)
	{
		if (!_0024kt || !_1 || _1 == null || _1.m_sourceInfo == null || _1.m_sourceInfo.m_srcType != DamageSourceType.Skill || !_0024CpA(_1))
		{
			return;
		}
		int damage = _1.m_damage;
		int num = _0024IuC(_1);
		List<SixXuanXuTalismanRateInfo> list = (_1 ? null : new List<SixXuanXuTalismanRateInfo>());
		int num2 = _0024sOA(_1, _1, _1, _1, num, list);
		if (!_1)
		{
			int num3 = num - _0024NpA(list);
			_0024vpA(_1, list);
			if (list.Count > 0)
			{
				m_compProcessQueue._0024JAb(list, num3, num2);
			}
			if (_0024nt != null)
			{
				_0024nt._0024yBd(num2);
			}
			_0024ZOA(_1, num, num2, _1: true);
			_0024vPA(_1, num2);
		}
		if (num2 != 10000)
		{
			Fix64 fix = (Fix64)damage * ((Fix64)num2 / Formula.Fix64_10000);
			_1.m_damage = (int)((!(fix > Fix64.Zero)) ? 1 : ((long)fix));
			DebugUtility._0024Odb("SixXuanXu LingMai damage modify, entryId:{0}, actorId:{1}, skillId:{2}, rate:{3}, damage:{4}->{5}, randomSeed:{6}, lastResult:{7}", _0024Ht, _1._0024EbC(), _1?._0024AoC() ?? 0, num2, damage, _1.m_damage, m_compBasicCtx._0024Lzc(), m_compBasicCtx._0024Jzc());
		}
	}

	public override int _0024IuC(BattleActorChar _1)
	{
		if (!_0024CpA(_1))
		{
			return 10000;
		}
		return _0024lt;
	}

	public override int _0024juC(BattleActorChar _1)
	{
		List<int> _2;
		return _0024JuC(_1, out _2);
	}

	public override int _0024JuC(BattleActorChar _1, out List<int> _1)
	{
		return _0024MuC(_1, null, null, _1: true, out _1);
	}

	public override int _0024kuC(BattleActorChar _1, ActorSkillBase _1, BattleGrid _1, BattleGrid _1, out List<int> _1)
	{
		return _0024ROA(_1, _1, null, _1: true, _1, _1, out _1);
	}

	public override int _0024KuC()
	{
		return _0024AT + 1;
	}

	public override List<LingMaiDamageRateInfo> _0024luC()
	{
		return _0024Nt;
	}

	public override List<int> _0024LuC()
	{
		if (_0024It != null)
		{
			return _0024It;
		}
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public int _0024muC(BattleActorChar _1, ActorSkillBase _1, DamageInfo _1, bool _1)
	{
		List<int> _2;
		return _0024MuC(_1, _1, _1, _1, out _2);
	}

	public int _0024MuC(BattleActorChar _1, ActorSkillBase _1, DamageInfo _1, bool _1, out List<int> _1)
	{
		return _0024ROA(_1, _1, _1, _1, null, null, out _1);
	}

	private int _0024ROA(BattleActorChar _1, ActorSkillBase _1, DamageInfo _1, bool _1, BattleGrid _1, BattleGrid _1, out List<int> _1)
	{
		_1 = new List<int>();
		if (!_0024CpA(_1))
		{
			return 10000;
		}
		List<SixXuanXuTalismanRateInfo> list = new List<SixXuanXuTalismanRateInfo>();
		int num = _0024IuC(_1);
		int result = _0024sOA(_1, _1, _1, _1, num, list, _1, _1);
		foreach (SixXuanXuTalismanRateInfo item in list)
		{
			_0024VpA(_1, item.m_talismanId);
		}
		_0024UpA(_1, _1);
		return result;
	}

	private int _0024sOA(BattleActorChar _1, ActorSkillBase _1, DamageInfo _1, bool _1, int _1, List<SixXuanXuTalismanRateInfo> _1 = null, BattleGrid _1 = null, BattleGrid _1 = null)
	{
		return _0024npA(_1, _1, _1, _1, _0024Lt, _1, _1: false, _1, _1, _1, _1: true);
	}

	private void _0024SOA()
	{
		if (_0024Ht <= 0)
		{
			DebugUtility._0024pdb("SixXuanXu LingMai target sign init fail, invalid entryId:{0}", _0024Ht);
			return;
		}
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(_0024Ht);
		if (configDataSixXuanXuEntryInfo == null)
		{
			DebugUtility._0024pdb("SixXuanXu LingMai target sign init fail, entry config not found, entryId:{0}", _0024Ht);
			return;
		}
		_0024Kt = configDataSixXuanXuEntryInfo.ActorSign;
		_0024Jt = configDataSixXuanXuEntryInfo.BaseAddDamageRate;
		_0024kt = _0024Kt != ActorSign.ActorSign_Unknow && _0024Kt != ActorSign.ActorSign_None;
		DebugUtility._0024Odb("SixXuanXu LingMai target sign init, entryId:{0}, targetSign:{1}, enable:{2}, baseAddDamageRate:{3}, randomSeed:{4}, lastResult:{5}", _0024Ht, _0024Kt, _0024kt, _0024Jt, m_compBasicCtx._0024Lzc(), m_compBasicCtx._0024Jzc());
	}

	private void _0024tOA()
	{
		if (_0024it <= 0)
		{
			DebugUtility._0024pdb("SixXuanXu mutation init fail, invalid levelId:{0}", _0024it);
			return;
		}
		ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(_0024it);
		if (configDataSixXuanXuLevelInfo == null)
		{
			DebugUtility._0024pdb("SixXuanXu mutation init fail, level config not found, levelId:{0}", _0024it);
		}
		else if (configDataSixXuanXuLevelInfo.MutationId > 0)
		{
			_0024jt = ConfigDataLoader.Instance.GetConfigDataSixXuanXuMutationInfo(configDataSixXuanXuLevelInfo.MutationId);
			if (_0024jt == null)
			{
				DebugUtility._0024pdb("SixXuanXu mutation init fail, mutation config not found, levelId:{0}, mutationId:{1}", _0024it, configDataSixXuanXuLevelInfo.MutationId);
				return;
			}
			DebugUtility._0024Odb("SixXuanXu mutation init, levelId:{0}, mutationId:{1}, attackAssistId:{2}, defendAssistId:{3}, battleEffectCount:{4}", _0024it, _0024jt.ID, _0024jt.AttackBatteAssistId, _0024jt.DefendBatteAssistId, (_0024jt.BattleEffectIdList != null) ? _0024jt.BattleEffectIdList.Count : 0);
		}
	}

	private void _0024TOA(int _1)
	{
		_0024SPA(_1);
		_0024VOA();
		if (_0024kt)
		{
			_0024gpA(_1);
			DebugUtility._0024Odb("SixXuanXu LingMai reset on battle turn start, entryId:{0}, turn:{1}, rate:{2}, randomSeed:{3}, lastResult:{4}", _0024Ht, _1, _0024lt, m_compBasicCtx._0024Lzc(), m_compBasicCtx._0024Jzc());
		}
	}

	private void _0024uOA(BattleActorChar _1)
	{
		if (!_0024kt || _1 == null || _1._0024kbC() != BattleTeamType.TeamA)
		{
			return;
		}
		BattleActorChar battleActorChar = _0024xOA(_1);
		if (!_0024WOA(_1, battleActorChar))
		{
			BattleTeamBase battleTeamBase = _1._0024KbC();
			if (!_0024Mt)
			{
				_0024UOA(_1);
			}
			_0024wOA(_1);
			_0024bpA(battleActorChar);
			_0024Ot = false;
			if (battleTeamBase != null && battleTeamBase._0024oHA())
			{
				DebugUtility._0024Odb("SixXuanXu LingMai batch wait force action, entryId:{0}, actorId:{1}, rate:{2}, randomSeed:{3}, lastResult:{4}", _0024Ht, _1._0024EbC(), _0024lt, m_compBasicCtx._0024Lzc(), m_compBasicCtx._0024Jzc());
			}
			else
			{
				_0024BpA();
				_0024vOA(_1);
			}
		}
	}

	private void _0024UOA(BattleActorChar _1)
	{
		ActorSign actorSign = _0024dpA(_1);
		_0024Mt = true;
		_0024mt = actorSign == _0024Kt;
		DebugUtility._0024Odb("SixXuanXu LingMai batch start, entryId:{0}, actorId:{1}, actorSign:{2}, targetSign:{3}, isTarget:{4}, rate:{5}, increaseCount:{6}, randomSeed:{7}, lastResult:{8}", _0024Ht, _1._0024EbC(), actorSign, _0024Kt, _0024mt, _0024lt, _0024Lt, m_compBasicCtx._0024Lzc(), m_compBasicCtx._0024Jzc());
	}

	private void _0024vOA(BattleActorChar _1)
	{
		int num = _0024lt;
		int num2 = _0024cpA(_1);
		bool flag = false;
		if (_0024mt)
		{
			if (!_0024LPA(_1))
			{
				_0024Lt++;
				_0024lt = 10000 + _0024Lt * _0024epA(_1);
				flag = true;
			}
		}
		else
		{
			_0024lt = 10000;
			_0024Lt = 0;
			_0024MpA();
		}
		_0024dPA(_1, _0024mt & flag);
		_0024hpA(_1, _0024mt, flag, _0024Lt, num2);
		if (flag)
		{
			_0024TPA(_1);
		}
		_0024GpA();
		DebugUtility._0024Odb("SixXuanXu LingMai batch end, entryId:{0}, actorId:{1}, isTarget:{2}, oldRate:{3}, newRate:{4}, increaseCount:{5}, randomSeed:{6}, lastResult:{7}", _0024Ht, _1?._0024EbC() ?? 0, _0024mt, num, _0024lt, _0024Lt, m_compBasicCtx._0024Lzc(), m_compBasicCtx._0024Jzc());
		_0024Mt = false;
		_0024mt = false;
		_0024ET.Clear();
	}

	private void _0024VOA()
	{
		_0024lt = 10000;
		_0024Lt = 0;
		_0024Mt = false;
		_0024mt = false;
		_0024Nt.Clear();
		_0024ot = null;
		_0024Ot = false;
		_0024DPA();
	}

	private void _0024wOA(BattleActorChar _1)
	{
		if (!_0024Ot)
		{
			int num = 10000;
			int num2 = 10000;
			if (_0024CpA(_1))
			{
				num = _0024IuC(_1);
				num2 = _0024sOA(_1, null, null, _1: true, num);
			}
			_0024ZOA(_1, num, num2, _1: false);
			_0024vPA(_1, num2);
		}
	}

	private static bool _0024WOA(BattleActorChar _1, BattleActorChar _1)
	{
		if (_1 == null || _1 == null || _1 == _1)
		{
			return false;
		}
		if (_1._0024aI() == null && _1._0024aI() == null)
		{
			return false;
		}
		return _0024YOA(_1, _1);
	}

	private BattleActorChar _0024xOA(BattleActorChar _1)
	{
		BattleActorChar battleActorChar = _0024XOA(_1);
		if (battleActorChar != null)
		{
			return battleActorChar;
		}
		BattleActorChar battleActorChar2 = _0024lUC() as BattleActorChar;
		if (_0024YOA(_1, battleActorChar2))
		{
			return battleActorChar2;
		}
		return _1;
	}

	private BattleActorChar _0024XOA(BattleActorChar _1)
	{
		if (_1 == null)
		{
			return null;
		}
		BattleActorChar battleActorChar = _0024lUC() as BattleActorChar;
		if (_0024yOA(battleActorChar) && _0024YOA(_1, battleActorChar))
		{
			return battleActorChar;
		}
		if (_0024yOA(_1))
		{
			return _1;
		}
		for (BattleActorChar battleActorChar2 = _1._0024aI(); battleActorChar2 != null; battleActorChar2 = battleActorChar2._0024aI())
		{
			if (_0024yOA(battleActorChar2))
			{
				return battleActorChar2;
			}
		}
		foreach (BattleActorChar item in m_compActorContainer._0024NqC())
		{
			if (_0024yOA(item) && _0024YOA(_1, item))
			{
				return item;
			}
		}
		return null;
	}

	private static bool _0024yOA(BattleActorChar _1)
	{
		if (_1 != null && !_1._0024QbC() && !_1._0024sEC())
		{
			return !_1._0024Ci();
		}
		return false;
	}

	private static bool _0024YOA(BattleActorChar _1, BattleActorChar _1)
	{
		if (_1 == null || _1 == null)
		{
			return false;
		}
		return _0024zOA(_1) == _0024zOA(_1);
	}

	private static BattleActorChar _0024zOA(BattleActorChar _1)
	{
		BattleActorChar battleActorChar = _1;
		for (BattleActorChar battleActorChar2 = battleActorChar?._0024aI(); battleActorChar2 != null; battleActorChar2 = battleActorChar._0024aI())
		{
			battleActorChar = battleActorChar2;
		}
		return battleActorChar;
	}

	private void _0024ZOA(BattleActorChar _1, int _1, int _1, bool _1)
	{
		if (_1 != null)
		{
			bool flag = _0024Ot;
			_0024Ot |= _1;
			BattleActorChar battleActorChar = _0024apA(_1);
			if (_0024ot == null)
			{
				_0024ot = new LingMaiDamageRateInfo(battleActorChar._0024QeC(), _1, _1);
				_0024Nt.Add(_0024ot);
			}
			else if (!flag || _1 > _0024ot.m_finalRate)
			{
				_0024ot.m_baseRate = _1;
				_0024ot.m_finalRate = _1;
			}
		}
	}

	private BattleActorChar _0024apA(BattleActorChar _1)
	{
		BattleActorChar battleActorChar = _1.Master ?? _1;
		BattleActorChar battleActorChar2 = _0024ApA(battleActorChar);
		if (battleActorChar2 != null)
		{
			return battleActorChar2;
		}
		return _0024xOA(battleActorChar);
	}

	private static BattleActorChar _0024ApA(BattleActorChar _1)
	{
		BattleActorChar result = null;
		for (BattleActorChar battleActorChar = _1?._0024aI(); battleActorChar != null; battleActorChar = battleActorChar._0024aI())
		{
			if (battleActorChar._0024Ci())
			{
				result = battleActorChar;
			}
		}
		return result;
	}

	private void _0024bpA(BattleActorChar _1)
	{
		if (_0024ot != null && _1 != null)
		{
			BattleActorChar battleActorChar = _1.Master ?? _1;
			battleActorChar = _0024xOA(battleActorChar);
			_0024ot.m_charId = battleActorChar._0024QeC();
		}
	}

	private void _0024BpA()
	{
		_0024ot = null;
		_0024Ot = false;
	}

	private int _0024cpA(BattleActorChar _1)
	{
		if (_1 == null || !_0024mt)
		{
			return 0;
		}
		int num = _0024IuC(_1);
		return _0024npA(_1, null, null, num, _0024Lt, true, true) - num;
	}

	private bool _0024CpA(BattleActorChar _1)
	{
		if (_1 == null || _1._0024kbC() != BattleTeamType.TeamA)
		{
			return false;
		}
		return _0024nuC(_1);
	}

	public override bool _0024nuC(BattleActorChar _1)
	{
		if (_1 != null)
		{
			return _0024dpA(_1) == _0024Kt;
		}
		return false;
	}

	private ActorSign _0024dpA(BattleActorChar _1)
	{
		if (_1 == null)
		{
			return ActorSign.ActorSign_None;
		}
		if (_1.Master != null)
		{
			return _1.Master._0024gbC();
		}
		return _1._0024gbC();
	}

	private int _0024DpA(BattleActorChar _1, List<SixXuanXuTalismanRateInfo> _1 = null)
	{
		if (_1 == null)
		{
			return 0;
		}
		int num = 0;
		foreach (ActorBufLingMaiGuanZhu item in _1._0024WBC<ActorBufLingMaiGuanZhu>(BufFuncType.BufFuncType_LingMaiGuanZhu))
		{
			if (item != null && item._0024CgC())
			{
				int num2 = item._0024AP();
				num += num2;
				int num3 = _0024TpA(item);
				_0024OpA(_1, num3, num2);
			}
		}
		return num;
	}

	private int _0024epA(BattleActorChar _1)
	{
		return _0024Jt + _0024LpA(_1);
	}

	private void _0024NuC(BattleEvent _1)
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
					foreach (ContextState item in battleActorBase._0024OBC().ContextStateStack)
					{
						ActorSkillBase triggeredSkill = item.TriggeredSkill;
						if (triggeredSkill != null && triggeredSkill._0024boC() == battleActorBase && triggeredSkill._0024AoC() == damageInfo.m_sourceInfo.m_srcParam1)
						{
							if (triggeredSkill._0024qCA())
							{
								_0024tt.set_Item(battleEventOnActorOnHit, item);
							}
							break;
						}
					}
				}
			}
		}
		_0024tvC(_1);
	}

	void IBattleCompFightBase._0024tvC(BattleEvent _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NuC
		this._0024NuC(_1);
	}

	private void _0024EpA(BattleTeamPlayer _1)
	{
		if (_1 != null && _1._0024rHA() == ControllerId.ControllerId_AttackPlayer0)
		{
			_0024fpA();
		}
	}

	private void _0024fpA()
	{
		_0024qPA();
		_0024qpA();
		_0024wpA();
		_0024WpA();
		_0024zpA(TalismanTriggerTimeType.TalismanTriggerTimeType_FormationConfirm, null, null, null);
	}

	public static void _0024FpA(List<int> _1)
	{
	}

	private void _0024gpA(int _1)
	{
		_0024Xt = _0024yt;
		_0024yt = 0;
		_0024Yt = _0024zt;
		_0024zt = 0;
		_0024Zt.Clear();
		_0024ppA(_0024Zt, _0024aT);
		_0024aT.Clear();
		_0024mpA();
		_0024Qt.Clear();
		_0024fT.Clear();
		_0024eT.Clear();
		_0024AT = 0;
		_0024Vt = 0;
		_0024wt = false;
		_0024Wt.Clear();
		_0024GpA();
		_0024cT = null;
		_0024CT = 0;
		_0024dT.Clear();
		_0024DT = false;
		_0024ET.Clear();
		_0024DPA();
	}

	private void _0024GpA()
	{
		_0024bT = 0;
		_0024BT = 0;
		_0024Rt.Clear();
		_0024st.Clear();
		_0024St.Clear();
	}

	private void _0024hpA(BattleActorChar _1, bool _1, bool _1, int _1, int _1)
	{
		if (_1 == null || _1._0024kbC() != BattleTeamType.TeamA)
		{
			return;
		}
		if (_1.Master != null)
		{
			_0024cT = _1.Master._0024ibC();
		}
		else
		{
			_0024cT = _1._0024ibC();
		}
		_0024CT = 0;
		_0024dT.Clear();
		if (_1)
		{
			if (_1)
			{
				_0024zpA(TalismanTriggerTimeType.TalismanTriggerTimeType_AddDamageRate, _1, null, null);
				_0024ZpA(_1, _1);
			}
			_0024zpA(TalismanTriggerTimeType.TalismanTriggerTimeType_BatchActionEnd, _1, null, null, 0, _1);
		}
		_0024bPA();
		_0024Vt = 0;
		_0024wt = false;
		_0024Wt.Clear();
		_0024DT = false;
		_0024AT++;
	}

	private void _0024HpA(DamageInfo _1)
	{
		if (_1 != null)
		{
			_0024DT = true;
		}
	}

	private void _0024ipA(BattleActorChar _1, int _1)
	{
		if (_0024kt && _1 != null && _1._0024kbC() == BattleTeamType.TeamA && _1 > 0)
		{
			_0024ET.Add(_1);
			_0024IpA(_1, _1);
		}
	}

	private void _0024IpA(BattleActorChar _1, int _1)
	{
		for (int i = 0; i < _0024pt.Count; i++)
		{
			ConfigDataTalismanEffectInfo configDataTalismanEffectInfo = _0024pt.get_Item(i);
			foreach (TalismanTriggerTime item in configDataTalismanEffectInfo.TriggerTiming)
			{
				if (item.TriggerTime != TalismanTriggerTimeType.TalismanTriggerTimeType_CastSkillCount || item.P1 <= 0 || !_0024iPA(configDataTalismanEffectInfo, _1, _1, null))
				{
					continue;
				}
				int value = 0;
				_0024fT.TryGetValue(configDataTalismanEffectInfo.ID, out value);
				value++;
				if (value < item.P1)
				{
					_0024fT.set_Item(configDataTalismanEffectInfo.ID, value);
					continue;
				}
				int value2 = 0;
				_0024Qt.TryGetValue(configDataTalismanEffectInfo.ID, out value2);
				if (item.P2 > 0 && value2 >= item.P2)
				{
					_0024fT.set_Item(configDataTalismanEffectInfo.ID, value);
					continue;
				}
				int value3 = 0;
				_0024rt.TryGetValue(configDataTalismanEffectInfo.ID, out value3);
				if (item.P3 > 0 && value3 >= item.P3)
				{
					_0024fT.set_Item(configDataTalismanEffectInfo.ID, value);
					continue;
				}
				value -= item.P1;
				_0024fT.set_Item(configDataTalismanEffectInfo.ID, value);
				_0024aPA(configDataTalismanEffectInfo, _0024Pt.get_Item(i), _1, _1._0024XCC(_1), null, 0, 0, item.P2, item.P3, true);
				_0024Qt.set_Item(configDataTalismanEffectInfo.ID, value2 + 1);
				_0024rt.set_Item(configDataTalismanEffectInfo.ID, value3 + 1);
			}
		}
	}

	private void _0024jpA(BattleActorChar _1, BattleActorChar _1)
	{
		_0024lpA(_1);
		if (_1 != null && _1 != null && _1._0024kbC() == BattleTeamType.TeamA && !BattleTeamTypeRelationship._0024FyA(_1, _1))
		{
			BattleActorChar battleActorChar = _1.Master ?? _1;
			int num = battleActorChar._0024EbC();
			if (_0024bT == num)
			{
				_0024BT++;
			}
			else
			{
				_0024bT = num;
				_0024BT = 1;
			}
			_0024zpA(TalismanTriggerTimeType.TalismanTriggerTimeType_EnemyDead, battleActorChar, null, null);
		}
	}

	private void _0024JpA(BattleActorChar _1, DamageInfo _1, ContextState _1)
	{
		if (_1 == null)
		{
			return;
		}
		bool flag = _0024kpA(_1);
		if (flag)
		{
			_0024KpA(_1);
		}
		if (_1.m_srcActor is BattleActorChar battleActorChar && battleActorChar._0024kbC() == BattleTeamType.TeamA)
		{
			if (flag)
			{
				_0024HpA(_1);
			}
			_0024zpA(TalismanTriggerTimeType.TalismanTriggerTimeType_OnActorOnHit, battleActorChar, null, _1, 0, 0, _1);
		}
	}

	private static bool _0024kpA(DamageInfo _1)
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

	private void _0024KpA(BattleActorChar _1)
	{
		if (_1 != null && _1._0024kbC() == BattleTeamType.TeamA)
		{
			int key = _1._0024EbC();
			int value = 0;
			_0024eT.TryGetValue(key, out value);
			_0024eT.set_Item(key, value + 1);
		}
	}

	private void _0024lpA(BattleActorChar _1)
	{
		if (_1 != null)
		{
			_0024eT.Remove(_1._0024EbC());
		}
	}

	private int _0024LpA(BattleActorChar _1)
	{
		int num = _0024Xt;
		foreach (ConfigDataTalismanEffectInfo item in _0024pt)
		{
			if (!_0024NPA(item))
			{
				num += _0024ePA(item, TalismanBattleEffectType.TalismanBattleEffectType_BaseAddDamageRate, _1, null, null, 0);
			}
		}
		return num;
	}

	private void _0024mpA()
	{
		for (int i = 0; i < _0024pt.Count; i++)
		{
			ConfigDataTalismanEffectInfo configDataTalismanEffectInfo = _0024pt.get_Item(i);
			if (!_0024NPA(configDataTalismanEffectInfo))
			{
				int num = _0024ePA(configDataTalismanEffectInfo, TalismanBattleEffectType.TalismanBattleEffectType_NextTurnInitAddDamageRate, null, null, null, 0);
				if (num != 0)
				{
					_0024Yt += num;
					_0024OpA(_0024Zt, _0024Pt.get_Item(i), num);
				}
			}
		}
	}

	private void _0024MpA()
	{
		_0024Yt = 0;
		_0024Zt.Clear();
	}

	private int _0024npA(BattleActorChar _1, ActorSkillBase _1, DamageInfo _1, int _1, int _1, bool _1, bool _1 = false, List<SixXuanXuTalismanRateInfo> _1 = null, BattleGrid _1 = null, BattleGrid _1 = null, bool _1 = false)
	{
		if (_1 == null)
		{
			return _1;
		}
		if (_0024opA(_1, _1, _1, _1, _1, _1, out var _2, out var _3))
		{
			_0024PpA(_1, _3, _2 - _1);
			return _2;
		}
		int num = _1;
		int num2 = 0;
		num += _0024DpA(_1, _1);
		for (int i = 0; i < _0024pt.Count; i++)
		{
			ConfigDataTalismanEffectInfo configDataTalismanEffectInfo = _0024pt.get_Item(i);
			int num3 = _0024Pt.get_Item(i);
			if (_0024NPA(configDataTalismanEffectInfo) || !_0024HPA(configDataTalismanEffectInfo, _1, _1, _1))
			{
				continue;
			}
			foreach (BattleEffect battleEffect in configDataTalismanEffectInfo.BattleEffectList)
			{
				switch (battleEffect.EffectType)
				{
				case TalismanBattleEffectType.TalismanBattleEffectType_SingleAddDamageRate:
				{
					int num4 = _0024EPA(configDataTalismanEffectInfo, battleEffect, _1, _1, _1, _1, _1, _1);
					if (num4 != 0)
					{
						num += num4;
						_0024OpA(_1, num3, num4);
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
		int num5 = _0024BPA(_1);
		if (num5 != 0)
		{
			num += num5;
			_0024ppA(_1, _0024vt);
			if (_1)
			{
				_0024ppA(_1, _0024Wt, -1);
			}
		}
		if (_0024CT != 0)
		{
			num += _0024CT;
			_0024ppA(_1, _0024dT);
		}
		if (_1 && _0024Yt != 0)
		{
			num += _0024Yt;
			_0024ppA(_1, _0024Zt);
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
			_0024ppA(_1, _0024Tt);
		}
		return num;
	}

	private int _0024NpA(List<SixXuanXuTalismanRateInfo> _1)
	{
		if (_1 == null || _0024Tt.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (SixXuanXuTalismanRateInfo item in _0024Tt)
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

	private bool _0024opA(BattleActorChar _1, ActorSkillBase _1, DamageInfo _1, int _1, BattleGrid _1, BattleGrid _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		for (int i = 0; i < _0024pt.Count; i++)
		{
			ConfigDataTalismanEffectInfo configDataTalismanEffectInfo = _0024pt.get_Item(i);
			if (_0024NPA(configDataTalismanEffectInfo) || !_0024HPA(configDataTalismanEffectInfo, _1, _1, _1))
			{
				continue;
			}
			foreach (BattleEffect battleEffect in configDataTalismanEffectInfo.BattleEffectList)
			{
				if (battleEffect.EffectType == TalismanBattleEffectType.TalismanBattleEffectType_SetDamageRate)
				{
					_1 = _0024EPA(configDataTalismanEffectInfo, battleEffect, _1, _1, _1, _1, _1, _1);
					_1 = _0024Pt.get_Item(i);
					return true;
				}
			}
		}
		return false;
	}

	private static void _0024OpA(List<SixXuanXuTalismanRateInfo> _1, int _1, int _1)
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

	private static void _0024ppA(List<SixXuanXuTalismanRateInfo> _1, List<SixXuanXuTalismanRateInfo> _1, int _1 = 1)
	{
		if (_1 == null || _1 == null)
		{
			return;
		}
		foreach (SixXuanXuTalismanRateInfo item in _1)
		{
			_0024OpA(_1, item.m_talismanId, item.m_modifyDamageRate * _1);
		}
	}

	private static void _0024PpA(List<SixXuanXuTalismanRateInfo> _1, int _1, int _1)
	{
		if (_1 != null)
		{
			_1.Clear();
			_0024OpA(_1, _1, _1);
		}
	}

	private void _0024qpA()
	{
		_0024rt.Clear();
		_0024QpA();
	}

	private void _0024QpA()
	{
		_0024pt.Clear();
		_0024Pt.Clear();
		_0024qt.Clear();
		_0024rpA();
		if (_0024It == null)
		{
			return;
		}
		foreach (int item in _0024It)
		{
			ConfigDataSixXuanXuTalismanInfo configDataSixXuanXuTalismanInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(item);
			if (configDataSixXuanXuTalismanInfo == null)
			{
				DebugUtility._0024pdb("SixXuanXu talisman config not found, talismanId:{0}", item);
			}
			else
			{
				if (configDataSixXuanXuTalismanInfo.BattleEffectIdList == null)
				{
					continue;
				}
				foreach (int battleEffectId in configDataSixXuanXuTalismanInfo.BattleEffectIdList)
				{
					_0024RpA(item, battleEffectId);
				}
			}
		}
	}

	private void _0024rpA()
	{
		if (_0024jt == null || _0024jt.BattleEffectIdList == null)
		{
			return;
		}
		foreach (int battleEffectId in _0024jt.BattleEffectIdList)
		{
			_0024RpA(0, battleEffectId);
		}
	}

	private void _0024RpA(int _1, int _1)
	{
		ConfigDataTalismanEffectInfo configDataTalismanEffectInfo = ConfigDataLoader.Instance.GetConfigDataTalismanEffectInfo(_1);
		if (configDataTalismanEffectInfo == null)
		{
			DebugUtility._0024pdb("SixXuanXu talisman effect config not found, talismanId:{0}, effectId:{1}", _1, _1);
		}
		else if (_0024xpA(configDataTalismanEffectInfo))
		{
			_0024pt.Add(configDataTalismanEffectInfo);
			_0024Pt.Add(_1);
			_0024spA(_1, configDataTalismanEffectInfo);
		}
	}

	private void _0024spA(int _1, ConfigDataTalismanEffectInfo _1)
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
			_0024SpA(_1, item.BuffId);
		}
	}

	private void _0024SpA(int _1, int _1)
	{
		_0024tpA(_1, _1, new HashSet<int>());
	}

	private void _0024tpA(int _1, int _1, HashSet<int> _1)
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
				_0024tpA(_1, funcParam, _1);
			}
			return;
		}
		if (!_0024qt.ContainsKey(_1))
		{
			_0024qt.Add(_1, _1);
		}
		if ((configDataActorBufInfo.FuncType == BufFuncType.BufFuncType_AttachBufImm || configDataActorBufInfo.FuncType == BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkill || configDataActorBufInfo.FuncType == BufFuncType.BufFuncType_AttachBufAfterCastSkill || configDataActorBufInfo.FuncType == BufFuncType.BufFuncType_AttachBufBeforeCastSkill) && configDataActorBufInfo.FuncParams.Count > 3)
		{
			_0024tpA(_1, configDataActorBufInfo.FuncParams.get_Item(3), _1);
		}
	}

	private int _0024TpA(ActorBufBase _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		ActorBufBase actorBufBase = _0024upA(_1);
		if (!_0024qt.TryGetValue(actorBufBase._0024wK(), out var value))
		{
			return 0;
		}
		HashSet<ActorBufBase> hashSet = new HashSet<ActorBufBase>();
		ActorBufBase actorBufBase2 = actorBufBase;
		while (actorBufBase2 != null && hashSet.Add(actorBufBase2))
		{
			ActorBufBase actorBufBase3 = _0024upA(actorBufBase2);
			if (actorBufBase3.SrcType == BufSrcType.BattleAssist)
			{
				if (_0024qt.TryGetValue(actorBufBase3._0024wK(), out var value2) && value2 == value)
				{
					return value;
				}
				return 0;
			}
			actorBufBase2 = actorBufBase3._0024Cl();
		}
		return 0;
	}

	private static ActorBufBase _0024upA(ActorBufBase _1)
	{
		ActorBufBase actorBufBase = _1;
		while (actorBufBase._0024zK() != null)
		{
			actorBufBase = actorBufBase._0024zK();
		}
		return actorBufBase;
	}

	private void _0024UpA(BattleActorChar _1, List<int> _1)
	{
		if (_1 == null || _1 == null)
		{
			return;
		}
		foreach (ActorBufBase item in _1._0024uBC())
		{
			int num = _0024TpA(item);
			if (num > 0 && item._0024CgC())
			{
				_0024VpA(_1, num);
			}
		}
	}

	private void _0024vpA(BattleActorChar _1, List<SixXuanXuTalismanRateInfo> _1)
	{
		if (_1 == null || _1 == null)
		{
			return;
		}
		foreach (ActorBufBase item in _1._0024uBC())
		{
			int num = _0024TpA(item);
			if (num <= 0 || !item._0024CgC())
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

	private static void _0024VpA(List<int> _1, int _1)
	{
		if (_1 != null && _1 > 0 && !_1.Contains(_1))
		{
			_1.Add(_1);
		}
	}

	private void _0024wpA()
	{
		if (_0024jt == null)
		{
			return;
		}
		IBattleCompAssist battleCompAssist = m_owner._0024yyC();
		if (battleCompAssist != null)
		{
			if (_0024jt.AttackBatteAssistId > 0)
			{
				battleCompAssist._0024sXC(BattleCamp.Attack, new List<int> { _0024jt.AttackBatteAssistId }, _1: false);
			}
			if (_0024jt.DefendBatteAssistId > 0)
			{
				battleCompAssist._0024sXC(BattleCamp.Defend, new List<int> { _0024jt.DefendBatteAssistId }, _1: false);
			}
		}
	}

	private void _0024WpA()
	{
		List<int> list = new List<int>();
		foreach (ConfigDataTalismanEffectInfo item in _0024pt)
		{
			if (item.BattleAssistId > 0 && !list.Contains(item.BattleAssistId))
			{
				list.Add(item.BattleAssistId);
			}
		}
		if (list.Count != 0)
		{
			m_owner._0024yyC()?._0024sXC(BattleCamp.Attack, list, _1: false);
		}
	}

	private bool _0024xpA(ConfigDataTalismanEffectInfo _1)
	{
		foreach (TalismanEffectCond talismanEffectCondition in _1.TalismanEffectConditionList)
		{
			switch (talismanEffectCondition.CondType)
			{
			case TalismanEffectConditionType.TalismanEffectConditionType_FormationSameSign:
				if (!_0024XpA(talismanEffectCondition))
				{
					return false;
				}
				break;
			case TalismanEffectConditionType.TalismanEffectConditionType_FormationCareerCount:
				if (!_0024ypA(talismanEffectCondition))
				{
					return false;
				}
				break;
			case TalismanEffectConditionType.TalismanEffectConditionType_FormationCareerTypeCompare:
				if (!_0024YpA(talismanEffectCondition))
				{
					return false;
				}
				break;
			}
		}
		return true;
	}

	private bool _0024XpA(TalismanEffectCond _1)
	{
		List<ConfigDataCharacterInfo> list = _0024pPA();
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

	private bool _0024ypA(TalismanEffectCond _1)
	{
		List<ConfigDataCharacterInfo> list = _0024pPA();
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

	private bool _0024YpA(TalismanEffectCond _1)
	{
		List<ConfigDataCharacterInfo> list = _0024pPA();
		if (list == null || list.Count == 0)
		{
			return false;
		}
		HashSet<CareerType> hashSet = new HashSet<CareerType>();
		foreach (ConfigDataCharacterInfo item in list)
		{
			hashSet.Add(item.Career);
		}
		return PropertyCompare._0024Lf(_1.P1, hashSet.Count, _1.P2);
	}

	private void _0024zpA(TalismanTriggerTimeType _1, BattleActorChar _1, ActorSkillBase _1, DamageInfo _1, int _1 = 0, int _1 = 0, ContextState _1 = null)
	{
		for (int i = 0; i < _0024pt.Count; i++)
		{
			ConfigDataTalismanEffectInfo configDataTalismanEffectInfo = _0024pt.get_Item(i);
			if (_0024oPA(configDataTalismanEffectInfo, _1) && _0024HPA(configDataTalismanEffectInfo, _1, _1, _1))
			{
				_0024aPA(configDataTalismanEffectInfo, _0024Pt.get_Item(i), _1, _1, _1, _1, _1, -1, 0, _1: false, _1);
			}
		}
	}

	private void _0024ZpA(BattleActorChar _1, int _1)
	{
		for (int i = 0; i < _0024pt.Count; i++)
		{
			ConfigDataTalismanEffectInfo configDataTalismanEffectInfo = _0024pt.get_Item(i);
			foreach (TalismanTriggerTime item in configDataTalismanEffectInfo.TriggerTiming)
			{
				if (item.TriggerTime != TalismanTriggerTimeType.TalismanTriggerTimeType_AddDamageRateCount || _1 < item.P1)
				{
					continue;
				}
				int p = item.P2;
				int value = 0;
				_0024Qt.TryGetValue(configDataTalismanEffectInfo.ID, out value);
				if (p <= 0 || value < p)
				{
					int p2 = item.P3;
					int value2 = 0;
					_0024rt.TryGetValue(configDataTalismanEffectInfo.ID, out value2);
					if ((p2 <= 0 || value2 < p2) && _0024HPA(configDataTalismanEffectInfo, _1, null, null))
					{
						_0024aPA(configDataTalismanEffectInfo, _0024Pt.get_Item(i), _1, null, null, _1);
						_0024Qt.set_Item(configDataTalismanEffectInfo.ID, value + 1);
						_0024rt.set_Item(configDataTalismanEffectInfo.ID, value2 + 1);
					}
				}
			}
		}
	}

	private void _0024aPA(ConfigDataTalismanEffectInfo _1, int _1, BattleActorChar _1, ActorSkillBase _1, DamageInfo _1, int _1, int _1 = 0, int _1 = -1, int _1 = 0, bool _1 = false, ContextState _1 = null)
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
					_0024st.TryGetValue(key, out value2);
					if (value2 >= battleEffect.P2)
					{
						break;
					}
					if (_1 != null && _1.TriggeredSkill != null && _1.TriggeredSkill._0024qCA())
					{
						KeyValuePair<KeyValuePair<int, int>, ContextState> item = new KeyValuePair<KeyValuePair<int, int>, ContextState>(key, _1);
						if (!_0024St.Add(item))
						{
							break;
						}
					}
				}
				int num2 = _0024EPA(_1, battleEffect, _1, _1, _1, _1);
				if (battleEffect.P2 > 0)
				{
					_0024st.set_Item(key, value2 + 1);
				}
				_0024Ut += num2;
				_0024Vt += num2;
				if (num2 != 0)
				{
					_0024wt = true;
					_0024OpA(_0024vt, _1, num2);
					_0024OpA(_0024Wt, _1, num2);
				}
				_0024xt = true;
				break;
			}
			case TalismanBattleEffectType.TalismanBattleEffectType_NextTurnBaseAddDamageRate:
				_0024yt += _0024EPA(_1, battleEffect, _1, _1, _1, _1);
				break;
			case TalismanBattleEffectType.TalismanBattleEffectType_NextTurnInitAddDamageRate:
			{
				int num = _0024EPA(_1, battleEffect, _1, _1, _1, _1);
				_0024zt += num;
				_0024OpA(_0024aT, _1, num);
				break;
			}
			case TalismanBattleEffectType.TalismanBattleEffectType_BaseAddDamageRate:
				_0024Xt += _0024EPA(_1, battleEffect, _1, _1, _1, _1);
				break;
			case TalismanBattleEffectType.TalismanBattleEffectType_AttachBuf:
				_0024nPA(_1, battleEffect);
				break;
			case TalismanBattleEffectType.TalismanBattleEffectType_AddDamageCount:
				if ((_1 < 0) ? _0024cPA(_1, battleEffect) : _0024CPA(_1, _1, _1, _1))
				{
					_0024Lt++;
					int value = 0;
					_0024ut.TryGetValue(_1, out value);
					_0024ut.set_Item(_1, value + 1);
				}
				break;
			case TalismanBattleEffectType.TalismanBattleEffectType_InheritModifyDamageRate:
				_0024APA(_1, _1);
				break;
			}
		}
	}

	private void _0024APA(int _1, int _1)
	{
		_0024CT = _1;
		_0024dT.Clear();
		_0024OpA(_0024dT, _1, _1);
	}

	private void _0024bPA()
	{
		if (_0024wt)
		{
			_0024Ut = _0024Vt;
			_0024vt.Clear();
			_0024ppA(_0024vt, _0024Wt);
			_0024xt = false;
		}
		else if (_0024Ut == 0)
		{
			_0024vt.Clear();
			_0024xt = false;
		}
		else if (_0024xt)
		{
			_0024xt = false;
		}
		else
		{
			_0024Ut = 0;
			_0024vt.Clear();
		}
	}

	private int _0024BPA(bool _1)
	{
		if (!_1)
		{
			return _0024Ut;
		}
		return _0024Ut - _0024Vt;
	}

	private bool _0024cPA(ConfigDataTalismanEffectInfo _1, BattleEffect _1)
	{
		int p = _1.P1;
		if (p <= 0)
		{
			return false;
		}
		return _0024CPA(_1, p, 0, _1: false);
	}

	private bool _0024CPA(ConfigDataTalismanEffectInfo _1, int _1, int _1, bool _1)
	{
		if (!_1 && _0024Rt.Contains(_1.ID))
		{
			return false;
		}
		int value = 0;
		_0024Qt.TryGetValue(_1.ID, out value);
		if (_1 > 0 && value >= _1)
		{
			return false;
		}
		int value2 = 0;
		_0024rt.TryGetValue(_1.ID, out value2);
		if (_1 > 0 && value2 >= _1)
		{
			return false;
		}
		if (!_1)
		{
			_0024Rt.Add(_1.ID);
		}
		_0024Qt.set_Item(_1.ID, value + 1);
		return true;
	}

	private void _0024dPA(BattleActorChar _1, bool _1)
	{
		_0024Tt.Clear();
		if (((_1 != null) & _1) && _0024ut.Count > 0)
		{
			int num = _0024epA(_1);
			foreach (KeyValuePair<int, int> item in _0024ut)
			{
				_0024OpA(_0024Tt, item.Key, item.Value * num);
			}
		}
		_0024ut.Clear();
	}

	private void _0024DPA()
	{
		_0024Tt.Clear();
		_0024ut.Clear();
	}

	private int _0024ePA(ConfigDataTalismanEffectInfo _1, TalismanBattleEffectType _1, BattleActorChar _1, ActorSkillBase _1, DamageInfo _1, int _1)
	{
		int num = 0;
		if (!_0024HPA(_1, _1, _1, _1))
		{
			return num;
		}
		foreach (BattleEffect battleEffect in _1.BattleEffectList)
		{
			if (battleEffect.EffectType == _1)
			{
				num += _0024EPA(_1, battleEffect, _1, _1, _1, _1);
			}
		}
		return num;
	}

	private int _0024EPA(ConfigDataTalismanEffectInfo _1, BattleEffect _1, BattleActorChar _1, ActorSkillBase _1, DamageInfo _1, int _1, BattleGrid _1 = null, BattleGrid _1 = null)
	{
		int num = _0024fPA(_1, _1, _1, _1, _1);
		return _1.P1 * num;
	}

	private int _0024fPA(ConfigDataTalismanEffectInfo _1, BattleActorChar _1, DamageInfo _1, BattleGrid _1, BattleGrid _1)
	{
		int num = 1;
		foreach (BattleEffectCoef item in _1.BattleEffectCoef)
		{
			switch (item.EffectType)
			{
			case TalismanBattleEffectCoefType.TalismanBattleEffectCoefType_FormationCareer:
				num *= _0024GPA(item);
				break;
			case TalismanBattleEffectCoefType.TalismanBattleEffectCoefType_TargetDistance:
				num *= _0024hPA(item, _1, _1, _1, _1);
				break;
			case TalismanBattleEffectCoefType.TalismanBattleEffectCoefType_ActorTakeDamageCount:
				num *= _0024FPA(item, _1);
				break;
			case TalismanBattleEffectCoefType.TalismanBattleEffectCoefType_NearbyActorCount:
				num *= _0024gPA(item, _1);
				break;
			}
		}
		return num;
	}

	private int _0024FPA(BattleEffectCoef _1, BattleActorChar _1)
	{
		if (_1 == null || _1.P1 <= 0)
		{
			return 0;
		}
		int value = 0;
		_0024eT.TryGetValue(_1._0024EbC(), out value);
		if (value <= _1.P1)
		{
			return value;
		}
		return _1.P1;
	}

	private int _0024gPA(BattleEffectCoef _1, BattleActorChar _1)
	{
		if (_1 == null || _1.P2 <= 0)
		{
			return 0;
		}
		int num;
		switch (_1.P1)
		{
		case 1:
			num = _1._0024bBC(_1.P2);
			break;
		case 2:
			num = _1._0024BBC(_1.P2);
			break;
		case 3:
			num = _1._0024bBC(_1.P2) + _1._0024BBC(_1.P2);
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

	private int _0024GPA(BattleEffectCoef _1)
	{
		List<ConfigDataCharacterInfo> list = _0024pPA();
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

	private int _0024hPA(BattleEffectCoef _1, BattleActorChar _1, DamageInfo _1, BattleGrid _1, BattleGrid _1)
	{
		if (_1 == null || _1.P1 <= 0)
		{
			return 0;
		}
		Grid2D grid2D = _1._0024pbC();
		BattleActorChar battleActorChar = ((_1 != null) ? (_1.m_destActor as BattleActorChar) : null);
		int num;
		if (battleActorChar != null)
		{
			num = Grid2D._0024YEb(grid2D, battleActorChar._0024pbC());
		}
		else
		{
			bool flag = false;
			num = 0;
			if (_1 != null)
			{
				num = Grid2D._0024YEb(grid2D, _1._0024dH());
				flag = true;
			}
			if (_1 != null)
			{
				int num2 = Grid2D._0024YEb(grid2D, _1._0024dH());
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

	private bool _0024HPA(ConfigDataTalismanEffectInfo _1, BattleActorChar _1, ActorSkillBase _1, DamageInfo _1)
	{
		int num = _1?._0024AoC() ?? 0;
		return _0024iPA(_1, _1, num, _1);
	}

	private bool _0024iPA(ConfigDataTalismanEffectInfo _1, BattleActorChar _1, int _1, DamageInfo _1)
	{
		foreach (BattleEffectCond battleEffectCondition in _1.BattleEffectConditionList)
		{
			if (!_0024IPA(battleEffectCondition, _1, _0024ET, _1, _1))
			{
				return false;
			}
		}
		return true;
	}

	private bool _0024IPA(BattleEffectCond _1, BattleActorChar _1, List<int> _1, int _1, DamageInfo _1)
	{
		int num = _0024AT + 1;
		switch (_1.CondType)
		{
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_Career:
			if (_1 != null)
			{
				return _1._0024ibC() == (CareerType)_1.P1;
			}
			return false;
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_ActionGreatAndEqual:
			return num >= _1.P1;
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_ActionCompare:
			return PropertyCompare._0024Lf(_1.P1, num, _1.P2);
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_BattleTurnCompare:
			return PropertyCompare._0024Lf(_1.P1, _0024gUC() + 1, _1.P2);
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_BufIsActive:
			return _0024mPA(_1, _1.P1);
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_LastAction:
			return _0024MPA(_1);
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_PreActionCareer:
			if (_0024cT.HasValue)
			{
				return _0024cT.Value == (CareerType)_1.P1;
			}
			return false;
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_DamageFlag:
			if (_1 != null)
			{
				return (_1.m_damageFlag & _1.P1) != 0;
			}
			return false;
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_MoveDistanceGreatAndEqual:
			return _0024lPA(_1) >= _1.P1;
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_FirstAction:
			return num == 1;
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_IsAngerSkill:
			return _0024jPA(_1, _1);
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_OneActionKillCount:
			return PropertyCompare._0024Lf(_1.P2, _0024BT, _1.P1);
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_OddAction:
			return num % 2 == 1;
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_EvenAction:
			return num % 2 == 0;
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_NoDamage:
			return !_0024DT;
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_IsSkillGroup:
			return _0024kPA(_1, _1, (SkillGroup)_1.P1);
		default:
			return true;
		}
	}

	private bool _0024jPA(List<int> _1, int _1)
	{
		if (_1 > 0)
		{
			return _0024JPA(_1);
		}
		if (_1 != null)
		{
			foreach (int item in _1)
			{
				if (_0024JPA(item))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool _0024JPA(int _1)
	{
		ConfigDataSkillInfo configDataSkillInfo = ((_1 > 0) ? ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1) : null);
		if (configDataSkillInfo != null)
		{
			return configDataSkillInfo.AngerSlot > 0;
		}
		return false;
	}

	private bool _0024kPA(List<int> _1, int _1, SkillGroup _1)
	{
		if (_1 > 0)
		{
			return _0024KPA(_1, _1);
		}
		if (_1 != null)
		{
			foreach (int item in _1)
			{
				if (_0024KPA(item, _1))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool _0024KPA(int _1, SkillGroup _1)
	{
		ConfigDataSkillInfo configDataSkillInfo = ((_1 > 0) ? ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1) : null);
		if (configDataSkillInfo == null)
		{
			return false;
		}
		return ConfigDataLoader.Instance.GetConfigDataSkillGroupSet(configDataSkillInfo.SkillGroupSet)?.SkillGroupList.ContainsForSkillGroup(_1) ?? false;
	}

	private int _0024lPA(BattleActorChar _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		FightCtx fightCtx = _0024oUC();
		bool flag = fightCtx != null && (_1._0024LbC() || _1._0024mbC()) && fightCtx.CurStage == BattleActionStage.PostActionExec;
		if ((fightCtx == null || fightCtx.ActiveSkill == null) | flag)
		{
			BattleGrid battleGrid = _1._0024XbC();
			BattleGrid battleGrid2 = _1._0024WbC();
			if (battleGrid == null || battleGrid2 == null)
			{
				return 0;
			}
			return Grid2D._0024YEb(battleGrid._0024dH(), battleGrid2._0024dH());
		}
		MovePassThroughInfo movePassThroughInfo = _0024OUC();
		if (movePassThroughInfo == null || movePassThroughInfo.m_actorId != _1._0024EbC() || movePassThroughInfo.m_path.Count == 0)
		{
			return 0;
		}
		return movePassThroughInfo.m_path.Count - 1;
	}

	private bool _0024LPA(BattleActorChar _1)
	{
		foreach (ConfigDataTalismanEffectInfo item in _0024pt)
		{
			if (!_0024oPA(item, TalismanTriggerTimeType.TalismanTriggerTimeType_BeforeAddDamageRate) || !_0024HPA(item, _1, null, null))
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

	private bool _0024mPA(BattleActorChar _1, int _1)
	{
		if (_1 == null || _1 <= 0)
		{
			return false;
		}
		return _1._0024QBC(_1)?._0024CgC() ?? false;
	}

	private bool _0024MPA(BattleActorChar _1)
	{
		BattleTeamBase battleTeamBase = ((_1 != null) ? _1._0024KbC() : _0024OPA());
		if (battleTeamBase == null)
		{
			return false;
		}
		foreach (BattleActorBase item in battleTeamBase._0024MHA())
		{
			if (item is BattleActorChar battleActorChar && battleActorChar != _1 && !battleActorChar._0024QbC() && battleActorChar._0024LbC())
			{
				return false;
			}
		}
		return true;
	}

	private void _0024nPA(BattleActorChar _1, BattleEffect _1)
	{
		if (_1 == null || _1.P1 <= 0)
		{
			return;
		}
		if (_1.TargetType == 1)
		{
			foreach (BattleActorBase item in _1._0024KbC()._0024MHA())
			{
				item?._0024jcC(_1.P1, 1, -1, BufSrcType.BuffApply, _1, null, null, null);
			}
			return;
		}
		_1._0024jcC(_1.P1, 1, -1, BufSrcType.BuffApply, _1, null, null, null);
	}

	private bool _0024NPA(ConfigDataTalismanEffectInfo _1)
	{
		if (_1.TriggerTiming != null)
		{
			return _1.TriggerTiming.Count > 0;
		}
		return false;
	}

	private bool _0024oPA(ConfigDataTalismanEffectInfo _1, TalismanTriggerTimeType _1)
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

	private BattleTeamBase _0024OPA()
	{
		if (!(m_owner is BattleBase battleBase))
		{
			return null;
		}
		return battleBase._0024IqC(ControllerId.ControllerId_AttackPlayer0);
	}

	private List<ConfigDataCharacterInfo> _0024pPA()
	{
		List<ConfigDataCharacterInfo> list = new List<ConfigDataCharacterInfo>();
		if (m_compFormationSetup == null)
		{
			return null;
		}
		List<int> list2 = m_compFormationSetup._0024qSC(ControllerId.ControllerId_AttackPlayer0);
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

	private void _0024ouC(BattleActorChar _1)
	{
		_0024rUC(_1);
		_0024PPA(_1);
	}

	void IBattleCompFightBase._0024rUC(BattleActorChar _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ouC
		this._0024ouC(_1);
	}

	private void _0024PPA(BattleActorChar _1)
	{
		if (_1 == null || _1._0024kbC() != BattleTeamType.TeamA)
		{
			return;
		}
		BattleActorChar battleActorChar = _0024xOA(_1);
		if (_0024WOA(_1, battleActorChar))
		{
			return;
		}
		_0024oUC().SkillMoveDistanceByActor.TryGetValue(_1._0024EbC(), out var value);
		int num = _1._0024GEC() + value;
		bool flag = false;
		foreach (TalismanTaskRuntimeInfo item in _0024FT)
		{
			if (item.m_taskInfo != null && item.m_taskInfo.TaskType == TalismanTaskType.TalismanTaskType_ActorMoveDistanceCount)
			{
				flag |= _0024wPA(item, _1, num);
			}
		}
		if (flag)
		{
			_0024ZPA();
		}
	}

	private void _0024qPA()
	{
		_0024FT.Clear();
		if (_0024It == null)
		{
			return;
		}
		for (int i = 0; i < _0024It.Count; i++)
		{
			int num = _0024It.get_Item(i);
			TalismanTaskRuntimeInfo talismanTaskRuntimeInfo = new TalismanTaskRuntimeInfo
			{
				m_slotIndex = i,
				m_originalTalismanId = num
			};
			if (_0024QPA(talismanTaskRuntimeInfo, num))
			{
				_0024FT.Add(talismanTaskRuntimeInfo);
			}
		}
		DebugUtility._0024Odb("SixXuanXu talisman task init, taskCount:{0}", _0024FT.Count);
	}

	private bool _0024QPA(TalismanTaskRuntimeInfo _1, int _1)
	{
		if (_1 == null)
		{
			return false;
		}
		_1._0024AqA();
		_1.m_currentTalismanId = _1;
		ConfigDataSixXuanXuTalismanInfo configDataSixXuanXuTalismanInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(_1);
		if (configDataSixXuanXuTalismanInfo == null || configDataSixXuanXuTalismanInfo.TaskId <= 0)
		{
			return false;
		}
		ConfigDataSixXuanXuTalismanTaskInfo configDataSixXuanXuTalismanTaskInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanTaskInfo(configDataSixXuanXuTalismanInfo.TaskId);
		if (!_0024rPA(configDataSixXuanXuTalismanInfo, configDataSixXuanXuTalismanTaskInfo))
		{
			return false;
		}
		_1.m_taskInfo = configDataSixXuanXuTalismanTaskInfo;
		_1.m_deriveTalismanId = configDataSixXuanXuTalismanInfo.DeriveTalisman;
		return true;
	}

	private bool _0024rPA(ConfigDataSixXuanXuTalismanInfo _1, ConfigDataSixXuanXuTalismanTaskInfo _1)
	{
		if (_1 == null || _1 == null || _1.TaskType == TalismanTaskType.TalismanTaskType_Unknow || _1.ProgressScope == TalismanTaskProgressScope.TalismanTaskProgressScope_Unknow || !_0024RPA(_1) || _1.DeriveTalisman <= 0 || _1.DeriveTalisman == _1.ID)
		{
			DebugUtility._0024pdb("SixXuanXu talisman task config invalid, talismanId:{0}, taskId:{1}", _1?.ID ?? 0, _1?.ID ?? 0);
			return false;
		}
		ConfigDataSixXuanXuTalismanInfo configDataSixXuanXuTalismanInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(_1.DeriveTalisman);
		if (configDataSixXuanXuTalismanInfo == null || !configDataSixXuanXuTalismanInfo.IsDeriveTalisman)
		{
			DebugUtility._0024pdb("SixXuanXu talisman task target invalid, talismanId:{0}, taskId:{1}, deriveTalismanId:{2}", _1.ID, _1.ID, _1.DeriveTalisman);
			return false;
		}
		return true;
	}

	private bool _0024RPA(ConfigDataSixXuanXuTalismanTaskInfo _1)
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
			if (_1.Params.Count >= 2 && _0024sPA(_1.Params.get_Item(0)))
			{
				return _1.Params.get_Item(1) >= 0;
			}
			return false;
		case TalismanTaskType.TalismanTaskType_CastSkillGroupCount:
		{
			if (_1.Params.Count < 3 || _1.Params.get_Item(0) <= 0 || !_0024sPA(_1.Params.get_Item(1)) || _1.Params.get_Item(2) < 0)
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
			if (_1.Params.Count >= 2 && _0024sPA(_1.Params.get_Item(0)))
			{
				return _1.Params.get_Item(1) >= 0;
			}
			return false;
		default:
			return false;
		}
	}

	private static bool _0024sPA(int _1)
	{
		if (_1 >= 0)
		{
			return _1 <= 4;
		}
		return false;
	}

	private void _0024SPA(int _1)
	{
		bool flag = false;
		foreach (TalismanTaskRuntimeInfo item in _0024FT)
		{
			if (item.m_restoreTalismanId > 0)
			{
				int restoreTalismanId = item.m_restoreTalismanId;
				if (_0024YPA(item, restoreTalismanId))
				{
					item.m_isCompleted = false;
					item.m_restoreTalismanId = 0;
					_0024QPA(item, restoreTalismanId);
					flag = true;
					DebugUtility._0024Odb("SixXuanXu talisman task restore, turn:{0}, talismanId:{1}, taskId:{2}", _1, restoreTalismanId, (item.m_taskInfo != null) ? item.m_taskInfo.ID : 0);
				}
			}
		}
		if (flag)
		{
			_0024ZPA();
		}
		_0024zPA(TalismanTaskProgressScope.TalismanTaskProgressScope_OneAction);
		_0024zPA(TalismanTaskProgressScope.TalismanTaskProgressScope_BattleTurn);
	}

	private void _0024tPA(BattleActorChar _1, BattleActorChar _1)
	{
		if (_1 != null && _1 != null && _1._0024kbC() == BattleTeamType.TeamA && !BattleTeamTypeRelationship._0024FyA(_1, _1))
		{
			_0024WPA(TalismanTaskType.TalismanTaskType_KillCount, 1);
		}
	}

	private void _0024TPA(BattleActorChar _1)
	{
		if (_1 != null && _1._0024kbC() == BattleTeamType.TeamA)
		{
			_0024WPA(TalismanTaskType.TalismanTaskType_LingMaiIncreaseCount, 1);
		}
	}

	private void _0024uPA(BattleActorChar _1, int _1)
	{
		if (_1 == null || _1._0024kbC() != BattleTeamType.TeamA || _1 <= 0)
		{
			return;
		}
		bool flag = false;
		foreach (TalismanTaskRuntimeInfo item in _0024FT)
		{
			ConfigDataSixXuanXuTalismanTaskInfo taskInfo = item.m_taskInfo;
			if (taskInfo != null && taskInfo.TaskType == TalismanTaskType.TalismanTaskType_CastSkillGroupCount && _0024UPA(_1, taskInfo.Params.get_Item(0)))
			{
				int progress = item.m_progress;
				item.m_progress++;
				int num = taskInfo.Params.get_Item(1);
				int num2 = taskInfo.Params.get_Item(2);
				DebugUtility._0024Odb("SixXuanXu talisman task progress, taskId:{0}, talismanId:{1}, progress:{2}, compare:{3}, target:{4}", taskInfo.ID, item.m_currentTalismanId, item.m_progress, num, num2);
				bool flag2 = PropertyCompare._0024Lf(num, item.m_progress, num2);
				flag |= _0024xPA(item, progress, flag2);
			}
		}
		if (flag)
		{
			_0024ZPA();
		}
	}

	private bool _0024UPA(int _1, int _1)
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

	private void _0024vPA(BattleActorChar _1, int _1)
	{
		if (_1 == null || _1._0024kbC() != BattleTeamType.TeamA)
		{
			return;
		}
		bool flag = false;
		foreach (TalismanTaskRuntimeInfo item in _0024FT)
		{
			ConfigDataSixXuanXuTalismanTaskInfo taskInfo = item.m_taskInfo;
			if (taskInfo != null && taskInfo.TaskType == TalismanTaskType.TalismanTaskType_LingMaiGuanZhuCompare)
			{
				int progress = item.m_progress;
				item.m_progress = _1;
				int num = taskInfo.Params.get_Item(0);
				int num2 = taskInfo.Params.get_Item(1);
				int num3 = num2;
				DebugUtility._0024Odb("SixXuanXu talisman task progress, taskId:{0}, talismanId:{1}, rate:{2}, compare:{3}, target:{4}", taskInfo.ID, item.m_currentTalismanId, _1, num, num2);
				bool flag2 = PropertyCompare._0024Lf(num, _1, num3);
				flag |= _0024xPA(item, progress, flag2);
			}
		}
		if (flag)
		{
			_0024ZPA();
		}
	}

	private void _0024VPA(BattleActorChar _1)
	{
		if (_1 == null || _1._0024kbC() != BattleTeamType.TeamA)
		{
			return;
		}
		BattleActorChar battleActorChar = _0024xOA(_1);
		if (_0024WOA(_1, battleActorChar))
		{
			return;
		}
		int num = _1._0024IEC();
		bool flag = false;
		foreach (TalismanTaskRuntimeInfo item in _0024FT)
		{
			ConfigDataSixXuanXuTalismanTaskInfo taskInfo = item.m_taskInfo;
			if (taskInfo != null && taskInfo.TaskType == TalismanTaskType.TalismanTaskType_ActorActionEndWithoutMoveCount && num <= 0)
			{
				int progress = item.m_progress;
				item.m_progress++;
				DebugUtility._0024Odb("SixXuanXu talisman task progress, taskId:{0}, talismanId:{1}, progress:{2}/{3}", taskInfo.ID, item.m_currentTalismanId, item.m_progress, taskInfo.Params.get_Item(0));
				bool flag2 = item.m_progress >= taskInfo.Params.get_Item(0);
				flag |= _0024xPA(item, progress, flag2);
			}
		}
		if (flag)
		{
			_0024ZPA();
		}
		BattleTeamBase battleTeamBase = _1._0024KbC();
		if (battleTeamBase == null || !battleTeamBase._0024oHA())
		{
			_0024zPA(TalismanTaskProgressScope.TalismanTaskProgressScope_OneAction);
		}
	}

	private bool _0024wPA(TalismanTaskRuntimeInfo _1, BattleActorChar _1, int _1)
	{
		if (_1 == null || _1.m_taskInfo == null || _1 == null || _1 < 0)
		{
			return false;
		}
		int progress = _1.m_progress;
		int num = _1._0024EbC();
		int value = 0;
		_1.m_actorProgress.TryGetValue(num, out value);
		value += _1;
		_1.m_actorProgress.set_Item(num, value);
		_1.m_progress = Math.Max(_1.m_progress, value);
		ConfigDataSixXuanXuTalismanTaskInfo taskInfo = _1.m_taskInfo;
		int num2 = taskInfo.Params.get_Item(0);
		int num3 = taskInfo.Params.get_Item(1);
		DebugUtility._0024Odb("SixXuanXu talisman task progress, taskId:{0}, talismanId:{1}, actorId:{2}, distance:{3}, compare:{4}, target:{5}", taskInfo.ID, _1.m_currentTalismanId, num, value, num2, num3);
		bool flag = PropertyCompare._0024Lf(num2, value, num3);
		return _0024xPA(_1, progress, flag);
	}

	private void _0024WPA(TalismanTaskType _1, int _1)
	{
		if (_1 <= 0)
		{
			return;
		}
		bool flag = false;
		foreach (TalismanTaskRuntimeInfo item in _0024FT)
		{
			ConfigDataSixXuanXuTalismanTaskInfo taskInfo = item.m_taskInfo;
			if (taskInfo != null && taskInfo.TaskType == _1)
			{
				int num = taskInfo.Params.get_Item(0);
				int progress = item.m_progress;
				item.m_progress = Math.Min(num, item.m_progress + _1);
				DebugUtility._0024Odb("SixXuanXu talisman task progress, taskId:{0}, talismanId:{1}, progress:{2}/{3}", taskInfo.ID, item.m_currentTalismanId, item.m_progress, num);
				bool flag2 = item.m_progress >= num;
				flag |= _0024xPA(item, progress, flag2);
			}
		}
		if (flag)
		{
			_0024ZPA();
		}
	}

	private bool _0024xPA(TalismanTaskRuntimeInfo _1, int _1, bool _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 && _0024yPA(_1))
		{
			return true;
		}
		if (_1 != _1.m_progress)
		{
			_0024XPA(_1, _1: false);
		}
		return false;
	}

	private void _0024XPA(TalismanTaskRuntimeInfo _1, bool _1)
	{
		if (_1 != null)
		{
			m_compProcessQueue._0024kAb(_1.m_originalTalismanId, _1.m_progress, _1);
		}
	}

	public override int _0024OuC(int _1)
	{
		bool _2;
		return _0024puC(_1, out _2);
	}

	public override int _0024puC(int _1, out bool _1)
	{
		_1 = false;
		foreach (TalismanTaskRuntimeInfo item in _0024FT)
		{
			if (item.m_originalTalismanId == _1 || item.m_currentTalismanId == _1)
			{
				_1 = item.m_isCompleted;
				return item.m_progress;
			}
		}
		return 0;
	}

	private bool _0024yPA(TalismanTaskRuntimeInfo _1)
	{
		if (_1 == null || _1.m_taskInfo == null || _1.m_deriveTalismanId <= 0)
		{
			return false;
		}
		int currentTalismanId = _1.m_currentTalismanId;
		int deriveTalismanId = _1.m_deriveTalismanId;
		ConfigDataSixXuanXuTalismanTaskInfo taskInfo = _1.m_taskInfo;
		if (!_0024YPA(_1, deriveTalismanId))
		{
			return false;
		}
		if (taskInfo.RestoreTiming == TalismanTaskRestoreTiming.TalismanTaskRestoreTiming_NextBattleTurnStart && _1.m_restoreTalismanId <= 0)
		{
			_1.m_restoreTalismanId = currentTalismanId;
		}
		_1.m_isCompleted = true;
		_0024XPA(_1, _1: true);
		_0024QPA(_1, deriveTalismanId);
		DebugUtility._0024Odb("SixXuanXu talisman task complete, taskId:{0}, talismanId:{1}, deriveTalismanId:{2}, nextTaskId:{3}", taskInfo.ID, currentTalismanId, deriveTalismanId, (_1.m_taskInfo != null) ? _1.m_taskInfo.ID : 0);
		return true;
	}

	private bool _0024YPA(TalismanTaskRuntimeInfo _1, int _1)
	{
		if (_1 == null || _0024It == null || _1.m_slotIndex < 0 || _1.m_slotIndex >= _0024It.Count || _1 <= 0)
		{
			return false;
		}
		_0024It.set_Item(_1.m_slotIndex, _1);
		return true;
	}

	private void _0024zPA(TalismanTaskProgressScope _1)
	{
		foreach (TalismanTaskRuntimeInfo item in _0024FT)
		{
			if (item.m_taskInfo != null && item.m_taskInfo.ProgressScope == _1)
			{
				int progress = item.m_progress;
				item._0024bqA();
				if (progress != item.m_progress)
				{
					_0024XPA(item, _1: false);
				}
			}
		}
	}

	private void _0024ZPA()
	{
		HashSet<int> hashSet = _0024aqA();
		_0024QpA();
		HashSet<int> hashSet2 = _0024aqA();
		IBattleCompAssist battleCompAssist = m_owner._0024yyC();
		BattleTeamBase battleTeamBase = _0024OPA();
		if (battleCompAssist == null || battleTeamBase == null)
		{
			return;
		}
		foreach (int item in hashSet)
		{
			if (!hashSet2.Contains(item))
			{
				battleCompAssist._0024tXC(battleTeamBase, item);
			}
		}
		foreach (int item2 in hashSet2)
		{
			if (!hashSet.Contains(item2))
			{
				battleCompAssist._0024SXC(battleTeamBase, item2);
			}
		}
	}

	private HashSet<int> _0024aqA()
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (ConfigDataTalismanEffectInfo item in _0024pt)
		{
			if (item != null && item.BattleAssistId > 0)
			{
				hashSet.Add(item.BattleAssistId);
			}
		}
		return hashSet;
	}
}
