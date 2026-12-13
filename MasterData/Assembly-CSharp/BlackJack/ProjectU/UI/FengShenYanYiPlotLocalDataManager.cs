using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FengShenYanYiPlotLocalDataManager : SingletonLocalDataManager<FengShenYanYiPlotLocalDataManager, FengShenYanYiPlotLocalData>
{
	protected override bool m_enableEncrypt => true;

	public static void CleanData()
	{
		Singleton<FengShenYanYiPlotLocalDataManager>.DestroyInstance();
	}

	protected override string GetRealPrefKey()
	{
		string arg = GameStaticVar.gamePlayer._0024PeD();
		return $"FengShenYanYiPlot_{arg}";
	}

	public void SetUnlockedSectionVisited(int _1)
	{
		m_localData.m_dic4IsUnrealSeaSectionVisited.set_Item(_1, true);
		Save(_1: true);
	}

	public bool IsUnlockedSectionVisited(int _1)
	{
		m_localData.m_dic4IsUnrealSeaSectionVisited.TryGetValue(_1, out var value);
		return value;
	}
}
