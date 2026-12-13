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

	public void SetItemInfo(BagItem _1, E_ItemMode _1 = E_ItemMode.Normal)
	{
		BagItem = _1;
		ConfGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(_1.m_itemId);
		IsBan = GameStaticVar.gamePlayer._0024Lyd();
		m_eItemMode = _1;
		ShowInternal();
	}

	public void SetNoInfo(E_ItemMode _1 = E_ItemMode.Normal)
	{
		BagItem = null;
		m_eItemMode = _1;
		m_selectedImage.SetActiveSafely(_1: false);
		m_skillImage.SetActiveSafely(_1: false);
		m_textNum.SetActiveSafely(_1: false);
		m_panelCtrl.SetToUIStateExtra((m_eItemMode == E_ItemMode.Normal) ? "None" : "None2.0", true);
		m_lock.SetActiveSafely(_1: false);
		m_imageFire.SetActiveSafely(_1: false);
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
		ShowFrame(_1: false);
		m_panelCtrl.SetToUIStateExtra((m_eItemMode == E_ItemMode.Normal) ? "Normal" : "Normal2.0", true);
		m_skillImage.sprite = AssetUtility.GetSprite(BagItem.ItemConfig.ItemIcon);
		m_textNum.text = BagItem.m_count.ToString();
		m_skillCtrl.SetToUIStateExtra("Skill");
		m_textNum.SetActiveSafely(_1: true);
		m_lock.SetActiveSafely(IsBan);
		m_imageFire.SetActiveSafely(_1: false);
		if (IsBan)
		{
			m_lock.SetToUIStateExtra("LockStay");
		}
	}

	private void ShowCancelTag(bool _1)
	{
		m_cancelText.SetActiveSafely(_1);
	}

	public void ShowFrame(bool _1)
	{
		ShowCancelTag(_1);
		m_selectedImage.SetActiveSafely(_1);
	}

	public void ShowSelect(bool _1)
	{
		m_selectedImage.SetActiveSafely(_1);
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

	public void RegisterItemLongStartEvent(Action<UIControllerBase> _1)
	{
		m_scrollItemCtrl.EventOnUIItemLongStartClick = _1;
	}

	public void RegisterItemLongEndEvent(Action<UIControllerBase> _1)
	{
		m_scrollItemCtrl.EventOnUIItemLongEndClick = _1;
	}
}
