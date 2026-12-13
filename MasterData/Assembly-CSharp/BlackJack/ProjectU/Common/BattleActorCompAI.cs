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

	private IBattleActorCompGridCtx _0024BN;

	private AIAgent _0024cN;

	protected string m_initBtName;

	protected string m_currentBtName;

	private TeamMemberAIType _0024CN;

	protected FightCmd m_genAIFightCmd;

	private bool _0024dN;

	private bool _0024DN;

	private BattleGrid _0024eN;

	private BattleActorChar _0024EN;

	private BattleActorChar _0024fN;

	private bool _0024FN;

	private bool _0024gN;

	private readonly List<BattleGrid> _0024GN = new List<BattleGrid>();

	private BattleTeamType _0024hN;

	private int _0024HN;

	private int _0024iN;

	private bool _0024IN;

	private int _0024jN;

	private int _0024JN;

	private bool _0024kN;

	private List<BattleActorChar> _0024KN = new List<BattleActorChar>();

	private int _0024lN;

	private readonly List<ActorSkillBase> _0024LN = new List<ActorSkillBase>();

	private readonly List<ActorSkillBase> _0024mN = new List<ActorSkillBase>();

	protected Dictionary<long, SkillCastPreview> m_skillCastPreviews = new Dictionary<long, SkillCastPreview>();

	private static List<SkillCastPreview> _0024MN = new List<SkillCastPreview>();

	private static HashSet<SkillGroup> _0024nN = new HashSet<SkillGroup>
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

	private static List<SkillFuncType> _0024NN = new List<SkillFuncType> { SkillFuncType.SkillFuncType_PurchaseItem };

	protected List<BattleGrid> m_stayableGrids = new List<BattleGrid>();

	protected List<BattleGrid> m_maxCostStayableGrids = new List<BattleGrid>();

	private bool _0024oN;

	protected Dictionary<BattleGrid, int> m_stayableGrid2Costs = new Dictionary<BattleGrid, int>();

	protected List<BattleGrid> m_stayableGridsIngoreCost = new List<BattleGrid>();

	private bool _0024ON;

	protected Dictionary<BattleGrid, int> m_stayableGrid2CostsIngoreCost = new Dictionary<BattleGrid, int>();

	private bool _0024pN;

	private readonly List<ActorSkillBase> _0024PN = new List<ActorSkillBase>();

	private SkillPredictInfo _0024qN;

	private int _0024QN;

	private bool _0024rN;

	private bool _0024RN;

	private bool _0024sN;

	private PredictSkillAIAgent _0024SN;

	public static string PredictBTNameSuffix = "PS";

	private readonly HashSet<int> _0024tN = new HashSet<int>();

	private int _0024TN;

	public BattleActorCompAI(IBattleActorCompOwner _1, string _1)
		: base(_1)
	{
		m_initBtName = _1;
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		m_compBasicCommon = m_owner._0024SGd();
		m_compPathFind = m_owner._0024SsC();
		m_compSkill4Char = m_owner._0024UsC() as IBattleActorCompSkill4Char;
		_0024BN = m_owner._0024ssC();
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		m_owner._0024QsC()._0024rFC(this);
		_0024lrC();
		string text = $"{m_compBasicCommon._0024MIC()}_{m_compBasicCtx._0024AFC()}";
		_0024cN = new AIAgent(text, this);
		m_currentBtName = m_initBtName;
		_0024cN.btsetcurrent(m_currentBtName);
		_0024cZ();
		return true;
	}

	private void _0024cZ()
	{
		_0024pN = m_compSkill4Char._0024fhC().Any((ActorSkillBase actorSkillBase) => actorSkillBase._0024JCA());
		if (_0024pN)
		{
			string text = $"{m_compBasicCommon._0024MIC()}_{m_compBasicCtx._0024AFC()}";
			_0024SN = new PredictSkillAIAgent(text, this);
			_0024SN.btsetcurrent(m_initBtName + PredictBTNameSuffix);
		}
	}

	protected virtual void _0024lrC()
	{
		if (string.IsNullOrEmpty(m_initBtName))
		{
			m_initBtName = BtName.BtName_Default._0024BYA();
		}
	}

	public virtual void _0024YHC()
	{
		try
		{
			(m_compMoveable as BattleActorCompMoveable)._0024AW();
			_0024LrC();
			_0024JaA();
			if (!_0024LaA())
			{
				_0024mrC();
			}
			if (m_genAIFightCmd == null)
			{
				DebugUtility._0024rdb($"AI Exception Cant gen valid fight cmd, actorId:{m_compBasicCtx._0024AFC()}, charId:{m_compBasicCommon._0024MIC()}");
				throw new Exception("AI Exception Cant gen valid fight cmd");
			}
			m_env._0024UDd(m_compBasicCtx._0024FFC(), m_genAIFightCmd);
		}
		catch (Exception ex)
		{
			DebugUtility._0024rdb($"AI Exception Cant gen valid fight cmd, actorId:{m_compBasicCtx._0024AFC()}, charId:{m_compBasicCommon._0024MIC()} ex:{ex}");
			throw new Exception("AI Exception " + ex);
		}
		finally
		{
			foreach (KeyValuePair<long, SkillCastPreview> skillCastPreview in m_skillCastPreviews)
			{
				m_env._0024nfd(skillCastPreview.Value);
			}
		}
	}

	public FightCmd _0024zHC()
	{
		try
		{
			(m_compMoveable as BattleActorCompMoveable)._0024AW();
			_0024LrC();
			_0024JaA();
			if (!_0024LaA())
			{
				_0024mrC();
			}
			if (m_genAIFightCmd == null)
			{
				DebugUtility._0024rdb($"AI Exception Cant gen valid fight cmd, actorId:{m_compBasicCtx._0024AFC()}, charId:{m_compBasicCommon._0024MIC()}");
				throw new Exception("AI Exception Cant gen valid fight cmd");
			}
		}
		catch (Exception ex)
		{
			DebugUtility._0024rdb($"AI Exception Cant gen valid fight cmd, actorId:{m_compBasicCtx._0024AFC()}, charId:{m_compBasicCommon._0024MIC()} ex:{ex}");
			throw new Exception("AI Exception " + ex);
		}
		finally
		{
			foreach (KeyValuePair<long, SkillCastPreview> skillCastPreview in m_skillCastPreviews)
			{
				m_env._0024nfd(skillCastPreview.Value);
			}
		}
		return m_genAIFightCmd;
	}

	public void _0024ZHC(BtName _1)
	{
		string text = ((_1 == BtName.BtName_Null) ? m_initBtName : _1._0024BYA());
		if (!text.Equals(m_currentBtName))
		{
			_0024cN.btsetcurrent(text);
			m_currentBtName = text;
		}
	}

	public bool _0024ciC(GridPosition _1, int _1, int _1)
	{
		return _0024CZ(_1.X, _1.Y, _1, _1);
	}

	public bool _0024biC(int _1, int _1, int _1, int _1)
	{
		return _0024CZ(_1, _1, _1, _1);
	}

	private bool _0024CZ(int _1, int _1, int _1, int _1)
	{
		BattleGrid battleGrid = m_owner._0024qsC()._0024jzc(_1, _1);
		if (battleGrid == null)
		{
			return false;
		}
		if (_1 < 0 || _1 >= 7)
		{
			return false;
		}
		_0024MrC();
		_0024CN = TeamMemberAIType.TeamMemberAIType_Guard;
		_0024eN = battleGrid;
		_0024hN = (BattleTeamType)_1;
		_0024HN = _1;
		return true;
	}

	public void _0024AiC()
	{
		_0024MrC();
		_0024CN = TeamMemberAIType.TeamMemberAIType_Default;
	}

	public bool _0024BiC(int _1, int _1)
	{
		if (_1 < 0 || _1 >= 7)
		{
			return false;
		}
		_0024MrC();
		_0024CN = TeamMemberAIType.TeamMemberAIType_Turret;
		_0024hN = (BattleTeamType)_1;
		_0024HN = _1;
		return true;
	}

	public bool _0024CiC(int _1, bool _1, bool _1, int _1, int _1)
	{
		return _0024dZ(_1, _1, _1, _1, _1, TeamMemberAIType.TeamMemberAIType_Harted);
	}

	public bool _0024diC(int _1, bool _1, bool _1, int _1, int _1)
	{
		return _0024dZ(_1, _1, _1, _1, _1, TeamMemberAIType.TeamMemberAIType_Harted2);
	}

	private bool _0024dZ(int _1, bool _1, bool _1, int _1, int _1, TeamMemberAIType _1)
	{
		if (!(m_env._0024Tdd(_1) is BattleActorChar battleActorChar) || battleActorChar._0024MFC() || battleActorChar._0024ojC())
		{
			return false;
		}
		if (_1 < 0 || _1 >= 7)
		{
			return false;
		}
		_0024MrC();
		_0024CN = _1;
		_0024EN = battleActorChar;
		_0024dN = _1;
		_0024gN = _1;
		_0024hN = (BattleTeamType)_1;
		_0024HN = _1;
		return true;
	}

	public bool _0024DiC(int _1, bool _1, bool _1, int _1, int _1)
	{
		if (!(m_env._0024Tdd(_1) is BattleActorChar battleActorChar) || battleActorChar._0024MFC() || battleActorChar._0024ojC())
		{
			return false;
		}
		if (_1 < 0 || _1 >= 7)
		{
			return false;
		}
		_0024MrC();
		_0024CN = TeamMemberAIType.TeamMemberAIType_Follow;
		_0024fN = battleActorChar;
		_0024FN = _1;
		_0024gN = _1;
		_0024hN = (BattleTeamType)_1;
		_0024HN = _1;
		return true;
	}

	public bool _0024eiC(int _1, bool _1, bool _1, int _1, int _1)
	{
		IEnumerable<BattleGrid> enumerable = m_env._0024Idd(_1);
		if (!enumerable.Any())
		{
			return false;
		}
		if (_1 < 0 || _1 >= 7)
		{
			return false;
		}
		_0024MrC();
		_0024CN = TeamMemberAIType.TeamMemberAIType_Transfer;
		_0024dN = _1;
		_0024gN = _1;
		_0024GN.AddRange(enumerable);
		_0024hN = (BattleTeamType)_1;
		_0024HN = _1;
		return true;
	}

	public bool _0024EiC(int _1, int _1)
	{
		if (_1 < 0 || _1 >= 7)
		{
			return false;
		}
		_0024MrC();
		_0024CN = TeamMemberAIType.TeamMemberAIType_Dependent;
		_0024hN = (BattleTeamType)_1;
		_0024HN = _1;
		return true;
	}

	public void _0024fiC(int _1, bool _1, int _1)
	{
		_0024MrC();
		_0024CN = TeamMemberAIType.TeamMemberAIType_Escape;
		_0024iN = _1;
		_0024IN = _1;
		_0024jN = _1;
	}

	public void _0024FiC(int _1, bool _1, bool _1, bool _1)
	{
		_0024MrC();
		_0024CN = TeamMemberAIType.TeamMemberAIType_PursueAttack;
		_0024JN = _1;
		_0024kN = _1;
		_0024gN = _1;
		_0024DN = _1;
	}

	protected virtual void _0024LrC()
	{
		m_genAIFightCmd = null;
		_0024iZ();
		_0024IZ();
		_0024hZ();
		_0024HZ();
	}

	public void _0024mrC()
	{
		int num = m_env._0024Ged();
		DebugUtility._0024qdb("GenAIFightCmd start actorId={0} lastResult={1}", m_compBasicCtx._0024AFC(), num);
		if (!_0024DZ())
		{
			_0024cN.ResetState();
			for (EBTStatus eBTStatus = EBTStatus.BT_RUNNING; eBTStatus == EBTStatus.BT_RUNNING; eBTStatus = _0024cN.btexec())
			{
				Workspace.Instance._0024mE();
			}
		}
		int num2 = m_env._0024Ged();
		DebugUtility._0024qdb("GenAIFightCmd end actorId={0} lastResult={1} cmd={2}", m_compBasicCtx._0024AFC(), num2, (m_genAIFightCmd != null) ? m_genAIFightCmd.ToString() : " ");
		if (num != num2)
		{
			DebugUtility._0024rdb("GenAIFightCmdError use rand error. actor id:{0} ", m_compBasicCtx._0024AFC());
		}
	}

	protected bool _0024DZ()
	{
		if (!(m_owner is BattleActorChar battleActorChar) || battleActorChar._0024kIC())
		{
			return false;
		}
		ActorSkillNormalAttackBase actorSkillNormalAttackBase = battleActorChar._0024QIC();
		if (actorSkillNormalAttackBase == null || !_0024LN.Contains(actorSkillNormalAttackBase))
		{
			return false;
		}
		foreach (ActorBufBase item in battleActorChar._0024RgC(BufFuncType.BufFuncType_AIMovementLimitToSourceActor))
		{
			BattleActorChar srcActor = item._0024bl();
			if (srcActor == null || srcActor._0024MFC() || srcActor._0024ojC())
			{
				continue;
			}
			if (!BattleTeamTypeRelationship._0024hyA(battleActorChar, srcActor))
			{
				BattleGrid battleGrid = battleActorChar._0024SFC();
				if (actorSkillNormalAttackBase._0024jtC(battleGrid).FindIndex((BattleGridInfo4Select battleGridInfo4Select) => battleGridInfo4Select.m_selectable && Grid2D._0024bfb(battleGridInfo4Select._0024QEd()._0024DH(), srcActor._0024lFC())) >= 0)
				{
					m_genAIFightCmd = FightCmdGenerator._0024HHb(m_compBasicCtx._0024AFC(), battleGrid._0024DH(), actorSkillNormalAttackBase._0024XsC(), srcActor._0024lFC(), Grid2D.Null);
					return true;
				}
			}
			BattleGrid battleGrid2 = _0024eZc(srcActor);
			if (!BattleTeamTypeRelationship._0024hyA(battleActorChar, srcActor))
			{
				if (_0024eZ(actorSkillNormalAttackBase, srcActor, battleGrid2))
				{
					return true;
				}
				foreach (BattleGrid stayableGrid in m_stayableGrids)
				{
					if (stayableGrid != battleGrid2 && _0024eZ(actorSkillNormalAttackBase, srcActor, stayableGrid))
					{
						return true;
					}
				}
			}
			m_genAIFightCmd = FightCmdGenerator._0024iHb(m_compBasicCtx._0024AFC(), battleGrid2._0024DH());
			return true;
		}
		return false;
	}

	private bool _0024eZ(ActorSkillNormalAttackBase _1, BattleActorChar _1, BattleGrid _1)
	{
		List<BattleGridInfo4Select> list = _1._0024jtC(_1);
		int num = list.FindIndex((BattleGridInfo4Select battleGridInfo4Select) => battleGridInfo4Select.m_selectable && _1._0024WI(battleGridInfo4Select._0024QEd()));
		if (num >= 0)
		{
			Grid2D grid2D = list.get_Item(num).m_battleGrid._0024DH();
			m_genAIFightCmd = FightCmdGenerator._0024HHb(m_compBasicCtx._0024AFC(), _1._0024DH(), _1._0024XsC(), grid2D, Grid2D.Null);
			return true;
		}
		return false;
	}

	public BattleGrid _0024tzc()
	{
		return _0024eN;
	}

	public List<BattleActorChar> _0024pzc()
	{
		return m_compBasicCtx._0024GFC()._0024fiA();
	}

	public BattleTeamType _0024qzc()
	{
		return m_compBasicCtx._0024GFC()._0024THA();
	}

	public BattleTeamType _0024Qzc()
	{
		return m_compBasicCtx._0024GFC()._0024UHA();
	}

	public int _0024rzc()
	{
		return m_compBasicCtx._0024GFC()._0024vHA();
	}

	public bool _0024Rzc()
	{
		int num = _0024rzc();
		if (num < 0)
		{
			return false;
		}
		BattleTeamType battleTeamType = _0024Qzc();
		if (battleTeamType == BattleTeamType.Invalid)
		{
			foreach (BattleActorChar item in m_env._0024PUC())
			{
				if (item._0024mgC(num) != null)
				{
					return true;
				}
			}
		}
		else
		{
			foreach (BattleTeamBase item2 in m_env._0024kUC(battleTeamType))
			{
				foreach (BattleActorBase item3 in item2._0024JHA())
				{
					if (item3._0024mgC(num) != null)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public BattleActorChar _0024szc()
	{
		int num = _0024rzc();
		List<BattleActorChar> list = new List<BattleActorChar>();
		BattleTeamType battleTeamType = _0024Qzc();
		if (battleTeamType == BattleTeamType.Invalid)
		{
			foreach (BattleActorChar item in m_env._0024PUC())
			{
				if (num < 0 || item._0024mgC(num) != null)
				{
					list.Add(item);
				}
			}
		}
		else
		{
			foreach (BattleTeamBase item2 in m_env._0024kUC(battleTeamType))
			{
				foreach (BattleActorBase item3 in item2._0024JHA())
				{
					if (num < 0 || item3._0024mgC(num) != null)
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
		return _0024XZ(list);
	}

	public bool _0024Szc()
	{
		return false;
	}

	public BattleGrid _0024bZc(BattleGrid _1)
	{
		BattleGrid battleGrid = _0024Vzc();
		if (_1 == null)
		{
			DebugUtility._0024qdb("Move2DestGrid grid param is null");
			return battleGrid;
		}
		if (battleGrid == _1)
		{
			return battleGrid;
		}
		return _0024MZ(_1._0024DH());
	}

	public BattleGrid _0024cZc()
	{
		List<BattleActorChar> list = _0024zZ();
		if (!list.Any())
		{
			DebugUtility._0024qdb("Move2FriendlyActor cant found any friendly actor");
			return _0024Vzc();
		}
		return _0024nZ(list);
	}

	public int _0024Tzc()
	{
		return _0024jN;
	}

	public bool _0024uzc()
	{
		return m_owner._0024rsC()._0024IFC();
	}

	public bool _0024Uzc()
	{
		return _0024IN;
	}

	private bool _0024EZ()
	{
		if (!(m_owner is BattleActorChar battleActorChar))
		{
			return false;
		}
		BattleTeamBase battleTeamBase = battleActorChar._0024GFC();
		if (battleTeamBase != null && battleTeamBase._0024lHA())
		{
			return false;
		}
		ControllerId controllerId = battleActorChar._0024UJC();
		SBSectHuanShouBattleInstanceInfo sBSectHuanShouBattleInstanceInfo = m_env._0024CyC(controllerId);
		if (sBSectHuanShouBattleInstanceInfo == null)
		{
			return false;
		}
		int huanShouId = sBSectHuanShouBattleInstanceInfo.HuanShouId;
		if (!m_env._0024kzC(controllerId, huanShouId, out var _))
		{
			return false;
		}
		IEnumerable<BattleGrid> enumerable = m_env._0024lzC(controllerId, huanShouId);
		IEnumerable<BattleGrid> enumerable2 = _0024IaA(enumerable);
		if (enumerable2 != null && enumerable2.Any())
		{
			m_genAIFightCmd = FightCmdGenerator._0024JHb(m_compBasicCtx._0024FFC(), huanShouId, enumerable2.First()._0024DH());
			return true;
		}
		return false;
	}

	public void _0024vzc(BattleGrid _1)
	{
		if (!_0024EZ())
		{
			if (_1 == null)
			{
				DebugUtility._0024qdb("GenerateWaitCmd grid param is null");
				_1 = _0024Vzc();
			}
			if (m_genAIFightCmd != null)
			{
				DebugUtility._0024rdb("GenerateWaitCmd Is Already Generate Fight Command");
			}
			else
			{
				m_genAIFightCmd = FightCmdGenerator._0024iHb(m_compBasicCtx._0024AFC(), _1._0024DH());
			}
		}
	}

	public BattleGrid _0024Vzc()
	{
		return _0024BN._0024SFC();
	}

	public BattleActorChar _0024wzc()
	{
		if (_0024EN == null || _0024EN._0024MFC() || _0024EN._0024ojC())
		{
			return null;
		}
		return _0024EN;
	}

	public bool _0024Wzc()
	{
		return _0024gN;
	}

	public bool _0024xzc()
	{
		if (_0024iN == -1)
		{
			return true;
		}
		BattleTeamType battleTeamType = m_compBasicCtx._0024gFC();
		BattleGrid battleGrid = _0024Vzc();
		foreach (BattleActorChar item in m_env._0024qUC())
		{
			if (item._0024wI() && !BattleTeamTypeRelationship._0024GyA(item) && !BattleTeamTypeRelationship._0024HyA(item._0024GFC()._0024hHA(), battleTeamType) && battleGrid._0024Cf(item._0024SFC()) <= _0024iN)
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024yzc()
	{
		return _0024FN;
	}

	public bool _0024Yzc()
	{
		return _0024DN;
	}

	public bool _0024zzc()
	{
		return _0024gN;
	}

	public BattleGrid _0024dZc(List<BattleGrid> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("Move2DestZone zoneGrids param is null or empty");
			return _0024Vzc();
		}
		if (_0024GN.Contains(_0024BN._0024SFC()))
		{
			return _0024Vzc();
		}
		_0024WaA();
		_0024xaA();
		BattleGrid battleGrid = _0024NZ(_1) ?? _0024oZ(_1);
		if (battleGrid == null)
		{
			DebugUtility._0024Qdb("Move2DestZone Cant find Grid in ZoneGrids");
			return _0024Vzc();
		}
		return _0024MZ(battleGrid._0024DH());
	}

	public bool _0024Zzc()
	{
		return _0024dN;
	}

	public bool _0024aZc()
	{
		return _0024gN;
	}

	public bool _0024AZc()
	{
		return _0024gN;
	}

	public BattleActorChar _0024Xzc()
	{
		if (_0024fN == null || _0024fN._0024MFC() || _0024fN._0024ojC())
		{
			return null;
		}
		return _0024fN;
	}

	public BattleGrid _0024eZc(BattleActorChar _1)
	{
		if (_1 == null || _1._0024MFC() || _1._0024ojC())
		{
			DebugUtility._0024qdb("Move2DestActor actor cant selected");
			return _0024Vzc();
		}
		return _0024MZ(_1._0024lFC());
	}

	public List<BattleGrid> _0024EZc()
	{
		return _0024GN;
	}

	public BattleActorChar _0024FZc()
	{
		int num = m_compBasicCtx._0024GFC()._0024ZHA();
		if (!(m_env._0024Tdd(num) is BattleActorChar battleActorChar) || battleActorChar._0024MFC() || battleActorChar._0024ojC())
		{
			return null;
		}
		return battleActorChar;
	}

	public bool _0024KZc()
	{
		foreach (BattleActorBase item in m_compBasicCtx._0024GFC()._0024JHA())
		{
			if (item is BattleActorChar battleActorChar && battleActorChar._0024gjC().Any((BattleGridInfo4Select battleGridInfo4Select) => battleGridInfo4Select.m_selectable))
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024ozc(ref ActorSkillBase _1)
	{
		if (_0024uzc())
		{
			return _0024Ozc(ref _1);
		}
		if (_0024lN >= _0024LN.Count)
		{
			return false;
		}
		_1 = _0024LN.get_Item(_0024lN++);
		return true;
	}

	public bool _0024Ozc(ref ActorSkillBase _1)
	{
		if (_0024lN >= _0024mN.Count)
		{
			return false;
		}
		_1 = _0024mN.get_Item(_0024lN++);
		return true;
	}

	public BattleGrid _0024CZc()
	{
		List<BattleActorChar> list = _0024aaA();
		if (!list.Any())
		{
			DebugUtility._0024qdb("Move2EnemyActor cant found any enemy actor");
			return _0024Vzc();
		}
		list.RemoveAll((BattleActorChar battleActorChar) => !m_compBasicCtx._0024GFC()._0024HiA(battleActorChar._0024FFC()));
		if (!list.Any())
		{
			return _0024Vzc();
		}
		return _0024nZ(list);
	}

	public BattleGrid _0024BZc()
	{
		List<BattleActorChar> list = _0024AaA(m_compBasicCtx._0024FFC());
		if (!list.Any())
		{
			DebugUtility._0024qdb("Move2TeammateActor cant found any teammate actor");
			return _0024Vzc();
		}
		return _0024nZ(list);
	}

	public BattleGrid _0024DZc()
	{
		IEnumerable<BattleGrid> enumerable = m_compMoveable._0024vpC();
		IEnumerable<BattleGrid> enumerable2 = _0024haA(enumerable);
		return _0024iaA(enumerable2).FirstOrDefault();
	}

	public bool _0024PaC(List<SkillCastPreview> _1)
	{
		if (_0024EZ())
		{
			return true;
		}
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("GenerateSkillCastCmd skillCastPreviews param is null or empty");
			return false;
		}
		SkillCastPreview skillCastPreview = _1.First();
		ActorSkillBase actorSkillBase = m_compSkill4Char._0024thC(skillCastPreview.m_skillId);
		if (actorSkillBase == null)
		{
			DebugUtility._0024qdb("GenerateSkillCastCmd skill is null");
			return false;
		}
		if (actorSkillBase._0024JCA())
		{
			return _0024raC(_1);
		}
		return _0024fZ(_1);
	}

	public bool _0024fZ(List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("GenerateSkillCastCmd skillCastPreviews param is null or empty");
			return false;
		}
		SkillCastPreview skillCastPreview = _1.First();
		if (!m_skillCastPreviews.ContainsKey(skillCastPreview.m_key))
		{
			DebugUtility._0024qdb("GenerateSkillCastCmd skillCastPreviews first element invalid");
			return false;
		}
		ActorSkillBase actorSkillBase = m_compSkill4Char._0024thC(_1.First().m_skillId);
		if (actorSkillBase == null)
		{
			DebugUtility._0024qdb("GenerateSkillCastCmd skill is null");
			return false;
		}
		if (m_genAIFightCmd != null)
		{
			DebugUtility._0024rdb("GenerateSkillCastCmd Is Already Generate Fight Command");
			return false;
		}
		BattleActorChar battleActorChar = actorSkillBase._0024ysC() as BattleActorChar;
		Grid2D grid2D = ((skillCastPreview.m_selectGrid2 != null) ? skillCastPreview.m_selectGrid2._0024DH() : Grid2D.Null);
		if (battleActorChar != null && battleActorChar._0024kIC())
		{
			m_genAIFightCmd = FightCmdGenerator._0024jHb(battleActorChar._0024AFC(), skillCastPreview.m_skillId, skillCastPreview.m_selectGrid._0024DH(), grid2D);
		}
		else
		{
			m_genAIFightCmd = FightCmdGenerator._0024HHb(m_compBasicCtx._0024AFC(), skillCastPreview.m_stayGrid._0024DH(), skillCastPreview.m_skillId, skillCastPreview.m_selectGrid._0024DH(), grid2D);
		}
		return true;
	}

	public bool _0024jZc()
	{
		BattleTeamType battleTeamType = m_compBasicCtx._0024gFC();
		foreach (BattleActorChar item in m_env._0024qUC())
		{
			if (item._0024wI() && !BattleTeamTypeRelationship._0024GyA(item) && !BattleTeamTypeRelationship._0024HyA(item._0024GFC()._0024hHA(), battleTeamType))
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024JZc()
	{
		int num = m_compBasicCtx._0024FFC();
		foreach (BattleActorChar item in m_env._0024qUC())
		{
			if (item != m_owner && !BattleTeamTypeRelationship._0024GyA(item) && num == item._0024FFC())
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024kZc()
	{
		BattleTeamType battleTeamType = m_compBasicCtx._0024gFC();
		foreach (BattleActorChar item in m_env._0024qUC())
		{
			if (item != m_owner && !BattleTeamTypeRelationship._0024GyA(item) && BattleTeamTypeRelationship._0024HyA(item._0024GFC()._0024hHA(), battleTeamType))
			{
				return true;
			}
		}
		return false;
	}

	public List<BattleGrid> _0024gZc()
	{
		return m_compBasicCtx._0024GFC()._0024aiA();
	}

	public int _0024GZc()
	{
		return m_compBasicCtx._0024GFC()._0024uHA();
	}

	public List<BattleActorChar> _0024hZc()
	{
		HashSet<BattleTeamType> hashSet = m_compBasicCtx._0024GFC()._0024CiA();
		if (!hashSet.Any())
		{
			return EnumerableEmptyRefs.EmptyActorChars;
		}
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in m_env._0024qUC())
		{
			if (item._0024wI() && !BattleTeamTypeRelationship._0024GyA(item) && hashSet.Contains(item._0024gFC()))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public BattleActorChar _0024HZc()
	{
		List<BattleActorChar> list = _0024aaA();
		return _0024XZ(list);
	}

	public BattleActorChar _0024iZc()
	{
		List<BattleActorChar> list = _0024zZ();
		return _0024XZ(list);
	}

	public BattleActorChar _0024IZc(BattleTeamType _1)
	{
		List<BattleActorChar> list = _0024baA(_1);
		return _0024XZ(list);
	}

	public bool _0024fZc(ActorSkillBase _1, BattleGrid _1, BattleActorChar _1, List<BattleActorChar> _1, ref List<SkillCastPreview> _1)
	{
		if (_0024uzc())
		{
			if (!_0024mN.Contains(_1))
			{
				DebugUtility._0024qdb("CanCastSkill Extra skill is invalid");
				return false;
			}
		}
		else if (!_0024LN.Contains(_1))
		{
			DebugUtility._0024qdb("CanCastSkill Normal skill is invalid");
			return false;
		}
		if (_1 != null && _1 != null && _1.Count != 0)
		{
			DebugUtility._0024qdb("CanCastSkill Actor And Actors is mutex");
			return false;
		}
		_0024XaA(_1);
		List<SkillCastPreview> list = _0024eAA(_1._0024XsC(), _1);
		if (_1 != null)
		{
			list = _0024caA(list, _1);
		}
		if (_1 != null && _1.Count != 0 && _1._0024dCA())
		{
			list = _0024CaA(list, _1);
		}
		if (list == null || list.Count == 0)
		{
			return false;
		}
		_1 = list;
		return true;
	}

	public BattleGrid _0024Kzc()
	{
		_0024WaA();
		int count = m_maxCostStayableGrids.Count;
		switch (count)
		{
		case 0:
			return _0024Vzc();
		case 1:
			return m_maxCostStayableGrids.First();
		default:
		{
			int index = m_env._0024Ged() % count;
			return m_maxCostStayableGrids.get_Item(index);
		}
		}
	}

	public BattleActorChar _0024lzc(List<BattleActorChar> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FindNearestActor actors param is null or empty");
			return null;
		}
		return _0024XZ(_1);
	}

	public void _0024Lzc()
	{
		m_compBasicCtx._0024GFC()._0024hiA();
	}

	public void _0024mzc()
	{
		if (_0024CN == TeamMemberAIType.TeamMemberAIType_PursueAttack)
		{
			_0024FZ();
		}
	}

	public List<BattleActorChar> _0024Pzc()
	{
		return _0024KN;
	}

	private void _0024FZ()
	{
		_0024KN.Clear();
		foreach (BattleActorChar item in _0024aaA())
		{
			if (item._0024mgC(_0024JN) == null)
			{
				if (_0024kN)
				{
					_0024KN.Add(item);
				}
			}
			else if (!_0024kN)
			{
				_0024KN.Add(item);
			}
		}
	}

	public BattleGrid _0024Mzc()
	{
		List<BattleActorChar> list = _0024aaA();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (BattleActorChar item in list)
		{
			foreach (BattleGrid item2 in from battleGridInfo4Select in item._0024rIC(item._0024SFC()._0024DH())
				select battleGridInfo4Select.m_battleGrid)
			{
				int key = item2._0024DH()._0024yEb();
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
			dictionary.TryGetValue(stayableGrid._0024DH()._0024yEb(), out value2);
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
		List<BattleActorChar> list3 = _0024PZ(list);
		IEnumerable<BattleGrid> source = _0024rZ(list2, list3);
		if (!source.Any())
		{
			return _0024Vzc();
		}
		return source.First();
	}

	public int _0024nzc()
	{
		return _0024HN;
	}

	public BattleTeamType _0024Nzc()
	{
		return _0024hN;
	}

	public TeamAIType _0024OaC()
	{
		return m_compBasicCtx._0024GFC()._0024qHA();
	}

	public TeamMemberAIType _0024paC()
	{
		return _0024CN;
	}

	public void _0024LZc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByHealthPercentHighest skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024xZ(_0024BAA(_1), (BattleActorChar battleActorChar) => battleActorChar.GetHpPercent());
		_1 = _0024daA(_1, list);
	}

	public void _0024mZc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByEffectableActorsExistsDebuffCountMax skillCastPreviews param is null or empty");
			return;
		}
		Func<BattleActorChar, bool> func = (BattleActorChar battleActorChar) => battleActorChar._0024bhC(BufCategory.BufCategory_Weak);
		_1 = _0024GaA(_1, func);
	}

	public void _0024MZc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByEffectableActorsExistsBuffCountMax skillCastPreviews param is null or empty");
			return;
		}
		Func<BattleActorChar, bool> func = (BattleActorChar battleActorChar) => battleActorChar._0024bhC(BufCategory.BufCategory_Enhance);
		_1 = _0024GaA(_1, func);
	}

	public void _0024nZc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByEffectableActorsCountMax skillCastPreviews param is null or empty");
		}
		else
		{
			_1 = _0024GaA(_1);
		}
	}

	public void _0024NZc(int _1, ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByEffectableActorsHealthPercentLessThanCountMax skillCastPreviews param is null or empty");
			return;
		}
		_1 = _0024GaA(_1, (BattleActorChar battleActorChar) => battleActorChar.GetHpPercent() < _1);
	}

	public void _0024oZc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByEffectableActorsHealthPercentLessThanCountMax skillCastPreviews param is null or empty");
			return;
		}
		BattleActorChar owner = m_owner as BattleActorChar;
		_1 = _0024GaA(_1, (BattleActorChar battleActorChar) => battleActorChar != owner);
	}

	public void _0024OZc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByEffectableActorsCountMin skillCastPreviews param is null or empty");
		}
		else
		{
			_1 = _0024gaA(_1);
		}
	}

	public void _0024pZc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByActorArmorLowest skillCastPreviews param is null or empty");
			return;
		}
		ActorSkillBase actorSkillBase = m_compSkill4Char._0024thC(_1.First().m_skillId);
		if (actorSkillBase == null)
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByActorArmorLowest skill is null");
		}
		else if (actorSkillBase._0024qCA(SkillGroup.SkillGroup_Magic))
		{
			List<BattleActorChar> list = _0024WZ(_0024bAA(_1), (BattleActorChar battleActorChar) => (int)(long)battleActorChar._0024TfC());
			_1 = _0024CaA(_1, list);
		}
		else if (actorSkillBase._0024qCA(SkillGroup.SkillGroup_Physic))
		{
			List<BattleActorChar> list2 = _0024WZ(_0024bAA(_1), (BattleActorChar battleActorChar) => (int)(long)battleActorChar._0024SfC());
			_1 = _0024CaA(_1, list2);
		}
	}

	public void _0024PZc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByArmorHighestActor skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024xZ(_0024bAA(_1), (BattleActorChar battleActorChar) => Math.Max((int)(long)battleActorChar._0024SfC(), (int)(long)battleActorChar._0024TfC()));
		_1 = _0024CaA(_1, list);
	}

	public void _0024qZc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByActorAttackHighest skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024xZ(_0024bAA(_1), (BattleActorChar battleActorChar) => Math.Max((int)(long)battleActorChar.GetSpirit(), (int)(long)battleActorChar.GetAttack()));
		_1 = _0024CaA(_1, list);
	}

	public void _0024QZc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByActorAttackHighest skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024xZ(_0024bAA(_1), (BattleActorChar battleActorChar) => (int)(long)battleActorChar.GetAttack());
		_1 = _0024CaA(_1, list);
	}

	public void _0024rZc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByActorAttackHighest skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024xZ(_0024bAA(_1), (BattleActorChar battleActorChar) => (int)(long)battleActorChar.GetSpirit());
		_1 = _0024CaA(_1, list);
	}

	public void _0024RZc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByActorDistanceShortest skillCastPreviews param is null or empty");
		}
		else if (!_1.All((SkillCastPreview skillCastPreview) => skillCastPreview.m_isSelectSelfAsTarget))
		{
			List<BattleActorChar> list = _0024BAA(_1);
			List<BattleActorChar> list2 = _0024PZ(list);
			_1 = _0024daA(_1, list2);
		}
	}

	public void _0024sZc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByActorDistanceLongest skillCastPreviews param is null or empty");
		}
		else if (!_1.All((SkillCastPreview skillCastPreview) => skillCastPreview.m_isSelectSelfAsTarget))
		{
			List<BattleActorChar> list = _0024BAA(_1);
			List<BattleActorChar> list2 = _0024OZ(list);
			_1 = _0024daA(_1, list2);
		}
	}

	public void _0024SZc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByActorDebuffCountMax skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024xZ(_0024bAA(_1), (BattleActorChar battleActorChar) => battleActorChar._0024BhC(BufCategory.BufCategory_Weak));
		_1 = _0024CaA(_1, list);
	}

	public void _0024tZc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByActorBuffCountMax skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024xZ(_0024bAA(_1), (BattleActorChar battleActorChar) => battleActorChar._0024BhC(BufCategory.BufCategory_Enhance));
		_1 = _0024CaA(_1, list);
	}

	public void _0024TZc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByRestraint skillCastPreviews param is null or empty");
			return;
		}
		ActorSkillBase actorSkillBase = m_compSkill4Char._0024thC(_1.First().m_skillId);
		if (actorSkillBase == null)
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByRestraint skill is null");
			return;
		}
		List<BattleActorChar> list = _0024uZ(_0024BAA(_1), actorSkillBase);
		if (list.Any())
		{
			_1 = _0024daA(_1, list);
		}
	}

	public void _0024uZc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByActorHpValueMin skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024WZ(_0024BAA(_1), (BattleActorChar battleActorChar) => battleActorChar._0024zFC());
		_1 = _0024daA(_1, list);
	}

	public void _0024UZc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByActorHpValueMax skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024xZ(_0024BAA(_1), (BattleActorChar battleActorChar) => battleActorChar._0024zFC());
		_1 = _0024daA(_1, list);
	}

	public void _0024yZc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsBySpecialRestraint skillCastPreviews param is null or empty");
			return;
		}
		ActorSkillBase actorSkillBase = m_compSkill4Char._0024thC(_1.First().m_skillId);
		if (actorSkillBase == null)
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsBySpecialRestraint skill is null");
		}
		else
		{
			if (actorSkillBase._0024SCA() != AITargetFlag.AITargetFlag_AttackFly && !m_owner._0024TsC()._0024AhC(BufCategory.BufCategory_AIAttackFly))
			{
				return;
			}
			List<BattleActorChar> list = _0024BAA(_1);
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
				_1 = _0024daA(_1, list2);
			}
		}
	}

	public void _0024daC(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByNonFightBack skillCastPreviews param is null or empty");
			return;
		}
		List<SkillCastPreview> list = null;
		foreach (SkillCastPreview item in _1)
		{
			if (!item._0024MbA())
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

	public void _0024DaC(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByNonActorRestraint skillCastPreviews param is null or empty");
			return;
		}
		ActorSkillBase actorSkillBase = m_compSkill4Char._0024thC(_1.First().m_skillId);
		if (actorSkillBase == null)
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByNonActorRestraint skill is null");
			return;
		}
		List<BattleActorChar> list = _0024UZ(_0024BAA(_1), actorSkillBase);
		if (list.Any())
		{
			_1 = _0024daA(_1, list);
		}
	}

	public int _0024eaC()
	{
		return m_owner._0024tsC().GetHpPercent();
	}

	public int _0024EaC(ActorSkillBase _1)
	{
		if (_1 == null)
		{
			DebugUtility._0024qdb("GetSkillId skill is null");
			return 0;
		}
		return _1._0024XsC();
	}

	public AITargetFlag _0024faC(ActorSkillBase _1)
	{
		if (_1 == null)
		{
			DebugUtility._0024qdb("GetSkillAITargetFlag skill is null");
			return AITargetFlag.AITargetFlag_None;
		}
		return _1._0024SCA();
	}

	public bool _0024FaC(bool _1, ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByKillActor skillCastPreviews param is null or empty");
			return false;
		}
		ActorSkillBase actorSkillBase = m_compSkill4Char._0024thC(_1.First().m_skillId);
		if (actorSkillBase == null)
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByKillActor skill is null");
			return false;
		}
		if (!(actorSkillBase is ActorSkillNormalAttackBase actorSkillNormalAttackBase))
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByKillActor skill is not ActorSkillNormalAttackBase");
			return false;
		}
		List<BattleActorChar> list = _0024BAA(_1);
		List<BattleActorChar> list2 = new List<BattleActorChar>();
		foreach (BattleActorChar item in list)
		{
			actorSkillNormalAttackBase._0024mhA(item, out var _2, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _);
			if (item.GetCurrHp() + item._0024XjC() <= _2 && !list2.Contains(item))
			{
				list2.Add(item);
			}
		}
		if (!list2.Any())
		{
			return _1;
		}
		_1 = _0024daA(_1, list2);
		return true;
	}

	public void _0024vZc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByExceptSelf skillCastPreviews param is null or empty");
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

	public void _0024VZc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsBySelectGridNearestThenNearestEnemyActor skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024aaA();
		if (list.Any())
		{
			IEnumerable<BattleGrid> enumerable = _0024lZ(_1);
			List<BattleActorChar> list2 = _0024PZ(list);
			enumerable = _0024QZ(enumerable, list2);
			_1 = _0024FaA(_1, enumerable);
			_1 = _0024faA(_1);
		}
		else
		{
			_1 = _0024eaA(_1);
		}
	}

	public bool _0024wZc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsBySelectGridMostEnemyNearestFriendlyActor skillCastPreviews params is null or empty");
			return false;
		}
		if (!_0024aaA().Any())
		{
			return false;
		}
		IEnumerable<BattleGrid> enumerable = _0024lZ(_1);
		UTuple<IEnumerable<BattleGrid>, int> uTuple = _0024HaA(enumerable);
		if (uTuple.Item2 <= 0)
		{
			return false;
		}
		enumerable = uTuple.Item1;
		List<BattleActorChar> list = _0024zZ();
		if (list.Any())
		{
			enumerable = _0024QZ(enumerable, list);
		}
		_1 = _0024FaA(_1, enumerable);
		return true;
	}

	public bool _0024WZc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsBySelectGridMostEnemyNearestFriendlyActor skillCastPreviews params is null or empty");
			return false;
		}
		if (!_0024ZZ().Any())
		{
			return false;
		}
		IEnumerable<BattleGrid> enumerable = _0024lZ(_1);
		enumerable = _0024haA(enumerable);
		List<BattleActorChar> list = _0024aaA();
		if (list.Any())
		{
			enumerable = _0024QZ(enumerable, list);
		}
		_1 = _0024FaA(_1, enumerable);
		return true;
	}

	public void _0024xZc(List<CareerType> _1, ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByCareerTypes careerTypes params is null or empty");
			return;
		}
		foreach (CareerType item in _1)
		{
			List<SkillCastPreview> list = new List<SkillCastPreview>();
			foreach (SkillCastPreview item2 in _1)
			{
				if (!item2.m_isSelectSelfAsTarget)
				{
					BattleActorChar battleActorChar = item2.m_selectGrid._0024JH();
					if (battleActorChar != null && battleActorChar._0024eFC() == item)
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

	public string _0024XZc()
	{
		return m_currentBtName;
	}

	public void _0024YZc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByStayGridMostFriendly skillCastPreviews params is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024zZ();
		if (list.Any())
		{
			IEnumerable<BattleGrid> enumerable = _0024kZ(_1);
			IList<BattleActorChar> source = _0024mZ(_1);
			if (Enumerable.Count(source) == 1 && source.First() == m_owner)
			{
				List<BattleActorChar> list2 = _0024PZ(list);
				enumerable = _0024QZ(enumerable, list2);
			}
			else
			{
				enumerable = _0024haA(enumerable);
				enumerable = _0024iaA(enumerable);
			}
			_1 = _0024DaA(_1, enumerable);
			_1 = _0024faA(_1);
		}
		else
		{
			List<BattleActorChar> list3 = _0024aaA();
			if (list3.Any())
			{
				List<BattleActorChar> list4 = _0024PZ(list3);
				IEnumerable<BattleGrid> enumerable2 = _0024kZ(_1);
				enumerable2 = _0024QZ(enumerable2, list4);
				_1 = _0024DaA(_1, enumerable2);
				_1 = _0024faA(_1);
			}
			else
			{
				_1 = _0024eaA(_1);
			}
		}
	}

	public void _0024zZc(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByStayGridMostFriendly skillCastPreviews params is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024zZ();
		if (list.Any())
		{
			IEnumerable<BattleGrid> enumerable = _0024kZ(_1);
			IList<BattleActorChar> source = _0024mZ(_1);
			if (Enumerable.Count(source) == 1 && source.First() == m_owner)
			{
				List<BattleActorChar> list2 = _0024PZ(list);
				enumerable = _0024QZ(enumerable, list2);
			}
			else
			{
				enumerable = _0024haA(enumerable);
				List<BattleActorChar> list3 = _0024PZ(list);
				enumerable = _0024QZ(enumerable, list3);
			}
			_1 = _0024DaA(_1, enumerable);
			_1 = _0024faA(_1);
		}
		else
		{
			List<BattleActorChar> list4 = _0024aaA();
			if (list4.Any())
			{
				List<BattleActorChar> list5 = _0024PZ(list4);
				IEnumerable<BattleGrid> enumerable2 = _0024kZ(_1);
				enumerable2 = _0024QZ(enumerable2, list5);
				_1 = _0024DaA(_1, enumerable2);
				_1 = _0024faA(_1);
			}
			else
			{
				_1 = _0024eaA(_1);
			}
		}
	}

	public void _0024ZZc(int _1, ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByStayGridMostFriendly skillCastPreviews params is null or empty");
			return;
		}
		IEnumerable<BattleGrid> enumerable = _0024KZ(_1, (BattleGrid battleGrid) => battleGrid._0024oH() != null && battleGrid._0024oH().FacilitieId == _1);
		if (enumerable.Any())
		{
			_1 = _0024DaA(_1, enumerable);
		}
	}

	public void _0024aaC(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByStayGridMoveGridCountMax skillCastPreviews params is null or empty");
		}
		else if (_0024aaA().Any())
		{
			IEnumerable<BattleGrid> enumerable = _0024kZ(_1);
			enumerable = _0024RZ(enumerable);
			_1 = _0024DaA(_1, enumerable);
			_1 = _0024faA(_1);
		}
		else
		{
			_1 = _0024eaA(_1);
		}
	}

	public void _0024AaC(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByStayGridNearestTheNearestEnemyActor skillCastPreviews params is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024aaA();
		if (list.Any())
		{
			List<BattleActorChar> list2 = _0024PZ(list);
			IEnumerable<BattleGrid> enumerable = _0024kZ(_1);
			enumerable = _0024QZ(enumerable, list2);
			_1 = _0024DaA(_1, enumerable);
			_1 = _0024faA(_1);
		}
		else
		{
			_1 = _0024eaA(_1);
		}
	}

	public void _0024baC(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByStayGridNearestTheNearestEnemyActor skillCastPreviews params is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024AaA(m_compBasicCtx._0024FFC());
		if (list.Any())
		{
			IEnumerable<BattleGrid> enumerable = _0024kZ(_1);
			enumerable = _0024QZ(enumerable, list);
			_1 = _0024DaA(_1, enumerable);
			_1 = _0024faA(_1);
		}
		else
		{
			_0024BaC(ref _1);
		}
	}

	public void _0024BaC(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByStayGridNearestThenNearestFriendlyActor skillCastPreviews params is null or empty");
			return;
		}
		IEnumerable<BattleGrid> enumerable = _0024kZ(_1);
		List<BattleActorChar> list = _0024zZ();
		if (list.Any())
		{
			enumerable = _0024QZ(enumerable, list);
			_1 = _0024DaA(_1, enumerable);
			_1 = _0024faA(_1);
			return;
		}
		List<BattleActorChar> list2 = _0024aaA();
		if (list2.Any())
		{
			enumerable = _0024QZ(enumerable, list2);
			_1 = _0024DaA(_1, enumerable);
			_1 = _0024faA(_1);
		}
		else
		{
			_1 = _0024eaA(_1);
		}
	}

	public void _0024caC(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByStayGridFarthestNormalAttack2EnemyActor skillCastPreviews params is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024aaA();
		if (list.Any())
		{
			IEnumerable<BattleGrid> enumerable = _0024kZ(_1);
			IEnumerable<BattleGrid> enumerable2 = _0024gZ(enumerable);
			enumerable = ((!enumerable2.Any()) ? _0024QZ(enumerable, list) : enumerable2);
			_1 = _0024DaA(_1, enumerable);
			_1 = _0024faA(_1);
		}
		else
		{
			_1 = _0024eaA(_1);
		}
	}

	private IEnumerable<BattleGrid> _0024gZ(IEnumerable<BattleGrid> _1)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		int num = int.MinValue;
		foreach (BattleGrid item in _1)
		{
			foreach (BattleGrid item2 in from battleGridInfo4Select in m_compSkill4Char._0024rIC(item._0024DH())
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

	public void _0024CaC(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByStayGridFarthestTheNearestEnemyActor skillCastPreviews params is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024aaA();
		if (list.Any())
		{
			IEnumerable<BattleGrid> enumerable = _0024kZ(_1);
			List<BattleActorChar> list2 = _0024PZ(list);
			enumerable = _0024rZ(enumerable, list2);
			_1 = _0024DaA(_1, enumerable);
			_1 = _0024faA(_1);
		}
		else
		{
			_1 = _0024eaA(_1);
		}
	}

	public void _0024gaC(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByActorHealthPercentLowest skillCastPreviews param is null or empty");
			return;
		}
		List<BattleActorChar> list = _0024WZ(_0024BAA(_1), (BattleActorChar battleActorChar) => battleActorChar.GetHpPercent());
		_1 = _0024daA(_1, list);
	}

	public bool _0024GaC(bool _1, ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByActorExistsCoolDownSkill skillCastPreviews param is null or empty");
			return false;
		}
		IEnumerable<BattleActorChar> enumerable = _0024bAA(_1);
		IEnumerable<BattleActorChar> enumerable2 = _0024vZ(enumerable);
		if (enumerable2 == null)
		{
			return _1;
		}
		_1 = _0024CaA(_1, enumerable2);
		return true;
	}

	public bool _0024haC(bool _1, ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByActorExistsDebuff skillCastPreviews param is null or empty");
			return false;
		}
		IEnumerable<BattleActorChar> enumerable = _0024bAA(_1);
		IEnumerable<BattleActorChar> enumerable2 = _0024VZ(enumerable);
		if (enumerable2 == null)
		{
			return _1;
		}
		_1 = _0024CaA(_1, enumerable2);
		return true;
	}

	public bool _0024HaC(bool _1, ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByActorExistsBuff skillCastPreviews param is null or empty");
			return false;
		}
		IEnumerable<BattleActorChar> enumerable = _0024bAA(_1);
		IEnumerable<BattleActorChar> enumerable2 = _0024wZ(enumerable);
		if (enumerable2 == null)
		{
			return _1;
		}
		_1 = _0024CaA(_1, enumerable2);
		return true;
	}

	public bool _0024iaC(int _1, bool _1, ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByEffectableActorCountGreaterThan skillCastPreviews param is null or empty");
			return false;
		}
		List<SkillCastPreview> list = _0024YZ(_1, _1);
		if (!list.Any())
		{
			return _1;
		}
		_1 = list;
		return true;
	}

	public bool _0024IaC(int _1, bool _1, ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByEffectableActorExistSkillInCDCountGreaterThan skillCastPreviews param is null or empty");
			return false;
		}
		Func<BattleActorChar, bool> func = (BattleActorChar battleActorChar) => battleActorChar._0024VHC();
		if (!_0024YZ(_1, _1, func).Any())
		{
			return _1;
		}
		return true;
	}

	public bool _0024jaC(int _1, bool _1, ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByEffectableActorExistDebuffCountGreaterThan skillCastPreviews param is null or empty");
			return false;
		}
		Func<BattleActorChar, bool> func = (BattleActorChar battleActorChar) => battleActorChar._0024BhC(BufCategory.BufCategory_Weak) >= _1;
		List<SkillCastPreview> list = _0024YZ(_1, _1, func);
		if (!list.Any())
		{
			return _1;
		}
		_1 = list;
		return true;
	}

	public bool _0024JaC(int _1, bool _1, ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByEffectableActorExistBuffCountGreaterThan skillCastPreviews param is null or empty");
			return false;
		}
		Func<BattleActorChar, bool> func = (BattleActorChar battleActorChar) => battleActorChar._0024BhC(BufCategory.BufCategory_Enhance) >= _1;
		List<SkillCastPreview> list = _0024YZ(_1, _1, func);
		if (!list.Any())
		{
			return _1;
		}
		_1 = list;
		return true;
	}

	public bool _0024kaC(bool _1, int _1, ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByEffectableActorsCountLess skillCastPreviews param is null or empty");
			return false;
		}
		List<SkillCastPreview> list = _0024yZ(_1, _1);
		if (!list.Any())
		{
			return _1;
		}
		_1 = list;
		return true;
	}

	public bool _0024KaC(ActorSkillBase _1, SkillGroup _1)
	{
		if (_1 == null)
		{
			DebugUtility._0024qdb("IsSkillGroup skill params is null");
			return false;
		}
		return _1._0024qCA(_1);
	}

	public bool _0024laC(int _1, int _1, bool _1, ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByEffectableActorHealthPercentLessThanCountGreaterThan skillCastPreviews param is null or empty");
			return false;
		}
		Func<BattleActorChar, bool> func = (BattleActorChar battleActorChar) => battleActorChar.GetHpPercent() <= _1;
		List<SkillCastPreview> list = _0024YZ(_1, _1, func);
		if (!list.Any())
		{
			return _1;
		}
		_1 = list;
		return true;
	}

	public bool _0024LaC(int _1, bool _1, ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByActorHealthPercentLess param skillCastPreviews is null or empty");
			return false;
		}
		IEnumerable<BattleActorChar> enumerable = _0024bAA(_1);
		IEnumerable<BattleActorChar> enumerable2 = _0024tZ(enumerable, _1);
		if (!enumerable2.Any())
		{
			return _1;
		}
		_1 = _0024CaA(_1, enumerable2);
		return true;
	}

	public bool _0024maC(int _1, bool _1, ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountGreaterThan param skillCastPreviews is null or empty");
			return false;
		}
		IEnumerable<BattleActorChar> actors = _0024jaA();
		if (!actors.Any())
		{
			return _1;
		}
		Func<BattleActorChar, bool> func = (BattleActorChar value) => actors.Contains(value);
		List<SkillCastPreview> list = _0024YZ(_1, _1, func);
		if (!list.Any())
		{
			return _1;
		}
		_1 = list;
		return true;
	}

	public bool _0024MaC(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountMax param skillCastPreviews is null or empty");
			return false;
		}
		IEnumerable<BattleActorChar> actors = _0024jaA();
		if (!actors.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountMax actors is empty");
			return false;
		}
		Func<BattleActorChar, bool> func = (BattleActorChar value) => actors.Contains(value);
		_1 = _0024GaA(_1, func);
		return true;
	}

	public void _0024naC(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsNotSelf skillCastPreviews param is null or empty");
			return;
		}
		_1.RemoveAll((SkillCastPreview skillCastPreview) => skillCastPreview.m_selectGrid == skillCastPreview.m_stayGrid);
	}

	public void _0024NaC(ref List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024qdb("FilterSkillCastPreviewsBySelectGrid2MostFriendlyActorNearestEnemy skillCastPreviews params is null or empty");
		}
		else if (_0024ZZ().Any())
		{
			IEnumerable<BattleGrid> enumerable = _0024LZ(_1);
			enumerable = _0024haA(enumerable);
			enumerable = _0024iaA(enumerable);
			_1 = _0024EaA(_1, enumerable);
			_1 = _0024faA(_1);
		}
		else
		{
			DebugUtility._0024rdb("FilterSkillCastPreviewsBySelectGrid2MostFriendlyActorNearestEnemy not have friendly actor");
		}
	}

	public void _0024oaC()
	{
		_0024lN = 0;
	}

	public BattleGrid _0024lZc()
	{
		_0024WaA();
		BattleGrid result = _0024BN._0024SFC();
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		foreach (BattleGrid stayableGrid in m_stayableGrids)
		{
			if (_0024GZ(battleActorChar, stayableGrid))
			{
				return stayableGrid;
			}
		}
		return result;
	}

	private bool _0024GZ(BattleActorChar _1, BattleGrid _1)
	{
		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				Grid2D grid2D = new Grid2D(_1._0024ueC() + i, _1._0024UeC() + j);
				BattleGrid battleGrid = m_compMap._0024AeC(grid2D);
				if (battleGrid == null)
				{
					return false;
				}
				if (!battleGrid._0024FH(_1))
				{
					return false;
				}
			}
		}
		return true;
	}

	private void _0024hZ()
	{
		if (((IBattleActorCharCompOwner)m_owner)._0024OsC()._0024njC())
		{
			return;
		}
		foreach (ActorSkillBase item in m_compSkill4Char._0024SqC())
		{
			if (item != null && item._0024sCA() == AISkillCastType.AISkillCastType_Normal && _0024JZ(item) && m_compSkill4Char._0024whC(item._0024XsC(), out var _))
			{
				_0024LN.Add(item);
			}
		}
		foreach (int item2 in m_compBasicCtx._0024jFC())
		{
			ActorSkillBase actorSkillBase = m_compSkill4Char._0024WHC(item2);
			if (actorSkillBase != null && actorSkillBase._0024sCA() == AISkillCastType.AISkillCastType_Normal && _0024JZ(actorSkillBase) && actorSkillBase._0024CSC(out var _))
			{
				_0024mN.Add(actorSkillBase);
			}
		}
	}

	private void _0024HZ()
	{
		_0024LN.Sort((ActorSkillBase actorSkillBase2, ActorSkillBase actorSkillBase) =>
		{
			int num = actorSkillBase._0024jCA() - actorSkillBase2._0024jCA();
			return (num != 0) ? num : (actorSkillBase._0024XsC() - actorSkillBase2._0024XsC());
		});
		_0024mN.Sort((ActorSkillBase actorSkillBase2, ActorSkillBase actorSkillBase) =>
		{
			int num = actorSkillBase._0024jCA() - actorSkillBase2._0024jCA();
			return (num != 0) ? num : (actorSkillBase._0024XsC() - actorSkillBase2._0024XsC());
		});
	}

	private void _0024iZ()
	{
		_0024lN = 0;
		_0024LN.Clear();
		_0024mN.Clear();
		m_skillCastPreviews.Clear();
		_0024tN.Clear();
	}

	private void _0024IZ()
	{
		m_stayableGrids.Clear();
		m_maxCostStayableGrids.Clear();
		_0024oN = false;
		m_stayableGrid2Costs.Clear();
		_0024ON = false;
		m_stayableGrid2CostsIngoreCost.Clear();
	}

	public void _0024MrC()
	{
		_0024eN = null;
		_0024EN = null;
		_0024fN = null;
		_0024FN = false;
		_0024dN = false;
		_0024gN = false;
		_0024DN = false;
		_0024GN.Clear();
		_0024hN = BattleTeamType.Invalid;
		_0024HN = 0;
	}

	private static IEnumerable<SkillGroup> _0024jZ(ActorSkillBase _1)
	{
		List<SkillGroup> list = new List<SkillGroup>();
		if (_1._0024qCA(SkillGroup.SkillGroup_Show))
		{
			list.Add(SkillGroup.SkillGroup_Show);
		}
		if (_1._0024qCA(SkillGroup.SkillGroup_SingleAttack))
		{
			list.Add(SkillGroup.SkillGroup_SingleAttack);
		}
		if (_1._0024qCA(SkillGroup.SkillGroup_AOEAttack))
		{
			list.Add(SkillGroup.SkillGroup_AOEAttack);
		}
		if (_1._0024qCA(SkillGroup.SkillGroup_SingleHeal))
		{
			list.Add(SkillGroup.SkillGroup_SingleHeal);
		}
		if (_1._0024qCA(SkillGroup.SkillGroup_AOEHeal))
		{
			list.Add(SkillGroup.SkillGroup_AOEHeal);
		}
		if (_1._0024qCA(SkillGroup.SkillGroup_SingleAttackEnhance))
		{
			list.Add(SkillGroup.SkillGroup_SingleAttackEnhance);
		}
		if (_1._0024qCA(SkillGroup.SkillGroup_SingleArmorEnhance))
		{
			list.Add(SkillGroup.SkillGroup_SingleArmorEnhance);
		}
		if (_1._0024qCA(SkillGroup.SkillGroup_AOEEnhance))
		{
			list.Add(SkillGroup.SkillGroup_AOEEnhance);
		}
		if (_1._0024qCA(SkillGroup.SkillGroup_SingleWeak))
		{
			list.Add(SkillGroup.SkillGroup_SingleWeak);
		}
		if (_1._0024qCA(SkillGroup.SkillGroup_AOEWeak))
		{
			list.Add(SkillGroup.SkillGroup_AOEWeak);
		}
		if (_1._0024qCA(SkillGroup.SkillGroup_SingleDisperseDebuff))
		{
			list.Add(SkillGroup.SkillGroup_SingleDisperseDebuff);
		}
		if (_1._0024qCA(SkillGroup.SkillGroup_AOEDisperseDebuff))
		{
			list.Add(SkillGroup.SkillGroup_AOEDisperseDebuff);
		}
		if (_1._0024qCA(SkillGroup.SkillGroup_SingleDisperseBuff))
		{
			list.Add(SkillGroup.SkillGroup_SingleDisperseBuff);
		}
		if (_1._0024qCA(SkillGroup.SkillGroup_AOEDisperseBuff))
		{
			list.Add(SkillGroup.SkillGroup_AOEDisperseBuff);
		}
		if (_1._0024qCA(SkillGroup.SkillGroup_SelfEnhance))
		{
			list.Add(SkillGroup.SkillGroup_SelfEnhance);
		}
		if (_1._0024qCA(SkillGroup.SkillGroup_Protected))
		{
			list.Add(SkillGroup.SkillGroup_Protected);
		}
		if (_1._0024qCA(SkillGroup.SkillGroup_Aura))
		{
			list.Add(SkillGroup.SkillGroup_Aura);
		}
		if (_1._0024qCA(SkillGroup.SkillGroup_ActiveAgin))
		{
			list.Add(SkillGroup.SkillGroup_ActiveAgin);
		}
		if (_1._0024qCA(SkillGroup.SkillGroup_SingleMinusCoolDown))
		{
			list.Add(SkillGroup.SkillGroup_SingleMinusCoolDown);
		}
		if (_1._0024qCA(SkillGroup.SkillGroup_AOEMinusCoolDown))
		{
			list.Add(SkillGroup.SkillGroup_AOEMinusCoolDown);
		}
		if (_1._0024qCA(SkillGroup.SkillGroup_Summon))
		{
			list.Add(SkillGroup.SkillGroup_Summon);
		}
		if (_1._0024qCA(SkillGroup.SkillGroup_CooperateAttack))
		{
			list.Add(SkillGroup.SkillGroup_CooperateAttack);
		}
		if (_1._0024qCA(SkillGroup.SkillGroup_CooperateEnhance))
		{
			list.Add(SkillGroup.SkillGroup_CooperateEnhance);
		}
		if (_1._0024qCA(SkillGroup.SkillGroup_FacilitieWeak))
		{
			list.Add(SkillGroup.SkillGroup_FacilitieWeak);
		}
		if (_1._0024qCA(SkillGroup.SkillGroup_FacilitieEnhance))
		{
			list.Add(SkillGroup.SkillGroup_FacilitieEnhance);
		}
		return list;
	}

	private static bool _0024JZ(ActorSkillBase _1)
	{
		if (_0024NN.ContainsForSkillFuncType(_1._0024gCA()))
		{
			return false;
		}
		foreach (SkillGroup item in _0024nN)
		{
			if (_1._0024qCA(item))
			{
				return true;
			}
		}
		return false;
	}

	private IEnumerable<BattleGrid> _0024kZ(IEnumerable<SkillCastPreview> _1)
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

	private IEnumerable<BattleGrid> _0024KZ(IEnumerable<SkillCastPreview> _1, Predicate<BattleGrid> _1)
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

	private IEnumerable<BattleGrid> _0024lZ(IEnumerable<SkillCastPreview> _1)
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

	private IEnumerable<BattleGrid> _0024LZ(IEnumerable<SkillCastPreview> _1)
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

	private IList<BattleActorChar> _0024mZ(IEnumerable<SkillCastPreview> _1)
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

	private BattleGrid _0024MZ(Grid2D _1)
	{
		List<BattleGrid> list = m_compMoveable._0024ypC(m_compBasicCtx._0024lFC(), _1, out var _);
		return _0024BaA(list);
	}

	private BattleGrid _0024nZ(IEnumerable<BattleActorChar> _1)
	{
		int num = int.MaxValue;
		IEnumerable<BattleGrid> enumerable = null;
		foreach (BattleActorChar item in _1)
		{
			List<BattleGrid> list = m_compMoveable._0024ypC(m_compBasicCtx._0024lFC(), item._0024lFC(), out var _2);
			if (_2 < num)
			{
				num = _2;
				enumerable = list;
			}
		}
		return _0024BaA(enumerable);
	}

	private BattleGrid _0024NZ(IEnumerable<BattleGrid> _1)
	{
		int num = int.MaxValue;
		BattleGrid result = null;
		foreach (BattleGrid item in _1)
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

	private BattleGrid _0024oZ(IEnumerable<BattleGrid> _1)
	{
		foreach (BattleGrid item in _1)
		{
			BattleActorChar battleActorChar = item._0024JH();
			if (battleActorChar != null && !BattleTeamTypeRelationship._0024hyA(battleActorChar, m_owner as BattleActorChar))
			{
				return battleActorChar._0024SFC();
			}
		}
		return null;
	}

	private List<BattleActorChar> _0024OZ(IEnumerable<BattleActorChar> _1)
	{
		BattleGrid battleGrid = _0024Vzc();
		int num = int.MinValue;
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in _1)
		{
			if (item._0024wI())
			{
				int num2 = battleGrid._0024Cf(item._0024SFC());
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

	private List<BattleGrid> _0024pZ(IEnumerable<BattleGrid> _1)
	{
		BattleGrid battleGrid = _0024Vzc();
		int num = int.MaxValue;
		List<BattleGrid> list = new List<BattleGrid>();
		foreach (BattleGrid item in _1)
		{
			int num2 = item._0024Cf(battleGrid);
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

	private List<BattleActorChar> _0024PZ(IEnumerable<BattleActorChar> _1)
	{
		int _2;
		return _0024qZ(_1, m_owner, out _2);
	}

	private List<BattleActorChar> _0024qZ(IEnumerable<BattleActorChar> _1, IBattleActorCompOwner _1, out int _1)
	{
		BattleGrid battleGrid = _1._0024ssC()._0024SFC();
		_1 = int.MaxValue;
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in _1)
		{
			if (item._0024wI())
			{
				int num = battleGrid._0024Cf(item._0024SFC());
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

	private IEnumerable<BattleGrid> _0024QZ(IEnumerable<BattleGrid> _1, IEnumerable<BattleActorChar> _1)
	{
		int num = int.MaxValue;
		List<BattleGrid> list = new List<BattleGrid>();
		foreach (BattleGrid item in _1)
		{
			foreach (BattleActorChar item2 in _1)
			{
				int num2 = item._0024Cf(item2._0024SFC());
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

	private IEnumerable<BattleGrid> _0024rZ(IEnumerable<BattleGrid> _1, IEnumerable<BattleActorChar> _1)
	{
		int num = int.MinValue;
		List<BattleGrid> list = new List<BattleGrid>();
		foreach (BattleGrid item in _1)
		{
			foreach (BattleActorChar item2 in _1)
			{
				int num2 = item._0024Cf(item2._0024SFC());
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

	private IEnumerable<BattleGrid> _0024RZ(IEnumerable<BattleGrid> _1)
	{
		int num = int.MinValue;
		List<BattleGrid> list = new List<BattleGrid>();
		BattleGrid battleGrid = _0024Vzc();
		foreach (BattleGrid item in _1)
		{
			int num2 = battleGrid._0024Cf(item);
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

	private int _0024sZ(Grid2D _1, int _1)
	{
		IEnumerable<BattleGrid> source = m_env._0024Hdd(_1, _1);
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
			if (BattleTeamTypeRelationship._0024GyA(battleActorChar))
			{
				return false;
			}
			return !BattleTeamTypeRelationship._0024HyA(battleActorChar._0024gFC(), m_compBasicCtx._0024gFC());
		};
		return source.Count(predicate);
	}

	private int _0024SZ(Grid2D _1, int _1)
	{
		IEnumerable<BattleGrid> source = m_env._0024Hdd(_1, _1);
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
			if (BattleTeamTypeRelationship._0024GyA(battleActorChar))
			{
				return false;
			}
			return BattleTeamTypeRelationship._0024HyA(battleActorChar._0024gFC(), m_compBasicCtx._0024gFC()) ? true : false;
		};
		return source.Count(predicate);
	}

	protected IEnumerable<BattleActorChar> _0024tZ(IEnumerable<BattleActorChar> _1, int _1)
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

	private int _0024TZ(IEnumerable<BattleActorChar> _1, int _1)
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

	private static List<BattleActorChar> _0024uZ(IEnumerable<BattleActorChar> _1, ActorSkillBase _1)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		ActorSign actorSign = _1._0024HCA();
		foreach (BattleActorChar item in _1)
		{
			if (item._0024wI() && ActorSignMultHelper.GetActorSignRestraint(actorSign, item._0024cFC()) > 0)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private static List<BattleActorChar> _0024UZ(IEnumerable<BattleActorChar> _1, ActorSkillBase _1)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		ActorSign actorSign = _1._0024HCA();
		foreach (BattleActorChar item in _1)
		{
			if (item._0024wI() && ActorSignMultHelper.GetActorSignRestraint(actorSign, item._0024cFC()) == 0)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private IEnumerable<BattleActorChar> _0024vZ(IEnumerable<BattleActorChar> _1)
	{
		List<BattleActorChar> list = null;
		foreach (BattleActorChar item in _1)
		{
			if (item._0024wI() && item._0024VHC())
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

	private IEnumerable<BattleActorChar> _0024VZ(IEnumerable<BattleActorChar> _1)
	{
		List<BattleActorChar> list = null;
		foreach (BattleActorChar item in _1)
		{
			if (item._0024wI() && item._0024bhC(BufCategory.BufCategory_Weak))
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

	private IEnumerable<BattleActorChar> _0024wZ(IEnumerable<BattleActorChar> _1)
	{
		List<BattleActorChar> list = null;
		foreach (BattleActorChar item in _1)
		{
			if (item._0024wI() && item._0024bhC(BufCategory.BufCategory_Enhance))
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

	private static List<BattleActorChar> _0024WZ(IEnumerable<BattleActorChar> _1, Func<BattleActorChar, int> _1)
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

	private static List<BattleActorChar> _0024xZ(IEnumerable<BattleActorChar> _1, Func<BattleActorChar, int> _1)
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

	private BattleActorChar _0024XZ(IEnumerable<BattleActorChar> _1)
	{
		BattleGrid battleGrid = _0024Vzc();
		int num = int.MaxValue;
		BattleActorChar result = null;
		foreach (BattleActorChar item in _1)
		{
			if (item._0024wI())
			{
				m_compMoveable._0024ypC(battleGrid._0024DH(), item._0024lFC(), out var _2);
				if (_2 <= num)
				{
					num = _2;
					result = item;
				}
			}
		}
		return result;
	}

	private static List<SkillCastPreview> _0024yZ(List<SkillCastPreview> _1, int _1)
	{
		List<SkillCastPreview> list = new List<SkillCastPreview>();
		foreach (SkillCastPreview item in _1)
		{
			if (item._0024nbA() < _1)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private static List<SkillCastPreview> _0024YZ(List<SkillCastPreview> _1, int _1, Func<BattleActorChar, bool> _1 = null)
	{
		List<SkillCastPreview> list = new List<SkillCastPreview>();
		foreach (SkillCastPreview item in _1)
		{
			if (item._0024nbA(_1) >= _1)
			{
				list.Add(item);
			}
		}
		return list;
	}

	protected List<BattleActorChar> _0024zZ()
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		BattleTeamType battleTeamType = m_compBasicCtx._0024gFC();
		foreach (BattleActorChar item in m_env._0024qUC())
		{
			if (item._0024wI() && item != m_owner && !BattleTeamTypeRelationship._0024GyA(item) && BattleTeamTypeRelationship._0024HyA(item._0024GFC()._0024hHA(), battleTeamType))
			{
				list.Add(item);
			}
		}
		return list;
	}

	protected List<BattleActorChar> _0024ZZ()
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		BattleTeamType battleTeamType = m_compBasicCtx._0024gFC();
		foreach (BattleActorChar item in m_env._0024qUC())
		{
			if (item._0024wI() && !BattleTeamTypeRelationship._0024GyA(item) && BattleTeamTypeRelationship._0024HyA(item._0024GFC()._0024hHA(), battleTeamType))
			{
				list.Add(item);
			}
		}
		return list;
	}

	protected List<BattleActorChar> _0024aaA()
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		BattleTeamType battleTeamType = m_compBasicCtx._0024gFC();
		foreach (BattleActorChar item in m_env._0024qUC())
		{
			if (item._0024wI() && !BattleTeamTypeRelationship._0024GyA(item) && !BattleTeamTypeRelationship._0024HyA(item._0024GFC()._0024hHA(), battleTeamType))
			{
				list.Add(item);
			}
		}
		return list;
	}

	protected List<BattleActorChar> _0024AaA(int _1)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in m_env._0024qUC())
		{
			if (item._0024wI() && item != m_owner && !BattleTeamTypeRelationship._0024GyA(item) && _1 == item._0024FFC())
			{
				list.Add(item);
			}
		}
		return list;
	}

	protected List<BattleActorChar> _0024baA(BattleTeamType _1)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in m_env._0024qUC())
		{
			if (item._0024wI() && item != m_owner && !BattleTeamTypeRelationship._0024GyA(item) && _1 == item._0024gFC())
			{
				list.Add(item);
			}
		}
		return list;
	}

	private BattleGrid _0024BaA(IEnumerable<BattleGrid> _1)
	{
		if (_1 == null)
		{
			return _0024BN._0024SFC();
		}
		BattleGrid battleGrid = null;
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		foreach (BattleGrid item in _1)
		{
			if (m_stayableGrid2Costs.ContainsKey(item) && item._0024FH(battleActorChar))
			{
				battleGrid = item;
			}
		}
		if (battleGrid == null)
		{
			battleGrid = battleActorChar._0024SFC();
		}
		return battleGrid;
	}

	private List<SkillCastPreview> _0024caA(IEnumerable<SkillCastPreview> _1, BattleActorChar _1)
	{
		List<SkillCastPreview> list = null;
		foreach (SkillCastPreview item in _1)
		{
			if (item._0024NbA(_1))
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

	private List<SkillCastPreview> _0024CaA(IEnumerable<SkillCastPreview> _1, IEnumerable<BattleActorChar> _1)
	{
		List<SkillCastPreview> list = null;
		foreach (SkillCastPreview item in _1)
		{
			foreach (BattleActorChar item2 in _1)
			{
				if (item._0024NbA(item2))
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

	private List<SkillCastPreview> _0024daA(IEnumerable<SkillCastPreview> _1, ICollection<BattleActorChar> _1)
	{
		List<SkillCastPreview> list = new List<SkillCastPreview>();
		foreach (SkillCastPreview item in _1)
		{
			BattleActorChar battleActorChar = null;
			battleActorChar = ((!item.m_isSelectSelfAsTarget) ? item.m_selectGrid._0024JH() : item.m_owner);
			if ((battleActorChar != null && _1.Contains(battleActorChar)) || (battleActorChar == null && _1.Count == 0))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private List<SkillCastPreview> _0024DaA(IEnumerable<SkillCastPreview> _1, IEnumerable<BattleGrid> _1)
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

	private List<SkillCastPreview> _0024eaA(IEnumerable<SkillCastPreview> _1)
	{
		BattleGrid battleGrid = _0024Vzc();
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

	private List<SkillCastPreview> _0024EaA(IEnumerable<SkillCastPreview> _1, IEnumerable<BattleGrid> _1)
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

	private List<SkillCastPreview> _0024faA(IEnumerable<SkillCastPreview> _1)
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

	private List<SkillCastPreview> _0024FaA(IEnumerable<SkillCastPreview> _1, IEnumerable<BattleGrid> _1)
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

	private static List<SkillCastPreview> _0024gaA(List<SkillCastPreview> _1)
	{
		int num = int.MaxValue;
		List<SkillCastPreview> list = new List<SkillCastPreview>();
		foreach (SkillCastPreview item in _1)
		{
			int num2 = item._0024nbA();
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

	private static List<SkillCastPreview> _0024GaA(List<SkillCastPreview> _1, Func<BattleActorChar, bool> _1 = null)
	{
		int num = 0;
		List<SkillCastPreview> list = new List<SkillCastPreview>();
		foreach (SkillCastPreview item in _1)
		{
			int num2 = item._0024nbA(_1);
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

	protected IEnumerable<BattleGrid> _0024haA(IEnumerable<BattleGrid> _1)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		int num = int.MinValue;
		foreach (BattleGrid item in _1)
		{
			int num2 = _0024SZ(item._0024DH(), 2);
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

	private UTuple<IEnumerable<BattleGrid>, int> _0024HaA(IEnumerable<BattleGrid> _1)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		int num = int.MinValue;
		foreach (BattleGrid item in _1)
		{
			int num2 = _0024sZ(item._0024DH(), 2);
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

	protected IEnumerable<BattleGrid> _0024iaA(IEnumerable<BattleGrid> _1)
	{
		List<BattleActorChar> list = _0024aaA();
		if (!list.Any())
		{
			return _1;
		}
		List<BattleActorChar> list2 = _0024PZ(list);
		return _0024QZ(_1, list2);
	}

	protected IEnumerable<BattleGrid> _0024IaA(IEnumerable<BattleGrid> _1)
	{
		List<BattleActorChar> list = _0024aaA();
		if (!list.Any())
		{
			return _1;
		}
		if (!(m_owner is BattleActorChar battleActorChar))
		{
			return _1;
		}
		BattleTeamBase battleTeamBase = battleActorChar._0024GFC();
		if (battleTeamBase == null)
		{
			return _1;
		}
		int num = int.MaxValue;
		IEnumerable<BattleActorChar> enumerable = null;
		foreach (BattleActorBase item in battleTeamBase._0024JHA())
		{
			if (item._0024aFC() == BattleActorType.Player || item._0024aFC() == BattleActorType.Npc)
			{
				List<BattleActorChar> list2 = _0024qZ(list, item, out var _2);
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
		return _0024QZ(_1, enumerable);
	}

	private IEnumerable<BattleActorChar> _0024jaA()
	{
		List<BattleActorChar> list = _0024aaA();
		List<BattleGrid> list2 = new List<BattleGrid>();
		foreach (BattleActorChar item in list)
		{
			foreach (BattleGrid item2 in from battleGridInfo4Select in item._0024gjC()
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
		foreach (BattleActorChar item3 in _0024zZ())
		{
			if (list2.Contains(item3._0024SFC()))
			{
				list3.Add(item3);
			}
		}
		return list3;
	}

	private void _0024JaA()
	{
		m_compBasicCtx._0024GFC()._0024SHA();
		_0024kaA();
	}

	private void _0024kaA()
	{
		if (_0024CN == TeamMemberAIType.TeamMemberAIType_Turret && m_compCmdExec._0024gjC().Any((BattleGridInfo4Select battleGridInfo4Select) => battleGridInfo4Select.m_selectable))
		{
			BattleTeamType battleTeamType = _0024hN;
			int num = _0024HN;
			_0024EiC((int)battleTeamType, num);
		}
	}

	public List<string> _0024KaA()
	{
		List<string> list = new List<string>();
		string value = "#";
		list.Add("角色AI模式@" + _0024CN);
		list.Add(" 1默认(Default)");
		list.Add(" 2跟随(Follow)");
		list.Add("  跟随角色@" + ((_0024fN == null) ? "#" : $"{ConfigDataUtils._0024MGb(_0024fN._0024EI().NameStrKey)}:{_0024fN._0024MIC()}:{_0024fN._0024AFC()}"));
		list.Add("  是否跟随优先@" + _0024FN);
		list.Add("  是否自由攻击@" + _0024gN);
		list.Add("  依赖阵营@" + _0024hN);
		list.Add("  依赖血量@" + _0024HN);
		list.Add(" 3移动(Transfer)");
		_0024GN.ForEach((BattleGrid battleGrid) =>
		{
			value += battleGrid._0024DH().ToString();
		});
		list.Add("  移动区域@" + value);
		list.Add("  是否移动优先@" + _0024dN);
		list.Add("  是否自由攻击@" + _0024gN);
		list.Add("  依赖阵营@" + _0024hN);
		list.Add("  依赖血量@" + _0024HN);
		list.Add(" 4集火(Harted)");
		list.Add("  是否移动优先@" + _0024dN);
		list.Add("  集火角色@" + ((_0024EN == null) ? "#" : $"{ConfigDataUtils._0024MGb(_0024EN._0024EI().NameStrKey)}:{_0024EN._0024MIC()}:{_0024EN._0024AFC()}"));
		list.Add("  是否自由攻击@" + _0024gN);
		list.Add("  依赖阵营@" + _0024hN);
		list.Add("  依赖血量@" + _0024HN);
		list.Add(" 5坚守(Guard)");
		list.Add("  坚守网格@" + ((_0024eN == null) ? "#" : _0024eN._0024DH().ToString()));
		list.Add("  依赖阵营@" + _0024hN);
		list.Add("  依赖血量@" + _0024HN);
		list.Add(" 6依赖(Dependent)");
		list.Add("  依赖小队@" + _0024hN);
		list.Add("  获取依赖血量@" + _0024HN);
		list.Add(" 7炮台(Turret)");
		list.Add("  依赖阵营@" + _0024hN);
		list.Add("  依赖血量@" + _0024HN);
		list.Add(" 8逃离(Escape)");
		list.Add("  警戒范围@" + _0024iN);
		list.Add("  依赖阵营@" + _0024hN);
		list.Add("  依赖血量@" + _0024HN);
		list.Add(" 9追击(PursueAttack)");
		list.Add("  追击BufId@" + _0024JN);
		list.Add("  是否BufId取反@" + _0024kN);
		list.Add("  自由开火@" + _0024gN);
		list.Add("  攻击优先@" + _0024DN);
		if (_0024CN == TeamMemberAIType.TeamMemberAIType_PursueAttack)
		{
			_0024mzc();
		}
		_0024KN.ForEach((BattleActorChar battleActorChar) =>
		{
			if (battleActorChar != null)
			{
				value += $"{battleActorChar._0024EI().ID}:{battleActorChar._0024MIC()}:{battleActorChar._0024AFC()}/";
			}
		});
		list.Add("  目标角色列表@" + value);
		return list;
	}

	public void _0024hiC(int _1)
	{
		ConfigDataActorAiInfo configDataActorAiInfo = ConfigDataLoader.Instance.GetConfigDataActorAiInfo(_1);
		if (configDataActorAiInfo != null)
		{
			_0024laA(configDataActorAiInfo);
		}
	}

	private void _0024laA(ConfigDataActorAiInfo _1)
	{
		bool flag = false;
		switch (_1.AiType)
		{
		case TeamMemberAIType.TeamMemberAIType_Default:
			_0024AiC();
			break;
		case TeamMemberAIType.TeamMemberAIType_Follow:
		{
			int num21 = _1.AiTypeParam.get_Item(0);
			bool flag12 = _1.AiTypeParam.get_Item(1) != 0;
			bool flag13 = _1.AiTypeParam.get_Item(2) != 0;
			int num22 = _1.AiTypeParam.get_Item(3);
			int num23 = _1.AiTypeParam.get_Item(4);
			flag = _0024DiC(num21, flag12, flag13, num22, num23);
			break;
		}
		case TeamMemberAIType.TeamMemberAIType_Transfer:
		{
			int num18 = _1.AiTypeParam.get_Item(0);
			bool flag10 = _1.AiTypeParam.get_Item(1) != 0;
			bool flag11 = _1.AiTypeParam.get_Item(2) != 0;
			int num19 = _1.AiTypeParam.get_Item(3);
			int num20 = _1.AiTypeParam.get_Item(4);
			flag = _0024eiC(num18, flag10, flag11, num19, num20);
			break;
		}
		case TeamMemberAIType.TeamMemberAIType_Harted:
		{
			int num15 = _1.AiTypeParam.get_Item(0);
			bool flag8 = _1.AiTypeParam.get_Item(1) != 0;
			bool flag9 = _1.AiTypeParam.get_Item(2) != 0;
			int num16 = _1.AiTypeParam.get_Item(3);
			int num17 = _1.AiTypeParam.get_Item(4);
			flag = _0024CiC(num15, flag8, flag9, num16, num17);
			break;
		}
		case TeamMemberAIType.TeamMemberAIType_Harted2:
		{
			int num12 = _1.AiTypeParam.get_Item(0);
			bool flag6 = _1.AiTypeParam.get_Item(1) != 0;
			bool flag7 = _1.AiTypeParam.get_Item(2) != 0;
			int num13 = _1.AiTypeParam.get_Item(3);
			int num14 = _1.AiTypeParam.get_Item(4);
			flag = _0024diC(num12, flag6, flag7, num13, num14);
			break;
		}
		case TeamMemberAIType.TeamMemberAIType_Guard:
		{
			int num8 = _1.AiTypeParam.get_Item(0);
			int num9 = _1.AiTypeParam.get_Item(1);
			int num10 = _1.AiTypeParam.get_Item(2);
			int num11 = _1.AiTypeParam.get_Item(3);
			flag = _0024biC(num8, num9, num10, num11);
			break;
		}
		case TeamMemberAIType.TeamMemberAIType_Turret:
		{
			int num6 = _1.AiTypeParam.get_Item(0);
			int num7 = _1.AiTypeParam.get_Item(1);
			flag = _0024BiC(num6, num7);
			break;
		}
		case TeamMemberAIType.TeamMemberAIType_Dependent:
		{
			int num4 = _1.AiTypeParam.get_Item(0);
			int num5 = _1.AiTypeParam.get_Item(1);
			flag = _0024EiC(num4, num5);
			break;
		}
		case TeamMemberAIType.TeamMemberAIType_Escape:
		{
			int num2 = _1.AiTypeParam.get_Item(0);
			bool flag5 = _1.AiTypeParam.get_Item(1) == 1;
			int num3 = _1.AiTypeParam.get_Item(2);
			_0024fiC(num2, flag5, num3);
			flag = true;
			break;
		}
		case TeamMemberAIType.TeamMemberAIType_PursueAttack:
		{
			int num = _1.AiTypeParam.get_Item(0);
			bool flag2 = _1.AiTypeParam.get_Item(1) != 0;
			bool flag3 = _1.AiTypeParam.get_Item(2) != 0;
			bool flag4 = _1.AiTypeParam.get_Item(3) != 0;
			_0024FiC(num, flag2, flag3, flag4);
			flag = true;
			break;
		}
		default:
			DebugUtility._0024rdb("BattleActorCompAI.ChangeAiType not support. aiId:{0} type:{1} actorId:{2} charId:{3}", _1.ID, _1.AiType, m_compBasicCtx._0024AFC(), m_compBasicCommon._0024MIC());
			break;
		}
		if (!flag)
		{
			DebugUtility._0024rdb("BattleActorCompAI.ChangeAiType fail. aiId:{0} type:{1} actorId:{2} charId:{3}", _1.ID, _1.AiType, m_compBasicCtx._0024AFC(), m_compBasicCommon._0024MIC());
		}
	}

	public LogicEventCategory _0024wOC()
	{
		return LogicEventCategory.LogicEventCategory_SkillAndBattle;
	}

	public void _0024WOC(LogicEvent _1)
	{
		switch (_1.m_eventId)
		{
		case LogicEventIDDefine.LogicEventIDDefine_ActorDead:
		{
			LogicEventActorDead logicEventActorDead = _1 as LogicEventActorDead;
			_0024oaA(logicEventActorDead.Actor._0024AFC());
			break;
		}
		case LogicEventIDDefine.LogicEventIDDefine_PostCastSkill:
		{
			LogicEventPostCastSkill logicEventPostCastSkill = _1 as LogicEventPostCastSkill;
			_0024paA(logicEventPostCastSkill.SkillId);
			break;
		}
		case LogicEventIDDefine.LogicEventIDDefine_BufAttach:
		{
			LogicEventBufAttach logicEventBufAttach = _1 as LogicEventBufAttach;
			_0024naA(logicEventBufAttach.Buf);
			break;
		}
		case LogicEventIDDefine.LogicEventIDDefine_SwapSkill:
		{
			LogicEventSwapSkill logicEventSwapSkill = _1 as LogicEventSwapSkill;
			_0024NaA(logicEventSwapSkill.SrcSkillId, logicEventSwapSkill.SwapSkillId);
			break;
		}
		case LogicEventIDDefine.LogicEventIDDefine_ActorLeaveBattle:
		{
			LogicEventActorLeaveBattle logicEventActorLeaveBattle = _1 as LogicEventActorLeaveBattle;
			_0024OaA(logicEventActorLeaveBattle.Actor);
			break;
		}
		}
	}

	public bool _0024aiC()
	{
		return _0024qN != null;
	}

	private bool _0024LaA()
	{
		if (_0024aiC())
		{
			if (m_env._0024izC() < _0024qN.m_castTurn)
			{
				return false;
			}
			Grid2D? grid2D = null;
			if (_0024qN.m_lockedActorId.HasValue)
			{
				BattleActorBase battleActorBase = m_env._0024Tdd(_0024qN.m_lockedActorId.Value);
				if (battleActorBase == null)
				{
					DebugUtility._0024Qdb("TryCastPredictSkill skillId:{0} could not find actor:{1}", _0024qN.m_predictedSkillId, _0024qN.m_lockedActorId.Value);
					return false;
				}
				grid2D = battleActorBase._0024lFC();
			}
			else if (_0024qN.m_lockedLocation.HasValue)
			{
				grid2D = _0024qN.m_lockedLocation;
			}
			else if (_0024qN.m_isAll)
			{
				grid2D = m_compBasicCtx._0024lFC();
			}
			Grid2D? grid2D2 = null;
			if (_0024qN.m_lockedActorId2.HasValue)
			{
				BattleActorBase battleActorBase2 = m_env._0024Tdd(_0024qN.m_lockedActorId2.Value);
				if (battleActorBase2 == null)
				{
					DebugUtility._0024Qdb("TryCastPredictSkill skillId:{0} could not find actor2:{1}", _0024qN.m_predictedSkillId, _0024qN.m_lockedActorId2.Value);
					return false;
				}
				grid2D2 = battleActorBase2._0024lFC();
			}
			else if (_0024qN.m_lockedLocation2.HasValue)
			{
				grid2D2 = _0024qN.m_lockedLocation2;
			}
			if (grid2D.HasValue)
			{
				int predictedSkillId = _0024qN.m_predictedSkillId;
				ActorSkillBase actorSkillBase = m_compSkill4Char._0024thC(predictedSkillId);
				int  = 0;
				if (actorSkillBase == null || !actorSkillBase._0024CSC(out ))
				{
					_0024MaA();
					return false;
				}
				Grid2D grid2D3 = (grid2D2.HasValue ? grid2D2.Value : Grid2D.Null);
				m_genAIFightCmd = FightCmdGenerator._0024HHb(m_compBasicCtx._0024AFC(), m_compBasicCtx._0024lFC(), predictedSkillId, grid2D.Value, grid2D3);
				return true;
			}
		}
		return false;
	}

	public void _0024nrC()
	{
		_0024SN.ResetState();
		for (EBTStatus eBTStatus = EBTStatus.BT_RUNNING; eBTStatus == EBTStatus.BT_RUNNING; eBTStatus = _0024SN.btexec())
		{
			Workspace.Instance._0024mE();
		}
	}

	public void _0024NrC()
	{
		if (!_0024maA() || _0024qN != null || !_0024SaA())
		{
			return;
		}
		_0024LrC();
		_0024nrC();
		foreach (KeyValuePair<long, SkillCastPreview> skillCastPreview in m_skillCastPreviews)
		{
			m_env._0024nfd(skillCastPreview.Value);
		}
	}

	private bool _0024maA()
	{
		return _0024pN;
	}

	private void _0024MaA()
	{
		if (_0024qN != null)
		{
			_0024RaA();
			_0024TaA();
		}
	}

	private void _0024naA(ActorBufBase _1)
	{
		if ((_1._0024vl(false) || _1._0024Ul(FightLogicFlag.FightLogicFlag_BanActiveSkill)) && _0024aiC())
		{
			_0024PaA();
		}
	}

	private void _0024NaA(int _1, int _1)
	{
		if (_0024aiC() && _0024qN.m_predictedSkillId == _1)
		{
			_0024MaA();
		}
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
		if (configDataSkillInfo != null && configDataSkillInfo.AISkillCastType == AISkillCastType.AISkillCastType_Predict && !_0024pN)
		{
			_0024cZ();
		}
	}

	private void _0024oaA(int _1)
	{
		if (_0024aiC() && (_0024qN.m_lockedActorId == _1 || _0024qN.m_lockedActorId2 == _1))
		{
			_0024PaA();
		}
	}

	private void _0024OaA(BattleActorBase _1)
	{
		if (_0024aiC() && (_0024qN.m_lockedActorId == _1._0024AFC() || _0024qN.m_lockedActorId2 == _1._0024AFC()))
		{
			bool flag = _1._0024MFC();
			_0024PaA(flag);
		}
	}

	private void _0024paA(int _1)
	{
		if (_0024aiC() && _0024qN.m_predictedSkillId == _1)
		{
			_0024qaA();
		}
	}

	private void _0024PaA(bool _1 = true)
	{
		if (_0024qN != null)
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_0024qN.m_predictedSkillId);
			if (_1 && configDataSkillInfo.ContinueAfterBreakPredict == 0)
			{
				ActorSkillBase actorSkillBase = m_compSkill4Char._0024thC(_0024qN.m_predictedSkillId);
				actorSkillBase._0024cCA();
				DebugUtility._0024qdb("OnPredictSkillBreak skillId:{0} StartCoolDown charId:{1}", actorSkillBase._0024XsC(), m_owner._0024rsC()._0024AFC());
			}
			_0024saA();
			_0024TaA();
		}
	}

	private void _0024qaA()
	{
		if (_0024qN != null)
		{
			_0024RaA();
			_0024TaA();
		}
	}

	private void _0024QaA()
	{
		if (_0024qN != null)
		{
			_0024RaA();
			_0024TaA();
		}
	}

	private void _0024raA()
	{
		if (!_0024rN)
		{
			m_owner._0024qsC()._0024Cab();
			m_owner._0024qsC()._0024wZA(_0024qN._0024kbA());
			m_owner._0024qsC()._0024Cab();
			_0024rN = true;
		}
	}

	private void _0024RaA()
	{
		if (!_0024RN)
		{
			m_owner._0024qsC()._0024Cab();
			m_owner._0024qsC()._0024WZA(_0024qN.m_id);
			m_owner._0024qsC()._0024Cab();
			_0024RN = true;
		}
	}

	private void _0024saA()
	{
		if (!_0024sN)
		{
			m_owner._0024qsC()._0024Cab();
			m_owner._0024qsC()._0024VZA(_0024qN.m_id);
			m_owner._0024qsC()._0024Cab();
			_0024sN = true;
		}
	}

	private bool _0024SaA()
	{
		bool flag = false;
		_0024PN.Clear();
		foreach (ActorSkillBase item in m_compSkill4Char._0024fhC())
		{
			if (item._0024CSC(out var _))
			{
				if (item._0024JCA())
				{
					flag = true;
				}
				_0024PN.Add(item);
			}
		}
		if (!flag)
		{
			return false;
		}
		_0024PN.Sort((ActorSkillBase actorSkillBase2, ActorSkillBase actorSkillBase) =>
		{
			int num = actorSkillBase._0024jCA() - actorSkillBase2._0024jCA();
			return (num != 0) ? num : (actorSkillBase._0024XsC() - actorSkillBase2._0024XsC());
		});
		return true;
	}

	private long _0024taA()
	{
		return m_compBasicCtx._0024AFC() * 100000 + _0024QN++;
	}

	private void _0024TaA()
	{
		_0024rN = false;
		_0024sN = false;
		_0024RN = false;
		_0024qN = null;
	}

	public BattleGrid _0024qaC(int _1, int _1)
	{
		return m_env._0024jzc(_1, _1);
	}

	public bool _0024QaC(ref ActorSkillBase _1)
	{
		if (_0024lN >= _0024PN.Count)
		{
			return false;
		}
		_1 = _0024PN.get_Item(_0024lN++);
		return true;
	}

	public bool _0024raC(List<SkillCastPreview> _1)
	{
		if (_1 == null || !_1.Any())
		{
			DebugUtility._0024rdb("GenerateCastPredictSkillCmd skillCastPreviews Params is null or empty");
			return false;
		}
		if (_0024aiC())
		{
			DebugUtility._0024rdb("GenerateCastPredictSkillCmd already in SkillPredictState");
			return false;
		}
		SkillCastPreview skillCastPreview = _0024uaA(_1);
		ActorSkillBase actorSkillBase = m_compSkill4Char._0024thC(skillCastPreview.m_skillId);
		if (!actorSkillBase._0024JCA())
		{
			DebugUtility._0024rdb("Skill is not predict,skillId:{0}", actorSkillBase._0024XsC());
			return false;
		}
		if (!actorSkillBase._0024kCA() && !actorSkillBase._0024KCA() && !actorSkillBase._0024lCA())
		{
			DebugUtility._0024rdb("predictSkill lockTargetType is invalid skillId:{0}", actorSkillBase._0024XsC());
			return false;
		}
		_0024waA(skillCastPreview, actorSkillBase);
		_0024raA();
		return true;
	}

	private SkillCastPreview _0024uaA(List<SkillCastPreview> _1)
	{
		SkillCastPreview skillCastPreview = _1.get_Item(0);
		if (_1.Count == 1)
		{
			return skillCastPreview;
		}
		ActorSkillBase actorSkillBase = m_compSkill4Char._0024thC(skillCastPreview.m_skillId);
		switch (actorSkillBase._0024SCA())
		{
		case AITargetFlag.AITargetFlag_FirstHpValueMax:
			return _0024vaA(_1, (BattleActorChar battleActorChar) => battleActorChar._0024zFC());
		case AITargetFlag.AITargetFlag_FirstHpValueMin:
			return _0024UaA(_1, (BattleActorChar battleActorChar) => battleActorChar._0024zFC());
		case AITargetFlag.AITargetFlag_FirstHpMax:
			return _0024vaA(_1, (BattleActorChar battleActorChar) => battleActorChar.GetHpPercent());
		case AITargetFlag.AITargetFlag_FirstHpMix:
			return _0024UaA(_1, (BattleActorChar battleActorChar) => battleActorChar.GetHpPercent());
		case AITargetFlag.AITargetFlag_FirstAttackAndSpiritHighest:
			if (actorSkillBase._0024gCA() == SkillFuncType.SkillFuncType_DoubleNonNormal)
			{
				return _0024VaA(m_skillCastPreviews.Values.ToList(), (BattleActorChar battleActorChar) => (int)(long)battleActorChar.GetAttack(), (BattleActorChar battleActorChar) => (int)(long)battleActorChar.GetSpirit());
			}
			break;
		}
		return skillCastPreview;
	}

	private static SkillCastPreview _0024UaA(List<SkillCastPreview> _1, Func<BattleActorChar, int> _1)
	{
		int num = int.MaxValue;
		SkillCastPreview result = _1.get_Item(0);
		foreach (SkillCastPreview item in _1)
		{
			if (item.m_selectGrid == null)
			{
				continue;
			}
			BattleActorChar battleActorChar = item.m_selectGrid._0024JH();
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

	private static SkillCastPreview _0024vaA(List<SkillCastPreview> _1, Func<BattleActorChar, int> _1)
	{
		int num = int.MinValue;
		SkillCastPreview result = _1.get_Item(0);
		foreach (SkillCastPreview item in _1)
		{
			if (item.m_selectGrid == null)
			{
				continue;
			}
			BattleActorChar battleActorChar = item.m_selectGrid._0024JH();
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

	private static SkillCastPreview _0024VaA(List<SkillCastPreview> _1, Func<BattleActorChar, int> _1, Func<BattleActorChar, int> _1)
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
			BattleActorChar battleActorChar = item.m_selectGrid._0024JH();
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
			BattleActorChar battleActorChar2 = item2.m_selectGrid2._0024JH();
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

	public bool _0024RaC(BattleGrid _1, ActorSkillBase _1, ref List<SkillCastPreview> _1)
	{
		if (!_0024PN.Contains(_1))
		{
			DebugUtility._0024rdb("CanCastNextTurnSkill skill is invalid");
			return false;
		}
		_0024XaA(_1);
		_1 = _0024EAA(_1._0024XsC(), _1);
		return _1.Count != 0;
	}

	public bool _0024saC(ActorSkillBase _1)
	{
		if (_1 == null)
		{
			DebugUtility._0024rdb("IsPredictSkill is null");
			return false;
		}
		return _1._0024JCA();
	}

	private void _0024waA(SkillCastPreview _1, ActorSkillBase _1)
	{
		BattleActorChar battleActorChar = _1.m_selectGrid._0024JH();
		int? lockedActorId = null;
		if (battleActorChar != null)
		{
			lockedActorId = battleActorChar._0024AFC();
		}
		BattleGrid selectGrid = _1.m_selectGrid2;
		int? lockedActorId2 = null;
		if (selectGrid != null)
		{
			BattleActorChar battleActorChar2 = selectGrid._0024JH();
			if (battleActorChar2 != null)
			{
				lockedActorId2 = battleActorChar2._0024AFC();
			}
		}
		_0024qN = new SkillPredictInfo();
		_0024qN.m_id = _0024taA();
		_0024qN.m_srcActorId = m_compBasicCtx._0024AFC();
		_0024qN.m_predictedSkillId = _1.m_skillId;
		if (_1._0024kCA())
		{
			_0024qN.m_lockedActorId = lockedActorId;
			_0024qN.m_lockedActorId2 = lockedActorId2;
		}
		else if (_1._0024KCA())
		{
			_0024qN.m_lockedLocation = _1.m_selectGrid._0024DH();
			if (selectGrid != null)
			{
				_0024qN.m_lockedLocation2 = selectGrid._0024DH();
			}
		}
		else if (_1._0024lCA())
		{
			_0024qN.m_isAll = true;
		}
		_0024qN.m_castTurn = m_env._0024izC() + _1._0024LCA() + 1;
	}

	protected void _0024WaA()
	{
		if (_0024oN)
		{
			return;
		}
		_0024oN = true;
		m_stayableGrid2Costs.Clear();
		m_maxCostStayableGrids.Clear();
		int num = 0;
		IEnumerable<KeyValuePair<BattleGrid, int>> enumerable = m_compMoveable._0024wpC();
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

	protected void _0024xaA()
	{
		if (_0024ON)
		{
			return;
		}
		_0024ON = true;
		m_stayableGrid2CostsIngoreCost.Clear();
		foreach (KeyValuePair<BattleGrid, int> item in m_compMoveable._0024WpC())
		{
			m_stayableGridsIngoreCost.Add(item.Key);
			m_stayableGrid2CostsIngoreCost.Add(item.Key, item.Value);
		}
	}

	protected void _0024XaA(ActorSkillBase _1)
	{
		if (_1 == null || _0024tN.Contains(_1._0024XsC()))
		{
			return;
		}
		_0024tN.Add(_1._0024XsC());
		_0024WaA();
		BattleGrid battleGrid = m_owner._0024ssC()._0024SFC();
		if (_1._0024gCA() == SkillFuncType.SkillFuncType_SummonOnTwoPos || _1._0024gCA() == SkillFuncType.SkillFuncType_SummonFacilitieOnTwoPos)
		{
			_0024yaA(battleGrid, _1);
			return;
		}
		foreach (BattleGrid stayableGrid in m_stayableGrids)
		{
			m_compMoveable._0024cjC(stayableGrid._0024DH());
			_0024yaA(stayableGrid, _1);
		}
		m_compMoveable._0024cjC(battleGrid._0024DH(), _1: false);
	}

	private void _0024yaA(BattleGrid _1, ActorSkillBase _1)
	{
		List<BattleGridInfo4Select> list = _1._0024jtC(_1);
		SkillFuncType skillFuncType = _1._0024gCA();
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
					_0024zaA(_1, item.m_battleGrid, _1, _1: false);
					break;
				case SkillFuncType.SkillFuncType_TeleportAndCastDirSkill:
				case SkillFuncType.SkillFuncType_SelectTargetAndDir:
				case SkillFuncType.SkillFuncType_DisplaceToFacilitie:
				case SkillFuncType.SkillFuncType_TeleportAndSummonRush:
					_0024zaA(_1, item.m_battleGrid, _1, _1: true);
					break;
				case SkillFuncType.SkillFuncType_AttachBufOnTwoPos:
				case SkillFuncType.SkillFuncType_DoubleNonNormal:
					_0024aAA(_1, item.m_battleGrid, _1);
					break;
				default:
					_0024YaA(_1, item.m_battleGrid, _1);
					break;
				}
			}
		}
	}

	private void _0024YaA(BattleGrid _1, BattleGrid _1, ActorSkillBase _1)
	{
		if (_1 != null && _1._0024JH() != null && !_1._0024JH()._0024wI())
		{
			return;
		}
		long num = SkillCastPreview._0024LbA(_1, _1, _1._0024XsC());
		if (!_0024CAA(num))
		{
			BattleActorChar battleActorChar = _1._0024JH();
			if (battleActorChar != null && !m_compBasicCtx._0024GFC()._0024HiA(battleActorChar._0024FFC()))
			{
				return;
			}
			PreviewEffectableInfo previewEffectableInfo = _0024AAA(_1, _1, _1);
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
				if (m_compBasicCtx._0024GFC()._0024HiA(effectableActor._0024FFC()))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				bool flag2 = _1._0024MtC(_1, _1);
				SkillCastPreview skillCastPreview = m_env._0024Mfd();
				skillCastPreview._0024KbA((BattleActorChar)m_owner, _1, m_stayableGrid2Costs.get_Item(_1), _1, _1._0024XsC(), previewEffectableInfo, flag2);
				_0024cAA(skillCastPreview);
			}
		}
		else
		{
			DebugUtility._0024rdb("key duplicate");
		}
	}

	private bool _0024zaA(BattleGrid _1, BattleGrid _1, ActorSkillBase _1, bool _1)
	{
		if (_1 != null && _1._0024JH() != null && !_1._0024JH()._0024wI())
		{
			return false;
		}
		BattleActorChar battleActorChar = _1._0024JH();
		if (battleActorChar != null && !m_compBasicCtx._0024GFC()._0024HiA(battleActorChar._0024FFC()))
		{
			return false;
		}
		PreviewEffectableInfo _2 = _0024AAA(_1, _1, _1);
		if (!_2.m_effectableActors.Any())
		{
			return false;
		}
		bool result = false;
		bool flag = _1._0024MtC(_1, _1);
		foreach (BattleGridInfo4Select item in _1._0024VeA(_1))
		{
			if (!item.m_selectable)
			{
				continue;
			}
			BattleGrid battleGrid = item.m_battleGrid;
			long num = SkillCastPreview._0024mbA(_1, _1, battleGrid, _1._0024XsC());
			if (!_0024CAA(num))
			{
				if (_1)
				{
					_0024ZaA(_1, _1, _1, battleGrid, ref _2);
				}
				SkillCastPreview skillCastPreview = m_env._0024Mfd();
				skillCastPreview._0024lbA((BattleActorChar)m_owner, _1, m_stayableGrid2Costs.get_Item(_1), _1, battleGrid, _1._0024XsC(), _2, flag);
				_0024cAA(skillCastPreview);
				result = true;
			}
		}
		return result;
	}

	private void _0024ZaA(ActorSkillBase _1, BattleGrid _1, BattleGrid _1, BattleGrid _1, ref PreviewEffectableInfo _1)
	{
		List<BattleActorChar> list = _1._0024mtC(_1, _1, _1);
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

	private void _0024aAA(BattleGrid _1, BattleGrid _1, ActorSkillBase _1)
	{
		if (!_0024zaA(_1, _1, _1, _1: false))
		{
			_0024YaA(_1, _1, _1);
		}
	}

	private PreviewEffectableInfo _0024AAA(BattleGrid _1, BattleGrid _1, ActorSkillBase _1)
	{
		PreviewEffectableInfo previewEffectableInfo = null;
		if (!_1._0024BEA())
		{
			foreach (KeyValuePair<long, SkillCastPreview> skillCastPreview in m_skillCastPreviews)
			{
				SkillCastPreview value = skillCastPreview.Value;
				if (value.m_skillId == _1._0024XsC() && value.m_selectGrid == _1 && value.m_stayGrid == _1)
				{
					previewEffectableInfo = value.m_effectableInfo;
					break;
				}
			}
		}
		if (previewEffectableInfo == null)
		{
			previewEffectableInfo = new PreviewEffectableInfo();
			foreach (BattleActorChar item in _1._0024mtC(_1, _1))
			{
				if (item == null || item._0024wI())
				{
					previewEffectableInfo.m_effectableActors.Add(item);
				}
			}
		}
		return previewEffectableInfo;
	}

	private IEnumerable<BattleActorChar> _0024bAA(IEnumerable<SkillCastPreview> _1, Func<BattleActorChar, bool> _1 = null)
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

	private static List<BattleActorChar> _0024BAA(IEnumerable<SkillCastPreview> _1)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (SkillCastPreview item in _1)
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

	protected void _0024cAA(SkillCastPreview _1)
	{
		if (!m_skillCastPreviews.ContainsKey(_1.m_key))
		{
			m_skillCastPreviews.set_Item(_1.m_key, _1);
		}
	}

	protected bool _0024CAA(long _1)
	{
		return m_skillCastPreviews.ContainsKey(_1);
	}

	protected SkillCastPreview _0024dAA(long _1)
	{
		if (m_skillCastPreviews.TryGetValue(_1, out var value))
		{
			return value;
		}
		return null;
	}

	protected List<SkillCastPreview> _0024DAA(int _1)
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
			return _0024MN;
		}
		return list;
	}

	protected List<SkillCastPreview> _0024eAA(int _1, BattleGrid _1 = null)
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
			return _0024MN;
		}
		return list;
	}

	protected List<SkillCastPreview> _0024EAA(int _1, BattleGrid _1 = null)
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
			return _0024MN;
		}
		return list;
	}

	private IEnumerable<long> _0024fAA(IEnumerable<SkillCastPreview> _1, int _1)
	{
		if (!_1.Any())
		{
			return EnumerableEmptyRefs.EmptyLongs;
		}
		List<long> list = new List<long>();
		int num = 0;
		foreach (SkillCastPreview item in _1)
		{
			int num2 = _0024TZ(item.m_effectableInfo.m_effectableActors, _1);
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

	private IEnumerable<long> _0024FAA(IEnumerable<SkillCastPreview> _1)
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

	private IEnumerable<long> _0024gAA(IEnumerable<SkillCastPreview> _1)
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

	private IEnumerable<long> _0024GAA(IEnumerable<SkillCastPreview> _1, ActorSkillBase _1)
	{
		if (!_1.Any())
		{
			return EnumerableEmptyRefs.EmptyLongs;
		}
		int num = 0;
		List<long> list = new List<long>();
		foreach (SkillCastPreview item in _1)
		{
			int num2 = Enumerable.Count(item.m_effectableInfo.m_effectableActors, (BattleActorChar battleActorChar) => ActorSignMultHelper.GetActorSignRestraint(_1._0024HCA(), battleActorChar._0024cFC()) > 0);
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

	private IEnumerable<long> _0024hAA(IEnumerable<SkillCastPreview> _1, ActorSkillBase _1)
	{
		if (!_1.Any())
		{
			return EnumerableEmptyRefs.EmptyLongs;
		}
		int num = int.MaxValue;
		List<long> list = new List<long>();
		foreach (SkillCastPreview item in _1)
		{
			int num2 = Enumerable.Count(item.m_effectableInfo.m_effectableActors, (BattleActorChar battleActorChar) => ActorSignMultHelper.GetActorSignRestraint(_1._0024HCA(), battleActorChar._0024cFC()) > 0);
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

	public int _0024GiC()
	{
		return _0024TN;
	}

	public void _0024giC(int _1)
	{
		ConfigDataSBSectActorAiTacticInfo configDataSBSectActorAiTacticInfo = ConfigDataLoader.Instance.GetConfigDataSBSectActorAiTacticInfo(_1);
		if (configDataSBSectActorAiTacticInfo != null)
		{
			_0024TN = _1;
			if (configDataSBSectActorAiTacticInfo.BtName != BtName.BtName_Null)
			{
				_0024ZHC(configDataSBSectActorAiTacticInfo.BtName);
			}
			if (configDataSBSectActorAiTacticInfo.AiType != TeamMemberAIType.TeamMemberAIType_Default)
			{
				_0024HAA(configDataSBSectActorAiTacticInfo.AiType);
			}
		}
	}

	private void _0024HAA(TeamMemberAIType _1)
	{
		ConfigDataSBSectActorAiTacticInfo configDataSBSectActorAiTacticInfo = ConfigDataLoader.Instance.GetConfigDataSBSectActorAiTacticInfo(_0024TN);
		switch (_1)
		{
		case TeamMemberAIType.TeamMemberAIType_Guard:
		{
			Grid2D grid2D = m_compBasicCtx._0024lFC();
			if (Grid2D._0024Bfb(grid2D, Grid2D.Null) && Grid2D._0024Bfb(grid2D, Grid2D.Zero))
			{
				int num = ((configDataSBSectActorAiTacticInfo.AiTypeParam.Count > 0) ? configDataSBSectActorAiTacticInfo.AiTypeParam.get_Item(0) : 0);
				_0024CZ(grid2D.X, grid2D.Y, (int)m_compBasicCtx._0024gFC(), num);
			}
			break;
		}
		case TeamMemberAIType.TeamMemberAIType_Turret:
		{
			int num = ((configDataSBSectActorAiTacticInfo.AiTypeParam.Count > 0) ? configDataSBSectActorAiTacticInfo.AiTypeParam.get_Item(0) : 0);
			_0024BiC((int)m_compBasicCtx._0024gFC(), num);
			break;
		}
		case TeamMemberAIType.TeamMemberAIType_Dependent:
		{
			int num = ((configDataSBSectActorAiTacticInfo.AiTypeParam.Count > 0) ? configDataSBSectActorAiTacticInfo.AiTypeParam.get_Item(0) : 0);
			_0024EiC((int)m_compBasicCtx._0024gFC(), num);
			break;
		}
		default:
			DebugUtility._0024rdb("BattleActorCompAI.ChangeAiTypeByTactic not support. aiTacticId:{0} type:{1} actorId:{2} charId:{3}", _0024TN, _1, m_compBasicCtx._0024AFC(), m_compBasicCommon._0024MIC());
			break;
		}
	}

	private BattleGrid _0024iAA(IEnumerable<BattleGrid> _1)
	{
		return _0024IAA(_1, (BattleActorBase battleActorBase, BattleActorBase battleActorBase2) =>
		{
			if (battleActorBase == null || battleActorBase2 == null)
			{
				return false;
			}
			return battleActorBase != battleActorBase2 && BattleTeamTypeRelationship._0024HyA(battleActorBase._0024gFC(), battleActorBase2._0024gFC());
		});
	}

	private BattleGrid _0024IAA(IEnumerable<BattleGrid> _1, Func<BattleActorBase, BattleActorBase, bool> _1)
	{
		BattleGrid result = null;
		int num = int.MaxValue;
		foreach (BattleActorChar item in m_env._0024qUC())
		{
			if (item._0024wI() && !BattleTeamTypeRelationship._0024GyA(item) && _1((BattleActorBase)m_owner, item))
			{
				BattleGrid battleGrid = _0024jAA(_1, item._0024SFC(), out var _2);
				if (_2 < num)
				{
					num = _2;
					result = battleGrid;
				}
			}
		}
		return result;
	}

	private BattleGrid _0024jAA(IEnumerable<BattleGrid> _1, BattleGrid _1, out int _1)
	{
		BattleGrid battleGrid = _0024BN._0024SFC();
		_1 = int.MaxValue;
		BattleGrid result = null;
		foreach (BattleGrid item in _1)
		{
			m_compMoveable._0024cjC(item._0024DH());
			m_compMoveable._0024ypC(item._0024DH(), _1._0024DH(), out var _2);
			if (_1 > _2)
			{
				_1 = _2;
				result = item;
			}
		}
		m_compMoveable._0024cjC(battleGrid._0024DH(), _1: false);
		return result;
	}

	private bool _0024JAA(BattleActorBase _1, BattleActorBase _1)
	{
		if (_1 == null || _1 == null)
		{
			return false;
		}
		if (_1 == _1)
		{
			return false;
		}
		return BattleTeamTypeRelationship._0024HyA(_1._0024gFC(), _1._0024gFC());
	}
}
