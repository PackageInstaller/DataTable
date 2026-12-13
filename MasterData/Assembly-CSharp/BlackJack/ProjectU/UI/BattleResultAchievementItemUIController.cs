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

	public void SetState(bool _1, bool _1)
	{
		if (_1)
		{
			m_stateCtrl.SetToUIStateExtra(_1 ? "Complete" : "Unfinished", true, false);
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra(_1 ? "Complete" : "Unfinished", _1: false, _1: false, OnStateChangeEnd);
		}
	}

	private void OnStateChangeEnd(bool _1)
	{
		if (actionOnAnimEnd != null)
		{
			actionOnAnimEnd();
		}
	}

	public void SetDescText(string _1)
	{
		m_descText.text = _1;
	}
}
