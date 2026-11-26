using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDProductsMaterialGroupTable : TDBaseTable<TDProductsMaterialGroupTable, TDProductsMaterialGroup, int>
{
	private Dictionary<int, List<TDProductsMaterialGroup>> m_materialMapOfGroupID;

	private bool m_isCache;

	protected override string tableName => "products_material_group";

	protected override string fingerprint => "ac7a94c0d8baca4a0b2005a049043ba4";

	protected override void ClearExtend()
	{
		m_materialMapOfGroupID?.Clear();
		m_isCache = false;
	}

	private void EnsureCacheParsed()
	{
		if (m_isCache)
		{
			return;
		}
		m_materialMapOfGroupID = new Dictionary<int, List<TDProductsMaterialGroup>>();
		foreach (KeyValuePair<int, TDProductsMaterialGroup> item in TDBaseTable<TDProductsMaterialGroupTable, TDProductsMaterialGroup, int>.GetInstance())
		{
			int materialGroupId = item.Value.materialGroupId;
			if (!m_materialMapOfGroupID.TryGetValue(materialGroupId, out var value))
			{
				value = new List<TDProductsMaterialGroup>();
				m_materialMapOfGroupID.Add(materialGroupId, value);
			}
			value.Add(item.Value);
		}
		foreach (List<TDProductsMaterialGroup> value2 in m_materialMapOfGroupID.Values)
		{
			value2.Sort((TDProductsMaterialGroup a, TDProductsMaterialGroup b) => a.id.CompareTo(b.id));
		}
		m_isCache = true;
	}

	public static List<TDProductsMaterialGroup> GetMaterialGroupsByGroupID(int groupId)
	{
		TDBaseTable<TDProductsMaterialGroupTable, TDProductsMaterialGroup, int>.GetInstance().EnsureDataParsed();
		TDBaseTable<TDProductsMaterialGroupTable, TDProductsMaterialGroup, int>.GetInstance().EnsureCacheParsed();
		TDBaseTable<TDProductsMaterialGroupTable, TDProductsMaterialGroup, int>.GetInstance().m_materialMapOfGroupID.TryGetValue(groupId, out var value);
		return value;
	}

	protected override TDProductsMaterialGroup OnGenData(TDProductsMaterialGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "Id", 0 },
			{ "materialGroupId", 1 },
			{ "material", 2 }
		};
	}
}
