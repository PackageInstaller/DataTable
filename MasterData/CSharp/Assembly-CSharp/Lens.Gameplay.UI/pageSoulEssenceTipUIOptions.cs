using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class pageSoulEssenceTipUIOptions : UIOptions
{
	public string txtTitle;

	public string txtContent;

	public string txtConfirm;

	public string txtCancel;

	public bool hideCancel;

	public List<CellBasicItemParams> itemList;

	public Action confirmCallback;

	public Action cancelCallback;

	public override void OnReset()
	{
		txtTitle = null;
		txtContent = null;
		txtConfirm = null;
		txtCancel = null;
		hideCancel = false;
		itemList = null;
		confirmCallback = null;
		cancelCallback = null;
		base.OnReset();
	}
}
