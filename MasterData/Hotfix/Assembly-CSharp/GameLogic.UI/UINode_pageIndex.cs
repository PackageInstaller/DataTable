using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UINode_pageIndex : MonoBehaviour
{
	public GameObject uiObj_active;

	public GameObject uiObj_inactive;

	public void RefreshData(bool active)
	{
		GLMisc.SetActive(uiObj_active, active);
		GLMisc.SetActive(uiObj_inactive, !active);
	}
}
