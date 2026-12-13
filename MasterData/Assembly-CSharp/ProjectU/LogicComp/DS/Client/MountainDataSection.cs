using System;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace ProjectU.LogicComp.DS.Client;

public class MountainDataSection : MountainDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		MountainDataSectionNtf mountainDataSectionNtf = _1 as MountainDataSectionNtf;
		m_mountainId = mountainDataSectionNtf.MountainId;
		m_curNodeIndex = mountainDataSectionNtf.CurNodeIndex;
		m_curNodeSelectIndex = mountainDataSectionNtf.CurNodeSelectIndex;
		m_curDialogNodeSelectIndex = mountainDataSectionNtf.CurDialogNodeSelectIndex;
		mountainDataSectionNtf.GotArtifactIds.ForEach((int item) =>
		{
			m_gotArtifactIds.Add(item);
		});
		m_charDeathTimes = mountainDataSectionNtf.CharDeathTimes;
		m_killEnemyCount = mountainDataSectionNtf.KillEnemyCount;
		m_manualBattleTimes = mountainDataSectionNtf.ManualBattleTimes;
		m_nextRefreshTime = new DateTime(mountainDataSectionNtf.NextRefreshTime);
		m_curBattleUseArtifact = mountainDataSectionNtf.CurBattleUseArtifact;
		m_curBattleIsAngry = mountainDataSectionNtf.CurNodeIsAngry;
		m_shopBuyTimes = mountainDataSectionNtf.ShopBuyTimes;
		m_curShopBoughtIndexes.AddRange(mountainDataSectionNtf.CurNodeShopBoughtIndexes);
		m_deathCharIds.AddRange(mountainDataSectionNtf.DeadCharIds);
		m_gotRewards.AddRange(PBTransformer._0024sVb(mountainDataSectionNtf.GotRewards));
		mountainDataSectionNtf.CharId2Buff.ForEach((ProDictionary proDictionary) =>
		{
			m_charId2Buff.set_Item(proDictionary.Key, proDictionary.Value);
		});
		mountainDataSectionNtf.MountainId2CompletedMaxNodeIndex.ForEach((ProDictionary proDictionary) =>
		{
			m_mountainId2CompletedMaxNodeIndex.set_Item(proDictionary.Key, proDictionary.Value);
		});
		m_sweepLevel = mountainDataSectionNtf.SweepLevel;
		_0024Kcb((ushort)mountainDataSectionNtf.Version, (ushort)mountainDataSectionNtf.Version);
	}
}
