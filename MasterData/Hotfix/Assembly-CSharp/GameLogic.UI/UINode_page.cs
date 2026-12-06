using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UINode_page : MonoBehaviour
{
	public UI2DSprite uiSprite_select;

	public UI2DSprite uiSprite_unselect;

	private int _page;

	public void RefreshData(int page)
	{
		_page = page;
	}

	public void Select(int select)
	{
		GLMisc.SetActive(uiSprite_select.gameObject, _page == select);
		GLMisc.SetActive(uiSprite_unselect.gameObject, _page != select);
	}
}
