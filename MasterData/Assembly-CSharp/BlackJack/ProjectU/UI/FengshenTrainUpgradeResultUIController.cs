using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengshenTrainUpgradeResultUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Detail/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/LevelGroup/Before1/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_prevTitleTxt;

	[AutoBind("./Detail/LevelGroup/After1/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleTxt;

	[AutoBind("./Detail/LevelGroup/Before2/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_prevDescTxt;

	[AutoBind("./Detail/LevelGroup/After2/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descTxt;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close"));
	}

	public void UpdatePanel(int p1, int p2)
	{
		ConfigDataFengShenTrainingInstructionInfo configDataFengShenTrainingInstructionInfo = ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(p1);
		string text = ConfigDataUtils._0024Shb(configDataFengShenTrainingInstructionInfo.NameStrKey);
		m_prevTitleTxt.text = text;
		string text2 = ConfigDataUtils._0024Shb(configDataFengShenTrainingInstructionInfo.DescStrKey);
		m_prevDescTxt.text = text2;
		ConfigDataFengShenTrainingInstructionInfo configDataFengShenTrainingInstructionInfo2 = ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(p2);
		string text3 = ConfigDataUtils._0024Shb(configDataFengShenTrainingInstructionInfo2.NameStrKey);
		m_titleTxt.text = text3;
		string text4 = ConfigDataUtils._0024Shb(configDataFengShenTrainingInstructionInfo2.DescStrKey);
		m_descTxt.text = text4;
	}
}
