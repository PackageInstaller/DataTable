using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class BagDataSection : BagDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		BagInfoDataSectionNtf bagInfoDataSectionNtf = _1 as BagInfoDataSectionNtf;
		_0024Lcb((ushort)bagInfoDataSectionNtf.Version);
		foreach (ProBagItemInfo bagItemInfo in bagInfoDataSectionNtf.BagItemInfos)
		{
			BagItem bagItem = PBTransformer._0024rVb(bagItemInfo);
			_0024Xuc(bagItem);
		}
		foreach (ProSoulRemakeWaitSelectItemInfo waitSelectItemInfo in bagInfoDataSectionNtf.WaitSelectItemInfos)
		{
			m_soulRemakeWaitSelectItems.Add(new SoulRemakeWaitSelectItemInfo
			{
				SoulItem = (PBTransformer._0024rVb(waitSelectItemInfo.BagItemInfo) as SoulItemInfo),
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
