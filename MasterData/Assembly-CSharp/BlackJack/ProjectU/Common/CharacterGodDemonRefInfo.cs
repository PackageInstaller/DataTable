using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace BlackJack.ProjectU.Common;

public class CharacterGodDemonRefInfo
{
	[CompilerGenerated]
	private Dictionary<int, CharacterGodDemonSlotInfo> _0024CdA;

	[CompilerGenerated]
	private Dictionary<int, CharacterGodDemonSlotInfo> _0024ddA;

	public Dictionary<int, CharacterGodDemonSlotInfo> GodDemonAttackLinks
	{
		[CompilerGenerated]
		get
		{
			return _0024CdA;
		}
		[CompilerGenerated]
		set
		{
			_0024CdA = value;
		}
	}

	public Dictionary<int, CharacterGodDemonSlotInfo> GodDemonDefendLinks
	{
		[CompilerGenerated]
		get
		{
			return _0024ddA;
		}
		[CompilerGenerated]
		set
		{
			_0024ddA = value;
		}
	}

	public static CharacterGodDemonRefInfo _0024zgb(CharInstanceGodDemonRefInfo _1)
	{
		CharacterGodDemonRefInfo characterGodDemonRefInfo = new CharacterGodDemonRefInfo();
		if (_1 == null)
		{
			return characterGodDemonRefInfo;
		}
		if (_1.GodDemonAttackLinks != null)
		{
			if (characterGodDemonRefInfo.GodDemonAttackLinks == null)
			{
				characterGodDemonRefInfo.GodDemonAttackLinks = new Dictionary<int, CharacterGodDemonSlotInfo>();
			}
			foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonAttackLink in _1.GodDemonAttackLinks)
			{
				CharacterGodDemonSlotInfo characterGodDemonSlotInfo = CharacterGodDemonSlotInfo._0024aGb(godDemonAttackLink.Value);
				if (characterGodDemonSlotInfo != null)
				{
					characterGodDemonRefInfo.GodDemonAttackLinks.set_Item(godDemonAttackLink.Key, characterGodDemonSlotInfo);
				}
			}
		}
		if (_1.GodDemonDefendLinks != null)
		{
			if (characterGodDemonRefInfo.GodDemonDefendLinks == null)
			{
				characterGodDemonRefInfo.GodDemonDefendLinks = new Dictionary<int, CharacterGodDemonSlotInfo>();
			}
			foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonDefendLink in _1.GodDemonDefendLinks)
			{
				CharacterGodDemonSlotInfo characterGodDemonSlotInfo2 = CharacterGodDemonSlotInfo._0024aGb(godDemonDefendLink.Value);
				if (characterGodDemonSlotInfo2 != null)
				{
					characterGodDemonRefInfo.GodDemonDefendLinks.set_Item(godDemonDefendLink.Key, characterGodDemonSlotInfo2);
				}
			}
		}
		return characterGodDemonRefInfo;
	}

	public CharacterGodDemonRefInfo _0024Zgb()
	{
		CharacterGodDemonRefInfo characterGodDemonRefInfo = new CharacterGodDemonRefInfo();
		if (GodDemonAttackLinks != null)
		{
			characterGodDemonRefInfo.GodDemonAttackLinks = new Dictionary<int, CharacterGodDemonSlotInfo>();
			foreach (KeyValuePair<int, CharacterGodDemonSlotInfo> godDemonAttackLink in GodDemonAttackLinks)
			{
				characterGodDemonRefInfo.GodDemonAttackLinks.set_Item(godDemonAttackLink.Key, godDemonAttackLink.Value._0024AGb());
			}
		}
		if (GodDemonDefendLinks != null)
		{
			characterGodDemonRefInfo.GodDemonDefendLinks = new Dictionary<int, CharacterGodDemonSlotInfo>();
			foreach (KeyValuePair<int, CharacterGodDemonSlotInfo> godDemonDefendLink in GodDemonDefendLinks)
			{
				characterGodDemonRefInfo.GodDemonDefendLinks.set_Item(godDemonDefendLink.Key, godDemonDefendLink.Value._0024AGb());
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
