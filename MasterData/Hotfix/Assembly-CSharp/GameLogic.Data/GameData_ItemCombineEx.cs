using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Framework.Data;
using GameLogic.Helper;

namespace GameLogic.Data;

public class GameData_ItemCombineEx : DataBase
{
	private List<VecInt2> _extraItems;

	public int ID;

	public string spec_use_items;

	public int flag;

	public CombineType Flag => (CombineType)flag;

	public List<VecInt2> ExtraItems
	{
		get
		{
			if (_extraItems == null && Flag == CombineType.Suit)
			{
				_extraItems = GLMisc.ParseMultiVec2FromStr_noCache(spec_use_items);
			}
			return _extraItems;
		}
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
		spec_use_items = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array2, 0, 4);
		flag = BitConverter.ToInt32(array2, 0);
	}
}
