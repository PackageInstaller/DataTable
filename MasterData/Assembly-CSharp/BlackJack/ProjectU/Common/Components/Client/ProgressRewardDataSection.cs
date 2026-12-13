using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class ProgressRewardDataSection : ProgressRewardDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		ProgressRewardDataSectionNtf progressRewardDataSectionNtf = _1 as ProgressRewardDataSectionNtf;
		_0024jcb((ushort)progressRewardDataSectionNtf.Version, (ushort)progressRewardDataSectionNtf.Version);
		foreach (ProProgressRewardInfo progressRewardInfo in progressRewardDataSectionNtf.ProgressRewardInfos)
		{
			m_progressRewardInfos.Add(progressRewardInfo.Id, PBTransformer._0024BdB(progressRewardInfo));
		}
	}
}
