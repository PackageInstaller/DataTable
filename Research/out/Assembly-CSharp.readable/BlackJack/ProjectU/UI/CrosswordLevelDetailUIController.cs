using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CrosswordLevelDetailUIController : UIControllerBase
{
	private GameObjectPool<CrosswordLevelDetailAchieveItemUIController> m_achieveItemPool = new GameObjectPool<CrosswordLevelDetailAchieveItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./DetailGroup/BookGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bookStateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./DetailGroup/ListScrollViewPanel/Viewport/DetailGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_achievementItemRoot;

	[AutoBind("./DetailGroup/ListScrollViewPanel/Viewport/DetailGroup/AchievementItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_achievementItemObj;

	[AutoBind("./DetailGroup/BottomGroup/BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_battleButton;

	[AutoBind("./DetailGroup/BottomGroup/EngryGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_energyRoot;

	[AutoBind("./DetailGroup/BottomGroup/EngryGroup/CountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyCountText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<CrosswordLevelDetailAchieveItemUIController>(m_achievementItemObj);
		m_achieveItemPool.Setup(m_achievementItemObj, m_achievementItemRoot);
		m_achievementItemObj.SetActiveSafely(p2: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(int p1, int p2)
	{
		m_bookStateCtrl.SetToUIStateExtra($"Book{p2 + 1}");
		ConfigDataCrosswordLevelInfo configDataCrosswordLevelInfo = ConfigDataLoader.Instance.GetConfigDataCrosswordLevelInfo(p1);
		ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataCrosswordLevelInfo.SceneId);
		bool flag = !GameStaticVar.gamePlayer._0024Lwd(p1);
		m_energyRoot.SetActiveSafely(flag && configDataCrosswordLevelInfo.FirstEnergySuccess > 0);
		m_energyCountText.SetTextSafely(configDataCrosswordLevelInfo.FirstEnergySuccess);
		m_achieveItemPool.Deactive();
		foreach (CrosswordUnlockInfo unlockWord in configDataCrosswordLevelInfo.UnlockWordList)
		{
			bool p3 = false;
			CrosswordLevelDetailAchieveItemUIController crosswordLevelDetailAchieveItemUIController = m_achieveItemPool.Allocate(out p3);
			crosswordLevelDetailAchieveItemUIController.Init();
			crosswordLevelDetailAchieveItemUIController.UpdateItem(p1, unlockWord);
		}
	}
}
