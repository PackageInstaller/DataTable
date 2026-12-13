using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class XiyouDataSection : XiyouDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		XiyouDataSectionNtf xiyouDataSectionNtf = _1 as XiyouDataSectionNtf;
		_0024jcb((ushort)xiyouDataSectionNtf.Version, (ushort)xiyouDataSectionNtf.Version);
		foreach (ProXiyouGameRecordSaveInfo gameRecordInfo in xiyouDataSectionNtf.GameRecordInfos)
		{
			XiyouGameRecordInfo xiyouGameRecordInfo = PBTransformer._0024WgB(gameRecordInfo);
			if (xiyouGameRecordInfo != null)
			{
				GameRecordInfos.set_Item(xiyouGameRecordInfo.RecordId, xiyouGameRecordInfo);
			}
		}
		BossInfo = PBTransformer._0024VgB(xiyouDataSectionNtf.BossInfo);
		FacultyIds.AddRange(xiyouDataSectionNtf.FacultyIds);
		GameInfo = PBTransformer._0024qgB(xiyouDataSectionNtf.GameInfo);
		foreach (KeyValuePair<int, ProXiyouGlobalInfo> item in xiyouDataSectionNtf.GameConfId2GlobalInfo)
		{
			GameConfId2GlobalInfo.Add(item.Key, PBTransformer._0024ygB(item.Value));
		}
	}
}
