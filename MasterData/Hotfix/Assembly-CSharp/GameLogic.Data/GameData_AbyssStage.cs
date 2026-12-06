using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_AbyssStage : DataBase
{
	public int ID;

	public string _Name;

	public int DungeonId;

	public int SeasonId;

	public int ChapterId;

	public int Level;

	public int Rank;

	public int Area;

	public int TaskId;

	public string Position;

	public int DungeonType;

	public int Attack;

	public int Defend;

	public int HP;

	public int ScorePlayerHp;

	public int ScoreNormalEnemy;

	public int ScoreNormalWave;

	public int ScoreBossTime;

	public int ScoreBossTimeLimit;

	public int ScoreBossHp;

	public string StarCondition;

	public int pre_stage;

	public int IsScoreDungeon;

	public string Name => Localization.Get(_Name) ?? string.Empty;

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
		s.Read(array, 0, 2);
		short num = BitConverter.ToInt16(array, 0);
		byte[] array3 = new byte[num * 2];
		s.Read(array3, 0, num * 2);
		_Name = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array2, 0, 4);
		DungeonId = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		SeasonId = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		ChapterId = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		Level = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		Rank = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		Area = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		TaskId = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num2 = BitConverter.ToInt16(array, 0);
		byte[] array4 = new byte[num2 * 2];
		s.Read(array4, 0, num2 * 2);
		Position = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array2, 0, 4);
		DungeonType = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		Attack = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		Defend = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		HP = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		ScorePlayerHp = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		ScoreNormalEnemy = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		ScoreNormalWave = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		ScoreBossTime = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		ScoreBossTimeLimit = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		ScoreBossHp = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num3 = BitConverter.ToInt16(array, 0);
		byte[] array5 = new byte[num3 * 2];
		s.Read(array5, 0, num3 * 2);
		StarCondition = Encoding.GetEncoding("unicode").GetString(array5, 0, array5.Length);
		s.Read(array2, 0, 4);
		pre_stage = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		IsScoreDungeon = BitConverter.ToInt32(array2, 0);
	}
}
