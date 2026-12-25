using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationBossChallengeLevelUnlockItemUIController : UIControllerBase
{
	private int m_levelId;

	[AutoBind("./ShowState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./TitleGroup1/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_normalLevelText;

	[AutoBind("./TitleGroup2/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_challengeLevelText;

	[AutoBind("./NormalButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_normalLevelButton;

	[AutoBind("./HardButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_challengeLevelButton;

	public event Action<int> EventOnNormalBattleButtonClick;

	public event Action<int> EventOnChallengeBattleButtonClick;

	public void Init()
	{
		m_normalLevelButton.onClick.RemoveListener(OnNormalBattleButtonClick);
		m_normalLevelButton.onClick.AddListener(OnNormalBattleButtonClick);
		m_challengeLevelButton.onClick.RemoveListener(OnChallengeBattleButtonClick);
		m_challengeLevelButton.onClick.AddListener(OnChallengeBattleButtonClick);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdateItem(int p1, int p2)
	{
		m_levelId = p2;
		ConfigDataGDTribulationBossBattleInfo configDataGDTribulationBossBattleInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationBossBattleInfo(p2);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataGDTribulationBossBattleInfo.NormalBattleID);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo2 = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataGDTribulationBossBattleInfo.HardBattleID);
		m_normalLevelText.SetTextSafely(configDataBattleSceneInfo.DefaultNpcLevel);
		m_challengeLevelText.SetTextSafely(configDataBattleSceneInfo2.DefaultNpcLevel);
	}

	private void OnNormalBattleButtonClick()
	{
		if (EventOnNormalBattleButtonClick != null)
		{
			EventOnNormalBattleButtonClick(m_levelId);
		}
	}

	private void OnChallengeBattleButtonClick()
	{
		if (EventOnChallengeBattleButtonClick != null)
		{
			EventOnChallengeBattleButtonClick(m_levelId);
		}
	}
}
