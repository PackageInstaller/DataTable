using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeEventDetailCondPanelUICtrl : UIControllerBase
{
	private GameObjectPool<JianghuPracticeEventCondItemUICtrl> m_condPool = new GameObjectPool<JianghuPracticeEventCondItemUICtrl>();

	[AutoBind("./ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_condRoot;

	[AutoBind("./ListScrollView/Viewport/Content/EventItem", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_condItem;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_condPool.Setup(m_condItem.gameObject, m_condRoot);
		m_condItem.SetActiveSafely(_1: false);
	}

	public void UpdateView(ConfigDataCliqueChallengeEventInfo _1)
	{
		m_condPool.Deactive();
		foreach (int completeCond in _1.CompleteCondList)
		{
			JianghuPracticeEventCondItemUICtrl jianghuPracticeEventCondItemUICtrl = m_condPool.Allocate();
			ConfigDataCliqueChallengeEventCompleteInfo configDataCliqueChallengeEventCompleteInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeEventCompleteInfo(completeCond);
			jianghuPracticeEventCondItemUICtrl.UpdateView(configDataCliqueChallengeEventCompleteInfo, null);
		}
	}

	public void SwitchCondItemStatus(List<int> _1)
	{
		foreach (JianghuPracticeEventCondItemUICtrl item in m_condPool.GetList())
		{
			item.ChangeStatus(_1);
		}
	}
}
