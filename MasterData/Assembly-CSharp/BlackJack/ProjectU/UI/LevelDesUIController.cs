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
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Show", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateHideWayPointUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Show", p3: false, p4: true);
		CommonUIStateEffectProcess commonUIStateEffectProcess = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
		UIPlayingEffectInfo uIPlayingEffectInfo2 = new UIPlayingEffectInfo(m_panelState, "Unlock", p3: false, p4: true);
		CommonUIStateEffectProcess p = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo2);
		commonUIStateEffectProcess.AddChild(p);
		return commonUIStateEffectProcess;
	}

	public void InitLevelInfo(ConfigDataBattleLevelInfo p1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1.BattleSceneID);
		m_nameText.text = ConfigDataUtils._0024Shb(p1.NameStrKey);
		m_winDescText.text = ConfigDataUtils._0024Shb(configDataBattleSceneInfo.AttackWinDescStrKey);
		m_levelDescText.text = ConfigDataUtils._0024Shb(p1.DescStrKey);
		m_npcLevelText.text = configDataBattleSceneInfo.DefaultNpcLevel.ToString();
	}

	public void InitSerioInfo(ConfigDataWayPointEventInfo p1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1.FuncTypeParam);
		if (configDataBattleSceneInfo != null)
		{
			m_nameText.text = ConfigDataUtils._0024Shb(p1.NameStrKey);
			m_winDescText.text = ConfigDataUtils._0024Shb(configDataBattleSceneInfo.AttackWinDescStrKey);
			m_levelDescText.text = ConfigDataUtils._0024Shb(p1.DescStrKey);
			m_npcLevelText.text = configDataBattleSceneInfo.DefaultNpcLevel.ToString();
			if (GameManager.Instance.PlayerContext is ProjectUPlayerContext)
			{
				int firstEnergySuccess = p1.FirstEnergySuccess;
				m_energyCostText.text = firstEnergySuccess.ToString();
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
