using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class TeleportToFarPassThroughInfo
{
	public List<BattleGrid> m_path = new List<BattleGrid>();

	public List<BattleActorBase> m_passThroughActors = new List<BattleActorBase>();

	public List<BattleActorFacilitie> m_passThroughFacilities = new List<BattleActorFacilitie>();

	public int m_passThroughActorCount;

	public int m_passThroughEnemyCount;

	public void _0024gYA()
	{
		m_path.Clear();
		m_passThroughActors.Clear();
		m_passThroughFacilities.Clear();
		m_passThroughActorCount = 0;
		m_passThroughEnemyCount = 0;
	}

	public TeleportToFarPassThroughInfo _0024GYA()
	{
		TeleportToFarPassThroughInfo teleportToFarPassThroughInfo = new TeleportToFarPassThroughInfo();
		teleportToFarPassThroughInfo.m_passThroughActorCount = m_passThroughActorCount;
		teleportToFarPassThroughInfo.m_passThroughEnemyCount = m_passThroughEnemyCount;
		teleportToFarPassThroughInfo.m_path.AddRange(m_path);
		teleportToFarPassThroughInfo.m_passThroughActors.AddRange(m_passThroughActors);
		teleportToFarPassThroughInfo.m_passThroughFacilities.AddRange(m_passThroughFacilities);
		return teleportToFarPassThroughInfo;
	}

	public void _0024hYA(BattleActorChar p1, BattleGrid p2)
	{
		if (m_path.Contains(p2))
		{
			return;
		}
		m_path.Add(p2);
		if (p1._0024LI())
		{
			IBattleActorEnv battleActorEnv = ((IBattleActorCompOwner)p1)._0024OtC();
			Grid2D grid2D = p2._0024DH();
			for (int i = -1; i <= 1; i++)
			{
				for (int j = -1; j <= 1; j++)
				{
					BattleGrid battleGrid = battleActorEnv._0024eaC(grid2D.m_x + i, grid2D.m_y + j);
					if (battleGrid != null)
					{
						_0024HYA(p1, battleGrid);
					}
				}
			}
		}
		else
		{
			_0024HYA(p1, p2);
		}
	}

	private void _0024HYA(BattleActorChar p1, BattleGrid p2)
	{
		BattleActorChar battleActorChar = p2._0024JH();
		if (battleActorChar != null && battleActorChar != p1 && !m_passThroughActors.Contains(battleActorChar))
		{
			m_passThroughActors.Add(battleActorChar);
			m_passThroughActorCount++;
			if (!BattleTeamTypeRelationship._0024BYA(p1._0024BGC(), battleActorChar._0024BGC()))
			{
				m_passThroughEnemyCount++;
			}
		}
		BattleActorFacilitie battleActorFacilitie = p2._0024oH();
		if (battleActorFacilitie != null && !m_passThroughFacilities.Contains(battleActorFacilitie))
		{
			m_passThroughFacilities.Add(battleActorFacilitie);
		}
	}
}
