using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class JiuruTowerDataSection : JiuruTowerDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		JiuruTowerDataSectionNtf jiuruTowerDataSectionNtf = _1 as JiuruTowerDataSectionNtf;
		_0024Kcb((ushort)jiuruTowerDataSectionNtf.Version, (ushort)jiuruTowerDataSectionNtf.Version);
		m_mainChallengeTimes = jiuruTowerDataSectionNtf.MainChallengeTimes;
		m_propertyChallengeTimes = jiuruTowerDataSectionNtf.PropertyChallengeTimes;
		m_mainLeftChallengeTimes = jiuruTowerDataSectionNtf.MainLeftChallengeTimes;
		m_propertyLeftChallengeTimes = jiuruTowerDataSectionNtf.PropertyLeftChallengeTimes;
		foreach (KeyValuePair<int, int> towerLevel in jiuruTowerDataSectionNtf.TowerLevels)
		{
			m_towerLevels.set_Item((JiuruTowerType)towerLevel.Key, towerLevel.Value);
		}
		foreach (KeyValuePair<int, ProJiuruTowerFormationInfo> formation in jiuruTowerDataSectionNtf.Formations)
		{
			m_formations.set_Item(formation.Key, PBTransformer._0024fBB(formation.Value));
		}
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_formations.Clear();
		m_towerLevels.Clear();
	}
}
