using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CliqueManualDataSectionBase : DataSection
{
	public HashSet<int> m_unlockCliqueManualIds = new HashSet<int>();

	public HashSet<int> m_unlockCliqueCharacterIds = new HashSet<int>();

	public Dictionary<int, CliqueMissionInfo> m_unlockCliqueMissionInfos = new Dictionary<int, CliqueMissionInfo>();

	public override DataSectionId _0024WpD()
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

	public bool _0024jUc(int _1)
	{
		return m_unlockCliqueManualIds.Contains(_1);
	}

	public void _0024JUc(int _1)
	{
		m_unlockCliqueManualIds.Add(_1);
		_0024uGd();
	}

	public IEnumerable<int> _0024kUc()
	{
		return m_unlockCliqueManualIds;
	}

	public bool _0024KUc(int _1)
	{
		return m_unlockCliqueCharacterIds.Contains(_1);
	}

	public void _0024lUc(int _1)
	{
		m_unlockCliqueCharacterIds.Add(_1);
		_0024uGd();
	}

	public IEnumerable<int> _0024LUc()
	{
		return m_unlockCliqueCharacterIds;
	}

	public bool _0024mUc(int _1)
	{
		return m_unlockCliqueMissionInfos.ContainsKey(_1);
	}

	public void _0024MUc(int _1, CliqueMissionState _1)
	{
		m_unlockCliqueMissionInfos.Add(_1, new CliqueMissionInfo(_1, _1));
		_0024uGd();
	}

	public CliqueMissionInfo _0024nUc(int _1)
	{
		CliqueMissionInfo value = null;
		m_unlockCliqueMissionInfos.TryGetValue(_1, out value);
		return value;
	}

	public IEnumerable<CliqueMissionInfo> _0024NUc()
	{
		return m_unlockCliqueMissionInfos.Values;
	}
}
