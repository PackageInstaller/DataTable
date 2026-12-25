using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class SimpleRewardBoxUIController : UIControllerBase
{
	private int m_index;

	[AutoBind("./ItemBox", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	public event Action<int> EventOnButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Init(Action<int> p1)
	{
		EventOnButtonClick = null;
		EventOnButtonClick += p1;
		m_button.onClick.AddListener(OnButtonClick);
	}

	public void UpdateItem(int p1)
	{
		m_index = p1;
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_index);
		}
	}
}
