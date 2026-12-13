using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SelectCardPreviewLevelUIController : UIControllerBase
{
	public Action<UIControllerBase> ActionOnClickItemCombat;

	private readonly GameObjectPool<SelectCardPreviewLevelItemUIController> m_itemPool = new GameObjectPool<SelectCardPreviewLevelItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backBGButton;

	[AutoBind("./Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./Detail/ScrollView/Viewport/Content/DetailGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_itemTemplate;

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, _1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Setup(m_itemTemplate, m_itemTemplate.transform.parent.gameObject);
	}

	public void UpdateView(int _1, int _1)
	{
		ConfigDataPreviewLevelGroupInfo configDataPreviewLevelGroupInfo = ConfigDataLoader.Instance.GetConfigDataPreviewLevelGroupInfo(_1);
		if (configDataPreviewLevelGroupInfo == null)
		{
			return;
		}
		m_itemPool.Deactive();
		foreach (int levelId in configDataPreviewLevelGroupInfo.LevelIdList)
		{
			ConfigDataPreviewLevelInfo configDataPreviewLevelInfo = ConfigDataLoader.Instance.GetConfigDataPreviewLevelInfo(levelId);
			if (configDataPreviewLevelInfo != null)
			{
				SelectCardPreviewLevelItemUIController selectCardPreviewLevelItemUIController = m_itemPool.Allocate(out var _2);
				if (_2)
				{
					selectCardPreviewLevelItemUIController.SetButtonClickListener("m_combatButton", OnClickItemCombat);
					selectCardPreviewLevelItemUIController.SetButtonClickListener("m_achievementButton", OnClickItemAchievement);
				}
				selectCardPreviewLevelItemUIController.UpdateView(_1, configDataPreviewLevelInfo);
			}
		}
	}

	public void UpdateView(List<UTuple<int, int>> _1)
	{
		m_itemPool.Deactive();
		foreach (UTuple<int, int> item2 in _1)
		{
			int item = item2.Item2;
			ConfigDataPreviewLevelGroupInfo configDataPreviewLevelGroupInfo = ConfigDataLoader.Instance.GetConfigDataPreviewLevelGroupInfo(item);
			if (configDataPreviewLevelGroupInfo == null)
			{
				continue;
			}
			foreach (int levelId in configDataPreviewLevelGroupInfo.LevelIdList)
			{
				ConfigDataPreviewLevelInfo configDataPreviewLevelInfo = ConfigDataLoader.Instance.GetConfigDataPreviewLevelInfo(levelId);
				if (configDataPreviewLevelInfo != null)
				{
					SelectCardPreviewLevelItemUIController selectCardPreviewLevelItemUIController = m_itemPool.Allocate(out var _2);
					if (_2)
					{
						selectCardPreviewLevelItemUIController.SetButtonClickListener("m_combatButton", OnClickItemCombat);
						selectCardPreviewLevelItemUIController.SetButtonClickListener("m_achievementButton", OnClickItemAchievement);
					}
					selectCardPreviewLevelItemUIController.UpdateView(item2.Item1, configDataPreviewLevelInfo);
				}
			}
		}
	}

	private void OnClickItemCombat(UIControllerBase _1)
	{
		if (ActionOnClickItemCombat != null)
		{
			ActionOnClickItemCombat(_1);
		}
	}

	private void OnClickItemAchievement(UIControllerBase _1)
	{
		SelectCardPreviewLevelItemUIController selectCardPreviewLevelItemUIController = _1 as SelectCardPreviewLevelItemUIController;
		if (!(selectCardPreviewLevelItemUIController == null) && selectCardPreviewLevelItemUIController.LevelInfo != null)
		{
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(selectCardPreviewLevelItemUIController.LevelInfo.BattleSceneId);
			if (configDataBattleSceneInfo != null)
			{
				AchievementUITask.Show(configDataBattleSceneInfo);
			}
		}
	}
}
