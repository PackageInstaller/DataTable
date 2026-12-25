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

	public void ShowView(ConfigDataWorldGroupInfo p1, bool p2)
	{
		ConfGroupInfo = p1;
		IsSelect = p2;
		m_panelState.SetToUIStateExtra(p2 ? "Selected" : "Normal");
		m_text.text = p1.Name;
		m_textLight.text = p1.Name;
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
