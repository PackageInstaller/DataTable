using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuCompanionLevelTabItemUIController : UIControllerBase
{
	private int m_level;

	[AutoBind("./LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl;

	public event Action<int> EventOnButtonClick;

	public void Init(int p1)
	{
		m_level = p1;
		EventOnButtonClick = null;
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
	}

	public void RefreshItem(int p1)
	{
		m_selectStateCtrl.SetToUIStateExtra((p1 == m_level) ? "Select" : "Normal");
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_level);
		}
	}
}
