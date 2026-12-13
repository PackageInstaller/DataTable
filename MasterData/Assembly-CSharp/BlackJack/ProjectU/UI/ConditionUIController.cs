using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ConditionUIController : UIControllerBase
{
	[AutoBind("./ConditionItem1", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_conditionRoot1;

	[AutoBind("./ConditionItem1/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_condition1;

	[AutoBind("./ConditionItem2", AutoBindAttribute.InitState.NotInit, true)]
	protected GameObject m_conditionRoot2;

	[AutoBind("./ConditionItem2/Text", AutoBindAttribute.InitState.NotInit, true)]
	protected Text m_condition2;

	[AutoBind("./ConditionItem3", AutoBindAttribute.InitState.NotInit, true)]
	protected GameObject m_conditionRoot3;

	[AutoBind("./ConditionItem3/Text", AutoBindAttribute.InitState.NotInit, true)]
	protected Text m_condition3;

	public void UpdateView(string _1)
	{
		SetCondition(_1.Split('/'));
	}

	private void SetCondition(IList<string> _1)
	{
		m_conditionRoot1.SetActiveSafely(_1: false);
		m_conditionRoot2.SetActiveSafely(_1: false);
		m_conditionRoot3.SetActiveSafely(_1: false);
		if (_1.Count > 0)
		{
			m_conditionRoot1.SetActiveSafely(_1: true);
			m_condition1.text = _1.get_Item(0);
		}
		if (_1.Count > 1)
		{
			m_conditionRoot2.SetActiveSafely(_1: true);
			m_condition2.text = _1.get_Item(1);
		}
		if (_1.Count > 2)
		{
			m_conditionRoot3.SetActiveSafely(_1: true);
			m_condition3.text = _1.get_Item(2);
		}
	}
}
