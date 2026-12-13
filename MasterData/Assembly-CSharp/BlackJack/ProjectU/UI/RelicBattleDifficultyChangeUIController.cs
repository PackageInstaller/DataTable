using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class RelicBattleDifficultyChangeUIController : UIControllerBase
{
	private List<RelicBattleDifficultyChangeItemUIController> m_difficultyItemList = new List<RelicBattleDifficultyChangeItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBGButton;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmButton;

	[AutoBind("./Detail/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancelButton;

	[AutoBind("./Detail/MidGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_difficultItemRoot;

	public event Action<int> EventOnDifficultyButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_difficultyItemList.Clear();
		foreach (GameObject child in m_difficultItemRoot.GetChildren())
		{
			if (child.name.Contains("Group"))
			{
				RelicBattleDifficultyChangeItemUIController relicBattleDifficultyChangeItemUIController = GameObjectUtility.AddControllerToGameObject<RelicBattleDifficultyChangeItemUIController>(child);
				relicBattleDifficultyChangeItemUIController.EventOnButtonClick += OnDifficultyButtonClick;
				m_difficultyItemList.Add(relicBattleDifficultyChangeItemUIController);
			}
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanel(int _1, int _1, List<int> _1)
	{
		int num = 0;
		foreach (RelicBattleDifficultyChangeItemUIController difficultyItem in m_difficultyItemList)
		{
			if (num < _1.Count)
			{
				difficultyItem.SetActiveSafely(_1: true);
				difficultyItem.UpdateItem(_1.get_Item(num), _1, _1);
			}
			else
			{
				difficultyItem.SetActiveSafely(_1: false);
			}
			num++;
		}
	}

	private void OnDifficultyButtonClick(int _1)
	{
		if (EventOnDifficultyButtonClick != null)
		{
			EventOnDifficultyButtonClick(_1);
		}
	}
}
