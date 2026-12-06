using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_GachaItem : DataBase
{
	public int ID;

	public int packetId;

	public string mainItem;

	public string subItem;

	public int rate;

	public int star;

	public int type;

	public int rateShow;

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
		packetId = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num = BitConverter.ToInt16(array, 0);
		byte[] array3 = new byte[num * 2];
		s.Read(array3, 0, num * 2);
		mainItem = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array, 0, 2);
		short num2 = BitConverter.ToInt16(array, 0);
		byte[] array4 = new byte[num2 * 2];
		s.Read(array4, 0, num2 * 2);
		subItem = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array2, 0, 4);
		rate = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		star = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		type = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		rateShow = BitConverter.ToInt32(array2, 0);
	}
}
