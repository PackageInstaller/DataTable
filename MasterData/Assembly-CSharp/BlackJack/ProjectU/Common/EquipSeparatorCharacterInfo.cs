using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class EquipSeparatorCharacterInfo
{
	[CompilerGenerated]
	private int _0024BEA;

	[CompilerGenerated]
	private List<int> _0024cEA;

	[CompilerGenerated]
	private List<int> _0024CEA;

	[CompilerGenerated]
	private Dictionary<CharacterEquipType, long> _0024dEA;

	[CompilerGenerated]
	private long[] _0024DEA;

	[CompilerGenerated]
	private int _0024eEA;

	[CompilerGenerated]
	private int _0024EEA;

	[CompilerGenerated]
	private int _0024fEA;

	[CompilerGenerated]
	private CharacterGodDemonRefInfo _0024FEA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024BEA;
		}
		[CompilerGenerated]
		private set
		{
			_0024BEA = value;
		}
	}

	public List<int> ActiveSkillIds
	{
		[CompilerGenerated]
		get
		{
			return _0024cEA;
		}
		[CompilerGenerated]
		private set
		{
			_0024cEA = value;
		}
	}

	public List<int> PassiveSkillIds
	{
		[CompilerGenerated]
		get
		{
			return _0024CEA;
		}
		[CompilerGenerated]
		private set
		{
			_0024CEA = value;
		}
	}

	public Dictionary<CharacterEquipType, long> EquipInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024dEA;
		}
		[CompilerGenerated]
		private set
		{
			_0024dEA = value;
		}
	}

	public long[] SoulInstanceIds
	{
		[CompilerGenerated]
		get
		{
			return _0024DEA;
		}
		[CompilerGenerated]
		private set
		{
			_0024DEA = value;
		}
	}

	public int EnhanceFabaoId
	{
		[CompilerGenerated]
		get
		{
			return _0024eEA;
		}
		[CompilerGenerated]
		set
		{
			_0024eEA = value;
		}
	}

	public int EnhanceSlot
	{
		[CompilerGenerated]
		get
		{
			return _0024EEA;
		}
		[CompilerGenerated]
		set
		{
			_0024EEA = value;
		}
	}

	public int BigStarStepId
	{
		[CompilerGenerated]
		get
		{
			return _0024fEA;
		}
		[CompilerGenerated]
		set
		{
			_0024fEA = value;
		}
	}

	public CharacterGodDemonRefInfo GodDemonInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024FEA;
		}
		[CompilerGenerated]
		set
		{
			_0024FEA = value;
		}
	}

	public EquipSeparatorCharacterInfo(int _1)
	{
		CharId = _1;
		ActiveSkillIds = new List<int>();
		PassiveSkillIds = new List<int>();
		EquipInfos = new Dictionary<CharacterEquipType, long>(EqualityComparer.m_characterEquipTypeComparer);
		SoulInstanceIds = new long[3];
		EnhanceFabaoId = 0;
		EnhanceSlot = 0;
		BigStarStepId = 0;
		GodDemonInfo = new CharacterGodDemonRefInfo();
	}

	public EquipSeparatorCharacterInfo _0024WGb()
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
			equipSeparatorCharacterInfo.GodDemonInfo = GodDemonInfo._0024cGb();
		}
		return equipSeparatorCharacterInfo;
	}

	public void _0024xGb()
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

	public int _0024XGb()
	{
		return ActiveSkillIds.Count + PassiveSkillIds.Count;
	}

	public bool _0024yGb()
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

	public IEnumerable<int> _0024YGb()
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
			list2.Sort((CharacterGodDemonSlotInfo characterGodDemonSlotInfo, CharacterGodDemonSlotInfo characterGodDemonSlotInfo2) => characterGodDemonSlotInfo.DisplayOrder - characterGodDemonSlotInfo2.DisplayOrder);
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
			list2.Sort((CharacterGodDemonSlotInfo characterGodDemonSlotInfo, CharacterGodDemonSlotInfo characterGodDemonSlotInfo2) => characterGodDemonSlotInfo.DisplayOrder - characterGodDemonSlotInfo2.DisplayOrder);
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

	public bool _0024zGb(int _1, out bool _1, out CharacterGodDemonSlotInfo _1)
	{
		_1 = false;
		_1 = null;
		if (GodDemonInfo == null)
		{
			return false;
		}
		if (GodDemonInfo.GodDemonAttackLinks != null)
		{
			foreach (CharacterGodDemonSlotInfo value in GodDemonInfo.GodDemonAttackLinks.Values)
			{
				if (value.JoinCharId == _1)
				{
					_1 = true;
					_1 = value._0024dGb();
					return true;
				}
			}
		}
		if (GodDemonInfo.GodDemonDefendLinks != null)
		{
			foreach (CharacterGodDemonSlotInfo value2 in GodDemonInfo.GodDemonDefendLinks.Values)
			{
				if (value2.JoinCharId == _1)
				{
					_1 = false;
					_1 = value2._0024dGb();
					return true;
				}
			}
		}
		return false;
	}
}
