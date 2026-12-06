using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_WantedTraits : DataBase
{
	public int ID;

	public int PoolType;

	public int PreDungeon;

	public int PlayerLevel;

	public string StartBuffGroup;

	public int BuffGroupObject;

	public string _Desc;

	public string Desc => Localization.Get(_Desc) ?? string.Empty;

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
		PoolType = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		PreDungeon = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		PlayerLevel = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num = BitConverter.ToInt16(array, 0);
		byte[] array3 = new byte[num * 2];
		s.Read(array3, 0, num * 2);
		StartBuffGroup = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array2, 0, 4);
		BuffGroupObject = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num2 = BitConverter.ToInt16(array, 0);
		byte[] array4 = new byte[num2 * 2];
		s.Read(array4, 0, num2 * 2);
		_Desc = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
	}
}
