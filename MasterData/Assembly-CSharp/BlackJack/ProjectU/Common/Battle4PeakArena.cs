using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4PeakArena(BattleType p1, IPropertiesCalculaterPool p2 = null) : Battle4MultiPlayer(p1, p2)
{
	protected int m_battleMode;

	protected int m_battleIndex;

	protected int m_battleMatchId = -1;

	protected ulong m_liveRoomId;

	protected override IBattleCompBanPick _0024QDd(BattleInitInfo p1)
	{
		return BattleCompBanPick._0024BMA(p1.m_battleParams, this);
	}

	public override void _0024ufd()
	{
		m_compController._0024nEC();
	}

	protected override BattleCompReferee _0024nDd()
	{
		return new BattleCompPeakArenaReferee(this);
	}

	public override int _0024Ufd()
	{
		return m_battleMode;
	}

	public int _0024EZA()
	{
		return m_battleIndex;
	}

	public int _0024fZA()
	{
		return m_battleMatchId;
	}

	public ulong _0024FZA()
	{
		return m_liveRoomId;
	}

	public override long _0024vfd()
	{
		if (m_compBanPick != null)
		{
			long num = m_compBanPick._0024kyC();
			if (num > 0)
			{
				return num;
			}
		}
		return m_startTime + m_compFormationSetup._0024AYC();
	}

	public override void _0024Vfd(string p1, List<CharInstanceInfo> p2)
	{
		if (_0024TDd() is BattleCompFormationSetupPeakArena battleCompFormationSetupPeakArena)
		{
			battleCompFormationSetupPeakArena._0024qNA(p1, p2);
		}
	}

	protected override BattleCompFightBase _0024aDd()
	{
		return new BattleCompFight4PeakArena(this, m_playerTeamInputTimeout);
	}

	protected override bool _0024dDd(BattleInitInfo p1)
	{
		if (p1.m_battleParams.Count > 0)
		{
			m_battleMode = p1.m_battleParams.get_Item(0);
			if (p1.m_battleParams.Count > 1)
			{
				m_battleIndex = p1.m_battleParams.get_Item(1);
			}
			if (p1.m_battleParams.Count > 2)
			{
				m_battleMatchId = p1.m_battleParams.get_Item(2);
			}
			if (p1.m_battleParams.Count > 4)
			{
				ulong num = (uint)p1.m_battleParams.get_Item(3);
				ulong num2 = (uint)p1.m_battleParams.get_Item(4);
				m_liveRoomId = (num << 32) | num2;
			}
		}
		return base._0024dDd(p1);
	}

	protected override BattleCompController _0024mDd()
	{
		return new BattleCompControllerPeakArena(this);
	}

	protected override BattleCompFormationSetupBase _0024Zdd()
	{
		return new BattleCompFormationSetupPeakArena(this, m_playerTeamInitFormations, m_formationConfirmTimeout);
	}
}
