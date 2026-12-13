using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CharacterDataSectionBase : DataSection
{
	protected readonly CharacterInfoUpdateCache m_characterCache = new CharacterInfoUpdateCache();

	protected Dictionary<int, int> m_id2CacheIndex = new Dictionary<int, int>();

	public int m_allCharBattlePower;

	public int m_topFiveCharBattlePower;

	public int m_topFifteenCharBattlePower;

	public int m_championCharId;

	public int m_championCharBattlePower;

	public HashSet<int> m_HXSkins = new HashSet<int>();

	public HashSet<int> m_listCollections = new HashSet<int>();

	public List<CharacterExclusiveMaterialExchangeInfo> m_exclusiveMaterialExchange = new List<CharacterExclusiveMaterialExchangeInfo>();

	public Dictionary<int, KillEffectInfo> m_killEffectDict = new Dictionary<int, KillEffectInfo>();

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_Character;
	}

	public override void ClearInitedData()
	{
		m_characterCache._0024bnb();
		m_id2CacheIndex.Clear();
	}

	public void _0024Jqc(CharacterInfo _1)
	{
		int value = m_characterCache._0024xMb(_1);
		m_id2CacheIndex.Add(_1.CharId, value);
	}

	public void _0024kqc(CharacterInfo _1)
	{
		int value = m_characterCache._0024yMb(_1);
		m_id2CacheIndex.Add(_1.CharId, value);
		_0024scd();
	}

	public void _0024Kqc(int _1)
	{
		int num = _0024Mqc(_1);
		m_characterCache._0024zMb(num);
		m_id2CacheIndex.Remove(_1);
		_0024scd();
	}

	public CharacterInfo _0024lqc(int _1)
	{
		if (m_id2CacheIndex.TryGetValue(_1, out var value))
		{
			return m_characterCache._0024Anb(value).Data;
		}
		return null;
	}

	public IEnumerable<CharacterInfo> _0024Lqc()
	{
		return m_characterCache._0024cnb();
	}

	public void _0024mqc(CharacterInfo _1)
	{
		int num = _0024Mqc(_1.CharId);
		m_characterCache._0024Anb(num).Dirty = true;
		_0024scd();
	}

	private int _0024Mqc(int _1)
	{
		int value = 0;
		if (m_id2CacheIndex.TryGetValue(_1, out value))
		{
			return value;
		}
		DebugUtility._0024Pdb("Cant find character cache index");
		return -1;
	}
}
