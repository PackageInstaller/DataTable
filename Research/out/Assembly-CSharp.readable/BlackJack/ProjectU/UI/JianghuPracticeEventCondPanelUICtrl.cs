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
		m_condItem.SetActiveSafely(p2: false);
	}

	public void RefreshState(string p1)
	{
		m_state = gameObject.GetComponent<CommonUIStateController>();
		m_state.SetToUIStateExtra(p1);
	}

	public void UpdateView(ConfigDataCliqueChallengeEventInfo p1, JianghuPracticeDataModel p2, List<CliqueChallengeEventInfo> p3)
	{
		m_eventCfg = p1;
		CliqueChallengeEventInfo cliqueChallengeEventInfo = null;
		foreach (CliqueChallengeEventInfo item in p3)
		{
			if (item.LevelId == p1.ID)
			{
				cliqueChallengeEventInfo = item;
			}
		}
		if (cliqueChallengeEventInfo == null)
		{
			return;
		}
		m_condPool.Deactive();
		foreach (int completeCond in p1.CompleteCondList)
		{
			JianghuPracticeEventCondItemUICtrl jianghuPracticeEventCondItemUICtrl = m_condPool.Allocate();
			ConfigDataCliqueChallengeEventCompleteInfo configDataCliqueChallengeEventCompleteInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeEventCompleteInfo(completeCond);
			jianghuPracticeEventCondItemUICtrl.UpdateView(configDataCliqueChallengeEventCompleteInfo, cliqueChallengeEventInfo.CharIds);
		}
		m_additionalBuff.UpdateView(p1, cliqueChallengeEventInfo.CharIds);
	}

	public void SwitchCondItemStatus(List<int> p1)
	{
		foreach (JianghuPracticeEventCondItemUICtrl item in m_condPool.GetList())
		{
			item.ChangeStatus(p1);
		}
		m_additionalBuff.UpdateView(m_eventCfg, p1);
	}
}
