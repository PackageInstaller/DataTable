using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeEventDetailRightPanelUIController : UIControllerBase
{
	private JianghuPracticeEventDetailCondPanelUICtrl m_detailCondCtrl;

	private JianghuPracticeEventAdditionalBuffUICtrl m_additionalBuff;

	private ConfigDataCliqueChallengeEventInfo m_eventCfg;

	[AutoBind("./UpGroup/ConditionDescGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_switchState;

	[AutoBind("./UpGroup/ConditionDescGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_titleText;

	[AutoBind("./UpGroup/ConditionDescGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_effectDescText;

	[AutoBind("./UpGroup/DescText0", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_eventDescText;

	[AutoBind("./UpGroup/EventItem1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_additionalBuffItem;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_debuffTitle;

	[AutoBind("./TitleText1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_buffAndSpecialTitle;

	[AutoBind("./ListPanel/MissionGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_missionGroup;

	[AutoBind("./ListPanel/MissionGroup/CompletedTag", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_completedTag;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_detailCondCtrl = GameObjectUtility.AddControllerToGameObject<JianghuPracticeEventDetailCondPanelUICtrl>(m_missionGroup);
		m_additionalBuff = GameObjectUtility.AddControllerToGameObject<JianghuPracticeEventAdditionalBuffUICtrl>(m_additionalBuffItem);
	}

	public void UpdateView(ConfigDataCliqueChallengeEventInfo _1)
	{
		m_eventCfg = _1;
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(m_eventCfg.BattleAssistId);
		m_eventDescText.text = ConfigDataUtils._0024kGb(m_eventCfg.DescStrKey);
		m_effectDescText.text = ConfigDataUtils._0024kGb(configDataBattleAssistInfo.AssistDescStrKey);
		m_titleText.text = ConfigDataUtils._0024kGb(m_eventCfg.NameStrKey);
		SwitchEventState(m_eventCfg.CliqueEventType);
		m_detailCondCtrl.UpdateView(_1);
		m_additionalBuff.UpdateView(_1, null);
		m_completedTag.SetActiveSafely(_1: false);
	}

	public void SwitchCondStatus(List<int> _1)
	{
		m_detailCondCtrl.SwitchCondItemStatus(_1);
		m_additionalBuff.UpdateView(m_eventCfg, _1);
		bool flag = Singleton<JianghuPracticeDataModel>.Instance.CanEventComplete(m_eventCfg.ID, _1, out var _);
		m_completedTag.SetActiveSafely(flag);
	}

	private void SwitchEventState(CliqueChallengeEventType _1)
	{
		m_debuffTitle.SetActiveSafely(_1: false);
		m_buffAndSpecialTitle.SetActiveSafely(_1: false);
		switch (_1)
		{
		case CliqueChallengeEventType.CliqueChallengeEventType_Buff:
			m_switchState.SetToUIStateExtra("Buff");
			m_buffAndSpecialTitle.SetActiveSafely(_1: true);
			break;
		case CliqueChallengeEventType.CliqueChallengeEventType_Debuff:
			m_switchState.SetToUIStateExtra("DeBuff");
			m_debuffTitle.SetActiveSafely(_1: true);
			break;
		case CliqueChallengeEventType.CliqueChallengeEventType_Special:
			m_switchState.SetToUIStateExtra("SPBuff");
			m_buffAndSpecialTitle.SetActiveSafely(_1: true);
			break;
		}
	}
}
