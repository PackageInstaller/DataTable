using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeEventAdditionalBuffUICtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_bonusRoot;

	[AutoBind("./BGImages/SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_switchState;

	[AutoBind("./BGImages/StarTagGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_condStarNum;

	[AutoBind("./ConditionsText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_conditionsText;

	public void UpdateView(ConfigDataCliqueChallengeEventInfo p1, List<int> p2)
	{
		JianghuPracticeDataModel instance = Singleton<JianghuPracticeDataModel>.Instance;
		if (p2 == null)
		{
			m_bonusRoot.SetActiveSafely(p2: false);
			return;
		}
		bool p3 = instance.IsSSRSelectedInActors(p2);
		m_bonusRoot.SetActiveSafely(p3);
		m_switchState.SetToUIStateExtra(instance.CanEventHaveBonusForDisplay(p1.ID, p2, out var _) ? "Completed" : "Normal");
		m_condStarNum.text = instance.GetAllStarNumOfSSRinActors(p2).ToString();
		int eventLevelBonusBattleAssistIdForDisplay = instance.GetEventLevelBonusBattleAssistIdForDisplay(p1.ID, p2);
		if (eventLevelBonusBattleAssistIdForDisplay != 0)
		{
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(eventLevelBonusBattleAssistIdForDisplay);
			m_conditionsText.text = ConfigDataUtils._0024Shb(configDataBattleAssistInfo.AssistDescStrKey);
		}
	}
}
