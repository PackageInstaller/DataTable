using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class MotseTheoryDataSectionBase : DataSection
{
	public Dictionary<int, MotseTheoryUnit> m_motseInfos = new Dictionary<int, MotseTheoryUnit>();

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_MotseTheory;
	}
}
