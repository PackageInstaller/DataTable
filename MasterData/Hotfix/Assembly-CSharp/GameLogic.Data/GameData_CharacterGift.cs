using System;
using System.IO;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_CharacterGift : DataBase
{
	public int ID;

	public int offer_exp;

	public int extra_exp;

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
		offer_exp = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		extra_exp = BitConverter.ToInt32(array, 0);
	}
}
