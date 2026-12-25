using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class BossChallengeExDataSectionBase : DataSection
{
	private readonly Dictionary<int, bool> _0024DTb = new Dictionary<int, bool>();

	protected Dictionary<int, BossChallengeExEntryInfo> m_entryInfos = new Dictionary<int, BossChallengeExEntryInfo>();

	public Dictionary<ActorSign, BossChallengeExSignFormationInfo> SignFormationInfos = new Dictionary<ActorSign, BossChallengeExSignFormationInfo>();

	public void _0024Vvc(int p1)
	{
		_0024DTb.set_Item(p1, true);
	}

	public bool _0024wvc(int p1)
	{
		if (_0024DTb.ContainsKey(p1))
		{
			return _0024DTb.get_Item(p1);
		}
		return false;
	}

	public void _0024Wvc(int p1)
	{
		if (_0024DTb.ContainsKey(p1))
		{
			_0024DTb.set_Item(p1, false);
		}
	}

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_BossChallengeEx;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_entryInfos.Clear();
		SignFormationInfos.Clear();
	}

	public BossChallengeExEntryInfo _0024xvc(int p1)
	{
		if (m_entryInfos.TryGetValue(p1, out var value))
		{
			return value;
		}
		return null;
	}

	public IEnumerable<BossChallengeExEntryInfo> _0024Xvc()
	{
		return m_entryInfos.Values;
	}

	public void _0024yvc(BossChallengeExEntryInfo p1)
	{
		m_entryInfos.Add(p1.Id, p1);
		_0024wHd();
	}
}
