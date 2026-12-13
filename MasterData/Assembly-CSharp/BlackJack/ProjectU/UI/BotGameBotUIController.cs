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

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void InitPanel(UserSummary _1)
	{
		UIUtility.SetPlayerHead(_1, m_charImage, m_rarityImage, m_frameImage, _1: false);
		m_nameText.text = _1.Name;
		UIUtility.SetPlayerNameplate(m_nameTagDummy, _1.EquipTitleId);
		m_levelText.SetTextSafely(_1.Level);
	}

	public void UpdatePanel(int _1, int _1)
	{
		m_curCountText.SetTextSafely(_1);
		m_ownCountText.SetTextSafely(_1);
		m_leftCountText.SetTextSafely(_1 - _1);
		m_preButtonStateCtrl.SetToUIStateExtra((_1 > 0) ? "Normal" : "Grey");
		m_nextButtonStateCtrl.SetToUIStateExtra((_1 < _1) ? "Normal" : "Grey");
	}
}
