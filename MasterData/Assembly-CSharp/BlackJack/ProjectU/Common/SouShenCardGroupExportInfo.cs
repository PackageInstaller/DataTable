using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SouShenCardGroupExportInfo
{
	[CompilerGenerated]
	private int _0024wsA;

	[CompilerGenerated]
	private List<int> _0024WsA;

	[CompilerGenerated]
	private Dictionary<int, SouShenCardGroupCharacterInfo> _0024xsA;

	[CompilerGenerated]
	private Dictionary<int, int> _0024XsA;

	[CompilerGenerated]
	private Dictionary<int, int> _0024ysA;

	public int MonsterRefinerId
	{
		[CompilerGenerated]
		get
		{
			return _0024wsA;
		}
		[CompilerGenerated]
		set
		{
			_0024wsA = value;
		}
	}

	public List<int> MonsterRefinerSkillIds
	{
		[CompilerGenerated]
		get
		{
			return _0024WsA;
		}
		[CompilerGenerated]
		private set
		{
			_0024WsA = value;
		}
	}

	public Dictionary<int, SouShenCardGroupCharacterInfo> CharacterCards
	{
		[CompilerGenerated]
		get
		{
			return _0024xsA;
		}
		[CompilerGenerated]
		set
		{
			_0024xsA = value;
		}
	}

	public Dictionary<int, int> MonsterCardIds
	{
		[CompilerGenerated]
		get
		{
			return _0024XsA;
		}
		[CompilerGenerated]
		set
		{
			_0024XsA = value;
		}
	}

	public Dictionary<int, int> SpellCardIds
	{
		[CompilerGenerated]
		get
		{
			return _0024ysA;
		}
		[CompilerGenerated]
		set
		{
			_0024ysA = value;
		}
	}

	public SouShenCardGroupExportInfo()
	{
		MonsterRefinerId = 0;
		MonsterRefinerSkillIds = new List<int>();
		CharacterCards = new Dictionary<int, SouShenCardGroupCharacterInfo>();
		MonsterCardIds = new Dictionary<int, int>();
		SpellCardIds = new Dictionary<int, int>();
	}

	public bool _0024DMb()
	{
		if (MonsterRefinerId > 0)
		{
			return true;
		}
		if (CharacterCards.Count > 0)
		{
			return true;
		}
		if (MonsterCardIds.Count > 0)
		{
			return true;
		}
		if (SpellCardIds.Count > 0)
		{
			return true;
		}
		return false;
	}

	public bool _0024eMb(SouShenCardGroupExportInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (MonsterRefinerId != p1.MonsterRefinerId)
		{
			return false;
		}
		if (MonsterRefinerSkillIds.Count != p1.MonsterRefinerSkillIds.Count)
		{
			return false;
		}
		if (CharacterCards.Count != p1.CharacterCards.Count || MonsterCardIds.Count != p1.MonsterCardIds.Count || SpellCardIds.Count != p1.SpellCardIds.Count)
		{
			return false;
		}
		foreach (int monsterRefinerSkillId in MonsterRefinerSkillIds)
		{
			if (!p1.MonsterRefinerSkillIds.Contains(monsterRefinerSkillId))
			{
				return false;
			}
		}
		foreach (SouShenCardGroupCharacterInfo value4 in CharacterCards.Values)
		{
			if (!p1.CharacterCards.TryGetValue(value4.Id, out var value))
			{
				return false;
			}
			if (!value4._0024jmb(value))
			{
				return false;
			}
		}
		foreach (KeyValuePair<int, int> monsterCardId in MonsterCardIds)
		{
			if (!p1.MonsterCardIds.TryGetValue(monsterCardId.Key, out var value2))
			{
				return false;
			}
			if (monsterCardId.Value != value2)
			{
				return false;
			}
		}
		foreach (KeyValuePair<int, int> spellCardId in SpellCardIds)
		{
			if (!p1.SpellCardIds.TryGetValue(spellCardId.Key, out var value3))
			{
				return false;
			}
			if (spellCardId.Value != value3)
			{
				return false;
			}
		}
		return true;
	}
}
