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

	public void Init(Action<int> _1)
	{
		m_eventOnClick = _1;
	}

	public void UpdateEntry(ConfigDataSixXuanXuEntryInfo _1, string _1)
	{
		m_entryId = _1?.ID ?? 0;
		m_titleText.SetTextSafely(_1);
		m_selectedTitleText.SetTextSafely(_1);
	}

	public void SetSelected(bool _1)
	{
		m_toggle.isOn = _1;
		m_toggle.SetIsOn(m_toggle.isOn);
	}

	private void OnToggleUserValueChanged(bool _1)
	{
		if (_1 && m_eventOnClick != null)
		{
			m_eventOnClick(m_entryId);
		}
	}
}
