using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_TaskActivityEx : DataBase
{
	public int ID;

	public int taskType;

	public int stage;

	public string startDate;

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
		taskType = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		stage = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num = BitConverter.ToInt16(array, 0);
		byte[] array3 = new byte[num * 2];
		s.Read(array3, 0, num * 2);
		startDate = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
	}
}
