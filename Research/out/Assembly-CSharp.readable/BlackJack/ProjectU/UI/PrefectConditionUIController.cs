using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PrefectConditionUIController : UIControllerBase
{
	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainUIState;

	[AutoBind("./Condition1/DescGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_condition1;

	[AutoBind("./Condition2", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_conditionRoot2;

	[AutoBind("./Condition2/DescGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_condition2;

	[AutoBind("./Condition3", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_conditionRoot3;

	[AutoBind("./Condition3/DescGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_condition3;

	public void UpdateView(ConfigDataBattleSceneInfo p1)
	{
		if (!p1.IsNeedStarStat)
		{
			m_mainUIState.SetToUIStateExtra("None");
			return;
		}
		m_mainUIState.SetToUIStateExtra("Normal", p2: true);
		string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_StageClear);
		m_condition1.text = text;
		if (p1.StarTurnMax > 0)
		{
			m_condition2.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_StarTurnMax), p1.StarTurnMax);
		}
		if (p1.StarDeadMax >= 0)
		{
			m_condition3.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_StarDeadMax), p1.StarDeadMax);
		}
		m_conditionRoot2.SetActiveSafely(p1.StarTurnMax > 0);
		m_conditionRoot3.SetActiveSafely(p1.StarDeadMax >= 0);
	}
}
