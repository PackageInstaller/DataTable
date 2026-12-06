using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_RandomNpc : DataBase
{
	public int ID;

	public string desc;

	public int randomNpcId;

	public int characterId;

	public int chance;

	public int effectId;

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
		s.Read(array, 0, 2);
		short num = BitConverter.ToInt16(array, 0);
		byte[] array3 = new byte[num * 2];
		s.Read(array3, 0, num * 2);
		desc = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array2, 0, 4);
		randomNpcId = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		characterId = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		chance = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		effectId = BitConverter.ToInt32(array2, 0);
	}
}
