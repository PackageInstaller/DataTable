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

	public void UpdateView(string p1)
	{
		SetCondition(p1.Split('/'));
	}

	private void SetCondition(IList<string> p1)
	{
		m_conditionRoot1.SetActiveSafely(p2: false);
		m_conditionRoot2.SetActiveSafely(p2: false);
		m_conditionRoot3.SetActiveSafely(p2: false);
		if (p1.Count > 0)
		{
			m_conditionRoot1.SetActiveSafely(p2: true);
			m_condition1.text = p1.get_Item(0);
		}
		if (p1.Count > 1)
		{
			m_conditionRoot2.SetActiveSafely(p2: true);
			m_condition2.text = p1.get_Item(1);
		}
		if (p1.Count > 2)
		{
			m_conditionRoot3.SetActiveSafely(p2: true);
			m_condition3.text = p1.get_Item(2);
		}
	}
}
