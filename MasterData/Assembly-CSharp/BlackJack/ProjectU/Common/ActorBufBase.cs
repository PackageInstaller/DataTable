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

	private readonly int _0024JH;

	protected int m_level;

	protected BufSrcType m_srcType;

	protected BattleActorChar m_srcActorChar;

	protected ActorSkillBase m_srcSkill;

	protected ActorPassiveSkill m_srcPassiveSkill;

	protected ActorBufBase m_srcBuf;

	private int _0024kH;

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

	private PropertiesCache _0024KH;

	private PropertiesCache _0024lH;

	protected readonly List<ActorBufActiveCondBase> m_activeConds = new List<ActorBufActiveCondBase>();

	protected bool m_getBySteal;

	[CompilerGenerated]
	private int _0024LH;

	private bool _0024mH;

	protected bool m_isForceActive;

	private static readonly List<FightLogicFlag> _0024MH = new List<FightLogicFlag>
	{
		FightLogicFlag.FightLogicFlag_Sleep,
		FightLogicFlag.FightLogicFlag_JinBi,
		FightLogicFlag.FightLogicFlag_Stun,
		FightLogicFlag.FightLogicFlag_StunSP,
		FightLogicFlag.FightLogicFlag_Petrified
	};

	private static readonly List<FightLogicFlag> _0024nH = new List<FightLogicFlag> { FightLogicFlag.FightLogicFlag_OutOfControl };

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
			return _0024LH;
		}
		[CompilerGenerated]
		set
		{
			_0024LH = value;
		}
	}

	public bool Equals(ActorBufBase p1)
	{
		if (p1 == null)
		{
			return false;
		}
		return _0024JH == p1._0024JH;
	}

	public override string ToString()
	{
		return string.Format("[{5}] id:{0}, insId={1} lifeTime={2} name={3} desc={4}", (m_confInfo != null) ? m_confInfo.ID : 0, _0024JH, _0024kH, ConfigDataUtils._0024Shb((m_confInfo != null) ? m_confInfo.NameDescStrKey : ""), ConfigDataUtils._0024Shb((m_confInfo != null) ? m_confInfo.BuffDescStrKey : ""), m_srcType);
	}

	protected ActorBufBase(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
	{
		_0024JH = p1;
		m_confInfo = p2;
		if (p4 == -1)
		{
			_0024kH = p2.LifeTime;
		}
		else
		{
			_0024kH = p4;
		}
		if (p3 > p2.LevelMax)
		{
			m_level = p2.LevelMax;
		}
		else
		{
			m_level = p3;
		}
		_0024YlC();
		_0024zlC();
		_0024ZlC();
	}

	public virtual void _0024qlC(ActorBufBase p1)
	{
	}

	public void _0024uK(BufSrcType p1, BattleActorChar p2, ActorSkillBase p3, ActorPassiveSkill p4, ActorBufBase p5)
	{
		m_srcType = p1;
		m_srcActorChar = p2;
		m_srcSkill = p3;
		m_srcPassiveSkill = p4;
		m_srcBuf = p5;
	}

	public void _0024UK()
	{
		int num = _0024vK(Config, m_srcActorChar);
		if (num != 0)
		{
			_0024kH += num;
			_0024XlC(num);
		}
	}

	protected virtual void _0024XlC(int p1)
	{
	}

	public virtual void _0024ylC(int p1)
	{
		if (_0024kH < 0)
		{
			return;
		}
		if (p1 >= 0)
		{
			_0024kH += p1;
		}
		else
		{
			int num = -p1;
			for (int i = 0; i < num; i++)
			{
				_0024gl();
			}
			_0024kH = ((_0024kH >= 0) ? _0024kH : 0);
		}
		_0024El()._0024PAb(m_owner, this);
	}

	public int _0024vK(ConfigDataActorBufInfo p1, BattleActorChar p2)
	{
		int num = 0;
		if (p2 == null)
		{
			return num;
		}
		foreach (ActorBufAddBuffLifeTimeWhenAttachingBuffToTargetByMe item in p2._0024ohC<ActorBufAddBuffLifeTimeWhenAttachingBuffToTargetByMe>(BufFuncType.BufFuncType_AddBuffLifeTimeWhenAttachingBuffToTargetByMe))
		{
			if (item._0024WlC() && p1.Categories.ContainsForBufCategory((BufCategory)item._0024jJ()))
			{
				num += item._0024JJ();
			}
		}
		return num;
	}

	protected virtual void _0024YlC()
	{
		foreach (int activeCondId in m_confInfo.ActiveCondIds)
		{
			ActorBufActiveCondBase item = ActorBufActiveCondFactory._0024pj(ConfigDataLoader.Instance.GetConfigDataActorBufActiveCondInfo(activeCondId));
			m_activeConds.Add(item);
		}
		m_activeConds.Sort();
	}

	protected virtual void _0024zlC()
	{
		foreach (CommonPropertyInfo properties in m_confInfo.PropertiesList)
		{
			m_propertiesGroupMask |= PropertiesCalculater._0024rw(properties.Id);
		}
	}

	protected virtual void _0024ZlC()
	{
		m_propertiesGroupIdMin = int.MaxValue;
		foreach (CommonPropertyInfo properties in m_confInfo.PropertiesList)
		{
			int num = PropertiesCalculater._0024Rw(properties.Id);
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
		return _0024JH;
	}

	public int _0024xK()
	{
		return m_level;
	}

	public void _0024XK(int p1)
	{
		m_level = p1;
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

	public void _0024ZK(ActorBufBase p1)
	{
		m_parent = p1;
	}

	public BattleActorChar _0024al()
	{
		return m_owner;
	}

	public void _0024Al(BattleActorChar p1)
	{
		m_owner = p1;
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

	public bool _0024dl(IEnumerable<BufCategory> p1)
	{
		return m_confInfo.IsSubsetOfCategory(p1);
	}

	public bool _0024Dl(IEnumerable<BufCategory> p1)
	{
		if (!_0024dl(p1))
		{
			return false;
		}
		ActorBufBase actorBufBase = _0024zK();
		if (actorBufBase != null && actorBufBase._0024VK() == BufFuncType.BufFuncType_Pack && actorBufBase._0024dl(p1))
		{
			return false;
		}
		return true;
	}

	public ActorSkillBase _0024el()
	{
		return m_owner._0024HhC();
	}

	public virtual void _0024glC(BattleActorChar p1)
	{
		m_owner = p1;
		m_cd = 0;
		m_triggerNextTurn = Config.TriggerNextTurn;
		_0024flC();
	}

	public virtual void _0024aLC(BattleActorChar p1)
	{
	}

	public IBattleActorEnv _0024El()
	{
		return ((IBattleActorCompOwner)m_owner)._0024OtC();
	}

	protected int _0024fl()
	{
		return _0024El()._0024jad();
	}

	protected virtual void _0024flC()
	{
	}

	public virtual void _0024jlC()
	{
	}

	public int _0024Fl()
	{
		return _0024kH;
	}

	public void _0024gl(bool p1 = false)
	{
		if (_0024kH > 0 && _0024kH != -1)
		{
			if (p1 && m_notReduceLifeTimeAfterPost)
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
				_0024kH--;
			}
		}
	}

	public void _0024Gl(int p1)
	{
		if (_0024kH > 0)
		{
			_0024kH -= p1;
			_0024kH = ((_0024kH >= 0) ? _0024kH : 0);
			_0024El()._0024PAb(m_owner, this);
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

	public bool _0024il(int p1)
	{
		if (p1 >= m_level)
		{
			return false;
		}
		m_level -= p1;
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
		return _0024kH == 0;
	}

	public virtual bool _0024ALC()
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

	public void _0024ll(int p1, bool p2 = true)
	{
		if (m_isNotDecreaseCdStartCoolDownAtSelfActionExec && !p2)
		{
			m_isNotDecreaseCdStartCoolDownAtSelfActionExec = false;
			return;
		}
		m_cd -= p1;
		m_cd = Math.Max(0, m_cd);
	}

	public void _0024Ll()
	{
		if (m_confInfo.TrigerCD != 0)
		{
			if (_0024El()._0024kEd() == m_owner)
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

	public void _0024Ml(int p1)
	{
		m_cd = p1;
	}

	public virtual bool _0024bLC()
	{
		return _0024WlC();
	}

	public virtual bool _0024WlC()
	{
		if (_0024mH)
		{
			DebugUtility._0024WDb("ActorBufBase::IsActive reEnter: bufFuncType:{0} bufId:{1}", m_confInfo.FuncType, _0024wK());
			return false;
		}
		_0024mH = true;
		bool result = _0024nl();
		_0024mH = false;
		return result;
	}

	protected bool _0024nl()
	{
		if ((m_srcType == BufSrcType.PassiveSkill || m_srcType == BufSrcType.SkillSelf) && m_owner._0024xhC(FightLogicFlag.FightLogicFlag_BanPassiveSkill))
		{
			return false;
		}
		if (m_srcType == BufSrcType.DivineWeapon && m_owner._0024xhC(FightLogicFlag.FightLogicFlag_BanDivineWeaponSkill))
		{
			return false;
		}
		if (m_srcType == BufSrcType.AuraApply && m_srcActorChar != null && (m_srcActorChar._0024iGC() || m_srcActorChar._0024kkC()) && (m_srcBuf == null || !m_srcBuf._0024WlC()))
		{
			return false;
		}
		if (m_srcType == BufSrcType.AreaApply && (m_srcBuf == null || !m_srcBuf._0024WlC()))
		{
			return false;
		}
		if (_0024Nl())
		{
			return false;
		}
		if (!m_isForceActive && !_0024OlC())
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
		foreach (ActorBufBase item in m_owner._0024mhC())
		{
			if (this != item && item._0024WlC() && item is IActorBufNoSensation actorBufNoSensation && actorBufNoSensation._0024WMC(actorBufBase))
			{
				return true;
			}
		}
		return false;
	}

	public virtual bool _0024OlC()
	{
		foreach (ActorBufActiveCondBase activeCond in m_activeConds)
		{
			try
			{
				if (!activeCond._0024vj(this))
				{
					if (_0024wK() == 743105432 || _0024wK() == 743000530)
					{
						DebugUtility._0024WDb("CheckActiveConds Buf:743105432 CondsId={0} {1}", activeCond._0024wj(), _0024ol());
						activeCond._0024dlC(this);
					}
					return false;
				}
			}
			catch (Exception ex)
			{
				DebugUtility._0024WDb("ActorBufBase::CheckActiveConds exception:{0} bufFuncType:{1} bufId:{2}", ex, m_confInfo.FuncType, _0024wK());
				return false;
			}
		}
		return true;
	}

	private string _0024ol()
	{
		FightCtx fightCtx = m_owner._0024ghC();
		if (fightCtx == null)
		{
			return "actionCtx null";
		}
		ActorSkillBase activeSkill = fightCtx.ActiveSkill;
		if (activeSkill == null)
		{
			return "skill null";
		}
		if (!(activeSkill._0024WtC() is BattleActorChar battleActorChar))
		{
			return "attacker null";
		}
		if (activeSkill._0024cEA().Count == 0)
		{
			return "target null";
		}
		BattleActorChar battleActorChar2 = activeSkill._0024qeA();
		if (battleActorChar2 == null)
		{
			return "firstTarget null";
		}
		int hpPercent = m_owner.GetHpPercent();
		int hpPercent2 = battleActorChar.GetHpPercent();
		return $"stage={fightCtx.CurStage} targetId={battleActorChar2._0024wgC()} attacker={battleActorChar._0024wgC()} ownerHpPercent={hpPercent}<attackerHpPercent={hpPercent2} ownerId={m_owner._0024wgC()}";
	}

	public virtual int _0024BLC()
	{
		return Config.TriggerTimes;
	}

	public bool _0024Ol()
	{
		if (_0024BLC() > 0 && m_triggeredTimes >= _0024BLC())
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

	public virtual void _0024cLC()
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

	public void _0024Tl(int p1, int p2, int p3)
	{
		m_triggeredTimes = p1;
		m_triggeredTimesOfCurAction = p2;
		m_triggeredTimesOfCurTurn = p3;
	}

	public static bool _0024ul(FightLogicFlag p1)
	{
		if (!_0024MH.ContainsForFightLogicFlag(p1) && p1 != FightLogicFlag.FightLogicFlag_Silent && p1 != FightLogicFlag.FightLogicFlag_MoveDisable && p1 != FightLogicFlag.FightLogicFlag_FightBackDisableSelf && p1 != FightLogicFlag.FightLogicFlag_FightBackDisableTarget && p1 != FightLogicFlag.FightLogicFlag_FightBackFast && p1 != FightLogicFlag.FightLogicFlag_DoubleHitDisableSelf && p1 != FightLogicFlag.FightLogicFlag_DoubleHitDisableTarget && p1 != FightLogicFlag.FightLogicFlag_DoubleHit && p1 != FightLogicFlag.FightLogicFlag_ChasingStrikeDisableSelf && p1 != FightLogicFlag.FightLogicFlag_ChasingStrikeDisableTarget && p1 != FightLogicFlag.FightLogicFlag_ChasingStrikeInevitable)
		{
			return p1 != FightLogicFlag.FightLogicFlag_ChasingStrikeFast;
		}
		return false;
	}

	public bool _0024Ul(FightLogicFlag p1, bool p2 = true, List<BufCategory> p3 = null)
	{
		if (m_confInfo.FightLogicFlags == null || m_confInfo.FightLogicFlags.Length <= (int)p1)
		{
			return false;
		}
		if (!m_confInfo.FightLogicFlags.Get((int)p1))
		{
			return false;
		}
		if (_0024Nl())
		{
			return false;
		}
		if (p3 != null && p3.Count > 0 && _0024dl(p3))
		{
			return false;
		}
		if (p2 && _0024ul(p1))
		{
			return _0024WlC();
		}
		return true;
	}

	public bool _0024vl(bool p1, bool p2 = true, List<BufCategory> p3 = null)
	{
		foreach (FightLogicFlag item in _0024MH)
		{
			if (_0024Ul(item, p2, p3))
			{
				return true;
			}
		}
		if (p1 && !m_owner._0024eIC())
		{
			foreach (FightLogicFlag item2 in _0024nH)
			{
				if (_0024Ul(item2, p2, p3))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool _0024Vl(FightLogicFlag p1, List<int> p2, bool p3 = true, List<BufCategory> p4 = null)
	{
		if (!_0024Ul(p1, p3, p4))
		{
			return false;
		}
		if (m_confInfo.FightLogicFlagParams != null)
		{
			foreach (int fightLogicFlagParam in m_confInfo.FightLogicFlagParams)
			{
				if (!p2.Contains(fightLogicFlagParam))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	public void _0024wl(PropertiesCache p1)
	{
		_0024KH = p1;
	}

	public virtual bool _0024VlC()
	{
		return m_usePropertiesCache;
	}

	protected void _0024Wl(bool p1)
	{
		m_usePropertiesCache = p1;
	}

	public PropertiesCache _0024xl()
	{
		return _0024KH;
	}

	public void _0024Xl(PropertiesCache p1, PropertiesCache p2)
	{
		if (p1 == null && p2 == null)
		{
			_0024lH = null;
			return;
		}
		if (p1 == null)
		{
			_0024lH = p2;
			return;
		}
		if (p2 == null)
		{
			_0024lH = p1;
			return;
		}
		if (_0024lH == null)
		{
			_0024lH = p1;
		}
		_0024lH._0024mw(p1);
		_0024lH._0024mw(p2);
	}

	public virtual bool _0024wlC()
	{
		return false;
	}

	public PropertiesCache _0024yl()
	{
		return _0024lH;
	}

	private bool _0024CLC(int p1)
	{
		return _0024dLC(p1);
	}

	bool IPropertiesProvider._0024CoC(int p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $CLC
		return this._0024CLC(p1);
	}

	protected virtual bool _0024dLC(int p1)
	{
		return (_0024fLC() & (1 << p1)) != 0;
	}

	private bool _0024DLC(PropertiesId p1)
	{
		return _0024eLC(p1);
	}

	bool IPropertiesProvider._0024doC(PropertiesId p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $DLC
		return this._0024DLC(p1);
	}

	protected virtual bool _0024eLC(PropertiesId p1)
	{
		if (m_confInfo.PropIdFlags == null)
		{
			return false;
		}
		if (m_confInfo.PropIdFlags.Length <= (int)p1)
		{
			return false;
		}
		return m_confInfo.PropIdFlags.Get((int)p1);
	}

	private int _0024ELC()
	{
		return _0024fLC();
	}

	int IPropertiesProvider._0024DoC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ELC
		return this._0024ELC();
	}

	protected virtual int _0024fLC()
	{
		return m_propertiesGroupMask;
	}

	private bool _0024FLC(PropertiesId p1, out Fix64 p2)
	{
		return _0024GLC(p1, out p2);
	}

	bool IPropertiesProvider._0024eoC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FLC
		return this._0024FLC(p1, out p2);
	}

	protected virtual Fix64 _0024gLC(int p1)
	{
		return (Formula.Fix64_10000 + new Fix64(m_confInfo.LevelPropertiesMulti * p1)) / Formula.Fix64_10000;
	}

	protected virtual bool _0024GLC(PropertiesId p1, out Fix64 p2)
	{
		if (!_0024mLC())
		{
			p2 = Fix64.Zero;
			return false;
		}
		if (!_0024eLC(p1))
		{
			p2 = Fix64.Zero;
			return false;
		}
		if (_0024WlC())
		{
			Fix64 zero = Fix64.Zero;
			bool flag = false;
			foreach (CommonPropertyInfo properties in m_confInfo.PropertiesList)
			{
				if (properties.Id == p1)
				{
					zero += new Fix64(properties.Value) * _0024gLC(m_level - 1);
					flag = true;
				}
			}
			p2 = (flag ? zero : Fix64.Zero);
			return flag;
		}
		p2 = Fix64.Zero;
		return _0024eLC(p1);
	}

	private bool _0024hLC(PropertiesId p1, out Fix64 p2)
	{
		return _0024HLC(p1, out p2);
	}

	bool IPropertiesProvider._0024EoC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hLC
		return this._0024hLC(p1, out p2);
	}

	protected virtual bool _0024HLC(PropertiesId p1, out Fix64 p2)
	{
		if (!_0024mLC())
		{
			p2 = Fix64.Zero;
			return false;
		}
		if (!_0024eLC(p1))
		{
			p2 = Fix64.Zero;
			return false;
		}
		if (_0024WlC())
		{
			Fix64 fix = Fix64.MaxValue;
			bool flag = false;
			foreach (CommonPropertyInfo properties in m_confInfo.PropertiesList)
			{
				if (properties.Id == p1)
				{
					fix = Formula._0024QF(new Fix64(properties.Value) * _0024gLC(m_level), fix);
					flag = true;
				}
			}
			p2 = (flag ? fix : Fix64.Zero);
			return flag;
		}
		p2 = Fix64.Zero;
		return _0024eLC(p1);
	}

	private bool _0024iLC(PropertiesId p1, out Fix64 p2)
	{
		return _0024ILC(p1, out p2);
	}

	bool IPropertiesProvider._0024foC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $iLC
		return this._0024iLC(p1, out p2);
	}

	protected virtual bool _0024ILC(PropertiesId p1, out Fix64 p2)
	{
		if (!_0024mLC())
		{
			p2 = Fix64.Zero;
			return false;
		}
		if (!_0024eLC(p1))
		{
			p2 = Fix64.Zero;
			return false;
		}
		if (_0024WlC())
		{
			Fix64 fix = Fix64.MinValue;
			bool flag = false;
			foreach (CommonPropertyInfo properties in m_confInfo.PropertiesList)
			{
				if (properties.Id == p1)
				{
					fix = Formula._0024qF(new Fix64(properties.Value) * _0024gLC(m_level), fix);
					flag = true;
				}
			}
			p2 = (flag ? fix : Fix64.Zero);
			return flag;
		}
		p2 = Fix64.Zero;
		return _0024eLC(p1);
	}

	private bool _0024jLC(PropertiesId p1, out Fix64 p2)
	{
		return _0024JLC(p1, out p2);
	}

	bool IPropertiesProvider._0024FoC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jLC
		return this._0024jLC(p1, out p2);
	}

	protected virtual bool _0024JLC(PropertiesId p1, out Fix64 p2)
	{
		if (!_0024mLC())
		{
			p2 = Fix64.Zero;
			return false;
		}
		if (!_0024eLC(p1))
		{
			p2 = Fix64.Zero;
			return false;
		}
		if (_0024WlC())
		{
			p2 = Fix64.One;
			bool result = false;
			{
				foreach (CommonPropertyInfo properties in m_confInfo.PropertiesList)
				{
					if (properties.Id == p1)
					{
						p2 *= Fix64.One + new Fix64(properties.Value) * _0024gLC(m_level);
						result = true;
					}
				}
				return result;
			}
		}
		p2 = Fix64.Zero;
		return _0024eLC(p1);
	}

	private bool _0024kLC(PropertiesId p1, out Fix64 p2)
	{
		return _0024KLC(p1, out p2);
	}

	bool IPropertiesProvider._0024goC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kLC
		return this._0024kLC(p1, out p2);
	}

	protected virtual bool _0024KLC(PropertiesId p1, out Fix64 p2)
	{
		if (!_0024mLC())
		{
			p2 = Fix64.Zero;
			return false;
		}
		if (!_0024eLC(p1))
		{
			p2 = Fix64.Zero;
			return false;
		}
		if (_0024WlC())
		{
			p2 = Fix64.One;
			bool result = false;
			{
				foreach (CommonPropertyInfo properties in m_confInfo.PropertiesList)
				{
					if (properties.Id == p1)
					{
						p2 *= Fix64.One - new Fix64(properties.Value) * _0024gLC(m_level);
						result = true;
					}
				}
				return result;
			}
		}
		p2 = Fix64.Zero;
		return _0024eLC(p1);
	}

	private void _0024lLC(Action<int> p1)
	{
	}

	void IPropertiesProvider._0024GoC(Action<int> p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lLC
		this._0024lLC(p1);
	}

	private void _0024LLC(Action<int> p1)
	{
	}

	void IPropertiesProvider._0024hoC(Action<int> p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LLC
		this._0024LLC(p1);
	}

	public virtual bool _0024mLC()
	{
		return false;
	}

	public int _0024Yl()
	{
		return m_propertiesGroupIdMin;
	}

	public virtual bool _0024MLC()
	{
		return false;
	}

	public void _0024zl(bool p1)
	{
		m_getBySteal = p1;
	}

	public bool _0024Zl()
	{
		return m_getBySteal;
	}

	public bool _0024aL()
	{
		return m_confInfo.CanChangeMovePointMax;
	}

	public void _0024AL(int p1)
	{
		m_level += p1;
		if (m_level > m_confInfo.LevelMax)
		{
			m_level = m_confInfo.LevelMax;
		}
	}

	public void _0024bL(ActorBufBase p1, bool p2)
	{
		_0024Ml(p1._0024ml());
		_0024Tl(p1._0024sl(), p1._0024Sl(), p1._0024tl());
		_0024XK(p1._0024xK());
		_0024qlC(p1);
		if (p2)
		{
			m_isNotDecreaseCdStartCoolDownAtSelfActionExec = true;
		}
	}
}
