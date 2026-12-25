using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultAchievementItemUIController : UIControllerBase
{
	public Action actionOnAnimEnd;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_stateCtrl;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_descText;

	public void SetState(bool p1, bool p2)
	{
		if (p2)
		{
			m_stateCtrl.SetToUIStateExtra(p1 ? "Complete" : "Unfinished", p2: true, p3: false);
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra(p1 ? "Complete" : "Unfinished", p2: false, p3: false, OnStateChangeEnd);
		}
	}

	private void OnStateChangeEnd(bool p1)
	{
		if (actionOnAnimEnd != null)
		{
			actionOnAnimEnd();
		}
	}

	public void SetDescText(string p1)
	{
		m_descText.text = p1;
	}
}
