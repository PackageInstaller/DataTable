using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_ActivityGachaItem : DataBase
{
	public int ID;

	public int activityId;

	public int poolId;

	public string item;

	public int rare;

	public int pop_count;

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
		poolId = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num = BitConverter.ToInt16(array, 0);
		byte[] array3 = new byte[num * 2];
		s.Read(array3, 0, num * 2);
		item = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array2, 0, 4);
		rare = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		pop_count = BitConverter.ToInt32(array2, 0);
	}
}
