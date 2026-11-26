using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageFailureNestCoopParams : UIOptions
{
	public Action OnStatButtonClicked { get; set; }

	public Action OnQuitButtonClicked { get; set; }

	public List<NestSettlementPlayerData> PlayerData { get; set; }
}
