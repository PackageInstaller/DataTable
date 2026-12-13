using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeEventCondPanelUICtrl : UIControllerBase
{
	private JianghuPracticeEventAdditionalBuffUICtrl m_additionalBuff;

	private GameObjectPool<JianghuPracticeEventCondItemUICtrl> m_condPool = new GameObjectPool<JianghuPracticeEventCondItemUICtrl>();

	private ConfigDataCliqueChallengeEventInfo m_eventCfg;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_state;

	[AutoBind("./MissionGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_condRoot;

	[AutoBind("./MissionGroup/EventItem", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_condItem;

	[AutoBind("./MissionGroup/EventItem1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_additionalBuffItem;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_additionalBuff = GameObjectUtility.AddControllerToGameObject<JianghuPracticeEventAdditionalBuffUICtrl>(m_additionalBuffItem);
		m_condPool.Setup(m_condItem.gameObject, m_condRoot);
		m_condItem.SetActiveSafely(_1: false);
	}

	public void RefreshState(string _1)
	{
		m_state = gameObject.GetComponent<CommonUIStateController>();
		m_state.SetToUIStateExtra(_1);
	}

	public void UpdateView(ConfigDataCliqueChallengeEventInfo _1, JianghuPracticeDataModel _1, List<CliqueChallengeEventInfo> _1)
	{
		m_eventCfg = _1;
		CliqueChallengeEventInfo cliqueChallengeEventInfo = null;
		foreach (CliqueChallengeEventInfo item in _1)
		{
			if (item.LevelId == _1.ID)
			{
				cliqueChallengeEventInfo = item;
			}
		}
		if (cliqueChallengeEventInfo == null)
		{
			return;
		}
		m_condPool.Deactive();
		foreach (int completeCond in _1.CompleteCondList)
		{
			JianghuPracticeEventCondItemUICtrl jianghuPracticeEventCondItemUICtrl = m_condPool.Allocate();
			ConfigDataCliqueChallengeEventCompleteInfo configDataCliqueChallengeEventCompleteInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeEventCompleteInfo(completeCond);
			jianghuPracticeEventCondItemUICtrl.UpdateView(configDataCliqueChallengeEventCompleteInfo, cliqueChallengeEventInfo.CharIds);
		}
		m_additionalBuff.UpdateView(_1, cliqueChallengeEventInfo.CharIds);
	}

	public void SwitchCondItemStatus(List<int> _1)
	{
		foreach (JianghuPracticeEventCondItemUICtrl item in m_condPool.GetList())
		{
			item.ChangeStatus(_1);
		}
		m_additionalBuff.UpdateView(m_eventCfg, _1);
	}
}
