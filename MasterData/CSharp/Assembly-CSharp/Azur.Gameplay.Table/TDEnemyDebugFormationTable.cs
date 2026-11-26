using System.Collections.Generic;
using Azur.Gameplay.Log;

namespace Azur.Gameplay.Table;

public class TDEnemyDebugFormationTable : TDBaseTable<TDEnemyDebugFormationTable, TDEnemyDebugFormation, int>
{
	public Dictionary<int, Dictionary<int, TDEnemyDebugFormation>> m_waveData;

	public List<int> m_waveIdList;

	protected override string tableName => "enemy_debug_formation";

	protected override string fingerprint => "0e85cc21f91cccf5fe6a140ca1dd9b80";

	protected override void ClearExtend()
	{
		m_waveData = null;
		m_waveIdList = null;
	}

	private void TryInit()
	{
		if (m_waveData != null)
		{
			return;
		}
		EnsureDataParsed();
		m_waveIdList = new List<int>();
		m_waveData = new Dictionary<int, Dictionary<int, TDEnemyDebugFormation>>();
		using TableEnumerator tableEnumerator = GetEnumerator();
		while (tableEnumerator.MoveNext())
		{
			TDEnemyDebugFormation value = tableEnumerator.Current.Value;
			if (!m_waveData.ContainsKey(value.wave))
			{
				m_waveIdList.Add(value.wave);
				m_waveData.Add(value.wave, new Dictionary<int, TDEnemyDebugFormation>());
			}
			if (m_waveData.get_Item(value.wave).ContainsKey(value.sub_wave))
			{
				MJLog.LogError("战斗模拟器debug阵容配置出错,波次{0},副波次{1}的配置有重复", value.wave, value.sub_wave);
			}
			m_waveData.get_Item(value.wave).set_Item(value.sub_wave, value);
		}
	}

	public static TDEnemyDebugFormation GetData(int waveId, int subWaveId)
	{
		TDBaseTable<TDEnemyDebugFormationTable, TDEnemyDebugFormation, int>.GetInstance().TryInit();
		if (!TDBaseTable<TDEnemyDebugFormationTable, TDEnemyDebugFormation, int>.GetInstance().m_waveData.ContainsKey(waveId))
		{
			return TDBaseTable<TDEnemyDebugFormationTable, TDEnemyDebugFormation, int>.GetData(waveId * 1000 + subWaveId);
		}
		if (!TDBaseTable<TDEnemyDebugFormationTable, TDEnemyDebugFormation, int>.GetInstance().m_waveData.get_Item(waveId).ContainsKey(subWaveId))
		{
			return TDBaseTable<TDEnemyDebugFormationTable, TDEnemyDebugFormation, int>.GetData(waveId * 1000 + subWaveId);
		}
		return TDBaseTable<TDEnemyDebugFormationTable, TDEnemyDebugFormation, int>.GetInstance().m_waveData.get_Item(waveId).get_Item(subWaveId);
	}

	protected override TDEnemyDebugFormation OnGenData(TDEnemyDebugFormation data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "monster_list", 1 },
			{ "formation_list", 2 },
			{ "wave", 3 },
			{ "sub_wave", 4 },
			{ "wave_time", 5 }
		};
	}
}
