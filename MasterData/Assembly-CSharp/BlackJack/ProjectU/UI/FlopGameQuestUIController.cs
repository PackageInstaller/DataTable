using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameQuestUIController : UIControllerBase
{
	private GameObjectPool<FlopGameQuestItemUIController> m_poolItemCtrl = new GameObjectPool<FlopGameQuestItemUIController>();

	private GameObjectPool<FlopGameQuestItemUIController> m_poolI2temCtrl = new GameObjectPool<FlopGameQuestItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Root/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_clickButton;

	[AutoBind("./Root/RightGroup/DetailInformation/ProgressGroup/Slot1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_slot1;

	[AutoBind("./Root/RightGroup/DetailInformation/ProgressGroup/Slot2", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_slot2;

	[AutoBind("./Root/RightGroup/DetailInformation/ProgressGroup/Slot3", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_slot3;

	[AutoBind("./Root/RightGroup/DetailInformation/ProgressGroup/Slot4", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_slot4;

	[AutoBind("./Root/RightGroup/DetailInformation/ProgressGroup/RemindText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_remindText;

	[AutoBind("./Root/RightGroup/DetailInformation/ProgressGroup/HonorGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	[AutoBind("./Root/RightGroup/DetailInformation/ProgressGroup/ProgessBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progessBar;

	[AutoBind("./Root/RightGroup/DetailInformation/FinalScoreGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_finalScoreGroup;

	[AutoBind("./Root/RightGroup/DetailInformation/FinalScoreGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_FinalScoreNumText;

	[AutoBind("./Root/RightGroup/DetailInformation/CenterGroup/HighestLevelGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_highLevelNumText;

	[AutoBind("./Root/RightGroup/DetailInformation/CenterGroup/EnemyKillGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_enemyKillNumText;

	[AutoBind("./Root/RightGroup/DetailInformation/CenterGroup/KillBossGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_killBosssNumText;

	[AutoBind("./Root/RightGroup/DetailInformation/CenterGroup/FinishEventGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_finishEventNumText;

	[AutoBind("./Root/RightGroup/DetailInformation/CenterGroup/GetCurrentGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_currencyNumText;

	[AutoBind("./Root/RightGroup/DetailInformation/FinishAchievementGroup/LayoutGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_layoutGroup;

	[AutoBind("./Root/RightGroup/DetailInformation/FinishAchievementGroup/LayoutGroup/Label1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_label1;

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel()
	{
		UpdateList();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	private void UpdateList()
	{
		m_poolItemCtrl.Deactive();
	}
}
