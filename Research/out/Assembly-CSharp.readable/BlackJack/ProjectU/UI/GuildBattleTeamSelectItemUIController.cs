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

	public void UpdateItem(int p1, int p2, GuildExpeditionTeamInfo p3, int p4)
	{
		m_teamInfo = p3;
		m_index = p2;
		bool flag = p1 == p2;
		m_isLock = p2 >= p4;
		m_isCoolDown = m_teamInfo != null && m_teamInfo.ColdState;
		CommonUIStateController stateCtrl = m_stateCtrl;
		string p5;
		if (m_isLock)
		{
			p5 = "Lock";
		}
		else if (m_isCoolDown)
		{
			p5 = "CoolDown";
		}
		else
		{
			p5 = (flag ? "Select" : "Unselect");
		}
		stateCtrl.SetToUIStateExtra(p5);
	}

	private void OnSelectButtonClick(UIControllerBase p1)
	{
		if (!m_isLock && EventOnClick != null)
		{
			EventOnClick(m_index);
		}
	}
}
