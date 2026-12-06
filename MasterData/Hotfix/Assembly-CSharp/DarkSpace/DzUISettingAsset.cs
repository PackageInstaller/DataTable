using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

namespace DarkSpace;

[DisplayName("暗区节点/UI控制")]
public class DzUISettingAsset : DzPlayableAssetBase
{
	[SerializeField]
	private List<GGMFPBIDELM> _uiControlTypes;

	public override BFBFFFEOIMP UpdateType
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public override string ClipName => "UI控制";

	public override JIIDFEPFEID LNBCJHKBOEF()
	{
		OABLAMIGJOL oABLAMIGJOL = JIIDFEPFEID.HKMIGCJLPHO<OABLAMIGJOL>(this);
		oABLAMIGJOL.DPDINPFLAEH = _uiControlTypes;
		return oABLAMIGJOL;
	}
}
