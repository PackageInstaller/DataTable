using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class TianDiZhanJiDataSection : TianDiZhanJiDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		TianDiZhanJiDataSectionNtf tianDiZhanJiDataSectionNtf = p1 as TianDiZhanJiDataSectionNtf;
		_0024PCb((ushort)tianDiZhanJiDataSectionNtf.Version, (ushort)tianDiZhanJiDataSectionNtf.Version);
		_0024zWc(tianDiZhanJiDataSectionNtf.PickAffixIds);
		foreach (ProTianDiZhanJiEntryInfo entryInfo in tianDiZhanJiDataSectionNtf.EntryInfos)
		{
			_0024xWc(PBTransformer._0024UGB(entryInfo));
		}
		foreach (ProTianDiZhanJiChallengeLevelInfo challengeLevelInfo in tianDiZhanJiDataSectionNtf.ChallengeLevelInfos)
		{
			_0024YWc(PBTransformer._0024VGB(challengeLevelInfo));
		}
		foreach (int receivedRewardId in tianDiZhanJiDataSectionNtf.ReceivedRewardIds)
		{
			_0024Axc(receivedRewardId);
		}
	}
}
