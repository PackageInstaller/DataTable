using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleReplayOfflineOffline : IBattleReplayOffline
{
	private BattleType _0024BVA;

	private BattleRecord _0024cVA;

	private ArenaBattleCreateInfo _0024CVA;

	private bool _0024dVA;

	private bool _0024DVA;

	private BattleBase _0024eVA;

	public BattleReplayOfflineOffline(BattleRecord _1)
	{
		_0024cVA = _1._0024cCd();
	}

	public bool _0024cNb(BattleType _1, ArenaBattleCreateInfo _1, bool _1, bool _1, out BattleBase _1)
	{
		_1 = null;
		_0024CVA = _1;
		_0024dVA = _1;
		_0024DVA = _1;
		_0024BVA = _1;
		_1 = _0024CNb(_1, _0024cVA, null, _1, _1, _1);
		if (_1 == null)
		{
			DebugUtility._0024Pdb("create battle failed");
			return false;
		}
		_0024eVA = _1;
		return true;
	}

	protected static BattleBase _0024CNb(BattleType _1, BattleRecord _1, IPropertiesCalculaterPool _1 = null, ArenaBattleCreateInfo _1 = null, bool _1 = false, bool _1 = false)
	{
		BattleBase battleBase;
		switch (_1)
		{
		case BattleType.BattleType_WayPointEvent:
		case BattleType.BattleType_WayPointRandomEvent:
		case BattleType.BattleType_Rift:
		case BattleType.BattleType_Level:
			battleBase = new Battle4SinglePlayer(_1);
			break;
		case BattleType.BattleType_ArenaAttack:
			battleBase = new Battle4PVEArena(_1.ArenaBattleId, _1.IsAutoBattle, _1);
			break;
		case BattleType.BattleType_GuildBattlePveMonster:
			battleBase = new Battle4SinglePlayer(_1);
			break;
		case BattleType.BattleType_GuildBattlePveHero:
		case BattleType.BattleType_GuildBattleAttack:
			battleBase = new Battle4GuildBattle(_1, _1);
			break;
		case BattleType.BattleType_PVP:
			battleBase = new Battle4PVPOnline(_1);
			break;
		case BattleType.BattleType_GMTest:
			battleBase = new Battle4GMTest(_1);
			break;
		case BattleType.BattleType_RelicBattle:
			battleBase = new Battle4Relic(_1.m_extraInfo, _1);
			break;
		case BattleType.BattleType_CTriditionalStyle:
			battleBase = new Battle4CTriditionalStyle(_1.m_extraInfo, _1);
			break;
		case BattleType.BattleType_SixXuanXu:
			battleBase = new Battle4SixXuanXu(_1.m_extraInfo, _1);
			break;
		case BattleType.BattleType_JiuRuPro:
			battleBase = new Battle4JiuRuPro(_1);
			break;
		default:
			battleBase = new Battle4SinglePlayer(_1);
			break;
		}
		BattleBeginInfo battleBeginInfo = new BattleBeginInfo
		{
			m_randomSeed = _1.m_randomSeed
		};
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1.m_battleSceneId);
		BattleInitInfo battleInitInfo = BattleInitInfoHelper._0024iYA(_1, configDataBattleSceneInfo, null, null, battleBeginInfo, _1, _1);
		battleBase._0024byC(_1, _1, _1);
		if (!battleBase._0024YXC(battleInitInfo))
		{
			return null;
		}
		return battleBase;
	}

	public bool _0024Wed(out BattleBase _1)
	{
		_1 = null;
		int num = _0024DNb();
		int num2 = _0024eNb();
		if (num >= num2)
		{
			DebugUtility._0024pdb("replay finish, currIndex={0} maxIndex={1}", num, num2);
			return false;
		}
		_1 = _0024CNb(_0024BVA, _0024cVA, null, _0024CVA, _0024dVA, _0024DVA);
		_0024eVA = _1;
		_0024dNb(-1, num + 1);
		return true;
	}

	public bool _0024xed(out BattleBase _1)
	{
		_1 = null;
		int num = _0024DNb();
		int num2 = _0024eNb();
		if (num >= num2)
		{
			DebugUtility._0024pdb("replay finish, currIndex={0} maxIndex={1}", num, num2);
			return false;
		}
		int num3 = 0;
		if (num >= 0)
		{
			num3 = _0024cVA._0024yeb(num).m_extraInfo.m_curTurn;
		}
		int num4 = 0;
		for (int num5 = _0024cVA.m_fightCmdList.Count - 1; num5 >= 0; num5--)
		{
			if (_0024cVA.m_fightCmdList.get_Item(num5).m_extraInfo.m_curTurn == num3)
			{
				num4 = num5;
				break;
			}
		}
		_1 = _0024CNb(_0024BVA, _0024cVA, null, _0024CVA, _0024dVA, _0024DVA);
		_0024eVA = _1;
		_0024dNb(-1, num4);
		return true;
	}

	public bool _0024Xed(out BattleBase _1)
	{
		_1 = null;
		int num = _0024DNb();
		if (num < 0)
		{
			DebugUtility._0024pdb("replay not start, currIndex={0}", num);
			return false;
		}
		_1 = _0024CNb(_0024BVA, _0024cVA, null, _0024CVA, _0024dVA, _0024DVA);
		_0024eVA = _1;
		_0024dNb(-1, num - 1);
		return true;
	}

	public bool _0024yed(out BattleBase _1)
	{
		_1 = null;
		int num = _0024DNb();
		if (num < 0)
		{
			DebugUtility._0024pdb("replay not start, currIndex={0}", num);
			return false;
		}
		int num2 = -1;
		if (num >= 0)
		{
			num2 = _0024cVA._0024yeb(num).m_extraInfo.m_curTurn - 1;
		}
		int num3 = -1;
		if (num2 == -1)
		{
			num3 = -1;
		}
		else
		{
			for (int num4 = _0024cVA.m_fightCmdList.Count - 1; num4 >= 0; num4--)
			{
				if (_0024cVA.m_fightCmdList.get_Item(num4).m_extraInfo.m_curTurn == num2)
				{
					num3 = num4;
					break;
				}
			}
		}
		_1 = _0024CNb(_0024BVA, _0024cVA, null, _0024CVA, _0024dVA, _0024DVA);
		_0024eVA = _1;
		_0024dNb(-1, num3);
		return true;
	}

	protected void _0024dNb(int _1, int _1)
	{
		_0024eVA._0024XXA(_1, _1);
		DebugUtility._0024Odb("SetFightCmdIndex, currCmdIndex={0} expendEndCmdIndex={1}", _1, _1);
	}

	protected int _0024DNb()
	{
		return _0024eVA._0024yXA();
	}

	protected int _0024eNb()
	{
		return _0024eVA._0024YXA();
	}

	protected int _0024ENb()
	{
		return _0024eVA._0024zXA();
	}
}
