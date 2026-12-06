using System;
using System.IO;
using System.Text;
using Framework.Data;
using Framework.Helper;

namespace GameLogic.Data;

public class GameData_EquipEntry : DataBase
{
	private GameData_EquipEntryEx _exData;

	private bool _exDataQueried;

	public int ID;

	public int attrType;

	public string value;

	public int attr_rare
	{
		get
		{
			if (!_exDataQueried)
			{
				_exData = Singleton<DataHub>.Get().GetData<GameData_EquipEntryEx>(ID);
				_exDataQueried = true;
			}
			if (_exData == null)
			{
				return 0;
			}
			return _exData.attr_rare;
		}
	}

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
		s.Read(buffer2, 0, 4);
		attrType = BitConverter.ToInt32(buffer2, 0);
		s.Read(buffer, 0, 2);
		short num = BitConverter.ToInt16(buffer, 0);
		byte[] array = new byte[num * 2];
		s.Read(array, 0, num * 2);
		value = Encoding.GetEncoding("unicode").GetString(array, 0, array.Length);
	}
}
