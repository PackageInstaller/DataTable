using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_DungeonGeneral : DataBase
{
	public int ID;

	public string iconPre;

	public string extraItems;

	public int type;

	public int taskType;

	public string succUseItems;

	public string failUseItems;

	public string rankScore;

	public int exp;

	public int playerExp;

	public string firstRewardType;

	public string rewardType;

	public string firstReward;

	public string rewards;

	public int canSweep;

	public int maxSweep;

	public string sweepCost;

	public string starCondition;

	public int requireStar;

	public int playerLevel;

	public string preDungeon;

	public string weekN;

	public int reopen;

	public int iconPosition;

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
		iconPre = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array, 0, 2);
		short num2 = BitConverter.ToInt16(array, 0);
		byte[] array4 = new byte[num2 * 2];
		s.Read(array4, 0, num2 * 2);
		extraItems = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array2, 0, 4);
		type = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		taskType = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num3 = BitConverter.ToInt16(array, 0);
		byte[] array5 = new byte[num3 * 2];
		s.Read(array5, 0, num3 * 2);
		succUseItems = Encoding.GetEncoding("unicode").GetString(array5, 0, array5.Length);
		s.Read(array, 0, 2);
		short num4 = BitConverter.ToInt16(array, 0);
		byte[] array6 = new byte[num4 * 2];
		s.Read(array6, 0, num4 * 2);
		failUseItems = Encoding.GetEncoding("unicode").GetString(array6, 0, array6.Length);
		s.Read(array, 0, 2);
		short num5 = BitConverter.ToInt16(array, 0);
		byte[] array7 = new byte[num5 * 2];
		s.Read(array7, 0, num5 * 2);
		rankScore = Encoding.GetEncoding("unicode").GetString(array7, 0, array7.Length);
		s.Read(array2, 0, 4);
		exp = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		playerExp = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num6 = BitConverter.ToInt16(array, 0);
		byte[] array8 = new byte[num6 * 2];
		s.Read(array8, 0, num6 * 2);
		firstRewardType = Encoding.GetEncoding("unicode").GetString(array8, 0, array8.Length);
		s.Read(array, 0, 2);
		short num7 = BitConverter.ToInt16(array, 0);
		byte[] array9 = new byte[num7 * 2];
		s.Read(array9, 0, num7 * 2);
		rewardType = Encoding.GetEncoding("unicode").GetString(array9, 0, array9.Length);
		s.Read(array, 0, 2);
		short num8 = BitConverter.ToInt16(array, 0);
		byte[] array10 = new byte[num8 * 2];
		s.Read(array10, 0, num8 * 2);
		firstReward = Encoding.GetEncoding("unicode").GetString(array10, 0, array10.Length);
		s.Read(array, 0, 2);
		short num9 = BitConverter.ToInt16(array, 0);
		byte[] array11 = new byte[num9 * 2];
		s.Read(array11, 0, num9 * 2);
		rewards = Encoding.GetEncoding("unicode").GetString(array11, 0, array11.Length);
		s.Read(array2, 0, 4);
		canSweep = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		maxSweep = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num10 = BitConverter.ToInt16(array, 0);
		byte[] array12 = new byte[num10 * 2];
		s.Read(array12, 0, num10 * 2);
		sweepCost = Encoding.GetEncoding("unicode").GetString(array12, 0, array12.Length);
		s.Read(array, 0, 2);
		short num11 = BitConverter.ToInt16(array, 0);
		byte[] array13 = new byte[num11 * 2];
		s.Read(array13, 0, num11 * 2);
		starCondition = Encoding.GetEncoding("unicode").GetString(array13, 0, array13.Length);
		s.Read(array2, 0, 4);
		requireStar = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		playerLevel = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num12 = BitConverter.ToInt16(array, 0);
		byte[] array14 = new byte[num12 * 2];
		s.Read(array14, 0, num12 * 2);
		preDungeon = Encoding.GetEncoding("unicode").GetString(array14, 0, array14.Length);
		s.Read(array, 0, 2);
		short num13 = BitConverter.ToInt16(array, 0);
		byte[] array15 = new byte[num13 * 2];
		s.Read(array15, 0, num13 * 2);
		weekN = Encoding.GetEncoding("unicode").GetString(array15, 0, array15.Length);
		s.Read(array2, 0, 4);
		reopen = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		iconPosition = BitConverter.ToInt32(array2, 0);
	}
}
