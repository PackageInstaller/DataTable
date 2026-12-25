using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class WuDaoCupChampionSetViewData
{
	public int EntryId;

	public int SectId;

	public int ChampionCharId;

	public string ChampionBuffDesc;

	public ConfigDataWuDaoCupSectInfo SectConfig;

	public readonly List<WuDaoCupChampionCandidateData> Candidates = new List<WuDaoCupChampionCandidateData>();
}
