using System.Collections.Generic;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_LevelResult_buddyExp : MonoBehaviour
{
	public Transform uiTrans_addTo;

	public UIPanel uiPanel;

	public UIGrid uiGrid;

	private List<UIComponent_buddyLike> _listComponent = new List<UIComponent_buddyLike>();

	public void ClearComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listComponent.get_Item(i));
		}
		_listComponent.Clear();
	}

	public void RefreshData(List<Buddy> listBuddy, List<(int, int)> likeRes)
	{
		ClearComponent();
		UpdateUI(listBuddy, likeRes);
	}

	private void UpdateUI(List<Buddy> listBuddy, List<(int id, int add)> likeRes)
	{
		if (listBuddy != null && likeRes != null)
		{
			for (int i = 0; i < listBuddy.Count; i++)
			{
				if (listBuddy.get_Item(i) == null)
				{
					continue;
				}
				for (int j = 0; j < likeRes.Count; j++)
				{
					if (likeRes.get_Item(j).Item1 == listBuddy.get_Item(i).ID)
					{
						CreateComponent(listBuddy.get_Item(i), likeRes.get_Item(j).Item2);
						break;
					}
				}
			}
		}
		uiGrid.Reposition();
	}

	private void CreateComponent(Buddy buddy, int likeAdd)
	{
		if (buddy == null)
		{
			return;
		}
		UIComponent_buddyLike uIComponent = GLMisc.GetUIComponent<UIComponent_buddyLike>(Name_UIComponent.UIComponent_buddyLike, uiTrans_addTo);
		if (uIComponent == null)
		{
			return;
		}
		uIComponent.gameObject.name = Name_UIComponent.UIComponent_buddyLike + "_" + _listComponent.Count + "(" + buddy.ID + ")";
		uIComponent.RefreshData(buddy, likeAdd, (Buddy b) =>
		{
			if (b != null)
			{
				if (b.Archive.GetLikeData(b.Archive.Like + 1) == null)
				{
					CommonUI.ShowConfirmTips(Localization.Get("UI_Like_Full"), Localization.Get("Code_UI_PopConfirm__title"));
				}
				else
				{
					int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_LIKE_EXP_DAILY_MAX);
					if (b.Archive.DailyLikeExp >= num)
					{
						CommonUI.ShowConfirmTips(string.Format(Localization.Get("UI_Like_DailyLikeLimit"), buddy.Archive.DailyLikeExp, num), Localization.Get("Code_UI_PopConfirm__title"));
					}
				}
			}
		});
		_listComponent.Add(uIComponent);
	}
}
