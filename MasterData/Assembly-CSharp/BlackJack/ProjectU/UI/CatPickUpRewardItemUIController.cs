using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CatPickUpRewardItemUIController : UIControllerBase
{
	public List<TweenMain> m_flashTweenList = new List<TweenMain>();

	private const string m_normalState = "Normal";

	private const string m_lightState = "SelectedAnime";

	private const string m_flashState = "Light";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateController;

	[AutoBind("./EffectGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_effectCtrl;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	public int Index { get; set; }

	public ItemInfo ItemInfo { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		UIStateDesc uIStateDescByName = m_stateController.GetUIStateDescByName("Light");
		m_flashTweenList = uIStateDescByName.TweenAnimationList;
	}

	public void UpdateItem(int p1, ItemInfo p2)
	{
		m_button.OnClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
		Index = p1;
		ItemInfo = p2;
		m_stateController.SetToUIStateExtra("Normal");
		UIUtility.SetItemIcon(m_iconImage, p2.ItemId, p2.ItemType);
	}

	public void SetItemFlash(float p1 = 0.35f, Action<bool> p2 = null)
	{
		foreach (TweenMain flashTween in m_flashTweenList)
		{
			if (flashTween != null)
			{
				flashTween.duration = p1;
			}
		}
		m_stateController.SetToUIStateExtra("Light", p2: false, p3: true, p2);
	}

	public void ShowEffect()
	{
		m_effectCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool p1) =>
		{
			m_effectCtrl.SetToUIStateExtra("Close", p2: true);
		});
	}

	public void SetItemLight(bool p1, bool p2 = false)
	{
		m_stateController.SetToUIStateExtra(p1 ? "SelectedAnime" : "Normal", p2);
	}

	private void OnButtonClick()
	{
		if (ItemInfo.ItemId == 0 || ItemInfo.ItemType == ItemType.ItemType_Unknow)
		{
			Debug.LogWarning("in OnDefaultItemIconClickEvent , item id is null !");
		}
		else
		{
			CommonItemIconUIController.ShowDefaultItemClickDesc(ItemInfo.ItemType, ItemInfo.ItemId, gameObject);
		}
	}
}
