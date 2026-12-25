using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class NewBossChallengeSweepUIController : UIControllerBase
{
	private GameObjectPool<NewBossChallengeSweepItemUIController> m_itemPool = new GameObjectPool<NewBossChallengeSweepItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bGBlackImage;

	[AutoBind("./Detail/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Detail/ScrollView/Viewport/Content/PartRoot1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item1;

	[AutoBind("./Detail/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action EventOnBack;

	public event Action<BossChallengeExLevelInfo> EventOnEnter;

	public event Action<GameObject, BossChallengeExLevelInfo> EventOnBless;

	public event Action<BossChallengeExLevelInfo> EventOnSweepCb;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(BossChallengeExEntryInfo p1)
	{
		List<BossChallengeExLevelInfo> list = new List<BossChallengeExLevelInfo>();
		m_itemPool.Deactive();
		foreach (KeyValuePair<int, BossChallengeExLevelInfo> levelInfo in p1.LevelInfos)
		{
			BossChallengeExLevelInfo value = levelInfo.Value;
			if (value.ConfExLevelInfo.LoopStage)
			{
				list.Add(value);
			}
		}
		int num = 0;
		foreach (BossChallengeExLevelInfo item in list)
		{
			if (item.Id > num && item.State != BossChallengeExLevelSate.New)
			{
				num = item.Id;
			}
		}
		foreach (BossChallengeExLevelInfo item2 in list)
		{
			bool p2 = false;
			NewBossChallengeSweepItemUIController newBossChallengeSweepItemUIController = m_itemPool.Allocate(out p2);
			newBossChallengeSweepItemUIController.ShowItem(item2, num);
			if (p2)
			{
				newBossChallengeSweepItemUIController.EventOnItem += OnItemCb;
				newBossChallengeSweepItemUIController.EventOnSweepCb += OnEventSweepCb;
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bGBlackImage.onClick.AddListener(OnBackCb);
		m_itemPool.Setup(m_item1, m_content);
		m_item1.SetActiveSafely(p2: false);
	}

	private void OnBackCb()
	{
		if (EventOnBack != null)
		{
			EventOnBack();
		}
	}

	private void OnItemCb(BossChallengeExLevelInfo p1)
	{
		if (EventOnEnter != null)
		{
			EventOnEnter(p1);
		}
	}

	private void OnEventSweepCb(BossChallengeExLevelInfo p1)
	{
		if (EventOnSweepCb != null)
		{
			EventOnSweepCb(p1);
		}
	}
}
