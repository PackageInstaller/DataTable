using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EightDiagramRewardListUIController : UIControllerBase
{
	private EightDiagramBossRewardListItemUIController m_bossRewardItemCtrl;

	private GameObjectPool<EightDiagramRewardListItemUIController> m_levelCtrlPool = new GameObjectPool<EightDiagramRewardListItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIStateController;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeBGButton;

	[AutoBind("./Detail/RewardList/BossItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bossRewardItem;

	[AutoBind("./Detail/RewardList/ListScrollView/Viewport/Prefab/ItemLittle", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_levelRewardItem;

	[AutoBind("./Detail/RewardList/ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelItemContent;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_levelRewardItem.SetActive(value: false);
		m_levelCtrlPool.Setup(m_levelRewardItem, m_levelItemContent);
		m_bossRewardItemCtrl = GameObjectUtility.AddControllerToGameObject<EightDiagramBossRewardListItemUIController>(m_bossRewardItem);
	}

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIStateController, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
		m_levelCtrlPool.Deactive();
		ConfigDataEightDiagramEntryInfo curEntryInfo = EightDiagramUtils.GetCurEntryInfo();
		if (curEntryInfo == null)
		{
			return;
		}
		foreach (int level in curEntryInfo.LevelList)
		{
			ConfigDataEightDiagramLevelInfo configDataEightDiagramLevelInfo = ConfigDataLoader.Instance.GetConfigDataEightDiagramLevelInfo(level);
			if (configDataEightDiagramLevelInfo.Boss)
			{
				m_bossRewardItemCtrl.UpdateView(configDataEightDiagramLevelInfo, p2: true);
			}
			else
			{
				m_levelCtrlPool.Allocate(out var _).UpdateView(configDataEightDiagramLevelInfo);
			}
		}
	}
}
