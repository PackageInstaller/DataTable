using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleSimpleTabUIController : UIControllerBase
{
	private int m_index;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	private event Action<int> EventOnButtonClick;

	public void Init(int _1, Action<int> _1)
	{
		m_index = _1;
		EventOnButtonClick = null;
		EventOnButtonClick += _1;
		m_button.AddClickListener(OnButtonClick);
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_index);
		}
	}
}
