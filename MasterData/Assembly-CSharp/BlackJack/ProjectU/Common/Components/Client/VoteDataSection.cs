using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class VoteDataSection : VoteDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		VoteDataSectionNtf voteDataSectionNtf = _1 as VoteDataSectionNtf;
		_0024jcb((ushort)voteDataSectionNtf.Version, (ushort)voteDataSectionNtf.Version);
		foreach (ProVoteEntryInfo voteInfo in voteDataSectionNtf.VoteInfos)
		{
			VoteEntryInfo voteEntryInfo = PBTransformer._0024EgB(voteInfo);
			if (voteEntryInfo != null)
			{
				m_entryInfos.set_Item(voteEntryInfo.Id, voteEntryInfo);
			}
		}
	}
}
