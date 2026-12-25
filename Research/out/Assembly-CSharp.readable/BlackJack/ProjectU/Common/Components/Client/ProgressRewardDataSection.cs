using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class ProgressRewardDataSection : ProgressRewardDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		ProgressRewardDataSectionNtf progressRewardDataSectionNtf = p1 as ProgressRewardDataSectionNtf;
		_0024PCb((ushort)progressRewardDataSectionNtf.Version, (ushort)progressRewardDataSectionNtf.Version);
		foreach (ProProgressRewardInfo progressRewardInfo in progressRewardDataSectionNtf.ProgressRewardInfos)
		{
			m_progressRewardInfos.Add(progressRewardInfo.Id, PBTransformer._0024WDB(progressRewardInfo));
		}
	}
}
