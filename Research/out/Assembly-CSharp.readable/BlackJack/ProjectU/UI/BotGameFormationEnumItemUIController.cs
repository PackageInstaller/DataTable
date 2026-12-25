using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameFormationEnumItemUIController : UIControllerBase
{
	private int m_enumType;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateController;

	public event Action<int> EventOnItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_button", OnButtonClick);
	}

	public void Init(int p1)
	{
		m_enumType = p1;
	}

	public void UpdateItem(int p1)
	{
		m_stateController.SetToUIStateExtra((p1 == m_enumType) ? "Selected" : "Normal");
	}

	private void OnButtonClick(UIControllerBase p1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(m_enumType);
		}
	}
}
