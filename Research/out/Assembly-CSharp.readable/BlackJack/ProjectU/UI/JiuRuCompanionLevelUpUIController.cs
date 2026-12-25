using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuCompanionLevelUpUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/LevelGroup/Before/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_preGradeText;

	[AutoBind("./Detail/LevelGroup/After/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_curGradeText;

	[AutoBind("./Detail/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void CleanComponent()
	{
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(int p1)
	{
		ConfigDataJiuruCompanionGradeInfo configDataJiuruCompanionGradeInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionGradeInfo(p1);
		ConfigDataJiuruCompanionGradeInfo configDataJiuruCompanionGradeInfo2 = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionGradeInfo(p1 - 1);
		m_preGradeText.SetTextSafely(configDataJiuruCompanionGradeInfo2.Name);
		m_curGradeText.SetTextSafely(configDataJiuruCompanionGradeInfo.Name);
	}
}
