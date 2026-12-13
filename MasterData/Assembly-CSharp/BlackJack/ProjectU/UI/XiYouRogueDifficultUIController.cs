using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueDifficultUIController : UIControllerBase
{
	private GameObjectPool<XiYouRogueDifficultItemUIController> m_pool;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Root/Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scroll;

	[AutoBind("./Root/Detail/ScrollView/Viewport/Content/Item1", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_prefab;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_pool = new GameObjectPool<XiYouRogueDifficultItemUIController>();
		m_pool.Setup(m_prefab.gameObject, m_scroll.content.gameObject);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanelInfo(bool _1, bool _1)
	{
		int localGameDifficult = XiYouRogueEnterUIUtil.GetLocalGameDifficult();
		Dictionary<int, ConfigDataXiyouDifficultyEffectInfo> allConfigDataXiyouDifficultyEffectInfo = ConfigDataLoader.Instance.GetAllConfigDataXiyouDifficultyEffectInfo();
		m_pool.Deactive();
		foreach (KeyValuePair<int, ConfigDataXiyouDifficultyEffectInfo> item in allConfigDataXiyouDifficultyEffectInfo)
		{
			XiYouRogueDifficultItemUIController xiYouRogueDifficultItemUIController = m_pool.Allocate(out var _2);
			if (_2)
			{
				xiYouRogueDifficultItemUIController.OnSelectEventCallBack = (Action<int>)Delegate.Combine(xiYouRogueDifficultItemUIController.OnSelectEventCallBack, new Action<int>(OnDifficultItemClick));
			}
			xiYouRogueDifficultItemUIController.UpdatePanelInfo(item.Value, _1);
			xiYouRogueDifficultItemUIController.UpdateSelectState(localGameDifficult);
		}
	}

	private void OnDifficultItemClick(int _1)
	{
		if (_1 <= XiYouRogueEnterUIUtil.MaxUnlockDifficultID)
		{
			XiYouRogueEnterUIUtil.SetLocalGameDifficult(_1);
			List<XiYouRogueDifficultItemUIController> list = m_pool.GetList();
			int num = list?.Count ?? 0;
			for (int i = 0; i < num; i++)
			{
				list.get_Item(i).UpdateSelectState(_1);
			}
		}
	}
}
