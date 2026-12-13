namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class ShilipoGameDataSectionBase : DataSection
{
	public int m_gameInfoId;

	public int m_level;

	public int m_exp;

	public int m_gameCountToday;

	public int m_highestKillCount;

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_ShilipoGame;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
	}
}
