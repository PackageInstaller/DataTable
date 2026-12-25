using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CharacterDataSectionBase : DataSection
{
	public Dictionary<int, List<int>> HiddenCharacterSkins = new Dictionary<int, List<int>>();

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

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_Character;
	}

	public override void ClearInitedData()
	{
		m_characterCache._0024KNb();
		m_id2CacheIndex.Clear();
	}

	public void _0024Zvc(CharacterInfo p1)
	{
		int value = m_characterCache._0024GNb(p1);
		m_id2CacheIndex.Add(p1.CharId, value);
	}

	public void _0024aVc(CharacterInfo p1)
	{
		int value = m_characterCache._0024HNb(p1);
		m_id2CacheIndex.Add(p1.CharId, value);
		_0024wHd();
	}

	public void _0024AVc(int p1)
	{
		int p2 = _0024CVc(p1);
		m_characterCache._0024INb(p2);
		m_id2CacheIndex.Remove(p1);
		_0024wHd();
	}

	public CharacterInfo _0024bVc(int p1)
	{
		if (m_id2CacheIndex.TryGetValue(p1, out var value))
		{
			return m_characterCache._0024kNb(value).Data;
		}
		return null;
	}

	public IEnumerable<CharacterInfo> _0024BVc()
	{
		return m_characterCache._0024LNb();
	}

	public void _0024cVc(CharacterInfo p1)
	{
		int p2 = _0024CVc(p1.CharId);
		m_characterCache._0024kNb(p2).Dirty = true;
		_0024wHd();
	}

	private int _0024CVc(int p1)
	{
		int value = 0;
		if (m_id2CacheIndex.TryGetValue(p1, out value))
		{
			return value;
		}
		DebugUtility._0024WDb("Cant find character cache index");
		return -1;
	}
}
