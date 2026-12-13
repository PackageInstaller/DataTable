using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public class GuildMemberExpeditionTeamInfo
{
	private List<GuildExpeditionTeamInfo> _0024Zf = new List<GuildExpeditionTeamInfo>();

	private Dictionary<int, int> _0024aF = new Dictionary<int, int>();

	public void _0024zG(GuildExpeditionTeamInfo _1)
	{
		_0024Zf.Add(_1);
		int value = _0024Zf.Count - 1;
		foreach (int charId in _1.CharIds)
		{
			_0024aF.Add(charId, value);
		}
	}

	public GuildExpeditionTeamInfo _0024ZG(int _1)
	{
		if (0 <= _1 && _1 < _0024Zf.Count)
		{
			return _0024Zf.get_Item(_1);
		}
		return null;
	}

	public GuildExpeditionTeamInfo _0024ah(int _1)
	{
		if (_0024aF.TryGetValue(_1, out var value) && 0 <= value && value < _0024Zf.Count)
		{
			return _0024Zf.get_Item(value);
		}
		return null;
	}

	public IEnumerable<GuildExpeditionTeamInfo> _0024Ah()
	{
		foreach (GuildExpeditionTeamInfo item in _0024Zf)
		{
			yield return item;
		}
	}

	public void _0024bh(int _1, List<int> _1)
	{
		if (_1 < 0)
		{
			return;
		}
		_0024Ch(_1 + 1, _1: false);
		GuildExpeditionTeamInfo guildExpeditionTeamInfo = _0024Zf.get_Item(_1);
		foreach (int charId in guildExpeditionTeamInfo.CharIds)
		{
			_0024aF.Remove(charId);
		}
		guildExpeditionTeamInfo.CharIds.Clear();
		foreach (int item in _1)
		{
			_0024Dh(item);
			guildExpeditionTeamInfo.CharIds.Add(item);
			_0024aF.set_Item(item, _1);
		}
	}

	public void _0024Bh(int _1, bool _1)
	{
		if (0 <= _1 && _1 < _0024Zf.Count)
		{
			_0024Zf.get_Item(_1).ColdState = _1;
		}
	}

	public void _0024ch()
	{
		foreach (GuildExpeditionTeamInfo item in _0024Zf)
		{
			item.ColdState = false;
		}
	}

	public void _0024Ch(int _1, bool _1)
	{
		while (_0024Zf.Count < _1)
		{
			GuildExpeditionTeamInfo guildExpeditionTeamInfo = new GuildExpeditionTeamInfo();
			guildExpeditionTeamInfo.ColdState = _1;
			_0024Zf.Add(guildExpeditionTeamInfo);
		}
	}

	public void _0024dh()
	{
		_0024Zf.Clear();
		_0024aF.Clear();
	}

	private void _0024Dh(int _1)
	{
		_0024ah(_1)?.CharIds.Remove(_1);
	}
}
