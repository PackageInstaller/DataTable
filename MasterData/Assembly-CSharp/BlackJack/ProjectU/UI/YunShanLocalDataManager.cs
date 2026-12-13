using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

internal class YunShanLocalDataManager : SingletonLocalDataManager<YunShanLocalDataManager, YunShanLocalData>
{
	private const string LocalSaveKey = "YunShan_{0}_{1}";

	private const float FlushIntervalTime = 1f;

	private float m_lastFlushTime;

	private static int m_entryId;

	protected override string GetRealPrefKey()
	{
		string arg = GameStaticVar.gamePlayer._0024PeD();
		return $"YunShan_{arg}_{m_entryId}";
	}

	public static void SetEntryId(int _1)
	{
		if (m_entryId != _1)
		{
			if (Singleton<YunShanLocalDataManager>.HasInstance)
			{
				CleanData();
			}
			m_entryId = _1;
		}
	}

	public static void CleanData()
	{
		Singleton<YunShanLocalDataManager>.DestroyInstance();
	}

	public bool GetPositionByAreaId(int _1, out Vector3 _1)
	{
		return m_localData.m_area2PositionDic.TryGetValue(_1, out _1);
	}

	public void SavePositionByAreaId(int _1, Vector3 _1)
	{
		m_localData.m_area2PositionDic.set_Item(_1, _1);
		Save();
	}

	public void Tick()
	{
		if (m_lastFlushTime + 1f < Time.realtimeSinceStartup)
		{
			m_lastFlushTime = Time.realtimeSinceStartup;
			FlushSave();
		}
	}
}
