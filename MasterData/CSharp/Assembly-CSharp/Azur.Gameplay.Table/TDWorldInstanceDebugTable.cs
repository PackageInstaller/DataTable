using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldInstanceDebugTable : TDBaseTable<TDWorldInstanceDebugTable, TDWorldInstanceDebug, int>
{
	public enum EInstanceIdType
	{
		SpawnerId,
		EnemyId
	}

	private Dictionary<EInstanceIdType, Dictionary<int, int>> m_InstanceIdDic = new Dictionary<EInstanceIdType, Dictionary<int, int>>();

	private bool m_InitData;

	protected override string tableName => "world_instance_debug";

	protected override string fingerprint => "4f63cd4735a2d4ce0095166b060cd1ee";

	public TDWorldInstanceDebug GetDataWithInstanceId(EInstanceIdType idType, int id)
	{
		TryInit();
		if (m_InstanceIdDic.TryGetValue(idType, out var value) && value.TryGetValue(id, out var value2))
		{
			return TDBaseTable<TDWorldInstanceDebugTable, TDWorldInstanceDebug, int>.GetData(value2);
		}
		return default;
	}

	protected override void ClearExtend()
	{
		if (m_InitData)
		{
			m_InstanceIdDic.Clear();
			m_InitData = false;
		}
	}

	public void TryInit()
	{
		if (m_InitData)
		{
			return;
		}
		m_InitData = true;
		foreach (KeyValuePair<int, TDWorldInstanceDebug> item in TDBaseTable<TDWorldInstanceDebugTable, TDWorldInstanceDebug, int>.GetInstance())
		{
			TDWorldInstanceDebug value = item.Value;
			int id = value.id;
			EInstanceIdType instanceIdType = (EInstanceIdType)value.instanceIdType;
			if (!m_InstanceIdDic.TryGetValue(instanceIdType, out var value2))
			{
				value2 = new Dictionary<int, int>();
				m_InstanceIdDic.Add(instanceIdType, value2);
			}
			value2.TryAdd(value.instanceId, id);
		}
	}

	protected override TDWorldInstanceDebug OnGenData(TDWorldInstanceDebug data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "instanceIdType", 1 },
			{ "instanceId", 2 },
			{ "LOD2SetPassCall", 3 },
			{ "LOD3SetPassCall", 4 }
		};
	}
}
