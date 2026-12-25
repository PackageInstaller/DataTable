using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenCardGroupInfo
{
	[CompilerGenerated]
	private int _0024asA;

	[CompilerGenerated]
	private string _0024AsA;

	[CompilerGenerated]
	private int _0024bsA;

	[CompilerGenerated]
	private int _0024BsA;

	[CompilerGenerated]
	private int _0024csA;

	[CompilerGenerated]
	private List<int> _0024CsA;

	[CompilerGenerated]
	private int _0024dsA;

	[CompilerGenerated]
	private Dictionary<int, SouShenCardGroupCharacterInfo> _0024DsA;

	[CompilerGenerated]
	private Dictionary<int, int> _0024esA;

	[CompilerGenerated]
	private Dictionary<int, int> _0024EsA;

	[CompilerGenerated]
	private bool _0024fsA;

	public int GroupId
	{
		[CompilerGenerated]
		get
		{
			return _0024asA;
		}
		[CompilerGenerated]
		set
		{
			_0024asA = value;
		}
	}

	public string GroupName
	{
		[CompilerGenerated]
		get
		{
			return _0024AsA;
		}
		[CompilerGenerated]
		set
		{
			_0024AsA = value;
		}
	}

	public int SortId
	{
		[CompilerGenerated]
		get
		{
			return _0024bsA;
		}
		[CompilerGenerated]
		set
		{
			_0024bsA = value;
		}
	}

	public int MonsterRefinerId
	{
		[CompilerGenerated]
		get
		{
			return _0024BsA;
		}
		[CompilerGenerated]
		set
		{
			_0024BsA = value;
		}
	}

	public int ReplaceMonsterRefinerId
	{
		[CompilerGenerated]
		get
		{
			return _0024csA;
		}
		[CompilerGenerated]
		set
		{
			_0024csA = value;
		}
	}

	public List<int> MonsterRefinerSkillIds
	{
		[CompilerGenerated]
		get
		{
			return _0024CsA;
		}
		[CompilerGenerated]
		private set
		{
			_0024CsA = value;
		}
	}

	public int MonsterRefinerSkinId
	{
		[CompilerGenerated]
		get
		{
			return _0024dsA;
		}
		[CompilerGenerated]
		set
		{
			_0024dsA = value;
		}
	}

	public Dictionary<int, SouShenCardGroupCharacterInfo> CharacterCards
	{
		[CompilerGenerated]
		get
		{
			return _0024DsA;
		}
		[CompilerGenerated]
		set
		{
			_0024DsA = value;
		}
	}

	public Dictionary<int, int> MonsterCardIds
	{
		[CompilerGenerated]
		get
		{
			return _0024esA;
		}
		[CompilerGenerated]
		set
		{
			_0024esA = value;
		}
	}

	public Dictionary<int, int> SpellCardIds
	{
		[CompilerGenerated]
		get
		{
			return _0024EsA;
		}
		[CompilerGenerated]
		set
		{
			_0024EsA = value;
		}
	}

	public bool IsFixedCardSequence
	{
		[CompilerGenerated]
		get
		{
			return _0024fsA;
		}
		[CompilerGenerated]
		set
		{
			_0024fsA = value;
		}
	}

	public static SouShenCardGroupInfo _0024Lmb(int p1)
	{
		ConfigDataSouShenMonsterRefinerNPCInfo configDataSouShenMonsterRefinerNPCInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerNPCInfo(p1);
		if (configDataSouShenMonsterRefinerNPCInfo == null)
		{
			DebugUtility._0024WDb("[SouShen] SouShenMonsterRefinerNPCInfo:{0} not exist", p1);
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
				SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = souShenCardGroupInfo._0024Qmb(charInfo.CardId);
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

	public static SouShenCardGroupCharacterInfo _0024mmb(int p1)
	{
		ConfigDataSouShenNPCCardGroupCharInfo configDataSouShenNPCCardGroupCharInfo = ConfigDataLoader.Instance.GetConfigDataSouShenNPCCardGroupCharInfo(p1);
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

	public SouShenCardGroupExportInfo _0024Mmb()
	{
		SouShenCardGroupExportInfo souShenCardGroupExportInfo = new SouShenCardGroupExportInfo();
		souShenCardGroupExportInfo.MonsterRefinerId = MonsterRefinerId;
		souShenCardGroupExportInfo.MonsterRefinerSkillIds.AddRange(MonsterRefinerSkillIds);
		foreach (KeyValuePair<int, SouShenCardGroupCharacterInfo> characterCard in CharacterCards)
		{
			SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = characterCard.Value._0024Imb();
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

	public SouShenCardGroupInfo _0024nmb()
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
			SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = characterCard.Value._0024Imb();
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

	public void _0024Nmb(SouShenCardGroupExportInfo p1)
	{
		MonsterRefinerId = p1.MonsterRefinerId;
		MonsterRefinerSkinId = 0;
		MonsterRefinerSkillIds.Clear();
		MonsterRefinerSkillIds.AddRange(p1.MonsterRefinerSkillIds);
		CharacterCards.Clear();
		foreach (KeyValuePair<int, SouShenCardGroupCharacterInfo> characterCard in p1.CharacterCards)
		{
			SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = characterCard.Value._0024Imb();
			souShenCardGroupCharacterInfo.SkinId = 0;
			CharacterCards.set_Item(souShenCardGroupCharacterInfo.Id, souShenCardGroupCharacterInfo);
		}
		MonsterCardIds.Clear();
		foreach (KeyValuePair<int, int> monsterCardId in p1.MonsterCardIds)
		{
			MonsterCardIds.set_Item(monsterCardId.Key, monsterCardId.Value);
		}
		SpellCardIds.Clear();
		foreach (KeyValuePair<int, int> spellCardId in p1.SpellCardIds)
		{
			SpellCardIds.set_Item(spellCardId.Key, spellCardId.Value);
		}
	}

	public bool _0024omb()
	{
		if (MonsterRefinerId <= 0)
		{
			return false;
		}
		if (_0024Omb() != ConfigDataSouShenConstInfo.ConstValue.CardGroupCardNum)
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

	public int _0024Omb()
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

	public int _0024pmb(int p1)
	{
		int value = 0;
		if (!MonsterCardIds.TryGetValue(p1, out value))
		{
			return 0;
		}
		return value;
	}

	public int _0024Pmb(int p1)
	{
		int value = 0;
		if (!SpellCardIds.TryGetValue(p1, out value))
		{
			return 0;
		}
		return value;
	}

	public SouShenCardGroupCharacterInfo _0024qmb(int p1)
	{
		SouShenCardGroupCharacterInfo value = null;
		if (!CharacterCards.TryGetValue(p1, out value))
		{
			return null;
		}
		return value;
	}

	public SouShenCardGroupCharacterInfo _0024Qmb(int p1)
	{
		SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = new SouShenCardGroupCharacterInfo();
		souShenCardGroupCharacterInfo.Id = p1;
		CharacterCards.set_Item(souShenCardGroupCharacterInfo.Id, souShenCardGroupCharacterInfo);
		return souShenCardGroupCharacterInfo;
	}

	public void _0024rmb(int p1)
	{
		CharacterCards.Remove(p1);
	}

	public void _0024Rmb(int p1)
	{
		int num = _0024pmb(p1);
		num++;
		MonsterCardIds.set_Item(p1, num);
	}

	public void _0024smb(int p1)
	{
		int num = _0024pmb(p1);
		num--;
		if (num <= 0)
		{
			MonsterCardIds.Remove(p1);
		}
		else
		{
			MonsterCardIds.set_Item(p1, num);
		}
	}

	public void _0024Smb(int p1)
	{
		int num = _0024Pmb(p1);
		num++;
		SpellCardIds.set_Item(p1, num);
	}

	public void _0024tmb(int p1)
	{
		int num = _0024Pmb(p1);
		num--;
		if (num <= 0)
		{
			SpellCardIds.Remove(p1);
		}
		else
		{
			SpellCardIds.set_Item(p1, num);
		}
	}

	public bool _0024Tmb(int p1, int p2, bool p3, bool p4)
	{
		SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = _0024qmb(p1);
		if (souShenCardGroupCharacterInfo == null)
		{
			return false;
		}
		if (p4)
		{
			if (p3)
			{
				if (souShenCardGroupCharacterInfo.ActiveSkillIds.Contains(p2))
				{
					return false;
				}
				souShenCardGroupCharacterInfo.ActiveSkillIds.Add(p2);
			}
			else
			{
				if (souShenCardGroupCharacterInfo.PassiveSkillIds.Contains(p2))
				{
					return false;
				}
				souShenCardGroupCharacterInfo.PassiveSkillIds.Add(p2);
			}
		}
		else if (p3)
		{
			if (!souShenCardGroupCharacterInfo.ActiveSkillIds.Remove(p2))
			{
				return false;
			}
		}
		else if (!souShenCardGroupCharacterInfo.PassiveSkillIds.Remove(p2))
		{
			return false;
		}
		return true;
	}

	public bool _0024umb(SouShenCardGroupInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1.GroupId != GroupId)
		{
			return false;
		}
		if (p1.MonsterRefinerId != MonsterRefinerId)
		{
			return false;
		}
		if (p1.ReplaceMonsterRefinerId != ReplaceMonsterRefinerId)
		{
			return false;
		}
		if (p1.MonsterRefinerSkillIds.Count != MonsterRefinerSkillIds.Count)
		{
			return false;
		}
		foreach (int monsterRefinerSkillId in p1.MonsterRefinerSkillIds)
		{
			if (!MonsterRefinerSkillIds.Contains(monsterRefinerSkillId))
			{
				return false;
			}
		}
		if (p1.MonsterRefinerSkinId != MonsterRefinerSkinId)
		{
			return false;
		}
		if (p1.IsFixedCardSequence != IsFixedCardSequence)
		{
			return false;
		}
		if (p1.CharacterCards.Count != CharacterCards.Count)
		{
			return false;
		}
		foreach (KeyValuePair<int, SouShenCardGroupCharacterInfo> characterCard in CharacterCards)
		{
			int key = characterCard.Key;
			SouShenCardGroupCharacterInfo value = characterCard.Value;
			if (!p1.CharacterCards.TryGetValue(key, out var value2))
			{
				return false;
			}
			if (!value._0024jmb(value2))
			{
				return false;
			}
		}
		if (p1.MonsterCardIds.Count != MonsterCardIds.Count)
		{
			return false;
		}
		foreach (KeyValuePair<int, int> monsterCardId in MonsterCardIds)
		{
			int key2 = monsterCardId.Key;
			int value3 = monsterCardId.Value;
			if (!p1.MonsterCardIds.TryGetValue(key2, out var value4))
			{
				return false;
			}
			if (value3 != value4)
			{
				return false;
			}
		}
		if (p1.SpellCardIds.Count != SpellCardIds.Count)
		{
			return false;
		}
		foreach (KeyValuePair<int, int> spellCardId in SpellCardIds)
		{
			int key3 = spellCardId.Key;
			int value5 = spellCardId.Value;
			if (!p1.SpellCardIds.TryGetValue(key3, out var value6))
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

	public bool _0024Umb(int p1)
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1);
		if (configDataSouShenCardInfo == null)
		{
			return false;
		}
		if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character)
		{
			return CharacterCards.ContainsKey(p1);
		}
		if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Monster)
		{
			return MonsterCardIds.ContainsKey(p1);
		}
		if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Spell)
		{
			return SpellCardIds.ContainsKey(p1);
		}
		return false;
	}

	public void _0024vmb(int p1, int p2 = 0)
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1);
		if (configDataSouShenCardInfo == null)
		{
			return;
		}
		if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character)
		{
			if (p2 > 0)
			{
				CharacterCards.set_Item(p1, _0024mmb(p2));
			}
			else
			{
				_0024Qmb(p1);
			}
		}
		else if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Monster)
		{
			_0024Rmb(p1);
		}
		else if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Spell)
		{
			_0024Smb(p1);
		}
	}

	public void _0024Vmb(int p1)
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1);
		if (configDataSouShenCardInfo != null)
		{
			if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character)
			{
				_0024rmb(p1);
			}
			else if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Monster)
			{
				_0024smb(p1);
			}
			else if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Spell)
			{
				_0024tmb(p1);
			}
		}
	}

	public int _0024wmb(int p1)
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1);
		if (configDataSouShenCardInfo == null)
		{
			return 0;
		}
		if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character)
		{
			if (!CharacterCards.ContainsKey(p1))
			{
				return 0;
			}
			return 1;
		}
		if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Monster)
		{
			if (!MonsterCardIds.ContainsKey(p1))
			{
				return 0;
			}
			return MonsterCardIds.get_Item(p1);
		}
		if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Spell)
		{
			if (!SpellCardIds.ContainsKey(p1))
			{
				return 0;
			}
			return SpellCardIds.get_Item(p1);
		}
		return 0;
	}

	public int _0024Wmb()
	{
		if (ReplaceMonsterRefinerId != 0)
		{
			return ReplaceMonsterRefinerId;
		}
		return MonsterRefinerId;
	}

	public int _0024xmb()
	{
		return MonsterRefinerId;
	}
}
