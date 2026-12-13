using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WorldMapTimeItemUIController : UIControllerBase
{
	public Action<WorldMapTimeItemUIController> EventOnEnter;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./TextLight", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textLight;

	public ConfigDataWorldGroupInfo ConfGroupInfo { get; private set; }

	public bool IsSelect { get; private set; }

	public void ShowView(ConfigDataWorldGroupInfo _1, bool _1)
	{
		ConfGroupInfo = _1;
		IsSelect = _1;
		m_panelState.SetToUIStateExtra(_1 ? "Selected" : "Normal");
		m_text.text = _1.Name;
		m_textLight.text = _1.Name;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		Button component = m_panelState.GetComponent<Button>();
		if (component != null)
		{
			component.onClick.AddListener(OnClick);
		}
	}

	private void OnClick()
	{
		m_panelState.SetToUIStateExtra("Selecting");
		if (EventOnEnter != null)
		{
			EventOnEnter(this);
		}
	}
}
