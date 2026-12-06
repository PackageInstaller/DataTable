using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_DungeonDramaActivity : DataBase
{
	public int ID;

	public int chapterId;

	public int activityId;

	public int autoNextTeam;

	public string firstUseItem;

	public int firstUsePoint;

	public string btDungeon;

	public string completeCond;

	public string rankScore;

	public int playerLevel;

	public string preLevelLine;

	public string preLevel;

	public string firstRewardType;

	public string iconPosition;

	public int playerExp;

	public int enterAdapt;

	public int mainJudge;

	public int dungeonOrder;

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
		chapterId = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		activityId = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		autoNextTeam = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num = BitConverter.ToInt16(array, 0);
		byte[] array3 = new byte[num * 2];
		s.Read(array3, 0, num * 2);
		firstUseItem = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array2, 0, 4);
		firstUsePoint = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num2 = BitConverter.ToInt16(array, 0);
		byte[] array4 = new byte[num2 * 2];
		s.Read(array4, 0, num2 * 2);
		btDungeon = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array, 0, 2);
		short num3 = BitConverter.ToInt16(array, 0);
		byte[] array5 = new byte[num3 * 2];
		s.Read(array5, 0, num3 * 2);
		completeCond = Encoding.GetEncoding("unicode").GetString(array5, 0, array5.Length);
		s.Read(array, 0, 2);
		short num4 = BitConverter.ToInt16(array, 0);
		byte[] array6 = new byte[num4 * 2];
		s.Read(array6, 0, num4 * 2);
		rankScore = Encoding.GetEncoding("unicode").GetString(array6, 0, array6.Length);
		s.Read(array2, 0, 4);
		playerLevel = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num5 = BitConverter.ToInt16(array, 0);
		byte[] array7 = new byte[num5 * 2];
		s.Read(array7, 0, num5 * 2);
		preLevelLine = Encoding.GetEncoding("unicode").GetString(array7, 0, array7.Length);
		s.Read(array, 0, 2);
		short num6 = BitConverter.ToInt16(array, 0);
		byte[] array8 = new byte[num6 * 2];
		s.Read(array8, 0, num6 * 2);
		preLevel = Encoding.GetEncoding("unicode").GetString(array8, 0, array8.Length);
		s.Read(array, 0, 2);
		short num7 = BitConverter.ToInt16(array, 0);
		byte[] array9 = new byte[num7 * 2];
		s.Read(array9, 0, num7 * 2);
		firstRewardType = Encoding.GetEncoding("unicode").GetString(array9, 0, array9.Length);
		s.Read(array, 0, 2);
		short num8 = BitConverter.ToInt16(array, 0);
		byte[] array10 = new byte[num8 * 2];
		s.Read(array10, 0, num8 * 2);
		iconPosition = Encoding.GetEncoding("unicode").GetString(array10, 0, array10.Length);
		s.Read(array2, 0, 4);
		playerExp = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		enterAdapt = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		mainJudge = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		dungeonOrder = BitConverter.ToInt32(array2, 0);
	}
}
