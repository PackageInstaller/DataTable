using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_DispatchCharacter : DataBase
{
	public int ID;

	public string _name;

	public string type;

	public int playerLevel;

	public int map;

	public int rare;

	public int time;

	public int ap;

	public int srNum;

	public int ssrNum;

	public string name => Localization.Get(_name) ?? string.Empty;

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
		_name = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array, 0, 2);
		short num2 = BitConverter.ToInt16(array, 0);
		byte[] array4 = new byte[num2 * 2];
		s.Read(array4, 0, num2 * 2);
		type = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array2, 0, 4);
		playerLevel = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		map = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		rare = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		time = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		ap = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		srNum = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		ssrNum = BitConverter.ToInt32(array2, 0);
	}
}
