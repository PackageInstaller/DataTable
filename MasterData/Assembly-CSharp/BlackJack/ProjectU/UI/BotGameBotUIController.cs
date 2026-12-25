using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameBotUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_rarityImage;

	[AutoBind("./Detail/CharImage/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_frameImage;

	[AutoBind("./Detail/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./Detail/NameTagDunmmy", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_nameTagDummy;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_botButton;

	[AutoBind("./Detail/RecoveryGroup/ReduceButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_preButton;

	[AutoBind("./Detail/RecoveryGroup/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_nextButton;

	[AutoBind("./Detail/RecoveryGroup/ReduceButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_preButtonStateCtrl;

	[AutoBind("./Detail/RecoveryGroup/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_nextButtonStateCtrl;

	[AutoBind("./Detail/RecoveryGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_curCountText;

	[AutoBind("./Detail/ChangeGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_ownCountText;

	[AutoBind("./Detail/ChangeGroup/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftCountText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void InitPanel(UserSummary p1)
	{
		UIUtility.SetPlayerHead(p1, m_charImage, m_rarityImage, m_frameImage, p5: false);
		m_nameText.text = p1.Name;
		UIUtility.SetPlayerNameplate(m_nameTagDummy, p1.EquipTitleId);
		m_levelText.SetTextSafely(p1.Level);
	}

	public void UpdatePanel(int p1, int p2)
	{
		m_curCountText.SetTextSafely(p1);
		m_ownCountText.SetTextSafely(p2);
		m_leftCountText.SetTextSafely(p2 - p1);
		m_preButtonStateCtrl.SetToUIStateExtra((p1 > 0) ? "Normal" : "Grey");
		m_nextButtonStateCtrl.SetToUIStateExtra((p1 < p2) ? "Normal" : "Grey");
	}
}
