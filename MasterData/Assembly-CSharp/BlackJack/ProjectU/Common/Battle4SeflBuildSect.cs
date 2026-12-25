using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4SeflBuildSect : Battle4MultiPlayer
{
	public List<SBSectDefenceOrganInfo> m_defenceOrgans;

	public Battle4SeflBuildSect(List<SBSectDefenceOrganInfo> p1, IPropertiesCalculaterPool p2 = null)
		: base(BattleType.BattleType_SelfBuildSect, p2)
	{
		m_defenceOrgans = p1;
	}

	public Battle4SeflBuildSect(BattleRecordExtraInfo p1, IPropertiesCalculaterPool p2 = null)
		: base(BattleType.BattleType_SelfBuildSect, p2)
	{
		if (p1 != null && p1 is BattleRecordSBSectExtraInfo battleRecordSBSectExtraInfo)
		{
			m_defenceOrgans = battleRecordSBSectExtraInfo.m_defenceOrgans;
		}
	}

	protected override BattleCompRebuild _0024lDd(BattleRecord p1, bool p2, bool p3, bool p4, bool p5 = false)
	{
		return new BattleCompRebuildSelfBuildSect(this, p1, p2, p3, p4, p5);
	}

	public override void _0024yEd(bool p1)
	{
		m_compReferee._0024Nbd(p1);
	}

	public override bool _0024BDd()
	{
		return true;
	}

	protected override BattleCompFormationSetupBase _0024Zdd()
	{
		return new BattleCompFormationSetup4SelfBuildSect(this, m_playerTeamInitFormations, m_defenceOrgans);
	}

	protected override BattleCompFightBase _0024aDd()
	{
		return new BattleCompFight4MultiPlayerPVE(this, m_formationConfirmTimeout);
	}
}
