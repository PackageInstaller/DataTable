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
		_0024Kcb((ushort)tianDiZhanJiDataSectionNtf.Version, (ushort)tianDiZhanJiDataSectionNtf.Version);
		_0024ewc(tianDiZhanJiDataSectionNtf.PickAffixIds);
		foreach (ProTianDiZhanJiEntryInfo entryInfo in tianDiZhanJiDataSectionNtf.EntryInfos)
		{
			_0024cwc(PBTransformer._0024ngB(entryInfo));
		}
		foreach (ProTianDiZhanJiChallengeLevelInfo challengeLevelInfo in tianDiZhanJiDataSectionNtf.ChallengeLevelInfos)
		{
			_0024Dwc(PBTransformer._0024ogB(challengeLevelInfo));
		}
		foreach (int receivedRewardId in tianDiZhanJiDataSectionNtf.ReceivedRewardIds)
		{
			_0024Fwc(receivedRewardId);
		}
	}
}
