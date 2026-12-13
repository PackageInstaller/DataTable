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

	public void UpdateItem(int _1, ItemInfo _1)
	{
		m_button.OnClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
		Index = _1;
		ItemInfo = _1;
		m_stateController.SetToUIStateExtra("Normal");
		UIUtility.SetItemIcon(m_iconImage, _1.ItemId, _1.ItemType);
	}

	public void SetItemFlash(float _1 = 0.35f, Action<bool> _1 = null)
	{
		foreach (TweenMain flashTween in m_flashTweenList)
		{
			if (flashTween != null)
			{
				flashTween.duration = _1;
			}
		}
		m_stateController.SetToUIStateExtra("Light", _1: false, _1: true, _1);
	}

	public void ShowEffect()
	{
		m_effectCtrl.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			m_effectCtrl.SetToUIStateExtra("Close", true);
		});
	}

	public void SetItemLight(bool _1, bool _1 = false)
	{
		m_stateController.SetToUIStateExtra(_1 ? "SelectedAnime" : "Normal", _1);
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
