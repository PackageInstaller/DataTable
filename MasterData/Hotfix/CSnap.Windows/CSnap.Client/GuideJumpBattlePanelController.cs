using CSnap.Core;
using CSnap.UIFramework;

namespace CSnap.Client;

public class GuideJumpBattlePanelController : APanelController
{
	private MonoGuideJumpBattlePanelController monoData;

	protected override void OnOpen()
	{
		Signals.Get<GuideSetActiveJumpBattleButtonSignal>().AddListener(SetActiveJumpBtn);
	}

	protected override void OnClose()
	{
		Signals.Get<GuideSetActiveJumpBattleButtonSignal>().RemoveListener(SetActiveJumpBtn);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	public void SetActiveJumpBtn(bool show)
	{
		UIUtils.SetActive(monoData.btnGuideSkipBattle.gameObject, show);
	}

	private void OnBtnGuideSkipBattleClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("GuideOperationSkipPanelController");
		CloseUI();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoGuideJumpBattlePanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnGuideSkipBattle.onClick.AddListener(OnBtnGuideSkipBattleClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnGuideSkipBattle.onClick.RemoveListener(OnBtnGuideSkipBattleClick);
	}
}
