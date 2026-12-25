using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class WuDaoCupDataSection : WuDaoCupDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		WuDaoCupDataSectionNtf wuDaoCupDataSectionNtf = p1 as WuDaoCupDataSectionNtf;
		_0024PCb((ushort)wuDaoCupDataSectionNtf.Version, (ushort)wuDaoCupDataSectionNtf.Version);
		foreach (ProWuDaoCupEntryInfo entry in wuDaoCupDataSectionNtf.Entries)
		{
			WuDaoCupEntryInfo wuDaoCupEntryInfo = _0024DlB(entry);
			m_entryInfos.set_Item(wuDaoCupEntryInfo.EntryId, wuDaoCupEntryInfo);
		}
	}

	private WuDaoCupEntryInfo _0024DlB(ProWuDaoCupEntryInfo p1)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = new WuDaoCupEntryInfo();
		wuDaoCupEntryInfo.EntryId = p1.EntryId;
		wuDaoCupEntryInfo.CurrentDifficulty = p1.CurrentDifficulty;
		wuDaoCupEntryInfo.ProsperityLevel = p1.ProsperityLevel;
		foreach (int finishedLevel in p1.FinishedLevels)
		{
			wuDaoCupEntryInfo.FinishedLevels.Add(finishedLevel);
		}
		foreach (ProWuDaoCupSectPassRecord item2 in p1.PassedSectMax)
		{
			WuDaoCupSectPassRecord wuDaoCupSectPassRecord = PBTransformer._0024vhB(item2);
			wuDaoCupEntryInfo.PassedSectMax.set_Item(wuDaoCupSectPassRecord.SectId, wuDaoCupSectPassRecord);
		}
		foreach (ProWuDaoCupRewardSlot rewardedSlot in p1.RewardedSlots)
		{
			RewardSlotKey item = PBTransformer._0024whB(rewardedSlot);
			wuDaoCupEntryInfo.RewardedSlots.Add(item);
		}
		foreach (ProWuDaoCupChampion champion in p1.Champions)
		{
			wuDaoCupEntryInfo.ChampionBySect.set_Item(champion.SectId, champion.CharId);
		}
		return wuDaoCupEntryInfo;
	}
}
