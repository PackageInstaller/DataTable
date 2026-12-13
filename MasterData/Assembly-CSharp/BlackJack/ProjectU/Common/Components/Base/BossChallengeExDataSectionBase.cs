using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class BossChallengeExDataSectionBase : DataSection
{
	private readonly Dictionary<int, bool> _0024htb = new Dictionary<int, bool>();

	protected Dictionary<int, BossChallengeExEntryInfo> m_entryInfos = new Dictionary<int, BossChallengeExEntryInfo>();

	public Dictionary<ActorSign, BossChallengeExSignFormationInfo> SignFormationInfos = new Dictionary<ActorSign, BossChallengeExSignFormationInfo>();

	public void _0024AUc(int _1)
	{
		_0024htb.set_Item(_1, true);
	}

	public bool _0024bUc(int _1)
	{
		if (_0024htb.ContainsKey(_1))
		{
			return _0024htb.get_Item(_1);
		}
		return false;
	}

	public void _0024BUc(int _1)
	{
		if (_0024htb.ContainsKey(_1))
		{
			_0024htb.set_Item(_1, false);
		}
	}

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_BossChallengeEx;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_entryInfos.Clear();
		SignFormationInfos.Clear();
	}

	public BossChallengeExEntryInfo _0024cUc(int _1)
	{
		if (m_entryInfos.TryGetValue(_1, out var value))
		{
			return value;
		}
		return null;
	}

	public IEnumerable<BossChallengeExEntryInfo> _0024CUc()
	{
		return m_entryInfos.Values;
	}

	public void _0024dUc(BossChallengeExEntryInfo _1)
	{
		m_entryInfos.Add(_1.Id, _1);
		_0024uGd();
	}
}
