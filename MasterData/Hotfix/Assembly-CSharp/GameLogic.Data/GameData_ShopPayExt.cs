using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_ShopPayExt : DataBase
{
	public int ID;

	public int Diamond;

	public int Amount_CNY;

	public int Amount_USD;

	public int Amount_MOP;

	public int Amount_HKD;

	public int Amount_TWD;

	public string Pic;

	public string Desc;

	public string Reward;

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
		Diamond = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		Amount_CNY = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		Amount_USD = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		Amount_MOP = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		Amount_HKD = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		Amount_TWD = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num = BitConverter.ToInt16(array, 0);
		byte[] array3 = new byte[num * 2];
		s.Read(array3, 0, num * 2);
		Pic = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array, 0, 2);
		short num2 = BitConverter.ToInt16(array, 0);
		byte[] array4 = new byte[num2 * 2];
		s.Read(array4, 0, num2 * 2);
		Desc = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array, 0, 2);
		short num3 = BitConverter.ToInt16(array, 0);
		byte[] array5 = new byte[num3 * 2];
		s.Read(array5, 0, num3 * 2);
		Reward = Encoding.GetEncoding("unicode").GetString(array5, 0, array5.Length);
	}
}
