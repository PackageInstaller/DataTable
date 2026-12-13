using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class GuildBattleTeamSelectItemUIController : UIControllerBase
{
	private int m_index;

	private bool m_isLock;

	private bool m_isCoolDown;

	private GuildExpeditionTeamInfo m_teamInfo;

	private const string m_selectState = "Select";

	private const string m_unSelectState = "Unselect";

	private const string m_lockState = "Lock";

	private const string m_coolDownState = "CoolDown";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	public event Action<int> EventOnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_button", OnSelectButtonClick);
	}

	public void UpdateItem(int _1, int _1, GuildExpeditionTeamInfo _1, int _1)
	{
		m_teamInfo = _1;
		m_index = _1;
		bool flag = _1 == _1;
		m_isLock = _1 >= _1;
		m_isCoolDown = m_teamInfo != null && m_teamInfo.ColdState;
		CommonUIStateController stateCtrl = m_stateCtrl;
		string text;
		if (m_isLock)
		{
			text = "Lock";
		}
		else if (m_isCoolDown)
		{
			text = "CoolDown";
		}
		else
		{
			text = (flag ? "Select" : "Unselect");
		}
		stateCtrl.SetToUIStateExtra(text);
	}

	private void OnSelectButtonClick(UIControllerBase _1)
	{
		if (!m_isLock && EventOnClick != null)
		{
			EventOnClick(m_index);
		}
	}
}
