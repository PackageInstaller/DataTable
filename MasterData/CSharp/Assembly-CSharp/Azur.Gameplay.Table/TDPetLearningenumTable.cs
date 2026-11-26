using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetLearningenumTable : TDBaseTable<TDPetLearningenumTable, TDPetLearningenum, int>
{
	public struct EPetLearningEnumValueKey
	{
		public int id;

		public int enumId;
	}

	private static Dictionary<int, TDPetLearningenum> _enumData;

	private static List<TDPetLearningenum> _sortedEnums;

	private static HashSet<int> _sixDimAttrIds;

	private List<EPetLearningEnumValueKey> m_PetLearningEnumKeys;

	protected override string tableName => "pet_learningenum";

	protected override string fingerprint => "7af86720e091a70dd1ac1534ebf8595e";

	private void InitPetLearningEnumKeys()
	{
		if (m_PetLearningEnumKeys != null)
		{
			return;
		}
		EnsureDataParsed();
		m_PetLearningEnumKeys = new List<EPetLearningEnumValueKey>();
		foreach (KeyValuePair<int, TDPetLearningenum> item2 in TDBaseTable<TDPetLearningenumTable, TDPetLearningenum, int>.GetInstance())
		{
			TDPetLearningenum value = item2.Value;
			EPetLearningEnumValueKey item = new EPetLearningEnumValueKey
			{
				id = value.id,
				enumId = value.attributeEnum
			};
			m_PetLearningEnumKeys.Add(item);
		}
	}

	public TDPetLearningenum GetDataByEnumId(int enumId)
	{
		InitPetLearningEnumKeys();
		foreach (EPetLearningEnumValueKey petLearningEnumKey in m_PetLearningEnumKeys)
		{
			if (petLearningEnumKey.enumId == enumId)
			{
				return TDBaseTable<TDPetLearningenumTable, TDPetLearningenum, int>.GetData(petLearningEnumKey.id);
			}
		}
		return default;
	}

	private static void EnsureEnumData()
	{
		if (_enumData != null)
		{
			return;
		}
		_enumData = new Dictionary<int, TDPetLearningenum>();
		foreach (KeyValuePair<int, TDPetLearningenum> item in TDBaseTable<TDPetLearningenumTable, TDPetLearningenum, int>.GetInstance())
		{
			TDPetLearningenum value = item.Value;
			if (!_enumData.ContainsKey(value.attributeEnum))
			{
				_enumData.set_Item(value.attributeEnum, value);
			}
		}
	}

	public static TDPetLearningenum GetTplByEnumId(int enumId)
	{
		EnsureEnumData();
		if (_enumData.TryGetValue(enumId, out var value))
		{
			return value;
		}
		return default;
	}

	public static List<TDPetLearningenum> GetAllEnum(bool needSort)
	{
		EnsureEnumData();
		if (!needSort)
		{
			List<TDPetLearningenum> list = new List<TDPetLearningenum>();
			{
				foreach (KeyValuePair<int, TDPetLearningenum> item in TDBaseTable<TDPetLearningenumTable, TDPetLearningenum, int>.GetInstance())
				{
					list.Add(item.Value);
				}
				return list;
			}
		}
		if (_sortedEnums == null)
		{
			_sortedEnums = new List<TDPetLearningenum>();
			foreach (KeyValuePair<int, TDPetLearningenum> item2 in TDBaseTable<TDPetLearningenumTable, TDPetLearningenum, int>.GetInstance())
			{
				_sortedEnums.Add(item2.Value);
			}
			_sortedEnums.Sort((TDPetLearningenum a, TDPetLearningenum b) => a.order.CompareTo(b.order));
		}
		return _sortedEnums;
	}

	public static int GetEnumNum(TDPetLearningenum tpl)
	{
		return tpl.attributeEnum;
	}

	public static HashSet<int> GetSixDimAttrIds()
	{
		if (_sixDimAttrIds != null)
		{
			return _sixDimAttrIds;
		}
		_sixDimAttrIds = new HashSet<int>();
		List<TDPetLearningenum> allEnum = GetAllEnum(needSort: true);
		for (int i = 0; i < allEnum.Count; i++)
		{
			int enumNum = GetEnumNum(allEnum.get_Item(i));
			if (enumNum == 0)
			{
				continue;
			}
			_sixDimAttrIds.Add(enumNum);
			if (!TDBattleInfoTable.HasAttrGroup(enumNum))
			{
				continue;
			}
			Dictionary<int, TDBattleInfo> attrGroupMembers = TDBattleInfoTable.GetAttrGroupMembers(enumNum);
			if (attrGroupMembers == null)
			{
				continue;
			}
			foreach (TDBattleInfo value in attrGroupMembers.Values)
			{
				_sixDimAttrIds.Add(value.attrVal);
			}
		}
		return _sixDimAttrIds;
	}

	protected override void ClearExtend()
	{
		m_PetLearningEnumKeys = null;
		_enumData = null;
		_sortedEnums = null;
		_sixDimAttrIds = null;
	}

	protected override TDPetLearningenum OnGenData(TDPetLearningenum data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "attributeEnum", 2 },
			{ "order", 3 },
			{ "color", 4 },
			{ "newIcon", 5 }
		};
	}
}
