using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldEmpTable : TDBaseTable<TDWorldEmpTable, TDWorldEmp, int>
{
	private Dictionary<int, List<int>> m_IdsToCityDict = new Dictionary<int, List<int>>();

	protected override string tableName => "world_emp";

	protected override string fingerprint => "b53e64de9de535cb8f484dc474103815";

	public static IReadOnlyList<int> GetIdListByCityId(int cityId)
	{
		TDBaseTable<TDWorldEmpTable, TDWorldEmp, int>.GetInstance().EnsureDataParsed();
		if (!TDBaseTable<TDWorldEmpTable, TDWorldEmp, int>.GetInstance().m_IdsToCityDict.TryGetValue(cityId, out var value))
		{
			return null;
		}
		return value;
	}

	protected override void ClearExtend()
	{
	}

	protected override void CompleteRowAdd(TDWorldEmp tdData)
	{
		int id = tdData.id;
		int sceneId = tdData.sceneId;
		if (!m_IdsToCityDict.TryGetValue(sceneId, out var value))
		{
			value = new List<int>();
			m_IdsToCityDict.Add(sceneId, value);
		}
		value.Add(id);
	}

	protected override TDWorldEmp OnGenData(TDWorldEmp data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "sceneId", 1 },
			{ "position", 2 },
			{ "rotation", 3 },
			{ "probability", 4 },
			{ "cdTime", 5 },
			{ "actionTempList", 6 }
		};
	}
}
