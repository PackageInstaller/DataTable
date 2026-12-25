using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleRankLevelToggleCtrl : UIControllerBase
{
	private int m_index;

	private int m_levelId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./TextItem", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_levelNameText;

	[AutoBind("./TextItemSelacted", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_lightLevelNameText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	private event Action<int> EventOnValueChange;

	public void Init(Action<int> p1)
	{
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
		EventOnValueChange = null;
		EventOnValueChange += p1;
	}

	public void UpdateToggle(int p1, int p2, string p3)
	{
		m_index = p1;
		m_levelId = p2;
		m_levelNameText.SetTextSafely(p3);
		m_lightLevelNameText.SetTextSafely(p3);
	}

	public void RefreshToggle(int p1)
	{
		m_stateCtrl.SetToUIStateExtra((m_index == p1) ? "Select" : "Unselect");
	}

	private void OnButtonClick()
	{
		if (EventOnValueChange != null)
		{
			EventOnValueChange(m_index);
		}
	}
}
