using System;
using System.IO;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_RogueTemplate : DataBase
{
	public int ID;

	public int Type;

	public int Floor;

	public int Event1;

	public int Event2;

	public int Event3;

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
		Type = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		Floor = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		Event1 = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		Event2 = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		Event3 = BitConverter.ToInt32(array, 0);
	}
}
