using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class JiuruTowerDataSectionBase : DataSection
{
	public int m_mainChallengeTimes;

	public int m_propertyChallengeTimes;

	public int m_mainLeftChallengeTimes;

	public int m_propertyLeftChallengeTimes;

	public Dictionary<JiuruTowerType, int> m_towerLevels = new Dictionary<JiuruTowerType, int>();

	public Dictionary<int, JiuruTowerFormationInfo> m_formations = new Dictionary<int, JiuruTowerFormationInfo>();

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_JiuruTower;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
	}
}
