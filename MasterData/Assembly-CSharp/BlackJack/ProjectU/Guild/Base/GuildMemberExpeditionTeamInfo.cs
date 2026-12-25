using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public class GuildMemberExpeditionTeamInfo
{
	private List<GuildExpeditionTeamInfo> _0024Zf = new List<GuildExpeditionTeamInfo>();

	private Dictionary<int, int> _0024aF = new Dictionary<int, int>();

	public void _0024ZG(GuildExpeditionTeamInfo p1)
	{
		_0024Zf.Add(p1);
		int value = _0024Zf.Count - 1;
		foreach (int charId in p1.CharIds)
		{
			_0024aF.Add(charId, value);
		}
	}

	public GuildExpeditionTeamInfo _0024ah(int p1)
	{
		if (0 <= p1 && p1 < _0024Zf.Count)
		{
			return _0024Zf.get_Item(p1);
		}
		return null;
	}

	public GuildExpeditionTeamInfo _0024Ah(int p1)
	{
		if (_0024aF.TryGetValue(p1, out var value) && 0 <= value && value < _0024Zf.Count)
		{
			return _0024Zf.get_Item(value);
		}
		return null;
	}

	public IEnumerable<GuildExpeditionTeamInfo> _0024bh()
	{
		foreach (GuildExpeditionTeamInfo item in _0024Zf)
		{
			yield return item;
		}
	}

	public void _0024Bh(int p1, List<int> p2)
	{
		if (p1 < 0)
		{
			return;
		}
		_0024dh(p1 + 1, p2: false);
		GuildExpeditionTeamInfo guildExpeditionTeamInfo = _0024Zf.get_Item(p1);
		foreach (int charId in guildExpeditionTeamInfo.CharIds)
		{
			_0024aF.Remove(charId);
		}
		guildExpeditionTeamInfo.CharIds.Clear();
		foreach (int item in p2)
		{
			_0024eh(item);
			guildExpeditionTeamInfo.CharIds.Add(item);
			_0024aF.set_Item(item, p1);
		}
	}

	public void _0024ch(int p1, bool p2)
	{
		if (0 <= p1 && p1 < _0024Zf.Count)
		{
			_0024Zf.get_Item(p1).ColdState = p2;
		}
	}

	public void _0024Ch()
	{
		foreach (GuildExpeditionTeamInfo item in _0024Zf)
		{
			item.ColdState = false;
		}
	}

	public void _0024dh(int p1, bool p2)
	{
		while (_0024Zf.Count < p1)
		{
			GuildExpeditionTeamInfo guildExpeditionTeamInfo = new GuildExpeditionTeamInfo();
			guildExpeditionTeamInfo.ColdState = p2;
			_0024Zf.Add(guildExpeditionTeamInfo);
		}
	}

	public void _0024Dh()
	{
		_0024Zf.Clear();
		_0024aF.Clear();
	}

	private void _0024eh(int p1)
	{
		_0024Ah(p1)?.CharIds.Remove(p1);
	}
}
