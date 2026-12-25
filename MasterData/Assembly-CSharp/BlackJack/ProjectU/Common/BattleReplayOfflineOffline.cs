using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleReplayOfflineOffline : IBattleReplayOffline
{
	private BattleType _0024oXA;

	private BattleRecord _0024OXA;

	private ArenaBattleCreateInfo _0024pXA;

	private bool _0024PXA;

	private bool _0024qXA;

	private BattleBase _0024QXA;

	public BattleReplayOfflineOffline(BattleRecord p1)
	{
		_0024OXA = p1._0024gid();
	}

	public bool _0024Lob(BattleType p1, ArenaBattleCreateInfo p2, bool p3, bool p4, out BattleBase p5)
	{
		p5 = null;
		_0024pXA = p2;
		_0024PXA = p3;
		_0024qXA = p4;
		_0024oXA = p1;
		p5 = _0024mob(p1, _0024OXA, null, p2, p3, p4);
		if (p5 == null)
		{
			DebugUtility._0024WDb("create battle failed");
			return false;
		}
		_0024QXA = p5;
		return true;
	}

	protected static BattleBase _0024mob(BattleType p1, BattleRecord p2, IPropertiesCalculaterPool p3 = null, ArenaBattleCreateInfo p4 = null, bool p5 = false, bool p6 = false)
	{
		BattleBase battleBase;
		switch (p1)
		{
		case BattleType.BattleType_WayPointEvent:
		case BattleType.BattleType_WayPointRandomEvent:
		case BattleType.BattleType_Rift:
		case BattleType.BattleType_Level:
			battleBase = new Battle4SinglePlayer(p3);
			break;
		case BattleType.BattleType_ArenaAttack:
			battleBase = new Battle4PVEArena(p4.ArenaBattleId, p4.IsAutoBattle, p3);
			break;
		case BattleType.BattleType_GuildBattlePveMonster:
			battleBase = new Battle4SinglePlayer(p3);
			break;
		case BattleType.BattleType_GuildBattlePveHero:
		case BattleType.BattleType_GuildBattleAttack:
			battleBase = new Battle4GuildBattle(p1, p3);
			break;
		case BattleType.BattleType_PVP:
			battleBase = new Battle4PVPOnline(p3);
			break;
		case BattleType.BattleType_GMTest:
			battleBase = new Battle4GMTest(p3);
			break;
		case BattleType.BattleType_RelicBattle:
			battleBase = new Battle4Relic(p2.m_extraInfo, p3);
			break;
		case BattleType.BattleType_CTriditionalStyle:
			battleBase = new Battle4CTriditionalStyle(p2.m_extraInfo, p3);
			break;
		case BattleType.BattleType_SixXuanXu:
			battleBase = new Battle4SixXuanXu(p2.m_extraInfo, p3);
			break;
		case BattleType.BattleType_MajorBattleField:
			battleBase = new Battle4MajorBattleField(p2.m_extraInfo, p3);
			break;
		case BattleType.BattleType_JiuRuPro:
			battleBase = new Battle4JiuRuPro(p3);
			break;
		default:
			battleBase = new Battle4SinglePlayer(p3);
			break;
		}
		BattleBeginInfo p7 = new BattleBeginInfo
		{
			m_randomSeed = p2.m_randomSeed
		};
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p2.m_battleSceneId);
		BattleInitInfo p8 = BattleInitInfoHelper._0024DzA(p2, configDataBattleSceneInfo, null, null, p7, p5, p6);
		battleBase._0024fDd(p2, p5, p6);
		if (!battleBase._0024CDd(p8))
		{
			return null;
		}
		return battleBase;
	}

	public bool _0024Akd(out BattleBase p1)
	{
		p1 = null;
		int num = _0024nob();
		int num2 = _0024Nob();
		if (num >= num2)
		{
			DebugUtility._0024wDb("replay finish, currIndex={0} maxIndex={1}", num, num2);
			return false;
		}
		p1 = _0024mob(_0024oXA, _0024OXA, null, _0024pXA, _0024PXA, _0024qXA);
		_0024QXA = p1;
		_0024Mob(-1, num + 1);
		return true;
	}

	public bool _0024bkd(out BattleBase p1)
	{
		p1 = null;
		int num = _0024nob();
		int num2 = _0024Nob();
		if (num >= num2)
		{
			DebugUtility._0024wDb("replay finish, currIndex={0} maxIndex={1}", num, num2);
			return false;
		}
		int num3 = 0;
		if (num >= 0)
		{
			num3 = _0024OXA._0024Ffb(num).m_extraInfo.m_curTurn;
		}
		int p2 = 0;
		for (int num4 = _0024OXA.m_fightCmdList.Count - 1; num4 >= 0; num4--)
		{
			if (_0024OXA.m_fightCmdList.get_Item(num4).m_extraInfo.m_curTurn == num3)
			{
				p2 = num4;
				break;
			}
		}
		p1 = _0024mob(_0024oXA, _0024OXA, null, _0024pXA, _0024PXA, _0024qXA);
		_0024QXA = p1;
		_0024Mob(-1, p2);
		return true;
	}

	public bool _0024Bkd(out BattleBase p1)
	{
		p1 = null;
		int num = _0024nob();
		if (num < 0)
		{
			DebugUtility._0024wDb("replay not start, currIndex={0}", num);
			return false;
		}
		p1 = _0024mob(_0024oXA, _0024OXA, null, _0024pXA, _0024PXA, _0024qXA);
		_0024QXA = p1;
		_0024Mob(-1, num - 1);
		return true;
	}

	public bool _0024ckd(out BattleBase p1)
	{
		p1 = null;
		int num = _0024nob();
		if (num < 0)
		{
			DebugUtility._0024wDb("replay not start, currIndex={0}", num);
			return false;
		}
		int num2 = -1;
		if (num >= 0)
		{
			num2 = _0024OXA._0024Ffb(num).m_extraInfo.m_curTurn - 1;
		}
		int p2 = -1;
		if (num2 == -1)
		{
			p2 = -1;
		}
		else
		{
			for (int num3 = _0024OXA.m_fightCmdList.Count - 1; num3 >= 0; num3--)
			{
				if (_0024OXA.m_fightCmdList.get_Item(num3).m_extraInfo.m_curTurn == num2)
				{
					p2 = num3;
					break;
				}
			}
		}
		p1 = _0024mob(_0024oXA, _0024OXA, null, _0024pXA, _0024PXA, _0024qXA);
		_0024QXA = p1;
		_0024Mob(-1, p2);
		return true;
	}

	protected void _0024Mob(int p1, int p2)
	{
		_0024QXA._0024tyA(p1, p2);
		DebugUtility._0024VDb("SetFightCmdIndex, currCmdIndex={0} expendEndCmdIndex={1}", p1, p2);
	}

	protected int _0024nob()
	{
		return _0024QXA._0024TyA();
	}

	protected int _0024Nob()
	{
		return _0024QXA._0024uyA();
	}

	protected int _0024oob()
	{
		return _0024QXA._0024UyA();
	}
}
