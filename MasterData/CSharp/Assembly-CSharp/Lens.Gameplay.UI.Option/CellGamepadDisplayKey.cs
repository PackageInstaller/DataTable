using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.UI.Option;

public class CellGamepadDisplayKey : UIModule
{
	protected const string IMG_KEY1 = "img_key1";

	protected const string IMG_KEY2 = "img_key2";

	protected const string ACTIVE_TXT_CONNECT = "active_txt_connect";

	protected const string ACTIVE_KEY2 = "active_key2";

	protected const string TXT_ACTION = "txt_action";

	protected LImageBinderWrap<string> m_imgKey1;

	protected LImageBinderWrap<string> m_imgKey2;

	protected GameObjectBinderWrapBool m_activeTxtConnect;

	protected GameObjectBinderWrapBool m_activeKey2;

	protected LTextMeshProUGUIBinderWrap<string> m_txtAction;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgKey1 = new LImageBinderWrap<string>("img_key1", bind);
		m_imgKey2 = new LImageBinderWrap<string>("img_key2", bind);
		m_activeTxtConnect = new GameObjectBinderWrapBool("active_txt_connect", bind);
		m_activeKey2 = new GameObjectBinderWrapBool("active_key2", bind);
		m_txtAction = new LTextMeshProUGUIBinderWrap<string>("txt_action", bind);
	}

	public override void Created()
	{
	}

	public void SetData(string actionName, string desc, string spKeyImg1 = null, string spKeyImg2 = null)
	{
		List<InputBinding> bindingsForCurrentScheme = InputManager.GetBindingsForCurrentScheme(InputManager.GetAction(actionName));
		InputBinding.DisplayStringOptions displayStringOptions = InputBinding.DisplayStringOptions.DontIncludeInteractions;
		string key = ((string.IsNullOrEmpty(spKeyImg1) && bindingsForCurrentScheme.Count > 0) ? bindingsForCurrentScheme.get_Item(0).ToDisplayString(displayStringOptions, Gamepad.current) : spKeyImg1);
		m_imgKey1.Value = InputManager.GetKeyImagePath(key);
		string text = ((string.IsNullOrEmpty(spKeyImg2) && bindingsForCurrentScheme.Count > 1) ? bindingsForCurrentScheme.get_Item(1).ToDisplayString(displayStringOptions, Gamepad.current) : spKeyImg2);
		if (!string.IsNullOrEmpty(text))
		{
			m_activeKey2.Value = true;
			m_activeTxtConnect.Value = true;
			m_imgKey2.Value = InputManager.GetKeyImagePath(text);
		}
		else
		{
			m_activeKey2.Value = false;
			m_activeTxtConnect.Value = false;
			m_imgKey2.Value = null;
		}
		m_txtAction.Value = desc;
	}
}
