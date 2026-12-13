namespace BlackJack.ProjectU.Common.Components.Base;

public class DiceDataSectionBase : DataSection
{
	public PlayerDiceInfo m_diceInfo = new PlayerDiceInfo();

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_Dice;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_diceInfo._0024UGb(0);
	}
}
