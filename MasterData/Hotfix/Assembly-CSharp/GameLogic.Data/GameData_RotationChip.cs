using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_RotationChip : DataBase
{
	public int ID;

	public string _ChipName;

	public string ChipPic;

	public string _ChipDes;

	public int ChipEffect;

	public int SlotId;

	public string ChipName => Localization.Get(_ChipName) ?? string.Empty;

	public string ChipDes => Localization.Get(_ChipDes) ?? string.Empty;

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
		_ChipName = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array, 0, 2);
		short num2 = BitConverter.ToInt16(array, 0);
		byte[] array4 = new byte[num2 * 2];
		s.Read(array4, 0, num2 * 2);
		ChipPic = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array, 0, 2);
		short num3 = BitConverter.ToInt16(array, 0);
		byte[] array5 = new byte[num3 * 2];
		s.Read(array5, 0, num3 * 2);
		_ChipDes = Encoding.GetEncoding("unicode").GetString(array5, 0, array5.Length);
		s.Read(array2, 0, 4);
		ChipEffect = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		SlotId = BitConverter.ToInt32(array2, 0);
	}
}
