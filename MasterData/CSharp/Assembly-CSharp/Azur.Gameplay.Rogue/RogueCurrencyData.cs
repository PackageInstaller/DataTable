using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Rogue;

public class RogueCurrencyData : BaseRogueData
{
	private int m_rogueCurrencyId;

	private int m_rogueCurrencyNum;

	public int rogueCurrencyId => m_rogueCurrencyId;

	public int rogueCurrencyNum => m_rogueCurrencyNum;

	public override void OnReset()
	{
		m_rogueCurrencyId = 0;
		m_rogueCurrencyNum = 0;
	}

	public void Populate(int currencyId, int currencyNum)
	{
		m_rogueCurrencyId = currencyId;
		m_rogueCurrencyNum = currencyNum;
		AzurWorld.rogueMgr.DispatchEvent(ERogueEvent.RogueCurrencyUpdate);
	}
}
