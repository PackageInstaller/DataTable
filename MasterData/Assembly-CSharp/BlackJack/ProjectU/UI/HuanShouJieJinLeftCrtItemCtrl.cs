using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouJieJinLeftCrtItemCtrl : UIControllerBase
{
	public SBSectHuanShouCrystalInstance m_huanShouCryStalInfo;

	private ScrollItemBaseUIController m_scrollItemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_ctrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./ActivateBG/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./ActivateBG/AmountGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_amountGroup;

	[AutoBind("./ActivateBG/ResetGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_resetting;

	[AutoBind("./ActivateBG/OrderGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_orderGroup;

	[AutoBind("./ActivateBG/AmountGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./ActivateBG/OrderGroup/BG3/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	[AutoBind("./NewImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_newImage;

	[AutoBind("./SelectImage1", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_selectImage1;

	public ScrollItemBaseUIController ScrollItemCtrl => m_scrollItemCtrl;

	public event Action<HuanShouCrystalItemUIController> EventOnClick;

	public void ShowItem(SBSectHuanShouCrystalInstance _1)
	{
		m_huanShouCryStalInfo = _1;
		ShowInternal();
	}

	public void SetSelect(bool _1)
	{
		m_selectImage1.SetActiveSafely(_1);
	}

	public void SetNewImage(bool _1)
	{
		m_newImage.SetActiveSafely(_1);
	}

	public void Init()
	{
		if (m_scrollItemCtrl == null)
		{
			m_scrollItemCtrl = gameObject.GetOrAddComponent<ScrollItemBaseUIController>();
			m_scrollItemCtrl.Init(this);
		}
	}

	public void RegisterItemClickEvent(Action<UIControllerBase> _1)
	{
		m_scrollItemCtrl.EventOnUIItemClick = _1;
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		m_scrollItemCtrl.EventOnUIItemNeedFill = _1;
	}

	public void RegisterItemLongClickEvent(Action<UIControllerBase> _1)
	{
		m_scrollItemCtrl.EventOnUIItemLongClick = _1;
	}

	public void RegisterItemLongClickStart(Action<UIControllerBase> _1)
	{
		m_scrollItemCtrl.EventOnUIItemLongStartClick = _1;
		m_scrollItemCtrl.EnableLongClick();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	private void ShowInternal()
	{
		SetSelect(_1: false);
		SetNewImage(_1: false);
		if (m_huanShouCryStalInfo == null)
		{
			m_ctrl.SetToUIStateExtra("Inactivate");
			return;
		}
		m_ctrl.SetToUIStateExtra("Activate");
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_huanShouCryStalInfo._0024fme());
		m_iconImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		m_levelText.text = m_huanShouCryStalInfo._0024Gme().ToString();
		m_resetting.SetActiveSafely(m_huanShouCryStalInfo._0024jme());
		switch (m_huanShouCryStalInfo._0024hme())
		{
		case 0:
			m_orderGroup.SetToUIStateExtra("1");
			break;
		case 1:
			m_orderGroup.SetToUIStateExtra("2");
			break;
		case 2:
			m_orderGroup.SetToUIStateExtra("3");
			break;
		case 3:
			m_orderGroup.SetToUIStateExtra("4");
			break;
		default:
			m_orderGroup.SetToUIStateExtra("1");
			break;
		}
	}

	public int ItemIndex()
	{
		return m_scrollItemCtrl.ItemIndex;
	}
}
