using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public class TDPetHobbyTable : TDBaseTable<TDPetHobbyTable, TDPetHobby, int>
{
	protected override string tableName => "pet_hobby";

	protected override string fingerprint => "a1d405aa3023333d0ecbbf7ce5a2b7d1";

	public static Dictionary<int, double> GetHobbyFactors(int hobbyId)
	{
		Dictionary<int, double> dictionary = new Dictionary<int, double>();
		TDPetHobby data = TDBaseTable<TDPetHobbyTable, TDPetHobby, int>.GetData(hobbyId);
		if (data.rowOffset == 0)
		{
			return dictionary;
		}
		Dictionary<int, float> intFloatDict = Singleton<TableMgr>.Instance.GetIntFloatDict(data.baseAttributeVStr);
		if (intFloatDict == null)
		{
			return dictionary;
		}
		foreach (KeyValuePair<int, float> item in intFloatDict)
		{
			dictionary.set_Item(item.Key, (double)item.Value / 100.0);
		}
		return dictionary;
	}

	protected override void ClearExtend()
	{
	}

	protected override TDPetHobby OnGenData(TDPetHobby data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "hobby", 1 },
			{ "baseAttribute", 2 }
		};
	}
}
