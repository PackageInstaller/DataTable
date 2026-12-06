using GameLogic.Data;

namespace GameLogic.GameModules.MessageModule;

public struct ActivityCharacterScoreData
{
	public GameData_DungeonGeneralActivity dataDungeon;

	public int scorePlayerHp;

	public int scoreNormalEnemy;

	public int scoreNormalWave;

	public int scoreBossTime;

	public int scoreBossTimeLimit;

	public int scoreBossHp;

	public int normalWave;

	public int normalEnemyNum;

	public int dungeonPassTime;

	public int TotalScore => scorePlayerHp + scoreNormalEnemy + scoreNormalWave + scoreBossTime + scoreBossTimeLimit + scoreBossHp;
}
