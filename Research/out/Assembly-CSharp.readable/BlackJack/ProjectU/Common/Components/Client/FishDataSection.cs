using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class FishDataSection : FishDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		FishDataSectionNtf fishDataSectionNtf = p1 as FishDataSectionNtf;
		_0024PCb((ushort)fishDataSectionNtf.Version, (ushort)fishDataSectionNtf.Version);
		foreach (KeyValuePair<int, int> item in fishDataSectionNtf.LevelId2HighestScore)
		{
			m_levelId2HighestScore.Add(item.Key, item.Value);
		}
		foreach (KeyValuePair<int, int> item2 in fishDataSectionNtf.FishId2CatchCount)
		{
			m_fishId2CatchCount.Add(item2.Key, item2.Value);
		}
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_levelId2HighestScore.Clear();
		m_fishId2CatchCount.Clear();
	}
}
