using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WuDaoCupChallengeAchievementItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clickButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	public event Action EventOnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_clickButton.OnClick.RemoveListener(OnButtonClick);
		m_clickButton.OnClick.AddListener(OnButtonClick);
	}

	public void UpdateItem(string _1, bool _1)
	{
		m_descText.SetTextSafely(_1);
		if (m_stateCtrl != null)
		{
			m_stateCtrl.SetToUIStateExtra(_1 ? "Normal" : "Gray");
		}
	}

	private void OnButtonClick()
	{
		if (EventOnClick != null)
		{
			EventOnClick();
		}
	}
}
