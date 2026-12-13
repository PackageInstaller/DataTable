using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ComposeItemPutUIController : UIControllerBase
{
	private BagItem m_curbagItem;

	private ComposeUIMode m_showMode;

	private int m_maxCount;

	private CommonItemIconUIController m_itemCtrl;

	[AutoBind("./Detail/UseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_useButton;

	[AutoBind("./Detail/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_btnGroup;

	[AutoBind("./Detail/ButtonGroup/MaxButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_maxButton;

	[AutoBind("./Detail/ButtonGroup/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_addButton;

	[AutoBind("./Detail/ButtonGroup/MinusButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_minusButton;

	[AutoBind("./Detail/ButtonGroup/InputField", AutoBindAttribute.InitState.NotInit, false)]
	public InputField m_inputField;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelUICtrl;

	[AutoBind("./Detail/Locked", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_switchState;

	[AutoBind("./Detail/LockState", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_lockState;

	[AutoBind("./Detail/ItemGroup/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	[AutoBind("./Detail/ItemGroup/StarBGGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starBGGroup;

	[AutoBind("./Detail/ItemGroup/StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starGroup;

	[AutoBind("./Detail/ItemGroup/BGImage/ViewPort/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_itemDesctext;

	[AutoBind("./Detail/ItemGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/ItemGroup/EquipedGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equipGroup;

	[AutoBind("./Detail/ItemGroup/EquipedGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	public bool IsShow { get; protected set; }

	public event Action<BagItem, int> EventOnUseItem;

	public event Action<BagItem> EventOnClose;

	public event Action<BagItem> EventOnLockItem;

	public void ShowView(BagItem _1, int _1, ComposeUIMode _1)
	{
		if (!IsShow)
		{
			m_panelUICtrl.SetToUIStateExtra("Show");
		}
		IsShow = true;
		m_curbagItem = _1;
		m_showMode = _1;
		m_maxCount = _1;
		m_inputField.text = "1";
		m_itemCtrl.SetItemInfo(_1, _1.m_type != ItemType.ItemType_EnchantmentScroll);
		CommonUIStateController component = m_lockState.GetComponent<CommonUIStateController>();
		m_switchState.SetActiveSafely(_1.IsLocked);
		m_useButton.SetActiveSafely(!_1.IsLocked);
		if (m_itemDesctext != null)
		{
			string itemDesc = UIUtility.GetItemDesc(_1.m_itemId, _1.m_type);
			if ((object)m_itemDesctext != null)
			{
				m_itemDesctext.SetContentText(itemDesc);
			}
			else
			{
				m_itemDesctext.text = UnderscoreLinkText.ReplaceLink(itemDesc);
			}
		}
		m_nameText.text = UIUtility.GetItemName(_1.m_itemId, _1.m_type);
		if (_1.m_type == ItemType.ItemType_EnchantmentScroll)
		{
			m_btnGroup.SetActiveSafely(_1: false);
			component.SetToUIStateExtra(_1.IsLocked ? "Lock" : "Unlock");
		}
		else
		{
			m_btnGroup.SetActiveSafely(_1: true);
			component.SetActiveSafely(_1: false);
		}
		ShowJewelry();
	}

	public void Hide()
	{
		IsShow = false;
		gameObject.SetActiveSafely(_1: false);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bgButton.onClick.AddListener(OnCloseCb);
		m_minusButton.onClick.AddListener(OnMinusCb);
		m_addButton.onClick.AddListener(OnAddCb);
		m_maxButton.onClick.AddListener(OnMaxCb);
		m_inputField.onEndEdit.AddListener(OnUserFieldTextChange);
		m_useButton.onClick.AddListener(OnUserCb);
		m_lockState.onClick.AddListener(OnLockCb);
		m_itemCtrl = CommonItemIconUIController.CreateItemIcon(m_itemDummy.transform, null);
		m_starBGGroup.SetActiveSafely(_1: false);
		m_starGroup.SetActiveSafely(_1: false);
		m_itemDesctext.OnLinkClick.AddListener(OnContentLinkTextClick);
	}

	private void ShowJewelry()
	{
		m_equipGroup.SetActiveSafely(_1: false);
		if (m_curbagItem.m_type == ItemType.ItemType_EnchantmentScroll)
		{
			m_equipGroup.SetActiveSafely(_1: true);
			m_numText.text = ComposeUtils.GetScrollItemCount(m_curbagItem).ToString();
		}
	}

	private void OnContentLinkTextClick(string _1, string _1)
	{
		UIUtility.OnContentLinkTextClick(_1, _1, m_itemDesctext.gameObject);
	}

	private void OnCloseCb()
	{
		IsShow = false;
		m_panelUICtrl.SetToUIStateExtra("Close");
		if (EventOnClose != null)
		{
			EventOnClose(m_curbagItem);
		}
	}

	private void OnMinusCb()
	{
		int num = int.Parse(m_inputField.text);
		if (num > 1)
		{
			m_inputField.text = (num - 1).ToString();
		}
	}

	private void OnAddCb()
	{
		int selectableMaxCount = GetSelectableMaxCount();
		int num = int.Parse(m_inputField.text);
		if (num < selectableMaxCount)
		{
			m_inputField.text = (num + 1).ToString();
		}
	}

	private void OnMaxCb()
	{
		int selectableMaxCount = GetSelectableMaxCount();
		m_inputField.text = selectableMaxCount.ToString();
	}

	private void OnUserFieldTextChange(string _1)
	{
		if (_1 == null)
		{
			_1 = m_inputField.text;
		}
		if (_1 != "")
		{
			int num = int.Parse(_1);
			int selectableMaxCount = GetSelectableMaxCount();
			if (selectableMaxCount < num)
			{
				m_inputField.text = selectableMaxCount.ToString();
			}
		}
	}

	private void OnUserCb()
	{
		int num = int.Parse(m_inputField.text);
		if (!(m_inputField.text == "") && num >= 1)
		{
			IsShow = false;
			m_inputField.text = "";
			m_panelUICtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
			{
			});
			if (EventOnUseItem != null)
			{
				EventOnUseItem(m_curbagItem, num);
			}
		}
	}

	private int GetSelectableMaxCount()
	{
		if (m_curbagItem.m_count >= m_maxCount)
		{
			return m_maxCount;
		}
		return m_curbagItem.m_count;
	}

	private void OnLockCb()
	{
		if (EventOnLockItem != null)
		{
			EventOnLockItem(m_curbagItem);
		}
	}
}
