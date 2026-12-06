using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Framework.Data;
using GameLogic.Helper;

namespace GameLogic.Data;

public class GameData_CharacterAwaken : DataBase
{
	private int[] _attributes;

	public int ID;

	public string notes;

	public int characterID;

	public int level;

	public int childlevel;

	public int showlevel;

	public string _name;

	public int stageType;

	public string attrMain;

	public string skillLevelUp;

	public int talent;

	public string costItems;

	public int skillType;

	public string _description;

	public string name => Localization.Get(_name) ?? string.Empty;

	public string description => Localization.Get(_description) ?? string.Empty;

	public int GetAttribute(int in_key)
	{
		if (_attributes == null)
		{
			_attributes = new int[60];
			List<List<string>> list = attrMain.ParseCommonMultiStrFromStr_noCache();
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i).Count == 2)
				{
					int.TryParse(list.get_Item(i).get_Item(0), out var result);
					int.TryParse(list.get_Item(i).get_Item(1), out var result2);
					if (0 <= result && result < _attributes.Length)
					{
						_attributes[result] = result2;
					}
				}
			}
		}
		if (in_key < _attributes.Length)
		{
			return _attributes[in_key];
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
		byte[] array = new byte[2];
		byte[] array2 = new byte[4];
		s.Read(array2, 0, 4);
		ID = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num = BitConverter.ToInt16(array, 0);
		byte[] array3 = new byte[num * 2];
		s.Read(array3, 0, num * 2);
		notes = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array2, 0, 4);
		characterID = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		level = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		childlevel = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		showlevel = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num2 = BitConverter.ToInt16(array, 0);
		byte[] array4 = new byte[num2 * 2];
		s.Read(array4, 0, num2 * 2);
		_name = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array2, 0, 4);
		stageType = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num3 = BitConverter.ToInt16(array, 0);
		byte[] array5 = new byte[num3 * 2];
		s.Read(array5, 0, num3 * 2);
		attrMain = Encoding.GetEncoding("unicode").GetString(array5, 0, array5.Length);
		s.Read(array, 0, 2);
		short num4 = BitConverter.ToInt16(array, 0);
		byte[] array6 = new byte[num4 * 2];
		s.Read(array6, 0, num4 * 2);
		skillLevelUp = Encoding.GetEncoding("unicode").GetString(array6, 0, array6.Length);
		s.Read(array2, 0, 4);
		talent = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num5 = BitConverter.ToInt16(array, 0);
		byte[] array7 = new byte[num5 * 2];
		s.Read(array7, 0, num5 * 2);
		costItems = Encoding.GetEncoding("unicode").GetString(array7, 0, array7.Length);
		s.Read(array2, 0, 4);
		skillType = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num6 = BitConverter.ToInt16(array, 0);
		byte[] array8 = new byte[num6 * 2];
		s.Read(array8, 0, num6 * 2);
		_description = Encoding.GetEncoding("unicode").GetString(array8, 0, array8.Length);
	}
}
