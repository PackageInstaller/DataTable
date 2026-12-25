using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

internal class NankeDreamLocalDataManager : SingletonLocalDataManager<NankeDreamLocalDataManager, NankeDreamLocalData>
{
	protected override bool m_enableEncrypt => true;

	protected override string GetRealPrefKey()
	{
		string arg = GameStaticVar.gamePlayer._0024qkD();
		return $"NankeDream_{arg}";
	}

	public RiftChapterDifficult GetDifficulty()
	{
		Init();
		return m_localData.m_difficulty;
	}

	public void SetDifficulty(RiftChapterDifficult p1)
	{
		m_localData.m_difficulty = p1;
		Save(p1: true);
	}

	public bool IsFirstEnterActivity()
	{
		Init();
		return m_localData.m_isFirstEnter;
	}

	public void SetFirstEnterActivity(bool p1)
	{
		m_localData.m_isFirstEnter = p1;
		Save(p1: true);
	}

	public void SetUnlockedSectionVisited(int p1)
	{
		m_localData.m_dic4IsUnlockedSectionVisited.set_Item(p1, true);
		Save(p1: true);
	}

	public bool IsUnlockedSectionVisited(int p1)
	{
		Init();
		m_localData.m_dic4IsUnlockedSectionVisited.TryGetValue(p1, out var value);
		return value;
	}
}
