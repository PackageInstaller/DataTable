using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class UnRealSea3DBLZCNewsUIController : UIControllerBase
{
	public Action<ConfigDataUnrealSeaAnniversaryNewsInfo> EventOnGetItemReward;

	private GameObjectPool<UnRealSea3DBLZCNewsItemUIController> m_newsItemPool = new GameObjectPool<UnRealSea3DBLZCNewsItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_panelTrans;

	[AutoBind("./Root/Prefab/PartRoot1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_panelItem;

	[AutoBind("./Root/Prefab", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_prefabParent;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_newsItemPool.Setup(m_panelItem, m_panelTrans);
	}

	public UIProcess GetShowUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, "Show", _1: false, _1));
	}

	public UIProcess GetCloseUIProcess(bool _1 = false)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, "Close", _1));
	}

	public void UpdateInfo(int _1, List<ConfigDataUnrealSeaAnniversaryNewsInfo> _1)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			ConfigDataUnrealSeaAnniversaryNewsInfo configDataUnrealSeaAnniversaryNewsInfo = _1.get_Item(i);
			UnRealSea3DBLZCNewsItemUIController unRealSea3DBLZCNewsItemUIController = m_newsItemPool.Refresh(i, out var _2);
			if (_2)
			{
				unRealSea3DBLZCNewsItemUIController.EventOnGetRewardItem = OnGetItemReward;
			}
			unRealSea3DBLZCNewsItemUIController.UpdateInfo(_1, configDataUnrealSeaAnniversaryNewsInfo);
		}
		m_newsItemPool.DeactiveFrom(_1.Count);
	}

	private void OnGetItemReward(ConfigDataUnrealSeaAnniversaryNewsInfo _1)
	{
		if (EventOnGetItemReward != null)
		{
			EventOnGetItemReward(_1);
		}
	}
}
