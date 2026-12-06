using System;
using System.IO;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_EquipSuitMainEx : DataBase
{
	public int ID;

	public int rare_6;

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
		rare_6 = BitConverter.ToInt32(array, 0);
	}
}
