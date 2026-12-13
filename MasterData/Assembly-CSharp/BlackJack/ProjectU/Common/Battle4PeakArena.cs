using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4PeakArena(BattleType _1, IPropertiesCalculaterPool _1 = null) : Battle4MultiPlayer(_1, _1)
{
	protected int m_battleMode;

	protected int m_battleIndex;

	protected int m_battleMatchId = -1;

	protected ulong m_liveRoomId;

	protected override IBattleCompBanPick _0024OCd(BattleInitInfo _1)
	{
		return BattleCompBanPick._0024LmA(_1.m_battleParams, this);
	}

	public override void _0024sed()
	{
		m_compController._0024sDC();
	}

	protected override BattleCompReferee _0024lCd()
	{
		return new BattleCompPeakArenaReferee(this);
	}

	public override int _0024Sed()
	{
		return m_battleMode;
	}

	public int _0024azA()
	{
		return m_battleIndex;
	}

	public int _0024AzA()
	{
		return m_battleMatchId;
	}

	public ulong _0024bzA()
	{
		return m_liveRoomId;
	}

	public override long _0024ted()
	{
		if (m_compBanPick != null)
		{
			long num = m_compBanPick._0024JxC();
			if (num > 0)
			{
				return num;
			}
		}
		return m_startTime + m_compFormationSetup._0024aXC();
	}

	public override void _0024Ted(string _1, List<CharInstanceInfo> _1)
	{
		if (_0024RCd() is BattleCompFormationSetupPeakArena battleCompFormationSetupPeakArena)
		{
			battleCompFormationSetupPeakArena._0024aNA(_1, _1);
		}
	}

	protected override BattleCompFightBase _0024ycd()
	{
		return new BattleCompFight4PeakArena(this, m_playerTeamInputTimeout);
	}

	protected override bool _0024bCd(BattleInitInfo _1)
	{
		if (_1.m_battleParams.Count > 0)
		{
			m_battleMode = _1.m_battleParams.get_Item(0);
			if (_1.m_battleParams.Count > 1)
			{
				m_battleIndex = _1.m_battleParams.get_Item(1);
			}
			if (_1.m_battleParams.Count > 2)
			{
				m_battleMatchId = _1.m_battleParams.get_Item(2);
			}
			if (_1.m_battleParams.Count > 4)
			{
				ulong num = (uint)_1.m_battleParams.get_Item(3);
				ulong num2 = (uint)_1.m_battleParams.get_Item(4);
				m_liveRoomId = (num << 32) | num2;
			}
		}
		return base._0024bCd(_1);
	}

	protected override BattleCompController _0024kCd()
	{
		return new BattleCompControllerPeakArena(this);
	}

	protected override BattleCompFormationSetupBase _0024Xcd()
	{
		return new BattleCompFormationSetupPeakArena(this, m_playerTeamInitFormations, m_formationConfirmTimeout);
	}
}
