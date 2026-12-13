using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CliqueManualDataSectionBase : DataSection
{
	public HashSet<int> m_unlockCliqueManualIds = new HashSet<int>();

	public HashSet<int> m_unlockCliqueCharacterIds = new HashSet<int>();

	public Dictionary<int, CliqueMissionInfo> m_unlockCliqueMissionInfos = new Dictionary<int, CliqueMissionInfo>();

	public override DataSectionId _0024GkD()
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

	public bool _0024oqc(int _1)
	{
		return m_unlockCliqueManualIds.Contains(_1);
	}

	public void _0024Oqc(int _1)
	{
		m_unlockCliqueManualIds.Add(_1);
		_0024scd();
	}

	public IEnumerable<int> _0024pqc()
	{
		return m_unlockCliqueManualIds;
	}

	public bool _0024Pqc(int _1)
	{
		return m_unlockCliqueCharacterIds.Contains(_1);
	}

	public void _0024qqc(int _1)
	{
		m_unlockCliqueCharacterIds.Add(_1);
		_0024scd();
	}

	public IEnumerable<int> _0024Qqc()
	{
		return m_unlockCliqueCharacterIds;
	}

	public bool _0024rqc(int _1)
	{
		return m_unlockCliqueMissionInfos.ContainsKey(_1);
	}

	public void _0024Rqc(int _1, CliqueMissionState _1)
	{
		m_unlockCliqueMissionInfos.Add(_1, new CliqueMissionInfo(_1, _1));
		_0024scd();
	}

	public CliqueMissionInfo _0024sqc(int _1)
	{
		CliqueMissionInfo value = null;
		m_unlockCliqueMissionInfos.TryGetValue(_1, out value);
		return value;
	}

	public IEnumerable<CliqueMissionInfo> _0024Sqc()
	{
		return m_unlockCliqueMissionInfos.Values;
	}
}
