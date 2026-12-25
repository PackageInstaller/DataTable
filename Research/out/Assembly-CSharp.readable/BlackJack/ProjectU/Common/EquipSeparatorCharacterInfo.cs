using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class EquipSeparatorCharacterInfo
{
	[CompilerGenerated]
	private int _0024TEA;

	[CompilerGenerated]
	private List<int> _0024uEA;

	[CompilerGenerated]
	private List<int> _0024UEA;

	[CompilerGenerated]
	private Dictionary<CharacterEquipType, long> _0024vEA;

	[CompilerGenerated]
	private long[] _0024VEA;

	[CompilerGenerated]
	private int _0024wEA;

	[CompilerGenerated]
	private int _0024WEA;

	[CompilerGenerated]
	private int _0024xEA;

	[CompilerGenerated]
	private CharacterGodDemonRefInfo _0024XEA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024TEA;
		}
		[CompilerGenerated]
		private set
		{
			_0024TEA = value;
		}
	}

	public List<int> ActiveSkillIds
	{
		[CompilerGenerated]
		get
		{
			return _0024uEA;
		}
		[CompilerGenerated]
		private set
		{
			_0024uEA = value;
		}
	}

	public List<int> PassiveSkillIds
	{
		[CompilerGenerated]
		get
		{
			return _0024UEA;
		}
		[CompilerGenerated]
		private set
		{
			_0024UEA = value;
		}
	}

	public Dictionary<CharacterEquipType, long> EquipInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024vEA;
		}
		[CompilerGenerated]
		private set
		{
			_0024vEA = value;
		}
	}

	public long[] SoulInstanceIds
	{
		[CompilerGenerated]
		get
		{
			return _0024VEA;
		}
		[CompilerGenerated]
		private set
		{
			_0024VEA = value;
		}
	}

	public int EnhanceFabaoId
	{
		[CompilerGenerated]
		get
		{
			return _0024wEA;
		}
		[CompilerGenerated]
		set
		{
			_0024wEA = value;
		}
	}

	public int EnhanceSlot
	{
		[CompilerGenerated]
		get
		{
			return _0024WEA;
		}
		[CompilerGenerated]
		set
		{
			_0024WEA = value;
		}
	}

	public int BigStarStepId
	{
		[CompilerGenerated]
		get
		{
			return _0024xEA;
		}
		[CompilerGenerated]
		set
		{
			_0024xEA = value;
		}
	}

	public CharacterGodDemonRefInfo GodDemonInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024XEA;
		}
		[CompilerGenerated]
		set
		{
			_0024XEA = value;
		}
	}

	public EquipSeparatorCharacterInfo(int p1)
	{
		CharId = p1;
		ActiveSkillIds = new List<int>();
		PassiveSkillIds = new List<int>();
		EquipInfos = new Dictionary<CharacterEquipType, long>(EqualityComparer.m_characterEquipTypeComparer);
		SoulInstanceIds = new long[3];
		EnhanceFabaoId = 0;
		EnhanceSlot = 0;
		BigStarStepId = 0;
		GodDemonInfo = new CharacterGodDemonRefInfo();
	}

	public EquipSeparatorCharacterInfo _0024CHb()
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = new EquipSeparatorCharacterInfo(CharId);
		equipSeparatorCharacterInfo.ActiveSkillIds.AddRange(ActiveSkillIds);
		equipSeparatorCharacterInfo.PassiveSkillIds.AddRange(PassiveSkillIds);
		foreach (KeyValuePair<CharacterEquipType, long> equipInfo in EquipInfos)
		{
			equipSeparatorCharacterInfo.EquipInfos.set_Item(equipInfo.Key, equipInfo.Value);
		}
		SoulInstanceIds.CopyTo(equipSeparatorCharacterInfo.SoulInstanceIds, 0);
		equipSeparatorCharacterInfo.EnhanceFabaoId = EnhanceFabaoId;
		equipSeparatorCharacterInfo.EnhanceSlot = EnhanceSlot;
		equipSeparatorCharacterInfo.BigStarStepId = BigStarStepId;
		if (GodDemonInfo != null)
		{
			equipSeparatorCharacterInfo.GodDemonInfo = GodDemonInfo._0024ihb();
		}
		return equipSeparatorCharacterInfo;
	}

	public void _0024dHb()
	{
		EquipInfos.Clear();
		for (int i = 0; i < SoulInstanceIds.Length; i++)
		{
			SoulInstanceIds[i] = 0L;
		}
		EnhanceFabaoId = 0;
		EnhanceSlot = 0;
		GodDemonInfo = new CharacterGodDemonRefInfo();
	}

	public int _0024DHb()
	{
		return ActiveSkillIds.Count + PassiveSkillIds.Count;
	}

	public bool _0024eHb()
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(CharId);
		if (configDataCharacterInfo == null)
		{
			return false;
		}
		if (configDataCharacterInfo.ActorSign != ActorSign.ActorSign_God)
		{
			return configDataCharacterInfo.ActorSign == ActorSign.ActorSign_Demon;
		}
		return true;
	}

	public IEnumerable<int> _0024EHb()
	{
		if (GodDemonInfo == null)
		{
			yield break;
		}
		List<int> list = new List<int>();
		List<CharacterGodDemonSlotInfo> list2 = new List<CharacterGodDemonSlotInfo>();
		if (GodDemonInfo.GodDemonAttackLinks != null)
		{
			list2.Clear();
			list2.AddRange(GodDemonInfo.GodDemonAttackLinks.Values);
			list2.Sort((CharacterGodDemonSlotInfo p1, CharacterGodDemonSlotInfo p2) => p1.DisplayOrder - p2.DisplayOrder);
			foreach (CharacterGodDemonSlotInfo item in list2)
			{
				if (item.JoinCharId > 0)
				{
					list.Add(item.JoinCharId);
				}
			}
		}
		if (GodDemonInfo.GodDemonDefendLinks != null)
		{
			list2.Clear();
			list2.AddRange(GodDemonInfo.GodDemonDefendLinks.Values);
			list2.Sort((CharacterGodDemonSlotInfo p1, CharacterGodDemonSlotInfo p2) => p1.DisplayOrder - p2.DisplayOrder);
			foreach (CharacterGodDemonSlotInfo item2 in list2)
			{
				if (item2.JoinCharId > 0)
				{
					list.Add(item2.JoinCharId);
				}
			}
		}
		foreach (int item3 in list)
		{
			yield return item3;
		}
	}

	public bool _0024fHb(int p1, out bool p2, out CharacterGodDemonSlotInfo p3)
	{
		p2 = false;
		p3 = null;
		if (GodDemonInfo == null)
		{
			return false;
		}
		if (GodDemonInfo.GodDemonAttackLinks != null)
		{
			foreach (CharacterGodDemonSlotInfo value in GodDemonInfo.GodDemonAttackLinks.Values)
			{
				if (value.JoinCharId == p1)
				{
					p2 = true;
					p3 = value._0024jhb();
					return true;
				}
			}
		}
		if (GodDemonInfo.GodDemonDefendLinks != null)
		{
			foreach (CharacterGodDemonSlotInfo value2 in GodDemonInfo.GodDemonDefendLinks.Values)
			{
				if (value2.JoinCharId == p1)
				{
					p2 = false;
					p3 = value2._0024jhb();
					return true;
				}
			}
		}
		return false;
	}
}
