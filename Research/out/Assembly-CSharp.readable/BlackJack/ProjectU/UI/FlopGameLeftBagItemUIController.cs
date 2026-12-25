using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameLeftBagItemUIController : UIControllerBase
{
	public enum E_ItemMode
	{
		Normal,
		FaBao
	}

	private ScrollItemBaseUIController m_scrollItemCtrl;

	private E_ItemMode m_eItemMode;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelCtrl;

	[AutoBind("./SkillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_skillImage;

	[AutoBind("./SkillImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_skillCtrl;

	[AutoBind("./SelectedImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectedImage;

	[AutoBind("./TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textNum;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_cancelText;

	[AutoBind("./Lock", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_lock;

	[AutoBind("./ImageFire", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_imageFire;

	public ScrollItemBaseUIController ScrollItemCtrl => m_scrollItemCtrl;

	public BagItem BagItem { get; private set; }

	public ConfigDataTearlessGateItemInfo ConfGateItemInfo { get; private set; }

	public bool IsBan { get; private set; }

	public void SetItemInfo(BagItem p1, E_ItemMode p2 = E_ItemMode.Normal)
	{
		BagItem = p1;
		ConfGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(p1.m_itemId);
		IsBan = GameStaticVar.gamePlayer._0024XDD();
		m_eItemMode = p2;
		ShowInternal();
	}

	public void SetNoInfo(E_ItemMode p1 = E_ItemMode.Normal)
	{
		BagItem = null;
		m_eItemMode = p1;
		m_selectedImage.SetActiveSafely(p2: false);
		m_skillImage.SetActiveSafely(p2: false);
		m_textNum.SetActiveSafely(p2: false);
		m_panelCtrl.SetToUIStateExtra((m_eItemMode == E_ItemMode.Normal) ? "None" : "None2.0", p2: true);
		m_lock.SetActiveSafely(p2: false);
		m_imageFire.SetActiveSafely(p2: false);
	}

	public void Init()
	{
		if (m_scrollItemCtrl == null)
		{
			m_scrollItemCtrl = GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(gameObject);
			m_scrollItemCtrl.Init(this);
			m_scrollItemCtrl.EnableLongClick();
		}
	}

	private void ShowInternal()
	{
		ShowFrame(p1: false);
		m_panelCtrl.SetToUIStateExtra((m_eItemMode == E_ItemMode.Normal) ? "Normal" : "Normal2.0", p2: true);
		m_skillImage.sprite = AssetUtility.GetSprite(BagItem.ItemConfig.ItemIcon);
		m_textNum.text = BagItem.m_count.ToString();
		m_skillCtrl.SetToUIStateExtra("Skill");
		m_textNum.SetActiveSafely(p2: true);
		m_lock.SetActiveSafely(IsBan);
		m_imageFire.SetActiveSafely(p2: false);
		if (IsBan)
		{
			m_lock.SetToUIStateExtra("LockStay");
		}
	}

	private void ShowCancelTag(bool p1)
	{
		m_cancelText.SetActiveSafely(p1);
	}

	public void ShowFrame(bool p1)
	{
		ShowCancelTag(p1);
		m_selectedImage.SetActiveSafely(p1);
	}

	public void ShowSelect(bool p1)
	{
		m_selectedImage.SetActiveSafely(p1);
	}

	public void RegisterItemClickEvent(Action<UIControllerBase> p1)
	{
		m_scrollItemCtrl.EventOnUIItemClick = p1;
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		m_scrollItemCtrl.EventOnUIItemNeedFill = p1;
	}

	public void RegisterItemLongClickEvent(Action<UIControllerBase> p1)
	{
		m_scrollItemCtrl.EventOnUIItemLongClick = p1;
	}

	public void RegisterItemLongStartEvent(Action<UIControllerBase> p1)
	{
		m_scrollItemCtrl.EventOnUIItemLongStartClick = p1;
	}

	public void RegisterItemLongEndEvent(Action<UIControllerBase> p1)
	{
		m_scrollItemCtrl.EventOnUIItemLongEndClick = p1;
	}
}
