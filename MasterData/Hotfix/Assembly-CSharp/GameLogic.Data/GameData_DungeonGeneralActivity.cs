using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_DungeonGeneralActivity : DataBase
{
	public int ID;

	public int activityId;

	public int usePoint;

	public int dungeonType;

	public int preDungeon;

	public string firstRewardShow;

	public string rewardShow;

	public string firstReward;

	public string rewards;

	public int scorePlayerHp;

	public int scoreBossTime;

	public int scoreBossTimeLimit;

	public int scoreBossHp;

	public int canSweep;

	public int maxSweep;

	public int Key()
	{
		return ID;
	}

	public void Decode(MemoryStream s)
	{
		_ = new byte[1];
		byte[] array = new byte[2];
		byte[] array2 = new byte[4];
		s.Read(array2, 0, 4);
		ID = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		activityId = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		usePoint = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		dungeonType = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		preDungeon = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num = BitConverter.ToInt16(array, 0);
		byte[] array3 = new byte[num * 2];
		s.Read(array3, 0, num * 2);
		firstRewardShow = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array, 0, 2);
		short num2 = BitConverter.ToInt16(array, 0);
		byte[] array4 = new byte[num2 * 2];
		s.Read(array4, 0, num2 * 2);
		rewardShow = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array, 0, 2);
		short num3 = BitConverter.ToInt16(array, 0);
		byte[] array5 = new byte[num3 * 2];
		s.Read(array5, 0, num3 * 2);
		firstReward = Encoding.GetEncoding("unicode").GetString(array5, 0, array5.Length);
		s.Read(array, 0, 2);
		short num4 = BitConverter.ToInt16(array, 0);
		byte[] array6 = new byte[num4 * 2];
		s.Read(array6, 0, num4 * 2);
		rewards = Encoding.GetEncoding("unicode").GetString(array6, 0, array6.Length);
		s.Read(array2, 0, 4);
		scorePlayerHp = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		scoreBossTime = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		scoreBossTimeLimit = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		scoreBossHp = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		canSweep = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		maxSweep = BitConverter.ToInt32(array2, 0);
	}
}
