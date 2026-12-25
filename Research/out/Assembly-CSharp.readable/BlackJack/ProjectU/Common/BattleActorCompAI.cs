using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;
using ProjectU.BT;
using ProjectU.LogicBase.Utility;
using behaviac;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompAI : BattleActorCompBase, IBattleActorCompAI, IBattleActorComp, ICommonActorComp, IBattleActorAI, IAIAgent, ICastSkillAIAgent, IPredictSkillAIAgent, ILogicEventListener
{
	protected ICommonActorBasic m_compBasicCommon;

	protected IBattleActorCompAction m_compAction;

	protected IBattleActorCompCmdExec m_compCmdExec;

	protected IBattleActorCompMoveable m_compMoveable;

	protected IBattleActorCompCharCtx m_compCharCtx;

	protected IBattleActorCompPathFind m_compPathFind;

	protected IBattleActorCompSkill4Char m_compSkill4Char;

	private IBattleActorCompGridCtx _0024hN;

	private AIAgent _0024HN;

	protected string m_initBtName;

	protected string m_currentBtName;

	private TeamMemberAIType _0024iN;

	protected FightCmd m_genAIFightCmd;

	private bool _0024IN;

	private bool _0024jN;

	private BattleGrid _0024JN;

	private BattleActorChar _0024kN;

	private BattleActorChar _0024KN;

	private bool _0024lN;

	private bool _0024LN;

	private readonly List<BattleGrid> _0024mN = new List<BattleGrid>();

	private BattleTeamType _0024MN;

	private int _0024nN;

	private int _0024NN;

	private bool _0024oN;

	private int _0024ON;

	private int _0024pN;

	private bool _0024PN;

	private List<BattleActorChar> _0024qN = new List<BattleActorChar>();

	private int _0024QN;

	private readonly List<ActorSkillBase> _0024rN = new List<ActorSkillBase>();

	private readonly List<ActorSkillBase> _0024RN = new List<ActorSkillBase>();

	protected Dictionary<long, SkillCastPreview> m_skillCastPreviews = new Dictionary<long, SkillCastPreview>();

	private static List<SkillCastPreview> _0024sN = new List<SkillCastPreview>();

	private static HashSet<SkillGroup> _0024SN = new HashSet<SkillGroup>
	{
		SkillGroup.SkillGroup_HealAndConvertSummon,
		SkillGroup.SkillGroup_AOEAttack,
		SkillGroup.SkillGroup_AOEDisperseBuff,
		SkillGroup.SkillGroup_AOEDisperseDebuff,
		SkillGroup.SkillGroup_AOEEnhance,
		SkillGroup.SkillGroup_AOEHeal,
		SkillGroup.SkillGroup_AOEMinusCoolDown,
		SkillGroup.SkillGroup_AOEWeak,
		SkillGroup.SkillGroup_ActiveAgin,
		SkillGroup.SkillGroup_Aura,
		SkillGroup.SkillGroup_BossAOE,
		SkillGroup.SkillGroup_CooperateAttack,
		SkillGroup.SkillGroup_CooperateEnhance,
		SkillGroup.SkillGroup_DamageShare,
		SkillGroup.SkillGroup_Protected,
		SkillGroup.SkillGroup_SelfEnhance,
		SkillGroup.SkillGroup_Show,
		SkillGroup.SkillGroup_SingleArmorEnhance,
		SkillGroup.SkillGroup_SingleAttack,
		SkillGroup.SkillGroup_SingleAttackEnhance,
		SkillGroup.SkillGroup_SingleDisperseBuff,
		SkillGroup.SkillGroup_SingleDisperseDebuff,
		SkillGroup.SkillGroup_SingleHeal,
		SkillGroup.SkillGroup_SingleMinusCoolDown,
		SkillGroup.SkillGroup_SingleWeak,
		SkillGroup.SkillGroup_Summon,
		SkillGroup.SkillGroup_Traction,
		SkillGroup.SkillGroup_FacilitieWeak,
		SkillGroup.SkillGroup_FacilitieEnhance,
		SkillGroup.SkillGroup_Teleport
	};

	private static List<SkillFuncType> _0024tN = new List<SkillFuncType> { SkillFuncType.SkillFuncType_PurchaseItem };

	protected List<BattleGrid> m_stayableGrids = new List<BattleGrid>();

	protected List<BattleGrid> m_maxCostStayableGrids = new List<BattleGrid>();

	private bool _0024TN;

	protected Dictionary<BattleGrid, int> m_stayableGrid2Costs = new Dictionary<BattleGrid, int>();

	protected List<BattleGrid> m_stayableGridsIngoreCost = new List<BattleGrid>();

	private bool _0024uN;

	protected Dictionary<BattleGrid, int> m_stayableGrid2CostsIngoreCost = new Dictionary<BattleGrid, int>();

	private bool _0024UN;

	private readonly List<ActorSkillBase> _0024vN = new List<ActorSkillBase>();

	private SkillPredictInfo _0024VN;

	private int _0024wN;

	private bool _0024WN;

	private bool _0024xN;

	private bool _0024XN;

	private PredictSkillAIAgent _0024yN;

	public static string PredictBTNameSuffix = "PS";

	private readonly HashSet<int> _0024YN = new HashSet<int>();

	private int _0024zN;

	public BattleActorCompAI(IBattleActorCompOwner p1, string p2)
		: base(p1)
	{
		m_initBtName = p2;
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		m_compBasicCommon = m_owner._0024UHd();
		m_compPathFind = m_owner._0024rtC();
		m_compSkill4Char = m_owner._0024ttC() as IBattleActorCompSkill4Char;
		_0024hN = m_owner._0024QtC();
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		m_owner._0024ptC()._0024MGC(this);
		_0024JsC();
		string p = $"{m_compBasicCommon._0024IJC()}_{m_compBasicCtx._0024wgC()}";
		_0024HN = new AIAgent(p, this);
		m_currentBtName = m_initBtName;
		_0024HN.btsetcurrent(m_currentBtName);
		_0024gZ();
		return true;
	}

	private void _0024gZ()
	{
		_0024UN = m_compSkill4Char._0024biC().Any((ActorSkillBase actorSkillBase) => actorSkillBase._0024OCA());
		if (_0024UN)
		{
			string p = $"{m_compBasicCommon._0024IJC()}_{m_compBasicCtx._0024wgC()}";
			_0024yN = new PredictSkillAIAgent(p, this);
			_0024yN.btsetcurrent(m_initBtName + PredictBTNameSuffix);
		}
	}

	protected virtual void _0024JsC()
	{
		if (string.IsNullOrEmpty(m_initBtName))
		{
			m_initBtName = BtName.BtName_Default._0024VYA();
		}
	}

	public virtual void _0024UIC()
	{
		try
		{
			(m_compMoveable as BattleActorCompMoveable)._0024cW();
			_0024ksC();
			_0024NaA();
			if (!_0024PaA())
			{
				_0024KsC();
			}
			if (m_genAIFightCmd == null)
			{
				DebugUtility._0024WDb($"AI Exception Cant gen valid fight cmd, actorId:{m_compBasicCtx._0024wgC()}, charId:{m_compBasicCommon._0024IJC()}");
				throw new Exception("AI Exception Cant gen valid fight cmd");
			}
			m_env._0024WEd(m_compBasicCtx._0024bGC(), m_genAIFightCmd);
		}
		catch (Exception ex)
		{
			DebugUtility._0024WDb($"AI Exception Cant gen valid fight cmd, actorId:{m_compBasicCtx._0024wgC()}, charId:{m_compBasicCommon._0024IJC()} ex:{ex}");
			throw new Exception("AI Exception " + ex);
		}
		finally
		{
			foreach (KeyValuePair<long, SkillCastPreview> skillCastPreview in m_skillCastPreviews)
			{
				m_env._0024pgd(skillCastPreview.Value);
			}
		}
	}

	public FightCmd _0024vIC()
	{
		try
		{
			(m_compMoveable as BattleActorCompMoveable)._0024cW();
			_0024ksC();
			_0024NaA();
			if (!_0024PaA())
			{
				_0024KsC();
			}
			if (m_genAIFightCmd == null)
			{
				DebugUtility._0024WDb($"AI Exception Cant gen valid fight cmd, actorId:{m_compBasicCtx._0024wgC()}, charId:{m_compBasicCommon._0024IJC()}");
				throw new Exception("AI Exception Cant gen valid fight cmd");
			}
		}
		catch (Exception ex)
		{
			DebugUtility._0024WDb($"AI Exception Cant gen valid fight cmd, actorId:{m_compBasicCtx._0024wgC()}, charId:{m_compBasicCommon._0024IJC()} ex:{ex}");
			throw new Exception("AI Exception " + ex);
		}
		finally
		{
			foreach (KeyValuePair<long, SkillCastPreview> skillCastPreview in m_skillCastPreviews)
			{
				m_env._0024pgd(skillCastPreview.Value);
			}
		}
		return m_genAIFightCmd;
	}

	public void _0024VIC(BtName p1)
	{
		string text = ((p1 == BtName.BtName_Null) ? m_initBtName : p1._0024VYA());
		if (!text.Equals(m_currentBtName))
		{
			_0024HN.btsetcurrent(text);
			m_currentBtName = text;
		}
	}

	public bool _0024yIC(GridPosition p1, int p2, int p3)
	{
		return _0024GZ(p1.X, p1.Y, p2, p3);
	}

	public bool _0024xIC(int p1, int p2, int p3, int p4)
	{
		return _0024GZ(p1, p2, p3, p4);
	}

	private bool _0024GZ(int p1, int p2, int p3, int p4)
	{
		BattleGrid battleGrid = m_owner._0024OtC()._0024eaC(p1, p2);
		if (battleGrid == null)
		{
			return false;
		}
		if (p3 < 0 || p3 >= 7)
		{
			return false;
		}
		_0024lsC();
		_0024iN = TeamMemberAIType.TeamMemberAIType_Guard;
		_0024JN = battleGrid;
		_0024MN = (BattleTeamType)p3;
		_0024nN = p4;
		return true;
	}

	public void _0024WIC()
	{
		_0024lsC();
		_0024iN = TeamMemberAIType.TeamMemberAIType_Default;
	}

	public bool _0024XIC(int p1, int p2)
	{
		if (p1 < 0 || p1 >= 7)
		{
			return false;
		}
		_0024lsC();
		_0024iN = TeamMemberAIType.TeamMemberAIType_Turret;
		_0024MN = (BattleTeamType)p1;
		_0024nN = p2;
		return true;
	}

	public bool _0024YIC(int p1, bool p2, bool p3, int p4, int p5)
	{
		return _0024hZ(p1, p2, p3, p4, p5, TeamMemberAIType.TeamMemberAIType_Harted);
	}

	public bool _0024zIC(int p1, bool p2, bool p3, int p4, int p5)
	{
		return _0024hZ(p1, p2, p3, p4, p5, TeamMemberAIType.TeamMemberAIType_Harted2);
	}

	private bool _0024hZ(int p1, bool p2, bool p3, int p4, int p5, TeamMemberAIType p6)
	{
		if (!(m_env._0024Ved(p1) is BattleActorChar battleActorChar) || battleActorChar._0024iGC() || battleActorChar._0024kkC())
		{
			return false;
		}
		if (p4 < 0 || p4 >= 7)
		{
			return false;
		}
		_0024lsC();
		_0024iN = p6;
		_0024kN = battleActorChar;
		_0024IN = p2;
		_0024LN = p3;
		_0024MN = (BattleTeamType)p4;
		_0024nN = p5;
		return true;
	}

	public bool _0024ZIC(int p1, bool p2, bool p3, int p4, int p5)
	{
		if (!(m_env._0024Ved(p1) is BattleActorChar battleActorChar) || battleActorChar._0024iGC() || battleActorChar._0024kkC())
		{
			return false;
		}
		if (p4 < 0 || p4 >= 7)
		{
			return false;
		}
		_0024lsC();
		_0024iN = TeamMemberAIType.TeamMemberAIType_Follow;
		_0024KN = battleActorChar;
		_0024lN = p2;
		_0024LN = p3;
		_0024MN = (BattleTeamType)p4;
		_0024nN = p5;
		return true;
	}

	public bool _0024ajC(int p1, bool p2, bool p3, int p4, int p5)
	{
		IEnumerable<BattleGrid> enumerable = m_env._0024Ked(p1);
		if (!enumerable.Any())
		{
			return false;
		}
		if (p4 < 0 || p4 >= 7)
		{
			return false;
		}
		_0024lsC();
		_0024iN = TeamMemberAIType.TeamMemberAIType_Transfer;
		_0024IN = p2;
		_0024LN = p3;
		_0024mN.AddRange(enumerable);
		_0024MN = (BattleTeamType)p4;
		_0024nN = p5;
		return true;
	}

	public bool _0024AjC(int p1, int p2)
	{
		if (p1 < 0 || p1 >= 7)
		{
			return false;
		}
		_0024lsC();
		_0024iN = TeamMemberAIType.TeamMemberAIType_Dependent;
		_0024MN = (BattleTeamType)p1;
		_0024nN = p2;
		return true;
	}

	public void _0024bjC(int p1, bool p2, int p3)
	{
		_0024lsC();
		_0024iN = TeamMemberAIType.TeamMemberAIType_Escape;
		_0024NN = p1;
		_0024oN = p2;
		_0024ON = p3;
	}

	public void _0024BjC(int p1, bool p2, bool p3, bool p4)
	{
		_0024lsC();
		_0024iN = TeamMemberAIType.TeamMemberAIType_PursueAttack;
		_0024pN = p1;
		_0024PN = p2;
		_0024LN = p3;
		_0024jN = p4;
	}

	protected virtual void _0024ksC()
	{
		m_genAIFightCmd = null;
		_0024mZ();
		_0024MZ();
		_0024lZ();
		_0024LZ();
	}

	public void _0024KsC()
	{
		int num = m_env._0024Ifd();
		DebugUtility._0024VDb("GenAIFightCmd start actorId={0} lastResult={1}", m_compBasicCtx._0024wgC(), num);
		if (!_0024HZ())
		{
			_0024HN.ResetState();
			for (EBTStatus eBTStatus = EBTStatus.BT_RUNNING; eBTStatus == EBTStatus.BT_RUNNING; eBTStatus = _0024HN.btexec())
			{
				Workspace.Instance._0024mE();
			}
		}
		int num2 = m_env._0024Ifd();
		DebugUtility._0024VDb("GenAIFightCmd end actorId={0} lastResult={1} cmd={2}", m_compBasicCtx._0024wgC(), num2, (m_genAIFightCmd != null) ? m_genAIFightCmd.ToString() : " ");
		if (num != num2)
		{
			DebugUtility._0024WDb("GenAIFightCmdError use rand error. actor id:{0} ", m_compBasicCtx._0024wgC());
		}
	}

	protected bool _0024HZ()
	{
		if (!(m_owner is BattleActorChar battleActorChar) || battleActorChar._0024gJC())
		{
			return false;
		}
		ActorSkillNormalAttackBase actorSkillNormalAttackBase = battleActorChar._0024MJC();
		if (actorSkillNormalAttackBase == null || !_0024rN.Contains(actorSkillNormalAttackBase))
		{
			return false;
		}
		foreach (ActorBufBase item in battleActorChar._0024NhC(BufFuncType.BufFuncType_AIMovementLimitToSourceActor))
		{
			BattleActorChar srcActor = item._0024bl();
			if (srcActor == null || srcActor._0024iGC() || srcActor._0024kkC())
			{
				continue;
			}
			if (!BattleTeamTypeRelationship._0024bYA(battleActorChar, srcActor))
			{
				BattleGrid battleGrid = battleActorChar._0024oGC();
				if (actorSkillNormalAttackBase._0024juC(battleGrid).FindIndex((BattleGridInfo4Select p1) => p1.m_selectable && Grid2D._0024hFb(p1._0024SFd()._0024DH(), srcActor._0024GGC())) >= 0)
				{
					m_genAIFightCmd = FightCmdGenerator._0024Nib(m_compBasicCtx._0024wgC(), battleGrid._0024DH(), actorSkillNormalAttackBase._0024wtC(), srcActor._0024GGC(), Grid2D.Null);
					return true;
				}
			}
			BattleGrid battleGrid2 = Move2DestActor(srcActor);
			if (!BattleTeamTypeRelationship._0024bYA(battleActorChar, srcActor))
			{
				if (_0024iZ(actorSkillNormalAttackBase, srcActor, battleGrid2))
				{
					return true;
				}
				foreach (BattleGrid stayableGrid in m_stayableGrids)
				{
					if (stayableGrid != battleGrid2 && _0024iZ(actorSkillNormalAttackBase, srcActor, stayableGrid))
					{
						return true;
					}
				}
			}
			m_genAIFightCmd = FightCmdGenerator._0024oib(m_compBasicCtx._0024wgC(), battleGrid2._0024DH());
			return true;
		}
		return false;
	}

	private bool _0024iZ(ActorSkillNormalAttackBase p1, BattleActorChar p2, BattleGrid p3)
	{
		List<BattleGridInfo4Select> list = p1._0024juC(p3);
		int num = list.FindIndex((BattleGridInfo4Select battleGridInfo4Select) => battleGridInfo4Select.m_selectable && p2._0024WI(battleGridInfo4Select._0024SFd()));
		if (num >= 0)
		{
			Grid2D p4 = list.get_Item(num).m_battleGrid._0024DH();
			m_genAIFightCmd = FightCmdGenerator._0024Nib(m_compBasicCtx._0024wgC(), p3._0024DH(), p1._0024wtC(), p4, Grid2D.Null);
			return true;
		}
		return false;
	}

	public BattleGrid GetGuardGrid()
	{
		return _0024JN;
	}

	public List<BattleActorChar> GetTeamHatredActors()
	{
		return m_compBasicCtx._0024cGC()._0024uiA();
	}

	public BattleTeamType GetDependentBattleTeamTypeByTeam()
	{
		return m_compBasicCtx._0024cGC()._0024iiA();
	}

	public BattleTeamType GetDependentBufBattleTeamTypeByTeam()
	{
		return m_compBasicCtx._0024cGC()._0024jiA();
	}

	public int GetDependentBufIdByTeam()
	{
		return m_compBasicCtx._0024cGC()._0024JiA();
	}

	public bool HasDependentBufByTeam()
	{
		int dependentBufIdByTeam = GetDependentBufIdByTeam();
		if (dependentBufIdByTeam < 0)
		{
			return false;
		}
		BattleTeamType dependentBufBattleTeamTypeByTeam = GetDependentBufBattleTeamTypeByTeam();
		if (dependentBufBattleTeamTypeByTeam == BattleTeamType.Invalid)
		{
			foreach (BattleActorChar item in m_env._0024qVC())
			{
				if (item._0024ihC(dependentBufIdByTeam) != null)
				{
					return true;
				}
			}
		}
		else
		{
			foreach (BattleTeamBase item2 in m_env._0024KVC(dependentBufBattleTeamTypeByTeam))
			{
				foreach (BattleActorBase item3 in item2._0024yHA())
				{
					if (item3._0024ihC(dependentBufIdByTeam) != null)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public BattleActorChar GetDependentBufByTeamActor()
	{
		int dependentBufIdByTeam = GetDependentBufIdByTeam();
		List<BattleActorChar> list = new List<BattleActorChar>();
		BattleTeamType dependentBufBattleTeamTypeByTeam = GetDependentBufBattleTeamTypeByTeam();
		if (dependentBufBattleTeamTypeByTeam == BattleTeamType.Invalid)
		{
			foreach (BattleActorChar item in m_env._0024qVC())
			{
				if (dependentBufIdByTeam < 0 || item._0024ihC(dependentBufIdByTeam) != null)
				{
					list.Add(item);
				}
			}
		}
		else
		{
			foreach (BattleTeamBase item2 in m_env._0024KVC(dependentBufBattleTeamTypeByTeam))
			{
				foreach (BattleActorBase item3 in item2._0024yHA())
				{
					if (dependentBufIdByTeam < 0 || item3._0024ihC(dependentBufIdByTeam) != null)
					{
						list.Add((BattleActorChar)item3);
					}
				}
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		return _0024BaA(list);
	}

	public bool _0024NaC()
	{
		return false;
	}

	public BattleGrid Move2DestGrid(BattleGrid p1)
	{
		BattleGrid currGrid = GetCurrGrid();
		if (p1 == null)
		{
			DebugUtility._0024VDb("Move2DestGrid grid param is null");
			return currGrid;
		}
		if (currGrid == p1)
		{
			return currGrid;
		}
		return _0024QZ(p1._0024DH());
	}

	public BattleGrid Move2FriendlyActor()
	{
		List<BattleActorChar> list = _0024daA();
		if (!list.Any())
		{
			DebugUtility._0024VDb("Move2FriendlyActor cant found any friendly actor");
			return GetCurrGrid();
		}
		return _0024rZ(list);
	}

	public int GetEscapeHealthPercent()
	{
		return _0024ON;
	}

	public bool IsExtraMove()
	{
		return m_owner._0024PtC()._0024eGC();
	}

	public bool IsAttackInEscape()
	{
		return _0024oN;
	}

	private bool _0024IZ()
	{
		if (!(m_owner is BattleActorChar battleActorChar))
		{
			return false;
		}
		BattleTeamBase battleTeamBase = battleActorChar._0024cGC();
		if (battleTeamBase != null && battleTeamBase._0024ZHA())
		{
			return false;
		}
		ControllerId p = battleActorChar._0024sKC();
		SBSectHuanShouBattleInstanceInfo sBSectHuanShouBattleInstanceInfo = m_env._0024dzC(p);
		if (sBSectHuanShouBattleInstanceInfo == null)
		{
			return false;
		}
		int huanShouId = sBSectHuanShouBattleInstanceInfo.HuanShouId;
		if (!m_env._0024lad(p, huanShouId, out var _))
		{
			return false;
		}
		IEnumerable<BattleGrid> p3 = m_env._0024mad(p, huanShouId);
		IEnumerable<BattleGrid> enumerable = _0024MaA(p3);
		if (enumerable != null && enumerable.Any())
		{
			m_genAIFightCmd = FightCmdGenerator._0024Pib(m_compBasicCtx._0024bGC(), huanShouId, enumerable.First()._0024DH());
			return true;
		}
		return false;
	}

	public void GenerateWaitCmd(BattleGrid p1)
	{
		if (!_0024IZ())
		{
			if (p1 == null)
			{
				DebugUtility._0024VDb("GenerateWaitCmd grid param is null");
				p1 = GetCurrGrid();
			}
			if (m_genAIFightCmd != null)
			{
				DebugUtility._0024WDb("GenerateWaitCmd Is Already Generate Fight Command");
			}
			else
			{
				m_genAIFightCmd = FightCmdGenerator._0024oib(m_compBasicCtx._0024wgC(), p1._0024DH());
			}
		}
	}

	public BattleGrid GetCurrGrid()
	{
		return _0024hN._0024oGC();
	}

	public BattleActorChar GetRushActor()
	{
		if (_0024kN == null || _0024kN._0024iGC() || _0024kN._0024kkC())
		{
			return null;
		}
		return _0024kN;
	}

	public bool IsFreedomFireWhenRush()
	{
		return _0024LN;
	}

	public bool IsEnterAlterRange()
	{
		if (_0024NN == -1)
		{
			return true;
		}
		BattleTeamType p = m_compBasicCtx._0024BGC();
		BattleGrid currGrid = GetCurrGrid();
		foreach (BattleActorChar item in m_env._0024QVC())
		{
			if (item._0024wI() && !BattleTeamTypeRelationship._0024AYA(item) && !BattleTeamTypeRelationship._0024BYA(item._0024cGC()._0024VHA(), p) && currGrid._0024Cf(item._0024oGC()) <= _0024NN)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsFollowFirst()
	{
		return _0024lN;
	}

	public bool IsAttackFirst()
	{
		return _0024jN;
	}

	public bool IsFreedomFireWhenFollow()
	{
		return _0024LN;
	}

	public BattleGrid Move2DestZone(List<BattleGrid> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("Move2DestZone zoneGrids param is null or empty");
			return GetCurrGrid();
		}
		if (_0024mN.Contains(_0024hN._0024oGC()))
		{
			return GetCurrGrid();
		}
		_0024AAA();
		_0024bAA();
		BattleGrid battleGrid = _0024RZ(p1) ?? _0024sZ(p1);
		if (battleGrid == null)
		{
			DebugUtility._0024wDb("Move2DestZone Cant find Grid in ZoneGrids");
			return GetCurrGrid();
		}
		return _0024QZ(battleGrid._0024DH());
	}

	public bool IsMoveFirst()
	{
		return _0024IN;
	}

	public bool IsFreedomFireWhenMove()
	{
		return _0024LN;
	}

	public bool IsFreedomFire()
	{
		return _0024LN;
	}

	public BattleActorChar GetTeamMemberFollowActor()
	{
		if (_0024KN == null || _0024KN._0024iGC() || _0024KN._0024kkC())
		{
			return null;
		}
		return _0024KN;
	}

	public BattleGrid Move2DestActor(BattleActorChar p1)
	{
		if (p1 == null || p1._0024iGC() || p1._0024kkC())
		{
			DebugUtility._0024VDb("Move2DestActor actor cant selected");
			return GetCurrGrid();
		}
		return _0024QZ(p1._0024GGC());
	}

	public List<BattleGrid> GetDestZoneGridsByTeamMember()
	{
		return _0024mN;
	}

	public BattleActorChar GetTeamFollowActor()
	{
		int p = m_compBasicCtx._0024cGC()._0024oiA();
		if (!(m_env._0024Ved(p) is BattleActorChar battleActorChar) || battleActorChar._0024iGC() || battleActorChar._0024kkC())
		{
			return null;
		}
		return battleActorChar;
	}

	public bool HasAttackActorInTeamNormalAttackRange()
	{
		foreach (BattleActorBase item in m_compBasicCtx._0024cGC()._0024yHA())
		{
			if (item is BattleActorChar battleActorChar && battleActorChar._0024ckC().Any((BattleGridInfo4Select p1) => p1.m_selectable))
			{
				return true;
			}
		}
		return false;
	}

	public bool GetNextSkillByAll(ref ActorSkillBase p1)
	{
		if (IsExtraMove())
		{
			return GetNextSkillByExtra(ref p1);
		}
		if (_0024QN >= _0024rN.Count)
		{
			return false;
		}
		p1 = _0024rN.get_Item(_0024QN++);
		return true;
	}

	public bool GetNextSkillByExtra(ref ActorSkillBase p1)
	{
		if (_0024QN >= _0024RN.Count)
		{
			return false;
		}
		p1 = _0024RN.get_Item(_0024QN++);
		return true;
	}

	public BattleGrid Move2EnemyActor()
	{
		List<BattleActorChar> list = _0024eaA();
		if (!list.Any())
		{
			DebugUtility._0024VDb("Move2EnemyActor cant found any enemy actor");
			return GetCurrGrid();
		}
		list.RemoveAll((BattleActorChar p1) => !m_compBasicCtx._0024cGC()._0024WiA(p1._0024bGC()));
		if (!list.Any())
		{
			return GetCurrGrid();
		}
		return _0024rZ(list);
	}

	public BattleGrid Move2TeammateActor()
	{
		List<BattleActorChar> list = _0024EaA(m_compBasicCtx._0024bGC());
		if (!list.Any())
		{
			DebugUtility._0024VDb("Move2TeammateActor cant found any teammate actor");
			return GetCurrGrid();
		}
		return _0024rZ(list);
	}

	public BattleGrid Move2MostFriendlyActor()
	{
		IEnumerable<BattleGrid> p = m_compMoveable._0024TqC();
		IEnumerable<BattleGrid> p2 = _0024laA(p);
		return _0024maA(p2).FirstOrDefault();
	}

	public bool GenerateSkillCastCmd(List<SkillCastPreview> p1)
	{
		if (_0024IZ())
		{
			return true;
		}
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("GenerateSkillCastCmd skillCastPreviews param is null or empty");
			return false;
		}
		SkillCastPreview skillCastPreview = p1.First();
		ActorSkillBase actorSkillBase = m_compSkill4Char._0024piC(skillCastPreview.m_skillId);
		if (actorSkillBase == null)
		{
			DebugUtility._0024VDb("GenerateSkillCastCmd skill is null");
			return false;
		}
		if (actorSkillBase._0024OCA())
		{
			return GenerateCastPredictSkillCmd(p1);
		}
		return _0024jZ(p1);
	}

	public bool _0024jZ(List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("GenerateSkillCastCmd skillCastPreviews param is null or empty");
			return false;
		}
		SkillCastPreview skillCastPreview = p1.First();
		if (!m_skillCastPreviews.ContainsKey(skillCastPreview.m_key))
		{
			DebugUtility._0024VDb("GenerateSkillCastCmd skillCastPreviews first element invalid");
			return false;
		}
		ActorSkillBase actorSkillBase = m_compSkill4Char._0024piC(p1.First().m_skillId);
		if (actorSkillBase == null)
		{
			DebugUtility._0024VDb("GenerateSkillCastCmd skill is null");
			return false;
		}
		if (m_genAIFightCmd != null)
		{
			DebugUtility._0024WDb("GenerateSkillCastCmd Is Already Generate Fight Command");
			return false;
		}
		BattleActorChar battleActorChar = actorSkillBase._0024WtC() as BattleActorChar;
		Grid2D grid2D = ((skillCastPreview.m_selectGrid2 != null) ? skillCastPreview.m_selectGrid2._0024DH() : Grid2D.Null);
		if (battleActorChar != null && battleActorChar._0024gJC())
		{
			m_genAIFightCmd = FightCmdGenerator._0024pib(battleActorChar._0024wgC(), skillCastPreview.m_skillId, skillCastPreview.m_selectGrid._0024DH(), grid2D);
		}
		else
		{
			m_genAIFightCmd = FightCmdGenerator._0024Nib(m_compBasicCtx._0024wgC(), skillCastPreview.m_stayGrid._0024DH(), skillCastPreview.m_skillId, skillCastPreview.m_selectGrid._0024DH(), grid2D);
		}
		return true;
	}

	public bool ExistsEnemyActor()
	{
		BattleTeamType p = m_compBasicCtx._0024BGC();
		foreach (BattleActorChar item in m_env._0024QVC())
		{
			if (item._0024wI() && !BattleTeamTypeRelationship._0024AYA(item) && !BattleTeamTypeRelationship._0024BYA(item._0024cGC()._0024VHA(), p))
			{
				return true;
			}
		}
		return false;
	}

	public bool ExistsTeammateActor()
	{
		int num = m_compBasicCtx._0024bGC();
		foreach (BattleActorChar item in m_env._0024QVC())
		{
			if (item != m_owner && !BattleTeamTypeRelationship._0024AYA(item) && num == item._0024bGC())
			{
				return true;
			}
		}
		return false;
	}

	public bool ExistsFriendlyActor()
	{
		BattleTeamType p = m_compBasicCtx._0024BGC();
		foreach (BattleActorChar item in m_env._0024QVC())
		{
			if (item != m_owner && !BattleTeamTypeRelationship._0024AYA(item) && BattleTeamTypeRelationship._0024BYA(item._0024cGC()._0024VHA(), p))
			{
				return true;
			}
		}
		return false;
	}

	public List<BattleGrid> GetDestZoneGridsByTeam()
	{
		return m_compBasicCtx._0024cGC()._0024OiA();
	}

	public int GetDependentHealthPercentByTeam()
	{
		return m_compBasicCtx._0024cGC()._0024IiA();
	}

	public List<BattleActorChar> GetTeamFirstAttackActors()
	{
		HashSet<BattleTeamType> hashSet = m_compBasicCtx._0024cGC()._0024riA();
		if (!hashSet.Any())
		{
			return EnumerableEmptyRefs.EmptyActorChars;
		}
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in m_env._0024QVC())
		{
			if (item._0024wI() && !BattleTeamTypeRelationship._0024AYA(item) && hashSet.Contains(item._0024BGC()))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public BattleActorChar GetNearestEnemyActor()
	{
		List<BattleActorChar> p = _0024eaA();
		return _0024BaA(p);
	}

	public BattleActorChar GetNearestFriendlyActor()
	{
		List<BattleActorChar> p = _0024daA();
		return _0024BaA(p);
	}

	public BattleActorChar GetNearestActorByTeam(BattleTeamType p1)
	{
		List<BattleActorChar> p2 = _0024faA(p1);
		return _0024BaA(p2);
	}

	public bool CanCastSkill(ActorSkillBase p1, BattleGrid p2, BattleActorChar p3, List<BattleActorChar> p4, ref List<SkillCastPreview> p5)
	{
		if (IsExtraMove())
		{
			if (!_0024RN.Contains(p1))
			{
				DebugUtility._0024VDb("CanCastSkill Extra skill is invalid");
				return false;
			}
		}
		else if (!_0024rN.Contains(p1))
		{
			DebugUtility._0024VDb("CanCastSkill Normal skill is invalid");
			return false;
		}
		if (p3 != null && p4 != null && p4.Count != 0)
		{
			DebugUtility._0024VDb("CanCastSkill Actor And Actors is mutex");
			return false;
		}
		_0024BAA(p1);
		List<SkillCastPreview> list = _0024iAA(p1._0024wtC(), p2);
		if (p3 != null)
		{
			list = _0024gaA(list, p3);
		}
		if (p4 != null && p4.Count != 0 && p1._0024iCA())
		{
			list = _0024GaA(list, p4);
		}
		if (p1._0024vCA(SkillGroup.SkillGroup_HealAndConvertSummon))
		{
			list = _0024abA(p1, list, p3: true, p4: true);
		}
		if (list == null || list.Count == 0)
		{
			return false;
		}
		p5 = list;
		return true;
	}

	public BattleGrid GetRandomBattleGridFromMaxCostBattleGrids()
	{
		_0024AAA();
		int count = m_maxCostStayableGrids.Count;
		switch (count)
		{
		case 0:
			return GetCurrGrid();
		case 1:
			return m_maxCostStayableGrids.First();
		default:
		{
			int index = m_env._0024Ifd() % count;
			return m_maxCostStayableGrids.get_Item(index);
		}
		}
	}

	public BattleActorChar FindNearestActor(List<BattleActorChar> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FindNearestActor actors param is null or empty");
			return null;
		}
		return _0024BaA(p1);
	}

	public void UpdateTeamHatredActors()
	{
		m_compBasicCtx._0024cGC()._0024wiA();
	}

	public void UpdateTargetActors()
	{
		if (_0024iN == TeamMemberAIType.TeamMemberAIType_PursueAttack)
		{
			_0024JZ();
		}
	}

	public List<BattleActorChar> GetTargetActors()
	{
		return _0024qN;
	}

	private void _0024JZ()
	{
		_0024qN.Clear();
		foreach (BattleActorChar item in _0024eaA())
		{
			if (item._0024ihC(_0024pN) == null)
			{
				if (_0024PN)
				{
					_0024qN.Add(item);
				}
			}
			else if (!_0024PN)
			{
				_0024qN.Add(item);
			}
		}
	}

	public BattleGrid GetSafeGrid()
	{
		List<BattleActorChar> list = _0024eaA();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (BattleActorChar item in list)
		{
			foreach (BattleGrid item2 in from battleGridInfo4Select in item._0024nJC(item._0024oGC()._0024DH())
				select battleGridInfo4Select.m_battleGrid)
			{
				int key = item2._0024DH()._0024eFb();
				int value = 0;
				dictionary.TryGetValue(key, out value);
				dictionary.set_Item(key, value + 1);
			}
		}
		int num = int.MaxValue;
		List<BattleGrid> list2 = new List<BattleGrid>();
		foreach (BattleGrid stayableGrid in m_stayableGrids)
		{
			int value2 = 0;
			dictionary.TryGetValue(stayableGrid._0024DH()._0024eFb(), out value2);
			if (value2 < num)
			{
				list2.Clear();
				num = value2;
			}
			if (value2 == num)
			{
				list2.Add(stayableGrid);
			}
		}
		List<BattleActorChar> p = _0024TZ(list);
		IEnumerable<BattleGrid> source = _0024vZ(list2, p);
		if (!source.Any())
		{
			return GetCurrGrid();
		}
		return source.First();
	}

	public int GetDependentHealthPercentByTeamMember()
	{
		return _0024nN;
	}

	public BattleTeamType GetDependentBattleTeamTypeByTeamMember()
	{
		return _0024MN;
	}

	public TeamAIType GetTeamAIType()
	{
		return m_compBasicCtx._0024cGC()._0024EiA();
	}

	public TeamMemberAIType GetTeamMemberAIType()
	{
		return _0024iN;
	}

	public void FilterSkillCastPreviewsByHealthPercentHighest(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByHealthPercentHighest skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024baA(_0024FAA(p1), (BattleActorChar battleActorChar) => battleActorChar.GetHpPercent());
		if (list.Count != 0)
		{
			p1 = _0024haA(p1, list);
		}
	}

	public void FilterSkillCastPreviewsByEffectableActorsExistsDebuffCountMax(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByEffectableActorsExistsDebuffCountMax skillCastPreviews param is null or empty");
			return;
		}
		Func<BattleActorChar, bool> p2 = (BattleActorChar battleActorChar) => battleActorChar._0024xHC(BufCategory.BufCategory_Weak);
		p1 = _0024KaA(p1, p2);
	}

	public void FilterSkillCastPreviewsByEffectableActorsExistsBuffCountMax(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByEffectableActorsExistsBuffCountMax skillCastPreviews param is null or empty");
			return;
		}
		Func<BattleActorChar, bool> p2 = (BattleActorChar battleActorChar) => battleActorChar._0024xHC(BufCategory.BufCategory_Enhance);
		p1 = _0024KaA(p1, p2);
	}

	public void FilterSkillCastPreviewsByEffectableActorsCountMax(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByEffectableActorsCountMax skillCastPreviews param is null or empty");
		}
		else
		{
			p1 = _0024KaA(p1);
		}
	}

	public void FilterSkillCastPreviewsByEffectableActorsHealthPercentLessCountMax(int p1, ref List<SkillCastPreview> p2)
	{
		if (p2 == null || !p2.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByEffectableActorsHealthPercentLessThanCountMax skillCastPreviews param is null or empty");
			return;
		}
		p2 = _0024KaA(p2, (BattleActorChar battleActorChar) => battleActorChar.GetHpPercent() < p1);
	}

	public void FilterSkillCastPreviewsByEffectableActorsExceptSelfCountMax(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByEffectableActorsHealthPercentLessThanCountMax skillCastPreviews param is null or empty");
			return;
		}
		BattleActorChar owner = m_owner as BattleActorChar;
		p1 = _0024KaA(p1, (BattleActorChar battleActorChar) => battleActorChar != owner);
	}

	public void FilterSkillCastPreviewsByEffectableActorsCountMin(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByEffectableActorsCountMin skillCastPreviews param is null or empty");
		}
		else
		{
			p1 = _0024kaA(p1);
		}
	}

	public void FilterSkillCastPreviewsByActorArmorLowest(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByActorArmorLowest skillCastPreviews param is null or empty");
			return;
		}
		ActorSkillBase actorSkillBase = m_compSkill4Char._0024piC(p1.First().m_skillId);
		if (actorSkillBase == null)
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByActorArmorLowest skill is null");
		}
		else if (actorSkillBase._0024vCA(SkillGroup.SkillGroup_Magic))
		{
			List<BattleActorChar> list = _0024AaA(_0024fAA(p1), (BattleActorChar battleActorChar) => (int)(long)battleActorChar._0024pgC());
			if (list.Count != 0)
			{
				p1 = _0024GaA(p1, list);
			}
		}
		else if (actorSkillBase._0024vCA(SkillGroup.SkillGroup_Physic))
		{
			List<BattleActorChar> list2 = _0024AaA(_0024fAA(p1), (BattleActorChar battleActorChar) => (int)(long)battleActorChar._0024ogC());
			if (list2.Count != 0)
			{
				p1 = _0024GaA(p1, list2);
			}
		}
	}

	public void FilterSkillCastPreviewsByActorArmorHighest(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByArmorHighestActor skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024baA(_0024fAA(p1), (BattleActorChar battleActorChar) => Math.Max((int)(long)battleActorChar._0024ogC(), (int)(long)battleActorChar._0024pgC()));
		if (list.Count != 0)
		{
			p1 = _0024GaA(p1, list);
		}
	}

	public void FilterSkillCastPreviewsByActorAttackHighest(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByActorAttackHighest skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024baA(_0024fAA(p1), (BattleActorChar battleActorChar) => Math.Max((int)(long)battleActorChar.GetSpirit(), (int)(long)battleActorChar.GetAttack()));
		if (list.Count != 0)
		{
			p1 = _0024GaA(p1, list);
		}
	}

	public void FilterSkillCastPreviewsByActorPhysicAttackHighest(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByActorAttackHighest skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024baA(_0024fAA(p1), (BattleActorChar battleActorChar) => (int)(long)battleActorChar.GetAttack());
		if (list.Count != 0)
		{
			p1 = _0024GaA(p1, list);
		}
	}

	public void FilterSkillCastPreviewsByActorSpiritAttackHighest(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByActorAttackHighest skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024baA(_0024fAA(p1), (BattleActorChar battleActorChar) => (int)(long)battleActorChar.GetSpirit());
		if (list.Count != 0)
		{
			p1 = _0024GaA(p1, list);
		}
	}

	public void FilterSkillCastPreviewsByActorDistanceShortest(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByActorDistanceShortest skillCastPreviews param is null or empty");
		}
		else if (!p1.All((SkillCastPreview skillCastPreview) => skillCastPreview.m_isSelectSelfAsTarget))
		{
			List<BattleActorChar> p2 = _0024FAA(p1);
			List<BattleActorChar> list = _0024TZ(p2);
			if (list.Count != 0)
			{
				p1 = _0024haA(p1, list);
			}
		}
	}

	public void FilterSkillCastPreviewsByActorDistanceLongest(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByActorDistanceLongest skillCastPreviews param is null or empty");
		}
		else if (!p1.All((SkillCastPreview skillCastPreview) => skillCastPreview.m_isSelectSelfAsTarget))
		{
			List<BattleActorChar> p2 = _0024FAA(p1);
			List<BattleActorChar> list = _0024SZ(p2);
			if (list.Count != 0)
			{
				p1 = _0024haA(p1, list);
			}
		}
	}

	public void FilterSkillCastPreviewsByActorDebuffCountMax(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByActorDebuffCountMax skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024baA(_0024fAA(p1), (BattleActorChar battleActorChar) => battleActorChar._0024XHC(BufCategory.BufCategory_Weak));
		if (list.Count != 0)
		{
			p1 = _0024GaA(p1, list);
		}
	}

	public void FilterSkillCastPreviewsByActorBuffCountMax(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByActorBuffCountMax skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024baA(_0024fAA(p1), (BattleActorChar battleActorChar) => battleActorChar._0024XHC(BufCategory.BufCategory_Enhance));
		if (list.Count != 0)
		{
			p1 = _0024GaA(p1, list);
		}
	}

	public void FilterSkillCastPreviewsByActorRestraint(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByRestraint skillCastPreviews param is null or empty");
			return;
		}
		ActorSkillBase actorSkillBase = m_compSkill4Char._0024piC(p1.First().m_skillId);
		if (actorSkillBase == null)
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByRestraint skill is null");
			return;
		}
		List<BattleActorChar> list = _0024yZ(_0024FAA(p1), actorSkillBase);
		if (list.Any())
		{
			p1 = _0024haA(p1, list);
		}
	}

	public void FilterSkillCastPreviewsByActorHpValueMin(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByActorHpValueMin skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024AaA(_0024FAA(p1), (BattleActorChar battleActorChar) => battleActorChar._0024UGC());
		if (list.Count != 0)
		{
			p1 = _0024haA(p1, list);
		}
	}

	public void FilterSkillCastPreviewsByActorHpValueMax(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByActorHpValueMax skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024baA(_0024FAA(p1), (BattleActorChar battleActorChar) => battleActorChar._0024UGC());
		if (list.Count != 0)
		{
			p1 = _0024haA(p1, list);
		}
	}

	public void FilterSkillCastPreviewsBySpecialRestraint(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsBySpecialRestraint skillCastPreviews param is null or empty");
			return;
		}
		ActorSkillBase actorSkillBase = m_compSkill4Char._0024piC(p1.First().m_skillId);
		if (actorSkillBase == null)
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsBySpecialRestraint skill is null");
		}
		else
		{
			if (actorSkillBase._0024XCA() != AITargetFlag.AITargetFlag_AttackFly && !m_owner._0024stC()._0024WHC(BufCategory.BufCategory_AIAttackFly))
			{
				return;
			}
			List<BattleActorChar> list = _0024FAA(p1);
			List<BattleActorChar> list2 = new List<BattleActorChar>();
			foreach (BattleActorChar item in list)
			{
				if (item._0024kI())
				{
					list2.Add(item);
				}
			}
			if (list2.Any())
			{
				p1 = _0024haA(p1, list2);
			}
		}
	}

	public void FilterSkillCastPreviewsByNonFightBack(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByNonFightBack skillCastPreviews param is null or empty");
			return;
		}
		List<SkillCastPreview> list = null;
		foreach (SkillCastPreview item in p1)
		{
			if (!item._0024QbA())
			{
				if (list == null)
				{
					list = new List<SkillCastPreview>();
				}
				list.Add(item);
			}
		}
		if (list != null)
		{
			p1 = list;
		}
	}

	public void FilterSkillCastPreviewsByNonActorRestraint(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByNonActorRestraint skillCastPreviews param is null or empty");
			return;
		}
		ActorSkillBase actorSkillBase = m_compSkill4Char._0024piC(p1.First().m_skillId);
		if (actorSkillBase == null)
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByNonActorRestraint skill is null");
			return;
		}
		List<BattleActorChar> list = _0024YZ(_0024FAA(p1), actorSkillBase);
		if (list.Any())
		{
			p1 = _0024haA(p1, list);
		}
	}

	public int GetCurrHealthPercent()
	{
		return m_owner._0024RtC().GetHpPercent();
	}

	public int GetSkillId(ActorSkillBase p1)
	{
		if (p1 == null)
		{
			DebugUtility._0024VDb("GetSkillId skill is null");
			return 0;
		}
		return p1._0024wtC();
	}

	public AITargetFlag GetSkillAITargetFlag(ActorSkillBase p1)
	{
		if (p1 == null)
		{
			DebugUtility._0024VDb("GetSkillAITargetFlag skill is null");
			return AITargetFlag.AITargetFlag_None;
		}
		return p1._0024XCA();
	}

	public bool FilterSkillCastPreviewsByKillActor(bool p1, ref List<SkillCastPreview> p2)
	{
		if (p2 == null || !p2.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByKillActor skillCastPreviews param is null or empty");
			return false;
		}
		ActorSkillBase actorSkillBase = m_compSkill4Char._0024piC(p2.First().m_skillId);
		if (actorSkillBase == null)
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByKillActor skill is null");
			return false;
		}
		if (!(actorSkillBase is ActorSkillNormalAttackBase actorSkillNormalAttackBase))
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByKillActor skill is not ActorSkillNormalAttackBase");
			return false;
		}
		List<BattleActorChar> list = _0024FAA(p2);
		List<BattleActorChar> list2 = new List<BattleActorChar>();
		foreach (BattleActorChar item in list)
		{
			actorSkillNormalAttackBase._0024AHA(item, out var p3, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _);
			if (item.GetCurrHp() + item._0024VkC() <= p3 && !list2.Contains(item))
			{
				list2.Add(item);
			}
		}
		if (!list2.Any())
		{
			return p1;
		}
		p2 = _0024haA(p2, list2);
		return true;
	}

	public void FilterSkillCastPreviewsByExceptSelf(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByExceptSelf skillCastPreviews param is null or empty");
			return;
		}
		List<SkillCastPreview> list = new List<SkillCastPreview>();
		foreach (SkillCastPreview item in p1)
		{
			if (!item.m_isSelectSelfAsTarget)
			{
				list.Add(item);
			}
		}
		if (list.Any())
		{
			p1 = list;
		}
	}

	public void FilterSkillCastPreviewsBySelectGridNearestThenNearestEnemyActor(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsBySelectGridNearestThenNearestEnemyActor skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024eaA();
		if (list.Any())
		{
			IEnumerable<BattleGrid> p2 = _0024pZ(p1);
			List<BattleActorChar> p3 = _0024TZ(list);
			p2 = _0024UZ(p2, p3);
			p1 = _0024JaA(p1, p2);
			p1 = _0024jaA(p1);
		}
		else
		{
			p1 = _0024iaA(p1);
		}
	}

	public bool FilterSkillCastPreviewsBySelectGridMostEnemyNearestFriendlyActor(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsBySelectGridMostEnemyNearestFriendlyActor skillCastPreviews params is null or empty");
			return false;
		}
		if (!_0024eaA().Any())
		{
			return false;
		}
		IEnumerable<BattleGrid> p2 = _0024pZ(p1);
		UTuple<IEnumerable<BattleGrid>, int> uTuple = _0024LaA(p2);
		if (uTuple.Item2 <= 0)
		{
			return false;
		}
		p2 = uTuple.Item1;
		List<BattleActorChar> list = _0024daA();
		if (list.Any())
		{
			p2 = _0024UZ(p2, list);
		}
		p1 = _0024JaA(p1, p2);
		return true;
	}

	public bool FilterSkillCastPreviewsBySelectGridMostFriendlyNearestEnemyActor(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsBySelectGridMostEnemyNearestFriendlyActor skillCastPreviews params is null or empty");
			return false;
		}
		if (!_0024DaA().Any())
		{
			return false;
		}
		IEnumerable<BattleGrid> p2 = _0024pZ(p1);
		p2 = _0024laA(p2);
		List<BattleActorChar> list = _0024eaA();
		if (list.Any())
		{
			p2 = _0024UZ(p2, list);
		}
		p1 = _0024JaA(p1, p2);
		return true;
	}

	public void FilterSkillCastPreviewsByCareerTypes(List<CareerType> p1, ref List<SkillCastPreview> p2)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByCareerTypes careerTypes params is null or empty");
			return;
		}
		foreach (CareerType item in p1)
		{
			List<SkillCastPreview> list = new List<SkillCastPreview>();
			foreach (SkillCastPreview item2 in p2)
			{
				if (!item2.m_isSelectSelfAsTarget)
				{
					BattleActorChar battleActorChar = item2.m_selectGrid._0024JH();
					if (battleActorChar != null && battleActorChar._0024ZgC() == item)
					{
						list.Add(item2);
					}
				}
			}
			if (list.Any())
			{
				p2 = list;
				break;
			}
		}
	}

	public string GetCurrentBtName()
	{
		return m_currentBtName;
	}

	public void FilterSkillCastPreviewsByStayGridMostFriendlyActorNearestEnemy(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByStayGridMostFriendly skillCastPreviews params is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024daA();
		if (list.Any())
		{
			IEnumerable<BattleGrid> p2 = _0024oZ(p1);
			IList<BattleActorChar> source = _0024qZ(p1);
			if (Enumerable.Count(source) == 1 && source.First() == m_owner)
			{
				List<BattleActorChar> p3 = _0024TZ(list);
				p2 = _0024UZ(p2, p3);
			}
			else
			{
				p2 = _0024laA(p2);
				p2 = _0024maA(p2);
			}
			p1 = _0024HaA(p1, p2);
			p1 = _0024jaA(p1);
		}
		else
		{
			List<BattleActorChar> list2 = _0024eaA();
			if (list2.Any())
			{
				List<BattleActorChar> p4 = _0024TZ(list2);
				IEnumerable<BattleGrid> p5 = _0024oZ(p1);
				p5 = _0024UZ(p5, p4);
				p1 = _0024HaA(p1, p5);
				p1 = _0024jaA(p1);
			}
			else
			{
				p1 = _0024iaA(p1);
			}
		}
	}

	public void FilterSkillCastPreviewsByStayGridMostFriendlyActorNearestFriendly(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByStayGridMostFriendly skillCastPreviews params is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024daA();
		if (list.Any())
		{
			IEnumerable<BattleGrid> p2 = _0024oZ(p1);
			IList<BattleActorChar> source = _0024qZ(p1);
			if (Enumerable.Count(source) == 1 && source.First() == m_owner)
			{
				List<BattleActorChar> p3 = _0024TZ(list);
				p2 = _0024UZ(p2, p3);
			}
			else
			{
				p2 = _0024laA(p2);
				List<BattleActorChar> p4 = _0024TZ(list);
				p2 = _0024UZ(p2, p4);
			}
			p1 = _0024HaA(p1, p2);
			p1 = _0024jaA(p1);
		}
		else
		{
			List<BattleActorChar> list2 = _0024eaA();
			if (list2.Any())
			{
				List<BattleActorChar> p5 = _0024TZ(list2);
				IEnumerable<BattleGrid> p6 = _0024oZ(p1);
				p6 = _0024UZ(p6, p5);
				p1 = _0024HaA(p1, p6);
				p1 = _0024jaA(p1);
			}
			else
			{
				p1 = _0024iaA(p1);
			}
		}
	}

	public void FilterSkillCastPreviewsByStayGridExistsFacilitie(int p1, ref List<SkillCastPreview> p2)
	{
		if (p2 == null || !p2.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByStayGridMostFriendly skillCastPreviews params is null or empty");
			return;
		}
		IEnumerable<BattleGrid> enumerable = _0024OZ(p2, (BattleGrid battleGrid) => battleGrid._0024oH() != null && battleGrid._0024oH().FacilitieId == p1);
		if (enumerable.Any())
		{
			p2 = _0024HaA(p2, enumerable);
		}
	}

	public void FilterSkillCastPreviewsByStayGridMoveGridCountMax(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByStayGridMoveGridCountMax skillCastPreviews params is null or empty");
		}
		else if (_0024eaA().Any())
		{
			IEnumerable<BattleGrid> p2 = _0024oZ(p1);
			p2 = _0024VZ(p2);
			p1 = _0024HaA(p1, p2);
			p1 = _0024jaA(p1);
		}
		else
		{
			p1 = _0024iaA(p1);
		}
	}

	public void FilterSkillCastPreviewsByStayGridNearestTheNearestEnemyActor(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByStayGridNearestTheNearestEnemyActor skillCastPreviews params is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024eaA();
		if (list.Any())
		{
			List<BattleActorChar> p2 = _0024TZ(list);
			IEnumerable<BattleGrid> p3 = _0024oZ(p1);
			p3 = _0024UZ(p3, p2);
			p1 = _0024HaA(p1, p3);
			p1 = _0024jaA(p1);
		}
		else
		{
			p1 = _0024iaA(p1);
		}
	}

	public void FilterSkillCastPreviewsByStayGridNearestTheNearestTeammateActor(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByStayGridNearestTheNearestEnemyActor skillCastPreviews params is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024EaA(m_compBasicCtx._0024bGC());
		if (list.Any())
		{
			IEnumerable<BattleGrid> p2 = _0024oZ(p1);
			p2 = _0024UZ(p2, list);
			p1 = _0024HaA(p1, p2);
			p1 = _0024jaA(p1);
		}
		else
		{
			FilterSkillCastPreviewsByStayGridNearestThenNearestFriendlyActor(ref p1);
		}
	}

	public void FilterSkillCastPreviewsByStayGridNearestThenNearestFriendlyActor(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByStayGridNearestThenNearestFriendlyActor skillCastPreviews params is null or empty");
			return;
		}
		IEnumerable<BattleGrid> p2 = _0024oZ(p1);
		List<BattleActorChar> list = _0024daA();
		if (list.Any())
		{
			p2 = _0024UZ(p2, list);
			p1 = _0024HaA(p1, p2);
			p1 = _0024jaA(p1);
			return;
		}
		List<BattleActorChar> list2 = _0024eaA();
		if (list2.Any())
		{
			p2 = _0024UZ(p2, list2);
			p1 = _0024HaA(p1, p2);
			p1 = _0024jaA(p1);
		}
		else
		{
			p1 = _0024iaA(p1);
		}
	}

	public void FilterSkillCastPreviewsByStayGridFarthestNormalAttack2EnemyActor(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByStayGridFarthestNormalAttack2EnemyActor skillCastPreviews params is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024eaA();
		if (list.Any())
		{
			IEnumerable<BattleGrid> p2 = _0024oZ(p1);
			IEnumerable<BattleGrid> enumerable = _0024kZ(p2);
			p1 = _0024HaA(p2: (!enumerable.Any()) ? _0024UZ(p2, list) : enumerable, p1: p1);
			p1 = _0024jaA(p1);
		}
		else
		{
			p1 = _0024iaA(p1);
		}
	}

	private IEnumerable<BattleGrid> _0024kZ(IEnumerable<BattleGrid> p1)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		int num = int.MinValue;
		foreach (BattleGrid item in p1)
		{
			foreach (BattleGrid item2 in from battleGridInfo4Select in m_compSkill4Char._0024nJC(item._0024DH())
				where battleGridInfo4Select.m_selectable
				select battleGridInfo4Select.m_battleGrid)
			{
				int num2 = item2._0024Cf(item);
				if (num2 > num)
				{
					list.Clear();
					num = num2;
				}
				if (num2 == num && !list.Contains(item))
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public void FilterSkillCastPreviewsByStayGridFarthestTheNearestEnemyActor(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByStayGridFarthestTheNearestEnemyActor skillCastPreviews params is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024eaA();
		if (list.Any())
		{
			IEnumerable<BattleGrid> p2 = _0024oZ(p1);
			List<BattleActorChar> p3 = _0024TZ(list);
			p2 = _0024vZ(p2, p3);
			p1 = _0024HaA(p1, p2);
			p1 = _0024jaA(p1);
		}
		else
		{
			p1 = _0024iaA(p1);
		}
	}

	public void FilterSkillCastPreviewsByActorHealthPercentLowest(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByActorHealthPercentLowest skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024AaA(_0024FAA(p1), (BattleActorChar battleActorChar) => battleActorChar.GetHpPercent());
		if (list.Count != 0)
		{
			p1 = _0024haA(p1, list);
		}
	}

	public bool FilterSkillCastPreviewsByHealAndConvertSummonFriendlyTargets(ActorSkillBase p1, ref List<SkillCastPreview> p2)
	{
		if (p1 == null || p2 == null || p2.Count == 0)
		{
			return false;
		}
		if (p1._0024vCA(SkillGroup.SkillGroup_HealAndConvertSummon))
		{
			p2 = _0024abA(p1, p2, p3: true, p4: false);
		}
		return p2.Count > 0;
	}

	public bool FilterSkillCastPreviewsByConvertibleSummon(ActorSkillBase p1, ref List<SkillCastPreview> p2)
	{
		if (p1 == null || !p1._0024vCA(SkillGroup.SkillGroup_HealAndConvertSummon) || p2 == null || p2.Count == 0)
		{
			return false;
		}
		p2 = _0024abA(p1, p2, p3: false, p4: true);
		return p2.Count > 0;
	}

	private List<SkillCastPreview> _0024abA(ActorSkillBase p1, List<SkillCastPreview> p2, bool p3, bool p4)
	{
		List<SkillCastPreview> list = new List<SkillCastPreview>();
		if (p2 == null)
		{
			return list;
		}
		foreach (SkillCastPreview item in p2)
		{
			BattleActorChar battleActorChar = (item.m_isSelectSelfAsTarget ? item.m_owner : item.m_selectGrid._0024JH());
			if (battleActorChar == null)
			{
				continue;
			}
			if (BattleTeamTypeRelationship._0024bYA(item.m_owner, battleActorChar))
			{
				if (p3)
				{
					list.Add(item);
				}
			}
			else if (p4 && _0024AbA(p1, item, battleActorChar))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private bool _0024AbA(ActorSkillBase p1, SkillCastPreview p2, BattleActorChar p3)
	{
		if (p3.MasterID <= 0 || p3._0024iGC())
		{
			return false;
		}
		foreach (int item in ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1._0024wtC()).BufIds4SelfBeforeCastSkill)
		{
			ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(item);
			if (configDataActorBufInfo != null && configDataActorBufInfo.FuncType == BufFuncType.BufFuncType_DepriveSummonBySelfAfterCastSkill && configDataActorBufInfo.FuncParams.Count >= 2 && ActorBufTargetFilter._0024vx(p2.m_owner, p3, configDataActorBufInfo.FuncParams.get_Item(1), null, p5: true, null, null, p2.m_effectableInfo.m_effectableActors))
			{
				return true;
			}
		}
		return false;
	}

	public bool FilterSkillCastPreviewsByActorExistsCoolDownSkill(bool p1, ref List<SkillCastPreview> p2)
	{
		if (p2 == null || !p2.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByActorExistsCoolDownSkill skillCastPreviews param is null or empty");
			return false;
		}
		IEnumerable<BattleActorChar> p3 = _0024fAA(p2);
		IEnumerable<BattleActorChar> enumerable = _0024zZ(p3);
		if (enumerable == null)
		{
			return p1;
		}
		p2 = _0024GaA(p2, enumerable);
		return true;
	}

	public bool FilterSkillCastPreviewsByActorExistsDebuff(bool p1, ref List<SkillCastPreview> p2)
	{
		if (p2 == null || !p2.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByActorExistsDebuff skillCastPreviews param is null or empty");
			return false;
		}
		IEnumerable<BattleActorChar> p3 = _0024fAA(p2);
		IEnumerable<BattleActorChar> enumerable = _0024ZZ(p3);
		if (enumerable == null)
		{
			return p1;
		}
		p2 = _0024GaA(p2, enumerable);
		return true;
	}

	public bool FilterSkillCastPreviewsByActorExistsBuff(bool p1, ref List<SkillCastPreview> p2)
	{
		if (p2 == null || !p2.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByActorExistsBuff skillCastPreviews param is null or empty");
			return false;
		}
		IEnumerable<BattleActorChar> p3 = _0024fAA(p2);
		IEnumerable<BattleActorChar> enumerable = _0024aaA(p3);
		if (enumerable == null)
		{
			return p1;
		}
		p2 = _0024GaA(p2, enumerable);
		return true;
	}

	public bool FilterSkillCastPreviewsByEffectableActorCountGreaterThan(int p1, bool p2, ref List<SkillCastPreview> p3)
	{
		if (p3 == null || !p3.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByEffectableActorCountGreaterThan skillCastPreviews param is null or empty");
			return false;
		}
		List<SkillCastPreview> list = _0024CaA(p3, p1);
		if (!list.Any())
		{
			return p2;
		}
		p3 = list;
		return true;
	}

	public bool FilterSkillCastPreviewsByEffectableActorExistSkillInCDCountGreaterThan(int p1, bool p2, ref List<SkillCastPreview> p3)
	{
		if (p3 == null || !p3.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByEffectableActorExistSkillInCDCountGreaterThan skillCastPreviews param is null or empty");
			return false;
		}
		Func<BattleActorChar, bool> p4 = (BattleActorChar battleActorChar) => battleActorChar._0024RIC();
		if (!_0024CaA(p3, p1, p4).Any())
		{
			return p2;
		}
		return true;
	}

	public bool FilterSkillCastPreviewsByEffectableActorExistDebuffCountGreaterThan(int p1, bool p2, ref List<SkillCastPreview> p3)
	{
		if (p3 == null || !p3.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByEffectableActorExistDebuffCountGreaterThan skillCastPreviews param is null or empty");
			return false;
		}
		Func<BattleActorChar, bool> p4 = (BattleActorChar battleActorChar) => battleActorChar._0024XHC(BufCategory.BufCategory_Weak) >= p1;
		List<SkillCastPreview> list = _0024CaA(p3, p1, p4);
		if (!list.Any())
		{
			return p2;
		}
		p3 = list;
		return true;
	}

	public bool FilterSkillCastPreviewsByEffectableActorExistBuffCountGreaterThan(int p1, bool p2, ref List<SkillCastPreview> p3)
	{
		if (p3 == null || !p3.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByEffectableActorExistBuffCountGreaterThan skillCastPreviews param is null or empty");
			return false;
		}
		Func<BattleActorChar, bool> p4 = (BattleActorChar battleActorChar) => battleActorChar._0024XHC(BufCategory.BufCategory_Enhance) >= p1;
		List<SkillCastPreview> list = _0024CaA(p3, p1, p4);
		if (!list.Any())
		{
			return p2;
		}
		p3 = list;
		return true;
	}

	public bool FilterSkillCastPreviewsByEffectableActorsCountLess(bool p1, int p2, ref List<SkillCastPreview> p3)
	{
		if (p3 == null || !p3.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByEffectableActorsCountLess skillCastPreviews param is null or empty");
			return false;
		}
		List<SkillCastPreview> list = _0024caA(p3, p2);
		if (!list.Any())
		{
			return p1;
		}
		p3 = list;
		return true;
	}

	public bool IsSkillGroup(ActorSkillBase p1, SkillGroup p2)
	{
		if (p1 == null)
		{
			DebugUtility._0024VDb("IsSkillGroup skill params is null");
			return false;
		}
		return p1._0024vCA(p2);
	}

	public bool FilterSkillCastPreviewsByEffectableActorHealthPercentLessThanCountGreaterThan(int p1, int p2, bool p3, ref List<SkillCastPreview> p4)
	{
		if (p4 == null || !p4.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByEffectableActorHealthPercentLessThanCountGreaterThan skillCastPreviews param is null or empty");
			return false;
		}
		Func<BattleActorChar, bool> p5 = (BattleActorChar battleActorChar) => battleActorChar.GetHpPercent() <= p1;
		List<SkillCastPreview> list = _0024CaA(p4, p2, p5);
		if (!list.Any())
		{
			return p3;
		}
		p4 = list;
		return true;
	}

	public bool FilterSkillCastPreviewsByActorHealthPercentLess(int p1, bool p2, ref List<SkillCastPreview> p3)
	{
		if (p3 == null || !p3.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByActorHealthPercentLess param skillCastPreviews is null or empty");
			return false;
		}
		IEnumerable<BattleActorChar> p4 = _0024fAA(p3);
		IEnumerable<BattleActorChar> enumerable = _0024xZ(p4, p1);
		if (!enumerable.Any())
		{
			return p2;
		}
		p3 = _0024GaA(p3, enumerable);
		return true;
	}

	public bool FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountGreaterThan(int p1, bool p2, ref List<SkillCastPreview> p3)
	{
		if (p3 == null || !p3.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountGreaterThan param skillCastPreviews is null or empty");
			return false;
		}
		IEnumerable<BattleActorChar> actors = _0024naA();
		if (!actors.Any())
		{
			return p2;
		}
		Func<BattleActorChar, bool> p4 = (BattleActorChar value) => actors.Contains(value);
		List<SkillCastPreview> list = _0024CaA(p3, p1, p4);
		if (!list.Any())
		{
			return p2;
		}
		p3 = list;
		return true;
	}

	public bool _0024HbC(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountMax param skillCastPreviews is null or empty");
			return false;
		}
		IEnumerable<BattleActorChar> actors = _0024naA();
		if (!actors.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountMax actors is empty");
			return false;
		}
		Func<BattleActorChar, bool> p2 = (BattleActorChar value) => actors.Contains(value);
		p1 = _0024KaA(p1, p2);
		return true;
	}

	public void FilterSkillCastPreviewsNotSelf(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsNotSelf skillCastPreviews param is null or empty");
			return;
		}
		p1.RemoveAll((SkillCastPreview skillCastPreview) => skillCastPreview.m_selectGrid == skillCastPreview.m_stayGrid);
	}

	public void FilterSkillCastPreviewsBySelectGrid2MostFriendlyActorNearestEnemy(ref List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024VDb("FilterSkillCastPreviewsBySelectGrid2MostFriendlyActorNearestEnemy skillCastPreviews params is null or empty");
		}
		else if (_0024DaA().Any())
		{
			IEnumerable<BattleGrid> p2 = _0024PZ(p1);
			p2 = _0024laA(p2);
			p2 = _0024maA(p2);
			p1 = _0024IaA(p1, p2);
			p1 = _0024jaA(p1);
		}
		else
		{
			DebugUtility._0024WDb("FilterSkillCastPreviewsBySelectGrid2MostFriendlyActorNearestEnemy not have friendly actor");
		}
	}

	public void ResetSkillForEach()
	{
		_0024QN = 0;
	}

	public BattleGrid Get3By3Grid()
	{
		_0024AAA();
		BattleGrid result = _0024hN._0024oGC();
		BattleActorChar p = m_owner as BattleActorChar;
		foreach (BattleGrid stayableGrid in m_stayableGrids)
		{
			if (_0024KZ(p, stayableGrid))
			{
				return stayableGrid;
			}
		}
		return result;
	}

	private bool _0024KZ(BattleActorChar p1, BattleGrid p2)
	{
		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				Grid2D p3 = new Grid2D(p2._0024PfC() + i, p2._0024qfC() + j);
				BattleGrid battleGrid = m_compMap._0024wEC(p3);
				if (battleGrid == null)
				{
					return false;
				}
				if (!battleGrid._0024FH(p1))
				{
					return false;
				}
			}
		}
		return true;
	}

	private void _0024lZ()
	{
		if (((IBattleActorCharCompOwner)m_owner)._0024ntC()._0024jkC())
		{
			return;
		}
		foreach (ActorSkillBase item in m_compSkill4Char._0024rrC())
		{
			if (item != null && item._0024xCA() == AISkillCastType.AISkillCastType_Normal && _0024NZ(item) && m_compSkill4Char._0024siC(item._0024wtC(), out var _))
			{
				_0024rN.Add(item);
			}
		}
		foreach (int item2 in m_compBasicCtx._0024EGC())
		{
			ActorSkillBase actorSkillBase = m_compSkill4Char._0024SIC(item2);
			if (actorSkillBase != null && actorSkillBase._0024xCA() == AISkillCastType.AISkillCastType_Normal && _0024NZ(actorSkillBase) && actorSkillBase._0024bTC(out var _))
			{
				_0024RN.Add(actorSkillBase);
			}
		}
	}

	private void _0024LZ()
	{
		_0024rN.Sort((ActorSkillBase p1, ActorSkillBase p2) =>
		{
			int num = p2._0024oCA() - p1._0024oCA();
			return (num != 0) ? num : (p2._0024wtC() - p1._0024wtC());
		});
		_0024RN.Sort((ActorSkillBase p1, ActorSkillBase p2) =>
		{
			int num = p2._0024oCA() - p1._0024oCA();
			return (num != 0) ? num : (p2._0024wtC() - p1._0024wtC());
		});
	}

	private void _0024mZ()
	{
		_0024QN = 0;
		_0024rN.Clear();
		_0024RN.Clear();
		m_skillCastPreviews.Clear();
		_0024YN.Clear();
	}

	private void _0024MZ()
	{
		m_stayableGrids.Clear();
		m_maxCostStayableGrids.Clear();
		_0024TN = false;
		m_stayableGrid2Costs.Clear();
		_0024uN = false;
		m_stayableGrid2CostsIngoreCost.Clear();
	}

	public void _0024lsC()
	{
		_0024JN = null;
		_0024kN = null;
		_0024KN = null;
		_0024lN = false;
		_0024IN = false;
		_0024LN = false;
		_0024jN = false;
		_0024mN.Clear();
		_0024MN = BattleTeamType.Invalid;
		_0024nN = 0;
	}

	private static IEnumerable<SkillGroup> _0024nZ(ActorSkillBase p1)
	{
		List<SkillGroup> list = new List<SkillGroup>();
		if (p1._0024vCA(SkillGroup.SkillGroup_Show))
		{
			list.Add(SkillGroup.SkillGroup_Show);
		}
		if (p1._0024vCA(SkillGroup.SkillGroup_SingleAttack))
		{
			list.Add(SkillGroup.SkillGroup_SingleAttack);
		}
		if (p1._0024vCA(SkillGroup.SkillGroup_AOEAttack))
		{
			list.Add(SkillGroup.SkillGroup_AOEAttack);
		}
		if (p1._0024vCA(SkillGroup.SkillGroup_SingleHeal))
		{
			list.Add(SkillGroup.SkillGroup_SingleHeal);
		}
		if (p1._0024vCA(SkillGroup.SkillGroup_AOEHeal))
		{
			list.Add(SkillGroup.SkillGroup_AOEHeal);
		}
		if (p1._0024vCA(SkillGroup.SkillGroup_SingleAttackEnhance))
		{
			list.Add(SkillGroup.SkillGroup_SingleAttackEnhance);
		}
		if (p1._0024vCA(SkillGroup.SkillGroup_SingleArmorEnhance))
		{
			list.Add(SkillGroup.SkillGroup_SingleArmorEnhance);
		}
		if (p1._0024vCA(SkillGroup.SkillGroup_AOEEnhance))
		{
			list.Add(SkillGroup.SkillGroup_AOEEnhance);
		}
		if (p1._0024vCA(SkillGroup.SkillGroup_SingleWeak))
		{
			list.Add(SkillGroup.SkillGroup_SingleWeak);
		}
		if (p1._0024vCA(SkillGroup.SkillGroup_AOEWeak))
		{
			list.Add(SkillGroup.SkillGroup_AOEWeak);
		}
		if (p1._0024vCA(SkillGroup.SkillGroup_SingleDisperseDebuff))
		{
			list.Add(SkillGroup.SkillGroup_SingleDisperseDebuff);
		}
		if (p1._0024vCA(SkillGroup.SkillGroup_AOEDisperseDebuff))
		{
			list.Add(SkillGroup.SkillGroup_AOEDisperseDebuff);
		}
		if (p1._0024vCA(SkillGroup.SkillGroup_SingleDisperseBuff))
		{
			list.Add(SkillGroup.SkillGroup_SingleDisperseBuff);
		}
		if (p1._0024vCA(SkillGroup.SkillGroup_AOEDisperseBuff))
		{
			list.Add(SkillGroup.SkillGroup_AOEDisperseBuff);
		}
		if (p1._0024vCA(SkillGroup.SkillGroup_SelfEnhance))
		{
			list.Add(SkillGroup.SkillGroup_SelfEnhance);
		}
		if (p1._0024vCA(SkillGroup.SkillGroup_Protected))
		{
			list.Add(SkillGroup.SkillGroup_Protected);
		}
		if (p1._0024vCA(SkillGroup.SkillGroup_Aura))
		{
			list.Add(SkillGroup.SkillGroup_Aura);
		}
		if (p1._0024vCA(SkillGroup.SkillGroup_ActiveAgin))
		{
			list.Add(SkillGroup.SkillGroup_ActiveAgin);
		}
		if (p1._0024vCA(SkillGroup.SkillGroup_SingleMinusCoolDown))
		{
			list.Add(SkillGroup.SkillGroup_SingleMinusCoolDown);
		}
		if (p1._0024vCA(SkillGroup.SkillGroup_AOEMinusCoolDown))
		{
			list.Add(SkillGroup.SkillGroup_AOEMinusCoolDown);
		}
		if (p1._0024vCA(SkillGroup.SkillGroup_Summon))
		{
			list.Add(SkillGroup.SkillGroup_Summon);
		}
		if (p1._0024vCA(SkillGroup.SkillGroup_CooperateAttack))
		{
			list.Add(SkillGroup.SkillGroup_CooperateAttack);
		}
		if (p1._0024vCA(SkillGroup.SkillGroup_CooperateEnhance))
		{
			list.Add(SkillGroup.SkillGroup_CooperateEnhance);
		}
		if (p1._0024vCA(SkillGroup.SkillGroup_FacilitieWeak))
		{
			list.Add(SkillGroup.SkillGroup_FacilitieWeak);
		}
		if (p1._0024vCA(SkillGroup.SkillGroup_FacilitieEnhance))
		{
			list.Add(SkillGroup.SkillGroup_FacilitieEnhance);
		}
		return list;
	}

	private static bool _0024NZ(ActorSkillBase p1)
	{
		if (_0024tN.ContainsForSkillFuncType(p1._0024lCA()))
		{
			return false;
		}
		foreach (SkillGroup item in _0024SN)
		{
			if (p1._0024vCA(item))
			{
				return true;
			}
		}
		return false;
	}

	private IEnumerable<BattleGrid> _0024oZ(IEnumerable<SkillCastPreview> p1)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		foreach (SkillCastPreview item in p1)
		{
			BattleGrid stayGrid = item.m_stayGrid;
			if (!list.Contains(stayGrid))
			{
				list.Add(stayGrid);
			}
		}
		return list;
	}

	private IEnumerable<BattleGrid> _0024OZ(IEnumerable<SkillCastPreview> p1, Predicate<BattleGrid> p2)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		foreach (SkillCastPreview item in p1)
		{
			BattleGrid stayGrid = item.m_stayGrid;
			if (!list.Contains(stayGrid) && p2(stayGrid))
			{
				list.Add(stayGrid);
			}
		}
		return list;
	}

	private IEnumerable<BattleGrid> _0024pZ(IEnumerable<SkillCastPreview> p1)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		foreach (SkillCastPreview item in p1)
		{
			BattleGrid selectGrid = item.m_selectGrid;
			if (!list.Contains(selectGrid))
			{
				list.Add(selectGrid);
			}
		}
		return list;
	}

	private IEnumerable<BattleGrid> _0024PZ(IEnumerable<SkillCastPreview> p1)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		foreach (SkillCastPreview item in p1)
		{
			BattleGrid selectGrid = item.m_selectGrid2;
			if (selectGrid != null && !list.Contains(selectGrid))
			{
				list.Add(selectGrid);
			}
		}
		return list;
	}

	private IList<BattleActorChar> _0024qZ(IEnumerable<SkillCastPreview> p1)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (SkillCastPreview item in p1)
		{
			foreach (BattleActorChar effectableActor in item.m_effectableInfo.m_effectableActors)
			{
				if (effectableActor != null && !list.Contains(effectableActor))
				{
					list.Add(effectableActor);
				}
			}
		}
		return list;
	}

	private BattleGrid _0024QZ(Grid2D p1)
	{
		List<BattleGrid> p2 = m_compMoveable._0024WqC(m_compBasicCtx._0024GGC(), p1, out var _);
		return _0024FaA(p2);
	}

	private BattleGrid _0024rZ(IEnumerable<BattleActorChar> p1)
	{
		int num = int.MaxValue;
		IEnumerable<BattleGrid> p2 = null;
		foreach (BattleActorChar item in p1)
		{
			if (item != null)
			{
				List<BattleGrid> list = m_compMoveable._0024WqC(m_compBasicCtx._0024GGC(), item._0024GGC(), out var p3);
				if (p3 < num)
				{
					num = p3;
					p2 = list;
				}
			}
		}
		return _0024FaA(p2);
	}

	private BattleGrid _0024RZ(IEnumerable<BattleGrid> p1)
	{
		int num = int.MaxValue;
		BattleGrid result = null;
		foreach (BattleGrid item in p1)
		{
			if (item._0024FH(m_owner as BattleActorChar) && m_stayableGrid2CostsIngoreCost.ContainsKey(item))
			{
				int num2 = m_stayableGrid2CostsIngoreCost.get_Item(item);
				if (num2 < num)
				{
					num = num2;
					result = item;
				}
			}
		}
		return result;
	}

	private BattleGrid _0024sZ(IEnumerable<BattleGrid> p1)
	{
		foreach (BattleGrid item in p1)
		{
			BattleActorChar battleActorChar = item._0024JH();
			if (battleActorChar != null && !BattleTeamTypeRelationship._0024bYA(battleActorChar, m_owner as BattleActorChar))
			{
				return battleActorChar._0024oGC();
			}
		}
		return null;
	}

	private List<BattleActorChar> _0024SZ(IEnumerable<BattleActorChar> p1)
	{
		BattleGrid currGrid = GetCurrGrid();
		int num = int.MinValue;
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in p1)
		{
			if (item != null && item._0024wI())
			{
				int num2 = currGrid._0024Cf(item._0024oGC());
				if (num2 > num)
				{
					num = num2;
					list.Clear();
				}
				if (num2 == num)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	private List<BattleGrid> _0024tZ(IEnumerable<BattleGrid> p1)
	{
		BattleGrid currGrid = GetCurrGrid();
		int num = int.MaxValue;
		List<BattleGrid> list = new List<BattleGrid>();
		foreach (BattleGrid item in p1)
		{
			int num2 = item._0024Cf(currGrid);
			if (num2 < num)
			{
				num = num2;
				list.Clear();
			}
			if (num2 == num)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private List<BattleActorChar> _0024TZ(IEnumerable<BattleActorChar> p1)
	{
		int p2;
		return _0024uZ(p1, m_owner, out p2);
	}

	private List<BattleActorChar> _0024uZ(IEnumerable<BattleActorChar> p1, IBattleActorCompOwner p2, out int p3)
	{
		BattleGrid p4 = p2._0024QtC()._0024oGC();
		p3 = int.MaxValue;
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in p1)
		{
			if (item != null && item._0024wI())
			{
				int num = p4._0024Cf(item._0024oGC());
				if (num < p3)
				{
					p3 = num;
					list.Clear();
				}
				if (num == p3)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	private IEnumerable<BattleGrid> _0024UZ(IEnumerable<BattleGrid> p1, IEnumerable<BattleActorChar> p2)
	{
		int num = int.MaxValue;
		List<BattleGrid> list = new List<BattleGrid>();
		foreach (BattleGrid item in p1)
		{
			foreach (BattleActorChar item2 in p2)
			{
				if (item2 != null)
				{
					int num2 = item._0024Cf(item2._0024oGC());
					if (num2 < num)
					{
						num = num2;
						list.Clear();
					}
					if (num2 == num && !list.Contains(item))
					{
						list.Add(item);
					}
				}
			}
		}
		return list;
	}

	private IEnumerable<BattleGrid> _0024vZ(IEnumerable<BattleGrid> p1, IEnumerable<BattleActorChar> p2)
	{
		int num = int.MinValue;
		List<BattleGrid> list = new List<BattleGrid>();
		foreach (BattleGrid item in p1)
		{
			foreach (BattleActorChar item2 in p2)
			{
				if (item2 != null)
				{
					int num2 = item._0024Cf(item2._0024oGC());
					if (num2 > num)
					{
						num = num2;
						list.Clear();
					}
					if (num2 == num && !list.Contains(item))
					{
						list.Add(item);
					}
				}
			}
		}
		return list;
	}

	private IEnumerable<BattleGrid> _0024VZ(IEnumerable<BattleGrid> p1)
	{
		int num = int.MinValue;
		List<BattleGrid> list = new List<BattleGrid>();
		BattleGrid currGrid = GetCurrGrid();
		foreach (BattleGrid item in p1)
		{
			int num2 = currGrid._0024Cf(item);
			if (num2 > num)
			{
				num = num2;
				list.Clear();
			}
			if (num2 == num)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private int _0024wZ(Grid2D p1, int p2)
	{
		IEnumerable<BattleGrid> source = m_env._0024Jed(p1, p2);
		Func<BattleGrid, bool> predicate = (BattleGrid battleGrid) =>
		{
			BattleActorChar battleActorChar = battleGrid._0024JH();
			if (battleActorChar == null)
			{
				return false;
			}
			if (battleActorChar == m_owner)
			{
				return false;
			}
			if (BattleTeamTypeRelationship._0024AYA(battleActorChar))
			{
				return false;
			}
			return !BattleTeamTypeRelationship._0024BYA(battleActorChar._0024BGC(), m_compBasicCtx._0024BGC());
		};
		return source.Count(predicate);
	}

	private int _0024WZ(Grid2D p1, int p2)
	{
		IEnumerable<BattleGrid> source = m_env._0024Jed(p1, p2);
		Func<BattleGrid, bool> predicate = (BattleGrid battleGrid) =>
		{
			BattleActorChar battleActorChar = battleGrid._0024JH();
			if (battleActorChar == null)
			{
				return false;
			}
			if (battleActorChar == m_owner)
			{
				return false;
			}
			if (BattleTeamTypeRelationship._0024AYA(battleActorChar))
			{
				return false;
			}
			return BattleTeamTypeRelationship._0024BYA(battleActorChar._0024BGC(), m_compBasicCtx._0024BGC()) ? true : false;
		};
		return source.Count(predicate);
	}

	protected IEnumerable<BattleActorChar> _0024xZ(IEnumerable<BattleActorChar> p1, int p2)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in p1)
		{
			if (item != null && item._0024wI() && item.GetHpPercent() < p2)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private int _0024XZ(IEnumerable<BattleActorChar> p1, int p2)
	{
		int num = 0;
		foreach (BattleActorChar item in p1)
		{
			if (item != null && item._0024wI() && item.GetHpPercent() < p2)
			{
				num++;
			}
		}
		return num;
	}

	private static List<BattleActorChar> _0024yZ(IEnumerable<BattleActorChar> p1, ActorSkillBase p2)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		ActorSign p3 = p2._0024MCA();
		foreach (BattleActorChar item in p1)
		{
			if (item != null && item._0024wI() && ActorSignMultHelper.GetActorSignRestraint(p3, item._0024XgC()) > 0)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private static List<BattleActorChar> _0024YZ(IEnumerable<BattleActorChar> p1, ActorSkillBase p2)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		ActorSign p3 = p2._0024MCA();
		foreach (BattleActorChar item in p1)
		{
			if (item != null && item._0024wI() && ActorSignMultHelper.GetActorSignRestraint(p3, item._0024XgC()) == 0)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private IEnumerable<BattleActorChar> _0024zZ(IEnumerable<BattleActorChar> p1)
	{
		List<BattleActorChar> list = null;
		foreach (BattleActorChar item in p1)
		{
			if (item != null && item._0024wI() && item._0024RIC())
			{
				if (list == null)
				{
					list = new List<BattleActorChar>();
				}
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	private IEnumerable<BattleActorChar> _0024ZZ(IEnumerable<BattleActorChar> p1)
	{
		List<BattleActorChar> list = null;
		foreach (BattleActorChar item in p1)
		{
			if (item != null && item._0024wI() && item._0024xHC(BufCategory.BufCategory_Weak))
			{
				if (list == null)
				{
					list = new List<BattleActorChar>();
				}
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	private IEnumerable<BattleActorChar> _0024aaA(IEnumerable<BattleActorChar> p1)
	{
		List<BattleActorChar> list = null;
		foreach (BattleActorChar item in p1)
		{
			if (item != null && item._0024wI() && item._0024xHC(BufCategory.BufCategory_Enhance))
			{
				if (list == null)
				{
					list = new List<BattleActorChar>();
				}
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	private static List<BattleActorChar> _0024AaA(IEnumerable<BattleActorChar> p1, Func<BattleActorChar, int> p2)
	{
		int num = int.MaxValue;
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in p1)
		{
			if (item != null && item._0024wI())
			{
				int num2 = p2(item);
				if (num2 < num)
				{
					list.Clear();
					num = num2;
				}
				if (num == num2)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	private static List<BattleActorChar> _0024baA(IEnumerable<BattleActorChar> p1, Func<BattleActorChar, int> p2)
	{
		int num = int.MinValue;
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in p1)
		{
			if (item != null && item._0024wI())
			{
				int num2 = p2(item);
				if (num2 > num)
				{
					num = num2;
					list.Clear();
				}
				if (num == num2)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	private BattleActorChar _0024BaA(IEnumerable<BattleActorChar> p1)
	{
		BattleGrid currGrid = GetCurrGrid();
		int num = int.MaxValue;
		BattleActorChar result = null;
		foreach (BattleActorChar item in p1)
		{
			if (item != null && item._0024wI())
			{
				m_compMoveable._0024WqC(currGrid._0024DH(), item._0024GGC(), out var p2);
				if (p2 <= num)
				{
					num = p2;
					result = item;
				}
			}
		}
		return result;
	}

	private static List<SkillCastPreview> _0024caA(List<SkillCastPreview> p1, int p2)
	{
		List<SkillCastPreview> list = new List<SkillCastPreview>();
		foreach (SkillCastPreview item in p1)
		{
			if (item._0024rbA() < p2)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private static List<SkillCastPreview> _0024CaA(List<SkillCastPreview> p1, int p2, Func<BattleActorChar, bool> p3 = null)
	{
		List<SkillCastPreview> list = new List<SkillCastPreview>();
		foreach (SkillCastPreview item in p1)
		{
			if (item._0024rbA(p3) >= p2)
			{
				list.Add(item);
			}
		}
		return list;
	}

	protected List<BattleActorChar> _0024daA()
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		BattleTeamType p = m_compBasicCtx._0024BGC();
		foreach (BattleActorChar item in m_env._0024QVC())
		{
			if (item._0024wI() && item != m_owner && !BattleTeamTypeRelationship._0024AYA(item) && BattleTeamTypeRelationship._0024BYA(item._0024cGC()._0024VHA(), p))
			{
				list.Add(item);
			}
		}
		return list;
	}

	protected List<BattleActorChar> _0024DaA()
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		BattleTeamType p = m_compBasicCtx._0024BGC();
		foreach (BattleActorChar item in m_env._0024QVC())
		{
			if (item._0024wI() && !BattleTeamTypeRelationship._0024AYA(item) && BattleTeamTypeRelationship._0024BYA(item._0024cGC()._0024VHA(), p))
			{
				list.Add(item);
			}
		}
		return list;
	}

	protected List<BattleActorChar> _0024eaA()
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		BattleTeamType p = m_compBasicCtx._0024BGC();
		foreach (BattleActorChar item in m_env._0024QVC())
		{
			if (item._0024wI() && !BattleTeamTypeRelationship._0024AYA(item) && !BattleTeamTypeRelationship._0024BYA(item._0024cGC()._0024VHA(), p))
			{
				list.Add(item);
			}
		}
		return list;
	}

	protected List<BattleActorChar> _0024EaA(int p1)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in m_env._0024QVC())
		{
			if (item._0024wI() && item != m_owner && !BattleTeamTypeRelationship._0024AYA(item) && p1 == item._0024bGC())
			{
				list.Add(item);
			}
		}
		return list;
	}

	protected List<BattleActorChar> _0024faA(BattleTeamType p1)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in m_env._0024QVC())
		{
			if (item._0024wI() && item != m_owner && !BattleTeamTypeRelationship._0024AYA(item) && p1 == item._0024BGC())
			{
				list.Add(item);
			}
		}
		return list;
	}

	private BattleGrid _0024FaA(IEnumerable<BattleGrid> p1)
	{
		if (p1 == null)
		{
			return _0024hN._0024oGC();
		}
		BattleGrid battleGrid = null;
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		foreach (BattleGrid item in p1)
		{
			if (m_stayableGrid2Costs.ContainsKey(item) && item._0024FH(battleActorChar))
			{
				battleGrid = item;
			}
		}
		if (battleGrid == null)
		{
			battleGrid = battleActorChar._0024oGC();
		}
		return battleGrid;
	}

	private List<SkillCastPreview> _0024gaA(IEnumerable<SkillCastPreview> p1, BattleActorChar p2)
	{
		List<SkillCastPreview> list = null;
		foreach (SkillCastPreview item in p1)
		{
			if (item._0024RbA(p2))
			{
				if (list == null)
				{
					list = new List<SkillCastPreview>();
				}
				list.Add(item);
			}
		}
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptySkillCastPreviews;
		}
		return list;
	}

	private List<SkillCastPreview> _0024GaA(IEnumerable<SkillCastPreview> p1, IEnumerable<BattleActorChar> p2)
	{
		List<SkillCastPreview> list = null;
		foreach (SkillCastPreview item in p1)
		{
			foreach (BattleActorChar item2 in p2)
			{
				if (item._0024RbA(item2))
				{
					if (list == null)
					{
						list = new List<SkillCastPreview>();
					}
					list.Add(item);
					break;
				}
			}
		}
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptySkillCastPreviews;
		}
		return list;
	}

	private List<SkillCastPreview> _0024haA(IEnumerable<SkillCastPreview> p1, ICollection<BattleActorChar> p2)
	{
		List<SkillCastPreview> list = new List<SkillCastPreview>();
		foreach (SkillCastPreview item in p1)
		{
			BattleActorChar battleActorChar = null;
			battleActorChar = ((!item.m_isSelectSelfAsTarget) ? item.m_selectGrid._0024JH() : item.m_owner);
			if ((battleActorChar != null && p2.Contains(battleActorChar)) || (battleActorChar == null && p2.Count == 0))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private List<SkillCastPreview> _0024HaA(IEnumerable<SkillCastPreview> p1, IEnumerable<BattleGrid> p2)
	{
		List<SkillCastPreview> list = new List<SkillCastPreview>();
		foreach (SkillCastPreview item in p1)
		{
			foreach (BattleGrid item2 in p2)
			{
				if (item.m_stayGrid == item2)
				{
					list.Add(item);
					break;
				}
			}
		}
		return list;
	}

	private List<SkillCastPreview> _0024iaA(IEnumerable<SkillCastPreview> p1)
	{
		BattleGrid currGrid = GetCurrGrid();
		List<SkillCastPreview> list = null;
		foreach (SkillCastPreview item in p1)
		{
			if (item.m_stayGrid == currGrid)
			{
				if (list == null)
				{
					list = new List<SkillCastPreview>();
				}
				list.Add(item);
			}
		}
		return list;
	}

	private List<SkillCastPreview> _0024IaA(IEnumerable<SkillCastPreview> p1, IEnumerable<BattleGrid> p2)
	{
		List<SkillCastPreview> list = new List<SkillCastPreview>();
		foreach (SkillCastPreview item in p1)
		{
			foreach (BattleGrid item2 in p2)
			{
				if (item.m_selectGrid2 == item2)
				{
					list.Add(item);
					break;
				}
			}
		}
		return list;
	}

	private List<SkillCastPreview> _0024jaA(IEnumerable<SkillCastPreview> p1)
	{
		List<SkillCastPreview> list = new List<SkillCastPreview>();
		int num = int.MaxValue;
		foreach (SkillCastPreview item in p1)
		{
			if (item.m_moveCost < num)
			{
				num = item.m_moveCost;
				list.Clear();
			}
			if (item.m_moveCost == num)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private List<SkillCastPreview> _0024JaA(IEnumerable<SkillCastPreview> p1, IEnumerable<BattleGrid> p2)
	{
		List<SkillCastPreview> list = new List<SkillCastPreview>();
		foreach (SkillCastPreview item in p1)
		{
			foreach (BattleGrid item2 in p2)
			{
				if (item.m_selectGrid == item2)
				{
					list.Add(item);
					break;
				}
			}
		}
		return list;
	}

	private static List<SkillCastPreview> _0024kaA(List<SkillCastPreview> p1)
	{
		int num = int.MaxValue;
		List<SkillCastPreview> list = new List<SkillCastPreview>();
		foreach (SkillCastPreview item in p1)
		{
			int num2 = item._0024rbA();
			if (num2 < num)
			{
				num = num2;
				list.Clear();
			}
			if (num2 == num)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private static List<SkillCastPreview> _0024KaA(List<SkillCastPreview> p1, Func<BattleActorChar, bool> p2 = null)
	{
		int num = 0;
		List<SkillCastPreview> list = new List<SkillCastPreview>();
		foreach (SkillCastPreview item in p1)
		{
			int num2 = item._0024rbA(p2);
			if (num2 > num)
			{
				num = num2;
				list.Clear();
			}
			if (num2 == num)
			{
				list.Add(item);
			}
		}
		return list;
	}

	protected IEnumerable<BattleGrid> _0024laA(IEnumerable<BattleGrid> p1)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		int num = int.MinValue;
		foreach (BattleGrid item in p1)
		{
			int num2 = _0024WZ(item._0024DH(), 2);
			if (num2 > num)
			{
				num = num2;
				list.Clear();
			}
			if (num2 == num)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private UTuple<IEnumerable<BattleGrid>, int> _0024LaA(IEnumerable<BattleGrid> p1)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		int num = int.MinValue;
		foreach (BattleGrid item in p1)
		{
			int num2 = _0024wZ(item._0024DH(), 2);
			if (num2 > num)
			{
				num = num2;
				list.Clear();
			}
			if (num2 == num)
			{
				list.Add(item);
			}
		}
		return new UTuple<IEnumerable<BattleGrid>, int>(list, num);
	}

	protected IEnumerable<BattleGrid> _0024maA(IEnumerable<BattleGrid> p1)
	{
		List<BattleActorChar> list = _0024eaA();
		if (!list.Any())
		{
			return p1;
		}
		List<BattleActorChar> p2 = _0024TZ(list);
		return _0024UZ(p1, p2);
	}

	protected IEnumerable<BattleGrid> _0024MaA(IEnumerable<BattleGrid> p1)
	{
		List<BattleActorChar> list = _0024eaA();
		if (!list.Any())
		{
			return p1;
		}
		if (!(m_owner is BattleActorChar battleActorChar))
		{
			return p1;
		}
		BattleTeamBase battleTeamBase = battleActorChar._0024cGC();
		if (battleTeamBase == null)
		{
			return p1;
		}
		int num = int.MaxValue;
		IEnumerable<BattleActorChar> enumerable = null;
		foreach (BattleActorBase item in battleTeamBase._0024yHA())
		{
			if (item._0024VgC() == BattleActorType.Player || item._0024VgC() == BattleActorType.Npc)
			{
				List<BattleActorChar> list2 = _0024uZ(list, item, out var p2);
				if (p2 < num)
				{
					num = p2;
					enumerable = list2;
				}
			}
		}
		if (enumerable == null)
		{
			return p1;
		}
		return _0024UZ(p1, enumerable);
	}

	private IEnumerable<BattleActorChar> _0024naA()
	{
		List<BattleActorChar> list = _0024eaA();
		List<BattleGrid> list2 = new List<BattleGrid>();
		foreach (BattleActorChar item in list)
		{
			foreach (BattleGrid item2 in from p1 in item._0024ckC()
				where p1.m_selectable
				select p1.m_battleGrid)
			{
				if (!list2.Contains(item2))
				{
					list2.Add(item2);
				}
			}
		}
		if (!list2.Any())
		{
			return EnumerableEmptyRefs.EmptyActorChars;
		}
		List<BattleActorChar> list3 = new List<BattleActorChar>();
		foreach (BattleActorChar item3 in _0024daA())
		{
			if (list2.Contains(item3._0024oGC()))
			{
				list3.Add(item3);
			}
		}
		return list3;
	}

	private void _0024NaA()
	{
		m_compBasicCtx._0024cGC()._0024hiA();
		_0024oaA();
	}

	private void _0024oaA()
	{
		if (_0024iN == TeamMemberAIType.TeamMemberAIType_Turret && m_compCmdExec._0024ckC().Any((BattleGridInfo4Select battleGridInfo4Select) => battleGridInfo4Select.m_selectable))
		{
			BattleTeamType p = _0024MN;
			int p2 = _0024nN;
			_0024AjC((int)p, p2);
		}
	}

	public List<string> _0024OaA()
	{
		List<string> list = new List<string>();
		string value = "#";
		list.Add("角色AI模式@" + _0024iN);
		list.Add(" 1默认(Default)");
		list.Add(" 2跟随(Follow)");
		list.Add("  跟随角色@" + ((_0024KN == null) ? "#" : $"{ConfigDataUtils._0024Shb(_0024KN._0024EI().NameStrKey)}:{_0024KN._0024IJC()}:{_0024KN._0024wgC()}"));
		list.Add("  是否跟随优先@" + _0024lN);
		list.Add("  是否自由攻击@" + _0024LN);
		list.Add("  依赖阵营@" + _0024MN);
		list.Add("  依赖血量@" + _0024nN);
		list.Add(" 3移动(Transfer)");
		_0024mN.ForEach((BattleGrid p1) =>
		{
			value += p1._0024DH().ToString();
		});
		list.Add("  移动区域@" + value);
		list.Add("  是否移动优先@" + _0024IN);
		list.Add("  是否自由攻击@" + _0024LN);
		list.Add("  依赖阵营@" + _0024MN);
		list.Add("  依赖血量@" + _0024nN);
		list.Add(" 4集火(Harted)");
		list.Add("  是否移动优先@" + _0024IN);
		list.Add("  集火角色@" + ((_0024kN == null) ? "#" : $"{ConfigDataUtils._0024Shb(_0024kN._0024EI().NameStrKey)}:{_0024kN._0024IJC()}:{_0024kN._0024wgC()}"));
		list.Add("  是否自由攻击@" + _0024LN);
		list.Add("  依赖阵营@" + _0024MN);
		list.Add("  依赖血量@" + _0024nN);
		list.Add(" 5坚守(Guard)");
		list.Add("  坚守网格@" + ((_0024JN == null) ? "#" : _0024JN._0024DH().ToString()));
		list.Add("  依赖阵营@" + _0024MN);
		list.Add("  依赖血量@" + _0024nN);
		list.Add(" 6依赖(Dependent)");
		list.Add("  依赖小队@" + _0024MN);
		list.Add("  获取依赖血量@" + _0024nN);
		list.Add(" 7炮台(Turret)");
		list.Add("  依赖阵营@" + _0024MN);
		list.Add("  依赖血量@" + _0024nN);
		list.Add(" 8逃离(Escape)");
		list.Add("  警戒范围@" + _0024NN);
		list.Add("  依赖阵营@" + _0024MN);
		list.Add("  依赖血量@" + _0024nN);
		list.Add(" 9追击(PursueAttack)");
		list.Add("  追击BufId@" + _0024pN);
		list.Add("  是否BufId取反@" + _0024PN);
		list.Add("  自由开火@" + _0024LN);
		list.Add("  攻击优先@" + _0024jN);
		if (_0024iN == TeamMemberAIType.TeamMemberAIType_PursueAttack)
		{
			UpdateTargetActors();
		}
		_0024qN.ForEach((BattleActorChar p1) =>
		{
			if (p1 != null)
			{
				value += $"{p1._0024EI().ID}:{p1._0024IJC()}:{p1._0024wgC()}/";
			}
		});
		list.Add("  目标角色列表@" + value);
		return list;
	}

	public void _0024djC(int p1)
	{
		ConfigDataActorAiInfo configDataActorAiInfo = ConfigDataLoader.Instance.GetConfigDataActorAiInfo(p1);
		if (configDataActorAiInfo != null)
		{
			_0024paA(configDataActorAiInfo);
		}
	}

	private void _0024paA(ConfigDataActorAiInfo p1)
	{
		bool flag = false;
		switch (p1.AiType)
		{
		case TeamMemberAIType.TeamMemberAIType_Default:
			_0024WIC();
			break;
		case TeamMemberAIType.TeamMemberAIType_Follow:
		{
			int p32 = p1.AiTypeParam.get_Item(0);
			bool p33 = p1.AiTypeParam.get_Item(1) != 0;
			bool p34 = p1.AiTypeParam.get_Item(2) != 0;
			int p35 = p1.AiTypeParam.get_Item(3);
			int p36 = p1.AiTypeParam.get_Item(4);
			flag = _0024ZIC(p32, p33, p34, p35, p36);
			break;
		}
		case TeamMemberAIType.TeamMemberAIType_Transfer:
		{
			int p27 = p1.AiTypeParam.get_Item(0);
			bool p28 = p1.AiTypeParam.get_Item(1) != 0;
			bool p29 = p1.AiTypeParam.get_Item(2) != 0;
			int p30 = p1.AiTypeParam.get_Item(3);
			int p31 = p1.AiTypeParam.get_Item(4);
			flag = _0024ajC(p27, p28, p29, p30, p31);
			break;
		}
		case TeamMemberAIType.TeamMemberAIType_Harted:
		{
			int p22 = p1.AiTypeParam.get_Item(0);
			bool p23 = p1.AiTypeParam.get_Item(1) != 0;
			bool p24 = p1.AiTypeParam.get_Item(2) != 0;
			int p25 = p1.AiTypeParam.get_Item(3);
			int p26 = p1.AiTypeParam.get_Item(4);
			flag = _0024YIC(p22, p23, p24, p25, p26);
			break;
		}
		case TeamMemberAIType.TeamMemberAIType_Harted2:
		{
			int p17 = p1.AiTypeParam.get_Item(0);
			bool p18 = p1.AiTypeParam.get_Item(1) != 0;
			bool p19 = p1.AiTypeParam.get_Item(2) != 0;
			int p20 = p1.AiTypeParam.get_Item(3);
			int p21 = p1.AiTypeParam.get_Item(4);
			flag = _0024zIC(p17, p18, p19, p20, p21);
			break;
		}
		case TeamMemberAIType.TeamMemberAIType_Guard:
		{
			int p13 = p1.AiTypeParam.get_Item(0);
			int p14 = p1.AiTypeParam.get_Item(1);
			int p15 = p1.AiTypeParam.get_Item(2);
			int p16 = p1.AiTypeParam.get_Item(3);
			flag = _0024xIC(p13, p14, p15, p16);
			break;
		}
		case TeamMemberAIType.TeamMemberAIType_Turret:
		{
			int p11 = p1.AiTypeParam.get_Item(0);
			int p12 = p1.AiTypeParam.get_Item(1);
			flag = _0024XIC(p11, p12);
			break;
		}
		case TeamMemberAIType.TeamMemberAIType_Dependent:
		{
			int p9 = p1.AiTypeParam.get_Item(0);
			int p10 = p1.AiTypeParam.get_Item(1);
			flag = _0024AjC(p9, p10);
			break;
		}
		case TeamMemberAIType.TeamMemberAIType_Escape:
		{
			int p6 = p1.AiTypeParam.get_Item(0);
			bool p7 = p1.AiTypeParam.get_Item(1) == 1;
			int p8 = p1.AiTypeParam.get_Item(2);
			_0024bjC(p6, p7, p8);
			flag = true;
			break;
		}
		case TeamMemberAIType.TeamMemberAIType_PursueAttack:
		{
			int p2 = p1.AiTypeParam.get_Item(0);
			bool p3 = p1.AiTypeParam.get_Item(1) != 0;
			bool p4 = p1.AiTypeParam.get_Item(2) != 0;
			bool p5 = p1.AiTypeParam.get_Item(3) != 0;
			_0024BjC(p2, p3, p4, p5);
			flag = true;
			break;
		}
		default:
			DebugUtility._0024WDb("BattleActorCompAI.ChangeAiType not support. aiId:{0} type:{1} actorId:{2} charId:{3}", p1.ID, p1.AiType, m_compBasicCtx._0024wgC(), m_compBasicCommon._0024IJC());
			break;
		}
		if (!flag)
		{
			DebugUtility._0024WDb("BattleActorCompAI.ChangeAiType fail. aiId:{0} type:{1} actorId:{2} charId:{3}", p1.ID, p1.AiType, m_compBasicCtx._0024wgC(), m_compBasicCommon._0024IJC());
		}
	}

	public LogicEventCategory _0024UPC()
	{
		return LogicEventCategory.LogicEventCategory_SkillAndBattle;
	}

	public void _0024vPC(LogicEvent p1)
	{
		switch (p1.m_eventId)
		{
		case LogicEventIDDefine.LogicEventIDDefine_ActorDead:
		{
			LogicEventActorDead logicEventActorDead = p1 as LogicEventActorDead;
			_0024saA(logicEventActorDead.Actor._0024wgC());
			break;
		}
		case LogicEventIDDefine.LogicEventIDDefine_PostCastSkill:
		{
			LogicEventPostCastSkill logicEventPostCastSkill = p1 as LogicEventPostCastSkill;
			_0024taA(logicEventPostCastSkill.SkillId);
			break;
		}
		case LogicEventIDDefine.LogicEventIDDefine_BufAttach:
		{
			LogicEventBufAttach logicEventBufAttach = p1 as LogicEventBufAttach;
			_0024raA(logicEventBufAttach.Buf);
			break;
		}
		case LogicEventIDDefine.LogicEventIDDefine_SwapSkill:
		{
			LogicEventSwapSkill logicEventSwapSkill = p1 as LogicEventSwapSkill;
			_0024RaA(logicEventSwapSkill.SrcSkillId, logicEventSwapSkill.SwapSkillId);
			break;
		}
		case LogicEventIDDefine.LogicEventIDDefine_ActorLeaveBattle:
		{
			LogicEventActorLeaveBattle logicEventActorLeaveBattle = p1 as LogicEventActorLeaveBattle;
			_0024SaA(logicEventActorLeaveBattle.Actor);
			break;
		}
		}
	}

	public bool _0024wIC()
	{
		return _0024VN != null;
	}

	private bool _0024PaA()
	{
		if (_0024wIC())
		{
			if (m_env._0024jad() < _0024VN.m_castTurn)
			{
				return false;
			}
			Grid2D? grid2D = null;
			if (_0024VN.m_lockedActorId.HasValue)
			{
				BattleActorBase battleActorBase = m_env._0024Ved(_0024VN.m_lockedActorId.Value);
				if (battleActorBase == null)
				{
					DebugUtility._0024wDb("TryCastPredictSkill skillId:{0} could not find actor:{1}", _0024VN.m_predictedSkillId, _0024VN.m_lockedActorId.Value);
					return false;
				}
				grid2D = battleActorBase._0024GGC();
			}
			else if (_0024VN.m_lockedLocation.HasValue)
			{
				grid2D = _0024VN.m_lockedLocation;
			}
			else if (_0024VN.m_isAll)
			{
				grid2D = m_compBasicCtx._0024GGC();
			}
			Grid2D? grid2D2 = null;
			if (_0024VN.m_lockedActorId2.HasValue)
			{
				BattleActorBase battleActorBase2 = m_env._0024Ved(_0024VN.m_lockedActorId2.Value);
				if (battleActorBase2 == null)
				{
					DebugUtility._0024wDb("TryCastPredictSkill skillId:{0} could not find actor2:{1}", _0024VN.m_predictedSkillId, _0024VN.m_lockedActorId2.Value);
					return false;
				}
				grid2D2 = battleActorBase2._0024GGC();
			}
			else if (_0024VN.m_lockedLocation2.HasValue)
			{
				grid2D2 = _0024VN.m_lockedLocation2;
			}
			if (grid2D.HasValue)
			{
				int predictedSkillId = _0024VN.m_predictedSkillId;
				ActorSkillBase actorSkillBase = m_compSkill4Char._0024piC(predictedSkillId);
				int p = 0;
				if (actorSkillBase == null || !actorSkillBase._0024bTC(out p))
				{
					_0024QaA();
					return false;
				}
				Grid2D p2 = (grid2D2.HasValue ? grid2D2.Value : Grid2D.Null);
				m_genAIFightCmd = FightCmdGenerator._0024Nib(m_compBasicCtx._0024wgC(), m_compBasicCtx._0024GGC(), predictedSkillId, grid2D.Value, p2);
				return true;
			}
		}
		return false;
	}

	public void _0024LsC()
	{
		_0024yN.ResetState();
		for (EBTStatus eBTStatus = EBTStatus.BT_RUNNING; eBTStatus == EBTStatus.BT_RUNNING; eBTStatus = _0024yN.btexec())
		{
			Workspace.Instance._0024mE();
		}
	}

	public void _0024msC()
	{
		if (!_0024qaA() || _0024VN != null || !_0024WaA())
		{
			return;
		}
		_0024ksC();
		_0024LsC();
		foreach (KeyValuePair<long, SkillCastPreview> skillCastPreview in m_skillCastPreviews)
		{
			m_env._0024pgd(skillCastPreview.Value);
		}
	}

	private bool _0024qaA()
	{
		return _0024UN;
	}

	private void _0024QaA()
	{
		if (_0024VN != null)
		{
			_0024VaA();
			_0024XaA();
		}
	}

	private void _0024raA(ActorBufBase p1)
	{
		if ((p1._0024vl(p1: false) || p1._0024Ul(FightLogicFlag.FightLogicFlag_BanActiveSkill)) && _0024wIC())
		{
			_0024TaA();
		}
	}

	private void _0024RaA(int p1, int p2)
	{
		if (_0024wIC() && _0024VN.m_predictedSkillId == p1)
		{
			_0024QaA();
		}
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p2);
		if (configDataSkillInfo != null && configDataSkillInfo.AISkillCastType == AISkillCastType.AISkillCastType_Predict && !_0024UN)
		{
			_0024gZ();
		}
	}

	private void _0024saA(int p1)
	{
		if (_0024wIC() && (_0024VN.m_lockedActorId == p1 || _0024VN.m_lockedActorId2 == p1))
		{
			_0024TaA();
		}
	}

	private void _0024SaA(BattleActorBase p1)
	{
		if (_0024wIC() && (_0024VN.m_lockedActorId == p1._0024wgC() || _0024VN.m_lockedActorId2 == p1._0024wgC()))
		{
			bool p2 = p1._0024iGC();
			_0024TaA(p2);
		}
	}

	private void _0024taA(int p1)
	{
		if (_0024wIC() && _0024VN.m_predictedSkillId == p1)
		{
			_0024uaA();
		}
	}

	private void _0024TaA(bool p1 = true)
	{
		if (_0024VN != null)
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_0024VN.m_predictedSkillId);
			if (p1 && configDataSkillInfo.ContinueAfterBreakPredict == 0)
			{
				ActorSkillBase actorSkillBase = m_compSkill4Char._0024piC(_0024VN.m_predictedSkillId);
				actorSkillBase._0024hCA();
				DebugUtility._0024VDb("OnPredictSkillBreak skillId:{0} StartCoolDown charId:{1}", actorSkillBase._0024wtC(), m_owner._0024PtC()._0024wgC());
			}
			_0024waA();
			_0024XaA();
		}
	}

	private void _0024uaA()
	{
		if (_0024VN != null)
		{
			_0024VaA();
			_0024XaA();
		}
	}

	private void _0024UaA()
	{
		if (_0024VN != null)
		{
			_0024VaA();
			_0024XaA();
		}
	}

	private void _0024vaA()
	{
		if (!_0024WN)
		{
			m_owner._0024OtC()._0024hAb();
			m_owner._0024OtC()._0024AAb(_0024VN._0024obA());
			m_owner._0024OtC()._0024hAb();
			_0024WN = true;
		}
	}

	private void _0024VaA()
	{
		if (!_0024xN)
		{
			m_owner._0024OtC()._0024hAb();
			m_owner._0024OtC()._0024bAb(_0024VN.m_id);
			m_owner._0024OtC()._0024hAb();
			_0024xN = true;
		}
	}

	private void _0024waA()
	{
		if (!_0024XN)
		{
			m_owner._0024OtC()._0024hAb();
			m_owner._0024OtC()._0024aAb(_0024VN.m_id);
			m_owner._0024OtC()._0024hAb();
			_0024XN = true;
		}
	}

	private bool _0024WaA()
	{
		bool flag = false;
		_0024vN.Clear();
		foreach (ActorSkillBase item in m_compSkill4Char._0024biC())
		{
			if (item._0024bTC(out var _))
			{
				if (item._0024OCA())
				{
					flag = true;
				}
				_0024vN.Add(item);
			}
		}
		if (!flag)
		{
			return false;
		}
		_0024vN.Sort((ActorSkillBase actorSkillBase2, ActorSkillBase actorSkillBase) =>
		{
			int num = actorSkillBase._0024oCA() - actorSkillBase2._0024oCA();
			return (num != 0) ? num : (actorSkillBase._0024wtC() - actorSkillBase2._0024wtC());
		});
		return true;
	}

	private long _0024xaA()
	{
		return m_compBasicCtx._0024wgC() * 100000 + _0024wN++;
	}

	private void _0024XaA()
	{
		_0024WN = false;
		_0024XN = false;
		_0024xN = false;
		_0024VN = null;
	}

	public BattleGrid GetBattleGrid(int p1, int p2)
	{
		return m_env._0024eaC(p1, p2);
	}

	public bool GetNextSkillFromNextTurnByAll(ref ActorSkillBase p1)
	{
		if (_0024QN >= _0024vN.Count)
		{
			return false;
		}
		p1 = _0024vN.get_Item(_0024QN++);
		return true;
	}

	public bool GenerateCastPredictSkillCmd(List<SkillCastPreview> p1)
	{
		if (p1 == null || !p1.Any())
		{
			DebugUtility._0024WDb("GenerateCastPredictSkillCmd skillCastPreviews Params is null or empty");
			return false;
		}
		if (_0024wIC())
		{
			DebugUtility._0024WDb("GenerateCastPredictSkillCmd already in SkillPredictState");
			return false;
		}
		SkillCastPreview skillCastPreview = _0024yaA(p1);
		ActorSkillBase actorSkillBase = m_compSkill4Char._0024piC(skillCastPreview.m_skillId);
		if (!actorSkillBase._0024OCA())
		{
			DebugUtility._0024WDb("Skill is not predict,skillId:{0}", actorSkillBase._0024wtC());
			return false;
		}
		if (!actorSkillBase._0024pCA() && !actorSkillBase._0024PCA() && !actorSkillBase._0024qCA())
		{
			DebugUtility._0024WDb("predictSkill lockTargetType is invalid skillId:{0}", actorSkillBase._0024wtC());
			return false;
		}
		_0024aAA(skillCastPreview, actorSkillBase);
		_0024vaA();
		return true;
	}

	private SkillCastPreview _0024yaA(List<SkillCastPreview> p1)
	{
		SkillCastPreview skillCastPreview = p1.get_Item(0);
		if (p1.Count == 1)
		{
			return skillCastPreview;
		}
		ActorSkillBase actorSkillBase = m_compSkill4Char._0024piC(skillCastPreview.m_skillId);
		switch (actorSkillBase._0024XCA())
		{
		case AITargetFlag.AITargetFlag_FirstHpValueMax:
			return _0024zaA(p1, (BattleActorChar battleActorChar) => battleActorChar._0024UGC());
		case AITargetFlag.AITargetFlag_FirstHpValueMin:
			return _0024YaA(p1, (BattleActorChar battleActorChar) => battleActorChar._0024UGC());
		case AITargetFlag.AITargetFlag_FirstHpMax:
			return _0024zaA(p1, (BattleActorChar battleActorChar) => battleActorChar.GetHpPercent());
		case AITargetFlag.AITargetFlag_FirstHpMix:
			return _0024YaA(p1, (BattleActorChar battleActorChar) => battleActorChar.GetHpPercent());
		case AITargetFlag.AITargetFlag_FirstAttackAndSpiritHighest:
			if (actorSkillBase._0024lCA() == SkillFuncType.SkillFuncType_DoubleNonNormal)
			{
				return _0024ZaA(m_skillCastPreviews.Values.ToList(), (BattleActorChar battleActorChar) => (int)(long)battleActorChar.GetAttack(), (BattleActorChar battleActorChar) => (int)(long)battleActorChar.GetSpirit());
			}
			break;
		}
		return skillCastPreview;
	}

	private static SkillCastPreview _0024YaA(List<SkillCastPreview> p1, Func<BattleActorChar, int> p2)
	{
		int num = int.MaxValue;
		SkillCastPreview result = p1.get_Item(0);
		foreach (SkillCastPreview item in p1)
		{
			if (item.m_selectGrid == null)
			{
				continue;
			}
			BattleActorChar battleActorChar = item.m_selectGrid._0024JH();
			if (battleActorChar != null)
			{
				int num2 = p2(battleActorChar);
				if (num2 < num)
				{
					num = num2;
					result = item;
				}
			}
		}
		return result;
	}

	private static SkillCastPreview _0024zaA(List<SkillCastPreview> p1, Func<BattleActorChar, int> p2)
	{
		int num = int.MinValue;
		SkillCastPreview result = p1.get_Item(0);
		foreach (SkillCastPreview item in p1)
		{
			if (item.m_selectGrid == null)
			{
				continue;
			}
			BattleActorChar battleActorChar = item.m_selectGrid._0024JH();
			if (battleActorChar != null)
			{
				int num2 = p2(battleActorChar);
				if (num2 > num)
				{
					num = num2;
					result = item;
				}
			}
		}
		return result;
	}

	private static SkillCastPreview _0024ZaA(List<SkillCastPreview> p1, Func<BattleActorChar, int> p2, Func<BattleActorChar, int> p3)
	{
		int num = int.MinValue;
		SkillCastPreview result = p1.get_Item(0);
		List<SkillCastPreview> list = new List<SkillCastPreview>();
		foreach (SkillCastPreview item in p1)
		{
			if (item.m_selectGrid == null)
			{
				continue;
			}
			BattleActorChar battleActorChar = item.m_selectGrid._0024JH();
			if (battleActorChar != null)
			{
				int num2 = p2(battleActorChar);
				if (num2 > num)
				{
					num = num2;
					result = item;
					list.Clear();
					list.Add(item);
				}
				else if (num2 == num)
				{
					list.Add(item);
				}
			}
		}
		num = int.MinValue;
		foreach (SkillCastPreview item2 in list)
		{
			if (item2.m_selectGrid2 == null)
			{
				continue;
			}
			BattleActorChar battleActorChar2 = item2.m_selectGrid2._0024JH();
			if (battleActorChar2 != null)
			{
				int num3 = p3(battleActorChar2);
				if (num3 > num)
				{
					num = num3;
					result = item2;
				}
			}
		}
		return result;
	}

	public bool CanCastNextTurnSkill(BattleGrid p1, ActorSkillBase p2, ref List<SkillCastPreview> p3)
	{
		if (!_0024vN.Contains(p2))
		{
			DebugUtility._0024WDb("CanCastNextTurnSkill skill is invalid");
			return false;
		}
		_0024BAA(p2);
		p3 = _0024IAA(p2._0024wtC(), p1);
		return p3.Count != 0;
	}

	public bool IsPredictSkill(ActorSkillBase p1)
	{
		if (p1 == null)
		{
			DebugUtility._0024WDb("IsPredictSkill is null");
			return false;
		}
		return p1._0024OCA();
	}

	private void _0024aAA(SkillCastPreview p1, ActorSkillBase p2)
	{
		BattleActorChar battleActorChar = p1.m_selectGrid._0024JH();
		int? lockedActorId = null;
		if (battleActorChar != null)
		{
			lockedActorId = battleActorChar._0024wgC();
		}
		BattleGrid selectGrid = p1.m_selectGrid2;
		int? lockedActorId2 = null;
		if (selectGrid != null)
		{
			BattleActorChar battleActorChar2 = selectGrid._0024JH();
			if (battleActorChar2 != null)
			{
				lockedActorId2 = battleActorChar2._0024wgC();
			}
		}
		_0024VN = new SkillPredictInfo();
		_0024VN.m_id = _0024xaA();
		_0024VN.m_srcActorId = m_compBasicCtx._0024wgC();
		_0024VN.m_predictedSkillId = p1.m_skillId;
		if (p2._0024pCA())
		{
			_0024VN.m_lockedActorId = lockedActorId;
			_0024VN.m_lockedActorId2 = lockedActorId2;
		}
		else if (p2._0024PCA())
		{
			_0024VN.m_lockedLocation = p1.m_selectGrid._0024DH();
			if (selectGrid != null)
			{
				_0024VN.m_lockedLocation2 = selectGrid._0024DH();
			}
		}
		else if (p2._0024qCA())
		{
			_0024VN.m_isAll = true;
		}
		_0024VN.m_castTurn = m_env._0024jad() + p2._0024QCA() + 1;
	}

	protected void _0024AAA()
	{
		if (_0024TN)
		{
			return;
		}
		_0024TN = true;
		m_stayableGrid2Costs.Clear();
		m_maxCostStayableGrids.Clear();
		int num = 0;
		IEnumerable<KeyValuePair<BattleGrid, int>> enumerable = m_compMoveable._0024UqC();
		if (enumerable == null)
		{
			return;
		}
		foreach (KeyValuePair<BattleGrid, int> item in enumerable)
		{
			m_stayableGrids.Add(item.Key);
			m_stayableGrid2Costs.Add(item.Key, item.Value);
			if (num <= item.Value)
			{
				if (num < item.Value)
				{
					m_maxCostStayableGrids.Clear();
					num = item.Value;
				}
				m_maxCostStayableGrids.Add(item.Key);
			}
		}
	}

	protected void _0024bAA()
	{
		if (_0024uN)
		{
			return;
		}
		_0024uN = true;
		m_stayableGrid2CostsIngoreCost.Clear();
		foreach (KeyValuePair<BattleGrid, int> item in m_compMoveable._0024vqC())
		{
			m_stayableGridsIngoreCost.Add(item.Key);
			m_stayableGrid2CostsIngoreCost.Add(item.Key, item.Value);
		}
	}

	protected void _0024BAA(ActorSkillBase p1)
	{
		if (p1 == null || _0024YN.Contains(p1._0024wtC()))
		{
			return;
		}
		_0024YN.Add(p1._0024wtC());
		_0024AAA();
		BattleGrid battleGrid = m_owner._0024QtC()._0024oGC();
		if (p1._0024lCA() == SkillFuncType.SkillFuncType_SummonOnTwoPos || p1._0024lCA() == SkillFuncType.SkillFuncType_SummonFacilitieOnTwoPos)
		{
			_0024cAA(battleGrid, p1);
			return;
		}
		foreach (BattleGrid stayableGrid in m_stayableGrids)
		{
			m_compMoveable._0024yJC(stayableGrid._0024DH());
			_0024cAA(stayableGrid, p1);
		}
		m_compMoveable._0024yJC(battleGrid._0024DH(), p2: false);
	}

	private void _0024cAA(BattleGrid p1, ActorSkillBase p2)
	{
		List<BattleGridInfo4Select> list = p2._0024juC(p1);
		SkillFuncType skillFuncType = p2._0024lCA();
		foreach (BattleGridInfo4Select item in (IEnumerable<BattleGridInfo4Select>)list)
		{
			if (item.m_selectable)
			{
				switch (skillFuncType)
				{
				case SkillFuncType.SkillFuncType_Teleport:
				case SkillFuncType.SkillFuncType_SummonOnTwoPos:
				case SkillFuncType.SkillFuncType_TeleportFacilitie:
				case SkillFuncType.SkillFuncType_SummonFacilitieOnTwoPos:
				case SkillFuncType.SkillFuncType_NorNormalLine:
					_0024dAA(p1, item.m_battleGrid, p2, p4: false);
					break;
				case SkillFuncType.SkillFuncType_TeleportAndCastDirSkill:
				case SkillFuncType.SkillFuncType_SelectTargetAndDir:
				case SkillFuncType.SkillFuncType_DisplaceToFacilitie:
				case SkillFuncType.SkillFuncType_TeleportAndSummonRush:
				case SkillFuncType.SkillFuncType_SelectTargetAndDirWithOtherCharacter:
				case SkillFuncType.SkillFuncType_DivertBufBetweenTwoSelect:
					_0024dAA(p1, item.m_battleGrid, p2, p4: true);
					break;
				case SkillFuncType.SkillFuncType_AttachBufOnTwoPos:
				case SkillFuncType.SkillFuncType_DoubleNonNormal:
					_0024eAA(p1, item.m_battleGrid, p2);
					break;
				default:
					_0024CAA(p1, item.m_battleGrid, p2);
					break;
				}
			}
		}
	}

	private void _0024CAA(BattleGrid p1, BattleGrid p2, ActorSkillBase p3)
	{
		if (p2 != null && p2._0024JH() != null && !p2._0024JH()._0024wI())
		{
			return;
		}
		long p4 = SkillCastPreview._0024PbA(p1, p2, p3._0024wtC());
		if (!_0024GAA(p4))
		{
			BattleActorChar battleActorChar = p2._0024JH();
			if (battleActorChar != null && !m_compBasicCtx._0024cGC()._0024WiA(battleActorChar._0024bGC()))
			{
				return;
			}
			PreviewEffectableInfo previewEffectableInfo = _0024EAA(p1, p2, p3);
			if (!previewEffectableInfo.m_effectableActors.Any())
			{
				return;
			}
			bool flag = false;
			foreach (BattleActorChar effectableActor in previewEffectableInfo.m_effectableActors)
			{
				if (effectableActor == null)
				{
					flag = true;
					break;
				}
				if (m_compBasicCtx._0024cGC()._0024WiA(effectableActor._0024bGC()))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				bool p5 = p3._0024MuC(p2, p1);
				SkillCastPreview skillCastPreview = m_env._0024Ogd();
				skillCastPreview._0024ObA((BattleActorChar)m_owner, p1, m_stayableGrid2Costs.get_Item(p1), p2, p3._0024wtC(), previewEffectableInfo, p5);
				_0024gAA(skillCastPreview);
			}
		}
		else
		{
			DebugUtility._0024WDb("key duplicate");
		}
	}

	private bool _0024dAA(BattleGrid p1, BattleGrid p2, ActorSkillBase p3, bool p4)
	{
		if (p2 != null && p2._0024JH() != null && !p2._0024JH()._0024wI())
		{
			return false;
		}
		BattleActorChar battleActorChar = p2._0024JH();
		if (battleActorChar != null && !m_compBasicCtx._0024cGC()._0024WiA(battleActorChar._0024bGC()))
		{
			return false;
		}
		PreviewEffectableInfo p5 = _0024EAA(p1, p2, p3);
		if (!p5.m_effectableActors.Any())
		{
			return false;
		}
		bool result = false;
		bool p6 = p3._0024MuC(p2, p1);
		foreach (BattleGridInfo4Select item in p3._0024aEA(p2))
		{
			if (!item.m_selectable)
			{
				continue;
			}
			BattleGrid battleGrid = item.m_battleGrid;
			long p7 = SkillCastPreview._0024qbA(p1, p2, battleGrid, p3._0024wtC());
			if (!_0024GAA(p7))
			{
				if (p4)
				{
					_0024DAA(p3, p1, p2, battleGrid, ref p5);
				}
				SkillCastPreview skillCastPreview = m_env._0024Ogd();
				skillCastPreview._0024pbA((BattleActorChar)m_owner, p1, m_stayableGrid2Costs.get_Item(p1), p2, battleGrid, p3._0024wtC(), p5, p6);
				_0024gAA(skillCastPreview);
				result = true;
			}
		}
		return result;
	}

	private void _0024DAA(ActorSkillBase p1, BattleGrid p2, BattleGrid p3, BattleGrid p4, ref PreviewEffectableInfo p5)
	{
		List<BattleActorChar> list = p1._0024muC(p2, p3, p4);
		if (p5.m_effectableActors.Count > 0)
		{
			p5 = new PreviewEffectableInfo();
		}
		foreach (BattleActorChar item in list)
		{
			if (item == null || item._0024wI())
			{
				p5.m_effectableActors.Add(item);
			}
		}
	}

	private void _0024eAA(BattleGrid p1, BattleGrid p2, ActorSkillBase p3)
	{
		if (!_0024dAA(p1, p2, p3, p4: false))
		{
			_0024CAA(p1, p2, p3);
		}
	}

	private PreviewEffectableInfo _0024EAA(BattleGrid p1, BattleGrid p2, ActorSkillBase p3)
	{
		PreviewEffectableInfo previewEffectableInfo = null;
		if (!p3._0024gEA())
		{
			foreach (KeyValuePair<long, SkillCastPreview> skillCastPreview in m_skillCastPreviews)
			{
				SkillCastPreview value = skillCastPreview.Value;
				if (value.m_skillId == p3._0024wtC() && value.m_selectGrid == p2 && value.m_stayGrid == p1)
				{
					previewEffectableInfo = value.m_effectableInfo;
					break;
				}
			}
		}
		if (previewEffectableInfo == null)
		{
			previewEffectableInfo = new PreviewEffectableInfo();
			foreach (BattleActorChar item in p3._0024muC(p1, p2))
			{
				if (item == null || item._0024wI())
				{
					previewEffectableInfo.m_effectableActors.Add(item);
				}
			}
		}
		return previewEffectableInfo;
	}

	private IEnumerable<BattleActorChar> _0024fAA(IEnumerable<SkillCastPreview> p1, Func<BattleActorChar, bool> p2 = null)
	{
		List<BattleActorChar> list = null;
		foreach (SkillCastPreview item in p1)
		{
			foreach (BattleActorChar effectableActor in item.m_effectableInfo.m_effectableActors)
			{
				if (list == null)
				{
					list = new List<BattleActorChar>();
				}
				if (effectableActor != null && !list.Contains(effectableActor) && (p2 == null || p2(effectableActor)))
				{
					list.Add(effectableActor);
				}
			}
		}
		if (list != null)
		{
			return list;
		}
		return EnumerableEmptyRefs.EmptyActorChars;
	}

	private static List<BattleActorChar> _0024FAA(IEnumerable<SkillCastPreview> p1)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (SkillCastPreview item in p1)
		{
			BattleActorChar battleActorChar = null;
			battleActorChar = ((!item.m_isSelectSelfAsTarget) ? item.m_selectGrid._0024JH() : item.m_owner);
			if (battleActorChar != null && !list.Contains(battleActorChar))
			{
				list.Add(battleActorChar);
			}
		}
		return list;
	}

	protected void _0024gAA(SkillCastPreview p1)
	{
		if (!m_skillCastPreviews.ContainsKey(p1.m_key))
		{
			m_skillCastPreviews.set_Item(p1.m_key, p1);
		}
	}

	protected bool _0024GAA(long p1)
	{
		return m_skillCastPreviews.ContainsKey(p1);
	}

	protected SkillCastPreview _0024hAA(long p1)
	{
		if (m_skillCastPreviews.TryGetValue(p1, out var value))
		{
			return value;
		}
		return null;
	}

	protected List<SkillCastPreview> _0024HAA(int p1)
	{
		List<SkillCastPreview> list = null;
		foreach (KeyValuePair<long, SkillCastPreview> skillCastPreview in m_skillCastPreviews)
		{
			if (skillCastPreview.Value.m_skillId == p1)
			{
				if (list == null)
				{
					list = new List<SkillCastPreview>();
				}
				list.Add(skillCastPreview.Value);
			}
		}
		if (list == null)
		{
			return _0024sN;
		}
		return list;
	}

	protected List<SkillCastPreview> _0024iAA(int p1, BattleGrid p2 = null)
	{
		List<SkillCastPreview> list = null;
		foreach (KeyValuePair<long, SkillCastPreview> skillCastPreview in m_skillCastPreviews)
		{
			if (skillCastPreview.Value.m_skillId == p1 && (p2 == null || skillCastPreview.Value.m_stayGrid == p2))
			{
				if (list == null)
				{
					list = new List<SkillCastPreview>();
				}
				list.Add(skillCastPreview.Value);
			}
		}
		if (list == null)
		{
			return _0024sN;
		}
		return list;
	}

	protected List<SkillCastPreview> _0024IAA(int p1, BattleGrid p2 = null)
	{
		List<SkillCastPreview> list = null;
		foreach (KeyValuePair<long, SkillCastPreview> skillCastPreview in m_skillCastPreviews)
		{
			if (skillCastPreview.Value.m_skillId == p1 && (p2 == null || skillCastPreview.Value.m_selectGrid == p2))
			{
				if (list == null)
				{
					list = new List<SkillCastPreview>();
				}
				list.Add(skillCastPreview.Value);
			}
		}
		if (list == null)
		{
			return _0024sN;
		}
		return list;
	}

	private IEnumerable<long> _0024jAA(IEnumerable<SkillCastPreview> p1, int p2)
	{
		if (!p1.Any())
		{
			return EnumerableEmptyRefs.EmptyLongs;
		}
		List<long> list = new List<long>();
		int num = 0;
		foreach (SkillCastPreview item in p1)
		{
			int num2 = _0024XZ(item.m_effectableInfo.m_effectableActors, p2);
			if (num2 > num)
			{
				num = num2;
				list.Clear();
				list.Add(item.m_key);
			}
			else if (num2 == num && num2 > 0)
			{
				list.Add(item.m_key);
			}
		}
		return list;
	}

	private IEnumerable<long> _0024JAA(IEnumerable<SkillCastPreview> p1)
	{
		if (!p1.Any())
		{
			return EnumerableEmptyRefs.EmptyLongs;
		}
		List<long> list = new List<long>();
		int num = int.MaxValue;
		foreach (SkillCastPreview item in p1)
		{
			int num2 = int.MaxValue;
			foreach (BattleActorChar effectableActor in item.m_effectableInfo.m_effectableActors)
			{
				if (effectableActor != null && effectableActor.GetCurrHp() < num2)
				{
					num2 = effectableActor.GetCurrHp();
				}
			}
			if (num2 == num)
			{
				list.Add(item.m_key);
			}
			else if (num2 < num)
			{
				num = num2;
				list.Clear();
				list.Add(item.m_key);
			}
		}
		return list;
	}

	private IEnumerable<long> _0024kAA(IEnumerable<SkillCastPreview> p1)
	{
		if (!p1.Any())
		{
			return EnumerableEmptyRefs.EmptyLongs;
		}
		int num = 0;
		List<long> list = new List<long>();
		foreach (SkillCastPreview item in p1)
		{
			int count = item.m_effectableInfo.m_effectableActors.Count;
			if (count > num)
			{
				num = count;
				list.Clear();
				list.Add(item.m_key);
			}
			else if (count == num)
			{
				list.Add(item.m_key);
			}
		}
		return list;
	}

	private IEnumerable<long> _0024KAA(IEnumerable<SkillCastPreview> p1, ActorSkillBase p2)
	{
		if (!p1.Any())
		{
			return EnumerableEmptyRefs.EmptyLongs;
		}
		int num = 0;
		List<long> list = new List<long>();
		foreach (SkillCastPreview item in p1)
		{
			int num2 = Enumerable.Count(item.m_effectableInfo.m_effectableActors, (BattleActorChar battleActorChar) => battleActorChar != null && ActorSignMultHelper.GetActorSignRestraint(p2._0024MCA(), battleActorChar._0024XgC()) > 0);
			if (num2 > num)
			{
				num = num2;
				list.Clear();
				list.Add(item.m_key);
			}
			else if (num2 == num)
			{
				list.Add(item.m_key);
			}
		}
		return list;
	}

	private IEnumerable<long> _0024lAA(IEnumerable<SkillCastPreview> p1, ActorSkillBase p2)
	{
		if (!p1.Any())
		{
			return EnumerableEmptyRefs.EmptyLongs;
		}
		int num = int.MaxValue;
		List<long> list = new List<long>();
		foreach (SkillCastPreview item in p1)
		{
			int num2 = Enumerable.Count(item.m_effectableInfo.m_effectableActors, (BattleActorChar battleActorChar) => battleActorChar != null && ActorSignMultHelper.GetActorSignRestraint(p2._0024MCA(), battleActorChar._0024XgC()) > 0);
			if (num2 < num)
			{
				num = num2;
				list.Clear();
				list.Add(item.m_key);
			}
			else if (num2 == num)
			{
				list.Add(item.m_key);
			}
		}
		return list;
	}

	public int _0024CjC()
	{
		return _0024zN;
	}

	public void _0024cjC(int p1)
	{
		ConfigDataSBSectActorAiTacticInfo configDataSBSectActorAiTacticInfo = ConfigDataLoader.Instance.GetConfigDataSBSectActorAiTacticInfo(p1);
		if (configDataSBSectActorAiTacticInfo != null)
		{
			_0024zN = p1;
			if (configDataSBSectActorAiTacticInfo.BtName != BtName.BtName_Null)
			{
				_0024VIC(configDataSBSectActorAiTacticInfo.BtName);
			}
			if (configDataSBSectActorAiTacticInfo.AiType != TeamMemberAIType.TeamMemberAIType_Default)
			{
				_0024LAA(configDataSBSectActorAiTacticInfo.AiType);
			}
		}
	}

	private void _0024LAA(TeamMemberAIType p1)
	{
		ConfigDataSBSectActorAiTacticInfo configDataSBSectActorAiTacticInfo = ConfigDataLoader.Instance.GetConfigDataSBSectActorAiTacticInfo(_0024zN);
		switch (p1)
		{
		case TeamMemberAIType.TeamMemberAIType_Guard:
		{
			Grid2D p3 = m_compBasicCtx._0024GGC();
			if (Grid2D._0024HFb(p3, Grid2D.Null) && Grid2D._0024HFb(p3, Grid2D.Zero))
			{
				int p2 = ((configDataSBSectActorAiTacticInfo.AiTypeParam.Count > 0) ? configDataSBSectActorAiTacticInfo.AiTypeParam.get_Item(0) : 0);
				_0024GZ(p3.X, p3.Y, (int)m_compBasicCtx._0024BGC(), p2);
			}
			break;
		}
		case TeamMemberAIType.TeamMemberAIType_Turret:
		{
			int p2 = ((configDataSBSectActorAiTacticInfo.AiTypeParam.Count > 0) ? configDataSBSectActorAiTacticInfo.AiTypeParam.get_Item(0) : 0);
			_0024XIC((int)m_compBasicCtx._0024BGC(), p2);
			break;
		}
		case TeamMemberAIType.TeamMemberAIType_Dependent:
		{
			int p2 = ((configDataSBSectActorAiTacticInfo.AiTypeParam.Count > 0) ? configDataSBSectActorAiTacticInfo.AiTypeParam.get_Item(0) : 0);
			_0024AjC((int)m_compBasicCtx._0024BGC(), p2);
			break;
		}
		default:
			DebugUtility._0024WDb("BattleActorCompAI.ChangeAiTypeByTactic not support. aiTacticId:{0} type:{1} actorId:{2} charId:{3}", _0024zN, p1, m_compBasicCtx._0024wgC(), m_compBasicCommon._0024IJC());
			break;
		}
	}

	private BattleGrid _0024mAA(IEnumerable<BattleGrid> p1)
	{
		return _0024MAA(p1, (BattleActorBase battleActorBase, BattleActorBase battleActorBase2) =>
		{
			if (battleActorBase == null || battleActorBase2 == null)
			{
				return false;
			}
			return battleActorBase != battleActorBase2 && BattleTeamTypeRelationship._0024BYA(battleActorBase._0024BGC(), battleActorBase2._0024BGC());
		});
	}

	private BattleGrid _0024MAA(IEnumerable<BattleGrid> p1, Func<BattleActorBase, BattleActorBase, bool> p2)
	{
		BattleGrid result = null;
		int num = int.MaxValue;
		foreach (BattleActorChar item in m_env._0024QVC())
		{
			if (item._0024wI() && !BattleTeamTypeRelationship._0024AYA(item) && p2((BattleActorBase)m_owner, item))
			{
				BattleGrid battleGrid = _0024nAA(p1, item._0024oGC(), out var p3);
				if (p3 < num)
				{
					num = p3;
					result = battleGrid;
				}
			}
		}
		return result;
	}

	private BattleGrid _0024nAA(IEnumerable<BattleGrid> p1, BattleGrid p2, out int p3)
	{
		BattleGrid battleGrid = _0024hN._0024oGC();
		p3 = int.MaxValue;
		BattleGrid result = null;
		foreach (BattleGrid item in p1)
		{
			m_compMoveable._0024yJC(item._0024DH());
			m_compMoveable._0024WqC(item._0024DH(), p2._0024DH(), out var p4);
			if (p3 > p4)
			{
				p3 = p4;
				result = item;
			}
		}
		m_compMoveable._0024yJC(battleGrid._0024DH(), p2: false);
		return result;
	}

	private bool _0024NAA(BattleActorBase p1, BattleActorBase p2)
	{
		if (p1 == null || p2 == null)
		{
			return false;
		}
		if (p1 == p2)
		{
			return false;
		}
		return BattleTeamTypeRelationship._0024BYA(p1._0024BGC(), p2._0024BGC());
	}
}
