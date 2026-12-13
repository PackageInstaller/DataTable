using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4SeflBuildSect : Battle4MultiPlayer
{
	public List<SBSectDefenceOrganInfo> m_defenceOrgans;

	public Battle4SeflBuildSect(List<SBSectDefenceOrganInfo> _1, IPropertiesCalculaterPool _1 = null)
		: base(BattleType.BattleType_SelfBuildSect, _1)
	{
		m_defenceOrgans = _1;
	}

	public Battle4SeflBuildSect(BattleRecordExtraInfo _1, IPropertiesCalculaterPool _1 = null)
		: base(BattleType.BattleType_SelfBuildSect, _1)
	{
		if (_1 != null && _1 is BattleRecordSBSectExtraInfo battleRecordSBSectExtraInfo)
		{
			m_defenceOrgans = battleRecordSBSectExtraInfo.m_defenceOrgans;
		}
	}

	protected override BattleCompRebuild _0024hyC(BattleRecord _1, bool _1, bool _1, bool _1, bool _1 = false)
	{
		return new BattleCompRebuildSelfBuildSect(this, _1, _1, _1, _1, _1);
	}

	public override void _0024uzC(bool _1)
	{
		m_compReferee._0024KVC(_1);
	}

	public override bool _0024XXC()
	{
		return true;
	}

	protected override BattleCompFormationSetupBase _0024VXC()
	{
		return new BattleCompFormationSetup4SelfBuildSect(this, m_playerTeamInitFormations, m_defenceOrgans);
	}

	protected override BattleCompFightBase _0024wXC()
	{
		return new BattleCompFight4MultiPlayerPVE(this, m_formationConfirmTimeout);
	}
}
