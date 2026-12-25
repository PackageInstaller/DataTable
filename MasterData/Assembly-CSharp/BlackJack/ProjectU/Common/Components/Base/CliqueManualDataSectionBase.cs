using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CliqueManualDataSectionBase : DataSection
{
	public HashSet<int> m_unlockCliqueManualIds = new HashSet<int>();

	public HashSet<int> m_unlockCliqueCharacterIds = new HashSet<int>();

	public Dictionary<int, CliqueMissionInfo> m_unlockCliqueMissionInfos = new Dictionary<int, CliqueMissionInfo>();

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_CliqueManual;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_unlockCliqueManualIds.Clear();
		m_unlockCliqueCharacterIds.Clear();
		m_unlockCliqueMissionInfos.Clear();
	}

	public bool _0024eVc(int p1)
	{
		return m_unlockCliqueManualIds.Contains(p1);
	}

	public void _0024EVc(int p1)
	{
		m_unlockCliqueManualIds.Add(p1);
		_0024wHd();
	}

	public IEnumerable<int> _0024fVc()
	{
		return m_unlockCliqueManualIds;
	}

	public bool _0024FVc(int p1)
	{
		return m_unlockCliqueCharacterIds.Contains(p1);
	}

	public void _0024gVc(int p1)
	{
		m_unlockCliqueCharacterIds.Add(p1);
		_0024wHd();
	}

	public IEnumerable<int> _0024GVc()
	{
		return m_unlockCliqueCharacterIds;
	}

	public bool _0024hVc(int p1)
	{
		return m_unlockCliqueMissionInfos.ContainsKey(p1);
	}

	public void _0024HVc(int p1, CliqueMissionState p2)
	{
		m_unlockCliqueMissionInfos.Add(p1, new CliqueMissionInfo(p1, p2));
		_0024wHd();
	}

	public CliqueMissionInfo _0024iVc(int p1)
	{
		CliqueMissionInfo value = null;
		m_unlockCliqueMissionInfos.TryGetValue(p1, out value);
		return value;
	}

	public IEnumerable<CliqueMissionInfo> _0024IVc()
	{
		return m_unlockCliqueMissionInfos.Values;
	}
}
