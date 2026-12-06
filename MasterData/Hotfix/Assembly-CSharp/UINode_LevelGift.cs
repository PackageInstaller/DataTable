using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UINode_LevelGift : MonoBehaviour
{
	public UILabel label_name;

	public UILabel label_num;

	public Transform trans_reward;

	public Animation _anim;

	public void RefreshData(GameData_Item gameData_Item, int num)
	{
		GLMisc.SetText(label_name, gameData_Item.name);
		GLMisc.SetText(label_num, num.ToString());
		GLMisc.ReleaseChildItems(trans_reward);
		UIComponent_RewardItem uIComponent = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, trans_reward);
		uIComponent.transform.localPosition = Vector3.zero;
		uIComponent.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
		uIComponent.RefreshData(gameData_Item, 0, () =>
		{
			CommonUI.ShowCommonItemTips(gameData_Item);
		});
	}

	public void PlayShowAnim(float delayTime)
	{
		UIWidget component = transform.GetComponent<UIWidget>();
		if (component == null)
		{
			return;
		}
		component.alpha = 0f;
		Animation anim = transform.GetComponent<Animation>();
		if (anim == null)
		{
			return;
		}
		GameTimer.Create(delayTime, null, () =>
		{
			if (!(anim == null))
			{
				anim.Play("UI_General_Tabulation");
			}
		});
	}
}
