using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CharInstanceGodDemonRefInfo
{
	[CompilerGenerated]
	private Dictionary<int, CharInstanceGodDemonSlotInfo> _0024QcA;

	[CompilerGenerated]
	private Dictionary<int, CharInstanceGodDemonSlotInfo> _0024rcA;

	public Dictionary<int, CharInstanceGodDemonSlotInfo> GodDemonAttackLinks
	{
		[CompilerGenerated]
		get
		{
			return _0024QcA;
		}
		[CompilerGenerated]
		set
		{
			_0024QcA = value;
		}
	}

	public Dictionary<int, CharInstanceGodDemonSlotInfo> GodDemonDefendLinks
	{
		[CompilerGenerated]
		get
		{
			return _0024rcA;
		}
		[CompilerGenerated]
		set
		{
			_0024rcA = value;
		}
	}

	public CharInstanceGodDemonRefInfo _0024fGb()
	{
		CharInstanceGodDemonRefInfo charInstanceGodDemonRefInfo = new CharInstanceGodDemonRefInfo();
		if (GodDemonAttackLinks != null)
		{
			charInstanceGodDemonRefInfo.GodDemonAttackLinks = new Dictionary<int, CharInstanceGodDemonSlotInfo>();
			foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonAttackLink in GodDemonAttackLinks)
			{
				charInstanceGodDemonRefInfo.GodDemonAttackLinks.set_Item(godDemonAttackLink.Key, godDemonAttackLink.Value._0024GGb());
			}
		}
		if (GodDemonDefendLinks != null)
		{
			charInstanceGodDemonRefInfo.GodDemonDefendLinks = new Dictionary<int, CharInstanceGodDemonSlotInfo>();
			foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonDefendLink in GodDemonDefendLinks)
			{
				charInstanceGodDemonRefInfo.GodDemonDefendLinks.set_Item(godDemonDefendLink.Key, godDemonDefendLink.Value._0024GGb());
			}
		}
		return charInstanceGodDemonRefInfo;
	}

	public bool _0024FGb()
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

	public override bool Equals(object p1)
	{
		if (!(p1 is CharInstanceGodDemonRefInfo charInstanceGodDemonRefInfo))
		{
			if (!_0024FGb())
			{
				return false;
			}
		}
		else
		{
			if (!_0024gGb(GodDemonAttackLinks, charInstanceGodDemonRefInfo.GodDemonAttackLinks))
			{
				return false;
			}
			if (!_0024gGb(GodDemonDefendLinks, charInstanceGodDemonRefInfo.GodDemonDefendLinks))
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

	private bool _0024gGb(Dictionary<int, CharInstanceGodDemonSlotInfo> p1, Dictionary<int, CharInstanceGodDemonSlotInfo> p2)
	{
		if (p1 == null)
		{
			if (p2 != null && p2.Count > 0)
			{
				return false;
			}
		}
		else if (p2 == null)
		{
			if (p1.Count > 0)
			{
				return false;
			}
		}
		else
		{
			if (p1.Count != p2.Count)
			{
				return false;
			}
			foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> item in p1)
			{
				CharInstanceGodDemonSlotInfo value = item.Value;
				if (value == null)
				{
					return false;
				}
				if (!p2.TryGetValue(item.Key, out var value2))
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
