using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeEventCondItemUICtrl : UIControllerBase
{
	private ConfigDataCliqueChallengeEventCompleteInfo m_condCfg;

	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_switchState;

	[AutoBind("./ConditionsText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_conditionsText;

	public void UpdateView(ConfigDataCliqueChallengeEventCompleteInfo _1, List<int> _1)
	{
		m_condCfg = _1;
		ChangeStatus(_1);
		m_conditionsText.text = ConfigDataUtils._0024kGb(_1.DescStrKey);
	}

	public void ChangeStatus(List<int> _1)
	{
		if (_1 == null)
		{
			m_switchState.SetToUIStateExtra("Normal");
			return;
		}
		bool flag = Singleton<JianghuPracticeDataModel>.Instance.CanCondComplete(m_condCfg.ID, _1, out var _);
		m_switchState.SetToUIStateExtra(flag ? "Completed" : "Normal");
	}
}
