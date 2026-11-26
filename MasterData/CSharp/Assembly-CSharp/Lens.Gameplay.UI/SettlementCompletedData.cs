using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class SettlementCompletedData : UIOptions
{
	public Action OnClose;

	public float EndTime;

	public bool IsAutoClose;
}
