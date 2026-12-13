using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SouShenCardGroupExportInfo
{
	[CompilerGenerated]
	private int _0024SrA;

	[CompilerGenerated]
	private List<int> _0024trA;

	[CompilerGenerated]
	private Dictionary<int, SouShenCardGroupCharacterInfo> _0024TrA;

	[CompilerGenerated]
	private Dictionary<int, int> _0024urA;

	[CompilerGenerated]
	private Dictionary<int, int> _0024UrA;

	public int MonsterRefinerId
	{
		[CompilerGenerated]
		get
		{
			return _0024SrA;
		}
		[CompilerGenerated]
		set
		{
			_0024SrA = value;
		}
	}

	public List<int> MonsterRefinerSkillIds
	{
		[CompilerGenerated]
		get
		{
			return _0024trA;
		}
		[CompilerGenerated]
		private set
		{
			_0024trA = value;
		}
	}

	public Dictionary<int, SouShenCardGroupCharacterInfo> CharacterCards
	{
		[CompilerGenerated]
		get
		{
			return _0024TrA;
		}
		[CompilerGenerated]
		set
		{
			_0024TrA = value;
		}
	}

	public Dictionary<int, int> MonsterCardIds
	{
		[CompilerGenerated]
		get
		{
			return _0024urA;
		}
		[CompilerGenerated]
		set
		{
			_0024urA = value;
		}
	}

	public Dictionary<int, int> SpellCardIds
	{
		[CompilerGenerated]
		get
		{
			return _0024UrA;
		}
		[CompilerGenerated]
		set
		{
			_0024UrA = value;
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

	public bool _0024uLb()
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

	public bool _0024ULb(SouShenCardGroupExportInfo _1)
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
			if (!value4._0024Zlb(value))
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
