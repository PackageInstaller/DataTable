using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class LevelDesUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./MainRoot/EnterBtn", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_enterButton;

	[AutoBind("./QuitBtn", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_quitButton;

	[AutoBind("./MainRoot/TitleGroup/LevelName", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./MainRoot/LevelDesGroup/LvGroup/LevelNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_npcLevelText;

	[AutoBind("./MainRoot/LevelDesGroup/WinConditionGroup/WinConditionText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_winDescText;

	[AutoBind("./MainRoot/LevelDesGroup/DesGroup/DesText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelDescText;

	[AutoBind("./MainRoot/UnlockLevel/ConditionGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tmpHideWayPointText;

	[AutoBind("./MainRoot/UnlockLevel/ConditionGroup/GoToBtn", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_tmpHideWayPointButton;

	[AutoBind("./MainRoot/EnergyImage/EnergyValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyCostText;

	public UIProcess CreateShowUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Show", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateHideWayPointUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Show", false, true);
		CommonUIStateEffectProcess commonUIStateEffectProcess = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
		UIPlayingEffectInfo uIPlayingEffectInfo2 = new UIPlayingEffectInfo(m_panelState, "Unlock", false, true);
		CommonUIStateEffectProcess commonUIStateEffectProcess2 = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo2);
		commonUIStateEffectProcess.AddChild(commonUIStateEffectProcess2);
		return commonUIStateEffectProcess;
	}

	public void InitLevelInfo(ConfigDataBattleLevelInfo _1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1.BattleSceneID);
		m_nameText.text = ConfigDataUtils._0024MGb(_1.NameStrKey);
		m_winDescText.text = ConfigDataUtils._0024MGb(configDataBattleSceneInfo.AttackWinDescStrKey);
		m_levelDescText.text = ConfigDataUtils._0024MGb(_1.DescStrKey);
		m_npcLevelText.text = configDataBattleSceneInfo.DefaultNpcLevel.ToString();
	}

	public void InitSerioInfo(ConfigDataWayPointEventInfo _1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1.FuncTypeParam);
		if (configDataBattleSceneInfo != null)
		{
			m_nameText.text = ConfigDataUtils._0024MGb(_1.NameStrKey);
			m_winDescText.text = ConfigDataUtils._0024MGb(configDataBattleSceneInfo.AttackWinDescStrKey);
			m_levelDescText.text = ConfigDataUtils._0024MGb(_1.DescStrKey);
			m_npcLevelText.text = configDataBattleSceneInfo.DefaultNpcLevel.ToString();
			if (GameManager.Instance.PlayerContext is ProjectUPlayerContext)
			{
				int firstEnergySuccess = _1.FirstEnergySuccess;
				m_energyCostText.text = firstEnergySuccess.ToString();
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
