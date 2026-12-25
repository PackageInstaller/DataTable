using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class YunShanRepeatChallengeUIController : UIControllerBase
{
	private List<int> m_levelIdList;

	private GameObjectPool<YunShanRepeatChallengeItemUIController> m_levelItemPool = new GameObjectPool<YunShanRepeatChallengeItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/BGImages/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBGButton;

	[AutoBind("./Detail/ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_scrollContent;

	[AutoBind("./Detail/ListScrollView/Viewport/Content/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelItem;

	public event Action<int> EventOnBattleButtonClick;

	public event Action<int> EventOnSweepButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_levelItem.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<YunShanRepeatChallengeItemUIController>(m_levelItem);
		m_levelItemPool.Setup(m_levelItem, m_scrollContent.gameObject);
	}

	private void OnBattleButtonClick(int p1)
	{
		if (EventOnBattleButtonClick != null)
		{
			EventOnBattleButtonClick(p1);
		}
	}

	private void OnSweepButtonClick(int p1)
	{
		if (EventOnSweepButtonClick != null)
		{
			EventOnSweepButtonClick(p1);
		}
	}

	public void CleanComponent()
	{
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(List<int> p1)
	{
		m_levelIdList = p1;
		m_levelItemPool.Deactive();
		foreach (int item in p1)
		{
			bool p2 = false;
			YunShanRepeatChallengeItemUIController yunShanRepeatChallengeItemUIController = m_levelItemPool.Allocate(out p2);
			if (p2)
			{
				yunShanRepeatChallengeItemUIController.Init();
				yunShanRepeatChallengeItemUIController.EventOnBattleButtonClick += OnBattleButtonClick;
				yunShanRepeatChallengeItemUIController.EventOnSweepButtonClick += OnSweepButtonClick;
			}
			yunShanRepeatChallengeItemUIController.UpdateItem(item);
		}
	}
}
