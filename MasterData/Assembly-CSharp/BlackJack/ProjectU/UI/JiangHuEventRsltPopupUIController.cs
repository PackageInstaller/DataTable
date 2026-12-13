using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class JiangHuEventRsltPopupUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_state;

	[AutoBind("./CompleteGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_completeGroup;

	[AutoBind("./FailureGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_failureGroup;

	[AutoBind("./FailureGroup/Buff", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_failedBuff;

	[AutoBind("./FailureGroup/DeBuff", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_failedDeBuff;

	[AutoBind("./CompleteGroup/Buff", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_achievedBuff;

	[AutoBind("./CompleteGroup/DeBuff", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_achievedDeBuff;

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_state, _1 ? "Complete" : "Failure", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void SwitchState(bool _1, CliqueChallengeEventType _1)
	{
		switch (_1)
		{
		case CliqueChallengeEventType.CliqueChallengeEventType_Buff:
		case CliqueChallengeEventType.CliqueChallengeEventType_Special:
			if (_1)
			{
				m_completeGroup.SetToUIStateExtra("Buff");
			}
			else
			{
				m_failureGroup.SetToUIStateExtra("Buff");
			}
			break;
		case CliqueChallengeEventType.CliqueChallengeEventType_Debuff:
			if (_1)
			{
				m_completeGroup.SetToUIStateExtra("Debuff");
			}
			else
			{
				m_failureGroup.SetToUIStateExtra("Debuff");
			}
			break;
		}
	}
}
