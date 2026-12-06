using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_WantedDungeon : DataBase
{
	public int ID;

	public int PoolType;

	public int OutputType;

	public int Dungeon;

	public int PreDungeon;

	public int PlayerLevel;

	public string CostItems;

	public string StarRewardItemShow;

	public int TalkId;

	public int TaldGroupId;

	public string _Name;

	public string Icon;

	public string BigIcon;

	public string Name => Localization.Get(_Name) ?? string.Empty;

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
		OutputType = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		Dungeon = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		PreDungeon = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		PlayerLevel = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num = BitConverter.ToInt16(array, 0);
		byte[] array3 = new byte[num * 2];
		s.Read(array3, 0, num * 2);
		CostItems = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array, 0, 2);
		short num2 = BitConverter.ToInt16(array, 0);
		byte[] array4 = new byte[num2 * 2];
		s.Read(array4, 0, num2 * 2);
		StarRewardItemShow = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array2, 0, 4);
		TalkId = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		TaldGroupId = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num3 = BitConverter.ToInt16(array, 0);
		byte[] array5 = new byte[num3 * 2];
		s.Read(array5, 0, num3 * 2);
		_Name = Encoding.GetEncoding("unicode").GetString(array5, 0, array5.Length);
		s.Read(array, 0, 2);
		short num4 = BitConverter.ToInt16(array, 0);
		byte[] array6 = new byte[num4 * 2];
		s.Read(array6, 0, num4 * 2);
		Icon = Encoding.GetEncoding("unicode").GetString(array6, 0, array6.Length);
		s.Read(array, 0, 2);
		short num5 = BitConverter.ToInt16(array, 0);
		byte[] array7 = new byte[num5 * 2];
		s.Read(array7, 0, num5 * 2);
		BigIcon = Encoding.GetEncoding("unicode").GetString(array7, 0, array7.Length);
	}
}
