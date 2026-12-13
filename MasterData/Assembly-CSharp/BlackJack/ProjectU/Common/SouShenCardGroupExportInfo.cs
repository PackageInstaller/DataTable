using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SouShenCardGroupExportInfo
{
	[CompilerGenerated]
	private int _0024dsA;

	[CompilerGenerated]
	private List<int> _0024DsA;

	[CompilerGenerated]
	private Dictionary<int, SouShenCardGroupCharacterInfo> _0024esA;

	[CompilerGenerated]
	private Dictionary<int, int> _0024EsA;

	[CompilerGenerated]
	private Dictionary<int, int> _0024fsA;

	public int MonsterRefinerId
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

	public List<int> MonsterRefinerSkillIds
	{
		[CompilerGenerated]
		get
		{
			return _0024DsA;
		}
		[CompilerGenerated]
		private set
		{
			_0024DsA = value;
		}
	}

	public Dictionary<int, SouShenCardGroupCharacterInfo> CharacterCards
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

	public Dictionary<int, int> MonsterCardIds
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

	public Dictionary<int, int> SpellCardIds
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

	public SouShenCardGroupExportInfo()
	{
		MonsterRefinerId = 0;
		MonsterRefinerSkillIds = new List<int>();
		CharacterCards = new Dictionary<int, SouShenCardGroupCharacterInfo>();
		MonsterCardIds = new Dictionary<int, int>();
		SpellCardIds = new Dictionary<int, int>();
	}

	public bool _0024XLb()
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

	public bool _0024yLb(SouShenCardGroupExportInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (MonsterRefinerId != _1.MonsterRefinerId)
		{
			return false;
		}
		if (MonsterRefinerSkillIds.Count != _1.MonsterRefinerSkillIds.Count)
		{
			return false;
		}
		if (CharacterCards.Count != _1.CharacterCards.Count || MonsterCardIds.Count != _1.MonsterCardIds.Count || SpellCardIds.Count != _1.SpellCardIds.Count)
		{
			return false;
		}
		foreach (int monsterRefinerSkillId in MonsterRefinerSkillIds)
		{
			if (!_1.MonsterRefinerSkillIds.Contains(monsterRefinerSkillId))
			{
				return false;
			}
		}
		foreach (SouShenCardGroupCharacterInfo value4 in CharacterCards.Values)
		{
			if (!_1.CharacterCards.TryGetValue(value4.Id, out var value))
			{
				return false;
			}
			if (!value4._0024dLb(value))
			{
				return false;
			}
		}
		foreach (KeyValuePair<int, int> monsterCardId in MonsterCardIds)
		{
			if (!_1.MonsterCardIds.TryGetValue(monsterCardId.Key, out var value2))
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
			if (!_1.SpellCardIds.TryGetValue(spellCardId.Key, out var value3))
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
