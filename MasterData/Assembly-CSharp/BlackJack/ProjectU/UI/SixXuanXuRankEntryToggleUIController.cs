using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuRankEntryToggleUIController : UIControllerBase
{
	private Action<int> m_eventOnClick;

	private int m_entryId;

	[AutoBind("./Button", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_toggle;

	[AutoBind("./Button/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Button/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_selectedTitleText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_toggle.EventOnUserValueChanged += OnToggleUserValueChanged;
	}

	public override void Clear()
	{
		m_toggle.EventOnUserValueChanged -= OnToggleUserValueChanged;
		m_eventOnClick = null;
		base.Clear();
	}

	public void Init(Action<int> p1)
	{
		m_eventOnClick = p1;
	}

	public void UpdateEntry(ConfigDataSixXuanXuEntryInfo p1, string p2)
	{
		m_entryId = p1?.ID ?? 0;
		m_titleText.SetTextSafely(p2);
		m_selectedTitleText.SetTextSafely(p2);
	}

	public void SetSelected(bool p1)
	{
		m_toggle.isOn = p1;
		m_toggle.SetIsOn(m_toggle.isOn);
	}

	private void OnToggleUserValueChanged(bool p1)
	{
		if (p1 && m_eventOnClick != null)
		{
			m_eventOnClick(m_entryId);
		}
	}
}
