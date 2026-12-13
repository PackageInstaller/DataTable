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

	public void Init(Action<int> _1)
	{
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
		EventOnValueChange = null;
		EventOnValueChange += _1;
	}

	public void UpdateToggle(int _1, int _1, string _1)
	{
		m_index = _1;
		m_levelId = _1;
		m_levelNameText.SetTextSafely(_1);
		m_lightLevelNameText.SetTextSafely(_1);
	}

	public void RefreshToggle(int _1)
	{
		m_stateCtrl.SetToUIStateExtra((m_index == _1) ? "Select" : "Unselect");
	}

	private void OnButtonClick()
	{
		if (EventOnValueChange != null)
		{
			EventOnValueChange(m_index);
		}
	}
}
