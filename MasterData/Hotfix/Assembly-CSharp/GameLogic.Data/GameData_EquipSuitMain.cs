using System;
using System.IO;
using Framework.Data;
using Framework.Helper;

namespace GameLogic.Data;

public class GameData_EquipSuitMain : DataBase
{
	private GameData_EquipSuitMainEx _exData;

	private bool _exDataQueried;

	public int[] rare = new int[5];

	public int ID;

	public int entryId;

	public int attrType;

	public int level;

	public int MergedRareCount
	{
		get
		{
			GameData_EquipSuitMainEx exData = GetExData();
			if (exData != null && exData.rare_6 > 0)
			{
				return 6;
			}
			return 5;
		}
	}

	private GameData_EquipSuitMainEx GetExData()
	{
		if (!_exDataQueried)
		{
			_exData = Singleton<DataHub>.Get().GetData<GameData_EquipSuitMainEx>(ID);
			_exDataQueried = true;
		}
		return _exData;
	}

	public int GetRareValue(int index)
	{
		if (index >= 0 && index < 5)
		{
			return rare[index];
		}
		if (index == 5)
		{
			GameData_EquipSuitMainEx exData = GetExData();
			if (exData != null && exData.rare_6 > 0)
			{
				return exData.rare_6;
			}
		}
		return 0;
	}

	public int Key()
	{
		return ID;
	}

	public void Decode(MemoryStream s)
	{
		_ = new byte[1];
		_ = new byte[2];
		byte[] array = new byte[4];
		s.Read(array, 0, 4);
		ID = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		entryId = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		attrType = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		level = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		rare[0] = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		rare[1] = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		rare[2] = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		rare[3] = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		rare[4] = BitConverter.ToInt32(array, 0);
	}
}
