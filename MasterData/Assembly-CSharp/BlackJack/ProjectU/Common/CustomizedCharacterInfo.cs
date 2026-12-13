using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CustomizedCharacterInfo
{
	[CompilerGenerated]
	private int _0024geA;

	public List<int> SelectedActiveSkillIds = new List<int>();

	public List<int> SelectedPassiveSkillIds = new List<int>();

	public Dictionary<CharacterEquipType, long> EquipInfos = new Dictionary<CharacterEquipType, long>(EqualityComparer.m_characterEquipTypeComparer);

	public long[] SoulStoneInstanceIds = new long[3];

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024geA;
		}
		[CompilerGenerated]
		set
		{
			_0024geA = value;
		}
	}

	public EquipSeparatorCharacterInfo _0024nGb()
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = new EquipSeparatorCharacterInfo(CharId);
		equipSeparatorCharacterInfo.ActiveSkillIds.AddRange(SelectedActiveSkillIds);
		equipSeparatorCharacterInfo.PassiveSkillIds.AddRange(SelectedPassiveSkillIds);
		foreach (KeyValuePair<CharacterEquipType, long> equipInfo in EquipInfos)
		{
			equipSeparatorCharacterInfo.EquipInfos.set_Item(equipInfo.Key, equipInfo.Value);
		}
		SoulStoneInstanceIds.CopyTo(equipSeparatorCharacterInfo.SoulInstanceIds, 0);
		return equipSeparatorCharacterInfo;
	}

	public int _0024NGb()
	{
		return SelectedActiveSkillIds.Count + SelectedPassiveSkillIds.Count;
	}
}
