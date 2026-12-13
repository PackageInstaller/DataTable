using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

internal class NankeDreamLocalDataManager : SingletonLocalDataManager<NankeDreamLocalDataManager, NankeDreamLocalData>
{
	protected override bool m_enableEncrypt => true;

	protected override string GetRealPrefKey()
	{
		string arg = GameStaticVar.gamePlayer._0024ojD();
		return $"NankeDream_{arg}";
	}

	public RiftChapterDifficult GetDifficulty()
	{
		Init();
		return m_localData.m_difficulty;
	}

	public void SetDifficulty(RiftChapterDifficult _1)
	{
		m_localData.m_difficulty = _1;
		Save(_1: true);
	}

	public bool IsFirstEnterActivity()
	{
		Init();
		return m_localData.m_isFirstEnter;
	}

	public void SetFirstEnterActivity(bool _1)
	{
		m_localData.m_isFirstEnter = _1;
		Save(_1: true);
	}

	public void SetUnlockedSectionVisited(int _1)
	{
		m_localData.m_dic4IsUnlockedSectionVisited.set_Item(_1, true);
		Save(_1: true);
	}

	public bool IsUnlockedSectionVisited(int _1)
	{
		Init();
		m_localData.m_dic4IsUnlockedSectionVisited.TryGetValue(_1, out var value);
		return value;
	}
}
