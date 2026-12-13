using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class WuDaoCupDataSection : WuDaoCupDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		WuDaoCupDataSectionNtf wuDaoCupDataSectionNtf = _1 as WuDaoCupDataSectionNtf;
		_0024jcb((ushort)wuDaoCupDataSectionNtf.Version, (ushort)wuDaoCupDataSectionNtf.Version);
		foreach (ProWuDaoCupEntryInfo entry in wuDaoCupDataSectionNtf.Entries)
		{
			WuDaoCupEntryInfo wuDaoCupEntryInfo = _0024wjB(entry);
			m_entryInfos.set_Item(wuDaoCupEntryInfo.EntryId, wuDaoCupEntryInfo);
		}
	}

	private WuDaoCupEntryInfo _0024wjB(ProWuDaoCupEntryInfo _1)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = new WuDaoCupEntryInfo();
		wuDaoCupEntryInfo.EntryId = _1.EntryId;
		wuDaoCupEntryInfo.CurrentDifficulty = _1.CurrentDifficulty;
		wuDaoCupEntryInfo.ProsperityLevel = _1.ProsperityLevel;
		foreach (int finishedLevel in _1.FinishedLevels)
		{
			wuDaoCupEntryInfo.FinishedLevels.Add(finishedLevel);
		}
		foreach (ProWuDaoCupSectPassRecord item2 in _1.PassedSectMax)
		{
			WuDaoCupSectPassRecord wuDaoCupSectPassRecord = PBTransformer._0024kgB(item2);
			wuDaoCupEntryInfo.PassedSectMax.set_Item(wuDaoCupSectPassRecord.SectId, wuDaoCupSectPassRecord);
		}
		foreach (ProWuDaoCupRewardSlot rewardedSlot in _1.RewardedSlots)
		{
			RewardSlotKey item = PBTransformer._0024lgB(rewardedSlot);
			wuDaoCupEntryInfo.RewardedSlots.Add(item);
		}
		foreach (ProWuDaoCupChampion champion in _1.Champions)
		{
			wuDaoCupEntryInfo.ChampionBySect.set_Item(champion.SectId, champion.CharId);
		}
		return wuDaoCupEntryInfo;
	}
}
