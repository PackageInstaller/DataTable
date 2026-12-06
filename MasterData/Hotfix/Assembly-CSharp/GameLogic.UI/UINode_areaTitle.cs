using UnityEngine;

namespace GameLogic.UI;

public class UINode_areaTitle : MonoBehaviour
{
	public UILabel uiLabel_title;

	public void RefreshData(string title)
	{
		uiLabel_title.text = title;
	}
}
