using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationGroupLevelsUIUIController : UIControllerBase
{
	public Action<ConfigDataGDTribulationLevelInfo> OnBattleClick;

	public Action<ConfigDataGDTribulationLevelInfo> OnAchieveClick;

	private GameObjectPool<GDTribulationGroupLevelItemUIUIController> m_itemPool = new GameObjectPool<GDTribulationGroupLevelItemUIUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/ListScrollView/ViewPort/Content/Item", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_levelItemPrefab;

	[AutoBind("./Detail/ListScrollView/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelItemRoot;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Detail/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Setup(m_levelItemPrefab, m_levelItemRoot);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(int p1, int p2)
	{
		ConfigDataGDTribulation3DSceneItemInfo configDataGDTribulation3DSceneItemInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulation3DSceneItemInfo(p2);
		if (configDataGDTribulation3DSceneItemInfo == null)
		{
			return;
		}
		m_titleText.SetTextSafely(configDataGDTribulation3DSceneItemInfo.Name);
		m_descText.SetTextSafely(configDataGDTribulation3DSceneItemInfo.Desc1);
		int p3 = 0;
		foreach (int levelId in configDataGDTribulation3DSceneItemInfo.LevelIds)
		{
			ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(levelId);
			if (configDataGDTribulationLevelInfo == null)
			{
				continue;
			}
			GDTribulationGroupLevelItemUIUIController gDTribulationGroupLevelItemUIUIController = m_itemPool.Refresh(p3++, out var p4);
			if (p4)
			{
				gDTribulationGroupLevelItemUIUIController.SetButtonClickListener("m_battleButton", (UIControllerBase uIControllerBase) =>
				{
					OnBattleButtonClick(uIControllerBase as GDTribulationGroupLevelItemUIUIController);
				});
				gDTribulationGroupLevelItemUIUIController.SetButtonClickListener("m_achieveButton", (UIControllerBase uIControllerBase) =>
				{
					OnAchieveButtonClick(uIControllerBase as GDTribulationGroupLevelItemUIUIController);
				});
			}
			gDTribulationGroupLevelItemUIUIController.UpdateView(configDataGDTribulationLevelInfo);
		}
		m_itemPool.DeactiveFrom(p3);
	}

	private void OnBattleButtonClick(GDTribulationGroupLevelItemUIUIController p1)
	{
		if (OnBattleClick != null)
		{
			OnBattleClick(p1.LevelInfo);
		}
	}

	private void OnAchieveButtonClick(GDTribulationGroupLevelItemUIUIController p1)
	{
		if (OnAchieveClick != null)
		{
			OnAchieveClick(p1.LevelInfo);
		}
	}
}
