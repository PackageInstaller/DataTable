using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CharInstanceGodDemonRefInfo
{
	[CompilerGenerated]
	private Dictionary<int, CharInstanceGodDemonSlotInfo> _0024VBA;

	[CompilerGenerated]
	private Dictionary<int, CharInstanceGodDemonSlotInfo> _0024wBA;

	public Dictionary<int, CharInstanceGodDemonSlotInfo> GodDemonAttackLinks
	{
		[CompilerGenerated]
		get
		{
			return _0024VBA;
		}
		[CompilerGenerated]
		set
		{
			_0024VBA = value;
		}
	}

	public Dictionary<int, CharInstanceGodDemonSlotInfo> GodDemonDefendLinks
	{
		[CompilerGenerated]
		get
		{
			return _0024wBA;
		}
		[CompilerGenerated]
		set
		{
			_0024wBA = value;
		}
	}

	public CharInstanceGodDemonRefInfo _0024WFb()
	{
		CharInstanceGodDemonRefInfo charInstanceGodDemonRefInfo = new CharInstanceGodDemonRefInfo();
		if (GodDemonAttackLinks != null)
		{
			charInstanceGodDemonRefInfo.GodDemonAttackLinks = new Dictionary<int, CharInstanceGodDemonSlotInfo>();
			foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonAttackLink in GodDemonAttackLinks)
			{
				charInstanceGodDemonRefInfo.GodDemonAttackLinks.set_Item(godDemonAttackLink.Key, godDemonAttackLink.Value._0024yFb());
			}
		}
		if (GodDemonDefendLinks != null)
		{
			charInstanceGodDemonRefInfo.GodDemonDefendLinks = new Dictionary<int, CharInstanceGodDemonSlotInfo>();
			foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonDefendLink in GodDemonDefendLinks)
			{
				charInstanceGodDemonRefInfo.GodDemonDefendLinks.set_Item(godDemonDefendLink.Key, godDemonDefendLink.Value._0024yFb());
			}
		}
		return charInstanceGodDemonRefInfo;
	}

	public bool _0024xFb()
	{
		if (GodDemonAttackLinks != null && GodDemonAttackLinks.Count > 0)
		{
			return false;
		}
		if (GodDemonDefendLinks != null && GodDemonDefendLinks.Count > 0)
		{
			return false;
		}
		return true;
	}

	public override bool Equals(object _1)
	{
		if (!(_1 is CharInstanceGodDemonRefInfo charInstanceGodDemonRefInfo))
		{
			if (!_0024xFb())
			{
				return false;
			}
		}
		else
		{
			if (!_0024XFb(GodDemonAttackLinks, charInstanceGodDemonRefInfo.GodDemonAttackLinks))
			{
				return false;
			}
			if (!_0024XFb(GodDemonDefendLinks, charInstanceGodDemonRefInfo.GodDemonDefendLinks))
			{
				return false;
			}
		}
		return true;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	private bool _0024XFb(Dictionary<int, CharInstanceGodDemonSlotInfo> _1, Dictionary<int, CharInstanceGodDemonSlotInfo> _1)
	{
		if (_1 == null)
		{
			if (_1 != null && _1.Count > 0)
			{
				return false;
			}
		}
		else if (_1 == null)
		{
			if (_1.Count > 0)
			{
				return false;
			}
		}
		else
		{
			if (_1.Count != _1.Count)
			{
				return false;
			}
			foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> item in _1)
			{
				CharInstanceGodDemonSlotInfo value = item.Value;
				if (value == null)
				{
					return false;
				}
				if (!_1.TryGetValue(item.Key, out var value2))
				{
					return false;
				}
				if (!value.Equals(value2))
				{
					return false;
				}
			}
		}
		return true;
	}
}
