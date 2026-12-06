using System;
using System.IO;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_PassportLevel : DataBase
{
	public int ID;

	public int Level;

	public int NeedExp;

	public int NeedDiamod;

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
		Level = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		NeedExp = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		NeedDiamod = BitConverter.ToInt32(array, 0);
	}
}
