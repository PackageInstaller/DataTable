using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoChallengeDifficultUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./Detail/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancelButton;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmButton;

	[AutoBind("./Detail/MidGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_middleCtrl;

	[AutoBind("./Detail/MidGroup/NormalGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_normalCtrl;

	[AutoBind("./Detail/MidGroup/NormalGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_normalButton;

	[AutoBind("./Detail/MidGroup/HardGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_hardCtrl;

	[AutoBind("./Detail/MidGroup/HardGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_hardButton;

	[AutoBind("./Detail/MidGroup/ChallengeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_challengeCtrl;

	[AutoBind("./Detail/MidGroup/ChallengeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_challengeButton;

	public int selectIdx { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_normalButton.OnClick.AddListener(OnNormalBtnClick);
		m_hardButton.OnClick.AddListener(OnHardBtnClick);
		m_challengeButton.OnClick.AddListener(OnChallengeBtnClick);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close"));
	}

	public void UpdatePanel(int p1, List<int> p2)
	{
		OnSelectIdx(p1);
		int num = p2?.Count ?? 0;
		m_middleCtrl.SetActiveSafely(num > 0);
		m_middleCtrl.SetToUIStateExtra(p1 switch
		{
			1 => "Hard", 
			0 => "Normal", 
			_ => "Challenge", 
		});
		m_normalButton.SetActiveSafely(num > 0);
		m_normalButton.transform.Find("LevelGroup/LevelText").GetComponent<Text>().text = ((num > 0) ? p2.get_Item(0).ToString() : string.Empty);
		m_hardButton.SetActiveSafely(num > 1);
		m_hardButton.transform.Find("LevelGroup/LevelText").GetComponent<Text>().text = ((num > 1) ? p2.get_Item(1).ToString() : string.Empty);
		m_challengeButton.SetActiveSafely(num > 2);
		m_challengeButton.transform.Find("LevelGroup/LevelText").GetComponent<Text>().text = ((num > 2) ? p2.get_Item(2).ToString() : string.Empty);
	}

	private void OnNormalBtnClick()
	{
		OnSelectIdx(0);
	}

	private void OnHardBtnClick()
	{
		OnSelectIdx(1);
	}

	private void OnChallengeBtnClick()
	{
		OnSelectIdx(2);
	}

	private void UpdateSelectState(int p1)
	{
		m_normalCtrl.SetToUIStateExtra((p1 == 0) ? "Select" : "UnSelect");
		m_hardCtrl.SetToUIStateExtra((p1 == 1) ? "Select" : "UnSelect");
		m_challengeCtrl.SetToUIStateExtra((p1 == 2) ? "Select" : "UnSelect");
	}

	private void OnSelectIdx(int p1)
	{
		UpdateSelectState(p1);
		selectIdx = p1;
	}
}
