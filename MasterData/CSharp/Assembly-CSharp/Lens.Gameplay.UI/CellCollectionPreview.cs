using System;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellCollectionPreview : UIModule
{
	protected const string IMG_ICON = "img_icon";

	protected const string TXT_NAME = "txt_name";

	protected const string TXT_DESC = "txt_desc";

	protected const string GO_LOCK = "go_lock";

	protected const string GO_RARE = "go_rare";

	protected const string GO_MASK = "go_mask";

	protected const string IMG_RARE = "img_rare";

	protected const string ON_CLICK_ICON = "onClick_icon";

	protected const string ON_CLICK_NAME = "onClick_name";

	protected const string GO_LINE = "go_line";

	protected const string ALPHA_CANVAS = "alphaCanvas";

	protected const string ON_CLICK_CUSTOM = "onClickCustom";

	protected const string ACTIVE_CUSTOM_BTN = "activeCustomBtn";

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected GameObjectBinderWrapBool m_goLock;

	protected GameObjectBinderWrapBool m_goRare;

	protected GameObjectBinderWrapBool m_goMask;

	protected LImageBinderWrap<string> m_imgRare;

	protected LButtonBinderWrap<UnityAction> m_onClickIcon;

	protected LButtonBinderWrap<UnityAction> m_onClickName;

	protected GameObjectBinderWrapBool m_goLine;

	protected CanvasGroupBinderWrapFloat m_alphaCanvas;

	protected LButtonBinderWrap<UnityAction> m_onClickCustom;

	protected GameObjectBinderWrapBool m_activeCustomBtn;

	private int m_itemType;

	private int m_itemId;

	private string m_cacheName;

	private bool bDisableInfoTip;

	private Action<int, int> customClickCallback;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_goLock = new GameObjectBinderWrapBool("go_lock", bind);
		m_goRare = new GameObjectBinderWrapBool("go_rare", bind);
		m_goMask = new GameObjectBinderWrapBool("go_mask", bind);
		m_imgRare = new LImageBinderWrap<string>("img_rare", bind);
		m_onClickIcon = new LButtonBinderWrap<UnityAction>("onClick_icon", bind);
		m_onClickName = new LButtonBinderWrap<UnityAction>("onClick_name", bind);
		m_goLine = new GameObjectBinderWrapBool("go_line", bind);
		m_alphaCanvas = new CanvasGroupBinderWrapFloat("alphaCanvas", bind);
		m_onClickCustom = new LButtonBinderWrap<UnityAction>("onClickCustom", bind);
		m_activeCustomBtn = new GameObjectBinderWrapBool("activeCustomBtn", bind);
	}

	public override void Created()
	{
		m_onClickIcon.Add = ShowInfoTips;
		m_onClickName.Add = ShowInfoTips;
		m_onClickCustom.Add = OnCustomClick;
	}

	public void SetData(int index, CellCollectionPreviewParams data, bool enableLine = false, bool disableInfoTip = false, Action<int, int> customCB = null)
	{
		m_itemType = data.itemType;
		m_itemId = data.itemId;
		bDisableInfoTip = disableInfoTip;
		customClickCallback = customCB;
		m_activeCustomBtn.Value = customCB != null;
		if (m_onClickIcon.bindData.obj is LButton lButton)
		{
			lButton.SetShouldBeManaged(customCB == null);
		}
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(m_itemType, m_itemId);
		if (itemConfig != null)
		{
			m_imgIcon.Value = itemConfig.icon;
			m_txtDesc.Value = data.descStr;
			m_goLock.Value = data.bLock;
			m_goRare.Value = data.showRare;
			m_imgRare.Value = data.rareIcon;
			m_goMask.Value = data.showRare;
			m_alphaCanvas.Value = (data.bLock ? 0.5f : 1f);
			string text = itemConfig.name;
			if (text != null && text.Length > 15)
			{
				text = $"{text.Substring(0, 15)}...";
			}
			m_txtName.Value = text;
			if (enableLine)
			{
				m_goLine.Value = (index + 1) % 2 == 0;
			}
			else
			{
				m_goLine.Value = false;
			}
		}
	}

	public void SetMaskActive(bool active)
	{
		if (m_goRare.Value)
		{
			m_goMask.Value = active;
		}
	}

	private void ShowInfoTips()
	{
		if (!bDisableInfoTip)
		{
			LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", m_itemType, m_itemId);
		}
	}

	private void OnCustomClick()
	{
		customClickCallback?.Invoke(m_itemType, m_itemId);
	}
}
