using System;
using System.IO;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_TaskDaysDetail : DataBase
{
	public int ID;

	public int activity_id;

	public int startDay;

	public int Key()
	{
		return ID;
	}

	public void Decode(MemoryStream s)
	{
		_ = new byte[1];
		_ = new byte[2];
		byte[] array = new byte[4];
		s.Read(array, 0, 4);
		ID = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		activity_id = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		startDay = BitConverter.ToInt32(array, 0);
	}
}
