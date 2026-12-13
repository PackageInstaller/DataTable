using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XYSTreasureCardItemUIController : UIControllerBase
{
	public XYSTreasureItem m_treasureItem;

	public ScrollItemBaseUIController m_scrollItemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_treasureIconBtn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateController;

	[AutoBind("./Detail/Quailty", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_quailtyImage;

	[AutoBind("./Detail/ItemIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_treasureItemIconImage;

	[AutoBind("./Detail/SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectImageObj;

	[AutoBind("./Detail/Num", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numTxt;

	public void Init()
	{
		if (m_scrollItemCtrl == null)
		{
			m_scrollItemCtrl = gameObject.GetComponent<ScrollItemBaseUIController>();
			m_scrollItemCtrl.Init(this);
		}
	}

	public void SetTreasureInfo(XYSTreasureItem _1)
	{
		m_treasureItem = _1;
		UpdateView();
	}

	public void SetSelectImage(bool _1)
	{
		m_selectImageObj.SetActiveSafely(_1);
	}

	public void RegisterItemClickEvent(Action<UIControllerBase> _1)
	{
		m_scrollItemCtrl.EventOnUIItemClick = _1;
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		m_scrollItemCtrl.EventOnUIItemNeedFill = _1;
	}

	public void SetEmptyItem(bool _1 = true)
	{
		m_treasureItem = default;
		m_uiStateController.SetToUIStateExtra("Empty");
		m_numTxt.SetActiveSafely(_1: false);
		SetSelectImage(_1: false);
		if (_1)
		{
			m_treasureIconBtn.OnClick.RemoveAllListeners();
		}
	}

	private void UpdateView()
	{
		SetIconImage();
		SetQualityImage();
		SetTreasureUIState();
		SetNumTxt();
	}

	private void SetIconImage()
	{
		string icon = m_treasureItem.m_treasureConfig.Icon;
		if (m_treasureItemIconImage == null)
		{
			Debug.Log("Image is null");
		}
		else
		{
			m_treasureItemIconImage.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(icon);
		}
	}

	private void SetQualityImage()
	{
		Rarity rarity = (Rarity)(m_treasureItem.m_treasureConfig.Rarity + 1);
		m_quailtyImage.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(UIUtility.GetItemFrame(rarity));
	}

	private void SetTreasureUIState()
	{
		if (!m_treasureItem.m_isOwn)
		{
			m_uiStateController.SetToUIStateExtra("Dark");
		}
		else if (m_treasureItem.m_isNew)
		{
			m_uiStateController.SetToUIStateExtra("New");
		}
		else
		{
			m_uiStateController.SetToUIStateExtra("Normal");
		}
	}

	private void SetNumTxt()
	{
		if (m_treasureItem.m_num == 0)
		{
			m_numTxt.SetActiveSafely(_1: false);
			return;
		}
		m_numTxt.SetActiveSafely(_1: true);
		m_numTxt.text = m_treasureItem.m_num.ToString();
	}
}
