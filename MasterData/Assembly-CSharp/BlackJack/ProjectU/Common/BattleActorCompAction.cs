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

	private IBattleActorCompBufContainer _0024sn;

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

	private readonly Queue<ExtraSkillListActionEnd> _0024Sn = new Queue<ExtraSkillListActionEnd>();

	private bool _0024tn;

	private List<BufFuncType> _0024Tn = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_CanGuardAttack,
		BufFuncType.BufFuncType_PassiveGuardAttack
	};

	public BattleActorCompAction(IBattleActorCharCompOwner _1)
		: base(_1)
	{
		m_owner = _1;
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		_0024sn = m_owner._0024TsC();
		m_compGridCtx = m_owner._0024ssC();
		m_compMoveable = m_owner._0024msC();
		m_compEventPipe = m_owner._0024QsC();
		m_compSkill = (IBattleActorCompSkill4Char)m_owner._0024UsC();
		m_compFightCtx = m_owner._0024tsC();
		m_compCharCtx = m_owner._0024lsC();
		m_compBufTriggerProcess = m_owner._0024MJC();
		return true;
	}

	public void _0024UQC(bool _1 = false, BattleActorBase _1 = null)
	{
		if (!m_bExtraActionEnable)
		{
			m_compBasicCtx._0024VOC();
			if (!_0024LjC())
			{
				m_extraActiveEnable = true;
				m_extraActiveResetGroup |= _0024YY(_1);
			}
			else
			{
				_0024ez(_1, m_extraActiveResetGroup || _0024YY(_1));
			}
		}
	}

	public void _0024vQC(bool _1 = false, BattleActorBase _1 = null)
	{
		if (m_bExtraActionEnable || !_0024LjC())
		{
			m_pendingExtraActiveResetGroups.Enqueue(_0024YY(_1));
			return;
		}
		m_compBasicCtx._0024VOC();
		_0024ez(_1, m_extraActiveResetGroup || _0024YY(_1));
	}

	private bool _0024YY(BattleActorBase _1)
	{
		if (_1 == null)
		{
			return false;
		}
		BattleActorChar battleActorChar = (BattleActorChar)m_owner;
		BattleActorChar battleActorChar2 = battleActorChar.Master ?? battleActorChar;
		BattleActorBase battleActorBase = _1.Master ?? _1;
		return battleActorChar2._0024AFC() != battleActorBase._0024AFC();
	}

	protected void _0024zY(bool _1)
	{
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		if (!_1)
		{
			if (battleActorChar.Master != null && battleActorChar.Master._0024HFC())
			{
				battleActorChar.Master._0024TjC();
			}
			return;
		}
		BattleActorChar battleActorChar2 = battleActorChar.Master ?? battleActorChar;
		bool flag = false;
		foreach (BattleActorChar item in m_owner._0024qsC()._0024PUC())
		{
			if (item.MasterID == battleActorChar2._0024AFC())
			{
				flag = true;
				if (item._0024HFC())
				{
					item._0024TjC();
				}
			}
		}
		if (((battleActorChar.Master != null) | flag) && battleActorChar2._0024HFC())
		{
			battleActorChar2._0024TjC();
		}
	}

	protected void _0024ZY()
	{
		m_compMoveable._0024bjC(null, "ReCalcMoveData");
		m_compMoveable._0024zpC();
		m_compBasicCtx._0024QOC();
		m_compBasicCtx._0024POC();
	}

	public void _0024VQC(int _1, bool _1 = false)
	{
		if (!m_compBasicCtx._0024iFC() && !m_compSkill._0024iHC())
		{
			m_compMoveable._0024zpC(_0024az(_1), _1 == -2);
			_0024Az(_1, "OnExtraMove");
			if ((m_compMoveable._0024zIC() >= 1000) | _1)
			{
				m_compBasicCtx._0024qOC(Enumerable.Empty<int>());
			}
			m_compBasicCtx._0024UOC();
		}
	}

	protected int _0024az(int _1)
	{
		return _1 switch
		{
			-1 => m_compMoveable._0024zIC(), 
			-2 => m_compMoveable._0024DPC(), 
			-3 => m_compMoveable._0024CjC() * 1000, 
			_ => _1, 
		};
	}

	private void _0024Az(int _1, string _1 = "")
	{
		switch (_1)
		{
		case -1:
		{
			int value3 = m_compMoveable._0024zIC();
			m_compMoveable._0024bjC(value3, $"CheckNeedUpdateCurMovementPoint(-1) fromReason={_1}");
			break;
		}
		case -2:
		{
			int value2 = m_compMoveable._0024ajC();
			m_compMoveable._0024bjC(value2, $"CheckNeedUpdateCurMovementPoint(-2) fromReason={_1}");
			break;
		}
		case -3:
		{
			int value = m_compMoveable._0024CjC() * 1000;
			m_compMoveable._0024bjC(value, $"CheckNeedUpdateCurMovementPoint(-3) fromReason={_1}");
			break;
		}
		default:
			m_compMoveable._0024bjC(_1, $"CheckNeedUpdateCurMovementPoint fromReason={_1}");
			break;
		}
	}

	public void _0024wQC(int _1)
	{
		m_bExtraActionEnable = true;
		m_iExtraActionMovePointResetParam = _1;
	}

	public void _0024WQC(int _1, IEnumerable<int> _1, ActorBufBase _1)
	{
		if (!m_compSkill._0024iHC() && !_0024SjC() && _0024zGC(_1: false))
		{
			ExtraSkillListActionEnd extraSkillListActionEnd = new ExtraSkillListActionEnd();
			extraSkillListActionEnd.MovePointResetParam = _1;
			extraSkillListActionEnd.ExtraSkillIds.AddRange(_1);
			extraSkillListActionEnd.SrcBuf = _1;
			_0024Sn.Enqueue(extraSkillListActionEnd);
		}
	}

	public void _0024xQC(int _1)
	{
		if (m_compBasicCtx._0024vOC())
		{
			if (m_compBasicCtx._0024IFC())
			{
				m_compBasicCtx._0024QOC();
			}
			m_compBasicCtx._0024pOC();
			m_compMoveable._0024zpC(_0024az(_1), _1 == -2);
			_0024Az(_1, "OnExtraAction");
			m_compBasicCtx._0024UOC();
			if (!m_compBasicCtx._0024vOC() && (!m_env._0024lDd() || m_env._0024LDd()))
			{
				MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_MaxExtraActionChance));
			}
		}
	}

	public void _0024bz(int _1)
	{
		m_compMoveable._0024zpC(_0024az(_1), _1 == -2);
		_0024Az(_1, "SetAllImportantMovementPoint");
	}

	public void _0024XQC(int _1, IEnumerable<int> _1)
	{
		if (!m_compSkill._0024iHC())
		{
			if (m_compBasicCtx._0024IFC())
			{
				m_compBasicCtx._0024QOC();
			}
			m_compMoveable._0024zpC(_0024az(_1), _1 == -2);
			_0024Az(_1, "OnExtraSkill");
			m_compBasicCtx._0024qOC(_1);
			m_compBasicCtx._0024UOC();
		}
	}

	public virtual void _0024yQC(int _1)
	{
		ActorSkillBase actorSkillBase = m_compSkill._0024thC(_1);
		if (actorSkillBase != null && actorSkillBase._0024XdA())
		{
			m_compBasicCtx._0024GFC()?._0024xiA(actorSkillBase);
		}
	}

	public virtual void _0024YQC(int _1)
	{
		LogicEventPostCastSkill logicEventPostCastSkill = new LogicEventPostCastSkill(_1);
		m_compEventPipe._0024sFC(logicEventPostCastSkill);
		_0024zQC(_1);
	}

	public void _0024zQC(int _1)
	{
		if (ConfigDataLoader.Instance.IsHomologySkillChildId(_1))
		{
			ActorSkillBase actorSkillBase = m_compSkill._0024thC(_1);
			if (actorSkillBase != null)
			{
				LogicEventHomologySyncBrotherSkillCd logicEventHomologySyncBrotherSkillCd = new LogicEventHomologySyncBrotherSkillCd(_1, actorSkillBase._0024YsC(), actorSkillBase._0024BCA());
				m_compEventPipe._0024sFC(logicEventHomologySyncBrotherSkillCd);
			}
		}
	}

	public virtual void _0024ZQC(bool _1)
	{
		m_env._0024Lfd();
		m_env._0024Udd().CurStage = BattleActionStage.PostActionExec;
		m_tempIgnoreForceAction = false;
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		m_env._0024XEd(battleActorChar, _1: false);
		m_env._0024oDd(battleActorChar);
		_0024fz(_1);
		if (!m_compBasicCtx._0024jFC().Any() && !_0024ojC())
		{
			_0024crC();
		}
		m_env._0024ofd();
		m_env._0024Lfd();
		m_env._0024mfd();
		if (!m_compBasicCtx._0024HFC() || m_compBasicCtx._0024MFC())
		{
			_0024Bz();
			m_env._0024Udd().ActionInitiator = null;
		}
		m_compSkill._0024vqC();
		if (!m_compBasicCtx._0024IFC())
		{
			_0024sn._0024ngC();
		}
		m_env._0024Lfd();
		if (m_compBasicCtx._0024iFC())
		{
			_0024Fz();
		}
		m_compSkill._0024yHC();
		_0024erC("PostActionExec-400");
		_0024dz();
		_0024Dz();
		if (_0024LjC() && m_extraActiveEnable)
		{
			if (!m_bExtraActionEnable)
			{
				m_compBasicCtx._0024VOC();
				_0024ez(_1: true, m_extraActiveResetGroup);
			}
			m_env._0024YZA(battleActorChar, 0, 0);
		}
		if (_0024LjC())
		{
			_0024Ez(battleActorChar);
		}
		m_compMoveable._0024dPC();
	}

	public void _0024arC()
	{
		m_env._0024ODd((BattleActorChar)m_owner);
		m_activeSkillId = null;
		m_env._0024Udd()._0024oyA();
		m_env._0024jfd(null);
		m_env._0024kfd(null);
	}

	public void _0024Bz()
	{
		m_env._0024Udd().CurStage = BattleActionStage.ActionEnd;
		LogicEventDefault logicEventDefault = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Skill, LogicEventIDDefine.LogicEventIDDefine_ActorActionEnd);
		m_owner._0024QsC()._0024sFC(logicEventDefault);
		m_isNeedForceAction = false;
		m_isActionEnd = true;
		_0024arC();
		_0024cz();
		if (!m_compBasicCtx._0024MFC() && !_0024ojC() && !_0024sn._0024BGC(false, true) && !_0024sn._0024bGC(FightLogicFlag.FightLogicFlag_BanActiveSkill) && !m_owner._0024vsC()._0024aiC())
		{
			m_owner._0024vsC()._0024NrC();
		}
	}

	public virtual bool _0024mjC()
	{
		if (m_compCharCtx._0024ZOC())
		{
			return true;
		}
		return _0024sn._0024yPC();
	}

	public virtual bool _0024MjC()
	{
		if (!m_isNeedForceAction)
		{
			return _0024KjC();
		}
		return true;
	}

	public bool _0024njC()
	{
		return _0024sn._0024YPC();
	}

	public virtual bool _0024zGC(bool _1 = true)
	{
		if (_0024sn._0024BGC(_1))
		{
			return false;
		}
		return true;
	}

	public bool _0024NjC()
	{
		return _0024sn._0024zPC();
	}

	public bool _0024ojC()
	{
		return m_isRetreat;
	}

	public void _0024OjC()
	{
		m_isRetreat = true;
		m_env._0024pDd((BattleActorChar)m_owner);
	}

	public void _0024pjC()
	{
		BattleActorChar battleActorChar = (BattleActorChar)m_owner;
		int currHp = battleActorChar.GetCurrHp();
		if (currHp > 0)
		{
			ActorBufTriggerHelper._0024CU(battleActorChar, battleActorChar, currHp);
		}
	}

	public void _0024qjC()
	{
		m_ignoreForceAction = true;
	}

	public bool _0024QjC()
	{
		return m_ignoreForceAction;
	}

	public void _0024ArC()
	{
		m_isRetreat = false;
	}

	public void _0024brC()
	{
	}

	public void _0024BrC()
	{
	}

	public void _0024cz()
	{
		foreach (ActorBufStoreValueBySkillCanBeATrigerSrcFinalDamagePercent item in ((BattleActorBase)m_owner)._0024sgC<ActorBufBase>(BufFuncType.BufFuncType_StoreValueBySkillCanBeATrigerSrcFinalDamagePercent))
		{
			item._0024GS();
		}
	}

	public void _0024Cz()
	{
		foreach (ActorBufAttachBuf4SelfFromAccumulatedMovement item in ((BattleActorBase)m_owner)._0024RgC(BufFuncType.BufFuncType_AttachBuf4SelfFromAccumulatedMovement))
		{
			item._0024Bk();
		}
	}

	public void _0024crC()
	{
		foreach (BattleActorChar item in m_owner._0024qsC()._0024PUC())
		{
			foreach (ActorBufBase item2 in item._0024TgC(_0024Tn))
			{
				if (item2 is ActorBufCanGuardAttack actorBufCanGuardAttack)
				{
					actorBufCanGuardAttack._0024tkC();
					actorBufCanGuardAttack._0024sKC();
				}
			}
		}
	}

	public void _0024CrC()
	{
		_0024Sn.Clear();
	}

	public void _0024dz()
	{
		if (m_owner is BattleActorChar battleActorChar)
		{
			battleActorChar._0024VI(battleActorChar._0024TFC(), battleActorChar._0024SFC());
		}
	}

	public void _0024Dz()
	{
		if (m_owner is BattleActorChar battleActorChar)
		{
			battleActorChar._0024yI();
		}
	}

	public virtual void _0024drC()
	{
		m_owner._0024TsC()._0024IqC();
	}

	public virtual void _0024DrC(bool _1)
	{
		m_env._0024YEd();
		m_compMoveable._0024CPC();
		m_env._0024Lfd();
		_0024Cz();
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		m_env._0024XEd(battleActorChar, _1: true);
		m_env._0024jfd(null);
		m_env._0024kfd(null);
		bool flag = true;
		if (m_compBasicCtx._0024HFC() && !_1)
		{
			flag = !m_compBasicCtx._0024IFC();
			m_compBasicCtx._0024OOC();
			m_compBasicCtx._0024QOC();
			m_compBasicCtx._0024POC();
		}
		m_env._0024Udd()._0024oyA();
		if (m_activeSkillId.HasValue)
		{
			m_env._0024Udd().ActiveSkill = m_compSkill._0024thC(m_activeSkillId.Value);
			m_env._0024Udd().ActionInitiatorActiveSkill = m_compSkill._0024thC(m_activeSkillId.Value);
		}
		m_env._0024Udd().ActionInitiator = battleActorChar;
		m_env._0024Udd().CurStage = BattleActionStage.PreActionExec;
		LogicEventDefault logicEventDefault = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Battle, LogicEventIDDefine.LogicEventIDDefine_PreActionIncludeExtraMoveExec);
		m_compEventPipe._0024sFC(logicEventDefault);
		if (flag)
		{
			LogicEventDefault logicEventDefault2 = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Battle, LogicEventIDDefine.LogicEventIDDefine_PreActionExec);
			m_compEventPipe._0024sFC(logicEventDefault2);
		}
	}

	public virtual void _0024erC(string _1 = "")
	{
		m_compMoveable._0024bjC(null, _1);
		m_compMoveable._0024ePC();
		m_compGridCtx._0024uFC();
		m_compGridCtx._0024vFC();
		m_compGridCtx._0024UFC();
	}

	public bool _0024KjC()
	{
		if (!m_compBasicCtx._0024IFC())
		{
			return m_compBasicCtx._0024iFC();
		}
		return true;
	}

	public void _0024rjC(bool _1 = true)
	{
		if (!_1 || !m_tempIgnoreForceAction)
		{
			m_isNeedForceAction = true;
		}
	}

	public void _0024RjC()
	{
		if (!_0024sn._0024bGC(FightLogicFlag.FightLogicFlag_KeepActionChance))
		{
			m_compBasicCtx._0024pFC();
			m_isActionEnd = true;
			m_iExtraActionMovePointResetParam = 0;
			m_bExtraActionEnable = false;
			m_extraActiveEnable = false;
			m_extraActiveResetGroup = false;
			m_pendingExtraActiveResetGroups.Clear();
			_0024Sn.Clear();
		}
	}

	public void _0024sjC(bool _1)
	{
		_0024tn = _1;
	}

	public bool _0024SjC()
	{
		return _0024tn;
	}

	public bool _0024tjC()
	{
		return m_bExtraActionEnable;
	}

	public void _0024TjC()
	{
		m_tempIgnoreForceAction = false;
	}

	public void _0024ErC(int _1)
	{
		m_activeSkillId = _1;
	}

	public void _0024frC()
	{
		m_isActionEnd = false;
		m_bExtraActionEnable = false;
	}

	private void _0024ez(bool _1, bool _1)
	{
		_0024frC();
		m_compBasicCtx._0024zfC();
		_0024ZY();
		m_extraActiveEnable = false;
		m_extraActiveResetGroup = false;
		m_tempIgnoreForceAction = _1;
		_0024zY(_1);
		m_compBasicCtx._0024UOC();
		foreach (ActorBufBase item in ((BattleActorChar)m_owner)._0024RgC(BufFuncType.BufFuncType_AttachBuf4SelfOnExtraActive))
		{
			if (item is ActorBufTriggerable actorBufTriggerable)
			{
				actorBufTriggerable._0024tkC();
			}
		}
	}

	private void _0024Ez(BattleActorChar _1)
	{
		if (m_pendingExtraActiveResetGroups.Count != 0 && _1 != null)
		{
			if (m_compBasicCtx._0024MFC() || _0024ojC())
			{
				m_pendingExtraActiveResetGroups.Clear();
				return;
			}
			bool flag = m_pendingExtraActiveResetGroups.Dequeue();
			m_compBasicCtx._0024VOC();
			_0024ez(_1: true, flag);
			m_env._0024YZA(_1, 0, 0);
		}
	}

	public void _0024ljC(bool _1)
	{
		m_isActionEnd = _1;
	}

	public bool _0024LjC()
	{
		return m_isActionEnd;
	}

	protected void _0024fz(bool _1)
	{
		LogicEvent logicEvent = new LogicEventActionExec(_1);
		m_compEventPipe._0024sFC(logicEvent);
		_0024dz();
		if (m_compBasicCtx._0024IFC())
		{
			return;
		}
		logicEvent = new LogicEventPostActionExecBeforeExtraSkill();
		m_compEventPipe._0024sFC(logicEvent);
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		if (_0024Sn.Any() && !m_owner._0024rsC()._0024MFC())
		{
			ExtraSkillListActionEnd extraSkillListActionEnd = _0024Sn.Dequeue();
			ActorBufBase srcBuf = extraSkillListActionEnd.SrcBuf;
			if (srcBuf == null || srcBuf._0024zkC())
			{
				m_env._0024Cab();
				_0024XQC(extraSkillListActionEnd.MovePointResetParam, extraSkillListActionEnd.ExtraSkillIds);
				m_env._0024YZA(battleActorChar, 0, 0);
				m_env._0024Cab();
				return;
			}
		}
		if (!battleActorChar._0024kIC())
		{
			m_compSkill._0024TqC();
		}
		logicEvent = new LogicEventPostActionExec(_1);
		m_compEventPipe._0024sFC(logicEvent);
		_0024gz();
		_0024PjC();
		m_owner._0024RsC()._0024hpC(1);
		if (m_bExtraActionEnable)
		{
			if (!_0024sn._0024bGC(FightLogicFlag.FightLogicFlag_BanExtraAction, _1: true))
			{
				m_env._0024Cab();
				_0024xQC(m_iExtraActionMovePointResetParam);
				m_env._0024YZA(battleActorChar, 0, 0);
				m_env._0024Cab();
				m_compBufTriggerProcess._0024irC();
			}
			else
			{
				m_env._0024Jab(battleActorChar, ProcessImmuneType.ExtraAction);
			}
			m_bExtraActionEnable = false;
			m_extraActiveEnable = false;
			m_extraActiveResetGroup = false;
		}
	}

	public void _0024Fz()
	{
		if (m_iExtraActionMovePointResetParam != 0)
		{
			m_env._0024Cab();
			_0024bz(m_iExtraActionMovePointResetParam);
			BattleActorChar battleActorChar = m_owner as BattleActorChar;
			m_env._0024YZA(battleActorChar, 0, 0);
			m_env._0024Cab();
			m_iExtraActionMovePointResetParam = 0;
		}
	}

	public void _0024PjC()
	{
		FightCtx fightCtx = m_env._0024Udd();
		for (int i = 0; i < fightCtx.ListActorPosChangeAfterActionExec.Count; i++)
		{
			BattleActorBase battleActorBase = fightCtx.ListActorPosChangeAfterActionExec.get_Item(i);
			((IBattleActorCharCompOwner)battleActorBase)._0024qsC()._0024tEd(battleActorBase._0024lFC())?._0024IH(battleActorBase, _1: false);
		}
		fightCtx.ListActorPosChangeAfterActionExec.Clear();
		fightCtx.CanHandlePosChange = false;
	}

	public void _0024gz()
	{
		foreach (ActorBufTurnBackTime item in ((BattleActorBase)m_owner)._0024RgC<ActorBufTurnBackTime>(BufFuncType.BufFuncType_TurnBackTime))
		{
			item._0024tkC();
		}
	}
}
