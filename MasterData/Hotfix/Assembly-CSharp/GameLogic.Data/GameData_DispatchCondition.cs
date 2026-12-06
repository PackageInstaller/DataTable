using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_DispatchCondition : DataBase
{
	public int ID;

	public int type;

	public int key;

	public int value;

	public string _name;

	public string _desc;

	public string name => Localization.Get(_name) ?? string.Empty;

	public string desc => Localization.Get(_desc) ?? string.Empty;

	public int Key()
	{
		return ID;
	}

	public void Decode(MemoryStream s)
	{
		_ = new byte[1];
		byte[] buffer = new byte[2];
		byte[] buffer2 = new byte[4];
		s.Read(buffer2, 0, 4);
		ID = BitConverter.ToInt32(buffer2, 0);
		s.Read(buffer2, 0, 4);
		type = BitConverter.ToInt32(buffer2, 0);
		s.Read(buffer2, 0, 4);
		key = BitConverter.ToInt32(buffer2, 0);
		s.Read(buffer2, 0, 4);
		value = BitConverter.ToInt32(buffer2, 0);
		s.Read(buffer, 0, 2);
		short num = BitConverter.ToInt16(buffer, 0);
		byte[] array = new byte[num * 2];
		s.Read(array, 0, num * 2);
		_name = Encoding.GetEncoding("unicode").GetString(array, 0, array.Length);
		s.Read(buffer, 0, 2);
		short num2 = BitConverter.ToInt16(buffer, 0);
		byte[] array2 = new byte[num2 * 2];
		s.Read(array2, 0, num2 * 2);
		_desc = Encoding.GetEncoding("unicode").GetString(array2, 0, array2.Length);
	}
}
