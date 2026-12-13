using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompFormationSetup4SelfBuildSect : BattleCompFormationSetup4MultiPlayerPVE
{
	public List<SBSectDefenceOrganInfo> m_defenceOrgans;

	public BattleCompFormationSetup4SelfBuildSect(IBattleCompOwner _1, List<PlayerTeamBattleFormationInfo> _1, List<SBSectDefenceOrganInfo> _1)
		: base(_1, _1, _1: false)
	{
		m_defenceOrgans = _1;
	}

	public override bool _0024FqC()
	{
		if (!base._0024FqC())
		{
			return false;
		}
		_0024vYA();
		return true;
	}

	private void _0024vYA()
	{
		if (m_defenceOrgans == null || m_defenceOrgans.Count == 0)
		{
			return;
		}
		int num = 0;
		BattleTeamBase battleTeamBase = m_compActorContainer._0024jqC(BattleTeamType.TeamB);
		if (battleTeamBase != null)
		{
			num = battleTeamBase._0024JHA();
		}
		foreach (SBSectDefenceOrganInfo defenceOrgan in m_defenceOrgans)
		{
			ConfigDataSelfBuildSectOrganLevelInfo configDataSelfBuildSectOrganLevelInfo = SelfBuildSectHelper._0024Tlb(defenceOrgan.Id, defenceOrgan.Level);
			if (configDataSelfBuildSectOrganLevelInfo.CharacterId != 0)
			{
				_0024VYA(defenceOrgan, configDataSelfBuildSectOrganLevelInfo.CharacterId);
			}
			else if (configDataSelfBuildSectOrganLevelInfo.FacilitieId != 0)
			{
				_0024wYA(defenceOrgan, configDataSelfBuildSectOrganLevelInfo.FacilitieId, num);
			}
		}
		_0024WYA().m_defenceOrgans.AddRange(m_defenceOrgans);
	}

	private void _0024VYA(SBSectDefenceOrganInfo _1, int _1)
	{
		BattleActorBase battleActorBase = m_compActorContainer._0024YqC(BattleActorSourceType.Formation, BattleTeamType.TeamBNpc, 0, _1, 1, 10000, null, _1.Position, _1.ActorId);
		if (battleActorBase == null)
		{
			throw new Exception($"BattleCompFormationSetup4SelfBuildSect::CreateOrganNpc error, charId:{_1} pos:{_1.Position}");
		}
		(battleActorBase as BattleActorChar)._0024CFC(_1.Id, _1.Level);
		if (_1.ActorId == 0)
		{
			_1.ActorId = battleActorBase._0024EbC();
		}
		m_compActorContainer._0024EQC(_1.ActorId);
	}

	private void _0024wYA(SBSectDefenceOrganInfo _1, int _1, int _1)
	{
		BattleActorFacilitie battleActorFacilitie = m_compActorContainer._0024zPC(BattleActorSourceType.Formation, _1, _1, 10000, _1.Position, BattleDir.BattleDir_Up, _1.ActorId);
		if (battleActorFacilitie == null)
		{
			throw new Exception($"BattleCompFormationSetup4SelfBuildSect::CreateOrganFacility error, facilitieId:{_1} pos:{_1.Position}");
		}
		battleActorFacilitie._0024CFC(_1.Id, _1.Level);
		if (_1.ActorId == 0)
		{
			_1.ActorId = battleActorFacilitie._0024EbC();
		}
		m_compActorContainer._0024EQC(_1.ActorId);
	}

	private BattleRecordSBSectExtraInfo _0024WYA()
	{
		if (m_compRecord._0024VwC().m_extraInfo == null)
		{
			m_compRecord._0024VwC().m_extraInfo = new BattleRecordSBSectExtraInfo();
		}
		return m_compRecord._0024VwC().m_extraInfo as BattleRecordSBSectExtraInfo;
	}
}
