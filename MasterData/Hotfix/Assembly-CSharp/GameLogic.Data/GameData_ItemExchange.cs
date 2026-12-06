using System;
using System.IO;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_ItemExchange : DataBase
{
	public int ID;

	public int itemNum;

	public int useItemId;

	public int useItemNum;

	public int frequency;

	public int useItemAdd;

	public int type;

	public int limit;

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
		itemNum = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		useItemId = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		useItemNum = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		frequency = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		useItemAdd = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		type = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		limit = BitConverter.ToInt32(array, 0);
	}
}
