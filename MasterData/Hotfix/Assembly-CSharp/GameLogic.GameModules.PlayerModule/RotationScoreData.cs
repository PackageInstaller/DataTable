using GameLogic.Data;

namespace GameLogic.GameModules.PlayerModule;

public struct RotationScoreData
{
	public GameData_RotationDungeon rotationDungeon;

	public int totalScore;

	public int scorePlayerHp;

	public int scoreNormalEnemy;

	public int scoreNormalWave;

	public int scoreBossTime;

	public int scoreBossTimeLimit;

	public int scoreBossHp;

	public int normalWave;

	public int normalEnemyNum;

	public int dungeonPassTime;
}
