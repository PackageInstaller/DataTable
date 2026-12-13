using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufBase : IPropertiesProvider, IEquatable<ActorBufBase>
{
	protected ConfigDataActorBufInfo m_confInfo;

	protected ActorBufBase m_parent;

	protected BattleActorChar m_owner;

	private readonly int _0024jH;

	protected int m_level;

	protected BufSrcType m_srcType;

	protected BattleActorChar m_srcActorChar;

	protected ActorSkillBase m_srcSkill;

	protected ActorPassiveSkill m_srcPassiveSkill;

	protected ActorBufBase m_srcBuf;

	private int _0024JH;

	protected bool m_hasExtraLifeTime;

	protected bool m_notReduceLifeTimeAfterPost;

	protected bool m_triggerNextTurn;

	protected int m_cd;

	protected bool m_isNotDecreaseCdStartCoolDownAtSelfActionExec;

	protected int m_triggeredTimes;

	protected int m_triggeredTimesOfCurTurn;

	protected int m_triggeredTimesOfCurAction;

	protected int m_propertiesGroupMask;

	protected int m_propertiesGroupIdMin;

	protected bool m_usePropertiesCache;

	private PropertiesCache _0024kH;

	private PropertiesCache _0024KH;

	protected readonly List<ActorBufActiveCondBase> m_activeConds = new List<ActorBufActiveCondBase>();

	protected bool m_getBySteal;

	[CompilerGenerated]
	private int _0024lH;

	private bool _0024LH;

	protected bool m_isForceActive;

	private static readonly List<FightLogicFlag> _0024mH = new List<FightLogicFlag>
	{
		FightLogicFlag.FightLogicFlag_Sleep,
		FightLogicFlag.FightLogicFlag_JinBi,
		FightLogicFlag.FightLogicFlag_Stun,
		FightLogicFlag.FightLogicFlag_StunSP,
		FightLogicFlag.FightLogicFlag_Petrified
	};

	private static readonly List<FightLogicFlag> _0024MH = new List<FightLogicFlag> { FightLogicFlag.FightLogicFlag_OutOfControl };

	public ConfigDataActorBufInfo Config => m_confInfo;

	public bool IsParentBuffFunc
	{
		get
		{
			if (m_srcBuf != null)
			{
				return m_srcType == BufSrcType.ParentBuffFunc;
			}
			return false;
		}
	}

	public BufSrcType SrcType => m_srcType;

	public bool CanDetachSelf
	{
		get
		{
			if (m_srcType != BufSrcType.AuraApply && m_srcType != BufSrcType.AreaApply && m_srcType != BufSrcType.Equip && m_srcType != BufSrcType.FacilityApply && m_srcType != BufSrcType.PassiveSkill && m_srcType != BufSrcType.TalentPassiveSkill)
			{
				return m_srcType != BufSrcType.Weapon;
			}
			return false;
		}
	}

	public int TurnAfterSteal
	{
		[CompilerGenerated]
		get
		{
			return _0024lH;
		}
		[CompilerGenerated]
		set
		{
			_0024lH = value;
		}
	}

	public bool Equals(ActorBufBase _1)
	{
		if (_1 == null)
		{
			return false;
		}
		return _0024jH == _1._0024jH;
	}

	public override string ToString()
	{
		return string.Format("[{5}] id:{0}, insId={1} lifeTime={2} name={3} desc={4}", (m_confInfo != null) ? m_confInfo.ID : 0, _0024jH, _0024JH, ConfigDataUtils._0024MGb((m_confInfo != null) ? m_confInfo.NameDescStrKey : ""), ConfigDataUtils._0024MGb((m_confInfo != null) ? m_confInfo.BuffDescStrKey : ""), m_srcType);
	}

	protected ActorBufBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
	{
		_0024jH = _1;
		m_confInfo = _1;
		if (_1 == -1)
		{
			_0024JH = _1.LifeTime;
		}
		else
		{
			_0024JH = _1;
		}
		if (_1 > _1.LevelMax)
		{
			m_level = _1.LevelMax;
		}
		else
		{
			m_level = _1;
		}
		_0024bKC();
		_0024BKC();
		_0024cKC();
	}

	public virtual void _0024SkC(ActorBufBase _1)
	{
	}

	public void _0024uK(BufSrcType _1, BattleActorChar _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1)
	{
		m_srcType = _1;
		m_srcActorChar = _1;
		m_srcSkill = _1;
		m_srcPassiveSkill = _1;
		m_srcBuf = _1;
	}

	public void _0024UK()
	{
		int num = _0024vK(Config, m_srcActorChar);
		if (num != 0)
		{
			_0024JH += num;
			_0024aKC(num);
		}
	}

	protected virtual void _0024aKC(int _1)
	{
	}

	public virtual void _0024AKC(int _1)
	{
		if (_0024JH < 0)
		{
			return;
		}
		if (_1 >= 0)
		{
			_0024JH += _1;
		}
		else
		{
			int num = -_1;
			for (int i = 0; i < num; i++)
			{
				_0024gl();
			}
			_0024JH = ((_0024JH >= 0) ? _0024JH : 0);
		}
		_0024El()._0024lab(m_owner, this);
	}

	public int _0024vK(ConfigDataActorBufInfo _1, BattleActorChar _1)
	{
		int num = 0;
		if (_1 == null)
		{
			return num;
		}
		foreach (ActorBufAddBuffLifeTimeWhenAttachingBuffToTargetByMe item in _1._0024sgC<ActorBufAddBuffLifeTimeWhenAttachingBuffToTargetByMe>(BufFuncType.BufFuncType_AddBuffLifeTimeWhenAttachingBuffToTargetByMe))
		{
			if (item._0024zkC() && _1.Categories.ContainsForBufCategory((BufCategory)item._0024jJ()))
			{
				num += item._0024JJ();
			}
		}
		return num;
	}

	protected virtual void _0024bKC()
	{
		foreach (int activeCondId in m_confInfo.ActiveCondIds)
		{
			ActorBufActiveCondBase item = ActorBufActiveCondFactory._0024pj(ConfigDataLoader.Instance.GetConfigDataActorBufActiveCondInfo(activeCondId));
			m_activeConds.Add(item);
		}
		m_activeConds.Sort();
	}

	protected virtual void _0024BKC()
	{
		foreach (CommonPropertyInfo properties in m_confInfo.PropertiesList)
		{
			m_propertiesGroupMask |= PropertiesCalculater._0024Pw(properties.Id);
		}
	}

	protected virtual void _0024cKC()
	{
		m_propertiesGroupIdMin = int.MaxValue;
		foreach (CommonPropertyInfo properties in m_confInfo.PropertiesList)
		{
			int num = PropertiesCalculater._0024qw(properties.Id);
			if (num < m_propertiesGroupIdMin)
			{
				m_propertiesGroupIdMin = num;
			}
		}
	}

	public BufFuncType _0024VK()
	{
		return m_confInfo.FuncType;
	}

	public int _0024wK()
	{
		return m_confInfo.ID;
	}

	public int _0024WK()
	{
		return _0024jH;
	}

	public int _0024xK()
	{
		return m_level;
	}

	public void _0024XK(int _1)
	{
		m_level = _1;
	}

	public int _0024yK()
	{
		return m_confInfo.LevelMax;
	}

	public bool _0024YK()
	{
		return m_confInfo.Visible != BuffShowType.BuffShowType_Hide;
	}

	public ActorBufBase _0024zK()
	{
		return m_parent;
	}

	public void _0024ZK(ActorBufBase _1)
	{
		m_parent = _1;
	}

	public BattleActorChar _0024al()
	{
		return m_owner;
	}

	public void _0024Al(BattleActorChar _1)
	{
		m_owner = _1;
	}

	public BattleActorChar _0024bl()
	{
		return m_srcActorChar;
	}

	public ActorSkillBase _0024Bl()
	{
		return m_srcSkill;
	}

	public ActorPassiveSkill _0024cl()
	{
		return m_srcPassiveSkill;
	}

	public ActorBufBase _0024Cl()
	{
		return m_srcBuf;
	}

	public bool _0024dl(IEnumerable<BufCategory> _1)
	{
		return m_confInfo.IsSubsetOfCategory(_1);
	}

	public bool _0024Dl(IEnumerable<BufCategory> _1)
	{
		if (!_0024dl(_1))
		{
			return false;
		}
		ActorBufBase actorBufBase = _0024zK();
		if (actorBufBase != null && actorBufBase._0024VK() == BufFuncType.BufFuncType_Pack && actorBufBase._0024dl(_1))
		{
			return false;
		}
		return true;
	}

	public ActorSkillBase _0024el()
	{
		return m_owner._0024LgC();
	}

	public virtual void _0024IkC(BattleActorChar _1)
	{
		m_owner = _1;
		m_cd = 0;
		m_triggerNextTurn = Config.TriggerNextTurn;
		_0024HkC();
	}

	public virtual void _0024CKC(BattleActorChar _1)
	{
	}

	public IBattleActorEnv _0024El()
	{
		return ((IBattleActorCompOwner)m_owner)._0024qsC();
	}

	protected int _0024fl()
	{
		return _0024El()._0024izC();
	}

	protected virtual void _0024HkC()
	{
	}

	public virtual void _0024LkC()
	{
	}

	public int _0024Fl()
	{
		return _0024JH;
	}

	public void _0024gl(bool _1 = false)
	{
		if (_0024JH > 0 && _0024JH != -1)
		{
			if (_1 && m_notReduceLifeTimeAfterPost)
			{
				m_notReduceLifeTimeAfterPost = false;
				m_hasExtraLifeTime = false;
			}
			else if (m_hasExtraLifeTime)
			{
				m_hasExtraLifeTime = false;
			}
			else
			{
				_0024JH--;
			}
		}
	}

	public void _0024Gl(int _1)
	{
		if (_0024JH > 0)
		{
			_0024JH -= _1;
			_0024JH = ((_0024JH >= 0) ? _0024JH : 0);
			_0024El()._0024lab(m_owner, this);
		}
	}

	public void _0024hl()
	{
		if (m_triggerNextTurn)
		{
			m_triggerNextTurn = false;
		}
	}

	public void _0024Hl()
	{
		if (m_getBySteal)
		{
			TurnAfterSteal++;
		}
	}

	public bool _0024il(int _1)
	{
		if (_1 >= m_level)
		{
			return false;
		}
		m_level -= _1;
		return true;
	}

	public bool _0024Il()
	{
		return m_hasExtraLifeTime;
	}

	public void _0024jl()
	{
		m_hasExtraLifeTime = true;
	}

	public void _0024Jl()
	{
		m_notReduceLifeTimeAfterPost = true;
	}

	public bool _0024kl()
	{
		return _0024JH == 0;
	}

	public virtual bool _0024dKC()
	{
		if (!_0024kl())
		{
			return !_0024Ol();
		}
		return false;
	}

	public bool _0024Kl()
	{
		if (m_confInfo.TrigerCD == 0)
		{
			return false;
		}
		return m_cd > 0;
	}

	public void _0024ll(int _1, bool _1 = true)
	{
		if (m_isNotDecreaseCdStartCoolDownAtSelfActionExec && !_1)
		{
			m_isNotDecreaseCdStartCoolDownAtSelfActionExec = false;
			return;
		}
		m_cd -= _1;
		m_cd = Math.Max(0, m_cd);
	}

	public void _0024Ll()
	{
		if (m_confInfo.TrigerCD != 0)
		{
			if (_0024El()._0024iDd() == m_owner)
			{
				m_isNotDecreaseCdStartCoolDownAtSelfActionExec = true;
			}
			m_cd = m_confInfo.TrigerCD;
		}
	}

	public int _0024ml()
	{
		return m_cd;
	}

	public void _0024Ml(int _1)
	{
		m_cd = _1;
	}

	public virtual bool _0024DKC()
	{
		return _0024zkC();
	}

	public virtual bool _0024zkC()
	{
		if (_0024LH)
		{
			DebugUtility._0024rdb("ActorBufBase::IsActive reEnter: bufFuncType:{0} bufId:{1}", m_confInfo.FuncType, _0024wK());
			return false;
		}
		_0024LH = true;
		bool result = _0024nl();
		_0024LH = false;
		return result;
	}

	protected bool _0024nl()
	{
		if ((m_srcType == BufSrcType.PassiveSkill || m_srcType == BufSrcType.SkillSelf) && m_owner._0024bGC(FightLogicFlag.FightLogicFlag_BanPassiveSkill))
		{
			return false;
		}
		if (m_srcType == BufSrcType.DivineWeapon && m_owner._0024bGC(FightLogicFlag.FightLogicFlag_BanDivineWeaponSkill))
		{
			return false;
		}
		if (m_srcType == BufSrcType.AuraApply && m_srcActorChar != null && (m_srcActorChar._0024MFC() || m_srcActorChar._0024ojC()) && (m_srcBuf == null || !m_srcBuf._0024zkC()))
		{
			return false;
		}
		if (m_srcType == BufSrcType.AreaApply && (m_srcBuf == null || !m_srcBuf._0024zkC()))
		{
			return false;
		}
		if (_0024Nl())
		{
			return false;
		}
		if (!m_isForceActive && !_0024rkC())
		{
			return false;
		}
		return true;
	}

	public bool _0024Nl()
	{
		ActorBufBase actorBufBase = this;
		if (m_parent != null && m_parent._0024VK() == BufFuncType.BufFuncType_Pack)
		{
			actorBufBase = m_parent;
		}
		if (!actorBufBase.Config.CanBeDisableByNoSensation)
		{
			return false;
		}
		foreach (ActorBufBase item in m_owner._0024qgC())
		{
			if (this != item && item._0024zkC() && item is IActorBufNoSensation actorBufNoSensation && actorBufNoSensation._0024zLC(actorBufBase))
			{
				return true;
			}
		}
		return false;
	}

	public virtual bool _0024rkC()
	{
		foreach (ActorBufActiveCondBase activeCond in m_activeConds)
		{
			try
			{
				if (!activeCond._0024vj(this))
				{
					if (_0024wK() == 743105432 || _0024wK() == 743000530)
					{
						DebugUtility._0024rdb("CheckActiveConds Buf:743105432 CondsId={0} {1}", activeCond._0024wj(), _0024ol());
						activeCond._0024FkC(this);
					}
					return false;
				}
			}
			catch (Exception ex)
			{
				DebugUtility._0024rdb("ActorBufBase::CheckActiveConds exception:{0} bufFuncType:{1} bufId:{2}", ex, m_confInfo.FuncType, _0024wK());
				return false;
			}
		}
		return true;
	}

	private string _0024ol()
	{
		FightCtx fightCtx = m_owner._0024kgC();
		if (fightCtx == null)
		{
			return "actionCtx null";
		}
		ActorSkillBase activeSkill = fightCtx.ActiveSkill;
		if (activeSkill == null)
		{
			return "skill null";
		}
		if (!(activeSkill._0024ysC() is BattleActorChar battleActorChar))
		{
			return "attacker null";
		}
		if (activeSkill._0024XeA().Count == 0)
		{
			return "target null";
		}
		BattleActorChar battleActorChar2 = activeSkill._0024LeA();
		if (battleActorChar2 == null)
		{
			return "firstTarget null";
		}
		int hpPercent = m_owner.GetHpPercent();
		int hpPercent2 = battleActorChar.GetHpPercent();
		return $"stage={fightCtx.CurStage} targetId={battleActorChar2._0024AFC()} attacker={battleActorChar._0024AFC()} ownerHpPercent={hpPercent}<attackerHpPercent={hpPercent2} ownerId={m_owner._0024AFC()}";
	}

	public virtual int _0024eKC()
	{
		return Config.TriggerTimes;
	}

	public bool _0024Ol()
	{
		if (_0024eKC() > 0 && m_triggeredTimes >= _0024eKC())
		{
			return true;
		}
		return false;
	}

	public bool _0024pl()
	{
		if (Config.TriggerTimesMaxEachTurn > 0 && m_triggeredTimesOfCurTurn >= Config.TriggerTimesMaxEachTurn)
		{
			return true;
		}
		return false;
	}

	public bool _0024Pl()
	{
		if (Config.TriggerTimesMaxEachAction > 0 && m_triggeredTimesOfCurAction >= Config.TriggerTimesMaxEachAction)
		{
			return true;
		}
		return false;
	}

	public virtual void _0024EKC()
	{
		m_triggeredTimes++;
		_0024ql();
		_0024rl();
	}

	private void _0024ql()
	{
		m_triggeredTimesOfCurTurn++;
	}

	public void _0024Ql()
	{
		m_triggeredTimesOfCurTurn = 0;
	}

	private void _0024rl()
	{
		m_triggeredTimesOfCurAction++;
	}

	public void _0024Rl()
	{
		m_triggeredTimesOfCurAction = 0;
	}

	public int _0024sl()
	{
		return m_triggeredTimes;
	}

	public int _0024Sl()
	{
		return m_triggeredTimesOfCurAction;
	}

	public int _0024tl()
	{
		return m_triggeredTimesOfCurTurn;
	}

	public void _0024Tl(int _1, int _1, int _1)
	{
		m_triggeredTimes = _1;
		m_triggeredTimesOfCurAction = _1;
		m_triggeredTimesOfCurTurn = _1;
	}

	public static bool _0024ul(FightLogicFlag _1)
	{
		if (!_0024mH.ContainsForFightLogicFlag(_1) && _1 != FightLogicFlag.FightLogicFlag_Silent && _1 != FightLogicFlag.FightLogicFlag_MoveDisable && _1 != FightLogicFlag.FightLogicFlag_FightBackDisableSelf && _1 != FightLogicFlag.FightLogicFlag_FightBackDisableTarget && _1 != FightLogicFlag.FightLogicFlag_FightBackFast && _1 != FightLogicFlag.FightLogicFlag_DoubleHitDisableSelf && _1 != FightLogicFlag.FightLogicFlag_DoubleHitDisableTarget && _1 != FightLogicFlag.FightLogicFlag_DoubleHit && _1 != FightLogicFlag.FightLogicFlag_ChasingStrikeDisableSelf && _1 != FightLogicFlag.FightLogicFlag_ChasingStrikeDisableTarget && _1 != FightLogicFlag.FightLogicFlag_ChasingStrikeInevitable)
		{
			return _1 != FightLogicFlag.FightLogicFlag_ChasingStrikeFast;
		}
		return false;
	}

	public bool _0024Ul(FightLogicFlag _1, bool _1 = true, List<BufCategory> _1 = null)
	{
		if (m_confInfo.FightLogicFlags == null || m_confInfo.FightLogicFlags.Length <= (int)_1)
		{
			return false;
		}
		if (!m_confInfo.FightLogicFlags.Get((int)_1))
		{
			return false;
		}
		if (_0024Nl())
		{
			return false;
		}
		if (_1 != null && _1.Count > 0 && _0024dl(_1))
		{
			return false;
		}
		if (_1 && _0024ul(_1))
		{
			return _0024zkC();
		}
		return true;
	}

	public bool _0024vl(bool _1, bool _1 = true, List<BufCategory> _1 = null)
	{
		foreach (FightLogicFlag item in _0024mH)
		{
			if (_0024Ul(item, _1, _1))
			{
				return true;
			}
		}
		if (_1 && !m_owner._0024iHC())
		{
			foreach (FightLogicFlag item2 in _0024MH)
			{
				if (_0024Ul(item2, _1, _1))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool _0024Vl(FightLogicFlag _1, List<int> _1, bool _1 = true, List<BufCategory> _1 = null)
	{
		if (!_0024Ul(_1, _1, _1))
		{
			return false;
		}
		if (m_confInfo.FightLogicFlagParams != null)
		{
			foreach (int fightLogicFlagParam in m_confInfo.FightLogicFlagParams)
			{
				if (!_1.Contains(fightLogicFlagParam))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	public void _0024wl(PropertiesCache _1)
	{
		_0024kH = _1;
	}

	public virtual bool _0024ykC()
	{
		return m_usePropertiesCache;
	}

	protected void _0024Wl(bool _1)
	{
		m_usePropertiesCache = _1;
	}

	public PropertiesCache _0024xl()
	{
		return _0024kH;
	}

	public void _0024Xl(PropertiesCache _1, PropertiesCache _1)
	{
		if (_1 == null && _1 == null)
		{
			_0024KH = null;
			return;
		}
		if (_1 == null)
		{
			_0024KH = _1;
			return;
		}
		if (_1 == null)
		{
			_0024KH = _1;
			return;
		}
		if (_0024KH == null)
		{
			_0024KH = _1;
		}
		_0024KH._0024Kw(_1);
		_0024KH._0024Kw(_1);
	}

	public virtual bool _0024YkC()
	{
		return false;
	}

	public PropertiesCache _0024yl()
	{
		return _0024KH;
	}

	private bool _0024fKC(int _1)
	{
		return _0024FKC(_1);
	}

	bool IPropertiesProvider._0024enC(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fKC
		return this._0024fKC(_1);
	}

	protected virtual bool _0024FKC(int _1)
	{
		return (_0024HKC() & (1 << _1)) != 0;
	}

	private bool _0024gKC(PropertiesId _1)
	{
		return _0024GKC(_1);
	}

	bool IPropertiesProvider._0024EnC(PropertiesId _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gKC
		return this._0024gKC(_1);
	}

	protected virtual bool _0024GKC(PropertiesId _1)
	{
		if (m_confInfo.PropIdFlags == null)
		{
			return false;
		}
		if (m_confInfo.PropIdFlags.Length <= (int)_1)
		{
			return false;
		}
		return m_confInfo.PropIdFlags.Get((int)_1);
	}

	private int _0024hKC()
	{
		return _0024HKC();
	}

	int IPropertiesProvider._0024fnC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hKC
		return this._0024hKC();
	}

	protected virtual int _0024HKC()
	{
		return m_propertiesGroupMask;
	}

	private bool _0024iKC(PropertiesId _1, out Fix64 _1)
	{
		return _0024jKC(_1, out _1);
	}

	bool IPropertiesProvider._0024FnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $iKC
		return this._0024iKC(_1, out _1);
	}

	protected virtual Fix64 _0024IKC(int _1)
	{
		return (Formula.Fix64_10000 + new Fix64(m_confInfo.LevelPropertiesMulti * _1)) / Formula.Fix64_10000;
	}

	protected virtual bool _0024jKC(PropertiesId _1, out Fix64 _1)
	{
		if (!_0024OKC())
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (!_0024GKC(_1))
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (_0024zkC())
		{
			Fix64 zero = Fix64.Zero;
			bool flag = false;
			foreach (CommonPropertyInfo properties in m_confInfo.PropertiesList)
			{
				if (properties.Id == _1)
				{
					zero += new Fix64(properties.Value) * _0024IKC(m_level - 1);
					flag = true;
				}
			}
			_1 = (flag ? zero : Fix64.Zero);
			return flag;
		}
		_1 = Fix64.Zero;
		return _0024GKC(_1);
	}

	private bool _0024JKC(PropertiesId _1, out Fix64 _1)
	{
		return _0024kKC(_1, out _1);
	}

	bool IPropertiesProvider._0024gnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JKC
		return this._0024JKC(_1, out _1);
	}

	protected virtual bool _0024kKC(PropertiesId _1, out Fix64 _1)
	{
		if (!_0024OKC())
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (!_0024GKC(_1))
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (_0024zkC())
		{
			Fix64 fix = Fix64.MaxValue;
			bool flag = false;
			foreach (CommonPropertyInfo properties in m_confInfo.PropertiesList)
			{
				if (properties.Id == _1)
				{
					fix = Formula._0024QF(new Fix64(properties.Value) * _0024IKC(m_level), fix);
					flag = true;
				}
			}
			_1 = (flag ? fix : Fix64.Zero);
			return flag;
		}
		_1 = Fix64.Zero;
		return _0024GKC(_1);
	}

	private bool _0024KKC(PropertiesId _1, out Fix64 _1)
	{
		return _0024lKC(_1, out _1);
	}

	bool IPropertiesProvider._0024GnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KKC
		return this._0024KKC(_1, out _1);
	}

	protected virtual bool _0024lKC(PropertiesId _1, out Fix64 _1)
	{
		if (!_0024OKC())
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (!_0024GKC(_1))
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (_0024zkC())
		{
			Fix64 fix = Fix64.MinValue;
			bool flag = false;
			foreach (CommonPropertyInfo properties in m_confInfo.PropertiesList)
			{
				if (properties.Id == _1)
				{
					fix = Formula._0024qF(new Fix64(properties.Value) * _0024IKC(m_level), fix);
					flag = true;
				}
			}
			_1 = (flag ? fix : Fix64.Zero);
			return flag;
		}
		_1 = Fix64.Zero;
		return _0024GKC(_1);
	}

	private bool _0024LKC(PropertiesId _1, out Fix64 _1)
	{
		return _0024mKC(_1, out _1);
	}

	bool IPropertiesProvider._0024hnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LKC
		return this._0024LKC(_1, out _1);
	}

	protected virtual bool _0024mKC(PropertiesId _1, out Fix64 _1)
	{
		if (!_0024OKC())
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (!_0024GKC(_1))
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (_0024zkC())
		{
			_1 = Fix64.One;
			bool result = false;
			{
				foreach (CommonPropertyInfo properties in m_confInfo.PropertiesList)
				{
					if (properties.Id == _1)
					{
						_1 *= Fix64.One + new Fix64(properties.Value) * _0024IKC(m_level);
						result = true;
					}
				}
				return result;
			}
		}
		_1 = Fix64.Zero;
		return _0024GKC(_1);
	}

	private bool _0024MKC(PropertiesId _1, out Fix64 _1)
	{
		return _0024nKC(_1, out _1);
	}

	bool IPropertiesProvider._0024HnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MKC
		return this._0024MKC(_1, out _1);
	}

	protected virtual bool _0024nKC(PropertiesId _1, out Fix64 _1)
	{
		if (!_0024OKC())
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (!_0024GKC(_1))
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (_0024zkC())
		{
			_1 = Fix64.One;
			bool result = false;
			{
				foreach (CommonPropertyInfo properties in m_confInfo.PropertiesList)
				{
					if (properties.Id == _1)
					{
						_1 *= Fix64.One - new Fix64(properties.Value) * _0024IKC(m_level);
						result = true;
					}
				}
				return result;
			}
		}
		_1 = Fix64.Zero;
		return _0024GKC(_1);
	}

	private void _0024NKC(Action<int> _1)
	{
	}

	void IPropertiesProvider._0024inC(Action<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NKC
		this._0024NKC(_1);
	}

	private void _0024oKC(Action<int> _1)
	{
	}

	void IPropertiesProvider._0024InC(Action<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $oKC
		this._0024oKC(_1);
	}

	public virtual bool _0024OKC()
	{
		return false;
	}

	public int _0024Yl()
	{
		return m_propertiesGroupIdMin;
	}

	public virtual bool _0024pKC()
	{
		return false;
	}

	public void _0024zl(bool _1)
	{
		m_getBySteal = _1;
	}

	public bool _0024Zl()
	{
		return m_getBySteal;
	}

	public bool _0024aL()
	{
		return m_confInfo.CanChangeMovePointMax;
	}

	public void _0024AL(int _1)
	{
		m_level += _1;
		if (m_level > m_confInfo.LevelMax)
		{
			m_level = m_confInfo.LevelMax;
		}
	}

	public void _0024bL(ActorBufBase _1, bool _1)
	{
		_0024Ml(_1._0024ml());
		_0024Tl(_1._0024sl(), _1._0024Sl(), _1._0024tl());
		_0024XK(_1._0024xK());
		_0024SkC(_1);
		if (_1)
		{
			m_isNotDecreaseCdStartCoolDownAtSelfActionExec = true;
		}
	}
}
