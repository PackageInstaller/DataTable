using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UINode_attr : MonoBehaviour
{
	public UILabel uiLabel_key;

	public UILabel uiLabel_val;

	public void RefreshData(VecInt2 attr)
	{
		uiLabel_key.text = GLMisc.GetAttributeTitle(attr.x);
		uiLabel_val.text = GLMisc.GetAttributeValueText(attr.x, attr.y);
	}
}
