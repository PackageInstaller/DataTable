using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameSuccessUIController : UIControllerBase
{
	private List<FlopGameEntryRwdBoxUIController> m_rwdCtrls = new List<FlopGameEntryRwdBoxUIController>();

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

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close"));
	}

	public void UpdatePanel(TearlessGateFinishStatInfo p1)
	{
		UpdateBottomUI();
		UpdateScore(p1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		AddRwdCtrl(m_slot1.gameObject);
		AddRwdCtrl(m_slot2.gameObject);
		AddRwdCtrl(m_slot3.gameObject);
		AddRwdCtrl(m_slot4.gameObject);
	}

	private void AddRwdCtrl(GameObject p1)
	{
		FlopGameEntryRwdBoxUIController flopGameEntryRwdBoxUIController = GameObjectUtility.AddControllerToGameObject<FlopGameEntryRwdBoxUIController>(p1);
		flopGameEntryRwdBoxUIController.OnClickReward = OnClickReward;
		m_rwdCtrls.Add(flopGameEntryRwdBoxUIController);
	}

	private void OnClickReward(ConfigDataTearlessGateWeeklyRewardRuleInfo p1)
	{
		CommonLogicUtil.ConvertDropIdToBagItemBase(p1.RewardId, out var p2);
		PreviewRewardUITask.StartUITask(null, p2);
	}

	private void UpdateScore(TearlessGateFinishStatInfo p1)
	{
		m_FinalScoreNumText.text = p1.TotalScore.ToString();
		m_highLevelNumText.text = p1.HighestLevelScore.ToString();
		m_enemyKillNumText.text = p1.KillMonsterScore.ToString();
		m_killBosssNumText.text = p1.KillBossScore.ToString();
		m_finishEventNumText.text = p1.CompleteEventScore.ToString();
		m_currencyNumText.text = p1.GotCurrencyScore.ToString();
	}

	private void UpdateBottomUI()
	{
		foreach (FlopGameEntryRwdBoxUIController rwdCtrl in m_rwdCtrls)
		{
			rwdCtrl.SetActiveSafely(p2: false);
		}
		Dictionary<int, ConfigDataTearlessGateWeeklyRewardRuleInfo> allConfigDataTearlessGateWeeklyRewardRuleInfo = ConfigDataLoader.Instance.GetAllConfigDataTearlessGateWeeklyRewardRuleInfo();
		int num = 0;
		m_numText.text = GameStaticVar.gamePlayer._0024Gde().ToString();
		int num2 = 0;
		foreach (KeyValuePair<int, ConfigDataTearlessGateWeeklyRewardRuleInfo> item in allConfigDataTearlessGateWeeklyRewardRuleInfo)
		{
			FlopGameEntryRwdBoxUIController flopGameEntryRwdBoxUIController = m_rwdCtrls.get_Item(num2);
			flopGameEntryRwdBoxUIController.ShowView(item.Value);
			flopGameEntryRwdBoxUIController.SetActiveSafely(p2: true);
			num = item.Value.MinScore;
			num2++;
		}
		float num3 = (float)GameStaticVar.gamePlayer._0024Gde() / (float)num;
		num3 = ((num3 > 1f) ? 1f : num3);
		m_progessBar.fillAmount = num3;
	}
}
