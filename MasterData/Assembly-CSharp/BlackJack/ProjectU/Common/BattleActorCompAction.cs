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

	private IBattleActorCompBufContainer _0024Wn;

	protected IBattleActorCompFightCtx m_compFightCtx;

	protected IBattleActorCompCharCtx m_compCharCtx;

	protected IBattleActorCompBufTriggerProcess m_compBufTriggerProcess;

	protected new IBattleActorCharCompOwner m_owner;

	protected bool m_isActionEnd;

	protected bool m_isRetreat;

	protected int m_iExtraActionMovePointResetParam;

	protected bool m_bExtraActionEnable;

	protected bool m_extraActiveEnable;

	protected bool m_extraActiveResetGroup;

	protected readonly Queue<bool> m_pendingExtraActiveResetGroups = new Queue<bool>();

	protected bool m_isNeedForceAction;

	protected bool m_ignoreForceAction;

	protected bool m_tempIgnoreForceAction;

	protected int? m_activeSkillId;

	private readonly Queue<ExtraSkillListActionEnd> _0024xn = new Queue<ExtraSkillListActionEnd>();

	private bool _0024Xn;

	private List<BufFuncType> _0024yn = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_CanGuardAttack,
		BufFuncType.BufFuncType_PassiveGuardAttack
	};

	public BattleActorCompAction(IBattleActorCharCompOwner _1)
		: base(_1)
	{
		m_owner = _1;
	}

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		_0024Wn = m_owner._0024WNC();
		m_compGridCtx = m_owner._0024vNC();
		m_compMoveable = m_owner._0024pNC();
		m_compEventPipe = m_owner._0024TNC();
		m_compSkill = (IBattleActorCompSkill4Char)m_owner._0024XNC();
		m_compFightCtx = m_owner._0024wNC();
		m_compCharCtx = m_owner._0024oNC();
		m_compBufTriggerProcess = m_owner._0024qfC();
		return true;
	}

	public void _0024ymC(bool _1 = false, BattleActorBase _1 = null)
	{
		if (!m_bExtraActionEnable)
		{
			m_compBasicCtx._0024zkC();
			if (!_0024PEC())
			{
				m_extraActiveEnable = true;
				m_extraActiveResetGroup |= _0024az(_1);
			}
			else
			{
				_0024Fz(_1, m_extraActiveResetGroup || _0024az(_1));
			}
		}
	}

	public void _0024YmC(bool _1 = false, BattleActorBase _1 = null)
	{
		if (m_bExtraActionEnable || !_0024PEC())
		{
			m_pendingExtraActiveResetGroups.Enqueue(_0024az(_1));
			return;
		}
		m_compBasicCtx._0024zkC();
		_0024Fz(_1, m_extraActiveResetGroup || _0024az(_1));
	}

	private bool _0024az(BattleActorBase _1)
	{
		if (_1 == null)
		{
			return false;
		}
		BattleActorChar battleActorChar = (BattleActorChar)m_owner;
		BattleActorChar battleActorChar2 = battleActorChar.Master ?? battleActorChar;
		BattleActorBase battleActorBase = _1.Master ?? _1;
		return battleActorChar2._0024EbC() != battleActorBase._0024EbC();
	}

	protected void _0024Az(bool _1)
	{
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		if (!_1)
		{
			if (battleActorChar.Master != null && battleActorChar.Master._0024LbC())
			{
				battleActorChar.Master._0024XEC();
			}
			return;
		}
		BattleActorChar battleActorChar2 = battleActorChar.Master ?? battleActorChar;
		bool flag = false;
		foreach (BattleActorChar item in m_owner._0024tNC()._0024nqC())
		{
			if (item.MasterID == battleActorChar2._0024EbC())
			{
				flag = true;
				if (item._0024LbC())
				{
					item._0024XEC();
				}
			}
		}
		if (((battleActorChar.Master != null) | flag) && battleActorChar2._0024LbC())
		{
			battleActorChar2._0024XEC();
		}
	}

	protected void _0024bz()
	{
		m_compMoveable._0024fEC(null, "ReCalcMoveData");
		m_compMoveable._0024ClC();
		m_compBasicCtx._0024ukC();
		m_compBasicCtx._0024tkC();
	}

	public void _0024zmC(int _1, bool _1 = false)
	{
		if (!m_compBasicCtx._0024mbC() && !m_compSkill._0024MdC())
		{
			m_compMoveable._0024ClC(_0024Bz(_1), _1 == -2);
			_0024cz(_1, "OnExtraMove");
			if ((m_compMoveable._0024dEC() >= 1000) | _1)
			{
				m_compBasicCtx._0024TkC(Enumerable.Empty<int>());
			}
			m_compBasicCtx._0024ykC();
		}
	}

	protected int _0024Bz(int _1)
	{
		return _1 switch
		{
			-1 => m_compMoveable._0024dEC(), 
			-2 => m_compMoveable._0024hlC(), 
			-3 => m_compMoveable._0024GEC() * 1000, 
			_ => _1, 
		};
	}

	private void _0024cz(int _1, string _1 = "")
	{
		switch (_1)
		{
		case -1:
		{
			int value3 = m_compMoveable._0024dEC();
			m_compMoveable._0024fEC(value3, $"CheckNeedUpdateCurMovementPoint(-1) fromReason={_1}");
			break;
		}
		case -2:
		{
			int value2 = m_compMoveable._0024eEC();
			m_compMoveable._0024fEC(value2, $"CheckNeedUpdateCurMovementPoint(-2) fromReason={_1}");
			break;
		}
		case -3:
		{
			int value = m_compMoveable._0024GEC() * 1000;
			m_compMoveable._0024fEC(value, $"CheckNeedUpdateCurMovementPoint(-3) fromReason={_1}");
			break;
		}
		default:
			m_compMoveable._0024fEC(_1, $"CheckNeedUpdateCurMovementPoint fromReason={_1}");
			break;
		}
	}

	public void _0024ZmC(int _1)
	{
		m_bExtraActionEnable = true;
		m_iExtraActionMovePointResetParam = _1;
	}

	public void _0024aMC(int _1, IEnumerable<int> _1, ActorBufBase _1)
	{
		if (!m_compSkill._0024MdC() && !_0024WEC() && _0024DCC(_1: false))
		{
			ExtraSkillListActionEnd extraSkillListActionEnd = new ExtraSkillListActionEnd();
			extraSkillListActionEnd.MovePointResetParam = _1;
			extraSkillListActionEnd.ExtraSkillIds.AddRange(_1);
			extraSkillListActionEnd.SrcBuf = _1;
			_0024xn.Enqueue(extraSkillListActionEnd);
		}
	}

	public void _0024AMC(int _1)
	{
		if (m_compBasicCtx._0024YkC())
		{
			if (m_compBasicCtx._0024MbC())
			{
				m_compBasicCtx._0024ukC();
			}
			m_compBasicCtx._0024SkC();
			m_compMoveable._0024ClC(_0024Bz(_1), _1 == -2);
			_0024cz(_1, "OnExtraAction");
			m_compBasicCtx._0024ykC();
			if (!m_compBasicCtx._0024YkC() && (!m_env._0024jzC() || m_env._0024JzC()))
			{
				MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_MaxExtraActionChance));
			}
		}
	}

	public void _0024Cz(int _1)
	{
		m_compMoveable._0024ClC(_0024Bz(_1), _1 == -2);
		_0024cz(_1, "SetAllImportantMovementPoint");
	}

	public void _0024bMC(int _1, IEnumerable<int> _1)
	{
		if (!m_compSkill._0024MdC())
		{
			if (m_compBasicCtx._0024MbC())
			{
				m_compBasicCtx._0024ukC();
			}
			m_compMoveable._0024ClC(_0024Bz(_1), _1 == -2);
			_0024cz(_1, "OnExtraSkill");
			m_compBasicCtx._0024TkC(_1);
			m_compBasicCtx._0024ykC();
		}
	}

	public virtual void _0024BMC(int _1)
	{
		ActorSkillBase actorSkillBase = m_compSkill._0024XCC(_1);
		if (actorSkillBase != null && actorSkillBase._0024aDA())
		{
			m_compBasicCtx._0024KbC()?._0024AIA(actorSkillBase);
		}
	}

	public virtual void _0024cMC(int _1)
	{
		LogicEventPostCastSkill logicEventPostCastSkill = new LogicEventPostCastSkill(_1);
		m_compEventPipe._0024wbC(logicEventPostCastSkill);
		_0024CMC(_1);
	}

	public void _0024CMC(int _1)
	{
		if (ConfigDataLoader.Instance.IsHomologySkillChildId(_1))
		{
			ActorSkillBase actorSkillBase = m_compSkill._0024XCC(_1);
			if (actorSkillBase != null)
			{
				LogicEventHomologySyncBrotherSkillCd logicEventHomologySyncBrotherSkillCd = new LogicEventHomologySyncBrotherSkillCd(_1, actorSkillBase._0024BoC(), actorSkillBase._0024eCA());
				m_compEventPipe._0024wbC(logicEventHomologySyncBrotherSkillCd);
			}
		}
	}

	public virtual void _0024dMC(bool _1)
	{
		m_env._0024JAd();
		m_env._0024SYC().CurStage = BattleActionStage.PostActionExec;
		m_tempIgnoreForceAction = false;
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		m_env._0024Vad(battleActorChar, _1: false);
		m_env._0024mzC(battleActorChar);
		_0024Gz(_1);
		if (!m_compBasicCtx._0024nbC().Any() && !_0024sEC())
		{
			_0024FMC();
		}
		m_env._0024mAd();
		m_env._0024JAd();
		m_env._0024kAd();
		if (!m_compBasicCtx._0024LbC() || m_compBasicCtx._0024QbC())
		{
			_0024dz();
			m_env._0024SYC().ActionInitiator = null;
		}
		m_compSkill._0024YLC();
		if (!m_compBasicCtx._0024MbC())
		{
			_0024Wn._0024RBC();
		}
		m_env._0024JAd();
		if (m_compBasicCtx._0024mbC())
		{
			_0024hz();
		}
		m_compSkill._0024CDC();
		_0024HMC("PostActionExec-400");
		_0024Ez();
		_0024fz();
		if (_0024PEC() && m_extraActiveEnable)
		{
			if (!m_bExtraActionEnable)
			{
				m_compBasicCtx._0024zkC();
				_0024Fz(_1: true, m_extraActiveResetGroup);
			}
			m_env._0024xZA(battleActorChar, 0, 0);
		}
		if (_0024PEC())
		{
			_0024gz(battleActorChar);
		}
		m_compMoveable._0024GlC();
	}

	public void _0024DMC()
	{
		m_env._0024MzC((BattleActorChar)m_owner);
		m_activeSkillId = null;
		m_env._0024SYC()._0024MyA();
		m_env._0024hAd(null);
		m_env._0024iAd(null);
	}

	public void _0024dz()
	{
		m_env._0024SYC().CurStage = BattleActionStage.ActionEnd;
		LogicEventDefault logicEventDefault = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Skill, LogicEventIDDefine.LogicEventIDDefine_ActorActionEnd);
		m_owner._0024TNC()._0024wbC(logicEventDefault);
		m_isNeedForceAction = false;
		m_isActionEnd = true;
		_0024DMC();
		_0024Dz();
		if (!m_compBasicCtx._0024QbC() && !_0024sEC() && !_0024Wn._0024gcC(false, true) && !_0024Wn._0024FcC(FightLogicFlag.FightLogicFlag_BanActiveSkill) && !m_owner._0024yNC()._0024EDC())
		{
			m_owner._0024yNC()._0024rMC();
		}
	}

	public virtual bool _0024qEC()
	{
		if (m_compCharCtx._0024dKC())
		{
			return true;
		}
		return _0024Wn._0024BLC();
	}

	public virtual bool _0024QEC()
	{
		if (!m_isNeedForceAction)
		{
			return _0024OEC();
		}
		return true;
	}

	public bool _0024rEC()
	{
		return _0024Wn._0024cLC();
	}

	public virtual bool _0024DCC(bool _1 = true)
	{
		if (_0024Wn._0024gcC(_1))
		{
			return false;
		}
		return true;
	}

	public bool _0024REC()
	{
		return _0024Wn._0024CLC();
	}

	public bool _0024sEC()
	{
		return m_isRetreat;
	}

	public void _0024SEC()
	{
		m_isRetreat = true;
		m_env._0024nzC((BattleActorChar)m_owner);
	}

	public void _0024tEC()
	{
		BattleActorChar battleActorChar = (BattleActorChar)m_owner;
		int currHp = battleActorChar.GetCurrHp();
		if (currHp > 0)
		{
			ActorBufTriggerHelper._0024dU(battleActorChar, battleActorChar, currHp);
		}
	}

	public void _0024uEC()
	{
		m_ignoreForceAction = true;
	}

	public bool _0024UEC()
	{
		return m_ignoreForceAction;
	}

	public void _0024eMC()
	{
		m_isRetreat = false;
	}

	public void _0024EMC()
	{
	}

	public void _0024fMC()
	{
	}

	public void _0024Dz()
	{
		foreach (ActorBufStoreValueBySkillCanBeATrigerSrcFinalDamagePercent item in ((BattleActorBase)m_owner)._0024WBC<ActorBufBase>(BufFuncType.BufFuncType_StoreValueBySkillCanBeATrigerSrcFinalDamagePercent))
		{
			item._0024hS();
		}
	}

	public void _0024ez()
	{
		foreach (ActorBufAttachBuf4SelfFromAccumulatedMovement item in ((BattleActorBase)m_owner)._0024wBC(BufFuncType.BufFuncType_AttachBuf4SelfFromAccumulatedMovement))
		{
			item._0024Bk();
		}
	}

	public void _0024FMC()
	{
		foreach (BattleActorChar item in m_owner._0024tNC()._0024nqC())
		{
			foreach (ActorBufBase item2 in item._0024yBC(_0024yn))
			{
				if (item2 is ActorBufCanGuardAttack actorBufCanGuardAttack)
				{
					actorBufCanGuardAttack._0024WFC();
					actorBufCanGuardAttack._0024VgC();
				}
			}
		}
	}

	public void _0024gMC()
	{
		_0024xn.Clear();
	}

	public void _0024Ez()
	{
		if (m_owner is BattleActorChar battleActorChar)
		{
			battleActorChar._0024VI(battleActorChar._0024XbC(), battleActorChar._0024WbC());
		}
	}

	public void _0024fz()
	{
		if (m_owner is BattleActorChar battleActorChar)
		{
			battleActorChar._0024yI();
		}
	}

	public virtual void _0024GMC()
	{
		m_owner._0024WNC()._0024mLC();
	}

	public virtual void _0024hMC(bool _1)
	{
		m_env._0024Wad();
		m_compMoveable._0024glC();
		m_env._0024JAd();
		_0024ez();
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		m_env._0024Vad(battleActorChar, _1: true);
		m_env._0024hAd(null);
		m_env._0024iAd(null);
		bool flag = true;
		if (m_compBasicCtx._0024LbC() && !_1)
		{
			flag = !m_compBasicCtx._0024MbC();
			m_compBasicCtx._0024skC();
			m_compBasicCtx._0024ukC();
			m_compBasicCtx._0024tkC();
		}
		m_env._0024SYC()._0024MyA();
		if (m_activeSkillId.HasValue)
		{
			m_env._0024SYC().ActiveSkill = m_compSkill._0024XCC(m_activeSkillId.Value);
			m_env._0024SYC().ActionInitiatorActiveSkill = m_compSkill._0024XCC(m_activeSkillId.Value);
		}
		m_env._0024SYC().ActionInitiator = battleActorChar;
		m_env._0024SYC().CurStage = BattleActionStage.PreActionExec;
		LogicEventDefault logicEventDefault = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Battle, LogicEventIDDefine.LogicEventIDDefine_PreActionIncludeExtraMoveExec);
		m_compEventPipe._0024wbC(logicEventDefault);
		if (flag)
		{
			LogicEventDefault logicEventDefault2 = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Battle, LogicEventIDDefine.LogicEventIDDefine_PreActionExec);
			m_compEventPipe._0024wbC(logicEventDefault2);
		}
	}

	public virtual void _0024HMC(string _1 = "")
	{
		m_compMoveable._0024fEC(null, _1);
		m_compMoveable._0024HlC();
		m_compGridCtx._0024ybC();
		m_compGridCtx._0024zbC();
		m_compGridCtx._0024YbC();
	}

	public bool _0024OEC()
	{
		if (!m_compBasicCtx._0024MbC())
		{
			return m_compBasicCtx._0024mbC();
		}
		return true;
	}

	public void _0024vEC(bool _1 = true)
	{
		if (!_1 || !m_tempIgnoreForceAction)
		{
			m_isNeedForceAction = true;
		}
	}

	public void _0024VEC()
	{
		if (!_0024Wn._0024FcC(FightLogicFlag.FightLogicFlag_KeepActionChance))
		{
			m_compBasicCtx._0024tbC();
			m_isActionEnd = true;
			m_iExtraActionMovePointResetParam = 0;
			m_bExtraActionEnable = false;
			m_extraActiveEnable = false;
			m_extraActiveResetGroup = false;
			m_pendingExtraActiveResetGroups.Clear();
			_0024xn.Clear();
		}
	}

	public void _0024wEC(bool _1)
	{
		_0024Xn = _1;
	}

	public bool _0024WEC()
	{
		return _0024Xn;
	}

	public bool _0024xEC()
	{
		return m_bExtraActionEnable;
	}

	public void _0024XEC()
	{
		m_tempIgnoreForceAction = false;
	}

	public void _0024iMC(int _1)
	{
		m_activeSkillId = _1;
	}

	public void _0024IMC()
	{
		m_isActionEnd = false;
		m_bExtraActionEnable = false;
	}

	private void _0024Fz(bool _1, bool _1)
	{
		_0024IMC();
		m_compBasicCtx._0024dbC();
		_0024bz();
		m_extraActiveEnable = false;
		m_extraActiveResetGroup = false;
		m_tempIgnoreForceAction = _1;
		_0024Az(_1);
		m_compBasicCtx._0024ykC();
		foreach (ActorBufBase item in ((BattleActorChar)m_owner)._0024wBC(BufFuncType.BufFuncType_AttachBuf4SelfOnExtraActive))
		{
			if (item is ActorBufTriggerable actorBufTriggerable)
			{
				actorBufTriggerable._0024WFC();
			}
		}
	}

	private void _0024gz(BattleActorChar _1)
	{
		if (m_pendingExtraActiveResetGroups.Count != 0 && _1 != null)
		{
			if (m_compBasicCtx._0024QbC() || _0024sEC())
			{
				m_pendingExtraActiveResetGroups.Clear();
				return;
			}
			bool flag = m_pendingExtraActiveResetGroups.Dequeue();
			m_compBasicCtx._0024zkC();
			_0024Fz(_1: true, flag);
			m_env._0024xZA(_1, 0, 0);
		}
	}

	public void _0024pEC(bool _1)
	{
		m_isActionEnd = _1;
	}

	public bool _0024PEC()
	{
		return m_isActionEnd;
	}

	protected void _0024Gz(bool _1)
	{
		LogicEvent logicEvent = new LogicEventActionExec(_1);
		m_compEventPipe._0024wbC(logicEvent);
		_0024Ez();
		if (m_compBasicCtx._0024MbC())
		{
			return;
		}
		logicEvent = new LogicEventPostActionExecBeforeExtraSkill();
		m_compEventPipe._0024wbC(logicEvent);
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		if (_0024xn.Any() && !m_owner._0024uNC()._0024QbC())
		{
			ExtraSkillListActionEnd extraSkillListActionEnd = _0024xn.Dequeue();
			ActorBufBase srcBuf = extraSkillListActionEnd.SrcBuf;
			if (srcBuf == null || srcBuf._0024CgC())
			{
				m_env._0024bab();
				_0024bMC(extraSkillListActionEnd.MovePointResetParam, extraSkillListActionEnd.ExtraSkillIds);
				m_env._0024xZA(battleActorChar, 0, 0);
				m_env._0024bab();
				return;
			}
		}
		if (!battleActorChar._0024OeC())
		{
			m_compSkill._0024xLC();
		}
		logicEvent = new LogicEventPostActionExec(_1);
		m_compEventPipe._0024wbC(logicEvent);
		_0024Hz();
		_0024TEC();
		m_owner._0024UNC()._0024KKC(1);
		if (m_bExtraActionEnable)
		{
			if (!_0024Wn._0024FcC(FightLogicFlag.FightLogicFlag_BanExtraAction, _1: true))
			{
				m_env._0024bab();
				_0024AMC(m_iExtraActionMovePointResetParam);
				m_env._0024xZA(battleActorChar, 0, 0);
				m_env._0024bab();
				m_compBufTriggerProcess._0024LMC();
			}
			else
			{
				m_env._0024iab(battleActorChar, ProcessImmuneType.ExtraAction);
			}
			m_bExtraActionEnable = false;
			m_extraActiveEnable = false;
			m_extraActiveResetGroup = false;
		}
	}

	public void _0024hz()
	{
		if (m_iExtraActionMovePointResetParam != 0)
		{
			m_env._0024bab();
			_0024Cz(m_iExtraActionMovePointResetParam);
			BattleActorChar battleActorChar = m_owner as BattleActorChar;
			m_env._0024xZA(battleActorChar, 0, 0);
			m_env._0024bab();
			m_iExtraActionMovePointResetParam = 0;
		}
	}

	public void _0024TEC()
	{
		FightCtx fightCtx = m_env._0024SYC();
		for (int i = 0; i < fightCtx.ListActorPosChangeAfterActionExec.Count; i++)
		{
			BattleActorBase battleActorBase = fightCtx.ListActorPosChangeAfterActionExec.get_Item(i);
			((IBattleActorCharCompOwner)battleActorBase)._0024tNC()._0024rad(battleActorBase._0024pbC())?._0024iH(battleActorBase, _1: false);
		}
		fightCtx.ListActorPosChangeAfterActionExec.Clear();
		fightCtx.CanHandlePosChange = false;
	}

	public void _0024Hz()
	{
		foreach (ActorBufTurnBackTime item in ((BattleActorBase)m_owner)._0024wBC<ActorBufTurnBackTime>(BufFuncType.BufFuncType_TurnBackTime))
		{
			item._0024WFC();
		}
	}
}
