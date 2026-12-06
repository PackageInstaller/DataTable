using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_ActivityTaskScore : DataBase
{
	public int ID;

	public int activityId;

	public int value;

	public int playerLevel;

	public string rewardItems;

	public int playerExp;

	public int Key()
	{
		return ID;
	}

	public void Decode(MemoryStream s)
	{
		_ = new byte[1];
		byte[] buffer = new byte[2];
		byte[] buffer2 = new byte[4];
		s.Read(buffer2, 0, 4);
		ID = BitConverter.ToInt32(buffer2, 0);
		s.Read(buffer2, 0, 4);
		activityId = BitConverter.ToInt32(buffer2, 0);
		s.Read(buffer2, 0, 4);
		value = BitConverter.ToInt32(buffer2, 0);
		s.Read(buffer2, 0, 4);
		playerLevel = BitConverter.ToInt32(buffer2, 0);
		s.Read(buffer, 0, 2);
		short num = BitConverter.ToInt16(buffer, 0);
		byte[] array = new byte[num * 2];
		s.Read(array, 0, num * 2);
		rewardItems = Encoding.GetEncoding("unicode").GetString(array, 0, array.Length);
		s.Read(buffer2, 0, 4);
		playerExp = BitConverter.ToInt32(buffer2, 0);
	}
}
