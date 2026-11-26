using System;
using Azur.Gameplay.UI;
using Lens.Gameplay.Setting;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Option;

public class CellSetMultiItem : UIModule
{
	private const string TEXT = "text";

	private const string TEXT_B = "textB";

	private const string BG_B = "bgB";

	private const string ON_CLICK = "onClick";

	private LTextMeshProUGUIBinderWrap<string> m_text;

	private LTextMeshProUGUIBinderWrap<string> m_textB;

	private GameObjectBinderWrapBool m_bgB;

	private LButtonBinderWrap<UnityAction> m_onClick;

	private SettingUIOption data;

	private Action<int> onClick;

	public override void BindComponent()
	{
		base.BindComponent();
		m_text = new LTextMeshProUGUIBinderWrap<string>("text", bind);
		m_textB = new LTextMeshProUGUIBinderWrap<string>("textB", bind);
		m_bgB = new GameObjectBinderWrapBool("bgB", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
	}

	public override void Created()
	{
		m_onClick.Add = OnClick;
	}

	public void InitData(SettingUIOption option, Action<int> clickCallback)
	{
		data = option;
		string value = ((option.lang != null) ? option.lang.value : option.name);
		m_text.Value = value;
		m_textB.Value = value;
		onClick = clickCallback;
	}

	public void SetSelect(int cur)
	{
		m_bgB.Value = data.index == cur;
	}

	private void OnClick()
	{
		onClick?.Invoke(data.index);
	}
}
