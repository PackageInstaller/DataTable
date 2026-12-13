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

	public override bool _0024iUC()
	{
		if (!base._0024iUC())
		{
			return false;
		}
		_0024WYA();
		return true;
	}

	private void _0024WYA()
	{
		if (m_defenceOrgans == null || m_defenceOrgans.Count == 0)
		{
			return;
		}
		int num = 0;
		BattleTeamBase battleTeamBase = m_compActorContainer._0024LUC(BattleTeamType.TeamB);
		if (battleTeamBase != null)
		{
			num = battleTeamBase._0024GHA();
		}
		foreach (SBSectDefenceOrganInfo defenceOrgan in m_defenceOrgans)
		{
			ConfigDataSelfBuildSectOrganLevelInfo configDataSelfBuildSectOrganLevelInfo = SelfBuildSectHelper._0024xlb(defenceOrgan.Id, defenceOrgan.Level);
			if (configDataSelfBuildSectOrganLevelInfo.CharacterId != 0)
			{
				_0024xYA(defenceOrgan, configDataSelfBuildSectOrganLevelInfo.CharacterId);
			}
			else if (configDataSelfBuildSectOrganLevelInfo.FacilitieId != 0)
			{
				_0024XYA(defenceOrgan, configDataSelfBuildSectOrganLevelInfo.FacilitieId, num);
			}
		}
		_0024yYA().m_defenceOrgans.AddRange(m_defenceOrgans);
	}

	private void _0024xYA(SBSectDefenceOrganInfo _1, int _1)
	{
		BattleActorBase battleActorBase = m_compActorContainer._0024bvC(BattleActorSourceType.Formation, BattleTeamType.TeamBNpc, 0, _1, 1, 10000, null, _1.Position, _1.ActorId);
		if (battleActorBase == null)
		{
			throw new Exception($"BattleCompFormationSetup4SelfBuildSect::CreateOrganNpc error, charId:{_1} pos:{_1.Position}");
		}
		(battleActorBase as BattleActorChar)._0024zJC(_1.Id, _1.Level);
		if (_1.ActorId == 0)
		{
			_1.ActorId = battleActorBase._0024AFC();
		}
		m_compActorContainer._0024hvC(_1.ActorId);
	}

	private void _0024XYA(SBSectDefenceOrganInfo _1, int _1, int _1)
	{
		BattleActorFacilitie battleActorFacilitie = m_compActorContainer._0024BUC(BattleActorSourceType.Formation, _1, _1, 10000, _1.Position, BattleDir.BattleDir_Up, _1.ActorId);
		if (battleActorFacilitie == null)
		{
			throw new Exception($"BattleCompFormationSetup4SelfBuildSect::CreateOrganFacility error, facilitieId:{_1} pos:{_1.Position}");
		}
		battleActorFacilitie._0024zJC(_1.Id, _1.Level);
		if (_1.ActorId == 0)
		{
			_1.ActorId = battleActorFacilitie._0024AFC();
		}
		m_compActorContainer._0024hvC(_1.ActorId);
	}

	private BattleRecordSBSectExtraInfo _0024yYA()
	{
		if (m_compRecord._0024XAd().m_extraInfo == null)
		{
			m_compRecord._0024XAd().m_extraInfo = new BattleRecordSBSectExtraInfo();
		}
		return m_compRecord._0024XAd().m_extraInfo as BattleRecordSBSectExtraInfo;
	}
}
