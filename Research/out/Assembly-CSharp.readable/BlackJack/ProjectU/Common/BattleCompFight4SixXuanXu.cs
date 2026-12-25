using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class BattleCompFight4SixXuanXu : BattleCompFight4PVE, IBattleCompFightLingMaiGuanZhu, IBattleCompFightBase, IBattleCompBase, IBattleFightBase, IBattleEventProcessor
{
	private sealed class TalismanGenderDamageRate
	{
		public ActorGender Gender;

		public int Rate;

		public int TalismanId;
	}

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

		public void _0024wqA()
		{
			m_taskInfo = null;
			m_deriveTalismanId = 0;
			_0024WqA();
		}

		public void _0024WqA()
		{
			m_progress = 0;
			m_actorProgress.Clear();
		}
	}

	private const int _0024Vt = 10000;

	private readonly int _0024wt;

	private readonly int _0024Wt;

	private readonly List<int> _0024xt;

	private ConfigDataSixXuanXuMutationInfo _0024Xt;

	private int _0024yt;

	private bool _0024Yt;

	private readonly List<ActorSign> _0024zt = new List<ActorSign>();

	private int _0024Zt = 10000;

	private int _0024aT;

	private bool _0024AT;

	private bool _0024bT;

	private IBattleCompStat _0024BT;

	private readonly List<LingMaiDamageRateInfo> _0024cT = new List<LingMaiDamageRateInfo>();

	private LingMaiDamageRateInfo _0024CT;

	private bool _0024dT;

	private readonly Dictionary<KeyValuePair<int, int>, TalismanGenderDamageRate> _0024DT = new Dictionary<KeyValuePair<int, int>, TalismanGenderDamageRate>();

	private readonly List<ConfigDataTalismanEffectInfo> _0024eT = new List<ConfigDataTalismanEffectInfo>();

	private readonly List<int> _0024ET = new List<int>();

	private readonly Dictionary<int, int> _0024fT = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _0024FT = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _0024gT = new Dictionary<int, int>();

	private readonly HashSet<int> _0024GT = new HashSet<int>();

	private readonly Dictionary<KeyValuePair<int, int>, int> _0024hT = new Dictionary<KeyValuePair<int, int>, int>();

	private readonly HashSet<KeyValuePair<KeyValuePair<int, int>, ContextState>> _0024HT = new HashSet<KeyValuePair<KeyValuePair<int, int>, ContextState>>();

	private readonly Dictionary<BattleEventOnActorOnHit, ContextState> _0024iT = new Dictionary<BattleEventOnActorOnHit, ContextState>();

	private readonly List<SixXuanXuTalismanRateInfo> _0024IT = new List<SixXuanXuTalismanRateInfo>();

	private readonly Dictionary<int, int> _0024jT = new Dictionary<int, int>();

	private int _0024JT;

	private readonly List<SixXuanXuTalismanRateInfo> _0024kT = new List<SixXuanXuTalismanRateInfo>();

	private int _0024KT;

	private bool _0024lT;

	private readonly List<SixXuanXuTalismanRateInfo> _0024LT = new List<SixXuanXuTalismanRateInfo>();

	private bool _0024mT;

	private int _0024MT;

	private int _0024nT;

	private int _0024NT;

	private int _0024oT;

	private readonly List<SixXuanXuTalismanRateInfo> _0024OT = new List<SixXuanXuTalismanRateInfo>();

	private readonly List<SixXuanXuTalismanRateInfo> _0024pT = new List<SixXuanXuTalismanRateInfo>();

	private int _0024PT;

	private int _0024ju;

	private readonly Dictionary<int, KeyValuePair<BattleActorChar, int>> _0024Lnb = new Dictionary<int, KeyValuePair<BattleActorChar, int>>();

	private readonly Dictionary<BattleActorChar, int> _0024Ju = new Dictionary<BattleActorChar, int>();

	private int _0024qT;

	private int _0024QT;

	private CareerType? _0024rT;

	private int _0024RT;

	private readonly List<SixXuanXuTalismanRateInfo> _0024sT = new List<SixXuanXuTalismanRateInfo>();

	private bool _0024ST;

	private readonly Dictionary<int, int> _0024tT = new Dictionary<int, int>();

	private readonly List<int> _0024TT = new List<int>();

	private readonly Dictionary<int, int> _0024uT = new Dictionary<int, int>();

	private readonly List<TalismanTaskRuntimeInfo> _0024UT = new List<TalismanTaskRuntimeInfo>();

	public BattleCompFight4SixXuanXu(IBattleCompOwner p1, uint p2, int p3, int p4, List<int> p5)
		: base(p1, p2)
	{
		_0024wt = p3;
		_0024Wt = p4;
		_0024xt = ((p5 != null) ? new List<int>(p5) : null);
	}

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		_0024BT = m_owner._0024Bed();
		_0024npA();
		_0024NpA();
		return true;
	}

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		m_owner._0024yDd()._0024FCd((BattleTeamPlayer p1) =>
		{
			if (p1 != null && p1._0024CiA() == ControllerId.ControllerId_AttackPlayer0)
			{
				_0024ZpA();
			}
		});
		return true;
	}

	public override void _0024JVC()
	{
		_0024iT.Clear();
		m_owner._0024yDd()._0024gCd((BattleTeamPlayer p1) =>
		{
			if (p1 != null && p1._0024CiA() == ControllerId.ControllerId_AttackPlayer0)
			{
				_0024ZpA();
			}
		});
		base._0024JVC();
	}

	public override void _0024lVC(BattleEvent p1)
	{
		base._0024lVC(p1);
		switch (p1._0024bzA())
		{
		case BattleEventType.BattleEventType_OnBattleTurnStart:
			if (p1 is BattleEventOnBattleTurnStart battleEventOnBattleTurnStart)
			{
				_0024opA(battleEventOnBattleTurnStart.Turn);
			}
			break;
		case BattleEventType.BattleEventType_UseSkill:
			if (p1 is BattleEventOnActorUseSkill battleEventOnActorUseSkill)
			{
				_0024CPA(battleEventOnActorUseSkill.Actor, battleEventOnActorUseSkill.SkillId);
				_0024PqA(battleEventOnActorUseSkill.Actor, battleEventOnActorUseSkill.SkillId);
			}
			break;
		case BattleEventType.BattleEventType_OnActorActionEnd:
			if (p1 is BattleEventOnActorActionEnd battleEventOnActorActionEnd)
			{
				_0024OpA(battleEventOnActorActionEnd.Actor);
				_0024rqA(battleEventOnActorActionEnd.Actor);
			}
			break;
		case BattleEventType.BattleEventType_OnActorDie:
			if (p1 is BattleEventOnActorDie battleEventOnActorDie)
			{
				_0024DPA(battleEventOnActorDie.DeadActor, battleEventOnActorDie.AttackActor);
				_0024OqA(battleEventOnActorDie.DeadActor, battleEventOnActorDie.AttackActor);
			}
			break;
		case BattleEventType.BattleEventType_OnActorOnHit:
			if (p1 is BattleEventOnActorOnHit battleEventOnActorOnHit)
			{
				_0024iT.TryGetValue(battleEventOnActorOnHit, out var value);
				_0024iT.Remove(battleEventOnActorOnHit);
				_0024ePA(battleEventOnActorOnHit.Actor, battleEventOnActorOnHit.DamageInfo, value);
				_0024kKB(battleEventOnActorOnHit.DamageInfo);
			}
			break;
		}
	}

	public override void _0024lZC(BattleActorChar p1, ActorSkillBase p2, DamageInfo p3, bool p4, bool p5)
	{
		if (!_0024Yt || !p4 || p3 == null || p3.m_sourceInfo == null || p3.m_sourceInfo.m_srcType != DamageSourceType.Skill || !_0024xpA(p1))
		{
			return;
		}
		int damage = p3.m_damage;
		int num = _0024LZC(p1);
		List<SixXuanXuTalismanRateInfo> list = (p5 ? null : new List<SixXuanXuTalismanRateInfo>());
		int num2 = _0024MpA(p1, p2, p3, p5, num, list);
		if (!p5)
		{
			int p6 = num - _0024iPA(list);
			_0024PPA(p1, list);
			if (list.Count > 0)
			{
				m_compProcessQueue._0024qbb(list, p6, num2);
			}
			if (_0024BT != null)
			{
				_0024BT._0024cHd(num2);
			}
			_0024upA(p1, num, num2, p4: true);
			_0024QqA(p1, num2);
		}
		if (num2 != 10000)
		{
			Fix64 fix = (Fix64)damage * ((Fix64)num2 / Formula.Fix64_10000);
			p3.m_damage = (int)((!(fix > Fix64.Zero)) ? 1 : ((long)fix));
			DebugUtility._0024VDb("SixXuanXu LingMai damage modify, entryId:{0}, actorId:{1}, skillId:{2}, rate:{3}, damage:{4}->{5}, randomSeed:{6}, lastResult:{7}", _0024wt, p1._0024wgC(), p2?._0024wtC() ?? 0, num2, damage, p3.m_damage, m_compBasicCtx._0024CEC(), m_compBasicCtx._0024AEC());
		}
	}

	public override int _0024LZC(BattleActorChar p1)
	{
		if (!_0024xpA(p1))
		{
			return 10000;
		}
		return _0024Zt;
	}

	public override int _0024mZC(BattleActorChar p1)
	{
		List<int> p2;
		return _0024MZC(p1, out p2);
	}

	public override int _0024MZC(BattleActorChar p1, out List<int> p2)
	{
		return _0024PZC(p1, null, null, p4: true, out p2);
	}

	public override int _0024nZC(BattleActorChar p1, ActorSkillBase p2, BattleGrid p3, BattleGrid p4, out List<int> p5)
	{
		return _0024mpA(p1, p2, null, p4: true, p3, p4, out p5);
	}

	public override int _0024NZC()
	{
		return _0024PT + 1;
	}

	public override int _0024OFd()
	{
		return _0024ju + 1;
	}

	public override List<LingMaiDamageRateInfo> _0024oZC()
	{
		return _0024cT;
	}

	public override List<int> _0024OZC()
	{
		if (_0024xt != null)
		{
			return _0024xt;
		}
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public int _0024pZC(BattleActorChar p1, ActorSkillBase p2, DamageInfo p3, bool p4)
	{
		List<int> p5;
		return _0024PZC(p1, p2, p3, p4, out p5);
	}

	public int _0024PZC(BattleActorChar p1, ActorSkillBase p2, DamageInfo p3, bool p4, out List<int> p5)
	{
		return _0024mpA(p1, p2, p3, p4, null, null, out p5);
	}

	private int _0024mpA(BattleActorChar p1, ActorSkillBase p2, DamageInfo p3, bool p4, BattleGrid p5, BattleGrid p6, out List<int> p7)
	{
		p7 = new List<int>();
		if (!_0024xpA(p1))
		{
			return 10000;
		}
		List<SixXuanXuTalismanRateInfo> list = new List<SixXuanXuTalismanRateInfo>();
		int p8 = _0024LZC(p1);
		int result = _0024MpA(p1, p2, p3, p4, p8, list, p5, p6);
		foreach (SixXuanXuTalismanRateInfo item in list)
		{
			_0024qPA(p7, item.m_talismanId);
		}
		_0024pPA(p1, p7);
		return result;
	}

	private int _0024MpA(BattleActorChar p1, ActorSkillBase p2, DamageInfo p3, bool p4, int p5, List<SixXuanXuTalismanRateInfo> p6 = null, BattleGrid p7 = null, BattleGrid p8 = null)
	{
		return _0024HPA(p1, p2, p3, p5, _0024aT, p4, p7: false, p6, p7, p8, p11: true);
	}

	private void _0024npA()
	{
		if (_0024wt <= 0)
		{
			DebugUtility._0024wDb("SixXuanXu LingMai target sign init fail, invalid entryId:{0}", _0024wt);
			return;
		}
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(_0024wt);
		if (configDataSixXuanXuEntryInfo == null)
		{
			DebugUtility._0024wDb("SixXuanXu LingMai target sign init fail, entry config not found, entryId:{0}", _0024wt);
			return;
		}
		_0024zt.Clear();
		if (configDataSixXuanXuEntryInfo.ActorSignList != null)
		{
			foreach (ActorSign actorSign in configDataSixXuanXuEntryInfo.ActorSignList)
			{
				if (actorSign != ActorSign.ActorSign_Unknow && actorSign != ActorSign.ActorSign_None && !_0024zt.Contains(actorSign))
				{
					_0024zt.Add(actorSign);
				}
			}
		}
		_0024yt = configDataSixXuanXuEntryInfo.BaseAddDamageRate;
		_0024Yt = _0024zt.Count > 0;
		DebugUtility._0024VDb("SixXuanXu LingMai target sign init, entryId:{0}, targetSign:{1}, enable:{2}, baseAddDamageRate:{3}, randomSeed:{4}, lastResult:{5}", _0024wt, string.Join(",", _0024zt), _0024Yt, _0024yt, m_compBasicCtx._0024CEC(), m_compBasicCtx._0024AEC());
	}

	private void _0024NpA()
	{
		if (_0024Wt <= 0)
		{
			DebugUtility._0024wDb("SixXuanXu mutation init fail, invalid levelId:{0}", _0024Wt);
			return;
		}
		ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(_0024Wt);
		if (configDataSixXuanXuLevelInfo == null)
		{
			DebugUtility._0024wDb("SixXuanXu mutation init fail, level config not found, levelId:{0}", _0024Wt);
		}
		else if (configDataSixXuanXuLevelInfo.MutationId > 0)
		{
			_0024Xt = ConfigDataLoader.Instance.GetConfigDataSixXuanXuMutationInfo(configDataSixXuanXuLevelInfo.MutationId);
			if (_0024Xt == null)
			{
				DebugUtility._0024wDb("SixXuanXu mutation init fail, mutation config not found, levelId:{0}, mutationId:{1}", _0024Wt, configDataSixXuanXuLevelInfo.MutationId);
				return;
			}
			DebugUtility._0024VDb("SixXuanXu mutation init, levelId:{0}, mutationId:{1}, attackAssistId:{2}, defendAssistId:{3}, battleEffectCount:{4}", _0024Wt, _0024Xt.ID, _0024Xt.AttackBatteAssistId, _0024Xt.DefendBatteAssistId, (_0024Xt.BattleEffectIdList != null) ? _0024Xt.BattleEffectIdList.Count : 0);
		}
	}

	private void _0024opA(int p1)
	{
		_0024ju = 0;
		_0024Ju.Clear();
		_0024oqA(p1);
		_0024qpA();
		if (_0024Yt)
		{
			_0024APA(p1);
			DebugUtility._0024VDb("SixXuanXu LingMai reset on battle turn start, entryId:{0}, turn:{1}, rate:{2}, randomSeed:{3}, lastResult:{4}", _0024wt, p1, _0024Zt, m_compBasicCtx._0024CEC(), m_compBasicCtx._0024AEC());
		}
	}

	public override void _0024pFd(BattleActorChar p1)
	{
		if (!_0024Yt || p1 == null || p1._0024BGC() != BattleTeamType.TeamA)
		{
			return;
		}
		BattleActorChar battleActorChar = _0024RpA(p1);
		if (!_0024rpA(p1, battleActorChar))
		{
			if (!_0024bT)
			{
				_0024ppA(p1);
			}
			_0024QpA(p1);
			_0024VpA(battleActorChar);
			_0024dT = false;
			if (_0024xpA(p1))
			{
				_0024ju++;
				_0024Ju.set_Item(p1, _0024ju);
				_0024JKB(p1);
				DebugUtility._0024VDb("SixXuanXu LingMai single action counted, entryId:{0}, actorId:{1}, actionIndex:{2}, rate:{3}", _0024wt, p1._0024wgC(), _0024ju, _0024Zt);
			}
		}
	}

	private void _0024OpA(BattleActorChar p1)
	{
		if (!_0024Yt || p1 == null || p1._0024BGC() != BattleTeamType.TeamA)
		{
			return;
		}
		BattleActorChar battleActorChar = _0024RpA(p1);
		if (!_0024rpA(p1, battleActorChar))
		{
			BattleTeamBase battleTeamBase = p1._0024cGC();
			if (!_0024bT)
			{
				_0024ppA(p1);
			}
			_0024VpA(battleActorChar);
			_0024xrA(p1);
			if (battleTeamBase != null && battleTeamBase._0024ZHA())
			{
				DebugUtility._0024VDb("SixXuanXu LingMai batch wait force action, entryId:{0}, actorId:{1}, rate:{2}, randomSeed:{3}, lastResult:{4}", _0024wt, p1._0024wgC(), _0024Zt, m_compBasicCtx._0024CEC(), m_compBasicCtx._0024AEC());
			}
			else
			{
				_0024wpA();
				_0024PpA(p1);
			}
		}
	}

	private void _0024ppA(BattleActorChar p1)
	{
		ActorSign actorSign = _0024XpA(p1);
		_0024bT = true;
		_0024AT = _0024qZC(p1);
		DebugUtility._0024VDb("SixXuanXu LingMai batch start, entryId:{0}, actorId:{1}, actorSign:{2}, targetSign:{3}, isTarget:{4}, rate:{5}, increaseCount:{6}, randomSeed:{7}, lastResult:{8}", _0024wt, p1._0024wgC(), actorSign, string.Join(",", _0024zt), _0024AT, _0024Zt, _0024aT, m_compBasicCtx._0024CEC(), m_compBasicCtx._0024AEC());
	}

	private void _0024PpA(BattleActorChar p1)
	{
		int num = _0024Zt;
		int p2 = _0024WpA(p1);
		bool flag = false;
		if (_0024AT)
		{
			if (!_0024gqA(p1))
			{
				_0024aT++;
				_0024Zt = 10000 + _0024aT * _0024YpA(p1);
				flag = true;
			}
		}
		else
		{
			_0024Zt = 10000;
			_0024aT = 0;
			_0024hPA();
		}
		_0024XPA(p1, _0024AT & flag);
		_0024BPA(p1, _0024AT, flag, _0024aT, p2);
		if (flag)
		{
			_0024pqA(p1);
		}
		_0024bPA();
		DebugUtility._0024VDb("SixXuanXu LingMai batch end, entryId:{0}, actorId:{1}, isTarget:{2}, oldRate:{3}, newRate:{4}, increaseCount:{5}, randomSeed:{6}, lastResult:{7}", _0024wt, p1?._0024wgC() ?? 0, _0024AT, num, _0024Zt, _0024aT, m_compBasicCtx._0024CEC(), m_compBasicCtx._0024AEC());
		_0024bT = false;
		_0024AT = false;
		_0024TT.Clear();
	}

	private void _0024qpA()
	{
		_0024Zt = 10000;
		_0024aT = 0;
		_0024bT = false;
		_0024AT = false;
		_0024cT.Clear();
		_0024CT = null;
		_0024dT = false;
		_0024yPA();
	}

	private void _0024QpA(BattleActorChar p1)
	{
		if (!_0024dT)
		{
			int num = 10000;
			int num2 = 10000;
			if (_0024xpA(p1))
			{
				num = _0024LZC(p1);
				num2 = _0024MpA(p1, null, null, p4: true, num);
			}
			_0024upA(p1, num, num2, p4: false);
			_0024QqA(p1, num2);
		}
	}

	private static bool _0024rpA(BattleActorChar p1, BattleActorChar p2)
	{
		if (p1 == null || p2 == null || p1 == p2)
		{
			return false;
		}
		if (p1._0024aI() == null && p2._0024aI() == null)
		{
			return false;
		}
		return _0024tpA(p1, p2);
	}

	private BattleActorChar _0024RpA(BattleActorChar p1)
	{
		BattleActorChar battleActorChar = _0024spA(p1);
		if (battleActorChar != null)
		{
			return battleActorChar;
		}
		BattleActorChar battleActorChar2 = _0024oad() as BattleActorChar;
		if (_0024tpA(p1, battleActorChar2))
		{
			return battleActorChar2;
		}
		return p1;
	}

	private BattleActorChar _0024spA(BattleActorChar p1)
	{
		if (p1 == null)
		{
			return null;
		}
		BattleActorChar battleActorChar = _0024oad() as BattleActorChar;
		if (_0024SpA(battleActorChar) && _0024tpA(p1, battleActorChar))
		{
			return battleActorChar;
		}
		if (_0024SpA(p1))
		{
			return p1;
		}
		for (BattleActorChar battleActorChar2 = p1._0024aI(); battleActorChar2 != null; battleActorChar2 = battleActorChar2._0024aI())
		{
			if (_0024SpA(battleActorChar2))
			{
				return battleActorChar2;
			}
		}
		foreach (BattleActorChar item in m_compActorContainer._0024QVC())
		{
			if (_0024SpA(item) && _0024tpA(p1, item))
			{
				return item;
			}
		}
		return null;
	}

	private static bool _0024SpA(BattleActorChar p1)
	{
		if (p1 != null && !p1._0024iGC() && !p1._0024kkC())
		{
			return !p1._0024di();
		}
		return false;
	}

	private static bool _0024tpA(BattleActorChar p1, BattleActorChar p2)
	{
		if (p1 == null || p2 == null)
		{
			return false;
		}
		return _0024TpA(p1) == _0024TpA(p2);
	}

	private static BattleActorChar _0024TpA(BattleActorChar p1)
	{
		BattleActorChar battleActorChar = p1;
		for (BattleActorChar battleActorChar2 = battleActorChar?._0024aI(); battleActorChar2 != null; battleActorChar2 = battleActorChar._0024aI())
		{
			battleActorChar = battleActorChar2;
		}
		return battleActorChar;
	}

	private void _0024upA(BattleActorChar p1, int p2, int p3, bool p4)
	{
		if (p1 != null)
		{
			bool flag = _0024dT;
			_0024dT |= p4;
			BattleActorChar battleActorChar = _0024UpA(p1);
			if (_0024CT == null)
			{
				_0024CT = new LingMaiDamageRateInfo(battleActorChar._0024IJC(), p2, p3);
				_0024cT.Add(_0024CT);
			}
			else if (!flag || p3 > _0024CT.m_finalRate)
			{
				_0024CT.m_baseRate = p2;
				_0024CT.m_finalRate = p3;
			}
		}
	}

	private BattleActorChar _0024UpA(BattleActorChar p1)
	{
		BattleActorChar p2 = p1.Master ?? p1;
		BattleActorChar battleActorChar = _0024vpA(p2);
		if (battleActorChar != null)
		{
			return battleActorChar;
		}
		return _0024RpA(p2);
	}

	private static BattleActorChar _0024vpA(BattleActorChar p1)
	{
		BattleActorChar result = null;
		for (BattleActorChar battleActorChar = p1?._0024aI(); battleActorChar != null; battleActorChar = battleActorChar._0024aI())
		{
			if (battleActorChar._0024di())
			{
				result = battleActorChar;
			}
		}
		return result;
	}

	private void _0024VpA(BattleActorChar p1)
	{
		if (_0024CT != null && p1 != null)
		{
			BattleActorChar p2 = p1.Master ?? p1;
			p2 = _0024RpA(p2);
			_0024CT.m_charId = p2._0024IJC();
		}
	}

	private void _0024wpA()
	{
		_0024CT = null;
		_0024dT = false;
	}

	private int _0024WpA(BattleActorChar p1)
	{
		if (p1 == null || !_0024AT)
		{
			return 0;
		}
		int num = _0024LZC(p1);
		return _0024HPA(p1, null, null, num, _0024aT, p6: true, p7: true) - num;
	}

	private bool _0024xpA(BattleActorChar p1)
	{
		if (p1 == null || p1._0024BGC() != BattleTeamType.TeamA)
		{
			return false;
		}
		return _0024qZC(p1);
	}

	public override bool _0024qZC(BattleActorChar p1)
	{
		if (p1 != null)
		{
			return _0024zt.Contains(_0024XpA(p1));
		}
		return false;
	}

	private ActorSign _0024XpA(BattleActorChar p1)
	{
		if (p1 == null)
		{
			return ActorSign.ActorSign_None;
		}
		if (p1.Master != null)
		{
			return p1.Master._0024XgC();
		}
		return p1._0024XgC();
	}

	private int _0024ypA(BattleActorChar p1, List<SixXuanXuTalismanRateInfo> p2 = null)
	{
		if (p1 == null)
		{
			return 0;
		}
		int num = 0;
		foreach (ActorBufLingMaiGuanZhu item in p1._0024ohC<ActorBufLingMaiGuanZhu>(BufFuncType.BufFuncType_LingMaiGuanZhu))
		{
			if (item != null && item._0024WlC())
			{
				int num2 = item._0024AP();
				num += num2;
				int p3 = _0024oPA(item);
				_0024jPA(p2, p3, num2);
			}
		}
		return num;
	}

	private int _0024YpA(BattleActorChar p1)
	{
		return _0024yt + _0024gPA(p1);
	}

	private void _0024QZC(BattleEvent p1)
	{
		BattleEventOnActorOnHit battleEventOnActorOnHit = p1 as BattleEventOnActorOnHit;
		if (m_compEventPipe != null && battleEventOnActorOnHit != null)
		{
			DamageInfo damageInfo = battleEventOnActorOnHit.DamageInfo;
			if (damageInfo != null && damageInfo.m_sourceInfo != null && damageInfo.m_sourceInfo.m_srcType == DamageSourceType.Skill)
			{
				BattleActorBase battleActorBase = damageInfo.m_directSrcActor ?? damageInfo.m_srcActor;
				if (battleActorBase != null)
				{
					foreach (ContextState item in battleActorBase._0024ghC().ContextStateStack)
					{
						ActorSkillBase triggeredSkill = item.TriggeredSkill;
						if (triggeredSkill != null && triggeredSkill._0024WtC() == battleActorBase && triggeredSkill._0024wtC() == damageInfo.m_sourceInfo.m_srcParam1)
						{
							if (triggeredSkill._0024SCA())
							{
								_0024iT.set_Item(battleEventOnActorOnHit, item);
							}
							break;
						}
					}
				}
			}
		}
		_0024wAd(p1);
	}

	void IBattleCompFightBase._0024wAd(BattleEvent p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QZC
		this._0024QZC(p1);
	}

	private void _0024zpA(BattleTeamPlayer p1)
	{
		if (p1 != null && p1._0024CiA() == ControllerId.ControllerId_AttackPlayer0)
		{
			_0024ZpA();
		}
	}

	private void _0024ZpA()
	{
		_0024LqA();
		_0024KPA();
		_0024QPA();
		_0024rPA();
		_0024XrA(TalismanTriggerTimeType.TalismanTriggerTimeType_FormationConfirm, null, null, null);
	}

	public static void _0024aPA(List<int> p1)
	{
	}

	private void _0024APA(int p1)
	{
		_0024MT = _0024nT;
		_0024nT = 0;
		_0024NT = _0024oT;
		_0024oT = 0;
		_0024OT.Clear();
		_0024JPA(_0024OT, _0024pT);
		_0024pT.Clear();
		_0024GPA();
		_0024FT.Clear();
		_0024uT.Clear();
		_0024tT.Clear();
		_0024Lnb.Clear();
		_0024PT = 0;
		_0024KT = 0;
		_0024lT = false;
		_0024LT.Clear();
		_0024bPA();
		_0024rT = null;
		_0024RT = 0;
		_0024sT.Clear();
		_0024ST = false;
		_0024TT.Clear();
		_0024yPA();
	}

	private void _0024bPA()
	{
		_0024qT = 0;
		_0024QT = 0;
		_0024GT.Clear();
		_0024hT.Clear();
		_0024HT.Clear();
	}

	private void _0024BPA(BattleActorChar p1, bool p2, bool p3, int p4, int p5)
	{
		if (p1 == null || p1._0024BGC() != BattleTeamType.TeamA)
		{
			return;
		}
		if (p1.Master != null)
		{
			_0024rT = p1.Master._0024ZgC();
		}
		else
		{
			_0024rT = p1._0024ZgC();
		}
		_0024RT = 0;
		_0024sT.Clear();
		if (p2)
		{
			_0024KqA(p1);
			if (p3)
			{
				_0024XrA(TalismanTriggerTimeType.TalismanTriggerTimeType_AddDamageRate, p1, null, null);
				_0024uPA(p1, p4);
			}
			_0024XrA(TalismanTriggerTimeType.TalismanTriggerTimeType_BatchActionEnd, p1, null, null, 0, p5);
		}
		_0024VPA();
		_0024KT = 0;
		_0024lT = false;
		_0024LT.Clear();
		_0024ST = false;
		_0024PT++;
	}

	private void _0024xrA(BattleActorChar p1)
	{
		if (p1 == null || !_0024Ju.TryGetValue(p1, out var value))
		{
			return;
		}
		_0024Ju.Remove(p1);
		if (!_0024xpA(p1))
		{
			return;
		}
		int num = _0024aT;
		_0024XrA(TalismanTriggerTimeType.TalismanTriggerTimeType_SingleActionEnd, p1, null, null, _0024aT, 0, null, value);
		foreach (ConfigDataTalismanEffectInfo item in _0024eT)
		{
			if (_0024Lnb.TryGetValue(item.ID, out var value2) && value2.Key == p1)
			{
				_0024Lnb.Remove(item.ID);
			}
		}
		if (_0024aT != num)
		{
			_0024Zt = 10000 + _0024aT * _0024YpA(p1);
		}
		DebugUtility._0024VDb("SixXuanXu LingMai single action end, entryId:{0}, actorId:{1}, actionIndex:{2}, oldIncreaseCount:{3}, increaseCount:{4}, rate:{5}", _0024wt, p1._0024wgC(), value, num, _0024aT, _0024Zt);
	}

	private void _0024JKB(BattleActorChar p1)
	{
		foreach (ConfigDataTalismanEffectInfo item in _0024eT)
		{
			if (!_0024IqA(item, TalismanTriggerTimeType.TalismanTriggerTimeType_SingleActionEnd))
			{
				continue;
			}
			foreach (BattleEffect battleEffect in item.BattleEffectList)
			{
				if (battleEffect.EffectType == TalismanBattleEffectType.TalismanBattleEffectType_AddDamageCount && battleEffect.P1 > 0 && _0024ju == battleEffect.P1)
				{
					_0024Lnb.set_Item(item.ID, new KeyValuePair<BattleActorChar, int>(p1, _0024ju));
					break;
				}
			}
		}
	}

	private void _0024cPA(DamageInfo p1)
	{
		if (p1 != null)
		{
			_0024ST = true;
		}
	}

	private void _0024CPA(BattleActorChar p1, int p2)
	{
		if (_0024Yt && p1 != null && p1._0024BGC() == BattleTeamType.TeamA && p2 > 0)
		{
			_0024TT.Add(p2);
			_0024dPA(p1, p2);
		}
	}

	private void _0024dPA(BattleActorChar p1, int p2)
	{
		for (int i = 0; i < _0024eT.Count; i++)
		{
			ConfigDataTalismanEffectInfo configDataTalismanEffectInfo = _0024eT.get_Item(i);
			foreach (TalismanTriggerTime item in configDataTalismanEffectInfo.TriggerTiming)
			{
				if (item.TriggerTime != TalismanTriggerTimeType.TalismanTriggerTimeType_CastSkillCount || item.P1 <= 0 || !_0024ZrA(configDataTalismanEffectInfo, p1, p2, null))
				{
					continue;
				}
				int value = 0;
				_0024uT.TryGetValue(configDataTalismanEffectInfo.ID, out value);
				value++;
				if (value < item.P1)
				{
					_0024uT.set_Item(configDataTalismanEffectInfo.ID, value);
					continue;
				}
				int value2 = 0;
				_0024FT.TryGetValue(configDataTalismanEffectInfo.ID, out value2);
				if (item.P2 > 0 && value2 >= item.P2)
				{
					_0024uT.set_Item(configDataTalismanEffectInfo.ID, value);
					continue;
				}
				int value3 = 0;
				_0024gT.TryGetValue(configDataTalismanEffectInfo.ID, out value3);
				if (item.P3 > 0 && value3 >= item.P3)
				{
					_0024uT.set_Item(configDataTalismanEffectInfo.ID, value);
					continue;
				}
				value -= item.P1;
				_0024uT.set_Item(configDataTalismanEffectInfo.ID, value);
				_0024yrA(configDataTalismanEffectInfo, _0024ET.get_Item(i), p1, p1._0024piC(p2), null, 0, 0, item.P2, item.P3, p10: true);
				_0024FT.set_Item(configDataTalismanEffectInfo.ID, value2 + 1);
				_0024gT.set_Item(configDataTalismanEffectInfo.ID, value3 + 1);
			}
		}
	}

	private void _0024DPA(BattleActorChar p1, BattleActorChar p2)
	{
		_0024FPA(p1);
		if (p1 != null && p2 != null && p2._0024BGC() == BattleTeamType.TeamA && !BattleTeamTypeRelationship._0024bYA(p1, p2))
		{
			BattleActorChar battleActorChar = p2.Master ?? p2;
			int num = battleActorChar._0024wgC();
			if (_0024qT == num)
			{
				_0024QT++;
			}
			else
			{
				_0024qT = num;
				_0024QT = 1;
			}
			_0024XrA(TalismanTriggerTimeType.TalismanTriggerTimeType_EnemyDead, battleActorChar, null, null);
		}
	}

	private void _0024ePA(BattleActorChar p1, DamageInfo p2, ContextState p3)
	{
		if (p2 == null)
		{
			return;
		}
		bool flag = _0024EPA(p2);
		if (flag)
		{
			_0024fPA(p1);
		}
		if (p2.m_srcActor is BattleActorChar battleActorChar && battleActorChar._0024BGC() == BattleTeamType.TeamA)
		{
			if (flag)
			{
				_0024cPA(p2);
			}
			_0024XrA(TalismanTriggerTimeType.TalismanTriggerTimeType_OnActorOnHit, battleActorChar, null, p2, 0, 0, p3);
		}
	}

	private static bool _0024EPA(DamageInfo p1)
	{
		if (p1 != null)
		{
			if (p1.m_damage <= 0)
			{
				return p1.m_shieldDamage > 0;
			}
			return true;
		}
		return false;
	}

	private void _0024fPA(BattleActorChar p1)
	{
		if (p1 != null && p1._0024BGC() == BattleTeamType.TeamA)
		{
			int key = p1._0024wgC();
			int value = 0;
			_0024tT.TryGetValue(key, out value);
			_0024tT.set_Item(key, value + 1);
		}
	}

	private void _0024FPA(BattleActorChar p1)
	{
		if (p1 != null)
		{
			_0024tT.Remove(p1._0024wgC());
		}
	}

	private int _0024gPA(BattleActorChar p1)
	{
		int num = _0024MT;
		foreach (ConfigDataTalismanEffectInfo item in _0024eT)
		{
			if (!_0024iqA(item))
			{
				num += _0024YPA(item, TalismanBattleEffectType.TalismanBattleEffectType_BaseAddDamageRate, p1, null, null, 0);
			}
		}
		return num;
	}

	private void _0024GPA()
	{
		for (int i = 0; i < _0024eT.Count; i++)
		{
			ConfigDataTalismanEffectInfo p = _0024eT.get_Item(i);
			if (!_0024iqA(p))
			{
				int num = _0024YPA(p, TalismanBattleEffectType.TalismanBattleEffectType_NextTurnInitAddDamageRate, null, null, null, 0);
				if (num != 0)
				{
					_0024NT += num;
					_0024jPA(_0024OT, _0024ET.get_Item(i), num);
				}
			}
		}
	}

	private void _0024hPA()
	{
		_0024NT = 0;
		_0024OT.Clear();
	}

	private int _0024HPA(BattleActorChar p1, ActorSkillBase p2, DamageInfo p3, int p4, int p5, bool p6, bool p7 = false, List<SixXuanXuTalismanRateInfo> p8 = null, BattleGrid p9 = null, BattleGrid p10 = null, bool p11 = false)
	{
		if (p1 == null)
		{
			return p4;
		}
		if (_0024IPA(p1, p2, p3, p5, p9, p10, out var p12, out var p13))
		{
			_0024kPA(p8, p13, p12 - p4);
			return p12;
		}
		int num = p4;
		int num2 = 0;
		num += _0024ypA(p1, p8);
		for (int i = 0; i < _0024eT.Count; i++)
		{
			ConfigDataTalismanEffectInfo configDataTalismanEffectInfo = _0024eT.get_Item(i);
			int p14 = _0024ET.get_Item(i);
			if (_0024iqA(configDataTalismanEffectInfo) || !_0024zrA(configDataTalismanEffectInfo, p1, p2, p3))
			{
				continue;
			}
			foreach (BattleEffect battleEffect in configDataTalismanEffectInfo.BattleEffectList)
			{
				switch (battleEffect.EffectType)
				{
				case TalismanBattleEffectType.TalismanBattleEffectType_SingleAddDamageRate:
				{
					int num3 = _0024zPA(configDataTalismanEffectInfo, battleEffect, p1, p2, p3, p5, p9, p10);
					if (num3 != 0)
					{
						num += num3;
						_0024jPA(p8, p14, num3);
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
		if (_0024xpA(p1))
		{
			ActorGender actorGender = _0024kqA(p1);
			foreach (TalismanGenderDamageRate value in _0024DT.Values)
			{
				if (value.Gender == actorGender)
				{
					num += value.Rate;
					_0024jPA(p8, value.TalismanId, value.Rate);
				}
			}
		}
		int num4 = _0024wPA(p7);
		if (num4 != 0)
		{
			num += num4;
			_0024JPA(p8, _0024kT);
			if (p7)
			{
				_0024JPA(p8, _0024LT, -1);
			}
		}
		if (_0024RT != 0)
		{
			num += _0024RT;
			_0024JPA(p8, _0024sT);
		}
		if (p11 && _0024NT != 0)
		{
			num += _0024NT;
			_0024JPA(p8, _0024OT);
		}
		if (num2 > 0 && num > num2)
		{
			num = num2;
		}
		if (num == p4)
		{
			p8?.Clear();
		}
		if (p11)
		{
			_0024JPA(p8, _0024IT);
		}
		return num;
	}

	private int _0024iPA(List<SixXuanXuTalismanRateInfo> p1)
	{
		if (p1 == null || _0024IT.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (SixXuanXuTalismanRateInfo item in _0024IT)
		{
			foreach (SixXuanXuTalismanRateInfo item2 in p1)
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

	private bool _0024IPA(BattleActorChar p1, ActorSkillBase p2, DamageInfo p3, int p4, BattleGrid p5, BattleGrid p6, out int p7, out int p8)
	{
		p7 = 0;
		p8 = 0;
		for (int i = 0; i < _0024eT.Count; i++)
		{
			ConfigDataTalismanEffectInfo configDataTalismanEffectInfo = _0024eT.get_Item(i);
			if (_0024iqA(configDataTalismanEffectInfo) || !_0024zrA(configDataTalismanEffectInfo, p1, p2, p3))
			{
				continue;
			}
			foreach (BattleEffect battleEffect in configDataTalismanEffectInfo.BattleEffectList)
			{
				if (battleEffect.EffectType == TalismanBattleEffectType.TalismanBattleEffectType_SetDamageRate)
				{
					p7 = _0024zPA(configDataTalismanEffectInfo, battleEffect, p1, p2, p3, p4, p5, p6);
					p8 = _0024ET.get_Item(i);
					return true;
				}
			}
		}
		return false;
	}

	private static void _0024jPA(List<SixXuanXuTalismanRateInfo> p1, int p2, int p3)
	{
		if (p1 == null || p2 <= 0 || p3 == 0)
		{
			return;
		}
		for (int i = 0; i < p1.Count; i++)
		{
			SixXuanXuTalismanRateInfo sixXuanXuTalismanRateInfo = p1.get_Item(i);
			if (sixXuanXuTalismanRateInfo.m_talismanId == p2)
			{
				sixXuanXuTalismanRateInfo.m_modifyDamageRate += p3;
				if (sixXuanXuTalismanRateInfo.m_modifyDamageRate == 0)
				{
					p1.RemoveAt(i);
				}
				return;
			}
		}
		p1.Add(new SixXuanXuTalismanRateInfo(p2, p3));
	}

	private static void _0024JPA(List<SixXuanXuTalismanRateInfo> p1, List<SixXuanXuTalismanRateInfo> p2, int p3 = 1)
	{
		if (p1 == null || p2 == null)
		{
			return;
		}
		foreach (SixXuanXuTalismanRateInfo item in p2)
		{
			_0024jPA(p1, item.m_talismanId, item.m_modifyDamageRate * p3);
		}
	}

	private static void _0024kPA(List<SixXuanXuTalismanRateInfo> p1, int p2, int p3)
	{
		if (p1 != null)
		{
			p1.Clear();
			_0024jPA(p1, p2, p3);
		}
	}

	private void _0024KPA()
	{
		_0024gT.Clear();
		_0024lPA();
	}

	private void _0024lPA()
	{
		_0024eT.Clear();
		_0024ET.Clear();
		_0024fT.Clear();
		_0024LPA();
		if (_0024xt == null)
		{
			return;
		}
		foreach (int item in _0024xt)
		{
			ConfigDataSixXuanXuTalismanInfo configDataSixXuanXuTalismanInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(item);
			if (configDataSixXuanXuTalismanInfo == null)
			{
				DebugUtility._0024wDb("SixXuanXu talisman config not found, talismanId:{0}", item);
			}
			else
			{
				if (configDataSixXuanXuTalismanInfo.BattleEffectIdList == null)
				{
					continue;
				}
				foreach (int battleEffectId in configDataSixXuanXuTalismanInfo.BattleEffectIdList)
				{
					_0024mPA(item, battleEffectId);
				}
			}
		}
	}

	private void _0024LPA()
	{
		if (_0024Xt == null || _0024Xt.BattleEffectIdList == null)
		{
			return;
		}
		foreach (int battleEffectId in _0024Xt.BattleEffectIdList)
		{
			_0024mPA(0, battleEffectId);
		}
	}

	private void _0024mPA(int p1, int p2)
	{
		ConfigDataTalismanEffectInfo configDataTalismanEffectInfo = ConfigDataLoader.Instance.GetConfigDataTalismanEffectInfo(p2);
		if (configDataTalismanEffectInfo == null)
		{
			DebugUtility._0024wDb("SixXuanXu talisman effect config not found, talismanId:{0}, effectId:{1}", p1, p2);
		}
		else if (_0024RPA(configDataTalismanEffectInfo))
		{
			_0024eT.Add(configDataTalismanEffectInfo);
			_0024ET.Add(p1);
			_0024MPA(p1, configDataTalismanEffectInfo);
		}
	}

	private void _0024MPA(int p1, ConfigDataTalismanEffectInfo p2)
	{
		if (p1 <= 0 || p2 == null || p2.BattleAssistId <= 0)
		{
			return;
		}
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(p2.BattleAssistId);
		if (configDataBattleAssistInfo == null)
		{
			return;
		}
		foreach (BattleAssistEffectInfo item in configDataBattleAssistInfo.AssistEffect)
		{
			_0024nPA(p1, item.BuffId);
		}
	}

	private void _0024nPA(int p1, int p2)
	{
		_0024NPA(p1, p2, new HashSet<int>());
	}

	private void _0024NPA(int p1, int p2, HashSet<int> p3)
	{
		if (p1 <= 0 || p2 <= 0 || p3 == null || !p3.Add(p2))
		{
			return;
		}
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(p2);
		if (configDataActorBufInfo == null)
		{
			return;
		}
		if (configDataActorBufInfo.FuncType == BufFuncType.BufFuncType_Batch)
		{
			foreach (int funcParam in configDataActorBufInfo.FuncParams)
			{
				_0024NPA(p1, funcParam, p3);
			}
			return;
		}
		if (!_0024fT.ContainsKey(p2))
		{
			_0024fT.Add(p2, p1);
		}
		if ((configDataActorBufInfo.FuncType == BufFuncType.BufFuncType_AttachBufImm || configDataActorBufInfo.FuncType == BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkill || configDataActorBufInfo.FuncType == BufFuncType.BufFuncType_AttachBufAfterCastSkill || configDataActorBufInfo.FuncType == BufFuncType.BufFuncType_AttachBufBeforeCastSkill) && configDataActorBufInfo.FuncParams.Count > 3)
		{
			_0024NPA(p1, configDataActorBufInfo.FuncParams.get_Item(3), p3);
		}
	}

	private int _0024oPA(ActorBufBase p1)
	{
		if (p1 == null)
		{
			return 0;
		}
		ActorBufBase actorBufBase = _0024OPA(p1);
		if (!_0024fT.TryGetValue(actorBufBase._0024wK(), out var value))
		{
			return 0;
		}
		HashSet<ActorBufBase> hashSet = new HashSet<ActorBufBase>();
		ActorBufBase actorBufBase2 = actorBufBase;
		while (actorBufBase2 != null && hashSet.Add(actorBufBase2))
		{
			ActorBufBase actorBufBase3 = _0024OPA(actorBufBase2);
			if (actorBufBase3.SrcType == BufSrcType.BattleAssist)
			{
				if (_0024fT.TryGetValue(actorBufBase3._0024wK(), out var value2) && value2 == value)
				{
					return value;
				}
				return 0;
			}
			actorBufBase2 = actorBufBase3._0024Cl();
		}
		return 0;
	}

	private static ActorBufBase _0024OPA(ActorBufBase p1)
	{
		ActorBufBase actorBufBase = p1;
		while (actorBufBase._0024zK() != null)
		{
			actorBufBase = actorBufBase._0024zK();
		}
		return actorBufBase;
	}

	private static bool _0024hjA(ActorBufBase p1)
	{
		if (p1._0024VK() == BufFuncType.BufFuncType_Aura)
		{
			return false;
		}
		ConfigDataActorBufInfo config = p1.Config;
		if (p1._0024VK() == BufFuncType.BufFuncType_Common && config.PropertiesList.Count <= 0 && config._FightLogicFlags.Count <= 0)
		{
			return config.AttachChildBuffs.Count > 0;
		}
		return true;
	}

	private void _0024pPA(BattleActorChar p1, List<int> p2)
	{
		if (p1 == null || p2 == null)
		{
			return;
		}
		foreach (ActorBufBase item in p1._0024LhC())
		{
			if (_0024hjA(item))
			{
				int num = _0024oPA(item);
				if (num > 0 && item._0024WlC())
				{
					_0024qPA(p2, num);
				}
			}
		}
	}

	private void _0024PPA(BattleActorChar p1, List<SixXuanXuTalismanRateInfo> p2)
	{
		if (p1 == null || p2 == null)
		{
			return;
		}
		foreach (ActorBufBase item in p1._0024LhC())
		{
			if (!_0024hjA(item))
			{
				continue;
			}
			int num = _0024oPA(item);
			if (num <= 0 || !item._0024WlC())
			{
				continue;
			}
			bool flag = false;
			foreach (SixXuanXuTalismanRateInfo item2 in p2)
			{
				if (item2 != null && item2.m_talismanId == num)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				p2.Add(new SixXuanXuTalismanRateInfo(num, 0));
			}
		}
	}

	private static void _0024qPA(List<int> p1, int p2)
	{
		if (p1 != null && p2 > 0 && !p1.Contains(p2))
		{
			p1.Add(p2);
		}
	}

	private void _0024QPA()
	{
		if (_0024Xt == null)
		{
			return;
		}
		IBattleCompAssist battleCompAssist = m_owner._0024ced();
		if (battleCompAssist != null)
		{
			if (_0024Xt.AttackBatteAssistId > 0)
			{
				battleCompAssist._0024vdd(BattleCamp.Attack, new List<int> { _0024Xt.AttackBatteAssistId }, p3: false);
			}
			if (_0024Xt.DefendBatteAssistId > 0)
			{
				battleCompAssist._0024vdd(BattleCamp.Defend, new List<int> { _0024Xt.DefendBatteAssistId }, p3: false);
			}
		}
	}

	private void _0024rPA()
	{
		List<int> list = new List<int>();
		foreach (ConfigDataTalismanEffectInfo item in _0024eT)
		{
			if (item.BattleAssistId > 0 && !list.Contains(item.BattleAssistId))
			{
				list.Add(item.BattleAssistId);
			}
		}
		if (list.Count != 0)
		{
			m_owner._0024ced()?._0024vdd(BattleCamp.Attack, list, p3: false);
		}
	}

	private bool _0024RPA(ConfigDataTalismanEffectInfo p1)
	{
		foreach (TalismanEffectCond talismanEffectCondition in p1.TalismanEffectConditionList)
		{
			switch (talismanEffectCondition.CondType)
			{
			case TalismanEffectConditionType.TalismanEffectConditionType_FormationSameSign:
				if (!_0024sPA(talismanEffectCondition))
				{
					return false;
				}
				break;
			case TalismanEffectConditionType.TalismanEffectConditionType_FormationCareerCount:
				if (!_0024SPA(talismanEffectCondition))
				{
					return false;
				}
				break;
			case TalismanEffectConditionType.TalismanEffectConditionType_FormationCareerTypeCompare:
				if (!_0024tPA(talismanEffectCondition))
				{
					return false;
				}
				break;
			}
		}
		return true;
	}

	private bool _0024sPA(TalismanEffectCond p1)
	{
		List<ConfigDataCharacterInfo> list = _0024JqA();
		if (list == null || list.Count == 0)
		{
			return false;
		}
		ActorSign actorSign = (ActorSign)p1.P1;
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

	private bool _0024SPA(TalismanEffectCond p1)
	{
		List<ConfigDataCharacterInfo> list = _0024JqA();
		if (list == null)
		{
			return false;
		}
		int num = 0;
		CareerType p2 = (CareerType)p1.P1;
		foreach (ConfigDataCharacterInfo item in list)
		{
			if (p2 == CareerType.CareerType_All || item.Career == p2)
			{
				num++;
			}
		}
		return num >= p1.P2;
	}

	private bool _0024tPA(TalismanEffectCond p1)
	{
		List<ConfigDataCharacterInfo> list = _0024JqA();
		if (list == null || list.Count == 0)
		{
			return false;
		}
		HashSet<CareerType> hashSet = new HashSet<CareerType>();
		foreach (ConfigDataCharacterInfo item in list)
		{
			hashSet.Add(item.Career);
		}
		return PropertyCompare._0024mf(p1.P1, hashSet.Count, p1.P2);
	}

	private void _0024XrA(TalismanTriggerTimeType p1, BattleActorChar p2, ActorSkillBase p3, DamageInfo p4, int p5 = 0, int p6 = 0, ContextState p7 = null, int p8 = 0)
	{
		for (int i = 0; i < _0024eT.Count; i++)
		{
			ConfigDataTalismanEffectInfo configDataTalismanEffectInfo = _0024eT.get_Item(i);
			if (_0024IqA(configDataTalismanEffectInfo, p1))
			{
				int p9 = p8;
				KeyValuePair<BattleActorChar, int> value = default;
				if (p1 == TalismanTriggerTimeType.TalismanTriggerTimeType_SingleActionEnd && _0024Lnb.TryGetValue(configDataTalismanEffectInfo.ID, out value) && value.Key == p2)
				{
					p9 = value.Value;
				}
				if (_0024zrA(configDataTalismanEffectInfo, p2, p3, p4, p9))
				{
					_0024yrA(configDataTalismanEffectInfo, _0024ET.get_Item(i), p2, p3, p4, p5, p6, -1, 0, p10: false, p7, p1 == TalismanTriggerTimeType.TalismanTriggerTimeType_SingleActionEnd);
				}
			}
		}
	}

	private void _0024uPA(BattleActorChar p1, int p2)
	{
		for (int i = 0; i < _0024eT.Count; i++)
		{
			ConfigDataTalismanEffectInfo configDataTalismanEffectInfo = _0024eT.get_Item(i);
			foreach (TalismanTriggerTime item in configDataTalismanEffectInfo.TriggerTiming)
			{
				if (item.TriggerTime != TalismanTriggerTimeType.TalismanTriggerTimeType_AddDamageRateCount || p2 < item.P1)
				{
					continue;
				}
				int p3 = item.P2;
				int value = 0;
				_0024FT.TryGetValue(configDataTalismanEffectInfo.ID, out value);
				if (p3 <= 0 || value < p3)
				{
					int p4 = item.P3;
					int value2 = 0;
					_0024gT.TryGetValue(configDataTalismanEffectInfo.ID, out value2);
					if ((p4 <= 0 || value2 < p4) && _0024zrA(configDataTalismanEffectInfo, p1, null, null))
					{
						_0024yrA(configDataTalismanEffectInfo, _0024ET.get_Item(i), p1, null, null, p2);
						_0024FT.set_Item(configDataTalismanEffectInfo.ID, value + 1);
						_0024gT.set_Item(configDataTalismanEffectInfo.ID, value2 + 1);
					}
				}
			}
		}
	}

	private void _0024yrA(ConfigDataTalismanEffectInfo p1, int p2, BattleActorChar p3, ActorSkillBase p4, DamageInfo p5, int p6, int p7 = 0, int p8 = -1, int p9 = 0, bool p10 = false, ContextState p11 = null, bool p12 = false)
	{
		for (int i = 0; i < p1.BattleEffectList.Count; i++)
		{
			BattleEffect battleEffect = p1.BattleEffectList.get_Item(i);
			switch (battleEffect.EffectType)
			{
			case TalismanBattleEffectType.TalismanBattleEffectType_NextGenderAddDamageRate:
			{
				ActorGender p13 = (ActorGender)battleEffect.P2;
				if (_0024xpA(p3) && _0024kqA(p3) != ActorGender.ActorGender_unknow && (p13 == ActorGender.ActorGender_male || p13 == ActorGender.ActorGender_female))
				{
					KeyValuePair<int, int> key = new KeyValuePair<int, int>(p1.ID, i);
					if (!_0024DT.ContainsKey(key))
					{
						_0024DT.Add(key, new TalismanGenderDamageRate
						{
							Gender = p13,
							Rate = _0024zPA(p1, battleEffect, p3, p4, p5, p6),
							TalismanId = p2
						});
					}
				}
				break;
			}
			case TalismanBattleEffectType.TalismanBattleEffectType_NextAddDamageRate:
			{
				KeyValuePair<int, int> key2 = new KeyValuePair<int, int>(p1.ID, i);
				int value3 = 0;
				if (battleEffect.P2 > 0)
				{
					_0024hT.TryGetValue(key2, out value3);
					if (value3 >= battleEffect.P2)
					{
						break;
					}
					if (p11 != null && p11.TriggeredSkill != null && p11.TriggeredSkill._0024SCA())
					{
						KeyValuePair<KeyValuePair<int, int>, ContextState> item = new KeyValuePair<KeyValuePair<int, int>, ContextState>(key2, p11);
						if (!_0024HT.Add(item))
						{
							break;
						}
					}
				}
				int num = _0024zPA(p1, battleEffect, p3, p4, p5, p6);
				if (battleEffect.P2 > 0)
				{
					_0024hT.set_Item(key2, value3 + 1);
				}
				_0024JT += num;
				_0024KT += num;
				if (num != 0)
				{
					_0024lT = true;
					_0024jPA(_0024kT, p2, num);
					_0024jPA(_0024LT, p2, num);
				}
				_0024mT = true;
				break;
			}
			case TalismanBattleEffectType.TalismanBattleEffectType_NextTurnBaseAddDamageRate:
				_0024nT += _0024zPA(p1, battleEffect, p3, p4, p5, p6);
				break;
			case TalismanBattleEffectType.TalismanBattleEffectType_NextTurnInitAddDamageRate:
			{
				int num2 = _0024zPA(p1, battleEffect, p3, p4, p5, p6);
				_0024oT += num2;
				_0024jPA(_0024pT, p2, num2);
				break;
			}
			case TalismanBattleEffectType.TalismanBattleEffectType_BaseAddDamageRate:
				_0024MT += _0024zPA(p1, battleEffect, p3, p4, p5, p6);
				break;
			case TalismanBattleEffectType.TalismanBattleEffectType_AttachBuf:
				_0024HqA(p3, battleEffect);
				break;
			case TalismanBattleEffectType.TalismanBattleEffectType_AddDamageCount:
			{
				bool flag;
				if (p12)
				{
					flag = _0024Lnb.TryGetValue(p1.ID, out var value) && value.Key == p3 && value.Value == battleEffect.P1 && _0024xPA(p1, 1, 0, p4: true);
				}
				else
				{
					flag = ((p8 < 0) ? _0024YrA(p1, battleEffect, p12) : _0024xPA(p1, p8, p9, p10));
				}
				if (flag)
				{
					_0024aT++;
					int value2 = 0;
					_0024jT.TryGetValue(p2, out value2);
					_0024jT.set_Item(p2, value2 + 1);
					if (p12)
					{
						_0024jPA(_0024IT, p2, _0024YpA(p3));
					}
					_0024XrA(TalismanTriggerTimeType.TalismanTriggerTimeType_AddDamageRate, p3, null, null);
				}
				break;
			}
			case TalismanBattleEffectType.TalismanBattleEffectType_InheritModifyDamageRate:
				_0024vPA(p2, p7);
				break;
			}
		}
	}

	private void _0024vPA(int p1, int p2)
	{
		_0024RT = p2;
		_0024sT.Clear();
		_0024jPA(_0024sT, p1, p2);
	}

	private void _0024VPA()
	{
		if (_0024lT)
		{
			_0024JT = _0024KT;
			_0024kT.Clear();
			_0024JPA(_0024kT, _0024LT);
			_0024mT = false;
		}
		else if (_0024JT == 0)
		{
			_0024kT.Clear();
			_0024mT = false;
		}
		else if (_0024mT)
		{
			_0024mT = false;
		}
		else
		{
			_0024JT = 0;
			_0024kT.Clear();
		}
	}

	private int _0024wPA(bool p1)
	{
		if (!p1)
		{
			return _0024JT;
		}
		return _0024JT - _0024KT;
	}

	private bool _0024YrA(ConfigDataTalismanEffectInfo p1, BattleEffect p2, bool p3 = false)
	{
		int p4 = p2.P1;
		if (p4 <= 0)
		{
			return false;
		}
		return _0024xPA(p1, p4, 0, p3);
	}

	private bool _0024xPA(ConfigDataTalismanEffectInfo p1, int p2, int p3, bool p4)
	{
		if (!p4 && _0024GT.Contains(p1.ID))
		{
			return false;
		}
		int value = 0;
		_0024FT.TryGetValue(p1.ID, out value);
		if (p2 > 0 && value >= p2)
		{
			return false;
		}
		int value2 = 0;
		_0024gT.TryGetValue(p1.ID, out value2);
		if (p3 > 0 && value2 >= p3)
		{
			return false;
		}
		if (!p4)
		{
			_0024GT.Add(p1.ID);
		}
		_0024FT.set_Item(p1.ID, value + 1);
		return true;
	}

	private void _0024XPA(BattleActorChar p1, bool p2)
	{
		_0024IT.Clear();
		if (((p1 != null) & p2) && _0024jT.Count > 0)
		{
			int num = _0024YpA(p1);
			foreach (KeyValuePair<int, int> item in _0024jT)
			{
				_0024jPA(_0024IT, item.Key, item.Value * num);
			}
		}
		_0024jT.Clear();
	}

	private void _0024yPA()
	{
		_0024IT.Clear();
		_0024jT.Clear();
	}

	private int _0024YPA(ConfigDataTalismanEffectInfo p1, TalismanBattleEffectType p2, BattleActorChar p3, ActorSkillBase p4, DamageInfo p5, int p6)
	{
		int num = 0;
		if (!_0024zrA(p1, p3, p4, p5))
		{
			return num;
		}
		foreach (BattleEffect battleEffect in p1.BattleEffectList)
		{
			if (battleEffect.EffectType == p2)
			{
				num += _0024zPA(p1, battleEffect, p3, p4, p5, p6);
			}
		}
		return num;
	}

	private int _0024zPA(ConfigDataTalismanEffectInfo p1, BattleEffect p2, BattleActorChar p3, ActorSkillBase p4, DamageInfo p5, int p6, BattleGrid p7 = null, BattleGrid p8 = null)
	{
		int num = _0024ZPA(p1, p3, p5, p7, p8);
		return p2.P1 * num;
	}

	private int _0024ZPA(ConfigDataTalismanEffectInfo p1, BattleActorChar p2, DamageInfo p3, BattleGrid p4, BattleGrid p5)
	{
		int num = 1;
		foreach (BattleEffectCoef item in p1.BattleEffectCoef)
		{
			switch (item.EffectType)
			{
			case TalismanBattleEffectCoefType.TalismanBattleEffectCoefType_FormationCareer:
				num *= _0024bqA(item);
				break;
			case TalismanBattleEffectCoefType.TalismanBattleEffectCoefType_TargetDistance:
				num *= _0024BqA(item, p2, p3, p4, p5);
				break;
			case TalismanBattleEffectCoefType.TalismanBattleEffectCoefType_ActorTakeDamageCount:
				num *= _0024aqA(item, p2);
				break;
			case TalismanBattleEffectCoefType.TalismanBattleEffectCoefType_NearbyActorCount:
				num *= _0024AqA(item, p2);
				break;
			}
		}
		return num;
	}

	private int _0024aqA(BattleEffectCoef p1, BattleActorChar p2)
	{
		if (p2 == null || p1.P1 <= 0)
		{
			return 0;
		}
		int value = 0;
		_0024tT.TryGetValue(p2._0024wgC(), out value);
		if (value <= p1.P1)
		{
			return value;
		}
		return p1.P1;
	}

	private int _0024AqA(BattleEffectCoef p1, BattleActorChar p2)
	{
		if (p2 == null || p1.P2 <= 0)
		{
			return 0;
		}
		int num;
		switch (p1.P1)
		{
		case 1:
			num = p2._0024SGC(p1.P2);
			break;
		case 2:
			num = p2._0024tGC(p1.P2);
			break;
		case 3:
			num = p2._0024SGC(p1.P2) + p2._0024tGC(p1.P2);
			break;
		default:
			return 0;
		}
		if (p1.P3 > 0 && num > p1.P3)
		{
			num = p1.P3;
		}
		return num;
	}

	private int _0024bqA(BattleEffectCoef p1)
	{
		List<ConfigDataCharacterInfo> list = _0024JqA();
		if (list == null)
		{
			return 0;
		}
		int num = 0;
		CareerType p2 = (CareerType)p1.P1;
		foreach (ConfigDataCharacterInfo item in list)
		{
			if (p2 == CareerType.CareerType_All || item.Career == p2)
			{
				num++;
			}
		}
		return num;
	}

	private int _0024BqA(BattleEffectCoef p1, BattleActorChar p2, DamageInfo p3, BattleGrid p4, BattleGrid p5)
	{
		if (p2 == null || p1.P1 <= 0)
		{
			return 0;
		}
		Grid2D p6 = p2._0024GGC();
		BattleActorChar battleActorChar = ((p3 != null) ? (p3.m_destActor as BattleActorChar) : null);
		int num;
		if (battleActorChar != null)
		{
			num = Grid2D._0024gFb(p6, battleActorChar._0024GGC());
		}
		else
		{
			bool flag = false;
			num = 0;
			if (p4 != null)
			{
				num = Grid2D._0024gFb(p6, p4._0024DH());
				flag = true;
			}
			if (p5 != null)
			{
				int num2 = Grid2D._0024gFb(p6, p5._0024DH());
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
		int num3 = num / p1.P1;
		if (p1.P2 > 0 && num3 > p1.P2)
		{
			num3 = p1.P2;
		}
		return num3;
	}

	private bool _0024zrA(ConfigDataTalismanEffectInfo p1, BattleActorChar p2, ActorSkillBase p3, DamageInfo p4, int p5 = 0)
	{
		int p6 = p3?._0024wtC() ?? 0;
		return _0024ZrA(p1, p2, p6, p4, p5);
	}

	private bool _0024ZrA(ConfigDataTalismanEffectInfo p1, BattleActorChar p2, int p3, DamageInfo p4, int p5 = 0)
	{
		foreach (BattleEffectCond battleEffectCondition in p1.BattleEffectConditionList)
		{
			if (!_0024aRA(battleEffectCondition, p2, _0024TT, p3, p4, p5))
			{
				return false;
			}
		}
		return true;
	}

	private bool _0024aRA(BattleEffectCond p1, BattleActorChar p2, List<int> p3, int p4, DamageInfo p5, int p6 = 0)
	{
		int num = _0024PT + 1;
		switch (p1.CondType)
		{
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_Gender:
		{
			ActorGender actorGender = _0024kqA(p2);
			if (actorGender == ActorGender.ActorGender_male || actorGender == ActorGender.ActorGender_female)
			{
				return actorGender == (ActorGender)p1.P1;
			}
			return false;
		}
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_Career:
			if (p2 != null)
			{
				return p2._0024ZgC() == (CareerType)p1.P1;
			}
			return false;
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_ActionGreatAndEqual:
			return num >= p1.P1;
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_SingleActionCompare:
			return PropertyCompare._0024mf(p1.P1, (p6 > 0) ? p6 : _0024OFd(), p1.P2);
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_ActionCompare:
			return PropertyCompare._0024mf(p1.P1, num, p1.P2);
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_BattleTurnCompare:
			return PropertyCompare._0024mf(p1.P1, _0024jad() + 1, p1.P2);
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_BufIsActive:
			return _0024GqA(p2, p1.P1);
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_LastAction:
			return _0024hqA(p2);
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_PreActionCareer:
			if (_0024rT.HasValue)
			{
				return _0024rT.Value == (CareerType)p1.P1;
			}
			return false;
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_DamageFlag:
			if (p5 != null)
			{
				return (p5.m_damageFlag & p1.P1) != 0;
			}
			return false;
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_MoveDistanceGreatAndEqual:
			return _0024FqA(p2) >= p1.P1;
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_FirstAction:
			return num == 1;
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_IsAngerSkill:
			return _0024DqA(p3, p4);
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_OneActionKillCount:
			return PropertyCompare._0024mf(p1.P2, _0024QT, p1.P1);
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_OddAction:
			return num % 2 == 1;
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_EvenAction:
			return num % 2 == 0;
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_NoDamage:
			return !_0024ST;
		case TalismanBattleEffectConditionType.TalismanBattleEffectConditionType_IsSkillGroup:
			return _0024EqA(p3, p4, (SkillGroup)p1.P1);
		default:
			return true;
		}
	}

	private bool _0024DqA(List<int> p1, int p2)
	{
		if (p2 > 0)
		{
			return _0024eqA(p2);
		}
		if (p1 != null)
		{
			foreach (int item in p1)
			{
				if (_0024eqA(item))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool _0024eqA(int p1)
	{
		ConfigDataSkillInfo configDataSkillInfo = ((p1 > 0) ? ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1) : null);
		if (configDataSkillInfo != null)
		{
			return configDataSkillInfo.AngerSlot > 0;
		}
		return false;
	}

	private bool _0024EqA(List<int> p1, int p2, SkillGroup p3)
	{
		if (p2 > 0)
		{
			return _0024fqA(p2, p3);
		}
		if (p1 != null)
		{
			foreach (int item in p1)
			{
				if (_0024fqA(item, p3))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool _0024fqA(int p1, SkillGroup p2)
	{
		ConfigDataSkillInfo configDataSkillInfo = ((p1 > 0) ? ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1) : null);
		if (configDataSkillInfo == null)
		{
			return false;
		}
		return ConfigDataLoader.Instance.GetConfigDataSkillGroupSet(configDataSkillInfo.SkillGroupSet)?.SkillGroupList.ContainsForSkillGroup(p2) ?? false;
	}

	private int _0024FqA(BattleActorChar p1)
	{
		if (p1 == null)
		{
			return 0;
		}
		FightCtx fightCtx = _0024rad();
		bool flag = fightCtx != null && (p1._0024dGC() || p1._0024DGC()) && fightCtx.CurStage == BattleActionStage.PostActionExec;
		if ((fightCtx == null || fightCtx.ActiveSkill == null) | flag)
		{
			BattleGrid battleGrid = p1._0024pGC();
			BattleGrid battleGrid2 = p1._0024oGC();
			if (battleGrid == null || battleGrid2 == null)
			{
				return 0;
			}
			return Grid2D._0024gFb(battleGrid._0024DH(), battleGrid2._0024DH());
		}
		MovePassThroughInfo movePassThroughInfo = _0024Rad();
		if (movePassThroughInfo == null || movePassThroughInfo.m_actorId != p1._0024wgC() || movePassThroughInfo.m_path.Count == 0)
		{
			return 0;
		}
		return movePassThroughInfo.m_path.Count - 1;
	}

	private bool _0024gqA(BattleActorChar p1)
	{
		foreach (ConfigDataTalismanEffectInfo item in _0024eT)
		{
			if (!_0024IqA(item, TalismanTriggerTimeType.TalismanTriggerTimeType_BeforeAddDamageRate) || !_0024zrA(item, p1, null, null))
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

	private bool _0024GqA(BattleActorChar p1, int p2)
	{
		if (p1 == null || p2 <= 0)
		{
			return false;
		}
		return p1._0024ihC(p2)?._0024WlC() ?? false;
	}

	private bool _0024hqA(BattleActorChar p1)
	{
		BattleTeamBase battleTeamBase = ((p1 != null) ? p1._0024cGC() : _0024jqA());
		if (battleTeamBase == null)
		{
			return false;
		}
		foreach (BattleActorBase item in battleTeamBase._0024yHA())
		{
			if (item is BattleActorChar battleActorChar && battleActorChar != p1 && !battleActorChar._0024iGC() && battleActorChar._0024dGC())
			{
				return false;
			}
		}
		return true;
	}

	private void _0024HqA(BattleActorChar p1, BattleEffect p2)
	{
		if (p1 == null || p2.P1 <= 0)
		{
			return;
		}
		if (p2.TargetType == 1)
		{
			foreach (BattleActorBase item in p1._0024cGC()._0024yHA())
			{
				item?._0024AHC(p2.P1, 1, -1, BufSrcType.BuffApply, p1, null, null, null);
			}
			return;
		}
		p1._0024AHC(p2.P1, 1, -1, BufSrcType.BuffApply, p1, null, null, null);
	}

	private bool _0024iqA(ConfigDataTalismanEffectInfo p1)
	{
		if (p1.TriggerTiming != null)
		{
			return p1.TriggerTiming.Count > 0;
		}
		return false;
	}

	private bool _0024IqA(ConfigDataTalismanEffectInfo p1, TalismanTriggerTimeType p2)
	{
		foreach (TalismanTriggerTime item in p1.TriggerTiming)
		{
			if (item.TriggerTime == p2)
			{
				return true;
			}
		}
		return false;
	}

	private BattleTeamBase _0024jqA()
	{
		if (!(m_owner is BattleBase battleBase))
		{
			return null;
		}
		return battleBase._0024LVC(ControllerId.ControllerId_AttackPlayer0);
	}

	private List<ConfigDataCharacterInfo> _0024JqA()
	{
		List<ConfigDataCharacterInfo> list = new List<ConfigDataCharacterInfo>();
		if (m_compFormationSetup == null)
		{
			return null;
		}
		List<int> list2 = m_compFormationSetup._0024tyC(ControllerId.ControllerId_AttackPlayer0);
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

	private ActorGender _0024kqA(BattleActorChar p1)
	{
		if (p1 != null)
		{
			return (p1.Master ?? p1)._0024zgC();
		}
		return ActorGender.ActorGender_unknow;
	}

	private void _0024KqA(BattleActorChar p1)
	{
		ActorGender actorGender = _0024kqA(p1);
		List<KeyValuePair<int, int>> list = new List<KeyValuePair<int, int>>();
		foreach (KeyValuePair<KeyValuePair<int, int>, TalismanGenderDamageRate> item in _0024DT)
		{
			if (item.Value.Gender == actorGender)
			{
				list.Add(item.Key);
			}
		}
		foreach (KeyValuePair<int, int> item2 in list)
		{
			_0024DT.Remove(item2);
		}
	}

	private void _0024rZC(BattleActorChar p1)
	{
		_0024uad(p1);
		_0024lqA(p1);
	}

	void IBattleCompFightBase._0024uad(BattleActorChar p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rZC
		this._0024rZC(p1);
	}

	private void _0024lqA(BattleActorChar p1)
	{
		if (p1 == null || p1._0024BGC() != BattleTeamType.TeamA)
		{
			return;
		}
		BattleActorChar p2 = _0024RpA(p1);
		if (_0024rpA(p1, p2))
		{
			return;
		}
		_0024rad().SkillMoveDistanceByActor.TryGetValue(p1._0024wgC(), out var value);
		int p3 = p1._0024YJC() + value;
		bool flag = false;
		foreach (TalismanTaskRuntimeInfo item in _0024UT)
		{
			if (item.m_taskInfo != null && item.m_taskInfo.TaskType == TalismanTaskType.TalismanTaskType_ActorMoveDistanceCount)
			{
				flag |= _0024RqA(item, p1, p3);
			}
		}
		if (flag)
		{
			_0024vqA();
		}
	}

	private void _0024LqA()
	{
		_0024UT.Clear();
		if (_0024xt == null)
		{
			return;
		}
		for (int i = 0; i < _0024xt.Count; i++)
		{
			int num = _0024xt.get_Item(i);
			TalismanTaskRuntimeInfo talismanTaskRuntimeInfo = new TalismanTaskRuntimeInfo
			{
				m_slotIndex = i,
				m_originalTalismanId = num
			};
			if (_0024mqA(talismanTaskRuntimeInfo, num))
			{
				_0024UT.Add(talismanTaskRuntimeInfo);
			}
		}
		DebugUtility._0024VDb("SixXuanXu talisman task init, taskCount:{0}", _0024UT.Count);
	}

	private bool _0024mqA(TalismanTaskRuntimeInfo p1, int p2)
	{
		if (p1 == null)
		{
			return false;
		}
		p1._0024wqA();
		p1.m_currentTalismanId = p2;
		ConfigDataSixXuanXuTalismanInfo configDataSixXuanXuTalismanInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(p2);
		if (configDataSixXuanXuTalismanInfo == null || configDataSixXuanXuTalismanInfo.TaskId <= 0)
		{
			return false;
		}
		ConfigDataSixXuanXuTalismanTaskInfo configDataSixXuanXuTalismanTaskInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanTaskInfo(configDataSixXuanXuTalismanInfo.TaskId);
		if (!_0024MqA(configDataSixXuanXuTalismanInfo, configDataSixXuanXuTalismanTaskInfo))
		{
			return false;
		}
		p1.m_taskInfo = configDataSixXuanXuTalismanTaskInfo;
		p1.m_deriveTalismanId = configDataSixXuanXuTalismanInfo.DeriveTalisman;
		return true;
	}

	private bool _0024MqA(ConfigDataSixXuanXuTalismanInfo p1, ConfigDataSixXuanXuTalismanTaskInfo p2)
	{
		if (p1 == null || p2 == null || p2.TaskType == TalismanTaskType.TalismanTaskType_Unknow || p2.ProgressScope == TalismanTaskProgressScope.TalismanTaskProgressScope_Unknow || !_0024nqA(p2) || p1.DeriveTalisman <= 0 || p1.DeriveTalisman == p1.ID)
		{
			DebugUtility._0024wDb("SixXuanXu talisman task config invalid, talismanId:{0}, taskId:{1}", p1?.ID ?? 0, p2?.ID ?? 0);
			return false;
		}
		ConfigDataSixXuanXuTalismanInfo configDataSixXuanXuTalismanInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(p1.DeriveTalisman);
		if (configDataSixXuanXuTalismanInfo == null || !configDataSixXuanXuTalismanInfo.IsDeriveTalisman)
		{
			DebugUtility._0024wDb("SixXuanXu talisman task target invalid, talismanId:{0}, taskId:{1}, deriveTalismanId:{2}", p1.ID, p2.ID, p1.DeriveTalisman);
			return false;
		}
		return true;
	}

	private bool _0024nqA(ConfigDataSixXuanXuTalismanTaskInfo p1)
	{
		if (p1 == null || p1.Params == null)
		{
			return false;
		}
		switch (p1.TaskType)
		{
		case TalismanTaskType.TalismanTaskType_KillCount:
		case TalismanTaskType.TalismanTaskType_LingMaiIncreaseCount:
		case TalismanTaskType.TalismanTaskType_ActorActionEndWithoutMoveCount:
			if (p1.Params.Count >= 1)
			{
				return p1.Params.get_Item(0) > 0;
			}
			return false;
		case TalismanTaskType.TalismanTaskType_ActorMoveDistanceCount:
			if (p1.Params.Count >= 2 && _0024NqA(p1.Params.get_Item(0)))
			{
				return p1.Params.get_Item(1) >= 0;
			}
			return false;
		case TalismanTaskType.TalismanTaskType_CastSkillGroupCount:
		{
			if (p1.Params.Count < 3 || p1.Params.get_Item(0) <= 0 || !_0024NqA(p1.Params.get_Item(1)) || p1.Params.get_Item(2) < 0)
			{
				return false;
			}
			if (p1.Params.Count >= 4 && !Enum.IsDefined(typeof(CareerType), p1.Params.get_Item(3)))
			{
				return false;
			}
			ConfigDataSkillGroupSet configDataSkillGroupSet = ConfigDataLoader.Instance.GetConfigDataSkillGroupSet(p1.Params.get_Item(0));
			if (configDataSkillGroupSet != null && configDataSkillGroupSet.SkillGroupList != null)
			{
				return configDataSkillGroupSet.SkillGroupList.Count > 0;
			}
			return false;
		}
		case TalismanTaskType.TalismanTaskType_DamageFlagCount:
			if (p1.Params.Count >= 3 && p1.Params.get_Item(0) > 0 && _0024NqA(p1.Params.get_Item(1)) && p1.Params.get_Item(2) >= 0)
			{
				if (p1.Params.Count >= 4)
				{
					return Enum.IsDefined(typeof(CareerType), p1.Params.get_Item(3));
				}
				return true;
			}
			return false;
		case TalismanTaskType.TalismanTaskType_LingMaiGuanZhuCompare:
			if (p1.Params.Count >= 2 && _0024NqA(p1.Params.get_Item(0)))
			{
				return p1.Params.get_Item(1) >= 0;
			}
			return false;
		default:
			return false;
		}
	}

	private static bool _0024NqA(int p1)
	{
		if (p1 >= 0)
		{
			return p1 <= 4;
		}
		return false;
	}

	private void _0024oqA(int p1)
	{
		bool flag = false;
		foreach (TalismanTaskRuntimeInfo item in _0024UT)
		{
			if (item.m_restoreTalismanId > 0)
			{
				int restoreTalismanId = item.m_restoreTalismanId;
				if (_0024uqA(item, restoreTalismanId))
				{
					item.m_isCompleted = false;
					item.m_restoreTalismanId = 0;
					_0024mqA(item, restoreTalismanId);
					flag = true;
					DebugUtility._0024VDb("SixXuanXu talisman task restore, turn:{0}, talismanId:{1}, taskId:{2}", p1, restoreTalismanId, (item.m_taskInfo != null) ? item.m_taskInfo.ID : 0);
				}
			}
		}
		if (flag)
		{
			_0024vqA();
		}
		_0024UqA(TalismanTaskProgressScope.TalismanTaskProgressScope_OneAction);
		_0024UqA(TalismanTaskProgressScope.TalismanTaskProgressScope_BattleTurn);
	}

	private void _0024OqA(BattleActorChar p1, BattleActorChar p2)
	{
		if (p1 != null && p2 != null && p2._0024BGC() == BattleTeamType.TeamA && !BattleTeamTypeRelationship._0024bYA(p1, p2))
		{
			_0024sqA(TalismanTaskType.TalismanTaskType_KillCount, 1);
		}
	}

	private void _0024pqA(BattleActorChar p1)
	{
		if (p1 != null && p1._0024BGC() == BattleTeamType.TeamA)
		{
			_0024sqA(TalismanTaskType.TalismanTaskType_LingMaiIncreaseCount, 1);
		}
	}

	private void _0024PqA(BattleActorChar p1, int p2)
	{
		if (p1 == null || p1._0024BGC() != BattleTeamType.TeamA || p2 <= 0)
		{
			return;
		}
		bool flag = false;
		foreach (TalismanTaskRuntimeInfo item in _0024UT)
		{
			ConfigDataSixXuanXuTalismanTaskInfo taskInfo = item.m_taskInfo;
			if (taskInfo != null && taskInfo.TaskType == TalismanTaskType.TalismanTaskType_CastSkillGroupCount && _0024qqA(p2, taskInfo.Params.get_Item(0)) && (taskInfo.Params.Count < 4 || taskInfo.Params.get_Item(3) == 100 || p1._0024ZgC() == (CareerType)taskInfo.Params.get_Item(3)))
			{
				int progress = item.m_progress;
				item.m_progress++;
				int num = taskInfo.Params.get_Item(1);
				int num2 = taskInfo.Params.get_Item(2);
				DebugUtility._0024VDb("SixXuanXu talisman task progress, taskId:{0}, talismanId:{1}, progress:{2}, compare:{3}, target:{4}", taskInfo.ID, item.m_currentTalismanId, item.m_progress, num, num2);
				bool p3 = PropertyCompare._0024mf(num, item.m_progress, num2);
				flag |= _0024SqA(item, progress, p3);
			}
		}
		if (flag)
		{
			_0024vqA();
		}
	}

	private void _0024kKB(DamageInfo p1)
	{
		if (p1 == null || p1.m_sourceInfo == null || p1.m_sourceInfo.m_srcType != DamageSourceType.Skill || !((p1.m_directSrcActor ?? p1.m_srcActor) is BattleActorChar battleActorChar) || battleActorChar._0024BGC() != BattleTeamType.TeamA)
		{
			return;
		}
		bool flag = false;
		foreach (TalismanTaskRuntimeInfo item in _0024UT)
		{
			ConfigDataSixXuanXuTalismanTaskInfo taskInfo = item.m_taskInfo;
			if (taskInfo != null && taskInfo.TaskType == TalismanTaskType.TalismanTaskType_DamageFlagCount && (p1.m_damageFlag & taskInfo.Params.get_Item(0)) != 0 && (taskInfo.Params.Count < 4 || taskInfo.Params.get_Item(3) == 100 || battleActorChar._0024ZgC() == (CareerType)taskInfo.Params.get_Item(3)))
			{
				int progress = item.m_progress;
				item.m_progress++;
				int num = taskInfo.Params.get_Item(1);
				int num2 = taskInfo.Params.get_Item(2);
				DebugUtility._0024VDb("SixXuanXu talisman damage flag task progress, taskId:{0}, talismanId:{1}, actorId:{2}, damageFlag:{3}, progress:{4}, compare:{5}, target:{6}", taskInfo.ID, item.m_currentTalismanId, battleActorChar._0024wgC(), p1.m_damageFlag, item.m_progress, num, num2);
				bool p2 = PropertyCompare._0024mf(num, item.m_progress, num2);
				flag |= _0024SqA(item, progress, p2);
			}
		}
		if (flag)
		{
			_0024vqA();
		}
	}

	private bool _0024qqA(int p1, int p2)
	{
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1);
		if (configDataSkillInfo == null)
		{
			return false;
		}
		ConfigDataSkillGroupSet configDataSkillGroupSet = ConfigDataLoader.Instance.GetConfigDataSkillGroupSet(configDataSkillInfo.SkillGroupSet);
		ConfigDataSkillGroupSet configDataSkillGroupSet2 = ConfigDataLoader.Instance.GetConfigDataSkillGroupSet(p2);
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

	private void _0024QqA(BattleActorChar p1, int p2)
	{
		if (p1 == null || p1._0024BGC() != BattleTeamType.TeamA)
		{
			return;
		}
		bool flag = false;
		foreach (TalismanTaskRuntimeInfo item in _0024UT)
		{
			ConfigDataSixXuanXuTalismanTaskInfo taskInfo = item.m_taskInfo;
			if (taskInfo != null && taskInfo.TaskType == TalismanTaskType.TalismanTaskType_LingMaiGuanZhuCompare)
			{
				int progress = item.m_progress;
				item.m_progress = p2;
				int num = taskInfo.Params.get_Item(0);
				int num2 = taskInfo.Params.get_Item(1);
				int p3 = num2;
				DebugUtility._0024VDb("SixXuanXu talisman task progress, taskId:{0}, talismanId:{1}, rate:{2}, compare:{3}, target:{4}", taskInfo.ID, item.m_currentTalismanId, p2, num, num2);
				bool p4 = PropertyCompare._0024mf(num, p2, p3);
				flag |= _0024SqA(item, progress, p4);
			}
		}
		if (flag)
		{
			_0024vqA();
		}
	}

	private void _0024rqA(BattleActorChar p1)
	{
		if (p1 == null || p1._0024BGC() != BattleTeamType.TeamA)
		{
			return;
		}
		BattleActorChar p2 = _0024RpA(p1);
		if (_0024rpA(p1, p2))
		{
			return;
		}
		int num = p1._0024AkC();
		bool flag = false;
		foreach (TalismanTaskRuntimeInfo item in _0024UT)
		{
			ConfigDataSixXuanXuTalismanTaskInfo taskInfo = item.m_taskInfo;
			if (taskInfo != null && taskInfo.TaskType == TalismanTaskType.TalismanTaskType_ActorActionEndWithoutMoveCount && num <= 0)
			{
				int progress = item.m_progress;
				item.m_progress++;
				DebugUtility._0024VDb("SixXuanXu talisman task progress, taskId:{0}, talismanId:{1}, progress:{2}/{3}", taskInfo.ID, item.m_currentTalismanId, item.m_progress, taskInfo.Params.get_Item(0));
				bool p3 = item.m_progress >= taskInfo.Params.get_Item(0);
				flag |= _0024SqA(item, progress, p3);
			}
		}
		if (flag)
		{
			_0024vqA();
		}
		BattleTeamBase battleTeamBase = p1._0024cGC();
		if (battleTeamBase == null || !battleTeamBase._0024ZHA())
		{
			_0024UqA(TalismanTaskProgressScope.TalismanTaskProgressScope_OneAction);
		}
	}

	private bool _0024RqA(TalismanTaskRuntimeInfo p1, BattleActorChar p2, int p3)
	{
		if (p1 == null || p1.m_taskInfo == null || p2 == null || p3 < 0)
		{
			return false;
		}
		int progress = p1.m_progress;
		int num = p2._0024wgC();
		int value = 0;
		p1.m_actorProgress.TryGetValue(num, out value);
		value += p3;
		p1.m_actorProgress.set_Item(num, value);
		p1.m_progress = Math.Max(p1.m_progress, value);
		ConfigDataSixXuanXuTalismanTaskInfo taskInfo = p1.m_taskInfo;
		int num2 = taskInfo.Params.get_Item(0);
		int num3 = taskInfo.Params.get_Item(1);
		DebugUtility._0024VDb("SixXuanXu talisman task progress, taskId:{0}, talismanId:{1}, actorId:{2}, distance:{3}, compare:{4}, target:{5}", taskInfo.ID, p1.m_currentTalismanId, num, value, num2, num3);
		bool p4 = PropertyCompare._0024mf(num2, value, num3);
		return _0024SqA(p1, progress, p4);
	}

	private void _0024sqA(TalismanTaskType p1, int p2)
	{
		if (p2 <= 0)
		{
			return;
		}
		bool flag = false;
		foreach (TalismanTaskRuntimeInfo item in _0024UT)
		{
			ConfigDataSixXuanXuTalismanTaskInfo taskInfo = item.m_taskInfo;
			if (taskInfo != null && taskInfo.TaskType == p1)
			{
				int num = taskInfo.Params.get_Item(0);
				int progress = item.m_progress;
				item.m_progress = Math.Min(num, item.m_progress + p2);
				DebugUtility._0024VDb("SixXuanXu talisman task progress, taskId:{0}, talismanId:{1}, progress:{2}/{3}", taskInfo.ID, item.m_currentTalismanId, item.m_progress, num);
				bool p3 = item.m_progress >= num;
				flag |= _0024SqA(item, progress, p3);
			}
		}
		if (flag)
		{
			_0024vqA();
		}
	}

	private bool _0024SqA(TalismanTaskRuntimeInfo p1, int p2, bool p3)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p3 && _0024TqA(p1))
		{
			return true;
		}
		if (p2 != p1.m_progress)
		{
			_0024tqA(p1, p2: false);
		}
		return false;
	}

	private void _0024tqA(TalismanTaskRuntimeInfo p1, bool p2)
	{
		if (p1 != null)
		{
			m_compProcessQueue._0024Qbb(p1.m_originalTalismanId, p1.m_progress, p2);
		}
	}

	public override int _0024RZC(int p1)
	{
		bool p2;
		return _0024sZC(p1, out p2);
	}

	public override int _0024sZC(int p1, out bool p2)
	{
		p2 = false;
		foreach (TalismanTaskRuntimeInfo item in _0024UT)
		{
			if (item.m_originalTalismanId == p1 || item.m_currentTalismanId == p1)
			{
				p2 = item.m_isCompleted;
				return item.m_progress;
			}
		}
		return 0;
	}

	private bool _0024TqA(TalismanTaskRuntimeInfo p1)
	{
		if (p1 == null || p1.m_taskInfo == null || p1.m_deriveTalismanId <= 0)
		{
			return false;
		}
		int currentTalismanId = p1.m_currentTalismanId;
		int deriveTalismanId = p1.m_deriveTalismanId;
		ConfigDataSixXuanXuTalismanTaskInfo taskInfo = p1.m_taskInfo;
		if (!_0024uqA(p1, deriveTalismanId))
		{
			return false;
		}
		if (taskInfo.RestoreTiming == TalismanTaskRestoreTiming.TalismanTaskRestoreTiming_NextBattleTurnStart && p1.m_restoreTalismanId <= 0)
		{
			p1.m_restoreTalismanId = currentTalismanId;
		}
		p1.m_isCompleted = true;
		_0024tqA(p1, p2: true);
		_0024mqA(p1, deriveTalismanId);
		DebugUtility._0024VDb("SixXuanXu talisman task complete, taskId:{0}, talismanId:{1}, deriveTalismanId:{2}, nextTaskId:{3}", taskInfo.ID, currentTalismanId, deriveTalismanId, (p1.m_taskInfo != null) ? p1.m_taskInfo.ID : 0);
		return true;
	}

	private bool _0024uqA(TalismanTaskRuntimeInfo p1, int p2)
	{
		if (p1 == null || _0024xt == null || p1.m_slotIndex < 0 || p1.m_slotIndex >= _0024xt.Count || p2 <= 0)
		{
			return false;
		}
		_0024xt.set_Item(p1.m_slotIndex, p2);
		return true;
	}

	private void _0024UqA(TalismanTaskProgressScope p1)
	{
		foreach (TalismanTaskRuntimeInfo item in _0024UT)
		{
			if (item.m_taskInfo != null && item.m_taskInfo.ProgressScope == p1)
			{
				int progress = item.m_progress;
				item._0024WqA();
				if (progress != item.m_progress)
				{
					_0024tqA(item, p2: false);
				}
			}
		}
	}

	private void _0024vqA()
	{
		HashSet<int> hashSet = _0024VqA();
		_0024lPA();
		HashSet<int> hashSet2 = _0024VqA();
		IBattleCompAssist battleCompAssist = m_owner._0024ced();
		BattleTeamBase battleTeamBase = _0024jqA();
		if (battleCompAssist == null || battleTeamBase == null)
		{
			return;
		}
		foreach (int item in hashSet)
		{
			if (!hashSet2.Contains(item))
			{
				battleCompAssist._0024xdd(battleTeamBase, item);
			}
		}
		foreach (int item2 in hashSet2)
		{
			if (!hashSet.Contains(item2))
			{
				battleCompAssist._0024Wdd(battleTeamBase, item2);
			}
		}
	}

	private HashSet<int> _0024VqA()
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (ConfigDataTalismanEffectInfo item in _0024eT)
		{
			if (item != null && item.BattleAssistId > 0)
			{
				hashSet.Add(item.BattleAssistId);
			}
		}
		return hashSet;
	}
}
