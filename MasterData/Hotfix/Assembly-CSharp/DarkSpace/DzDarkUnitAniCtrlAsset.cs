using System.ComponentModel;
using UnityEngine;

namespace DarkSpace;

[DisplayName("暗区节点/Unit动画")]
public class DzDarkUnitAniCtrlAsset : DzPlayableAssetBase
{
	[SerializeField]
	public JLLMKKJGKJF dzAniType;

	[SerializeField]
	private bool isControlIK;

	[SerializeField]
	private bool isUseIK;

	public override BFBFFFEOIMP UpdateType
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public bool IsControlIK => isControlIK;

	public bool IsUseIK => isUseIK;

	public override string ClipName => "Unit动画";

	public override JIIDFEPFEID LNBCJHKBOEF()
	{
		return JIIDFEPFEID.HKMIGCJLPHO<HDIALBIKMAI>(this);
	}
}
