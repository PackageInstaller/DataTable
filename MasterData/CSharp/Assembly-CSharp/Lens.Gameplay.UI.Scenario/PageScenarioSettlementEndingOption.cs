using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI.Scenario;

public class PageScenarioSettlementEndingOption : UIOptions
{
	public enum EndInfoType
	{
		Runtime,
		EndBook
	}

	public EndInfoType Type;

	public int EndBookId;

	public override void OnReset()
	{
		base.OnReset();
		Type = EndInfoType.Runtime;
		EndBookId = 0;
	}
}
