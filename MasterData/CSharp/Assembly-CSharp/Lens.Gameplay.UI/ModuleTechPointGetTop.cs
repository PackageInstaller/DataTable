using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.UI;

public class ModuleTechPointGetTop : UIModule
{
	private const int C_SHORTCUT_MAP_ID = 204;

	private const string TXT_NAME = "txtName";

	private const string ICON = "icon";

	private const string TXT_NUM = "txtNum";

	private const string SHORT_KEY_ACTIVE = "shortKeyActive";

	private const string KEY_NAME = "keyName";

	private const string bgKey = "bgKey";

	private const string BTN_CLICK = "btnClick";

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LImageBinderWrap<string> m_icon;

	private LTextMeshProUGUIBinderWrap<string> m_txtNum;

	private GameObjectBinderWrapBool m_shortKeyActive;

	private LTextMeshProUGUIBinderWrap<string> m_keyName;

	private LButtonBinderWrap<UnityAction> m_btnClick;

	private RectTransform rectGamepadkey;

	private bool hasRegisterHotKey;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txtName", bind);
		m_icon = new LImageBinderWrap<string>("icon", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txtNum", bind);
		m_shortKeyActive = new GameObjectBinderWrapBool("shortKeyActive", bind);
		m_keyName = new LTextMeshProUGUIBinderWrap<string>("keyName", bind);
		m_btnClick = new LButtonBinderWrap<UnityAction>("btnClick", bind);
	}

	public override void Created()
	{
		m_btnClick.Add = OpenPageScienceByClick;
		rectGamepadkey = bind.GetComponent<RectTransform>("rect_gamepadKey");
	}

	public override void OnOpen()
	{
		base.OnOpen();
		EventAdapter<ETechnologyEvent>.instance.RegisterEvent(ETechnologyEvent.SyncTechPoint, OnPointChange);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public override void OnClose()
	{
		base.OnClose();
		EventAdapter<ETechnologyEvent>.instance.UnregisterEvent(ETechnologyEvent.SyncTechPoint, OnPointChange);
		if (hasRegisterHotKey)
		{
			hasRegisterHotKey = false;
			foreach (InputAction action in InputManager.GetActions("MainOpenMap"))
			{
				action.Enable();
			}
			InputManager.RemoveLeftInsertKeyListener(EInputKeyType.ETopMsgKeyK, OpenPageScience);
		}
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		ShortcutGuidePcManager.SetShortcutActive(204, isActive: true);
	}

	public void Refresh()
	{
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(10, 205);
		m_icon.Value = itemConfig.icon;
		TechnologyStore store = TechnologyStore.GetStore();
		m_txtNum.Value = store.TechnologyPoint.ToString();
		bind.SetBool("bgKey", val: false);
		rectGamepadkey?.gameObject.SetActive(value: true);
		bool value = !AppConfigManager.IsMobilePlatformForInput;
		m_shortKeyActive.Value = value;
		OnControlSchemeChange(null);
	}

	private void OnPointChange(ETechnologyEvent id, VarList args)
	{
		TechnologyStore store = TechnologyStore.GetStore();
		m_txtNum.Value = store.TechnologyPoint.ToString();
	}

	public void RegisterHotKey()
	{
		if (hasRegisterHotKey)
		{
			return;
		}
		hasRegisterHotKey = true;
		foreach (InputAction action in InputManager.GetActions("MainOpenMap"))
		{
			action.Disable();
		}
		InputManager.AddLeftInsertKeyListener(EInputKeyType.ETopMsgKeyK, OpenPageScience);
	}

	private void OpenPageScienceByClick()
	{
		OpenPageScience();
	}

	private void OpenPageScience(bool isPress = true)
	{
		if (isPress)
		{
			HomeUtil.OpenHomeTechnology();
		}
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainTopMsgKeyK", 5, rectGamepadkey, LuaCallMode.Self);
		ShortcutGuidePcManager.SetShortcutActive(204, isActive: false);
	}
}
