using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_CharacterVoice : DataBase
{
	public int ID;

	public int charaId;

	public string owner;

	public string _name;

	public int scene;

	public int combat;

	public string voice;

	public string _words;

	public string name => Localization.Get(_name) ?? string.Empty;

	public string words => Localization.Get(_words) ?? string.Empty;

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
		charaId = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num = BitConverter.ToInt16(array, 0);
		byte[] array3 = new byte[num * 2];
		s.Read(array3, 0, num * 2);
		owner = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array, 0, 2);
		short num2 = BitConverter.ToInt16(array, 0);
		byte[] array4 = new byte[num2 * 2];
		s.Read(array4, 0, num2 * 2);
		_name = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array2, 0, 4);
		scene = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		combat = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num3 = BitConverter.ToInt16(array, 0);
		byte[] array5 = new byte[num3 * 2];
		s.Read(array5, 0, num3 * 2);
		voice = Encoding.GetEncoding("unicode").GetString(array5, 0, array5.Length);
		s.Read(array, 0, 2);
		short num4 = BitConverter.ToInt16(array, 0);
		byte[] array6 = new byte[num4 * 2];
		s.Read(array6, 0, num4 * 2);
		_words = Encoding.GetEncoding("unicode").GetString(array6, 0, array6.Length);
	}
}
