using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class VoteDataSection : VoteDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		VoteDataSectionNtf voteDataSectionNtf = p1 as VoteDataSectionNtf;
		_0024PCb((ushort)voteDataSectionNtf.Version, (ushort)voteDataSectionNtf.Version);
		foreach (ProVoteEntryInfo voteInfo in voteDataSectionNtf.VoteInfos)
		{
			VoteEntryInfo voteEntryInfo = PBTransformer._0024PhB(voteInfo);
			if (voteEntryInfo != null)
			{
				m_entryInfos.set_Item(voteEntryInfo.Id, voteEntryInfo);
			}
		}
	}
}
