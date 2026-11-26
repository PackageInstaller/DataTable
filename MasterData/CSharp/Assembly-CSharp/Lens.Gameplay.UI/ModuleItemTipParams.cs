using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleItemTipParams : UIOptions
{
	public int itemType;

	public int itemId;

	public ulong guid;

	public bool bHideFuncBtn;

	public Action setUseCallBack;

	public ulong heroGuid;

	public bool showExchangeView;

	public override void OnReset()
	{
		base.OnReset();
		itemType = 0;
		itemId = 0;
		guid = 0uL;
		bHideFuncBtn = false;
		setUseCallBack = null;
		heroGuid = 0uL;
		showExchangeView = false;
	}
}
