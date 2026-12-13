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

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel(int _1, List<int> _1)
	{
		OnSelectIdx(_1);
		int num = _1?.Count ?? 0;
		m_middleCtrl.SetActiveSafely(num > 0);
		m_middleCtrl.SetToUIStateExtra(_1 switch
		{
			1 => "Hard", 
			0 => "Normal", 
			_ => "Challenge", 
		});
		m_normalButton.SetActiveSafely(num > 0);
		m_normalButton.transform.Find("LevelGroup/LevelText").GetComponent<Text>().text = ((num > 0) ? _1.get_Item(0).ToString() : string.Empty);
		m_hardButton.SetActiveSafely(num > 1);
		m_hardButton.transform.Find("LevelGroup/LevelText").GetComponent<Text>().text = ((num > 1) ? _1.get_Item(1).ToString() : string.Empty);
		m_challengeButton.SetActiveSafely(num > 2);
		m_challengeButton.transform.Find("LevelGroup/LevelText").GetComponent<Text>().text = ((num > 2) ? _1.get_Item(2).ToString() : string.Empty);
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

	private void UpdateSelectState(int _1)
	{
		m_normalCtrl.SetToUIStateExtra((_1 == 0) ? "Select" : "UnSelect");
		m_hardCtrl.SetToUIStateExtra((_1 == 1) ? "Select" : "UnSelect");
		m_challengeCtrl.SetToUIStateExtra((_1 == 2) ? "Select" : "UnSelect");
	}

	private void OnSelectIdx(int _1)
	{
		UpdateSelectState(_1);
		selectIdx = _1;
	}
}
