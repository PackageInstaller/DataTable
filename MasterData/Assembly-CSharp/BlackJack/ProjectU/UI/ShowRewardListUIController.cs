using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class ShowRewardListUIController : UIControllerBase
{
	private GameObjectPool<ShowRewardListUIItemController> m_itemPool = new GameObjectPool<ShowRewardListUIItemController>();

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

	public event Action EventOnCloseCb;

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateReward(List<ShowRewardListInfo> _1)
	{
		if (_1 == null)
		{
			Debug.LogError("in ShowRewardUIController, UpdateReward error!");
		}
		else
		{
			ShowList(_1);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Setup(m_part3, m_content);
		m_part3.SetActiveSafely(_1: false);
	}

	private void ShowList(List<ShowRewardListInfo> _1)
	{
		foreach (ShowRewardListInfo item in _1)
		{
			bool _2 = false;
			m_itemPool.Allocate(out _2).UpdateView(item);
		}
	}
}
