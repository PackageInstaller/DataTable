using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class BagDataSection : BagDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		BagInfoDataSectionNtf bagInfoDataSectionNtf = p1 as BagInfoDataSectionNtf;
		_0024QCb((ushort)bagInfoDataSectionNtf.Version);
		foreach (ProBagItemInfo bagItemInfo in bagInfoDataSectionNtf.BagItemInfos)
		{
			BagItem p2 = PBTransformer._0024Ywb(bagItemInfo);
			_0024Svc(p2);
		}
		foreach (ProSoulRemakeWaitSelectItemInfo waitSelectItemInfo in bagInfoDataSectionNtf.WaitSelectItemInfos)
		{
			m_soulRemakeWaitSelectItems.Add(new SoulRemakeWaitSelectItemInfo
			{
				SoulItem = (PBTransformer._0024Ywb(waitSelectItemInfo.BagItemInfo) as SoulItemInfo),
				IsNew = waitSelectItemInfo.IsNew
			});
		}
		m_soulRefineLuckValue = bagInfoDataSectionNtf.SoulRedefineLuckValue;
		foreach (KeyValuePair<int, long> item in bagInfoDataSectionNtf.Handbook)
		{
			m_handbook.Add(item.Key, new DateTime(item.Value));
		}
		m_soulExtraCapacity = bagInfoDataSectionNtf.SoulExtraCapacity;
		foreach (int lockedFragmentId in bagInfoDataSectionNtf.LockedFragmentIds)
		{
			LockedFragmentIds.Add(lockedFragmentId);
		}
	}
}
