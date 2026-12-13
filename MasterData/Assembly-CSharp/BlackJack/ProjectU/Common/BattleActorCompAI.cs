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

	private IBattleActorCompGridCtx _0024gN;

	private AIAgent _0024GN;

	protected string m_initBtName;

	protected string m_currentBtName;

	private TeamMemberAIType _0024hN;

	protected FightCmd m_genAIFightCmd;

	private bool _0024HN;

	private bool _0024iN;

	private BattleGrid _0024IN;

	private BattleActorChar _0024jN;

	private BattleActorChar _0024JN;

	private bool _0024kN;

	private bool _0024KN;

	private readonly List<BattleGrid> _0024lN = new List<BattleGrid>();

	private BattleTeamType _0024LN;

	private int _0024mN;

	private int _0024MN;

	private bool _0024nN;

	private int _0024NN;

	private int _0024oN;

	private bool _0024ON;

	private List<BattleActorChar> _0024pN = new List<BattleActorChar>();

	private int _0024PN;

	private readonly List<ActorSkillBase> _0024qN = new List<ActorSkillBase>();

	private readonly List<ActorSkillBase> _0024QN = new List<ActorSkillBase>();

	protected Dictionary<long, SkillCastPreview> m_skillCastPreviews = new Dictionary<long, SkillCastPreview>();

	private static List<SkillCastPreview> _0024rN = new List<SkillCastPreview>();

	private static HashSet<SkillGroup> _0024RN = new HashSet<SkillGroup>
	{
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

	private static List<SkillFuncType> _0024sN = new List<SkillFuncType> { SkillFuncType.SkillFuncType_PurchaseItem };

	protected List<BattleGrid> m_stayableGrids = new List<BattleGrid>();

	protected List<BattleGrid> m_maxCostStayableGrids = new List<BattleGrid>();

	private bool _0024SN;

	protected Dictionary<BattleGrid, int> m_stayableGrid2Costs = new Dictionary<BattleGrid, int>();

	protected List<BattleGrid> m_stayableGridsIngoreCost = new List<BattleGrid>();

	private bool _0024tN;

	protected Dictionary<BattleGrid, int> m_stayableGrid2CostsIngoreCost = new Dictionary<BattleGrid, int>();

	private bool _0024TN;

	private readonly List<ActorSkillBase> _0024uN = new List<ActorSkillBase>();

	private SkillPredictInfo _0024UN;

	private int _0024vN;

	private bool _0024VN;

	private bool _0024wN;

	private bool _0024WN;

	private PredictSkillAIAgent _0024xN;

	public static string PredictBTNameSuffix = "PS";

	private readonly HashSet<int> _0024XN = new HashSet<int>();

	private int _0024yN;

	public BattleActorCompAI(IBattleActorCompOwner _1, string _1)
		: base(_1)
	{
		m_initBtName = _1;
	}

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		m_compBasicCommon = m_owner._0024Qcd();
		m_compPathFind = m_owner._0024VNC();
		m_compSkill4Char = m_owner._0024XNC() as IBattleActorCompSkill4Char;
		_0024gN = m_owner._0024vNC();
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		m_owner._0024TNC()._0024vbC(this);
		_0024OMC();
		string text = $"{m_compBasicCommon._0024QeC()}_{m_compBasicCtx._0024EbC()}";
		_0024GN = new AIAgent(text, this);
		m_currentBtName = m_initBtName;
		_0024GN.btsetcurrent(m_currentBtName);
		_0024DZ();
		return true;
	}

	private void _0024DZ()
	{
		_0024TN = m_compSkill4Char._0024JCC().Any((ActorSkillBase actorSkillBase) => actorSkillBase._0024mCA());
		if (_0024TN)
		{
			string text = $"{m_compBasicCommon._0024QeC()}_{m_compBasicCtx._0024EbC()}";
			_0024xN = new PredictSkillAIAgent(text, this);
			_0024xN.btsetcurrent(m_initBtName + PredictBTNameSuffix);
		}
	}

	protected virtual void _0024OMC()
	{
		if (string.IsNullOrEmpty(m_initBtName))
		{
			m_initBtName = BtName.BtName_Default._0024aYA();
		}
	}

	public virtual void _0024dDC()
	{
		try
		{
			(m_compMoveable as BattleActorCompMoveable)._0024bW();
			_0024pMC();
			_0024laA();
			if (!_0024naA())
			{
				_0024PMC();
			}
			if (m_genAIFightCmd == null)
			{
				DebugUtility._0024Pdb($"AI Exception Cant gen valid fight cmd, actorId:{m_compBasicCtx._0024EbC()}, charId:{m_compBasicCommon._0024QeC()}");
				throw new Exception("AI Exception Cant gen valid fight cmd");
			}
			m_env._0024SzC(m_compBasicCtx._0024JbC(), m_genAIFightCmd);
		}
		catch (Exception ex)
		{
			DebugUtility._0024Pdb($"AI Exception Cant gen valid fight cmd, actorId:{m_compBasicCtx._0024EbC()}, charId:{m_compBasicCommon._0024QeC()} ex:{ex}");
			throw new Exception("AI Exception " + ex);
		}
		finally
		{
			foreach (KeyValuePair<long, SkillCastPreview> skillCastPreview in m_skillCastPreviews)
			{
				m_env._0024lAd(skillCastPreview.Value);
			}
		}
	}

	public FightCmd _0024DDC()
	{
		try
		{
			(m_compMoveable as BattleActorCompMoveable)._0024bW();
			_0024pMC();
			_0024laA();
			if (!_0024naA())
			{
				_0024PMC();
			}
			if (m_genAIFightCmd == null)
			{
				DebugUtility._0024Pdb($"AI Exception Cant gen valid fight cmd, actorId:{m_compBasicCtx._0024EbC()}, charId:{m_compBasicCommon._0024QeC()}");
				throw new Exception("AI Exception Cant gen valid fight cmd");
			}
		}
		catch (Exception ex)
		{
			DebugUtility._0024Pdb($"AI Exception Cant gen valid fight cmd, actorId:{m_compBasicCtx._0024EbC()}, charId:{m_compBasicCommon._0024QeC()} ex:{ex}");
			throw new Exception("AI Exception " + ex);
		}
		finally
		{
			foreach (KeyValuePair<long, SkillCastPreview> skillCastPreview in m_skillCastPreviews)
			{
				m_env._0024lAd(skillCastPreview.Value);
			}
		}
		return m_genAIFightCmd;
	}

	public void _0024eDC(BtName _1)
	{
		string text = ((_1 == BtName.BtName_Null) ? m_initBtName : _1._0024aYA());
		if (!text.Equals(m_currentBtName))
		{
			_0024GN.btsetcurrent(text);
			m_currentBtName = text;
		}
	}

	public bool _0024GDC(GridPosition _1, int _1, int _1)
	{
		return _0024eZ(_1.X, _1.Y, _1, _1);
	}

	public bool _0024FDC(int _1, int _1, int _1, int _1)
	{
		return _0024eZ(_1, _1, _1, _1);
	}

	private bool _0024eZ(int _1, int _1, int _1, int _1)
	{
		BattleGrid battleGrid = m_owner._0024tNC()._0024nUc(_1, _1);
		if (battleGrid == null)
		{
			return false;
		}
		if (_1 < 0 || _1 >= 7)
		{
			return false;
		}
		_0024qMC();
		_0024hN = TeamMemberAIType.TeamMemberAIType_Guard;
		_0024IN = battleGrid;
		_0024LN = (BattleTeamType)_1;
		_0024mN = _1;
		return true;
	}

	public void _0024fDC()
	{
		_0024qMC();
		_0024hN = TeamMemberAIType.TeamMemberAIType_Default;
	}

	public bool _0024gDC(int _1, int _1)
	{
		if (_1 < 0 || _1 >= 7)
		{
			return false;
		}
		_0024qMC();
		_0024hN = TeamMemberAIType.TeamMemberAIType_Turret;
		_0024LN = (BattleTeamType)_1;
		_0024mN = _1;
		return true;
	}

	public bool _0024hDC(int _1, bool _1, bool _1, int _1, int _1)
	{
		return _0024EZ(_1, _1, _1, _1, _1, TeamMemberAIType.TeamMemberAIType_Harted);
	}

	public bool _0024HDC(int _1, bool _1, bool _1, int _1, int _1)
	{
		return _0024EZ(_1, _1, _1, _1, _1, TeamMemberAIType.TeamMemberAIType_Harted2);
	}

	private bool _0024EZ(int _1, bool _1, bool _1, int _1, int _1, TeamMemberAIType _1)
	{
		if (!(m_env._0024RYC(_1) is BattleActorChar battleActorChar) || battleActorChar._0024QbC() || battleActorChar._0024sEC())
		{
			return false;
		}
		if (_1 < 0 || _1 >= 7)
		{
			return false;
		}
		_0024qMC();
		_0024hN = _1;
		_0024jN = battleActorChar;
		_0024HN = _1;
		_0024KN = _1;
		_0024LN = (BattleTeamType)_1;
		_0024mN = _1;
		return true;
	}

	public bool _0024iDC(int _1, bool _1, bool _1, int _1, int _1)
	{
		if (!(m_env._0024RYC(_1) is BattleActorChar battleActorChar) || battleActorChar._0024QbC() || battleActorChar._0024sEC())
		{
			return false;
		}
		if (_1 < 0 || _1 >= 7)
		{
			return false;
		}
		_0024qMC();
		_0024hN = TeamMemberAIType.TeamMemberAIType_Follow;
		_0024JN = battleActorChar;
		_0024kN = _1;
		_0024KN = _1;
		_0024LN = (BattleTeamType)_1;
		_0024mN = _1;
		return true;
	}

	public bool _0024IDC(int _1, bool _1, bool _1, int _1, int _1)
	{
		IEnumerable<BattleGrid> enumerable = m_env._0024GYC(_1);
		if (!enumerable.Any())
		{
			return false;
		}
		if (_1 < 0 || _1 >= 7)
		{
			return false;
		}
		_0024qMC();
		_0024hN = TeamMemberAIType.TeamMemberAIType_Transfer;
		_0024HN = _1;
		_0024KN = _1;
		_0024lN.AddRange(enumerable);
		_0024LN = (BattleTeamType)_1;
		_0024mN = _1;
		return true;
	}

	public bool _0024jDC(int _1, int _1)
	{
		if (_1 < 0 || _1 >= 7)
		{
			return false;
		}
		_0024qMC();
		_0024hN = TeamMemberAIType.TeamMemberAIType_Dependent;
		_0024LN = (BattleTeamType)_1;
		_0024mN = _1;
		return true;
	}

	public void _0024JDC(int _1, bool _1, int _1)
	{
		_0024qMC();
		_0024hN = TeamMemberAIType.TeamMemberAIType_Escape;
		_0024MN = _1;
		_0024nN = _1;
		_0024NN = _1;
	}

	public void _0024kDC(int _1, bool _1, bool _1, bool _1)
	{
		_0024qMC();
		_0024hN = TeamMemberAIType.TeamMemberAIType_PursueAttack;
		_0024oN = _1;
		_0024ON = _1;
		_0024KN = _1;
		_0024iN = _1;
	}

	protected virtual void _0024pMC()
	{
		m_genAIFightCmd = null;
		_0024JZ();
		_0024kZ();
		_0024IZ();
		_0024jZ();
	}

	public void _0024PMC()
	{
		int num = m_env._0024EZC();
		DebugUtility._0024Odb("GenAIFightCmd start actorId={0} lastResult={1}", m_compBasicCtx._0024EbC(), num);
		if (!_0024fZ())
		{
			_0024GN.ResetState();
			for (EBTStatus eBTStatus = EBTStatus.BT_RUNNING; eBTStatus == EBTStatus.BT_RUNNING; eBTStatus = _0024GN.btexec())
			{
				Workspace.Instance._0024LE();
			}
		}
		int num2 = m_env._0024EZC();
		DebugUtility._0024Odb("GenAIFightCmd end actorId={0} lastResult={1} cmd={2}", m_compBasicCtx._0024EbC(), num2, (m_genAIFightCmd != null) ? m_genAIFightCmd.ToString() : " ");
		if (num != num2)
		{
			DebugUtility._0024Pdb("GenAIFightCmdError use rand error. actor id:{0} ", m_compBasicCtx._0024EbC());
		}
	}

	protected bool _0024fZ()
	{
		if (!(m_owner is BattleActorChar battleActorChar) || battleActorChar._0024OeC())
		{
			return false;
		}
		ActorSkillNormalAttackBase actorSkillNormalAttackBase = battleActorChar._0024UeC();
		if (actorSkillNormalAttackBase == null || !_0024qN.Contains(actorSkillNormalAttackBase))
		{
			return false;
		}
		foreach (ActorBufBase item in battleActorChar._0024wBC(BufFuncType.BufFuncType_AIMovementLimitToSourceActor))
		{
			BattleActorChar srcActor = item._0024bl();
			if (srcActor == null || srcActor._0024QbC() || srcActor._0024sEC())
			{
				continue;
			}
			if (!BattleTeamTypeRelationship._0024FyA(battleActorChar, srcActor))
			{
				BattleGrid battleGrid = battleActorChar._0024WbC();
				if (actorSkillNormalAttackBase._0024MOC(battleGrid).FindIndex((BattleGridInfo4Select battleGridInfo4Select) => battleGridInfo4Select.m_selectable && Grid2D._0024ZEb(battleGridInfo4Select._0024Oad()._0024dH(), srcActor._0024pbC())) >= 0)
				{
					m_genAIFightCmd = FightCmdGenerator._0024fHb(m_compBasicCtx._0024EbC(), battleGrid._0024dH(), actorSkillNormalAttackBase._0024AoC(), srcActor._0024pbC(), Grid2D.Null);
					return true;
				}
			}
			BattleGrid battleGrid2 = _0024ivc(srcActor);
			if (!BattleTeamTypeRelationship._0024FyA(battleActorChar, srcActor))
			{
				if (_0024FZ(actorSkillNormalAttackBase, srcActor, battleGrid2))
				{
					return true;
				}
				foreach (BattleGrid stayableGrid in m_stayableGrids)
				{
					if (stayableGrid != battleGrid2 && _0024FZ(actorSkillNormalAttackBase, srcActor, stayableGrid))
					{
						return true;
					}
				}
			}
			m_genAIFightCmd = FightCmdGenerator._0024FHb(m_compBasicCtx._0024EbC(), battleGrid2._0024dH());
			return true;
		}
		return false;
	}

	private bool _0024FZ(ActorSkillNormalAttackBase _1, BattleActorChar _1, BattleGrid _1)
	{
		List<BattleGridInfo4Select> list = _1._0024MOC(_1);
		int num = list.FindIndex((BattleGridInfo4Select battleGridInfo4Select) => battleGridInfo4Select.m_selectable && _1._0024WI(battleGridInfo4Select._0024Oad()));
		if (num >= 0)
		{
			Grid2D grid2D = list.get_Item(num).m_battleGrid._0024dH();
			m_genAIFightCmd = FightCmdGenerator._0024fHb(m_compBasicCtx._0024EbC(), _1._0024dH(), _1._0024AoC(), grid2D, Grid2D.Null);
			return true;
		}
		return false;
	}

	public BattleGrid _0024xUc()
	{
		return _0024IN;
	}

	public List<BattleActorChar> _0024tUc()
	{
		return m_compBasicCtx._0024KbC()._0024IiA();
	}

	public BattleTeamType _0024uUc()
	{
		return m_compBasicCtx._0024KbC()._0024WHA();
	}

	public BattleTeamType _0024UUc()
	{
		return m_compBasicCtx._0024KbC()._0024XHA();
	}

	public int _0024vUc()
	{
		return m_compBasicCtx._0024KbC()._0024yHA();
	}

	public bool _0024VUc()
	{
		int num = _0024vUc();
		if (num < 0)
		{
			return false;
		}
		BattleTeamType battleTeamType = _0024UUc();
		if (battleTeamType == BattleTeamType.Invalid)
		{
			foreach (BattleActorChar item in m_env._0024nqC())
			{
				if (item._0024QBC(num) != null)
				{
					return true;
				}
			}
		}
		else
		{
			foreach (BattleTeamBase item2 in m_env._0024HqC(battleTeamType))
			{
				foreach (BattleActorBase item3 in item2._0024MHA())
				{
					if (item3._0024QBC(num) != null)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public BattleActorChar _0024wUc()
	{
		int num = _0024vUc();
		List<BattleActorChar> list = new List<BattleActorChar>();
		BattleTeamType battleTeamType = _0024UUc();
		if (battleTeamType == BattleTeamType.Invalid)
		{
			foreach (BattleActorChar item in m_env._0024nqC())
			{
				if (num < 0 || item._0024QBC(num) != null)
				{
					list.Add(item);
				}
			}
		}
		else
		{
			foreach (BattleTeamBase item2 in m_env._0024HqC(battleTeamType))
			{
				foreach (BattleActorBase item3 in item2._0024MHA())
				{
					if (num < 0 || item3._0024QBC(num) != null)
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
		return _0024zZ(list);
	}

	public bool _0024WUc()
	{
		return false;
	}

	public BattleGrid _0024fvc(BattleGrid _1)
	{
		BattleGrid battleGrid = _0024ZUc();
		if (_1 == null)
		{
			DebugUtility._0024Odb("Move2DestGrid grid param is null");
			return battleGrid;
		}
		if (battleGrid == _1)
		{
			return battleGrid;
		}
		return _0024oZ(_1._0024dH());
	}

	public BattleGrid _0024gvc()
	{
		List<BattleActorChar> list = _0024AaA();
		if (!list.Any())
		{
			DebugUtility._0024Odb("Move2FriendlyActor cant found any friendly actor");
			return _0024ZUc();
		}
		return _0024OZ(list);
	}

	public int _0024XUc()
	{
		return _0024NN;
	}

	public bool _0024yUc()
	{
		return m_owner._0024uNC()._0024MbC();
	}

	public bool _0024YUc()
	{
		return _0024nN;
	}

	private bool _0024gZ()
	{
		if (!(m_owner is BattleActorChar battleActorChar))
		{
			return false;
		}
		BattleTeamBase battleTeamBase = battleActorChar._0024KbC();
		if (battleTeamBase != null && battleTeamBase._0024oHA())
		{
			return false;
		}
		ControllerId controllerId = battleActorChar._0024yfC();
		SBSectHuanShouBattleInstanceInfo sBSectHuanShouBattleInstanceInfo = m_env._0024aTC(controllerId);
		if (sBSectHuanShouBattleInstanceInfo == null)
		{
			return false;
		}
		int huanShouId = sBSectHuanShouBattleInstanceInfo.HuanShouId;
		if (!m_env._0024iUC(controllerId, huanShouId, out var _))
		{
			return false;
		}
		IEnumerable<BattleGrid> enumerable = m_env._0024jUC(controllerId, huanShouId);
		IEnumerable<BattleGrid> enumerable2 = _0024kaA(enumerable);
		if (enumerable2 != null && enumerable2.Any())
		{
			m_genAIFightCmd = FightCmdGenerator._0024hHb(m_compBasicCtx._0024JbC(), huanShouId, enumerable2.First()._0024dH());
			return true;
		}
		return false;
	}

	public void _0024zUc(BattleGrid _1)
	{
		if (!_0024gZ())
		{
			if (_1 == null)
			{
				DebugUtility._0024Odb("GenerateWaitCmd grid param is null");
				_1 = _0024ZUc();
			}
			if (m_genAIFightCmd != null)
			{
				DebugUtility._0024Pdb("GenerateWaitCmd Is Already Generate Fight Command");
			}
			else
			{
				m_genAIFightCmd = FightCmdGenerator._0024FHb(m_compBasicCtx._0024EbC(), _1._0024dH());
			}
		}
	}

	public BattleGrid _0024ZUc()
	{
		return _0024gN._0024WbC();
	}

	public BattleActorChar _0024avc()
	{
		if (_0024jN == null || _0024jN._0024QbC() || _0024jN._0024sEC())
		{
			return null;
		}
		return _0024jN;
	}

	public bool _0024Avc()
	{
		return _0024KN;
	}

	public bool _0024bvc()
	{
		if (_0024MN == -1)
		{
			return true;
		}
		BattleTeamType battleTeamType = m_compBasicCtx._0024kbC();
		BattleGrid battleGrid = _0024ZUc();
		foreach (BattleActorChar item in m_env._0024NqC())
		{
			if (item._0024wI() && !BattleTeamTypeRelationship._0024fyA(item) && !BattleTeamTypeRelationship._0024gyA(item._0024KbC()._0024kHA(), battleTeamType) && battleGrid._0024cf(item._0024WbC()) <= _0024MN)
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024cvc()
	{
		return _0024kN;
	}

	public bool _0024Cvc()
	{
		return _0024iN;
	}

	public bool _0024dvc()
	{
		return _0024KN;
	}

	public BattleGrid _0024hvc(List<BattleGrid> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("Move2DestZone zoneGrids param is null or empty");
			return _0024ZUc();
		}
		if (_0024lN.Contains(_0024gN._0024WbC()))
		{
			return _0024ZUc();
		}
		_0024yaA();
		_0024YaA();
		BattleGrid battleGrid = _0024pZ(_1) ?? _0024PZ(_1);
		if (battleGrid == null)
		{
			DebugUtility._0024pdb("Move2DestZone Cant find Grid in ZoneGrids");
			return _0024ZUc();
		}
		return _0024oZ(battleGrid._0024dH());
	}

	public bool _0024Dvc()
	{
		return _0024HN;
	}

	public bool _0024evc()
	{
		return _0024KN;
	}

	public bool _0024Evc()
	{
		return _0024KN;
	}

	public BattleActorChar _0024Bvc()
	{
		if (_0024JN == null || _0024JN._0024QbC() || _0024JN._0024sEC())
		{
			return null;
		}
		return _0024JN;
	}

	public BattleGrid _0024ivc(BattleActorChar _1)
	{
		if (_1 == null || _1._0024QbC() || _1._0024sEC())
		{
			DebugUtility._0024Odb("Move2DestActor actor cant selected");
			return _0024ZUc();
		}
		return _0024oZ(_1._0024pbC());
	}

	public List<BattleGrid> _0024Ivc()
	{
		return _0024lN;
	}

	public BattleActorChar _0024Jvc()
	{
		int num = m_compBasicCtx._0024KbC()._0024CiA();
		if (!(m_env._0024RYC(num) is BattleActorChar battleActorChar) || battleActorChar._0024QbC() || battleActorChar._0024sEC())
		{
			return null;
		}
		return battleActorChar;
	}

	public bool _0024Ovc()
	{
		foreach (BattleActorBase item in m_compBasicCtx._0024KbC()._0024MHA())
		{
			if (item is BattleActorChar battleActorChar && battleActorChar._0024kEC().Any((BattleGridInfo4Select battleGridInfo4Select) => battleGridInfo4Select.m_selectable))
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024sUc(ref ActorSkillBase _1)
	{
		if (_0024yUc())
		{
			return _0024SUc(ref _1);
		}
		if (_0024PN >= _0024qN.Count)
		{
			return false;
		}
		_1 = _0024qN.get_Item(_0024PN++);
		return true;
	}

	public bool _0024SUc(ref ActorSkillBase _1)
	{
		if (_0024PN >= _0024QN.Count)
		{
			return false;
		}
		_1 = _0024QN.get_Item(_0024PN++);
		return true;
	}

	public BattleGrid _0024Gvc()
	{
		List<BattleActorChar> list = _0024BaA();
		if (!list.Any())
		{
			DebugUtility._0024Odb("Move2EnemyActor cant found any enemy actor");
			return _0024ZUc();
		}
		list.RemoveAll((BattleActorChar battleActorChar) => !m_compBasicCtx._0024KbC()._0024liA(battleActorChar._0024JbC()));
		if (!list.Any())
		{
			return _0024ZUc();
		}
		return _0024OZ(list);
	}

	public BattleGrid _0024Fvc()
	{
		List<BattleActorChar> list = _0024caA(m_compBasicCtx._0024JbC());
		if (!list.Any())
		{
			DebugUtility._0024Odb("Move2TeammateActor cant found any teammate actor");
			return _0024ZUc();
		}
		return _0024OZ(list);
	}

	public BattleGrid _0024Hvc()
	{
		IEnumerable<BattleGrid> enumerable = m_compMoveable._0024YKC();
		IEnumerable<BattleGrid> enumerable2 = _0024IaA(enumerable);
		return _0024JaA(enumerable2).FirstOrDefault();
	}

	public bool _0024TVc(List<SkillCastPreview> _1)
	{
		if (_0024gZ())
		{
			return true;
		}
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("GenerateSkillCastCmd skillCastPreviews param is null or empty");
			return false;
		}
		SkillCastPreview skillCastPreview = _1.First();
		ActorSkillBase actorSkillBase = m_compSkill4Char._0024XCC(skillCastPreview.m_skillId);
		if (actorSkillBase == null)
		{
			DebugUtility._0024Odb("GenerateSkillCastCmd skill is null");
			return false;
		}
		if (actorSkillBase._0024mCA())
		{
			return _0024vVc(_1);
		}
		return _0024GZ(_1);
	}

	public bool _0024GZ(List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("GenerateSkillCastCmd skillCastPreviews param is null or empty");
			return false;
		}
		SkillCastPreview skillCastPreview = _1.First();
		if (!m_skillCastPreviews.ContainsKey(skillCastPreview.m_key))
		{
			DebugUtility._0024Odb("GenerateSkillCastCmd skillCastPreviews first element invalid");
			return false;
		}
		ActorSkillBase actorSkillBase = m_compSkill4Char._0024XCC(_1.First().m_skillId);
		if (actorSkillBase == null)
		{
			DebugUtility._0024Odb("GenerateSkillCastCmd skill is null");
			return false;
		}
		if (m_genAIFightCmd != null)
		{
			DebugUtility._0024Pdb("GenerateSkillCastCmd Is Already Generate Fight Command");
			return false;
		}
		BattleActorChar battleActorChar = actorSkillBase._0024boC() as BattleActorChar;
		Grid2D grid2D = ((skillCastPreview.m_selectGrid2 != null) ? skillCastPreview.m_selectGrid2._0024dH() : Grid2D.Null);
		if (battleActorChar != null && battleActorChar._0024OeC())
		{
			m_genAIFightCmd = FightCmdGenerator._0024GHb(battleActorChar._0024EbC(), skillCastPreview.m_skillId, skillCastPreview.m_selectGrid._0024dH(), grid2D);
		}
		else
		{
			m_genAIFightCmd = FightCmdGenerator._0024fHb(m_compBasicCtx._0024EbC(), skillCastPreview.m_stayGrid._0024dH(), skillCastPreview.m_skillId, skillCastPreview.m_selectGrid._0024dH(), grid2D);
		}
		return true;
	}

	public bool _0024nvc()
	{
		BattleTeamType battleTeamType = m_compBasicCtx._0024kbC();
		foreach (BattleActorChar item in m_env._0024NqC())
		{
			if (item._0024wI() && !BattleTeamTypeRelationship._0024fyA(item) && !BattleTeamTypeRelationship._0024gyA(item._0024KbC()._0024kHA(), battleTeamType))
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024Nvc()
	{
		int num = m_compBasicCtx._0024JbC();
		foreach (BattleActorChar item in m_env._0024NqC())
		{
			if (item != m_owner && !BattleTeamTypeRelationship._0024fyA(item) && num == item._0024JbC())
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024ovc()
	{
		BattleTeamType battleTeamType = m_compBasicCtx._0024kbC();
		foreach (BattleActorChar item in m_env._0024NqC())
		{
			if (item != m_owner && !BattleTeamTypeRelationship._0024fyA(item) && BattleTeamTypeRelationship._0024gyA(item._0024KbC()._0024kHA(), battleTeamType))
			{
				return true;
			}
		}
		return false;
	}

	public List<BattleGrid> _0024kvc()
	{
		return m_compBasicCtx._0024KbC()._0024diA();
	}

	public int _0024Kvc()
	{
		return m_compBasicCtx._0024KbC()._0024xHA();
	}

	public List<BattleActorChar> _0024lvc()
	{
		HashSet<BattleTeamType> hashSet = m_compBasicCtx._0024KbC()._0024FiA();
		if (!hashSet.Any())
		{
			return EnumerableEmptyRefs.EmptyActorChars;
		}
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in m_env._0024NqC())
		{
			if (item._0024wI() && !BattleTeamTypeRelationship._0024fyA(item) && hashSet.Contains(item._0024kbC()))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public BattleActorChar _0024Lvc()
	{
		List<BattleActorChar> list = _0024BaA();
		return _0024zZ(list);
	}

	public BattleActorChar _0024mvc()
	{
		List<BattleActorChar> list = _0024AaA();
		return _0024zZ(list);
	}

	public BattleActorChar _0024Mvc(BattleTeamType _1)
	{
		List<BattleActorChar> list = _0024CaA(_1);
		return _0024zZ(list);
	}

	public bool _0024jvc(ActorSkillBase _1, BattleGrid _1, BattleActorChar _1, List<BattleActorChar> _1, ref List<SkillCastPreview> _1)
	{
		if (_0024yUc())
		{
			if (!_0024QN.Contains(_1))
			{
				DebugUtility._0024Odb("CanCastSkill Extra skill is invalid");
				return false;
			}
		}
		else if (!_0024qN.Contains(_1))
		{
			DebugUtility._0024Odb("CanCastSkill Normal skill is invalid");
			return false;
		}
		if (_1 != null && _1 != null && _1.Count != 0)
		{
			DebugUtility._0024Odb("CanCastSkill Actor And Actors is mutex");
			return false;
		}
		_0024zaA(_1);
		List<SkillCastPreview> list = _0024FAA(_1._0024AoC(), _1);
		if (_1 != null)
		{
			list = _0024DaA(list, _1);
		}
		if (_1 != null && _1.Count != 0 && _1._0024FCA())
		{
			list = _0024eaA(list, _1);
		}
		if (list == null || list.Count == 0)
		{
			return false;
		}
		_1 = list;
		return true;
	}

	public BattleGrid _0024OUc()
	{
		_0024yaA();
		int count = m_maxCostStayableGrids.Count;
		switch (count)
		{
		case 0:
			return _0024ZUc();
		case 1:
			return m_maxCostStayableGrids.First();
		default:
		{
			int index = m_env._0024EZC() % count;
			return m_maxCostStayableGrids.get_Item(index);
		}
		}
	}

	public BattleActorChar _0024pUc(List<BattleActorChar> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FindNearestActor actors param is null or empty");
			return null;
		}
		return _0024zZ(_1);
	}

	public void _0024PUc()
	{
		m_compBasicCtx._0024KbC()._0024KiA();
	}

	public void _0024qUc()
	{
		if (_0024hN == TeamMemberAIType.TeamMemberAIType_PursueAttack)
		{
			_0024hZ();
		}
	}

	public List<BattleActorChar> _0024TUc()
	{
		return _0024pN;
	}

	private void _0024hZ()
	{
		_0024pN.Clear();
		foreach (BattleActorChar item in _0024BaA())
		{
			if (item._0024QBC(_0024oN) == null)
			{
				if (_0024ON)
				{
					_0024pN.Add(item);
				}
			}
			else if (!_0024ON)
			{
				_0024pN.Add(item);
			}
		}
	}

	public BattleGrid _0024QUc()
	{
		List<BattleActorChar> list = _0024BaA();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (BattleActorChar item in list)
		{
			foreach (BattleGrid item2 in from battleGridInfo4Select in item._0024veC(item._0024WbC()._0024dH())
				select battleGridInfo4Select.m_battleGrid)
			{
				int key = item2._0024dH()._0024WEb();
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
			dictionary.TryGetValue(stayableGrid._0024dH()._0024WEb(), out value2);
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
		List<BattleActorChar> list3 = _0024rZ(list);
		IEnumerable<BattleGrid> source = _0024SZ(list2, list3);
		if (!source.Any())
		{
			return _0024ZUc();
		}
		return source.First();
	}

	public int _0024rUc()
	{
		return _0024mN;
	}

	public BattleTeamType _0024RUc()
	{
		return _0024LN;
	}

	public TeamAIType _0024SVc()
	{
		return m_compBasicCtx._0024KbC()._0024tHA();
	}

	public TeamMemberAIType _0024tVc()
	{
		return _0024hN;
	}

	public void _0024Pvc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByHealthPercentHighest skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024YZ(_0024dAA(_1), (BattleActorChar battleActorChar) => battleActorChar.GetHpPercent());
		_1 = _0024EaA(_1, list);
	}

	public void _0024qvc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByEffectableActorsExistsDebuffCountMax skillCastPreviews param is null or empty");
			return;
		}
		Func<BattleActorChar, bool> func = (BattleActorChar battleActorChar) => battleActorChar._0024FCC(BufCategory.BufCategory_Weak);
		_1 = _0024iaA(_1, func);
	}

	public void _0024Qvc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByEffectableActorsExistsBuffCountMax skillCastPreviews param is null or empty");
			return;
		}
		Func<BattleActorChar, bool> func = (BattleActorChar battleActorChar) => battleActorChar._0024FCC(BufCategory.BufCategory_Enhance);
		_1 = _0024iaA(_1, func);
	}

	public void _0024rvc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByEffectableActorsCountMax skillCastPreviews param is null or empty");
		}
		else
		{
			_1 = _0024iaA(_1);
		}
	}

	public void _0024Rvc(int _1, ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByEffectableActorsHealthPercentLessThanCountMax skillCastPreviews param is null or empty");
			return;
		}
		_1 = _0024iaA(_1, (BattleActorChar battleActorChar) => battleActorChar.GetHpPercent() < _1);
	}

	public void _0024svc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByEffectableActorsHealthPercentLessThanCountMax skillCastPreviews param is null or empty");
			return;
		}
		BattleActorChar owner = m_owner as BattleActorChar;
		_1 = _0024iaA(_1, (BattleActorChar battleActorChar) => battleActorChar != owner);
	}

	public void _0024Svc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByEffectableActorsCountMin skillCastPreviews param is null or empty");
		}
		else
		{
			_1 = _0024HaA(_1);
		}
	}

	public void _0024tvc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByActorArmorLowest skillCastPreviews param is null or empty");
			return;
		}
		ActorSkillBase actorSkillBase = m_compSkill4Char._0024XCC(_1.First().m_skillId);
		if (actorSkillBase == null)
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByActorArmorLowest skill is null");
		}
		else if (actorSkillBase._0024SCA(SkillGroup.SkillGroup_Magic))
		{
			List<BattleActorChar> list = _0024yZ(_0024CAA(_1), (BattleActorChar battleActorChar) => (int)(long)battleActorChar._0024XAC());
			_1 = _0024eaA(_1, list);
		}
		else if (actorSkillBase._0024SCA(SkillGroup.SkillGroup_Physic))
		{
			List<BattleActorChar> list2 = _0024yZ(_0024CAA(_1), (BattleActorChar battleActorChar) => (int)(long)battleActorChar._0024WAC());
			_1 = _0024eaA(_1, list2);
		}
	}

	public void _0024Tvc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByArmorHighestActor skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024YZ(_0024CAA(_1), (BattleActorChar battleActorChar) => Math.Max((int)(long)battleActorChar._0024WAC(), (int)(long)battleActorChar._0024XAC()));
		_1 = _0024eaA(_1, list);
	}

	public void _0024uvc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByActorAttackHighest skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024YZ(_0024CAA(_1), (BattleActorChar battleActorChar) => Math.Max((int)(long)battleActorChar.GetSpirit(), (int)(long)battleActorChar.GetAttack()));
		_1 = _0024eaA(_1, list);
	}

	public void _0024Uvc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByActorAttackHighest skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024YZ(_0024CAA(_1), (BattleActorChar battleActorChar) => (int)(long)battleActorChar.GetAttack());
		_1 = _0024eaA(_1, list);
	}

	public void _0024vvc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByActorAttackHighest skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024YZ(_0024CAA(_1), (BattleActorChar battleActorChar) => (int)(long)battleActorChar.GetSpirit());
		_1 = _0024eaA(_1, list);
	}

	public void _0024Vvc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByActorDistanceShortest skillCastPreviews param is null or empty");
		}
		else if (!_1.All((SkillCastPreview skillCastPreview) => skillCastPreview.m_isSelectSelfAsTarget))
		{
			List<BattleActorChar> list = _0024dAA(_1);
			List<BattleActorChar> list2 = _0024rZ(list);
			_1 = _0024EaA(_1, list2);
		}
	}

	public void _0024wvc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByActorDistanceLongest skillCastPreviews param is null or empty");
		}
		else if (!_1.All((SkillCastPreview skillCastPreview) => skillCastPreview.m_isSelectSelfAsTarget))
		{
			List<BattleActorChar> list = _0024dAA(_1);
			List<BattleActorChar> list2 = _0024qZ(list);
			_1 = _0024EaA(_1, list2);
		}
	}

	public void _0024Wvc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByActorDebuffCountMax skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024YZ(_0024CAA(_1), (BattleActorChar battleActorChar) => battleActorChar._0024gCC(BufCategory.BufCategory_Weak));
		_1 = _0024eaA(_1, list);
	}

	public void _0024xvc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByActorBuffCountMax skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024YZ(_0024CAA(_1), (BattleActorChar battleActorChar) => battleActorChar._0024gCC(BufCategory.BufCategory_Enhance));
		_1 = _0024eaA(_1, list);
	}

	public void _0024Xvc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByRestraint skillCastPreviews param is null or empty");
			return;
		}
		ActorSkillBase actorSkillBase = m_compSkill4Char._0024XCC(_1.First().m_skillId);
		if (actorSkillBase == null)
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByRestraint skill is null");
			return;
		}
		List<BattleActorChar> list = _0024VZ(_0024dAA(_1), actorSkillBase);
		if (list.Any())
		{
			_1 = _0024EaA(_1, list);
		}
	}

	public void _0024yvc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByActorHpValueMin skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024yZ(_0024dAA(_1), (BattleActorChar battleActorChar) => battleActorChar._0024dBC());
		_1 = _0024EaA(_1, list);
	}

	public void _0024Yvc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByActorHpValueMax skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024YZ(_0024dAA(_1), (BattleActorChar battleActorChar) => battleActorChar._0024dBC());
		_1 = _0024EaA(_1, list);
	}

	public void _0024cVc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsBySpecialRestraint skillCastPreviews param is null or empty");
			return;
		}
		ActorSkillBase actorSkillBase = m_compSkill4Char._0024XCC(_1.First().m_skillId);
		if (actorSkillBase == null)
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsBySpecialRestraint skill is null");
		}
		else
		{
			if (actorSkillBase._0024vCA() != AITargetFlag.AITargetFlag_AttackFly && !m_owner._0024WNC()._0024fCC(BufCategory.BufCategory_AIAttackFly))
			{
				return;
			}
			List<BattleActorChar> list = _0024dAA(_1);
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
				_1 = _0024EaA(_1, list2);
			}
		}
	}

	public void _0024hVc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByNonFightBack skillCastPreviews param is null or empty");
			return;
		}
		List<SkillCastPreview> list = null;
		foreach (SkillCastPreview item in _1)
		{
			if (!item._0024obA())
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
			_1 = list;
		}
	}

	public void _0024HVc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByNonActorRestraint skillCastPreviews param is null or empty");
			return;
		}
		ActorSkillBase actorSkillBase = m_compSkill4Char._0024XCC(_1.First().m_skillId);
		if (actorSkillBase == null)
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByNonActorRestraint skill is null");
			return;
		}
		List<BattleActorChar> list = _0024wZ(_0024dAA(_1), actorSkillBase);
		if (list.Any())
		{
			_1 = _0024EaA(_1, list);
		}
	}

	public int _0024iVc()
	{
		return m_owner._0024wNC().GetHpPercent();
	}

	public int _0024IVc(ActorSkillBase _1)
	{
		if (_1 == null)
		{
			DebugUtility._0024Odb("GetSkillId skill is null");
			return 0;
		}
		return _1._0024AoC();
	}

	public AITargetFlag _0024jVc(ActorSkillBase _1)
	{
		if (_1 == null)
		{
			DebugUtility._0024Odb("GetSkillAITargetFlag skill is null");
			return AITargetFlag.AITargetFlag_None;
		}
		return _1._0024vCA();
	}

	public bool _0024JVc(bool _1, ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByKillActor skillCastPreviews param is null or empty");
			return false;
		}
		ActorSkillBase actorSkillBase = m_compSkill4Char._0024XCC(_1.First().m_skillId);
		if (actorSkillBase == null)
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByKillActor skill is null");
			return false;
		}
		if (!(actorSkillBase is ActorSkillNormalAttackBase actorSkillNormalAttackBase))
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByKillActor skill is not ActorSkillNormalAttackBase");
			return false;
		}
		List<BattleActorChar> list = _0024dAA(_1);
		List<BattleActorChar> list2 = new List<BattleActorChar>();
		foreach (BattleActorChar item in list)
		{
			actorSkillNormalAttackBase._0024phA(item, out var _2, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _);
			if (item.GetCurrHp() + item._0024BfC() <= _2 && !list2.Contains(item))
			{
				list2.Add(item);
			}
		}
		if (!list2.Any())
		{
			return _1;
		}
		_1 = _0024EaA(_1, list2);
		return true;
	}

	public void _0024zvc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByExceptSelf skillCastPreviews param is null or empty");
			return;
		}
		List<SkillCastPreview> list = new List<SkillCastPreview>();
		foreach (SkillCastPreview item in _1)
		{
			if (!item.m_isSelectSelfAsTarget)
			{
				list.Add(item);
			}
		}
		if (list.Any())
		{
			_1 = list;
		}
	}

	public void _0024Zvc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsBySelectGridNearestThenNearestEnemyActor skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024BaA();
		if (list.Any())
		{
			IEnumerable<BattleGrid> enumerable = _0024MZ(_1);
			List<BattleActorChar> list2 = _0024rZ(list);
			enumerable = _0024sZ(enumerable, list2);
			_1 = _0024haA(_1, enumerable);
			_1 = _0024GaA(_1);
		}
		else
		{
			_1 = _0024FaA(_1);
		}
	}

	public bool _0024aVc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsBySelectGridMostEnemyNearestFriendlyActor skillCastPreviews params is null or empty");
			return false;
		}
		if (!_0024BaA().Any())
		{
			return false;
		}
		IEnumerable<BattleGrid> enumerable = _0024MZ(_1);
		UTuple<IEnumerable<BattleGrid>, int> uTuple = _0024jaA(enumerable);
		if (uTuple.Item2 <= 0)
		{
			return false;
		}
		enumerable = uTuple.Item1;
		List<BattleActorChar> list = _0024AaA();
		if (list.Any())
		{
			enumerable = _0024sZ(enumerable, list);
		}
		_1 = _0024haA(_1, enumerable);
		return true;
	}

	public bool _0024AVc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsBySelectGridMostEnemyNearestFriendlyActor skillCastPreviews params is null or empty");
			return false;
		}
		if (!_0024baA().Any())
		{
			return false;
		}
		IEnumerable<BattleGrid> enumerable = _0024MZ(_1);
		enumerable = _0024IaA(enumerable);
		List<BattleActorChar> list = _0024BaA();
		if (list.Any())
		{
			enumerable = _0024sZ(enumerable, list);
		}
		_1 = _0024haA(_1, enumerable);
		return true;
	}

	public void _0024bVc(List<CareerType> _1, ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByCareerTypes careerTypes params is null or empty");
			return;
		}
		foreach (CareerType item in _1)
		{
			List<SkillCastPreview> list = new List<SkillCastPreview>();
			foreach (SkillCastPreview item2 in _1)
			{
				if (!item2.m_isSelectSelfAsTarget)
				{
					BattleActorChar battleActorChar = item2.m_selectGrid._0024jH();
					if (battleActorChar != null && battleActorChar._0024ibC() == item)
					{
						list.Add(item2);
					}
				}
			}
			if (list.Any())
			{
				_1 = list;
				break;
			}
		}
	}

	public string _0024BVc()
	{
		return m_currentBtName;
	}

	public void _0024CVc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByStayGridMostFriendly skillCastPreviews params is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024AaA();
		if (list.Any())
		{
			IEnumerable<BattleGrid> enumerable = _0024LZ(_1);
			IList<BattleActorChar> source = _0024NZ(_1);
			if (Enumerable.Count(source) == 1 && source.First() == m_owner)
			{
				List<BattleActorChar> list2 = _0024rZ(list);
				enumerable = _0024sZ(enumerable, list2);
			}
			else
			{
				enumerable = _0024IaA(enumerable);
				enumerable = _0024JaA(enumerable);
			}
			_1 = _0024faA(_1, enumerable);
			_1 = _0024GaA(_1);
		}
		else
		{
			List<BattleActorChar> list3 = _0024BaA();
			if (list3.Any())
			{
				List<BattleActorChar> list4 = _0024rZ(list3);
				IEnumerable<BattleGrid> enumerable2 = _0024LZ(_1);
				enumerable2 = _0024sZ(enumerable2, list4);
				_1 = _0024faA(_1, enumerable2);
				_1 = _0024GaA(_1);
			}
			else
			{
				_1 = _0024FaA(_1);
			}
		}
	}

	public void _0024dVc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByStayGridMostFriendly skillCastPreviews params is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024AaA();
		if (list.Any())
		{
			IEnumerable<BattleGrid> enumerable = _0024LZ(_1);
			IList<BattleActorChar> source = _0024NZ(_1);
			if (Enumerable.Count(source) == 1 && source.First() == m_owner)
			{
				List<BattleActorChar> list2 = _0024rZ(list);
				enumerable = _0024sZ(enumerable, list2);
			}
			else
			{
				enumerable = _0024IaA(enumerable);
				List<BattleActorChar> list3 = _0024rZ(list);
				enumerable = _0024sZ(enumerable, list3);
			}
			_1 = _0024faA(_1, enumerable);
			_1 = _0024GaA(_1);
		}
		else
		{
			List<BattleActorChar> list4 = _0024BaA();
			if (list4.Any())
			{
				List<BattleActorChar> list5 = _0024rZ(list4);
				IEnumerable<BattleGrid> enumerable2 = _0024LZ(_1);
				enumerable2 = _0024sZ(enumerable2, list5);
				_1 = _0024faA(_1, enumerable2);
				_1 = _0024GaA(_1);
			}
			else
			{
				_1 = _0024FaA(_1);
			}
		}
	}

	public void _0024DVc(int _1, ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByStayGridMostFriendly skillCastPreviews params is null or empty");
			return;
		}
		IEnumerable<BattleGrid> enumerable = _0024mZ(_1, (BattleGrid battleGrid) => battleGrid._0024NH() != null && battleGrid._0024NH().FacilitieId == _1);
		if (enumerable.Any())
		{
			_1 = _0024faA(_1, enumerable);
		}
	}

	public void _0024eVc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByStayGridMoveGridCountMax skillCastPreviews params is null or empty");
		}
		else if (_0024BaA().Any())
		{
			IEnumerable<BattleGrid> enumerable = _0024LZ(_1);
			enumerable = _0024tZ(enumerable);
			_1 = _0024faA(_1, enumerable);
			_1 = _0024GaA(_1);
		}
		else
		{
			_1 = _0024FaA(_1);
		}
	}

	public void _0024EVc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByStayGridNearestTheNearestEnemyActor skillCastPreviews params is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024BaA();
		if (list.Any())
		{
			List<BattleActorChar> list2 = _0024rZ(list);
			IEnumerable<BattleGrid> enumerable = _0024LZ(_1);
			enumerable = _0024sZ(enumerable, list2);
			_1 = _0024faA(_1, enumerable);
			_1 = _0024GaA(_1);
		}
		else
		{
			_1 = _0024FaA(_1);
		}
	}

	public void _0024fVc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByStayGridNearestTheNearestEnemyActor skillCastPreviews params is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024caA(m_compBasicCtx._0024JbC());
		if (list.Any())
		{
			IEnumerable<BattleGrid> enumerable = _0024LZ(_1);
			enumerable = _0024sZ(enumerable, list);
			_1 = _0024faA(_1, enumerable);
			_1 = _0024GaA(_1);
		}
		else
		{
			_0024FVc(ref _1);
		}
	}

	public void _0024FVc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByStayGridNearestThenNearestFriendlyActor skillCastPreviews params is null or empty");
			return;
		}
		IEnumerable<BattleGrid> enumerable = _0024LZ(_1);
		List<BattleActorChar> list = _0024AaA();
		if (list.Any())
		{
			enumerable = _0024sZ(enumerable, list);
			_1 = _0024faA(_1, enumerable);
			_1 = _0024GaA(_1);
			return;
		}
		List<BattleActorChar> list2 = _0024BaA();
		if (list2.Any())
		{
			enumerable = _0024sZ(enumerable, list2);
			_1 = _0024faA(_1, enumerable);
			_1 = _0024GaA(_1);
		}
		else
		{
			_1 = _0024FaA(_1);
		}
	}

	public void _0024gVc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByStayGridFarthestNormalAttack2EnemyActor skillCastPreviews params is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024BaA();
		if (list.Any())
		{
			IEnumerable<BattleGrid> enumerable = _0024LZ(_1);
			IEnumerable<BattleGrid> enumerable2 = _0024HZ(enumerable);
			enumerable = ((!enumerable2.Any()) ? _0024sZ(enumerable, list) : enumerable2);
			_1 = _0024faA(_1, enumerable);
			_1 = _0024GaA(_1);
		}
		else
		{
			_1 = _0024FaA(_1);
		}
	}

	private IEnumerable<BattleGrid> _0024HZ(IEnumerable<BattleGrid> _1)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		int num = int.MinValue;
		foreach (BattleGrid item in _1)
		{
			foreach (BattleGrid item2 in from battleGridInfo4Select in m_compSkill4Char._0024veC(item._0024dH())
				where battleGridInfo4Select.m_selectable
				select battleGridInfo4Select.m_battleGrid)
			{
				int num2 = item2._0024cf(item);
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

	public void _0024GVc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByStayGridFarthestTheNearestEnemyActor skillCastPreviews params is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024BaA();
		if (list.Any())
		{
			IEnumerable<BattleGrid> enumerable = _0024LZ(_1);
			List<BattleActorChar> list2 = _0024rZ(list);
			enumerable = _0024SZ(enumerable, list2);
			_1 = _0024faA(_1, enumerable);
			_1 = _0024GaA(_1);
		}
		else
		{
			_1 = _0024FaA(_1);
		}
	}

	public void _0024kVc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByActorHealthPercentLowest skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024yZ(_0024dAA(_1), (BattleActorChar battleActorChar) => battleActorChar.GetHpPercent());
		_1 = _0024EaA(_1, list);
	}

	public bool _0024KVc(bool _1, ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByActorExistsCoolDownSkill skillCastPreviews param is null or empty");
			return false;
		}
		IEnumerable<BattleActorChar> enumerable = _0024CAA(_1);
		IEnumerable<BattleActorChar> enumerable2 = _0024WZ(enumerable);
		if (enumerable2 == null)
		{
			return _1;
		}
		_1 = _0024eaA(_1, enumerable2);
		return true;
	}

	public bool _0024lVc(bool _1, ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByActorExistsDebuff skillCastPreviews param is null or empty");
			return false;
		}
		IEnumerable<BattleActorChar> enumerable = _0024CAA(_1);
		IEnumerable<BattleActorChar> enumerable2 = _0024xZ(enumerable);
		if (enumerable2 == null)
		{
			return _1;
		}
		_1 = _0024eaA(_1, enumerable2);
		return true;
	}

	public bool _0024LVc(bool _1, ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByActorExistsBuff skillCastPreviews param is null or empty");
			return false;
		}
		IEnumerable<BattleActorChar> enumerable = _0024CAA(_1);
		IEnumerable<BattleActorChar> enumerable2 = _0024XZ(enumerable);
		if (enumerable2 == null)
		{
			return _1;
		}
		_1 = _0024eaA(_1, enumerable2);
		return true;
	}

	public bool _0024mVc(int _1, bool _1, ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByEffectableActorCountGreaterThan skillCastPreviews param is null or empty");
			return false;
		}
		List<SkillCastPreview> list = _0024aaA(_1, _1);
		if (!list.Any())
		{
			return _1;
		}
		_1 = list;
		return true;
	}

	public bool _0024MVc(int _1, bool _1, ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByEffectableActorExistSkillInCDCountGreaterThan skillCastPreviews param is null or empty");
			return false;
		}
		Func<BattleActorChar, bool> func = (BattleActorChar battleActorChar) => battleActorChar._0024aDC();
		if (!_0024aaA(_1, _1, func).Any())
		{
			return _1;
		}
		return true;
	}

	public bool _0024nVc(int _1, bool _1, ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByEffectableActorExistDebuffCountGreaterThan skillCastPreviews param is null or empty");
			return false;
		}
		Func<BattleActorChar, bool> func = (BattleActorChar battleActorChar) => battleActorChar._0024gCC(BufCategory.BufCategory_Weak) >= _1;
		List<SkillCastPreview> list = _0024aaA(_1, _1, func);
		if (!list.Any())
		{
			return _1;
		}
		_1 = list;
		return true;
	}

	public bool _0024NVc(int _1, bool _1, ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByEffectableActorExistBuffCountGreaterThan skillCastPreviews param is null or empty");
			return false;
		}
		Func<BattleActorChar, bool> func = (BattleActorChar battleActorChar) => battleActorChar._0024gCC(BufCategory.BufCategory_Enhance) >= _1;
		List<SkillCastPreview> list = _0024aaA(_1, _1, func);
		if (!list.Any())
		{
			return _1;
		}
		_1 = list;
		return true;
	}

	public bool _0024oVc(bool _1, int _1, ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByEffectableActorsCountLess skillCastPreviews param is null or empty");
			return false;
		}
		List<SkillCastPreview> list = _0024ZZ(_1, _1);
		if (!list.Any())
		{
			return _1;
		}
		_1 = list;
		return true;
	}

	public bool _0024OVc(ActorSkillBase _1, SkillGroup _1)
	{
		if (_1 == null)
		{
			DebugUtility._0024Odb("IsSkillGroup skill params is null");
			return false;
		}
		return _1._0024SCA(_1);
	}

	public bool _0024pVc(int _1, int _1, bool _1, ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByEffectableActorHealthPercentLessThanCountGreaterThan skillCastPreviews param is null or empty");
			return false;
		}
		Func<BattleActorChar, bool> func = (BattleActorChar battleActorChar) => battleActorChar.GetHpPercent() <= _1;
		List<SkillCastPreview> list = _0024aaA(_1, _1, func);
		if (!list.Any())
		{
			return _1;
		}
		_1 = list;
		return true;
	}

	public bool _0024PVc(int _1, bool _1, ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByActorHealthPercentLess param skillCastPreviews is null or empty");
			return false;
		}
		IEnumerable<BattleActorChar> enumerable = _0024CAA(_1);
		IEnumerable<BattleActorChar> enumerable2 = _0024UZ(enumerable, _1);
		if (!enumerable2.Any())
		{
			return _1;
		}
		_1 = _0024eaA(_1, enumerable2);
		return true;
	}

	public bool _0024qVc(int _1, bool _1, ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountGreaterThan param skillCastPreviews is null or empty");
			return false;
		}
		IEnumerable<BattleActorChar> actors = _0024KaA();
		if (!actors.Any())
		{
			return _1;
		}
		Func<BattleActorChar, bool> func = (BattleActorChar value) => actors.Contains(value);
		List<SkillCastPreview> list = _0024aaA(_1, _1, func);
		if (!list.Any())
		{
			return _1;
		}
		_1 = list;
		return true;
	}

	public bool _0024QVc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountMax param skillCastPreviews is null or empty");
			return false;
		}
		IEnumerable<BattleActorChar> actors = _0024KaA();
		if (!actors.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountMax actors is empty");
			return false;
		}
		Func<BattleActorChar, bool> func = (BattleActorChar value) => actors.Contains(value);
		_1 = _0024iaA(_1, func);
		return true;
	}

	public void _0024rVc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsNotSelf skillCastPreviews param is null or empty");
			return;
		}
		_1.RemoveAll((SkillCastPreview skillCastPreview) => skillCastPreview.m_selectGrid == skillCastPreview.m_stayGrid);
	}

	public void _0024RVc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Odb("FilterSkillCastPreviewsBySelectGrid2MostFriendlyActorNearestEnemy skillCastPreviews params is null or empty");
		}
		else if (_0024baA().Any())
		{
			IEnumerable<BattleGrid> enumerable = _0024nZ(_1);
			enumerable = _0024IaA(enumerable);
			enumerable = _0024JaA(enumerable);
			_1 = _0024gaA(_1, enumerable);
			_1 = _0024GaA(_1);
		}
		else
		{
			DebugUtility._0024Pdb("FilterSkillCastPreviewsBySelectGrid2MostFriendlyActorNearestEnemy not have friendly actor");
		}
	}

	public void _0024sVc()
	{
		_0024PN = 0;
	}

	public BattleGrid _0024pvc()
	{
		_0024yaA();
		BattleGrid result = _0024gN._0024WbC();
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		foreach (BattleGrid stayableGrid in m_stayableGrids)
		{
			if (_0024iZ(battleActorChar, stayableGrid))
			{
				return stayableGrid;
			}
		}
		return result;
	}

	private bool _0024iZ(BattleActorChar _1, BattleGrid _1)
	{
		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				Grid2D grid2D = new Grid2D(_1._0024YZc() + i, _1._0024zZc() + j);
				BattleGrid battleGrid = m_compMap._0024fZc(grid2D);
				if (battleGrid == null)
				{
					return false;
				}
				if (!battleGrid._0024fH(_1))
				{
					return false;
				}
			}
		}
		return true;
	}

	private void _0024IZ()
	{
		if (((IBattleActorCharCompOwner)m_owner)._0024RNC()._0024rEC())
		{
			return;
		}
		foreach (ActorSkillBase item in m_compSkill4Char._0024wLC())
		{
			if (item != null && item._0024UCA() == AISkillCastType.AISkillCastType_Normal && _0024lZ(item) && m_compSkill4Char._0024AdC(item._0024AoC(), out var _))
			{
				_0024qN.Add(item);
			}
		}
		foreach (int item2 in m_compBasicCtx._0024nbC())
		{
			ActorSkillBase actorSkillBase = m_compSkill4Char._0024bDC(item2);
			if (actorSkillBase != null && actorSkillBase._0024UCA() == AISkillCastType.AISkillCastType_Normal && _0024lZ(actorSkillBase) && actorSkillBase._0024FoC(out var _))
			{
				_0024QN.Add(actorSkillBase);
			}
		}
	}

	private void _0024jZ()
	{
		_0024qN.Sort((ActorSkillBase actorSkillBase2, ActorSkillBase actorSkillBase) =>
		{
			int num = actorSkillBase._0024LCA() - actorSkillBase2._0024LCA();
			return (num != 0) ? num : (actorSkillBase._0024AoC() - actorSkillBase2._0024AoC());
		});
		_0024QN.Sort((ActorSkillBase actorSkillBase2, ActorSkillBase actorSkillBase) =>
		{
			int num = actorSkillBase._0024LCA() - actorSkillBase2._0024LCA();
			return (num != 0) ? num : (actorSkillBase._0024AoC() - actorSkillBase2._0024AoC());
		});
	}

	private void _0024JZ()
	{
		_0024PN = 0;
		_0024qN.Clear();
		_0024QN.Clear();
		m_skillCastPreviews.Clear();
		_0024XN.Clear();
	}

	private void _0024kZ()
	{
		m_stayableGrids.Clear();
		m_maxCostStayableGrids.Clear();
		_0024SN = false;
		m_stayableGrid2Costs.Clear();
		_0024tN = false;
		m_stayableGrid2CostsIngoreCost.Clear();
	}

	public void _0024qMC()
	{
		_0024IN = null;
		_0024jN = null;
		_0024JN = null;
		_0024kN = false;
		_0024HN = false;
		_0024KN = false;
		_0024iN = false;
		_0024lN.Clear();
		_0024LN = BattleTeamType.Invalid;
		_0024mN = 0;
	}

	private static IEnumerable<SkillGroup> _0024KZ(ActorSkillBase _1)
	{
		List<SkillGroup> list = new List<SkillGroup>();
		if (_1._0024SCA(SkillGroup.SkillGroup_Show))
		{
			list.Add(SkillGroup.SkillGroup_Show);
		}
		if (_1._0024SCA(SkillGroup.SkillGroup_SingleAttack))
		{
			list.Add(SkillGroup.SkillGroup_SingleAttack);
		}
		if (_1._0024SCA(SkillGroup.SkillGroup_AOEAttack))
		{
			list.Add(SkillGroup.SkillGroup_AOEAttack);
		}
		if (_1._0024SCA(SkillGroup.SkillGroup_SingleHeal))
		{
			list.Add(SkillGroup.SkillGroup_SingleHeal);
		}
		if (_1._0024SCA(SkillGroup.SkillGroup_AOEHeal))
		{
			list.Add(SkillGroup.SkillGroup_AOEHeal);
		}
		if (_1._0024SCA(SkillGroup.SkillGroup_SingleAttackEnhance))
		{
			list.Add(SkillGroup.SkillGroup_SingleAttackEnhance);
		}
		if (_1._0024SCA(SkillGroup.SkillGroup_SingleArmorEnhance))
		{
			list.Add(SkillGroup.SkillGroup_SingleArmorEnhance);
		}
		if (_1._0024SCA(SkillGroup.SkillGroup_AOEEnhance))
		{
			list.Add(SkillGroup.SkillGroup_AOEEnhance);
		}
		if (_1._0024SCA(SkillGroup.SkillGroup_SingleWeak))
		{
			list.Add(SkillGroup.SkillGroup_SingleWeak);
		}
		if (_1._0024SCA(SkillGroup.SkillGroup_AOEWeak))
		{
			list.Add(SkillGroup.SkillGroup_AOEWeak);
		}
		if (_1._0024SCA(SkillGroup.SkillGroup_SingleDisperseDebuff))
		{
			list.Add(SkillGroup.SkillGroup_SingleDisperseDebuff);
		}
		if (_1._0024SCA(SkillGroup.SkillGroup_AOEDisperseDebuff))
		{
			list.Add(SkillGroup.SkillGroup_AOEDisperseDebuff);
		}
		if (_1._0024SCA(SkillGroup.SkillGroup_SingleDisperseBuff))
		{
			list.Add(SkillGroup.SkillGroup_SingleDisperseBuff);
		}
		if (_1._0024SCA(SkillGroup.SkillGroup_AOEDisperseBuff))
		{
			list.Add(SkillGroup.SkillGroup_AOEDisperseBuff);
		}
		if (_1._0024SCA(SkillGroup.SkillGroup_SelfEnhance))
		{
			list.Add(SkillGroup.SkillGroup_SelfEnhance);
		}
		if (_1._0024SCA(SkillGroup.SkillGroup_Protected))
		{
			list.Add(SkillGroup.SkillGroup_Protected);
		}
		if (_1._0024SCA(SkillGroup.SkillGroup_Aura))
		{
			list.Add(SkillGroup.SkillGroup_Aura);
		}
		if (_1._0024SCA(SkillGroup.SkillGroup_ActiveAgin))
		{
			list.Add(SkillGroup.SkillGroup_ActiveAgin);
		}
		if (_1._0024SCA(SkillGroup.SkillGroup_SingleMinusCoolDown))
		{
			list.Add(SkillGroup.SkillGroup_SingleMinusCoolDown);
		}
		if (_1._0024SCA(SkillGroup.SkillGroup_AOEMinusCoolDown))
		{
			list.Add(SkillGroup.SkillGroup_AOEMinusCoolDown);
		}
		if (_1._0024SCA(SkillGroup.SkillGroup_Summon))
		{
			list.Add(SkillGroup.SkillGroup_Summon);
		}
		if (_1._0024SCA(SkillGroup.SkillGroup_CooperateAttack))
		{
			list.Add(SkillGroup.SkillGroup_CooperateAttack);
		}
		if (_1._0024SCA(SkillGroup.SkillGroup_CooperateEnhance))
		{
			list.Add(SkillGroup.SkillGroup_CooperateEnhance);
		}
		if (_1._0024SCA(SkillGroup.SkillGroup_FacilitieWeak))
		{
			list.Add(SkillGroup.SkillGroup_FacilitieWeak);
		}
		if (_1._0024SCA(SkillGroup.SkillGroup_FacilitieEnhance))
		{
			list.Add(SkillGroup.SkillGroup_FacilitieEnhance);
		}
		return list;
	}

	private static bool _0024lZ(ActorSkillBase _1)
	{
		if (_0024sN.ContainsForSkillFuncType(_1._0024ICA()))
		{
			return false;
		}
		foreach (SkillGroup item in _0024RN)
		{
			if (_1._0024SCA(item))
			{
				return true;
			}
		}
		return false;
	}

	private IEnumerable<BattleGrid> _0024LZ(IEnumerable<SkillCastPreview> _1)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		foreach (SkillCastPreview item in _1)
		{
			BattleGrid stayGrid = item.m_stayGrid;
			if (!list.Contains(stayGrid))
			{
				list.Add(stayGrid);
			}
		}
		return list;
	}

	private IEnumerable<BattleGrid> _0024mZ(IEnumerable<SkillCastPreview> _1, Predicate<BattleGrid> _1)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		foreach (SkillCastPreview item in _1)
		{
			BattleGrid stayGrid = item.m_stayGrid;
			if (!list.Contains(stayGrid) && _1(stayGrid))
			{
				list.Add(stayGrid);
			}
		}
		return list;
	}

	private IEnumerable<BattleGrid> _0024MZ(IEnumerable<SkillCastPreview> _1)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		foreach (SkillCastPreview item in _1)
		{
			BattleGrid selectGrid = item.m_selectGrid;
			if (!list.Contains(selectGrid))
			{
				list.Add(selectGrid);
			}
		}
		return list;
	}

	private IEnumerable<BattleGrid> _0024nZ(IEnumerable<SkillCastPreview> _1)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		foreach (SkillCastPreview item in _1)
		{
			BattleGrid selectGrid = item.m_selectGrid2;
			if (selectGrid != null && !list.Contains(selectGrid))
			{
				list.Add(selectGrid);
			}
		}
		return list;
	}

	private IList<BattleActorChar> _0024NZ(IEnumerable<SkillCastPreview> _1)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (SkillCastPreview item in _1)
		{
			foreach (BattleActorChar effectableActor in item.m_effectableInfo.m_effectableActors)
			{
				if (!list.Contains(effectableActor))
				{
					list.Add(effectableActor);
				}
			}
		}
		return list;
	}

	private BattleGrid _0024oZ(Grid2D _1)
	{
		List<BattleGrid> list = m_compMoveable._0024BlC(m_compBasicCtx._0024pbC(), _1, out var _);
		return _0024daA(list);
	}

	private BattleGrid _0024OZ(IEnumerable<BattleActorChar> _1)
	{
		int num = int.MaxValue;
		IEnumerable<BattleGrid> enumerable = null;
		foreach (BattleActorChar item in _1)
		{
			List<BattleGrid> list = m_compMoveable._0024BlC(m_compBasicCtx._0024pbC(), item._0024pbC(), out var _2);
			if (_2 < num)
			{
				num = _2;
				enumerable = list;
			}
		}
		return _0024daA(enumerable);
	}

	private BattleGrid _0024pZ(IEnumerable<BattleGrid> _1)
	{
		int num = int.MaxValue;
		BattleGrid result = null;
		foreach (BattleGrid item in _1)
		{
			if (item._0024fH(m_owner as BattleActorChar) && m_stayableGrid2CostsIngoreCost.ContainsKey(item))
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

	private BattleGrid _0024PZ(IEnumerable<BattleGrid> _1)
	{
		foreach (BattleGrid item in _1)
		{
			BattleActorChar battleActorChar = item._0024jH();
			if (battleActorChar != null && !BattleTeamTypeRelationship._0024FyA(battleActorChar, m_owner as BattleActorChar))
			{
				return battleActorChar._0024WbC();
			}
		}
		return null;
	}

	private List<BattleActorChar> _0024qZ(IEnumerable<BattleActorChar> _1)
	{
		BattleGrid battleGrid = _0024ZUc();
		int num = int.MinValue;
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in _1)
		{
			if (item._0024wI())
			{
				int num2 = battleGrid._0024cf(item._0024WbC());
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

	private List<BattleGrid> _0024QZ(IEnumerable<BattleGrid> _1)
	{
		BattleGrid battleGrid = _0024ZUc();
		int num = int.MaxValue;
		List<BattleGrid> list = new List<BattleGrid>();
		foreach (BattleGrid item in _1)
		{
			int num2 = item._0024cf(battleGrid);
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

	private List<BattleActorChar> _0024rZ(IEnumerable<BattleActorChar> _1)
	{
		int _2;
		return _0024RZ(_1, m_owner, out _2);
	}

	private List<BattleActorChar> _0024RZ(IEnumerable<BattleActorChar> _1, IBattleActorCompOwner _1, out int _1)
	{
		BattleGrid battleGrid = _1._0024vNC()._0024WbC();
		_1 = int.MaxValue;
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in _1)
		{
			if (item._0024wI())
			{
				int num = battleGrid._0024cf(item._0024WbC());
				if (num < _1)
				{
					_1 = num;
					list.Clear();
				}
				if (num == _1)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	private IEnumerable<BattleGrid> _0024sZ(IEnumerable<BattleGrid> _1, IEnumerable<BattleActorChar> _1)
	{
		int num = int.MaxValue;
		List<BattleGrid> list = new List<BattleGrid>();
		foreach (BattleGrid item in _1)
		{
			foreach (BattleActorChar item2 in _1)
			{
				int num2 = item._0024cf(item2._0024WbC());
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
		return list;
	}

	private IEnumerable<BattleGrid> _0024SZ(IEnumerable<BattleGrid> _1, IEnumerable<BattleActorChar> _1)
	{
		int num = int.MinValue;
		List<BattleGrid> list = new List<BattleGrid>();
		foreach (BattleGrid item in _1)
		{
			foreach (BattleActorChar item2 in _1)
			{
				int num2 = item._0024cf(item2._0024WbC());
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
		return list;
	}

	private IEnumerable<BattleGrid> _0024tZ(IEnumerable<BattleGrid> _1)
	{
		int num = int.MinValue;
		List<BattleGrid> list = new List<BattleGrid>();
		BattleGrid battleGrid = _0024ZUc();
		foreach (BattleGrid item in _1)
		{
			int num2 = battleGrid._0024cf(item);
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

	private int _0024TZ(Grid2D _1, int _1)
	{
		IEnumerable<BattleGrid> source = m_env._0024FYC(_1, _1);
		Func<BattleGrid, bool> predicate = (BattleGrid battleGrid) =>
		{
			BattleActorChar battleActorChar = battleGrid._0024jH();
			if (battleActorChar == null)
			{
				return false;
			}
			if (battleActorChar == m_owner)
			{
				return false;
			}
			if (BattleTeamTypeRelationship._0024fyA(battleActorChar))
			{
				return false;
			}
			return !BattleTeamTypeRelationship._0024gyA(battleActorChar._0024kbC(), m_compBasicCtx._0024kbC());
		};
		return source.Count(predicate);
	}

	private int _0024uZ(Grid2D _1, int _1)
	{
		IEnumerable<BattleGrid> source = m_env._0024FYC(_1, _1);
		Func<BattleGrid, bool> predicate = (BattleGrid battleGrid) =>
		{
			BattleActorChar battleActorChar = battleGrid._0024jH();
			if (battleActorChar == null)
			{
				return false;
			}
			if (battleActorChar == m_owner)
			{
				return false;
			}
			if (BattleTeamTypeRelationship._0024fyA(battleActorChar))
			{
				return false;
			}
			return BattleTeamTypeRelationship._0024gyA(battleActorChar._0024kbC(), m_compBasicCtx._0024kbC()) ? true : false;
		};
		return source.Count(predicate);
	}

	protected IEnumerable<BattleActorChar> _0024UZ(IEnumerable<BattleActorChar> _1, int _1)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in _1)
		{
			if (item._0024wI() && item.GetHpPercent() < _1)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private int _0024vZ(IEnumerable<BattleActorChar> _1, int _1)
	{
		int num = 0;
		foreach (BattleActorChar item in _1)
		{
			if (item._0024wI() && item.GetHpPercent() < _1)
			{
				num++;
			}
		}
		return num;
	}

	private static List<BattleActorChar> _0024VZ(IEnumerable<BattleActorChar> _1, ActorSkillBase _1)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		ActorSign actorSign = _1._0024kCA();
		foreach (BattleActorChar item in _1)
		{
			if (item._0024wI() && ActorSignMultHelper.GetActorSignRestraint(actorSign, item._0024gbC()) > 0)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private static List<BattleActorChar> _0024wZ(IEnumerable<BattleActorChar> _1, ActorSkillBase _1)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		ActorSign actorSign = _1._0024kCA();
		foreach (BattleActorChar item in _1)
		{
			if (item._0024wI() && ActorSignMultHelper.GetActorSignRestraint(actorSign, item._0024gbC()) == 0)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private IEnumerable<BattleActorChar> _0024WZ(IEnumerable<BattleActorChar> _1)
	{
		List<BattleActorChar> list = null;
		foreach (BattleActorChar item in _1)
		{
			if (item._0024wI() && item._0024aDC())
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

	private IEnumerable<BattleActorChar> _0024xZ(IEnumerable<BattleActorChar> _1)
	{
		List<BattleActorChar> list = null;
		foreach (BattleActorChar item in _1)
		{
			if (item._0024wI() && item._0024FCC(BufCategory.BufCategory_Weak))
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

	private IEnumerable<BattleActorChar> _0024XZ(IEnumerable<BattleActorChar> _1)
	{
		List<BattleActorChar> list = null;
		foreach (BattleActorChar item in _1)
		{
			if (item._0024wI() && item._0024FCC(BufCategory.BufCategory_Enhance))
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

	private static List<BattleActorChar> _0024yZ(IEnumerable<BattleActorChar> _1, Func<BattleActorChar, int> _1)
	{
		int num = int.MaxValue;
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in _1)
		{
			if (item._0024wI())
			{
				int num2 = _1(item);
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

	private static List<BattleActorChar> _0024YZ(IEnumerable<BattleActorChar> _1, Func<BattleActorChar, int> _1)
	{
		int num = int.MinValue;
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in _1)
		{
			if (item._0024wI())
			{
				int num2 = _1(item);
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

	private BattleActorChar _0024zZ(IEnumerable<BattleActorChar> _1)
	{
		BattleGrid battleGrid = _0024ZUc();
		int num = int.MaxValue;
		BattleActorChar result = null;
		foreach (BattleActorChar item in _1)
		{
			if (item._0024wI())
			{
				m_compMoveable._0024BlC(battleGrid._0024dH(), item._0024pbC(), out var _2);
				if (_2 <= num)
				{
					num = _2;
					result = item;
				}
			}
		}
		return result;
	}

	private static List<SkillCastPreview> _0024ZZ(List<SkillCastPreview> _1, int _1)
	{
		List<SkillCastPreview> list = new List<SkillCastPreview>();
		foreach (SkillCastPreview item in _1)
		{
			if (item._0024ObA() < _1)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private static List<SkillCastPreview> _0024aaA(List<SkillCastPreview> _1, int _1, Func<BattleActorChar, bool> _1 = null)
	{
		List<SkillCastPreview> list = new List<SkillCastPreview>();
		foreach (SkillCastPreview item in _1)
		{
			if (item._0024ObA(_1) >= _1)
			{
				list.Add(item);
			}
		}
		return list;
	}

	protected List<BattleActorChar> _0024AaA()
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		BattleTeamType battleTeamType = m_compBasicCtx._0024kbC();
		foreach (BattleActorChar item in m_env._0024NqC())
		{
			if (item._0024wI() && item != m_owner && !BattleTeamTypeRelationship._0024fyA(item) && BattleTeamTypeRelationship._0024gyA(item._0024KbC()._0024kHA(), battleTeamType))
			{
				list.Add(item);
			}
		}
		return list;
	}

	protected List<BattleActorChar> _0024baA()
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		BattleTeamType battleTeamType = m_compBasicCtx._0024kbC();
		foreach (BattleActorChar item in m_env._0024NqC())
		{
			if (item._0024wI() && !BattleTeamTypeRelationship._0024fyA(item) && BattleTeamTypeRelationship._0024gyA(item._0024KbC()._0024kHA(), battleTeamType))
			{
				list.Add(item);
			}
		}
		return list;
	}

	protected List<BattleActorChar> _0024BaA()
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		BattleTeamType battleTeamType = m_compBasicCtx._0024kbC();
		foreach (BattleActorChar item in m_env._0024NqC())
		{
			if (item._0024wI() && !BattleTeamTypeRelationship._0024fyA(item) && !BattleTeamTypeRelationship._0024gyA(item._0024KbC()._0024kHA(), battleTeamType))
			{
				list.Add(item);
			}
		}
		return list;
	}

	protected List<BattleActorChar> _0024caA(int _1)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in m_env._0024NqC())
		{
			if (item._0024wI() && item != m_owner && !BattleTeamTypeRelationship._0024fyA(item) && _1 == item._0024JbC())
			{
				list.Add(item);
			}
		}
		return list;
	}

	protected List<BattleActorChar> _0024CaA(BattleTeamType _1)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in m_env._0024NqC())
		{
			if (item._0024wI() && item != m_owner && !BattleTeamTypeRelationship._0024fyA(item) && _1 == item._0024kbC())
			{
				list.Add(item);
			}
		}
		return list;
	}

	private BattleGrid _0024daA(IEnumerable<BattleGrid> _1)
	{
		if (_1 == null)
		{
			return _0024gN._0024WbC();
		}
		BattleGrid battleGrid = null;
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		foreach (BattleGrid item in _1)
		{
			if (m_stayableGrid2Costs.ContainsKey(item) && item._0024fH(battleActorChar))
			{
				battleGrid = item;
			}
		}
		if (battleGrid == null)
		{
			battleGrid = battleActorChar._0024WbC();
		}
		return battleGrid;
	}

	private List<SkillCastPreview> _0024DaA(IEnumerable<SkillCastPreview> _1, BattleActorChar _1)
	{
		List<SkillCastPreview> list = null;
		foreach (SkillCastPreview item in _1)
		{
			if (item._0024pbA(_1))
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

	private List<SkillCastPreview> _0024eaA(IEnumerable<SkillCastPreview> _1, IEnumerable<BattleActorChar> _1)
	{
		List<SkillCastPreview> list = null;
		foreach (SkillCastPreview item in _1)
		{
			foreach (BattleActorChar item2 in _1)
			{
				if (item._0024pbA(item2))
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

	private List<SkillCastPreview> _0024EaA(IEnumerable<SkillCastPreview> _1, ICollection<BattleActorChar> _1)
	{
		List<SkillCastPreview> list = new List<SkillCastPreview>();
		foreach (SkillCastPreview item in _1)
		{
			BattleActorChar battleActorChar = null;
			battleActorChar = ((!item.m_isSelectSelfAsTarget) ? item.m_selectGrid._0024jH() : item.m_owner);
			if ((battleActorChar != null && _1.Contains(battleActorChar)) || (battleActorChar == null && _1.Count == 0))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private List<SkillCastPreview> _0024faA(IEnumerable<SkillCastPreview> _1, IEnumerable<BattleGrid> _1)
	{
		List<SkillCastPreview> list = new List<SkillCastPreview>();
		foreach (SkillCastPreview item in _1)
		{
			foreach (BattleGrid item2 in _1)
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

	private List<SkillCastPreview> _0024FaA(IEnumerable<SkillCastPreview> _1)
	{
		BattleGrid battleGrid = _0024ZUc();
		List<SkillCastPreview> list = null;
		foreach (SkillCastPreview item in _1)
		{
			if (item.m_stayGrid == battleGrid)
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

	private List<SkillCastPreview> _0024gaA(IEnumerable<SkillCastPreview> _1, IEnumerable<BattleGrid> _1)
	{
		List<SkillCastPreview> list = new List<SkillCastPreview>();
		foreach (SkillCastPreview item in _1)
		{
			foreach (BattleGrid item2 in _1)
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

	private List<SkillCastPreview> _0024GaA(IEnumerable<SkillCastPreview> _1)
	{
		List<SkillCastPreview> list = new List<SkillCastPreview>();
		int num = int.MaxValue;
		foreach (SkillCastPreview item in _1)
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

	private List<SkillCastPreview> _0024haA(IEnumerable<SkillCastPreview> _1, IEnumerable<BattleGrid> _1)
	{
		List<SkillCastPreview> list = new List<SkillCastPreview>();
		foreach (SkillCastPreview item in _1)
		{
			foreach (BattleGrid item2 in _1)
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

	private static List<SkillCastPreview> _0024HaA(List<SkillCastPreview> _1)
	{
		int num = int.MaxValue;
		List<SkillCastPreview> list = new List<SkillCastPreview>();
		foreach (SkillCastPreview item in _1)
		{
			int num2 = item._0024ObA();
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

	private static List<SkillCastPreview> _0024iaA(List<SkillCastPreview> _1, Func<BattleActorChar, bool> _1 = null)
	{
		int num = 0;
		List<SkillCastPreview> list = new List<SkillCastPreview>();
		foreach (SkillCastPreview item in _1)
		{
			int num2 = item._0024ObA(_1);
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

	protected IEnumerable<BattleGrid> _0024IaA(IEnumerable<BattleGrid> _1)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		int num = int.MinValue;
		foreach (BattleGrid item in _1)
		{
			int num2 = _0024uZ(item._0024dH(), 2);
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

	private UTuple<IEnumerable<BattleGrid>, int> _0024jaA(IEnumerable<BattleGrid> _1)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		int num = int.MinValue;
		foreach (BattleGrid item in _1)
		{
			int num2 = _0024TZ(item._0024dH(), 2);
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

	protected IEnumerable<BattleGrid> _0024JaA(IEnumerable<BattleGrid> _1)
	{
		List<BattleActorChar> list = _0024BaA();
		if (!list.Any())
		{
			return _1;
		}
		List<BattleActorChar> list2 = _0024rZ(list);
		return _0024sZ(_1, list2);
	}

	protected IEnumerable<BattleGrid> _0024kaA(IEnumerable<BattleGrid> _1)
	{
		List<BattleActorChar> list = _0024BaA();
		if (!list.Any())
		{
			return _1;
		}
		if (!(m_owner is BattleActorChar battleActorChar))
		{
			return _1;
		}
		BattleTeamBase battleTeamBase = battleActorChar._0024KbC();
		if (battleTeamBase == null)
		{
			return _1;
		}
		int num = int.MaxValue;
		IEnumerable<BattleActorChar> enumerable = null;
		foreach (BattleActorBase item in battleTeamBase._0024MHA())
		{
			if (item._0024ebC() == BattleActorType.Player || item._0024ebC() == BattleActorType.Npc)
			{
				List<BattleActorChar> list2 = _0024RZ(list, item, out var _2);
				if (_2 < num)
				{
					num = _2;
					enumerable = list2;
				}
			}
		}
		if (enumerable == null)
		{
			return _1;
		}
		return _0024sZ(_1, enumerable);
	}

	private IEnumerable<BattleActorChar> _0024KaA()
	{
		List<BattleActorChar> list = _0024BaA();
		List<BattleGrid> list2 = new List<BattleGrid>();
		foreach (BattleActorChar item in list)
		{
			foreach (BattleGrid item2 in from battleGridInfo4Select in item._0024kEC()
				where battleGridInfo4Select.m_selectable
				select battleGridInfo4Select.m_battleGrid)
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
		foreach (BattleActorChar item3 in _0024AaA())
		{
			if (list2.Contains(item3._0024WbC()))
			{
				list3.Add(item3);
			}
		}
		return list3;
	}

	private void _0024laA()
	{
		m_compBasicCtx._0024KbC()._0024VHA();
		_0024LaA();
	}

	private void _0024LaA()
	{
		if (_0024hN == TeamMemberAIType.TeamMemberAIType_Turret && m_compCmdExec._0024kEC().Any((BattleGridInfo4Select battleGridInfo4Select) => battleGridInfo4Select.m_selectable))
		{
			BattleTeamType battleTeamType = _0024LN;
			int num = _0024mN;
			_0024jDC((int)battleTeamType, num);
		}
	}

	public List<string> _0024maA()
	{
		List<string> list = new List<string>();
		string value = "#";
		list.Add("角色AI模式@" + _0024hN);
		list.Add(" 1默认(Default)");
		list.Add(" 2跟随(Follow)");
		list.Add("  跟随角色@" + ((_0024JN == null) ? "#" : $"{ConfigDataUtils._0024kGb(_0024JN._0024EI().NameStrKey)}:{_0024JN._0024QeC()}:{_0024JN._0024EbC()}"));
		list.Add("  是否跟随优先@" + _0024kN);
		list.Add("  是否自由攻击@" + _0024KN);
		list.Add("  依赖阵营@" + _0024LN);
		list.Add("  依赖血量@" + _0024mN);
		list.Add(" 3移动(Transfer)");
		_0024lN.ForEach((BattleGrid battleGrid) =>
		{
			value += battleGrid._0024dH().ToString();
		});
		list.Add("  移动区域@" + value);
		list.Add("  是否移动优先@" + _0024HN);
		list.Add("  是否自由攻击@" + _0024KN);
		list.Add("  依赖阵营@" + _0024LN);
		list.Add("  依赖血量@" + _0024mN);
		list.Add(" 4集火(Harted)");
		list.Add("  是否移动优先@" + _0024HN);
		list.Add("  集火角色@" + ((_0024jN == null) ? "#" : $"{ConfigDataUtils._0024kGb(_0024jN._0024EI().NameStrKey)}:{_0024jN._0024QeC()}:{_0024jN._0024EbC()}"));
		list.Add("  是否自由攻击@" + _0024KN);
		list.Add("  依赖阵营@" + _0024LN);
		list.Add("  依赖血量@" + _0024mN);
		list.Add(" 5坚守(Guard)");
		list.Add("  坚守网格@" + ((_0024IN == null) ? "#" : _0024IN._0024dH().ToString()));
		list.Add("  依赖阵营@" + _0024LN);
		list.Add("  依赖血量@" + _0024mN);
		list.Add(" 6依赖(Dependent)");
		list.Add("  依赖小队@" + _0024LN);
		list.Add("  获取依赖血量@" + _0024mN);
		list.Add(" 7炮台(Turret)");
		list.Add("  依赖阵营@" + _0024LN);
		list.Add("  依赖血量@" + _0024mN);
		list.Add(" 8逃离(Escape)");
		list.Add("  警戒范围@" + _0024MN);
		list.Add("  依赖阵营@" + _0024LN);
		list.Add("  依赖血量@" + _0024mN);
		list.Add(" 9追击(PursueAttack)");
		list.Add("  追击BufId@" + _0024oN);
		list.Add("  是否BufId取反@" + _0024ON);
		list.Add("  自由开火@" + _0024KN);
		list.Add("  攻击优先@" + _0024iN);
		if (_0024hN == TeamMemberAIType.TeamMemberAIType_PursueAttack)
		{
			_0024qUc();
		}
		_0024pN.ForEach((BattleActorChar battleActorChar) =>
		{
			if (battleActorChar != null)
			{
				value += $"{battleActorChar._0024EI().ID}:{battleActorChar._0024QeC()}:{battleActorChar._0024EbC()}/";
			}
		});
		list.Add("  目标角色列表@" + value);
		return list;
	}

	public void _0024LDC(int _1)
	{
		ConfigDataActorAiInfo configDataActorAiInfo = ConfigDataLoader.Instance.GetConfigDataActorAiInfo(_1);
		if (configDataActorAiInfo != null)
		{
			_0024MaA(configDataActorAiInfo);
		}
	}

	private void _0024MaA(ConfigDataActorAiInfo _1)
	{
		bool flag = false;
		switch (_1.AiType)
		{
		case TeamMemberAIType.TeamMemberAIType_Default:
			_0024fDC();
			break;
		case TeamMemberAIType.TeamMemberAIType_Follow:
		{
			int num21 = _1.AiTypeParam.get_Item(0);
			bool flag12 = _1.AiTypeParam.get_Item(1) != 0;
			bool flag13 = _1.AiTypeParam.get_Item(2) != 0;
			int num22 = _1.AiTypeParam.get_Item(3);
			int num23 = _1.AiTypeParam.get_Item(4);
			flag = _0024iDC(num21, flag12, flag13, num22, num23);
			break;
		}
		case TeamMemberAIType.TeamMemberAIType_Transfer:
		{
			int num18 = _1.AiTypeParam.get_Item(0);
			bool flag10 = _1.AiTypeParam.get_Item(1) != 0;
			bool flag11 = _1.AiTypeParam.get_Item(2) != 0;
			int num19 = _1.AiTypeParam.get_Item(3);
			int num20 = _1.AiTypeParam.get_Item(4);
			flag = _0024IDC(num18, flag10, flag11, num19, num20);
			break;
		}
		case TeamMemberAIType.TeamMemberAIType_Harted:
		{
			int num15 = _1.AiTypeParam.get_Item(0);
			bool flag8 = _1.AiTypeParam.get_Item(1) != 0;
			bool flag9 = _1.AiTypeParam.get_Item(2) != 0;
			int num16 = _1.AiTypeParam.get_Item(3);
			int num17 = _1.AiTypeParam.get_Item(4);
			flag = _0024hDC(num15, flag8, flag9, num16, num17);
			break;
		}
		case TeamMemberAIType.TeamMemberAIType_Harted2:
		{
			int num12 = _1.AiTypeParam.get_Item(0);
			bool flag6 = _1.AiTypeParam.get_Item(1) != 0;
			bool flag7 = _1.AiTypeParam.get_Item(2) != 0;
			int num13 = _1.AiTypeParam.get_Item(3);
			int num14 = _1.AiTypeParam.get_Item(4);
			flag = _0024HDC(num12, flag6, flag7, num13, num14);
			break;
		}
		case TeamMemberAIType.TeamMemberAIType_Guard:
		{
			int num8 = _1.AiTypeParam.get_Item(0);
			int num9 = _1.AiTypeParam.get_Item(1);
			int num10 = _1.AiTypeParam.get_Item(2);
			int num11 = _1.AiTypeParam.get_Item(3);
			flag = _0024FDC(num8, num9, num10, num11);
			break;
		}
		case TeamMemberAIType.TeamMemberAIType_Turret:
		{
			int num6 = _1.AiTypeParam.get_Item(0);
			int num7 = _1.AiTypeParam.get_Item(1);
			flag = _0024gDC(num6, num7);
			break;
		}
		case TeamMemberAIType.TeamMemberAIType_Dependent:
		{
			int num4 = _1.AiTypeParam.get_Item(0);
			int num5 = _1.AiTypeParam.get_Item(1);
			flag = _0024jDC(num4, num5);
			break;
		}
		case TeamMemberAIType.TeamMemberAIType_Escape:
		{
			int num2 = _1.AiTypeParam.get_Item(0);
			bool flag5 = _1.AiTypeParam.get_Item(1) == 1;
			int num3 = _1.AiTypeParam.get_Item(2);
			_0024JDC(num2, flag5, num3);
			flag = true;
			break;
		}
		case TeamMemberAIType.TeamMemberAIType_PursueAttack:
		{
			int num = _1.AiTypeParam.get_Item(0);
			bool flag2 = _1.AiTypeParam.get_Item(1) != 0;
			bool flag3 = _1.AiTypeParam.get_Item(2) != 0;
			bool flag4 = _1.AiTypeParam.get_Item(3) != 0;
			_0024kDC(num, flag2, flag3, flag4);
			flag = true;
			break;
		}
		default:
			DebugUtility._0024Pdb("BattleActorCompAI.ChangeAiType not support. aiId:{0} type:{1} actorId:{2} charId:{3}", _1.ID, _1.AiType, m_compBasicCtx._0024EbC(), m_compBasicCommon._0024QeC());
			break;
		}
		if (!flag)
		{
			DebugUtility._0024Pdb("BattleActorCompAI.ChangeAiType fail. aiId:{0} type:{1} actorId:{2} charId:{3}", _1.ID, _1.AiType, m_compBasicCtx._0024EbC(), m_compBasicCommon._0024QeC());
		}
	}

	public LogicEventCategory _0024ZkC()
	{
		return LogicEventCategory.LogicEventCategory_SkillAndBattle;
	}

	public void _0024aKC(LogicEvent _1)
	{
		switch (_1.m_eventId)
		{
		case LogicEventIDDefine.LogicEventIDDefine_ActorDead:
		{
			LogicEventActorDead logicEventActorDead = _1 as LogicEventActorDead;
			_0024PaA(logicEventActorDead.Actor._0024EbC());
			break;
		}
		case LogicEventIDDefine.LogicEventIDDefine_PostCastSkill:
		{
			LogicEventPostCastSkill logicEventPostCastSkill = _1 as LogicEventPostCastSkill;
			_0024QaA(logicEventPostCastSkill.SkillId);
			break;
		}
		case LogicEventIDDefine.LogicEventIDDefine_BufAttach:
		{
			LogicEventBufAttach logicEventBufAttach = _1 as LogicEventBufAttach;
			_0024OaA(logicEventBufAttach.Buf);
			break;
		}
		case LogicEventIDDefine.LogicEventIDDefine_SwapSkill:
		{
			LogicEventSwapSkill logicEventSwapSkill = _1 as LogicEventSwapSkill;
			_0024paA(logicEventSwapSkill.SrcSkillId, logicEventSwapSkill.SwapSkillId);
			break;
		}
		case LogicEventIDDefine.LogicEventIDDefine_ActorLeaveBattle:
		{
			LogicEventActorLeaveBattle logicEventActorLeaveBattle = _1 as LogicEventActorLeaveBattle;
			_0024qaA(logicEventActorLeaveBattle.Actor);
			break;
		}
		}
	}

	public bool _0024EDC()
	{
		return _0024UN != null;
	}

	private bool _0024naA()
	{
		if (_0024EDC())
		{
			if (m_env._0024gUC() < _0024UN.m_castTurn)
			{
				return false;
			}
			Grid2D? grid2D = null;
			if (_0024UN.m_lockedActorId.HasValue)
			{
				BattleActorBase battleActorBase = m_env._0024RYC(_0024UN.m_lockedActorId.Value);
				if (battleActorBase == null)
				{
					DebugUtility._0024pdb("TryCastPredictSkill skillId:{0} could not find actor:{1}", _0024UN.m_predictedSkillId, _0024UN.m_lockedActorId.Value);
					return false;
				}
				grid2D = battleActorBase._0024pbC();
			}
			else if (_0024UN.m_lockedLocation.HasValue)
			{
				grid2D = _0024UN.m_lockedLocation;
			}
			else if (_0024UN.m_isAll)
			{
				grid2D = m_compBasicCtx._0024pbC();
			}
			Grid2D? grid2D2 = null;
			if (_0024UN.m_lockedActorId2.HasValue)
			{
				BattleActorBase battleActorBase2 = m_env._0024RYC(_0024UN.m_lockedActorId2.Value);
				if (battleActorBase2 == null)
				{
					DebugUtility._0024pdb("TryCastPredictSkill skillId:{0} could not find actor2:{1}", _0024UN.m_predictedSkillId, _0024UN.m_lockedActorId2.Value);
					return false;
				}
				grid2D2 = battleActorBase2._0024pbC();
			}
			else if (_0024UN.m_lockedLocation2.HasValue)
			{
				grid2D2 = _0024UN.m_lockedLocation2;
			}
			if (grid2D.HasValue)
			{
				int predictedSkillId = _0024UN.m_predictedSkillId;
				ActorSkillBase actorSkillBase = m_compSkill4Char._0024XCC(predictedSkillId);
				int  = 0;
				if (actorSkillBase == null || !actorSkillBase._0024FoC(out ))
				{
					_0024oaA();
					return false;
				}
				Grid2D grid2D3 = (grid2D2.HasValue ? grid2D2.Value : Grid2D.Null);
				m_genAIFightCmd = FightCmdGenerator._0024fHb(m_compBasicCtx._0024EbC(), m_compBasicCtx._0024pbC(), predictedSkillId, grid2D.Value, grid2D3);
				return true;
			}
		}
		return false;
	}

	public void _0024QMC()
	{
		_0024xN.ResetState();
		for (EBTStatus eBTStatus = EBTStatus.BT_RUNNING; eBTStatus == EBTStatus.BT_RUNNING; eBTStatus = _0024xN.btexec())
		{
			Workspace.Instance._0024LE();
		}
	}

	public void _0024rMC()
	{
		if (!_0024NaA() || _0024UN != null || !_0024uaA())
		{
			return;
		}
		_0024pMC();
		_0024QMC();
		foreach (KeyValuePair<long, SkillCastPreview> skillCastPreview in m_skillCastPreviews)
		{
			m_env._0024lAd(skillCastPreview.Value);
		}
	}

	private bool _0024NaA()
	{
		return _0024TN;
	}

	private void _0024oaA()
	{
		if (_0024UN != null)
		{
			_0024taA();
			_0024vaA();
		}
	}

	private void _0024OaA(ActorBufBase _1)
	{
		if ((_1._0024vl(false) || _1._0024Ul(FightLogicFlag.FightLogicFlag_BanActiveSkill)) && _0024EDC())
		{
			_0024raA();
		}
	}

	private void _0024paA(int _1, int _1)
	{
		if (_0024EDC() && _0024UN.m_predictedSkillId == _1)
		{
			_0024oaA();
		}
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
		if (configDataSkillInfo != null && configDataSkillInfo.AISkillCastType == AISkillCastType.AISkillCastType_Predict && !_0024TN)
		{
			_0024DZ();
		}
	}

	private void _0024PaA(int _1)
	{
		if (_0024EDC() && (_0024UN.m_lockedActorId == _1 || _0024UN.m_lockedActorId2 == _1))
		{
			_0024raA();
		}
	}

	private void _0024qaA(BattleActorBase _1)
	{
		if (_0024EDC() && (_0024UN.m_lockedActorId == _1._0024EbC() || _0024UN.m_lockedActorId2 == _1._0024EbC()))
		{
			bool flag = _1._0024QbC();
			_0024raA(flag);
		}
	}

	private void _0024QaA(int _1)
	{
		if (_0024EDC() && _0024UN.m_predictedSkillId == _1)
		{
			_0024RaA();
		}
	}

	private void _0024raA(bool _1 = true)
	{
		if (_0024UN != null)
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_0024UN.m_predictedSkillId);
			if (_1 && configDataSkillInfo.ContinueAfterBreakPredict == 0)
			{
				ActorSkillBase actorSkillBase = m_compSkill4Char._0024XCC(_0024UN.m_predictedSkillId);
				actorSkillBase._0024ECA();
				DebugUtility._0024Odb("OnPredictSkillBreak skillId:{0} StartCoolDown charId:{1}", actorSkillBase._0024AoC(), m_owner._0024uNC()._0024EbC());
			}
			_0024TaA();
			_0024vaA();
		}
	}

	private void _0024RaA()
	{
		if (_0024UN != null)
		{
			_0024taA();
			_0024vaA();
		}
	}

	private void _0024saA()
	{
		if (_0024UN != null)
		{
			_0024taA();
			_0024vaA();
		}
	}

	private void _0024SaA()
	{
		if (!_0024VN)
		{
			m_owner._0024tNC()._0024bab();
			m_owner._0024tNC()._0024UZA(_0024UN._0024LbA());
			m_owner._0024tNC()._0024bab();
			_0024VN = true;
		}
	}

	private void _0024taA()
	{
		if (!_0024wN)
		{
			m_owner._0024tNC()._0024bab();
			m_owner._0024tNC()._0024vZA(_0024UN.m_id);
			m_owner._0024tNC()._0024bab();
			_0024wN = true;
		}
	}

	private void _0024TaA()
	{
		if (!_0024WN)
		{
			m_owner._0024tNC()._0024bab();
			m_owner._0024tNC()._0024uZA(_0024UN.m_id);
			m_owner._0024tNC()._0024bab();
			_0024WN = true;
		}
	}

	private bool _0024uaA()
	{
		bool flag = false;
		_0024uN.Clear();
		foreach (ActorSkillBase item in m_compSkill4Char._0024JCC())
		{
			if (item._0024FoC(out var _))
			{
				if (item._0024mCA())
				{
					flag = true;
				}
				_0024uN.Add(item);
			}
		}
		if (!flag)
		{
			return false;
		}
		_0024uN.Sort((ActorSkillBase actorSkillBase2, ActorSkillBase actorSkillBase) =>
		{
			int num = actorSkillBase._0024LCA() - actorSkillBase2._0024LCA();
			return (num != 0) ? num : (actorSkillBase._0024AoC() - actorSkillBase2._0024AoC());
		});
		return true;
	}

	private long _0024UaA()
	{
		return m_compBasicCtx._0024EbC() * 100000 + _0024vN++;
	}

	private void _0024vaA()
	{
		_0024VN = false;
		_0024WN = false;
		_0024wN = false;
		_0024UN = null;
	}

	public BattleGrid _0024uVc(int _1, int _1)
	{
		return m_env._0024nUc(_1, _1);
	}

	public bool _0024UVc(ref ActorSkillBase _1)
	{
		if (_0024PN >= _0024uN.Count)
		{
			return false;
		}
		_1 = _0024uN.get_Item(_0024PN++);
		return true;
	}

	public bool _0024vVc(List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024Pdb("GenerateCastPredictSkillCmd skillCastPreviews Params is null or empty");
			return false;
		}
		if (_0024EDC())
		{
			DebugUtility._0024Pdb("GenerateCastPredictSkillCmd already in SkillPredictState");
			return false;
		}
		SkillCastPreview skillCastPreview = _0024VaA(_1);
		ActorSkillBase actorSkillBase = m_compSkill4Char._0024XCC(skillCastPreview.m_skillId);
		if (!actorSkillBase._0024mCA())
		{
			DebugUtility._0024Pdb("Skill is not predict,skillId:{0}", actorSkillBase._0024AoC());
			return false;
		}
		if (!actorSkillBase._0024MCA() && !actorSkillBase._0024nCA() && !actorSkillBase._0024NCA())
		{
			DebugUtility._0024Pdb("predictSkill lockTargetType is invalid skillId:{0}", actorSkillBase._0024AoC());
			return false;
		}
		_0024XaA(skillCastPreview, actorSkillBase);
		_0024SaA();
		return true;
	}

	private SkillCastPreview _0024VaA(List<SkillCastPreview> _1)
	{
		SkillCastPreview skillCastPreview = _1.get_Item(0);
		if (_1.Count == 1)
		{
			return skillCastPreview;
		}
		ActorSkillBase actorSkillBase = m_compSkill4Char._0024XCC(skillCastPreview.m_skillId);
		switch (actorSkillBase._0024vCA())
		{
		case AITargetFlag.AITargetFlag_FirstHpValueMax:
			return _0024WaA(_1, (BattleActorChar battleActorChar) => battleActorChar._0024dBC());
		case AITargetFlag.AITargetFlag_FirstHpValueMin:
			return _0024waA(_1, (BattleActorChar battleActorChar) => battleActorChar._0024dBC());
		case AITargetFlag.AITargetFlag_FirstHpMax:
			return _0024WaA(_1, (BattleActorChar battleActorChar) => battleActorChar.GetHpPercent());
		case AITargetFlag.AITargetFlag_FirstHpMix:
			return _0024waA(_1, (BattleActorChar battleActorChar) => battleActorChar.GetHpPercent());
		case AITargetFlag.AITargetFlag_FirstAttackAndSpiritHighest:
			if (actorSkillBase._0024ICA() == SkillFuncType.SkillFuncType_DoubleNonNormal)
			{
				return _0024xaA(m_skillCastPreviews.Values.ToList(), (BattleActorChar battleActorChar) => (int)(long)battleActorChar.GetAttack(), (BattleActorChar battleActorChar) => (int)(long)battleActorChar.GetSpirit());
			}
			break;
		}
		return skillCastPreview;
	}

	private static SkillCastPreview _0024waA(List<SkillCastPreview> _1, Func<BattleActorChar, int> _1)
	{
		int num = int.MaxValue;
		SkillCastPreview result = _1.get_Item(0);
		foreach (SkillCastPreview item in _1)
		{
			if (item.m_selectGrid == null)
			{
				continue;
			}
			BattleActorChar battleActorChar = item.m_selectGrid._0024jH();
			if (battleActorChar != null)
			{
				int num2 = _1(battleActorChar);
				if (num2 < num)
				{
					num = num2;
					result = item;
				}
			}
		}
		return result;
	}

	private static SkillCastPreview _0024WaA(List<SkillCastPreview> _1, Func<BattleActorChar, int> _1)
	{
		int num = int.MinValue;
		SkillCastPreview result = _1.get_Item(0);
		foreach (SkillCastPreview item in _1)
		{
			if (item.m_selectGrid == null)
			{
				continue;
			}
			BattleActorChar battleActorChar = item.m_selectGrid._0024jH();
			if (battleActorChar != null)
			{
				int num2 = _1(battleActorChar);
				if (num2 > num)
				{
					num = num2;
					result = item;
				}
			}
		}
		return result;
	}

	private static SkillCastPreview _0024xaA(List<SkillCastPreview> _1, Func<BattleActorChar, int> _1, Func<BattleActorChar, int> _1)
	{
		int num = int.MinValue;
		SkillCastPreview result = _1.get_Item(0);
		List<SkillCastPreview> list = new List<SkillCastPreview>();
		foreach (SkillCastPreview item in _1)
		{
			if (item.m_selectGrid == null)
			{
				continue;
			}
			BattleActorChar battleActorChar = item.m_selectGrid._0024jH();
			if (battleActorChar != null)
			{
				int num2 = _1(battleActorChar);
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
			BattleActorChar battleActorChar2 = item2.m_selectGrid2._0024jH();
			if (battleActorChar2 != null)
			{
				int num3 = _1(battleActorChar2);
				if (num3 > num)
				{
					num = num3;
					result = item2;
				}
			}
		}
		return result;
	}

	public bool _0024VVc(BattleGrid _1, ActorSkillBase _1, ref List<SkillCastPreview> _1)
	{
		if (!_0024uN.Contains(_1))
		{
			DebugUtility._0024Pdb("CanCastNextTurnSkill skill is invalid");
			return false;
		}
		_0024zaA(_1);
		_1 = _0024gAA(_1._0024AoC(), _1);
		return _1.Count != 0;
	}

	public bool _0024wVc(ActorSkillBase _1)
	{
		if (_1 == null)
		{
			DebugUtility._0024Pdb("IsPredictSkill is null");
			return false;
		}
		return _1._0024mCA();
	}

	private void _0024XaA(SkillCastPreview _1, ActorSkillBase _1)
	{
		BattleActorChar battleActorChar = _1.m_selectGrid._0024jH();
		int? lockedActorId = null;
		if (battleActorChar != null)
		{
			lockedActorId = battleActorChar._0024EbC();
		}
		BattleGrid selectGrid = _1.m_selectGrid2;
		int? lockedActorId2 = null;
		if (selectGrid != null)
		{
			BattleActorChar battleActorChar2 = selectGrid._0024jH();
			if (battleActorChar2 != null)
			{
				lockedActorId2 = battleActorChar2._0024EbC();
			}
		}
		_0024UN = new SkillPredictInfo();
		_0024UN.m_id = _0024UaA();
		_0024UN.m_srcActorId = m_compBasicCtx._0024EbC();
		_0024UN.m_predictedSkillId = _1.m_skillId;
		if (_1._0024MCA())
		{
			_0024UN.m_lockedActorId = lockedActorId;
			_0024UN.m_lockedActorId2 = lockedActorId2;
		}
		else if (_1._0024nCA())
		{
			_0024UN.m_lockedLocation = _1.m_selectGrid._0024dH();
			if (selectGrid != null)
			{
				_0024UN.m_lockedLocation2 = selectGrid._0024dH();
			}
		}
		else if (_1._0024NCA())
		{
			_0024UN.m_isAll = true;
		}
		_0024UN.m_castTurn = m_env._0024gUC() + _1._0024oCA() + 1;
	}

	protected void _0024yaA()
	{
		if (_0024SN)
		{
			return;
		}
		_0024SN = true;
		m_stayableGrid2Costs.Clear();
		m_maxCostStayableGrids.Clear();
		int num = 0;
		IEnumerable<KeyValuePair<BattleGrid, int>> enumerable = m_compMoveable._0024ZKC();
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

	protected void _0024YaA()
	{
		if (_0024tN)
		{
			return;
		}
		_0024tN = true;
		m_stayableGrid2CostsIngoreCost.Clear();
		foreach (KeyValuePair<BattleGrid, int> item in m_compMoveable._0024alC())
		{
			m_stayableGridsIngoreCost.Add(item.Key);
			m_stayableGrid2CostsIngoreCost.Add(item.Key, item.Value);
		}
	}

	protected void _0024zaA(ActorSkillBase _1)
	{
		if (_1 == null || _0024XN.Contains(_1._0024AoC()))
		{
			return;
		}
		_0024XN.Add(_1._0024AoC());
		_0024yaA();
		BattleGrid battleGrid = m_owner._0024vNC()._0024WbC();
		if (_1._0024ICA() == SkillFuncType.SkillFuncType_SummonOnTwoPos || _1._0024ICA() == SkillFuncType.SkillFuncType_SummonFacilitieOnTwoPos)
		{
			_0024ZaA(battleGrid, _1);
			return;
		}
		foreach (BattleGrid stayableGrid in m_stayableGrids)
		{
			m_compMoveable._0024gEC(stayableGrid._0024dH());
			_0024ZaA(stayableGrid, _1);
		}
		m_compMoveable._0024gEC(battleGrid._0024dH(), _1: false);
	}

	private void _0024ZaA(BattleGrid _1, ActorSkillBase _1)
	{
		List<BattleGridInfo4Select> list = _1._0024MOC(_1);
		SkillFuncType skillFuncType = _1._0024ICA();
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
					_0024AAA(_1, item.m_battleGrid, _1, _1: false);
					break;
				case SkillFuncType.SkillFuncType_TeleportAndCastDirSkill:
				case SkillFuncType.SkillFuncType_SelectTargetAndDir:
				case SkillFuncType.SkillFuncType_DisplaceToFacilitie:
				case SkillFuncType.SkillFuncType_TeleportAndSummonRush:
					_0024AAA(_1, item.m_battleGrid, _1, _1: true);
					break;
				case SkillFuncType.SkillFuncType_AttachBufOnTwoPos:
				case SkillFuncType.SkillFuncType_DoubleNonNormal:
					_0024BAA(_1, item.m_battleGrid, _1);
					break;
				default:
					_0024aAA(_1, item.m_battleGrid, _1);
					break;
				}
			}
		}
	}

	private void _0024aAA(BattleGrid _1, BattleGrid _1, ActorSkillBase _1)
	{
		if (_1 != null && _1._0024jH() != null && !_1._0024jH()._0024wI())
		{
			return;
		}
		long num = SkillCastPreview._0024nbA(_1, _1, _1._0024AoC());
		if (!_0024eAA(num))
		{
			BattleActorChar battleActorChar = _1._0024jH();
			if (battleActorChar != null && !m_compBasicCtx._0024KbC()._0024liA(battleActorChar._0024JbC()))
			{
				return;
			}
			PreviewEffectableInfo previewEffectableInfo = _0024cAA(_1, _1, _1);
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
				if (m_compBasicCtx._0024KbC()._0024liA(effectableActor._0024JbC()))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				bool flag2 = _1._0024qOC(_1, _1);
				SkillCastPreview skillCastPreview = m_env._0024KAd();
				skillCastPreview._0024mbA((BattleActorChar)m_owner, _1, m_stayableGrid2Costs.get_Item(_1), _1, _1._0024AoC(), previewEffectableInfo, flag2);
				_0024DAA(skillCastPreview);
			}
		}
		else
		{
			DebugUtility._0024Pdb("key duplicate");
		}
	}

	private bool _0024AAA(BattleGrid _1, BattleGrid _1, ActorSkillBase _1, bool _1)
	{
		if (_1 != null && _1._0024jH() != null && !_1._0024jH()._0024wI())
		{
			return false;
		}
		BattleActorChar battleActorChar = _1._0024jH();
		if (battleActorChar != null && !m_compBasicCtx._0024KbC()._0024liA(battleActorChar._0024JbC()))
		{
			return false;
		}
		PreviewEffectableInfo _2 = _0024cAA(_1, _1, _1);
		if (!_2.m_effectableActors.Any())
		{
			return false;
		}
		bool result = false;
		bool flag = _1._0024qOC(_1, _1);
		foreach (BattleGridInfo4Select item in _1._0024XeA(_1))
		{
			if (!item.m_selectable)
			{
				continue;
			}
			BattleGrid battleGrid = item.m_battleGrid;
			long num = SkillCastPreview._0024NbA(_1, _1, battleGrid, _1._0024AoC());
			if (!_0024eAA(num))
			{
				if (_1)
				{
					_0024bAA(_1, _1, _1, battleGrid, ref _2);
				}
				SkillCastPreview skillCastPreview = m_env._0024KAd();
				skillCastPreview._0024MbA((BattleActorChar)m_owner, _1, m_stayableGrid2Costs.get_Item(_1), _1, battleGrid, _1._0024AoC(), _2, flag);
				_0024DAA(skillCastPreview);
				result = true;
			}
		}
		return result;
	}

	private void _0024bAA(ActorSkillBase _1, BattleGrid _1, BattleGrid _1, BattleGrid _1, ref PreviewEffectableInfo _1)
	{
		List<BattleActorChar> list = _1._0024POC(_1, _1, _1);
		if (_1.m_effectableActors.Count > 0)
		{
			_1 = new PreviewEffectableInfo();
		}
		foreach (BattleActorChar item in list)
		{
			if (item == null || item._0024wI())
			{
				_1.m_effectableActors.Add(item);
			}
		}
	}

	private void _0024BAA(BattleGrid _1, BattleGrid _1, ActorSkillBase _1)
	{
		if (!_0024AAA(_1, _1, _1, _1: false))
		{
			_0024aAA(_1, _1, _1);
		}
	}

	private PreviewEffectableInfo _0024cAA(BattleGrid _1, BattleGrid _1, ActorSkillBase _1)
	{
		PreviewEffectableInfo previewEffectableInfo = null;
		if (!_1._0024DEA())
		{
			foreach (KeyValuePair<long, SkillCastPreview> skillCastPreview in m_skillCastPreviews)
			{
				SkillCastPreview value = skillCastPreview.Value;
				if (value.m_skillId == _1._0024AoC() && value.m_selectGrid == _1 && value.m_stayGrid == _1)
				{
					previewEffectableInfo = value.m_effectableInfo;
					break;
				}
			}
		}
		if (previewEffectableInfo == null)
		{
			previewEffectableInfo = new PreviewEffectableInfo();
			foreach (BattleActorChar item in _1._0024POC(_1, _1))
			{
				if (item == null || item._0024wI())
				{
					previewEffectableInfo.m_effectableActors.Add(item);
				}
			}
		}
		return previewEffectableInfo;
	}

	private IEnumerable<BattleActorChar> _0024CAA(IEnumerable<SkillCastPreview> _1, Func<BattleActorChar, bool> _1 = null)
	{
		List<BattleActorChar> list = null;
		foreach (SkillCastPreview item in _1)
		{
			foreach (BattleActorChar effectableActor in item.m_effectableInfo.m_effectableActors)
			{
				if (list == null)
				{
					list = new List<BattleActorChar>();
				}
				if (!list.Contains(effectableActor) && (_1 == null || _1(effectableActor)))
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

	private static List<BattleActorChar> _0024dAA(IEnumerable<SkillCastPreview> _1)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (SkillCastPreview item in _1)
		{
			BattleActorChar battleActorChar = null;
			battleActorChar = ((!item.m_isSelectSelfAsTarget) ? item.m_selectGrid._0024jH() : item.m_owner);
			if (battleActorChar != null && !list.Contains(battleActorChar))
			{
				list.Add(battleActorChar);
			}
		}
		return list;
	}

	protected void _0024DAA(SkillCastPreview _1)
	{
		if (!m_skillCastPreviews.ContainsKey(_1.m_key))
		{
			m_skillCastPreviews.set_Item(_1.m_key, _1);
		}
	}

	protected bool _0024eAA(long _1)
	{
		return m_skillCastPreviews.ContainsKey(_1);
	}

	protected SkillCastPreview _0024EAA(long _1)
	{
		if (m_skillCastPreviews.TryGetValue(_1, out var value))
		{
			return value;
		}
		return null;
	}

	protected List<SkillCastPreview> _0024fAA(int _1)
	{
		List<SkillCastPreview> list = null;
		foreach (KeyValuePair<long, SkillCastPreview> skillCastPreview in m_skillCastPreviews)
		{
			if (skillCastPreview.Value.m_skillId == _1)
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
			return _0024rN;
		}
		return list;
	}

	protected List<SkillCastPreview> _0024FAA(int _1, BattleGrid _1 = null)
	{
		List<SkillCastPreview> list = null;
		foreach (KeyValuePair<long, SkillCastPreview> skillCastPreview in m_skillCastPreviews)
		{
			if (skillCastPreview.Value.m_skillId == _1 && (_1 == null || skillCastPreview.Value.m_stayGrid == _1))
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
			return _0024rN;
		}
		return list;
	}

	protected List<SkillCastPreview> _0024gAA(int _1, BattleGrid _1 = null)
	{
		List<SkillCastPreview> list = null;
		foreach (KeyValuePair<long, SkillCastPreview> skillCastPreview in m_skillCastPreviews)
		{
			if (skillCastPreview.Value.m_skillId == _1 && (_1 == null || skillCastPreview.Value.m_selectGrid == _1))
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
			return _0024rN;
		}
		return list;
	}

	private IEnumerable<long> _0024GAA(IEnumerable<SkillCastPreview> _1, int _1)
	{
		if (!_1.Any())
		{
			return EnumerableEmptyRefs.EmptyLongs;
		}
		List<long> list = new List<long>();
		int num = 0;
		foreach (SkillCastPreview item in _1)
		{
			int num2 = _0024vZ(item.m_effectableInfo.m_effectableActors, _1);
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

	private IEnumerable<long> _0024hAA(IEnumerable<SkillCastPreview> _1)
	{
		if (!_1.Any())
		{
			return EnumerableEmptyRefs.EmptyLongs;
		}
		List<long> list = new List<long>();
		int num = int.MaxValue;
		foreach (SkillCastPreview item in _1)
		{
			int num2 = int.MaxValue;
			foreach (BattleActorChar effectableActor in item.m_effectableInfo.m_effectableActors)
			{
				if (effectableActor.GetCurrHp() < num2)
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

	private IEnumerable<long> _0024HAA(IEnumerable<SkillCastPreview> _1)
	{
		if (!_1.Any())
		{
			return EnumerableEmptyRefs.EmptyLongs;
		}
		int num = 0;
		List<long> list = new List<long>();
		foreach (SkillCastPreview item in _1)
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

	private IEnumerable<long> _0024iAA(IEnumerable<SkillCastPreview> _1, ActorSkillBase _1)
	{
		if (!_1.Any())
		{
			return EnumerableEmptyRefs.EmptyLongs;
		}
		int num = 0;
		List<long> list = new List<long>();
		foreach (SkillCastPreview item in _1)
		{
			int num2 = Enumerable.Count(item.m_effectableInfo.m_effectableActors, (BattleActorChar battleActorChar) => ActorSignMultHelper.GetActorSignRestraint(_1._0024kCA(), battleActorChar._0024gbC()) > 0);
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

	private IEnumerable<long> _0024IAA(IEnumerable<SkillCastPreview> _1, ActorSkillBase _1)
	{
		if (!_1.Any())
		{
			return EnumerableEmptyRefs.EmptyLongs;
		}
		int num = int.MaxValue;
		List<long> list = new List<long>();
		foreach (SkillCastPreview item in _1)
		{
			int num2 = Enumerable.Count(item.m_effectableInfo.m_effectableActors, (BattleActorChar battleActorChar) => ActorSignMultHelper.GetActorSignRestraint(_1._0024kCA(), battleActorChar._0024gbC()) > 0);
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

	public int _0024lDC()
	{
		return _0024yN;
	}

	public void _0024KDC(int _1)
	{
		ConfigDataSBSectActorAiTacticInfo configDataSBSectActorAiTacticInfo = ConfigDataLoader.Instance.GetConfigDataSBSectActorAiTacticInfo(_1);
		if (configDataSBSectActorAiTacticInfo != null)
		{
			_0024yN = _1;
			if (configDataSBSectActorAiTacticInfo.BtName != BtName.BtName_Null)
			{
				_0024eDC(configDataSBSectActorAiTacticInfo.BtName);
			}
			if (configDataSBSectActorAiTacticInfo.AiType != TeamMemberAIType.TeamMemberAIType_Default)
			{
				_0024jAA(configDataSBSectActorAiTacticInfo.AiType);
			}
		}
	}

	private void _0024jAA(TeamMemberAIType _1)
	{
		ConfigDataSBSectActorAiTacticInfo configDataSBSectActorAiTacticInfo = ConfigDataLoader.Instance.GetConfigDataSBSectActorAiTacticInfo(_0024yN);
		switch (_1)
		{
		case TeamMemberAIType.TeamMemberAIType_Guard:
		{
			Grid2D grid2D = m_compBasicCtx._0024pbC();
			if (Grid2D._0024afb(grid2D, Grid2D.Null) && Grid2D._0024afb(grid2D, Grid2D.Zero))
			{
				int num = ((configDataSBSectActorAiTacticInfo.AiTypeParam.Count > 0) ? configDataSBSectActorAiTacticInfo.AiTypeParam.get_Item(0) : 0);
				_0024eZ(grid2D.X, grid2D.Y, (int)m_compBasicCtx._0024kbC(), num);
			}
			break;
		}
		case TeamMemberAIType.TeamMemberAIType_Turret:
		{
			int num = ((configDataSBSectActorAiTacticInfo.AiTypeParam.Count > 0) ? configDataSBSectActorAiTacticInfo.AiTypeParam.get_Item(0) : 0);
			_0024gDC((int)m_compBasicCtx._0024kbC(), num);
			break;
		}
		case TeamMemberAIType.TeamMemberAIType_Dependent:
		{
			int num = ((configDataSBSectActorAiTacticInfo.AiTypeParam.Count > 0) ? configDataSBSectActorAiTacticInfo.AiTypeParam.get_Item(0) : 0);
			_0024jDC((int)m_compBasicCtx._0024kbC(), num);
			break;
		}
		default:
			DebugUtility._0024Pdb("BattleActorCompAI.ChangeAiTypeByTactic not support. aiTacticId:{0} type:{1} actorId:{2} charId:{3}", _0024yN, _1, m_compBasicCtx._0024EbC(), m_compBasicCommon._0024QeC());
			break;
		}
	}

	private BattleGrid _0024JAA(IEnumerable<BattleGrid> _1)
	{
		return _0024kAA(_1, (BattleActorBase battleActorBase, BattleActorBase battleActorBase2) =>
		{
			if (battleActorBase == null || battleActorBase2 == null)
			{
				return false;
			}
			return battleActorBase != battleActorBase2 && BattleTeamTypeRelationship._0024gyA(battleActorBase._0024kbC(), battleActorBase2._0024kbC());
		});
	}

	private BattleGrid _0024kAA(IEnumerable<BattleGrid> _1, Func<BattleActorBase, BattleActorBase, bool> _1)
	{
		BattleGrid result = null;
		int num = int.MaxValue;
		foreach (BattleActorChar item in m_env._0024NqC())
		{
			if (item._0024wI() && !BattleTeamTypeRelationship._0024fyA(item) && _1((BattleActorBase)m_owner, item))
			{
				BattleGrid battleGrid = _0024KAA(_1, item._0024WbC(), out var _2);
				if (_2 < num)
				{
					num = _2;
					result = battleGrid;
				}
			}
		}
		return result;
	}

	private BattleGrid _0024KAA(IEnumerable<BattleGrid> _1, BattleGrid _1, out int _1)
	{
		BattleGrid battleGrid = _0024gN._0024WbC();
		_1 = int.MaxValue;
		BattleGrid result = null;
		foreach (BattleGrid item in _1)
		{
			m_compMoveable._0024gEC(item._0024dH());
			m_compMoveable._0024BlC(item._0024dH(), _1._0024dH(), out var _2);
			if (_1 > _2)
			{
				_1 = _2;
				result = item;
			}
		}
		m_compMoveable._0024gEC(battleGrid._0024dH(), _1: false);
		return result;
	}

	private bool _0024lAA(BattleActorBase _1, BattleActorBase _1)
	{
		if (_1 == null || _1 == null)
		{
			return false;
		}
		if (_1 == _1)
		{
			return false;
		}
		return BattleTeamTypeRelationship._0024gyA(_1._0024kbC(), _1._0024kbC());
	}
}
