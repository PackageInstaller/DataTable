using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class WuDaoCupDifficultySelectionUIController : UIControllerBase
{
	private readonly List<WuDaoCupDifficultyItemUIController> m_itemCtrlList = new List<WuDaoCupDifficultyItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_backButton;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_backBGButton;

	[AutoBind("./Detail/CancelButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_cancelButton;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_confirmButton;

	[AutoBind("./Detail/MidGroup/NormalGroup", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_normalItemRoot;

	[AutoBind("./Detail/MidGroup/HardGroup", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_hardItemRoot;

	[AutoBind("./Detail/MidGroup/ChallengeGroup", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_challengeItemRoot;

	public event Action<int> EventOnDifficultyClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrlList.Clear();
		AddItemController(m_normalItemRoot);
		AddItemController(m_hardItemRoot);
		AddItemController(m_challengeItemRoot);
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		if (m_mainStateCtrl == null)
		{
			return null;
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdatePanel(int p1, int p2, List<int> p3)
	{
		if (p3 == null)
		{
			return;
		}
		for (int i = 0; i < m_itemCtrlList.Count; i++)
		{
			bool flag = i < p3.Count;
			m_itemCtrlList.get_Item(i).SetActiveSafely(flag);
			if (flag)
			{
				m_itemCtrlList.get_Item(i).UpdateItem(p3.get_Item(i), p1, p2);
			}
		}
	}

	private void AddItemController(Transform p1)
	{
		if (!(p1 == null))
		{
			WuDaoCupDifficultyItemUIController wuDaoCupDifficultyItemUIController = GameObjectUtility.AddControllerToGameObject<WuDaoCupDifficultyItemUIController>(p1.gameObject);
			wuDaoCupDifficultyItemUIController.EventOnClick += OnDifficultyClick;
			m_itemCtrlList.Add(wuDaoCupDifficultyItemUIController);
		}
	}

	private void OnDifficultyClick(int p1)
	{
		if (EventOnDifficultyClick != null)
		{
			EventOnDifficultyClick(p1);
		}
	}
}
