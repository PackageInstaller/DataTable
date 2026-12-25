using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompAction : BattleActorCompBase, IBattleActorCompAction, IBattleActorComp, ICommonActorComp, IBattleActorAction
{
	protected IBattleActorCompEventPipe m_compEventPipe;

	protected IBattleActorCompSkill4Char m_compSkill;

	protected IBattleActorCompGridCtx m_compGridCtx;

	protected IBattleActorCompMoveable m_compMoveable;

	private IBattleActorCompBufContainer _0024xn;

	protected IBattleActorCompFightCtx m_compFightCtx;

	protected IBattleActorCompCharCtx m_compCharCtx;

	protected IBattleActorCompBufTriggerProcess m_compBufTriggerProcess;

	protected new IBattleActorCharCompOwner m_owner;

	protected bool m_isActionEnd;

	protected int m_actionCommandCount;

	protected bool m_isRetreat;

	protected int m_iExtraActionMovePointResetParam;

	protected bool m_bExtraActionEnable;

	protected bool m_extraActiveEnable;

	protected bool m_extraActiveResetGroup;

	protected readonly Queue<bool> m_pendingExtraActiveResetGroups = new Queue<bool>();

	protected bool m_isNeedForceAction;

	protected bool m_ignoreForceAction;

	private bool _0024Xn;

	protected bool m_tempIgnoreForceAction;

	protected int? m_activeSkillId;

	private readonly Queue<ExtraSkillListActionEnd> _0024yn = new Queue<ExtraSkillListActionEnd>();

	private bool _0024Yn;

	private List<BufFuncType> _0024zn = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_CanGuardAttack,
		BufFuncType.BufFuncType_PassiveGuardAttack
	};

	public BattleActorCompAction(IBattleActorCharCompOwner p1)
		: base(p1)
	{
		m_owner = p1;
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		_0024xn = m_owner._0024stC();
		m_compGridCtx = m_owner._0024QtC();
		m_compMoveable = m_owner._0024KtC();
		m_compEventPipe = m_owner._0024ptC();
		m_compSkill = (IBattleActorCompSkill4Char)m_owner._0024ttC();
		m_compFightCtx = m_owner._0024RtC();
		m_compCharCtx = m_owner._0024JtC();
		m_compBufTriggerProcess = m_owner._0024kKC();
		return true;
	}

	public bool _0024Ibd()
	{
		BattleType battleType = m_env._0024HEC();
		if (m_actionCommandCount >= m_compMap._0024Hbd())
		{
			if (battleType != BattleType.BattleType_PVP && battleType != BattleType.BattleType_ArenaBattle && !battleType._0024LEb() && !battleType._0024nEb())
			{
				return battleType._0024NEb();
			}
			return true;
		}
		return false;
	}

	public void _0024tRC(bool p1 = false, BattleActorBase p2 = null)
	{
		if (!m_bExtraActionEnable)
		{
			m_compBasicCtx._0024uPC();
			if (!_0024HkC())
			{
				m_extraActiveEnable = true;
				m_extraActiveResetGroup |= _0024Cz(p2);
			}
			else
			{
				_0024iz(p1, m_extraActiveResetGroup || _0024Cz(p2));
			}
		}
	}

	public void _0024TRC(bool p1 = false, BattleActorBase p2 = null)
	{
		if (m_bExtraActionEnable || !_0024HkC())
		{
			m_pendingExtraActiveResetGroups.Enqueue(_0024Cz(p2));
			return;
		}
		m_compBasicCtx._0024uPC();
		_0024iz(p1, m_extraActiveResetGroup || _0024Cz(p2));
	}

	private bool _0024Cz(BattleActorBase p1)
	{
		if (p1 == null)
		{
			return false;
		}
		BattleActorChar battleActorChar = (BattleActorChar)m_owner;
		BattleActorChar battleActorChar2 = battleActorChar.Master ?? battleActorChar;
		BattleActorBase battleActorBase = p1.Master ?? p1;
		return battleActorChar2._0024wgC() != battleActorBase._0024wgC();
	}

	protected void _0024dz(bool p1)
	{
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		if (!p1)
		{
			if (battleActorChar.Master != null && battleActorChar.Master._0024dGC())
			{
				battleActorChar.Master._0024RkC();
			}
			return;
		}
		BattleActorChar battleActorChar2 = battleActorChar.Master ?? battleActorChar;
		bool flag = false;
		foreach (BattleActorChar item in m_owner._0024OtC()._0024qVC())
		{
			if (item.MasterID == battleActorChar2._0024wgC())
			{
				flag = true;
				if (item._0024dGC())
				{
					item._0024RkC();
				}
			}
		}
		if (((battleActorChar.Master != null) | flag) && battleActorChar2._0024dGC())
		{
			battleActorChar2._0024RkC();
		}
	}

	protected void _0024Dz()
	{
		m_compMoveable._0024xJC(null, "ReCalcMoveData");
		m_compMoveable._0024XqC();
		m_compBasicCtx._0024pPC();
		m_compBasicCtx._0024oPC();
	}

	public void _0024uRC(int p1, bool p2 = false)
	{
		if (!m_compBasicCtx._0024DGC() && !m_compSkill._0024eIC())
		{
			m_compMoveable._0024XqC(_0024ez(p1), p1 == -2);
			_0024Ez(p1, "OnExtraMove");
			if ((m_compMoveable._0024vJC() >= 1000) | p2)
			{
				m_compBasicCtx._0024OPC(Enumerable.Empty<int>());
			}
			m_compBasicCtx._0024tPC();
		}
	}

	protected int _0024ez(int p1)
	{
		return p1 switch
		{
			-1 => m_compMoveable._0024vJC(), 
			-2 => m_compMoveable._0024cQC(), 
			-3 => m_compMoveable._0024YJC() * 1000, 
			_ => p1, 
		};
	}

	private void _0024Ez(int p1, string p2 = "")
	{
		switch (p1)
		{
		case -1:
		{
			int value3 = m_compMoveable._0024vJC();
			m_compMoveable._0024xJC(value3, $"CheckNeedUpdateCurMovementPoint(-1) fromReason={p2}");
			break;
		}
		case -2:
		{
			int value2 = m_compMoveable._0024wJC();
			m_compMoveable._0024xJC(value2, $"CheckNeedUpdateCurMovementPoint(-2) fromReason={p2}");
			break;
		}
		case -3:
		{
			int value = m_compMoveable._0024YJC() * 1000;
			m_compMoveable._0024xJC(value, $"CheckNeedUpdateCurMovementPoint(-3) fromReason={p2}");
			break;
		}
		default:
			m_compMoveable._0024xJC(p1, $"CheckNeedUpdateCurMovementPoint fromReason={p2}");
			break;
		}
	}

	public void _0024URC(int p1)
	{
		if (_0024Ibd())
		{
			m_env._0024oAb(m_owner as BattleActorChar, ProcessImmuneType.ExtraActionCountLimited);
			return;
		}
		m_bExtraActionEnable = true;
		m_iExtraActionMovePointResetParam = p1;
	}

	public void _0024vRC(int p1, IEnumerable<int> p2, ActorBufBase p3)
	{
		if (!m_compSkill._0024eIC() && !_0024QkC() && _0024vHC(p1: false))
		{
			ExtraSkillListActionEnd extraSkillListActionEnd = new ExtraSkillListActionEnd();
			extraSkillListActionEnd.MovePointResetParam = p1;
			extraSkillListActionEnd.ExtraSkillIds.AddRange(p2);
			extraSkillListActionEnd.SrcBuf = p3;
			_0024yn.Enqueue(extraSkillListActionEnd);
		}
	}

	public void _0024VRC(int p1)
	{
		if (_0024Ibd())
		{
			m_env._0024oAb(m_owner as BattleActorChar, ProcessImmuneType.ExtraActionCountLimited);
		}
		else if (m_compBasicCtx._0024TPC())
		{
			if (m_compBasicCtx._0024eGC())
			{
				m_compBasicCtx._0024pPC();
			}
			m_compBasicCtx._0024NPC();
			m_compMoveable._0024XqC(_0024ez(p1), p1 == -2);
			_0024Ez(p1, "OnExtraAction");
			m_compBasicCtx._0024tPC();
			if (!m_compBasicCtx._0024TPC() && (!m_env._0024nEd() || m_env._0024NEd()))
			{
				MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_MaxExtraActionChance));
			}
		}
	}

	public void _0024fz(int p1)
	{
		m_compMoveable._0024XqC(_0024ez(p1), p1 == -2);
		_0024Ez(p1, "SetAllImportantMovementPoint");
	}

	public void _0024wRC(int p1, IEnumerable<int> p2)
	{
		if (!m_compSkill._0024eIC())
		{
			if (m_compBasicCtx._0024eGC())
			{
				m_compBasicCtx._0024pPC();
			}
			m_compMoveable._0024XqC(_0024ez(p1), p1 == -2);
			_0024Ez(p1, "OnExtraSkill");
			m_compBasicCtx._0024OPC(p2);
			m_compBasicCtx._0024tPC();
		}
	}

	public virtual void _0024WRC(int p1)
	{
		ActorSkillBase actorSkillBase = m_compSkill._0024piC(p1);
		if (actorSkillBase != null && actorSkillBase._0024CDA())
		{
			m_compBasicCtx._0024cGC()?._0024mIA(actorSkillBase);
		}
	}

	public virtual void _0024xRC(int p1)
	{
		LogicEventPostCastSkill p2 = new LogicEventPostCastSkill(p1);
		m_compEventPipe._0024NGC(p2);
		_0024XRC(p1);
	}

	public void _0024XRC(int p1)
	{
		if (ConfigDataLoader.Instance.IsHomologySkillChildId(p1))
		{
			ActorSkillBase actorSkillBase = m_compSkill._0024piC(p1);
			if (actorSkillBase != null)
			{
				LogicEventHomologySyncBrotherSkillCd p2 = new LogicEventHomologySyncBrotherSkillCd(p1, actorSkillBase._0024xtC(), actorSkillBase._0024GCA());
				m_compEventPipe._0024NGC(p2);
			}
		}
	}

	public virtual void _0024yRC(bool p1)
	{
		m_env._0024Ngd();
		m_env._0024Wed().CurStage = BattleActionStage.PostActionExec;
		m_tempIgnoreForceAction = false;
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		m_env._0024ZFd(battleActorChar, p2: false);
		m_env._0024qEd(battleActorChar);
		_0024jz(p1);
		if (!m_compBasicCtx._0024EGC().Any() && !_0024kkC())
		{
			_0024AsC();
		}
		m_env._0024qgd();
		m_env._0024Ngd();
		m_env._0024ogd();
		if (!m_compBasicCtx._0024dGC() || m_compBasicCtx._0024iGC())
		{
			_0024Fz();
			m_env._0024Wed().ActionInitiator = null;
		}
		m_compSkill._0024TrC();
		if (!m_compBasicCtx._0024eGC())
		{
			_0024xn._0024jhC();
		}
		m_env._0024Ngd();
		if (m_compBasicCtx._0024DGC())
		{
			_0024Jz();
		}
		m_compSkill._0024uIC();
		_0024CsC("PostActionExec-400");
		_0024hz();
		_0024Hz();
		if (_0024HkC() && m_extraActiveEnable)
		{
			if (!m_bExtraActionEnable)
			{
				m_compBasicCtx._0024uPC();
				_0024iz(p1: true, m_extraActiveResetGroup);
			}
			m_env._0024dAb(battleActorChar, 0, 0);
		}
		if (_0024HkC())
		{
			_0024Iz(battleActorChar);
		}
		m_compMoveable._0024BQC();
	}

	public void _0024YRC()
	{
		m_env._0024QEd((BattleActorChar)m_owner);
		m_activeSkillId = null;
		m_env._0024Wed()._0024iYA();
		m_env._0024lgd(null);
		m_env._0024mgd(null);
	}

	public void _0024Fz()
	{
		m_env._0024Wed().CurStage = BattleActionStage.ActionEnd;
		LogicEventDefault p = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Skill, LogicEventIDDefine.LogicEventIDDefine_ActorActionEnd);
		m_owner._0024ptC()._0024NGC(p);
		m_isNeedForceAction = false;
		m_isActionEnd = true;
		_0024YRC();
		_0024gz();
		if (!m_compBasicCtx._0024iGC() && !_0024kkC() && !_0024xn._0024XhC(p1: false) && !_0024xn._0024xhC(FightLogicFlag.FightLogicFlag_BanActiveSkill) && !m_owner._0024TtC()._0024wIC())
		{
			m_owner._0024TtC()._0024msC();
		}
	}

	public virtual bool _0024ikC()
	{
		if (m_compCharCtx._0024yPC())
		{
			return true;
		}
		return _0024xn._0024WQC();
	}

	public virtual bool _0024IkC()
	{
		if (!m_isNeedForceAction)
		{
			return _0024GkC();
		}
		return true;
	}

	public bool _0024jkC()
	{
		return _0024xn._0024xQC();
	}

	public virtual bool _0024vHC(bool p1 = true)
	{
		if (_0024xn._0024XhC(p1))
		{
			return false;
		}
		return true;
	}

	public bool _0024JkC()
	{
		return _0024xn._0024XQC();
	}

	public bool _0024kkC()
	{
		return m_isRetreat;
	}

	public void _0024KkC()
	{
		m_isRetreat = true;
		m_env._0024rEd((BattleActorChar)m_owner);
	}

	public void _0024lkC()
	{
		BattleActorChar battleActorChar = (BattleActorChar)m_owner;
		int currHp = battleActorChar.GetCurrHp();
		if (currHp > 0)
		{
			ActorBufTriggerHelper._0024eU(battleActorChar, battleActorChar, currHp);
		}
	}

	public void _0024mkC()
	{
		m_ignoreForceAction = true;
	}

	public bool _0024MkC()
	{
		return m_ignoreForceAction;
	}

	public void _0024NkC()
	{
		_0024Xn = true;
	}

	public bool _0024okC()
	{
		return _0024Xn;
	}

	public void _0024OkC()
	{
		_0024Xn = false;
	}

	public void _0024pkC()
	{
		BattleActorChar battleActorChar = (BattleActorChar)m_owner;
		if (battleActorChar.Master != null && !_0024Xn)
		{
			return;
		}
		BattleActorChar battleActorChar2 = battleActorChar.Master ?? battleActorChar;
		bool flag = false;
		foreach (BattleActorChar item in m_env._0024qVC())
		{
			if (item.MasterID == battleActorChar2._0024wgC() && item._0024okC() && !item._0024iGC() && !item._0024kkC())
			{
				item._0024OkC();
				item._0024RkC();
				flag = true;
			}
		}
		if (flag && battleActorChar2._0024dGC())
		{
			battleActorChar2._0024RkC();
		}
	}

	public void _0024zRC()
	{
		m_isRetreat = false;
	}

	public void _0024ZRC()
	{
	}

	public void _0024asC()
	{
	}

	public void _0024gz()
	{
		foreach (ActorBufStoreValueBySkillCanBeATrigerSrcFinalDamagePercent item in ((BattleActorBase)m_owner)._0024ohC<ActorBufBase>(BufFuncType.BufFuncType_StoreValueBySkillCanBeATrigerSrcFinalDamagePercent))
		{
			item._0024HS();
		}
	}

	public void _0024Gz()
	{
		foreach (ActorBufAttachBuf4SelfFromAccumulatedMovement item in ((BattleActorBase)m_owner)._0024NhC(BufFuncType.BufFuncType_AttachBuf4SelfFromAccumulatedMovement))
		{
			item._0024Bk();
		}
	}

	public void _0024AsC()
	{
		foreach (BattleActorChar item in m_owner._0024OtC()._0024qVC())
		{
			foreach (ActorBufBase item2 in item._0024PhC(_0024zn))
			{
				if (item2 is ActorBufCanGuardAttack actorBufCanGuardAttack)
				{
					actorBufCanGuardAttack._0024QlC();
					actorBufCanGuardAttack._0024PLC();
				}
			}
		}
	}

	public void _0024bsC()
	{
		_0024yn.Clear();
	}

	public void _0024hz()
	{
		if (m_owner is BattleActorChar battleActorChar)
		{
			battleActorChar._0024VI(battleActorChar._0024pGC(), battleActorChar._0024oGC());
		}
	}

	public void _0024Hz()
	{
		if (m_owner is BattleActorChar battleActorChar)
		{
			battleActorChar._0024yI();
		}
	}

	public virtual void _0024BsC()
	{
		m_owner._0024stC()._0024hrC();
	}

	public virtual void _0024csC(bool p1)
	{
		if (!m_compBasicCtx._0024eGC())
		{
			m_actionCommandCount++;
		}
		if (!p1 && m_compBasicCtx._0024dGC() && !_0024GkC())
		{
			_0024pkC();
		}
		m_env._0024Agd();
		m_compMoveable._0024bQC();
		m_env._0024Ngd();
		_0024Gz();
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		m_env._0024ZFd(battleActorChar, p2: true);
		m_env._0024lgd(null);
		m_env._0024mgd(null);
		bool flag = true;
		if (m_compBasicCtx._0024dGC() && !p1)
		{
			flag = !m_compBasicCtx._0024eGC();
			m_compBasicCtx._0024nPC();
			m_compBasicCtx._0024pPC();
			m_compBasicCtx._0024oPC();
		}
		m_env._0024Wed()._0024iYA();
		if (m_activeSkillId.HasValue)
		{
			m_env._0024Wed().ActiveSkill = m_compSkill._0024piC(m_activeSkillId.Value);
			m_env._0024Wed().ActionInitiatorActiveSkill = m_compSkill._0024piC(m_activeSkillId.Value);
		}
		m_env._0024Wed().ActionInitiator = battleActorChar;
		m_env._0024Wed().CurStage = BattleActionStage.PreActionExec;
		LogicEventDefault p2 = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Battle, LogicEventIDDefine.LogicEventIDDefine_PreActionIncludeExtraMoveExec);
		m_compEventPipe._0024NGC(p2);
		if (flag)
		{
			LogicEventDefault p3 = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Battle, LogicEventIDDefine.LogicEventIDDefine_PreActionExec);
			m_compEventPipe._0024NGC(p3);
		}
	}

	public virtual void _0024CsC(string p1 = "")
	{
		m_compMoveable._0024xJC(null, p1);
		m_compMoveable._0024CQC();
		m_compGridCtx._0024PGC();
		m_compGridCtx._0024QGC();
		m_compGridCtx._0024qGC();
	}

	public bool _0024GkC()
	{
		if (!m_compBasicCtx._0024eGC())
		{
			return m_compBasicCtx._0024DGC();
		}
		return true;
	}

	public void _0024nkC(bool p1 = true)
	{
		if (!p1 || !m_tempIgnoreForceAction)
		{
			m_isNeedForceAction = true;
		}
	}

	public void _0024PkC()
	{
		if (!_0024xn._0024xhC(FightLogicFlag.FightLogicFlag_KeepActionChance))
		{
			m_compBasicCtx._0024KGC();
			m_isActionEnd = true;
			m_iExtraActionMovePointResetParam = 0;
			m_bExtraActionEnable = false;
			m_extraActiveEnable = false;
			m_extraActiveResetGroup = false;
			m_pendingExtraActiveResetGroups.Clear();
			_0024yn.Clear();
		}
	}

	public void _0024qkC(bool p1)
	{
		_0024Yn = p1;
	}

	public bool _0024QkC()
	{
		return _0024Yn;
	}

	public bool _0024rkC()
	{
		return m_bExtraActionEnable;
	}

	public void _0024RkC()
	{
		m_tempIgnoreForceAction = false;
	}

	public void _0024dsC(int p1)
	{
		m_activeSkillId = p1;
	}

	public void _0024DsC()
	{
		m_actionCommandCount = 0;
		m_isActionEnd = false;
		m_bExtraActionEnable = false;
	}

	private void _0024iz(bool p1, bool p2)
	{
		_0024DsC();
		m_compBasicCtx._0024UgC();
		_0024Dz();
		m_extraActiveEnable = false;
		m_extraActiveResetGroup = false;
		m_tempIgnoreForceAction = p1;
		_0024dz(p2);
		m_compBasicCtx._0024tPC();
		foreach (ActorBufBase item in ((BattleActorChar)m_owner)._0024NhC(BufFuncType.BufFuncType_AttachBuf4SelfOnExtraActive))
		{
			if (item is ActorBufTriggerable actorBufTriggerable)
			{
				actorBufTriggerable._0024QlC();
			}
		}
	}

	private void _0024Iz(BattleActorChar p1)
	{
		if (m_pendingExtraActiveResetGroups.Count != 0 && p1 != null)
		{
			if (m_compBasicCtx._0024iGC() || _0024kkC())
			{
				m_pendingExtraActiveResetGroups.Clear();
				return;
			}
			bool p2 = m_pendingExtraActiveResetGroups.Dequeue();
			m_compBasicCtx._0024uPC();
			_0024iz(p1: true, p2);
			m_env._0024dAb(p1, 0, 0);
		}
	}

	public void _0024hkC(bool p1)
	{
		m_isActionEnd = p1;
	}

	public bool _0024HkC()
	{
		return m_isActionEnd;
	}

	protected void _0024jz(bool p1)
	{
		LogicEvent p2 = new LogicEventActionExec(p1);
		m_compEventPipe._0024NGC(p2);
		_0024hz();
		if (m_compBasicCtx._0024eGC())
		{
			return;
		}
		p2 = new LogicEventPostActionExecBeforeExtraSkill();
		m_compEventPipe._0024NGC(p2);
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		if (_0024yn.Any() && !m_owner._0024PtC()._0024iGC())
		{
			ExtraSkillListActionEnd extraSkillListActionEnd = _0024yn.Dequeue();
			ActorBufBase srcBuf = extraSkillListActionEnd.SrcBuf;
			if (srcBuf == null || srcBuf._0024WlC())
			{
				m_env._0024hAb();
				_0024wRC(extraSkillListActionEnd.MovePointResetParam, extraSkillListActionEnd.ExtraSkillIds);
				m_env._0024dAb(battleActorChar, 0, 0);
				m_env._0024hAb();
				return;
			}
		}
		if (!battleActorChar._0024gJC())
		{
			m_compSkill._0024srC();
		}
		p2 = new LogicEventPostActionExec(p1);
		m_compEventPipe._0024NGC(p2);
		m_env._0024OOD(battleActorChar);
		_0024kz();
		_0024LkC();
		m_owner._0024qtC()._0024FqC(1);
		if (m_bExtraActionEnable)
		{
			bool flag = _0024Ibd();
			if (!flag && !_0024xn._0024xhC(FightLogicFlag.FightLogicFlag_BanExtraAction, p2: true))
			{
				m_env._0024hAb();
				_0024VRC(m_iExtraActionMovePointResetParam);
				m_env._0024dAb(battleActorChar, 0, 0);
				m_env._0024hAb();
				m_compBufTriggerProcess._0024GsC();
			}
			else
			{
				m_env._0024oAb(battleActorChar, (!flag) ? ProcessImmuneType.ExtraAction : ProcessImmuneType.ExtraActionCountLimited);
			}
			m_bExtraActionEnable = false;
			if (!flag)
			{
				m_extraActiveEnable = false;
				m_extraActiveResetGroup = false;
			}
		}
	}

	public void _0024Jz()
	{
		if (m_iExtraActionMovePointResetParam != 0)
		{
			m_env._0024hAb();
			_0024fz(m_iExtraActionMovePointResetParam);
			BattleActorChar p = m_owner as BattleActorChar;
			m_env._0024dAb(p, 0, 0);
			m_env._0024hAb();
			m_iExtraActionMovePointResetParam = 0;
		}
	}

	public void _0024LkC()
	{
		FightCtx fightCtx = m_env._0024Wed();
		for (int i = 0; i < fightCtx.ListActorPosChangeAfterActionExec.Count; i++)
		{
			BattleActorBase battleActorBase = fightCtx.ListActorPosChangeAfterActionExec.get_Item(i);
			((IBattleActorCharCompOwner)battleActorBase)._0024OtC()._0024vFd(battleActorBase._0024GGC())?._0024IH(battleActorBase, p2: false);
		}
		fightCtx.ListActorPosChangeAfterActionExec.Clear();
		fightCtx.CanHandlePosChange = false;
	}

	public void _0024kz()
	{
		foreach (ActorBufTurnBackTime item in ((BattleActorBase)m_owner)._0024NhC<ActorBufTurnBackTime>(BufFuncType.BufFuncType_TurnBackTime))
		{
			item._0024QlC();
		}
	}
}
