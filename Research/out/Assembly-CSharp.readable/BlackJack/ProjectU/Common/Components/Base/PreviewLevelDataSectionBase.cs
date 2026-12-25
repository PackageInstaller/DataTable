using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class PreviewLevelDataSectionBase : DataSection
{
	public HashSet<int> PassLevelIdSet = new HashSet<int>();

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_PreviewLevel;
	}
}
