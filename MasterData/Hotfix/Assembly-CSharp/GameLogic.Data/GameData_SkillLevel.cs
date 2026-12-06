using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_SkillLevel : DataBase
{
	public int ID;

	public int skillId;

	public int skillLevel;

	public string _desc;

	public string _title;

	public string intro;

	public string introBig;

	public int awakenLevel;

	public int charLevel;

	public string costItems;

	public int cd;

	public int rp;

	public int slp;

	public string _tag;

	public string desc => Localization.Get(_desc) ?? string.Empty;

	public string title => Localization.Get(_title) ?? string.Empty;

	public string tag => Localization.Get(_tag) ?? string.Empty;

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
		skillId = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		skillLevel = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num = BitConverter.ToInt16(array, 0);
		byte[] array3 = new byte[num * 2];
		s.Read(array3, 0, num * 2);
		_desc = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array, 0, 2);
		short num2 = BitConverter.ToInt16(array, 0);
		byte[] array4 = new byte[num2 * 2];
		s.Read(array4, 0, num2 * 2);
		_title = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array, 0, 2);
		short num3 = BitConverter.ToInt16(array, 0);
		byte[] array5 = new byte[num3 * 2];
		s.Read(array5, 0, num3 * 2);
		intro = Encoding.GetEncoding("unicode").GetString(array5, 0, array5.Length);
		s.Read(array, 0, 2);
		short num4 = BitConverter.ToInt16(array, 0);
		byte[] array6 = new byte[num4 * 2];
		s.Read(array6, 0, num4 * 2);
		introBig = Encoding.GetEncoding("unicode").GetString(array6, 0, array6.Length);
		s.Read(array2, 0, 4);
		awakenLevel = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		charLevel = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num5 = BitConverter.ToInt16(array, 0);
		byte[] array7 = new byte[num5 * 2];
		s.Read(array7, 0, num5 * 2);
		costItems = Encoding.GetEncoding("unicode").GetString(array7, 0, array7.Length);
		s.Read(array2, 0, 4);
		cd = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		rp = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		slp = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num6 = BitConverter.ToInt16(array, 0);
		byte[] array8 = new byte[num6 * 2];
		s.Read(array8, 0, num6 * 2);
		_tag = Encoding.GetEncoding("unicode").GetString(array8, 0, array8.Length);
	}
}
