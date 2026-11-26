using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageScenarioTipBarOptions : UIOptions
{
	public enum EShowType
	{
		Rest,
		TrialDay,
		Sweep,
		Fail,
		FightGo
	}

	public EShowType ShowType;

	public int OldStamina;

	public int OldCurrency;

	public int SaveID;

	public Action OnClose;

	public Action OnHitAreaClick;

	public override void OnReset()
	{
		base.OnReset();
		OnClose = null;
		OnHitAreaClick = null;
		SaveID = 0;
		OldStamina = 0;
		OldCurrency = 0;
	}
}
