using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Framework.Data;
using GameLogic.Helper;

namespace GameLogic.Data;

public class GameData_Rogue : DataBase
{
	private List<int> _dungeonWeak;

	public int ID;

	public int Area;

	public string _Name;

	public string Icon;

	public int Difficulty;

	public string ShowItem;

	public int unlockLevel;

	public string preCondition;

	public int SuggestLevel;

	public string DungeonDamageResist;

	public string BossShow;

	public string MonstersShow;

	public int RoleCharacterId;

	public string Items;

	public string ExtrDrop;

	public string ExtrItems;

	public string BadgeDrop;

	public int Score;

	public int Talent;

	public int Money;

	public int Expend;

	public int Template;

	public int StartEffectId;

	public int Special;

	public int RewardState;

	public string recommendIntensity;

	public List<int> DungeonWeak
	{
		get
		{
			if (_dungeonWeak == null)
			{
				_dungeonWeak = DungeonDamageResist.ParseIntFromStr_noCache();
			}
			return _dungeonWeak;
		}
	}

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
		Area = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num = BitConverter.ToInt16(array, 0);
		byte[] array3 = new byte[num * 2];
		s.Read(array3, 0, num * 2);
		_Name = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array, 0, 2);
		short num2 = BitConverter.ToInt16(array, 0);
		byte[] array4 = new byte[num2 * 2];
		s.Read(array4, 0, num2 * 2);
		Icon = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array2, 0, 4);
		Difficulty = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num3 = BitConverter.ToInt16(array, 0);
		byte[] array5 = new byte[num3 * 2];
		s.Read(array5, 0, num3 * 2);
		ShowItem = Encoding.GetEncoding("unicode").GetString(array5, 0, array5.Length);
		s.Read(array2, 0, 4);
		unlockLevel = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num4 = BitConverter.ToInt16(array, 0);
		byte[] array6 = new byte[num4 * 2];
		s.Read(array6, 0, num4 * 2);
		preCondition = Encoding.GetEncoding("unicode").GetString(array6, 0, array6.Length);
		s.Read(array2, 0, 4);
		SuggestLevel = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num5 = BitConverter.ToInt16(array, 0);
		byte[] array7 = new byte[num5 * 2];
		s.Read(array7, 0, num5 * 2);
		DungeonDamageResist = Encoding.GetEncoding("unicode").GetString(array7, 0, array7.Length);
		s.Read(array, 0, 2);
		short num6 = BitConverter.ToInt16(array, 0);
		byte[] array8 = new byte[num6 * 2];
		s.Read(array8, 0, num6 * 2);
		BossShow = Encoding.GetEncoding("unicode").GetString(array8, 0, array8.Length);
		s.Read(array, 0, 2);
		short num7 = BitConverter.ToInt16(array, 0);
		byte[] array9 = new byte[num7 * 2];
		s.Read(array9, 0, num7 * 2);
		MonstersShow = Encoding.GetEncoding("unicode").GetString(array9, 0, array9.Length);
		s.Read(array2, 0, 4);
		RoleCharacterId = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num8 = BitConverter.ToInt16(array, 0);
		byte[] array10 = new byte[num8 * 2];
		s.Read(array10, 0, num8 * 2);
		Items = Encoding.GetEncoding("unicode").GetString(array10, 0, array10.Length);
		s.Read(array, 0, 2);
		short num9 = BitConverter.ToInt16(array, 0);
		byte[] array11 = new byte[num9 * 2];
		s.Read(array11, 0, num9 * 2);
		ExtrDrop = Encoding.GetEncoding("unicode").GetString(array11, 0, array11.Length);
		s.Read(array, 0, 2);
		short num10 = BitConverter.ToInt16(array, 0);
		byte[] array12 = new byte[num10 * 2];
		s.Read(array12, 0, num10 * 2);
		ExtrItems = Encoding.GetEncoding("unicode").GetString(array12, 0, array12.Length);
		s.Read(array, 0, 2);
		short num11 = BitConverter.ToInt16(array, 0);
		byte[] array13 = new byte[num11 * 2];
		s.Read(array13, 0, num11 * 2);
		BadgeDrop = Encoding.GetEncoding("unicode").GetString(array13, 0, array13.Length);
		s.Read(array2, 0, 4);
		Score = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		Talent = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		Money = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		Expend = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		Template = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		StartEffectId = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		Special = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		RewardState = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num12 = BitConverter.ToInt16(array, 0);
		byte[] array14 = new byte[num12 * 2];
		s.Read(array14, 0, num12 * 2);
		recommendIntensity = Encoding.GetEncoding("unicode").GetString(array14, 0, array14.Length);
	}
}
