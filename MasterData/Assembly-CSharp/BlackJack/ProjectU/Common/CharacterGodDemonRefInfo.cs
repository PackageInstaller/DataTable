using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace BlackJack.ProjectU.Common;

public class CharacterGodDemonRefInfo
{
	[CompilerGenerated]
	private Dictionary<int, CharacterGodDemonSlotInfo> _0024XdA;

	[CompilerGenerated]
	private Dictionary<int, CharacterGodDemonSlotInfo> _0024ydA;

	public Dictionary<int, CharacterGodDemonSlotInfo> GodDemonAttackLinks
	{
		[CompilerGenerated]
		get
		{
			return _0024XdA;
		}
		[CompilerGenerated]
		set
		{
			_0024XdA = value;
		}
	}

	public Dictionary<int, CharacterGodDemonSlotInfo> GodDemonDefendLinks
	{
		[CompilerGenerated]
		get
		{
			return _0024ydA;
		}
		[CompilerGenerated]
		set
		{
			_0024ydA = value;
		}
	}

	public static CharacterGodDemonRefInfo _0024Hhb(CharInstanceGodDemonRefInfo p1)
	{
		CharacterGodDemonRefInfo characterGodDemonRefInfo = new CharacterGodDemonRefInfo();
		if (p1 == null)
		{
			return characterGodDemonRefInfo;
		}
		if (p1.GodDemonAttackLinks != null)
		{
			if (characterGodDemonRefInfo.GodDemonAttackLinks == null)
			{
				characterGodDemonRefInfo.GodDemonAttackLinks = new Dictionary<int, CharacterGodDemonSlotInfo>();
			}
			foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonAttackLink in p1.GodDemonAttackLinks)
			{
				CharacterGodDemonSlotInfo characterGodDemonSlotInfo = CharacterGodDemonSlotInfo._0024Ihb(godDemonAttackLink.Value);
				if (characterGodDemonSlotInfo != null)
				{
					characterGodDemonRefInfo.GodDemonAttackLinks.set_Item(godDemonAttackLink.Key, characterGodDemonSlotInfo);
				}
			}
		}
		if (p1.GodDemonDefendLinks != null)
		{
			if (characterGodDemonRefInfo.GodDemonDefendLinks == null)
			{
				characterGodDemonRefInfo.GodDemonDefendLinks = new Dictionary<int, CharacterGodDemonSlotInfo>();
			}
			foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonDefendLink in p1.GodDemonDefendLinks)
			{
				CharacterGodDemonSlotInfo characterGodDemonSlotInfo2 = CharacterGodDemonSlotInfo._0024Ihb(godDemonDefendLink.Value);
				if (characterGodDemonSlotInfo2 != null)
				{
					characterGodDemonRefInfo.GodDemonDefendLinks.set_Item(godDemonDefendLink.Key, characterGodDemonSlotInfo2);
				}
			}
		}
		return characterGodDemonRefInfo;
	}

	public CharacterGodDemonRefInfo _0024ihb()
	{
		CharacterGodDemonRefInfo characterGodDemonRefInfo = new CharacterGodDemonRefInfo();
		if (GodDemonAttackLinks != null)
		{
			characterGodDemonRefInfo.GodDemonAttackLinks = new Dictionary<int, CharacterGodDemonSlotInfo>();
			foreach (KeyValuePair<int, CharacterGodDemonSlotInfo> godDemonAttackLink in GodDemonAttackLinks)
			{
				characterGodDemonRefInfo.GodDemonAttackLinks.set_Item(godDemonAttackLink.Key, godDemonAttackLink.Value._0024jhb());
			}
		}
		if (GodDemonDefendLinks != null)
		{
			characterGodDemonRefInfo.GodDemonDefendLinks = new Dictionary<int, CharacterGodDemonSlotInfo>();
			foreach (KeyValuePair<int, CharacterGodDemonSlotInfo> godDemonDefendLink in GodDemonDefendLinks)
			{
				characterGodDemonRefInfo.GodDemonDefendLinks.set_Item(godDemonDefendLink.Key, godDemonDefendLink.Value._0024jhb());
			}
		}
		return characterGodDemonRefInfo;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (GodDemonAttackLinks != null)
		{
			foreach (CharacterGodDemonSlotInfo value in GodDemonAttackLinks.Values)
			{
				stringBuilder.Append(value.ToString());
			}
		}
		if (GodDemonDefendLinks != null)
		{
			foreach (CharacterGodDemonSlotInfo value2 in GodDemonDefendLinks.Values)
			{
				stringBuilder.Append(value2.ToString());
			}
		}
		return stringBuilder.ToString();
	}
}
