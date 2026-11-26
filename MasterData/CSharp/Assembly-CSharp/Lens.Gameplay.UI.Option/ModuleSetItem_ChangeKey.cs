using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Setting;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Lens.Gameplay.UI.Option;

public class ModuleSetItem_ChangeKey : ModuleSetItemBase
{
	protected const string TYPE7_NAME = "type7Name";

	protected const string TYPE7_ICON = "type7Icon";

	protected const string TYPE7_SPRITE = "type7Sprite";

	protected const string TYPE7_TEXT = "type7Text";

	protected const string TYPE7_MASK = "type7Mask";

	protected const string ON_CLICK_TYPE7_BTN = "onClick_type7Btn";

	protected const string ACTIVE_ARROW = "activeArrow";

	protected const string ACTIVE_TEXT_ROOT = "activeTextRoot";

	protected const string GO_MOUSE_ICON = "go_mouseIcon";

	protected LTextMeshProUGUIBinderWrap<string> m_type7Name;

	protected GameObjectBinderWrapBool m_type7Icon;

	protected LImageBinderWrap<string> m_type7Sprite;

	protected GameObjectBinderWrapBool m_type7Text;

	protected GameObjectBinderWrapBool m_type7Mask;

	protected LButtonBinderWrap<UnityAction> m_onClickType7Btn;

	protected GameObjectBinderWrapBool m_activeArrow;

	protected GameObjectBinderWrapBool m_activeTextRoot;

	protected GameObjectBinderWrapBool m_goMouseIcon;

	protected const string MOUSE_ICON = "mouseIcon";

	protected const string LAYOUT = "layout";

	protected LImage m_mouseIcon;

	protected HorizontalLayoutGroup m_layout;

	private const string _sprite_LMB = "UI/Atlas/Guide/tex_guide_fight_icon_sb1.png";

	private const string _sprite_RMB = "UI/Atlas/Guide/tex_guide_fight_icon_sb1.png";

	private const string _sprite_MMB = "UI/Atlas/Guide/tex_guide_fight_icon_sb2.png";

	public override void BindComponent()
	{
		base.BindComponent();
		m_mouseIcon = bind.GetComponent<LImage>("mouseIcon");
		m_layout = bind.GetComponent<HorizontalLayoutGroup>("layout");
		m_type7Name = new LTextMeshProUGUIBinderWrap<string>("type7Name", bind);
		m_type7Icon = new GameObjectBinderWrapBool("type7Icon", bind);
		m_type7Sprite = new LImageBinderWrap<string>("type7Sprite", bind);
		m_type7Text = new GameObjectBinderWrapBool("type7Text", bind);
		m_type7Mask = new GameObjectBinderWrapBool("type7Mask", bind);
		m_onClickType7Btn = new LButtonBinderWrap<UnityAction>("onClick_type7Btn", bind);
		m_activeArrow = new GameObjectBinderWrapBool("activeArrow", bind);
		m_activeTextRoot = new GameObjectBinderWrapBool("activeTextRoot", bind);
		m_goMouseIcon = new GameObjectBinderWrapBool("go_mouseIcon", bind);
	}

	public override void Created()
	{
		base.Created();
		m_onClickType7Btn.Add = OnClick;
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void InitShow()
	{
	}

	public override void RefreshShow()
	{
		m_type7Text.Value = true;
		m_type7Mask.Value = false;
		m_goMouseIcon.Value = true;
		if (!(settingItem is SettingItem_ChangeKey settingItem_ChangeKey) || !SettingKeyMap.TryGet(settingItem_ChangeKey.settingType, out var info))
		{
			return;
		}
		string action = info.Action;
		int index = info.Index;
		InputAction action2 = InputManager.GetAction(action);
		if (action2 == null)
		{
			return;
		}
		action2.IsVector2();
		string keyDesc = InputManager.GetKeyDesc(action2, index);
		TDGuideIcon dataByKeyCode = TDBaseTable<TDGuideIconTable, TDGuideIcon, int>.GetInstance().GetDataByKeyCode(keyDesc);
		string keyDisplayName = InputManager.GetKeyDisplayName(action2, index);
		string text = null;
		if (dataByKeyCode == default(TDGuideIcon))
		{
			text = keyDisplayName;
			if (text.Length > 5)
			{
				text = text.Substring(0, 5);
			}
		}
		else
		{
			text = keyDisplayName;
		}
		m_activeArrow.Value = config.longpress == 1;
		if (dataByKeyCode.icon != null && dataByKeyCode.icon.Length != 0)
		{
			m_type7Icon.Value = true;
			m_activeTextRoot.Value = false;
			m_type7Sprite.Value = dataByKeyCode.icon[0];
			m_layout.padding.left = 15;
			m_layout.padding.right = 0;
			m_type7Name.Value = string.Empty;
		}
		else
		{
			m_type7Name.Value = text;
			m_type7Icon.Value = false;
			m_activeTextRoot.Value = true;
			m_layout.padding.left = 21;
			m_layout.padding.right = 21;
		}
	}

	public void OnClick()
	{
		if (settingItem is SettingItem_ChangeKey { settingType: var settingType })
		{
			TDOptionData data = TDBaseTable<TDOptionDataTable, TDOptionData, int>.GetData((int)settingType);
			bool flag = false;
			if (SettingKeyMap.TryGet(settingType, out var info))
			{
				InputAction action = InputManager.GetAction(info.Action);
				int index = info.Index;
				flag = TDKeyCodeTable.GetKeyCodeTD(InputManager.GetKeyEffectiveName(action, index)).canBeUsed == 1;
			}
			if ((data.allowChange == 1) & flag)
			{
				m_type7Mask.Value = true;
				m_type7Text.Value = false;
				m_goMouseIcon.Value = false;
				EventAdapter<ESetItemEvent>.GetInstance().DispatchEvent(ESetItemEvent.StartChangeKey, VarList.Get() < settingType);
			}
			else
			{
				WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("notice_keycode_not_support_change"));
			}
		}
	}
}
