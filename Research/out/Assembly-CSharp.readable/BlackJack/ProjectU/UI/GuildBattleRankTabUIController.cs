using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleRankTabUIController : UIControllerBase
{
	private int m_param;

	private bool m_preIsOn;

	[AutoBind("./ArenaButton", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_toggle;

	[AutoBind("./Group/ToggleItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_subItemRoot;

	[AutoBind("./Group/Image (1)", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_subItemBg;

	[AutoBind("./ArenaButton/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_toggleSelectedNameText;

	[AutoBind("./ArenaButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_toggleNameText;

	[AutoBind("./Group", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_group;

	public event Action<int> EventOnToggleClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_preIsOn = m_toggle.isOn;
	}

	public void InitToggle()
	{
		m_toggle.onValueChanged.RemoveAllListeners();
		m_toggle.onValueChanged.AddListener(OnToggleSelect);
		m_toggle.OnClickBefore = OnToggleClick;
		m_preIsOn = m_toggle.isOn;
	}

	public void RefreshToggle(bool p1)
	{
		m_preIsOn = p1;
		m_toggle.SetIsOn(p1);
		m_toggle.isOn = p1;
	}

	public void UpdateItem(string p1, int p2 = 0)
	{
		m_param = p2;
		m_toggleNameText.text = p1;
		m_toggleSelectedNameText.text = p1;
		m_subItemRoot.SetActive(value: false);
		m_subItemBg.SetActive(value: false);
	}

	private void OnToggleSelect(bool p1)
	{
		if (m_preIsOn != p1)
		{
			m_preIsOn = p1;
			m_toggle.SetIsOn(p1);
		}
		if (!p1)
		{
			m_group.SetActiveSafely(p2: false);
		}
	}

	private bool OnToggleClick()
	{
		m_group.SetActiveSafely(!m_group.activeSelf);
		if (EventOnToggleClick != null)
		{
			EventOnToggleClick(m_param);
		}
		return true;
	}
}
