using Azur.Gameplay.Table;

namespace Azur.Gameplay.NestCoop;

public class NestCoopConfigDataProcessor
{
	private TDNestcoopLevel m_LevelConfig;

	public TDNestcoopLevel LevelConfig => m_LevelConfig;

	public int EnemyID { get; private set; }

	public int Difficulty { get; private set; }

	public NestCoopConfigDataProcessor(int enemyID, int difficulty)
	{
		EnemyID = enemyID;
		Difficulty = difficulty;
		FindLevelConfig(enemyID, difficulty);
	}

	private void FindLevelConfig(int enemyID, int difficulty)
	{
		int levelId = TDNestcoopLevelTable.GetLevelId(enemyID, difficulty);
		if (levelId != 0)
		{
			m_LevelConfig = TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetData(levelId);
		}
	}
}
