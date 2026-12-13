using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenCardGroupInfo
{
	[CompilerGenerated]
	private int _0024WQA;

	[CompilerGenerated]
	private string _0024xQA;

	[CompilerGenerated]
	private int _0024XQA;

	[CompilerGenerated]
	private int _0024yQA;

	[CompilerGenerated]
	private int _0024YQA;

	[CompilerGenerated]
	private List<int> _0024zQA;

	[CompilerGenerated]
	private int _0024ZQA;

	[CompilerGenerated]
	private Dictionary<int, SouShenCardGroupCharacterInfo> _0024arA;

	[CompilerGenerated]
	private Dictionary<int, int> _0024ArA;

	[CompilerGenerated]
	private Dictionary<int, int> _0024brA;

	[CompilerGenerated]
	private bool _0024BrA;

	public int GroupId
	{
		[CompilerGenerated]
		get
		{
			return _0024WQA;
		}
		[CompilerGenerated]
		set
		{
			_0024WQA = value;
		}
	}

	public string GroupName
	{
		[CompilerGenerated]
		get
		{
			return _0024xQA;
		}
		[CompilerGenerated]
		set
		{
			_0024xQA = value;
		}
	}

	public int SortId
	{
		[CompilerGenerated]
		get
		{
			return _0024XQA;
		}
		[CompilerGenerated]
		set
		{
			_0024XQA = value;
		}
	}

	public int MonsterRefinerId
	{
		[CompilerGenerated]
		get
		{
			return _0024yQA;
		}
		[CompilerGenerated]
		set
		{
			_0024yQA = value;
		}
	}

	public int ReplaceMonsterRefinerId
	{
		[CompilerGenerated]
		get
		{
			return _0024YQA;
		}
		[CompilerGenerated]
		set
		{
			_0024YQA = value;
		}
	}

	public List<int> MonsterRefinerSkillIds
	{
		[CompilerGenerated]
		get
		{
			return _0024zQA;
		}
		[CompilerGenerated]
		private set
		{
			_0024zQA = value;
		}
	}

	public int MonsterRefinerSkinId
	{
		[CompilerGenerated]
		get
		{
			return _0024ZQA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZQA = value;
		}
	}

	public Dictionary<int, SouShenCardGroupCharacterInfo> CharacterCards
	{
		[CompilerGenerated]
		get
		{
			return _0024arA;
		}
		[CompilerGenerated]
		set
		{
			_0024arA = value;
		}
	}

	public Dictionary<int, int> MonsterCardIds
	{
		[CompilerGenerated]
		get
		{
			return _0024ArA;
		}
		[CompilerGenerated]
		set
		{
			_0024ArA = value;
		}
	}

	public Dictionary<int, int> SpellCardIds
	{
		[CompilerGenerated]
		get
		{
			return _0024brA;
		}
		[CompilerGenerated]
		set
		{
			_0024brA = value;
		}
	}

	public bool IsFixedCardSequence
	{
		[CompilerGenerated]
		get
		{
			return _0024BrA;
		}
		[CompilerGenerated]
		set
		{
			_0024BrA = value;
		}
	}

	public static SouShenCardGroupInfo _0024cLb(int _1)
	{
		ConfigDataSouShenMonsterRefinerNPCInfo configDataSouShenMonsterRefinerNPCInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerNPCInfo(_1);
		if (configDataSouShenMonsterRefinerNPCInfo == null)
		{
			DebugUtility._0024Pdb("[SouShen] SouShenMonsterRefinerNPCInfo:{0} not exist", _1);
			return null;
		}
		SouShenCardGroupInfo souShenCardGroupInfo = new SouShenCardGroupInfo();
		souShenCardGroupInfo.GroupId = 0;
		souShenCardGroupInfo.GroupName = "";
		souShenCardGroupInfo.SortId = 0;
		souShenCardGroupInfo.MonsterRefinerId = configDataSouShenMonsterRefinerNPCInfo.MonsterRefiner;
		souShenCardGroupInfo.MonsterRefinerSkinId = 0;
		ConfigDataSouShenNPCCardGroupInfo configDataSouShenNPCCardGroupInfo = ConfigDataLoader.Instance.GetConfigDataSouShenNPCCardGroupInfo(configDataSouShenMonsterRefinerNPCInfo.NPCCardGroupId);
		if (configDataSouShenNPCCardGroupInfo != null)
		{
			if (configDataSouShenNPCCardGroupInfo.FixedCardSequence.Count > 0)
			{
				souShenCardGroupInfo.IsFixedCardSequence = true;
			}
			foreach (NPCOriginalCardInfo item in configDataSouShenNPCCardGroupInfo.OriginalCardsInfo)
			{
				ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(item.CardId);
				if (configDataSouShenCardInfo != null && item.CardNum > 0)
				{
					if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Monster)
					{
						souShenCardGroupInfo.MonsterCardIds.set_Item(item.CardId, item.CardNum);
					}
					else if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Spell)
					{
						souShenCardGroupInfo.SpellCardIds.set_Item(item.CardId, item.CardNum);
					}
				}
			}
			foreach (ConfigDataSouShenNPCCardGroupCharInfo charInfo in configDataSouShenNPCCardGroupInfo.GetCharInfos())
			{
				ConfigDataSouShenCardInfo configDataSouShenCardInfo2 = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(charInfo.CardId);
				if (configDataSouShenCardInfo2 == null || configDataSouShenCardInfo2.CardType != SouShenCardType.SouShenCardType_Character)
				{
					continue;
				}
				SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = souShenCardGroupInfo._0024hLb(charInfo.CardId);
				List<int> list = new List<int>();
				if (charInfo.SkillId1 > 0)
				{
					list.Add(charInfo.SkillId1);
				}
				if (charInfo.SkillId2 > 0)
				{
					list.Add(charInfo.SkillId2);
				}
				if (charInfo.SkillId3 > 0)
				{
					list.Add(charInfo.SkillId3);
				}
				foreach (int item2 in list)
				{
					if (ConfigDataLoader.Instance.GetConfigDataSkillInfo(item2) == null)
					{
						if (ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(item2) != null)
						{
							souShenCardGroupCharacterInfo.PassiveSkillIds.Add(item2);
						}
					}
					else
					{
						souShenCardGroupCharacterInfo.ActiveSkillIds.Add(item2);
					}
				}
			}
		}
		return souShenCardGroupInfo;
	}

	public static SouShenCardGroupCharacterInfo _0024CLb(int _1)
	{
		ConfigDataSouShenNPCCardGroupCharInfo configDataSouShenNPCCardGroupCharInfo = ConfigDataLoader.Instance.GetConfigDataSouShenNPCCardGroupCharInfo(_1);
		if (configDataSouShenNPCCardGroupCharInfo == null)
		{
			return null;
		}
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(configDataSouShenNPCCardGroupCharInfo.CardId);
		if (configDataSouShenCardInfo == null)
		{
			return null;
		}
		if (configDataSouShenCardInfo.CardType != SouShenCardType.SouShenCardType_Character)
		{
			return null;
		}
		SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = new SouShenCardGroupCharacterInfo();
		souShenCardGroupCharacterInfo.Id = configDataSouShenNPCCardGroupCharInfo.CardId;
		List<int> list = new List<int>();
		if (configDataSouShenNPCCardGroupCharInfo.SkillId1 > 0)
		{
			list.Add(configDataSouShenNPCCardGroupCharInfo.SkillId1);
		}
		if (configDataSouShenNPCCardGroupCharInfo.SkillId2 > 0)
		{
			list.Add(configDataSouShenNPCCardGroupCharInfo.SkillId2);
		}
		if (configDataSouShenNPCCardGroupCharInfo.SkillId3 > 0)
		{
			list.Add(configDataSouShenNPCCardGroupCharInfo.SkillId3);
		}
		foreach (int item in list)
		{
			if (ConfigDataLoader.Instance.GetConfigDataSkillInfo(item) == null)
			{
				if (ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(item) != null)
				{
					souShenCardGroupCharacterInfo.PassiveSkillIds.Add(item);
				}
			}
			else
			{
				souShenCardGroupCharacterInfo.ActiveSkillIds.Add(item);
			}
		}
		return souShenCardGroupCharacterInfo;
	}

	public SouShenCardGroupInfo()
	{
		MonsterRefinerId = 0;
		ReplaceMonsterRefinerId = 0;
		MonsterRefinerSkinId = 0;
		MonsterRefinerSkillIds = new List<int>();
		GroupName = "";
		CharacterCards = new Dictionary<int, SouShenCardGroupCharacterInfo>();
		MonsterCardIds = new Dictionary<int, int>();
		SpellCardIds = new Dictionary<int, int>();
		IsFixedCardSequence = false;
	}

	public SouShenCardGroupExportInfo _0024dLb()
	{
		SouShenCardGroupExportInfo souShenCardGroupExportInfo = new SouShenCardGroupExportInfo();
		souShenCardGroupExportInfo.MonsterRefinerId = MonsterRefinerId;
		souShenCardGroupExportInfo.MonsterRefinerSkillIds.AddRange(MonsterRefinerSkillIds);
		foreach (KeyValuePair<int, SouShenCardGroupCharacterInfo> characterCard in CharacterCards)
		{
			SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = characterCard.Value._0024zlb();
			souShenCardGroupCharacterInfo.SkinId = 0;
			souShenCardGroupExportInfo.CharacterCards.set_Item(souShenCardGroupCharacterInfo.Id, souShenCardGroupCharacterInfo);
		}
		foreach (KeyValuePair<int, int> monsterCardId in MonsterCardIds)
		{
			souShenCardGroupExportInfo.MonsterCardIds.set_Item(monsterCardId.Key, monsterCardId.Value);
		}
		foreach (KeyValuePair<int, int> spellCardId in SpellCardIds)
		{
			souShenCardGroupExportInfo.SpellCardIds.set_Item(spellCardId.Key, spellCardId.Value);
		}
		return souShenCardGroupExportInfo;
	}

	public SouShenCardGroupInfo _0024DLb()
	{
		SouShenCardGroupInfo souShenCardGroupInfo = new SouShenCardGroupInfo();
		souShenCardGroupInfo.GroupId = GroupId;
		souShenCardGroupInfo.GroupName = GroupName;
		souShenCardGroupInfo.SortId = SortId;
		souShenCardGroupInfo.MonsterRefinerId = MonsterRefinerId;
		souShenCardGroupInfo.ReplaceMonsterRefinerId = ReplaceMonsterRefinerId;
		souShenCardGroupInfo.MonsterRefinerSkinId = MonsterRefinerSkinId;
		souShenCardGroupInfo.MonsterRefinerSkillIds.AddRange(MonsterRefinerSkillIds);
		souShenCardGroupInfo.IsFixedCardSequence = IsFixedCardSequence;
		foreach (KeyValuePair<int, SouShenCardGroupCharacterInfo> characterCard in CharacterCards)
		{
			SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = characterCard.Value._0024zlb();
			souShenCardGroupInfo.CharacterCards.set_Item(souShenCardGroupCharacterInfo.Id, souShenCardGroupCharacterInfo);
		}
		foreach (KeyValuePair<int, int> monsterCardId in MonsterCardIds)
		{
			souShenCardGroupInfo.MonsterCardIds.set_Item(monsterCardId.Key, monsterCardId.Value);
		}
		foreach (KeyValuePair<int, int> spellCardId in SpellCardIds)
		{
			souShenCardGroupInfo.SpellCardIds.set_Item(spellCardId.Key, spellCardId.Value);
		}
		return souShenCardGroupInfo;
	}

	public void _0024eLb(SouShenCardGroupExportInfo _1)
	{
		MonsterRefinerId = _1.MonsterRefinerId;
		MonsterRefinerSkinId = 0;
		MonsterRefinerSkillIds.Clear();
		MonsterRefinerSkillIds.AddRange(_1.MonsterRefinerSkillIds);
		CharacterCards.Clear();
		foreach (KeyValuePair<int, SouShenCardGroupCharacterInfo> characterCard in _1.CharacterCards)
		{
			SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = characterCard.Value._0024zlb();
			souShenCardGroupCharacterInfo.SkinId = 0;
			CharacterCards.set_Item(souShenCardGroupCharacterInfo.Id, souShenCardGroupCharacterInfo);
		}
		MonsterCardIds.Clear();
		foreach (KeyValuePair<int, int> monsterCardId in _1.MonsterCardIds)
		{
			MonsterCardIds.set_Item(monsterCardId.Key, monsterCardId.Value);
		}
		SpellCardIds.Clear();
		foreach (KeyValuePair<int, int> spellCardId in _1.SpellCardIds)
		{
			SpellCardIds.set_Item(spellCardId.Key, spellCardId.Value);
		}
	}

	public bool _0024ELb()
	{
		if (MonsterRefinerId <= 0)
		{
			return false;
		}
		if (_0024fLb() != ConfigDataSouShenConstInfo.ConstValue.CardGroupCardNum)
		{
			return false;
		}
		if (CharacterCards.Count > ConfigDataSouShenConstInfo.ConstValue.CardGroupCharacterCardNum)
		{
			return false;
		}
		int num = ConfigDataSouShenConstInfo.ConstValue.CardGroupCardNum - CharacterCards.Count;
		int num2 = 0;
		foreach (int value in MonsterCardIds.Values)
		{
			num2 += value;
		}
		foreach (int value2 in SpellCardIds.Values)
		{
			num2 += value2;
		}
		if (num2 != num)
		{
			return false;
		}
		return true;
	}

	public int _0024fLb()
	{
		int num = 0;
		num += CharacterCards.Count;
		foreach (KeyValuePair<int, int> monsterCardId in MonsterCardIds)
		{
			num += monsterCardId.Value;
		}
		foreach (KeyValuePair<int, int> spellCardId in SpellCardIds)
		{
			num += spellCardId.Value;
		}
		return num;
	}

	public int _0024FLb(int _1)
	{
		int value = 0;
		if (!MonsterCardIds.TryGetValue(_1, out value))
		{
			return 0;
		}
		return value;
	}

	public int _0024gLb(int _1)
	{
		int value = 0;
		if (!SpellCardIds.TryGetValue(_1, out value))
		{
			return 0;
		}
		return value;
	}

	public SouShenCardGroupCharacterInfo _0024GLb(int _1)
	{
		SouShenCardGroupCharacterInfo value = null;
		if (!CharacterCards.TryGetValue(_1, out value))
		{
			return null;
		}
		return value;
	}

	public SouShenCardGroupCharacterInfo _0024hLb(int _1)
	{
		SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = new SouShenCardGroupCharacterInfo();
		souShenCardGroupCharacterInfo.Id = _1;
		CharacterCards.set_Item(souShenCardGroupCharacterInfo.Id, souShenCardGroupCharacterInfo);
		return souShenCardGroupCharacterInfo;
	}

	public void _0024HLb(int _1)
	{
		CharacterCards.Remove(_1);
	}

	public void _0024iLb(int _1)
	{
		int num = _0024FLb(_1);
		num++;
		MonsterCardIds.set_Item(_1, num);
	}

	public void _0024ILb(int _1)
	{
		int num = _0024FLb(_1);
		num--;
		if (num <= 0)
		{
			MonsterCardIds.Remove(_1);
		}
		else
		{
			MonsterCardIds.set_Item(_1, num);
		}
	}

	public void _0024jLb(int _1)
	{
		int num = _0024gLb(_1);
		num++;
		SpellCardIds.set_Item(_1, num);
	}

	public void _0024JLb(int _1)
	{
		int num = _0024gLb(_1);
		num--;
		if (num <= 0)
		{
			SpellCardIds.Remove(_1);
		}
		else
		{
			SpellCardIds.set_Item(_1, num);
		}
	}

	public bool _0024kLb(int _1, int _1, bool _1, bool _1)
	{
		SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = _0024GLb(_1);
		if (souShenCardGroupCharacterInfo == null)
		{
			return false;
		}
		if (_1)
		{
			if (_1)
			{
				if (souShenCardGroupCharacterInfo.ActiveSkillIds.Contains(_1))
				{
					return false;
				}
				souShenCardGroupCharacterInfo.ActiveSkillIds.Add(_1);
			}
			else
			{
				if (souShenCardGroupCharacterInfo.PassiveSkillIds.Contains(_1))
				{
					return false;
				}
				souShenCardGroupCharacterInfo.PassiveSkillIds.Add(_1);
			}
		}
		else if (_1)
		{
			if (!souShenCardGroupCharacterInfo.ActiveSkillIds.Remove(_1))
			{
				return false;
			}
		}
		else if (!souShenCardGroupCharacterInfo.PassiveSkillIds.Remove(_1))
		{
			return false;
		}
		return true;
	}

	public bool _0024KLb(SouShenCardGroupInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1.GroupId != GroupId)
		{
			return false;
		}
		if (_1.MonsterRefinerId != MonsterRefinerId)
		{
			return false;
		}
		if (_1.ReplaceMonsterRefinerId != ReplaceMonsterRefinerId)
		{
			return false;
		}
		if (_1.MonsterRefinerSkillIds.Count != MonsterRefinerSkillIds.Count)
		{
			return false;
		}
		foreach (int monsterRefinerSkillId in _1.MonsterRefinerSkillIds)
		{
			if (!MonsterRefinerSkillIds.Contains(monsterRefinerSkillId))
			{
				return false;
			}
		}
		if (_1.MonsterRefinerSkinId != MonsterRefinerSkinId)
		{
			return false;
		}
		if (_1.IsFixedCardSequence != IsFixedCardSequence)
		{
			return false;
		}
		if (_1.CharacterCards.Count != CharacterCards.Count)
		{
			return false;
		}
		foreach (KeyValuePair<int, SouShenCardGroupCharacterInfo> characterCard in CharacterCards)
		{
			int key = characterCard.Key;
			SouShenCardGroupCharacterInfo value = characterCard.Value;
			if (!_1.CharacterCards.TryGetValue(key, out var value2))
			{
				return false;
			}
			if (!value._0024Zlb(value2))
			{
				return false;
			}
		}
		if (_1.MonsterCardIds.Count != MonsterCardIds.Count)
		{
			return false;
		}
		foreach (KeyValuePair<int, int> monsterCardId in MonsterCardIds)
		{
			int key2 = monsterCardId.Key;
			int value3 = monsterCardId.Value;
			if (!_1.MonsterCardIds.TryGetValue(key2, out var value4))
			{
				return false;
			}
			if (value3 != value4)
			{
				return false;
			}
		}
		if (_1.SpellCardIds.Count != SpellCardIds.Count)
		{
			return false;
		}
		foreach (KeyValuePair<int, int> spellCardId in SpellCardIds)
		{
			int key3 = spellCardId.Key;
			int value5 = spellCardId.Value;
			if (!_1.SpellCardIds.TryGetValue(key3, out var value6))
			{
				return false;
			}
			if (value5 != value6)
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024lLb(int _1)
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		if (configDataSouShenCardInfo == null)
		{
			return false;
		}
		if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character)
		{
			return CharacterCards.ContainsKey(_1);
		}
		if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Monster)
		{
			return MonsterCardIds.ContainsKey(_1);
		}
		if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Spell)
		{
			return SpellCardIds.ContainsKey(_1);
		}
		return false;
	}

	public void _0024LLb(int _1, int _1 = 0)
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		if (configDataSouShenCardInfo == null)
		{
			return;
		}
		if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character)
		{
			if (_1 > 0)
			{
				CharacterCards.set_Item(_1, _0024CLb(_1));
			}
			else
			{
				_0024hLb(_1);
			}
		}
		else if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Monster)
		{
			_0024iLb(_1);
		}
		else if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Spell)
		{
			_0024jLb(_1);
		}
	}

	public void _0024mLb(int _1)
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		if (configDataSouShenCardInfo != null)
		{
			if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character)
			{
				_0024HLb(_1);
			}
			else if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Monster)
			{
				_0024ILb(_1);
			}
			else if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Spell)
			{
				_0024JLb(_1);
			}
		}
	}

	public int _0024MLb(int _1)
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		if (configDataSouShenCardInfo == null)
		{
			return 0;
		}
		if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character)
		{
			if (!CharacterCards.ContainsKey(_1))
			{
				return 0;
			}
			return 1;
		}
		if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Monster)
		{
			if (!MonsterCardIds.ContainsKey(_1))
			{
				return 0;
			}
			return MonsterCardIds.get_Item(_1);
		}
		if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Spell)
		{
			if (!SpellCardIds.ContainsKey(_1))
			{
				return 0;
			}
			return SpellCardIds.get_Item(_1);
		}
		return 0;
	}

	public int _0024nLb()
	{
		if (ReplaceMonsterRefinerId != 0)
		{
			return ReplaceMonsterRefinerId;
		}
		return MonsterRefinerId;
	}

	public int _0024NLb()
	{
		return MonsterRefinerId;
	}
}
