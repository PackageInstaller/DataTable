using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompFormationSetup4SelfBuildSect : BattleCompFormationSetup4MultiPlayerPVE
{
	public List<SBSectDefenceOrganInfo> m_defenceOrgans;

	public BattleCompFormationSetup4SelfBuildSect(IBattleCompOwner p1, List<PlayerTeamBattleFormationInfo> p2, List<SBSectDefenceOrganInfo> p3)
		: base(p1, p2, p3: false)
	{
		m_defenceOrgans = p3;
	}

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		_0024bZA();
		return true;
	}

	private void _0024bZA()
	{
		if (m_defenceOrgans == null || m_defenceOrgans.Count == 0)
		{
			return;
		}
		int p = 0;
		BattleTeamBase battleTeamBase = m_compActorContainer._0024mVC(BattleTeamType.TeamB);
		if (battleTeamBase != null)
		{
			p = battleTeamBase._0024vHA();
		}
		foreach (SBSectDefenceOrganInfo defenceOrgan in m_defenceOrgans)
		{
			ConfigDataSelfBuildSectOrganLevelInfo configDataSelfBuildSectOrganLevelInfo = SelfBuildSectHelper._0024dmb(defenceOrgan.Id, defenceOrgan.Level);
			if (configDataSelfBuildSectOrganLevelInfo.CharacterId != 0)
			{
				_0024BZA(defenceOrgan, configDataSelfBuildSectOrganLevelInfo.CharacterId);
			}
			else if (configDataSelfBuildSectOrganLevelInfo.FacilitieId != 0)
			{
				_0024cZA(defenceOrgan, configDataSelfBuildSectOrganLevelInfo.FacilitieId, p);
			}
		}
		_0024CZA().m_defenceOrgans.AddRange(m_defenceOrgans);
	}

	private void _0024BZA(SBSectDefenceOrganInfo p1, int p2)
	{
		BattleActorBase battleActorBase = m_compActorContainer._0024BwC(BattleActorSourceType.Formation, BattleTeamType.TeamBNpc, 0, p2, 1, 10000, null, p1.Position, p1.ActorId);
		if (battleActorBase == null)
		{
			throw new Exception($"BattleCompFormationSetup4SelfBuildSect::CreateOrganNpc error, charId:{p2} pos:{p1.Position}");
		}
		(battleActorBase as BattleActorChar)._0024WKC(p1.Id, p1.Level);
		if (p1.ActorId == 0)
		{
			p1.ActorId = battleActorBase._0024wgC();
		}
		m_compActorContainer._0024HwC(p1.ActorId);
	}

	private void _0024cZA(SBSectDefenceOrganInfo p1, int p2, int p3)
	{
		BattleActorFacilitie battleActorFacilitie = m_compActorContainer._0024cVC(BattleActorSourceType.Formation, p3, p2, 10000, p1.Position, BattleDir.BattleDir_Up, p1.ActorId);
		if (battleActorFacilitie == null)
		{
			throw new Exception($"BattleCompFormationSetup4SelfBuildSect::CreateOrganFacility error, facilitieId:{p2} pos:{p1.Position}");
		}
		battleActorFacilitie._0024WKC(p1.Id, p1.Level);
		if (p1.ActorId == 0)
		{
			p1.ActorId = battleActorFacilitie._0024wgC();
		}
		m_compActorContainer._0024HwC(p1.ActorId);
	}

	private BattleRecordSBSectExtraInfo _0024CZA()
	{
		if (m_compRecord._0024YBd().m_extraInfo == null)
		{
			m_compRecord._0024YBd().m_extraInfo = new BattleRecordSBSectExtraInfo();
		}
		return m_compRecord._0024YBd().m_extraInfo as BattleRecordSBSectExtraInfo;
	}
}
