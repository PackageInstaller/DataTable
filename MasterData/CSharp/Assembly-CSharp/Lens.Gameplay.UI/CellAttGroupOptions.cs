using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellAttGroupOptions : UIOptions
{
	public string title;

	public List<CellAttItemParams> attData;

	public Action<int, RectTransform> onClickDetail;

	public override void OnReset()
	{
		base.OnReset();
		title = "";
		attData = null;
		onClickDetail = null;
	}
}
