using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleReplayOfflineOffline : IBattleReplayOffline
{
	private BattleType _0024SxA;

	private BattleRecord _0024txA;

	private ArenaBattleCreateInfo _0024TxA;

	private bool _0024uxA;

	private bool _0024UxA;

	private BattleBase _0024vxA;

	public BattleReplayOfflineOffline(BattleRecord _1)
	{
		_0024txA = _1._0024ehd();
	}

	public bool _0024FNb(BattleType _1, ArenaBattleCreateInfo _1, bool _1, bool _1, out BattleBase _1)
	{
		_1 = null;
		_0024TxA = _1;
		_0024uxA = _1;
		_0024UxA = _1;
		_0024SxA = _1;
		_1 = _0024gNb(_1, _0024txA, null, _1, _1, _1);
		if (_1 == null)
		{
			DebugUtility._0024rdb("create battle failed");
			return false;
		}
		_0024vxA = _1;
		return true;
	}

	protected static BattleBase _0024gNb(BattleType _1, BattleRecord _1, IPropertiesCalculaterPool _1 = null, ArenaBattleCreateInfo _1 = null, bool _1 = false, bool _1 = false)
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
		BattleInitInfo battleInitInfo = BattleInitInfoHelper._0024jYA(_1, configDataBattleSceneInfo, null, null, battleBeginInfo, _1, _1);
		battleBase._0024dCd(_1, _1, _1);
		if (!battleBase._0024ACd(battleInitInfo))
		{
			return null;
		}
		return battleBase;
	}

	public bool _0024YId(out BattleBase _1)
	{
		_1 = null;
		int num = _0024hNb();
		int num2 = _0024HNb();
		if (num >= num2)
		{
			DebugUtility._0024Qdb("replay finish, currIndex={0} maxIndex={1}", num, num2);
			return false;
		}
		_1 = _0024gNb(_0024SxA, _0024txA, null, _0024TxA, _0024uxA, _0024UxA);
		_0024vxA = _1;
		_0024GNb(-1, num + 1);
		return true;
	}

	public bool _0024zId(out BattleBase _1)
	{
		_1 = null;
		int num = _0024hNb();
		int num2 = _0024HNb();
		if (num >= num2)
		{
			DebugUtility._0024Qdb("replay finish, currIndex={0} maxIndex={1}", num, num2);
			return false;
		}
		int num3 = 0;
		if (num >= 0)
		{
			num3 = _0024txA._0024Zeb(num).m_extraInfo.m_curTurn;
		}
		int num4 = 0;
		for (int num5 = _0024txA.m_fightCmdList.Count - 1; num5 >= 0; num5--)
		{
			if (_0024txA.m_fightCmdList.get_Item(num5).m_extraInfo.m_curTurn == num3)
			{
				num4 = num5;
				break;
			}
		}
		_1 = _0024gNb(_0024SxA, _0024txA, null, _0024TxA, _0024uxA, _0024UxA);
		_0024vxA = _1;
		_0024GNb(-1, num4);
		return true;
	}

	public bool _0024ZId(out BattleBase _1)
	{
		_1 = null;
		int num = _0024hNb();
		if (num < 0)
		{
			DebugUtility._0024Qdb("replay not start, currIndex={0}", num);
			return false;
		}
		_1 = _0024gNb(_0024SxA, _0024txA, null, _0024TxA, _0024uxA, _0024UxA);
		_0024vxA = _1;
		_0024GNb(-1, num - 1);
		return true;
	}

	public bool _0024ajd(out BattleBase _1)
	{
		_1 = null;
		int num = _0024hNb();
		if (num < 0)
		{
			DebugUtility._0024Qdb("replay not start, currIndex={0}", num);
			return false;
		}
		int num2 = -1;
		if (num >= 0)
		{
			num2 = _0024txA._0024Zeb(num).m_extraInfo.m_curTurn - 1;
		}
		int num3 = -1;
		if (num2 == -1)
		{
			num3 = -1;
		}
		else
		{
			for (int num4 = _0024txA.m_fightCmdList.Count - 1; num4 >= 0; num4--)
			{
				if (_0024txA.m_fightCmdList.get_Item(num4).m_extraInfo.m_curTurn == num2)
				{
					num3 = num4;
					break;
				}
			}
		}
		_1 = _0024gNb(_0024SxA, _0024txA, null, _0024TxA, _0024uxA, _0024UxA);
		_0024vxA = _1;
		_0024GNb(-1, num3);
		return true;
	}

	protected void _0024GNb(int _1, int _1)
	{
		_0024vxA._0024zXA(_1, _1);
		DebugUtility._0024qdb("SetFightCmdIndex, currCmdIndex={0} expendEndCmdIndex={1}", _1, _1);
	}

	protected int _0024hNb()
	{
		return _0024vxA._0024ZXA();
	}

	protected int _0024HNb()
	{
		return _0024vxA._0024ayA();
	}

	protected int _0024iNb()
	{
		return _0024vxA._0024AyA();
	}
}
