using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class BossChallengeExDataSectionBase : DataSection
{
	private readonly Dictionary<int, bool> _0024Kqb = new Dictionary<int, bool>();

	protected Dictionary<int, BossChallengeExEntryInfo> m_entryInfos = new Dictionary<int, BossChallengeExEntryInfo>();

	public Dictionary<ActorSign, BossChallengeExSignFormationInfo> SignFormationInfos = new Dictionary<ActorSign, BossChallengeExSignFormationInfo>();

	public void _0024Fqc(int _1)
	{
		_0024Kqb.set_Item(_1, true);
	}

	public bool _0024gqc(int _1)
	{
		if (_0024Kqb.ContainsKey(_1))
		{
			return _0024Kqb.get_Item(_1);
		}
		return false;
	}

	public void _0024Gqc(int _1)
	{
		if (_0024Kqb.ContainsKey(_1))
		{
			_0024Kqb.set_Item(_1, false);
		}
	}

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_BossChallengeEx;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_entryInfos.Clear();
		SignFormationInfos.Clear();
	}

	public BossChallengeExEntryInfo _0024hqc(int _1)
	{
		if (m_entryInfos.TryGetValue(_1, out var value))
		{
			return value;
		}
		return null;
	}

	public IEnumerable<BossChallengeExEntryInfo> _0024Hqc()
	{
		return m_entryInfos.Values;
	}

	public void _0024iqc(BossChallengeExEntryInfo _1)
	{
		m_entryInfos.Add(_1.Id, _1);
		_0024scd();
	}
}
