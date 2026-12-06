using System;
using System.IO;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_TaskAchieve : DataBase
{
	public int ID;

	public int type;

	public int page;

	public int rare;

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
		type = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		page = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		rare = BitConverter.ToInt32(array, 0);
	}
}
