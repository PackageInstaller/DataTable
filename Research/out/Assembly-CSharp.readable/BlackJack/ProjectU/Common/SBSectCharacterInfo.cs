using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SBSectCharacterInfo
{
	[CompilerGenerated]
	private int _0024bqA;

	public List<int> SelectedActiveSkillIds = new List<int>();

	public List<int> SelectedPassiveSkillIds = new List<int>();

	public Dictionary<CharacterEquipType, long> EquipInfos = new Dictionary<CharacterEquipType, long>(EqualityComparer.m_characterEquipTypeComparer);

	public long[] SoulStoneInstanceIds = new long[3];

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024bqA;
		}
		[CompilerGenerated]
		set
		{
			_0024bqA = value;
		}
	}

	public static SBSectCharacterInfo _0024pLb(int p1)
	{
		return new SBSectCharacterInfo
		{
			CharId = p1
		};
	}

	public int _0024PLb()
	{
		return SelectedActiveSkillIds.Count + SelectedPassiveSkillIds.Count;
	}

	public Dictionary<CharacterEquipType, long> _0024qLb()
	{
		Dictionary<CharacterEquipType, long> dictionary = new Dictionary<CharacterEquipType, long>();
		foreach (KeyValuePair<CharacterEquipType, long> equipInfo in EquipInfos)
		{
			dictionary.set_Item(equipInfo.Key, equipInfo.Value);
		}
		return dictionary;
	}
}
