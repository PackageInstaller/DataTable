using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Framework.Data;
using GameLogic.Helper;

namespace GameLogic.Data;

public class GameData_RotationDungeon : DataBase
{
	private List<int> _dungeonList;

	public int ID;

	public string DungeonIdList;

	public int RotationId;

	public int Day;

	public string _Name;

	public int Level;

	public string SlotNum;

	public string ChipId;

	public string UpperMonster_HP_wave_value;

	public string LowerMonster_HP_wave_value;

	public string Monster_score_wave_value;

	public int Score_player_hp;

	public int Score_boss_time;

	public int Score_boss_time_limit;

	public int Score_boss_hp;

	public int Dungeon_type;

	public List<int> DungeonList
	{
		get
		{
			if (_dungeonList == null)
			{
				_dungeonList = DungeonIdList.ParseIntFromStr_noCache();
			}
			return _dungeonList;
		}
	}

	public string Name => Localization.Get(_Name) ?? string.Empty;

	public int GetDungeonId(int index)
	{
		if (index >= 0 && DungeonList.Count > index)
		{
			return DungeonList.get_Item(index);
		}
		return 0;
	}

	public int GetOtherDungeonId(int index)
	{
		int index2 = ((index != 1) ? 1 : 0);
		return GetDungeonId(index2);
	}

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
		DungeonIdList = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array2, 0, 4);
		RotationId = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		Day = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num2 = BitConverter.ToInt16(array, 0);
		byte[] array4 = new byte[num2 * 2];
		s.Read(array4, 0, num2 * 2);
		_Name = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array2, 0, 4);
		Level = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num3 = BitConverter.ToInt16(array, 0);
		byte[] array5 = new byte[num3 * 2];
		s.Read(array5, 0, num3 * 2);
		SlotNum = Encoding.GetEncoding("unicode").GetString(array5, 0, array5.Length);
		s.Read(array, 0, 2);
		short num4 = BitConverter.ToInt16(array, 0);
		byte[] array6 = new byte[num4 * 2];
		s.Read(array6, 0, num4 * 2);
		ChipId = Encoding.GetEncoding("unicode").GetString(array6, 0, array6.Length);
		s.Read(array, 0, 2);
		short num5 = BitConverter.ToInt16(array, 0);
		byte[] array7 = new byte[num5 * 2];
		s.Read(array7, 0, num5 * 2);
		UpperMonster_HP_wave_value = Encoding.GetEncoding("unicode").GetString(array7, 0, array7.Length);
		s.Read(array, 0, 2);
		short num6 = BitConverter.ToInt16(array, 0);
		byte[] array8 = new byte[num6 * 2];
		s.Read(array8, 0, num6 * 2);
		LowerMonster_HP_wave_value = Encoding.GetEncoding("unicode").GetString(array8, 0, array8.Length);
		s.Read(array, 0, 2);
		short num7 = BitConverter.ToInt16(array, 0);
		byte[] array9 = new byte[num7 * 2];
		s.Read(array9, 0, num7 * 2);
		Monster_score_wave_value = Encoding.GetEncoding("unicode").GetString(array9, 0, array9.Length);
		s.Read(array2, 0, 4);
		Score_player_hp = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		Score_boss_time = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		Score_boss_time_limit = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		Score_boss_hp = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		Dungeon_type = BitConverter.ToInt32(array2, 0);
	}
}
