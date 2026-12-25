using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HomeBagUIItemController : UIControllerBase
{
	private ScrollItemBaseUIController m_scrollItemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	[AutoBind("./BorderGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./QualityGroup/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage;

	[AutoBind("./NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	public ScrollItemBaseUIController ScrollItemCtrl => m_scrollItemCtrl;

	public BagItem BagItem { get; private set; }

	public void SetItemInfo(BagItem p1)
	{
		BagItem = p1;
		ShowItemInternal();
	}

	private void ShowItemInternal()
	{
		m_nameText.text = ConfigDataUtils._0024Shb(BagItem.ItemConfig.ItemNameStrKey);
		m_iconImage.sprite = AssetUtility.GetSprite(BagItem.ItemConfig.ItemIcon);
		UIUtility.SetRareImg(m_qualityImage, BagItem.ItemConfig.Rarity);
		m_numText.text = BagItem.m_count.ToString();
	}

	public void RegisterDefaultItemClick()
	{
		Init();
		RegisterItemClickEvent(OnDefaultItemIconClickEvent);
	}

	public void OnDefaultItemIconClickEvent(UIControllerBase p1)
	{
	}

	public void Init()
	{
		if (m_scrollItemCtrl == null)
		{
			m_scrollItemCtrl = gameObject.GetComponent<ScrollItemBaseUIController>();
			m_scrollItemCtrl.Init(this);
		}
	}

	public void RegisterItemClickEvent(Action<UIControllerBase> p1)
	{
		m_scrollItemCtrl.EventOnUIItemClick = p1;
	}

	public void RegisterItemLongClickEvent(Action<UIControllerBase> p1)
	{
		m_scrollItemCtrl.EventOnUIItemLongClick = p1;
	}

	public void RegisterItemLongClickStart(Action<UIControllerBase> p1)
	{
		m_scrollItemCtrl.EventOnUIItemLongStartClick = p1;
		m_scrollItemCtrl.EnableLongClick();
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		m_scrollItemCtrl.EventOnUIItemNeedFill = p1;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public int ItemIndex()
	{
		return m_scrollItemCtrl.ItemIndex;
	}
}
