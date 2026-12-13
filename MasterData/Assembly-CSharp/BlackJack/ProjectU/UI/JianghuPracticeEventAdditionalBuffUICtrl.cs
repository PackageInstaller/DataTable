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

	public void UpdateView(ConfigDataCliqueChallengeEventInfo _1, List<int> _1)
	{
		JianghuPracticeDataModel instance = Singleton<JianghuPracticeDataModel>.Instance;
		if (_1 == null)
		{
			m_bonusRoot.SetActiveSafely(_1: false);
			return;
		}
		bool flag = instance.IsSSRSelectedInActors(_1);
		m_bonusRoot.SetActiveSafely(flag);
		m_switchState.SetToUIStateExtra(instance.CanEventHaveBonusForDisplay(_1.ID, _1, out var _) ? "Completed" : "Normal");
		m_condStarNum.text = instance.GetAllStarNumOfSSRinActors(_1).ToString();
		int eventLevelBonusBattleAssistIdForDisplay = instance.GetEventLevelBonusBattleAssistIdForDisplay(_1.ID, _1);
		if (eventLevelBonusBattleAssistIdForDisplay != 0)
		{
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(eventLevelBonusBattleAssistIdForDisplay);
			m_conditionsText.text = ConfigDataUtils._0024MGb(configDataBattleAssistInfo.AssistDescStrKey);
		}
	}
}
