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
		string arg = GameStaticVar.gamePlayer._0024qkD();
		return $"FengShenYanYiPlot_{arg}";
	}

	public void SetUnlockedSectionVisited(int p1)
	{
		m_localData.m_dic4IsUnrealSeaSectionVisited.set_Item(p1, true);
		Save(p1: true);
	}

	public bool IsUnlockedSectionVisited(int p1)
	{
		m_localData.m_dic4IsUnrealSeaSectionVisited.TryGetValue(p1, out var value);
		return value;
	}
}
