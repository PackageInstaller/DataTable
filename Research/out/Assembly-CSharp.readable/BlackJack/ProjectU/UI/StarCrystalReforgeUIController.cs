using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class StarCrystalReforgeUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_panelState;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeButton;

	[AutoBind("./Detail/RemakeUIButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_confirmButton;

	[AutoBind("./Detail/RemakeUIButton", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_buttonState;

	[AutoBind("./Quantity/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_quantityText;

	[AutoBind("./Quantity/Image (1)", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_costIcon;

	[AutoBind("./Quantity", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_costButton;

	[AutoBind("./Detail/SaveGroup/ItemInfoGroup/BGImages/SlotImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_originalSlot;

	[AutoBind("./Detail/CondensationAgainGroup/ItemInfoGroup/BGImages/SlotImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_newSlot;

	[AutoBind("./Detail/ChooseGroup/Scroll View", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_scrollRect;

	[AutoBind("./Detail/ChooseGroup/Scroll View/Viewport/Content/CondensationResultGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemTemplate;

	private readonly UIItemList<StarCrystalReforgeItemUIController> m_items = new UIItemList<StarCrystalReforgeItemUIController>();

	public event Action<int> EventOnSelect;

	public event Action EventOnConfirm;

	public event Action EventOnClose;

	public event Action EventOnCostClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_confirmButton.onClick.AddListener(OnConfirm);
		m_closeButton.onClick.AddListener(OnClose);
		m_costButton.onClick.AddListener(OnCostClick);
		m_items.Create(m_scrollRect.gameObject, m_scrollRect.content, m_itemTemplate, 12);
	}

	public void ShowCandidates(List<int> p1, int p2)
	{
		m_items.ClearItem();
		foreach (int item in p1)
		{
			StarCrystalReforgeItemUIController starCrystalReforgeItemUIController = m_items.CreateItem();
			starCrystalReforgeItemUIController.EventOnClick = OnSelect;
			starCrystalReforgeItemUIController.SetData(item, item == p2);
		}
		m_scrollRect.horizontalNormalizedPosition = 0f;
	}

	public void UpdateSelection(int p1)
	{
		foreach (StarCrystalReforgeItemUIController item in m_items.m_ItemList)
		{
			item.SetSelected(item.CrystalId == p1);
		}
	}

	public void ShowSlot(string p1)
	{
		Image originalSlot = m_originalSlot;
		Sprite sprite = (m_newSlot.sprite = AssetUtility.GetSprite(p1));
		originalSlot.sprite = sprite;
	}

	public void UpdateCost(int p1, int p2, bool p3, string p4)
	{
		m_costIcon.sprite = (string.IsNullOrEmpty(p4) ? null : AssetUtility.GetSprite(p4));
		m_quantityText.text = $"{((p1 < p2) ? UIUtility.AddColorTag(p1.ToString(), Color.red) : p1.ToString())}/{p2}";
		m_confirmButton.interactable = true;
		m_buttonState.SetToUIStateExtra(p3 ? "Normal" : "Grey");
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	private void OnSelect(int p1)
	{
		if (EventOnSelect != null)
		{
			EventOnSelect(p1);
		}
	}

	private void OnConfirm()
	{
		if (EventOnConfirm != null)
		{
			EventOnConfirm();
		}
	}

	private void OnCostClick()
	{
		if (EventOnCostClick != null)
		{
			EventOnCostClick();
		}
	}

	private void OnClose()
	{
		if (EventOnClose != null)
		{
			EventOnClose();
		}
	}

	public override void Clear()
	{
		m_confirmButton.onClick.RemoveListener(OnConfirm);
		m_closeButton.onClick.RemoveListener(OnClose);
		m_costButton.onClick.RemoveListener(OnCostClick);
		m_items.ClearItem();
		base.Clear();
	}
}
