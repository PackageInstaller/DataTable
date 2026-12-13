using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class TeleportToFarPassThroughInfo
{
	public List<BattleGrid> m_path = new List<BattleGrid>();

	public List<BattleActorBase> m_passThroughActors = new List<BattleActorBase>();

	public List<BattleActorFacilitie> m_passThroughFacilities = new List<BattleActorFacilitie>();

	public int m_passThroughActorCount;

	public int m_passThroughEnemyCount;

	public void _0024KyA()
	{
		m_path.Clear();
		m_passThroughActors.Clear();
		m_passThroughFacilities.Clear();
		m_passThroughActorCount = 0;
		m_passThroughEnemyCount = 0;
	}

	public TeleportToFarPassThroughInfo _0024lyA()
	{
		TeleportToFarPassThroughInfo teleportToFarPassThroughInfo = new TeleportToFarPassThroughInfo();
		teleportToFarPassThroughInfo.m_passThroughActorCount = m_passThroughActorCount;
		teleportToFarPassThroughInfo.m_passThroughEnemyCount = m_passThroughEnemyCount;
		teleportToFarPassThroughInfo.m_path.AddRange(m_path);
		teleportToFarPassThroughInfo.m_passThroughActors.AddRange(m_passThroughActors);
		teleportToFarPassThroughInfo.m_passThroughFacilities.AddRange(m_passThroughFacilities);
		return teleportToFarPassThroughInfo;
	}

	public void _0024LyA(BattleActorChar _1, BattleGrid _1)
	{
		if (m_path.Contains(_1))
		{
			return;
		}
		m_path.Add(_1);
		if (_1._0024LI())
		{
			IBattleActorEnv battleActorEnv = ((IBattleActorCompOwner)_1)._0024tNC();
			Grid2D grid2D = _1._0024dH();
			for (int i = -1; i <= 1; i++)
			{
				for (int j = -1; j <= 1; j++)
				{
					BattleGrid battleGrid = battleActorEnv._0024nUc(grid2D.m_x + i, grid2D.m_y + j);
					if (battleGrid != null)
					{
						_0024myA(_1, battleGrid);
					}
				}
			}
		}
		else
		{
			_0024myA(_1, _1);
		}
	}

	private void _0024myA(BattleActorChar _1, BattleGrid _1)
	{
		BattleActorChar battleActorChar = _1._0024jH();
		if (battleActorChar != null && battleActorChar != _1 && !m_passThroughActors.Contains(battleActorChar))
		{
			m_passThroughActors.Add(battleActorChar);
			m_passThroughActorCount++;
			if (!BattleTeamTypeRelationship._0024gyA(_1._0024kbC(), battleActorChar._0024kbC()))
			{
				m_passThroughEnemyCount++;
			}
		}
		BattleActorFacilitie battleActorFacilitie = _1._0024NH();
		if (battleActorFacilitie != null && !m_passThroughFacilities.Contains(battleActorFacilitie))
		{
			m_passThroughFacilities.Add(battleActorFacilitie);
		}
	}
}
