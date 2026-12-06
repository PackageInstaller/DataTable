using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_Teammate : MonoBehaviour
{
	public GameObject uiObj_empty;

	public GameObject uiObj_lock;

	public UIComponent_buddy uiComp_buddy;

	public void RefreshBuddy(CompTeammateData data)
	{
		RefreshState(data);
		if (data.Valid())
		{
			uiComp_buddy.RefreshData(data.buddy);
			uiComp_buddy.RefreshSelect(select: false);
		}
	}

	public void RefreshState(CompTeammateData data)
	{
		if (!data.Valid())
		{
			GLMisc.SetActive(uiComp_buddy.gameObject, in_enable: false);
			if (data.state == TeammateState.Lock)
			{
				GLMisc.SetActive(uiObj_empty, in_enable: false);
				GLMisc.SetActive(uiObj_lock, in_enable: true);
			}
			else
			{
				GLMisc.SetActive(uiObj_empty, in_enable: true);
				GLMisc.SetActive(uiObj_lock, in_enable: false);
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_empty, in_enable: false);
			GLMisc.SetActive(uiComp_buddy.gameObject, in_enable: true);
			GLMisc.SetActive(uiObj_lock, in_enable: false);
		}
	}
}
