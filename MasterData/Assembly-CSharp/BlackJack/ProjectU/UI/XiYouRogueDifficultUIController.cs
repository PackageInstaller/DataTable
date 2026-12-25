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

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanelInfo(bool p1, bool p2)
	{
		int localGameDifficult = XiYouRogueEnterUIUtil.GetLocalGameDifficult();
		Dictionary<int, ConfigDataXiyouDifficultyEffectInfo> allConfigDataXiyouDifficultyEffectInfo = ConfigDataLoader.Instance.GetAllConfigDataXiyouDifficultyEffectInfo();
		m_pool.Deactive();
		foreach (KeyValuePair<int, ConfigDataXiyouDifficultyEffectInfo> item in allConfigDataXiyouDifficultyEffectInfo)
		{
			XiYouRogueDifficultItemUIController xiYouRogueDifficultItemUIController = m_pool.Allocate(out var p3);
			if (p3)
			{
				xiYouRogueDifficultItemUIController.OnSelectEventCallBack = (Action<int>)Delegate.Combine(xiYouRogueDifficultItemUIController.OnSelectEventCallBack, new Action<int>(OnDifficultItemClick));
			}
			xiYouRogueDifficultItemUIController.UpdatePanelInfo(item.Value, p2);
			xiYouRogueDifficultItemUIController.UpdateSelectState(localGameDifficult);
		}
	}

	private void OnDifficultItemClick(int p1)
	{
		if (p1 <= XiYouRogueEnterUIUtil.MaxUnlockDifficultID)
		{
			XiYouRogueEnterUIUtil.SetLocalGameDifficult(p1);
			List<XiYouRogueDifficultItemUIController> list = m_pool.GetList();
			int num = list?.Count ?? 0;
			for (int i = 0; i < num; i++)
			{
				list.get_Item(i).UpdateSelectState(p1);
			}
		}
	}
}
