using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CampDiaryShowRewardUIController : UIControllerBase
{
	private GameObjectPool<CampDiaryShowRewardUIItemController> m_pool = new GameObjectPool<CampDiaryShowRewardUIItemController>();

	private List<ConfigDataPlayerCampLevelInfo> m_rewardNext = new List<ConfigDataPlayerCampLevelInfo>();

	private List<ConfigDataPlayerCampLevelInfo> m_rewardHad = new List<ConfigDataPlayerCampLevelInfo>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blackBGButton;

	[AutoBind("./Detail/DescScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Detail/DescScrollView/Viewport/Content/Part3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_part3;

	[AutoBind("./Detail/DescScrollView/Viewport/Content/Part3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_partDummy;

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
		m_stateCtrl.SetToUIStateExtra("Show");
		m_rewardNext.Clear();
		m_rewardHad.Clear();
		int num = m_playerContext.GamePlayer._0024wmD();
		Dictionary<int, ConfigDataPlayerCampLevelInfo> allConfigDataPlayerCampLevelInfo = ConfigDataLoader.Instance.GetAllConfigDataPlayerCampLevelInfo();
		int num2 = 0;
		foreach (KeyValuePair<int, ConfigDataPlayerCampLevelInfo> item in allConfigDataPlayerCampLevelInfo)
		{
			num2 = ((item.Value.ID > num2) ? item.Value.ID : num2);
		}
		foreach (KeyValuePair<int, ConfigDataPlayerCampLevelInfo> item2 in allConfigDataPlayerCampLevelInfo)
		{
			if (item2.Value.ID != num2)
			{
				if (num > item2.Value.ID)
				{
					m_rewardHad.Add(item2.Value);
				}
				else
				{
					m_rewardNext.Add(item2.Value);
				}
			}
		}
		foreach (ConfigDataPlayerCampLevelInfo item3 in m_rewardNext)
		{
			bool p = false;
			if (item3.Reward > 0)
			{
				m_pool.Allocate(out p).UpdateView(item3);
			}
		}
		foreach (ConfigDataPlayerCampLevelInfo item4 in m_rewardHad)
		{
			bool p2 = false;
			if (item4.Reward > 0)
			{
				m_pool.Allocate(out p2).UpdateView(item4);
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		m_pool.Setup(m_part3, m_content);
		m_part3.SetActiveSafely(p2: false);
	}
}
