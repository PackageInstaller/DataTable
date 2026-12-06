using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_ItemEffect : DataBase
{
	public int ID;

	public string name;

	public int type;

	public int value;

	public string costItem;

	public string rewardShow;

	public int charaAwaken;

	public int ext;

	public string ext1;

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
		s.Read(buffer, 0, 2);
		short num = BitConverter.ToInt16(buffer, 0);
		byte[] array = new byte[num * 2];
		s.Read(array, 0, num * 2);
		name = Encoding.GetEncoding("unicode").GetString(array, 0, array.Length);
		s.Read(buffer2, 0, 4);
		type = BitConverter.ToInt32(buffer2, 0);
		s.Read(buffer2, 0, 4);
		value = BitConverter.ToInt32(buffer2, 0);
		s.Read(buffer, 0, 2);
		short num2 = BitConverter.ToInt16(buffer, 0);
		byte[] array2 = new byte[num2 * 2];
		s.Read(array2, 0, num2 * 2);
		costItem = Encoding.GetEncoding("unicode").GetString(array2, 0, array2.Length);
		s.Read(buffer, 0, 2);
		short num3 = BitConverter.ToInt16(buffer, 0);
		byte[] array3 = new byte[num3 * 2];
		s.Read(array3, 0, num3 * 2);
		rewardShow = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(buffer2, 0, 4);
		charaAwaken = BitConverter.ToInt32(buffer2, 0);
		s.Read(buffer2, 0, 4);
		ext = BitConverter.ToInt32(buffer2, 0);
		s.Read(buffer, 0, 2);
		short num4 = BitConverter.ToInt16(buffer, 0);
		byte[] array4 = new byte[num4 * 2];
		s.Read(array4, 0, num4 * 2);
		ext1 = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
	}
}
