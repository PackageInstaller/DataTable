using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class XiYouSingleResultUICtrl : UIControllerBase
{
	public Action<int> ActionOnCollect;

	private GameObjectPool<XiYouSingleResultItemUICtrl> m_itemCtrlPool = new GameObjectPool<XiYouSingleResultItemUICtrl>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./Root/AcceptButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_acceptButton;

	[AutoBind("./Root/SkipButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_skipButton;

	[AutoBind("./Root/Detail/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemParent;

	[AutoBind("./Root/Detail/ScrollView/Viewport/Content/Item1", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_itemPrefab;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrlPool.Setup(m_itemPrefab, m_itemParent);
	}

	public UIPlayingEffectInfo CreateUIPlayingEffectInfo(bool _1)
	{
		return new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close");
	}

	public void UpdateView(List<XiyouRewardEventInfo.RewardItem> _1)
	{
		m_itemCtrlPool.Deactive();
		int num = 0;
		foreach (XiyouRewardEventInfo.RewardItem item in _1)
		{
			XiYouSingleResultItemUICtrl xiYouSingleResultItemUICtrl = m_itemCtrlPool.Allocate(out var _2);
			if (_2)
			{
				xiYouSingleResultItemUICtrl.ActionOnCollect = ActionOnCollect;
			}
			xiYouSingleResultItemUICtrl.UpdateView(num, item);
			num++;
		}
	}

	public void UpdateViewByIndex(int _1)
	{
	}
}
