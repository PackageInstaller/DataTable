using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace ProjectU.LogicComp.DS.Client;

public class BaoQingTianDataSection : BaoQingTianDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		BaoQingTianDataSectionNtf baoQingTianDataSectionNtf = _1 as BaoQingTianDataSectionNtf;
		_0024jcb((ushort)baoQingTianDataSectionNtf.Version, (ushort)baoQingTianDataSectionNtf.Version);
		ActivityId = baoQingTianDataSectionNtf.ActivityId;
		foreach (ProBaoQingTianCaseInfo caseInfo in baoQingTianDataSectionNtf.CaseInfos)
		{
			CaseInfos.Add(PBTransformer._0024sVb(caseInfo));
		}
		BookDialogueIds.AddRange(baoQingTianDataSectionNtf.BookDialogueIds);
	}
}
