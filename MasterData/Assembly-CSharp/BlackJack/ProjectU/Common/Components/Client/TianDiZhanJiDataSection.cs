using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class TianDiZhanJiDataSection : TianDiZhanJiDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		TianDiZhanJiDataSectionNtf tianDiZhanJiDataSectionNtf = _1 as TianDiZhanJiDataSectionNtf;
		_0024jcb((ushort)tianDiZhanJiDataSectionNtf.Version, (ushort)tianDiZhanJiDataSectionNtf.Version);
		_0024jRc(tianDiZhanJiDataSectionNtf.PickAffixIds);
		foreach (ProTianDiZhanJiEntryInfo entryInfo in tianDiZhanJiDataSectionNtf.EntryInfos)
		{
			_0024hRc(PBTransformer._0024ZFB(entryInfo));
		}
		foreach (ProTianDiZhanJiChallengeLevelInfo challengeLevelInfo in tianDiZhanJiDataSectionNtf.ChallengeLevelInfos)
		{
			_0024IRc(PBTransformer._0024AgB(challengeLevelInfo));
		}
		foreach (int receivedRewardId in tianDiZhanJiDataSectionNtf.ReceivedRewardIds)
		{
			_0024KRc(receivedRewardId);
		}
	}
}
