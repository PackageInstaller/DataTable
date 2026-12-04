using CSnap.Core;
using CSnap.UIFramework;
using Main.Client;

namespace CSnap.Client;

public class GameSettingPanelController : APanelController
{
	private MonoGameSettingPanelController monoData;

	protected override void OnOpen()
	{
	}

	protected override void OnClose()
	{
	}

	private void OnClickBtnQuit()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("GameSettingPanelController");
		CommonClientEntryBase.QuitGame();
		Main.Client.MonoSingleton<GameStateMgr>.Instance.SetGameState<GameState_ExitGameLoading>();
	}

	private void OnClickBtnReturn()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("GameSettingPanelController");
	}

	private void OnClickBtnSetting()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("SettingWindowController");
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoGameSettingPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnQuit.onClick.AddListener(OnClickBtnQuit);
		monoData.btnReturn.onClick.AddListener(OnClickBtnReturn);
		monoData.btnSetting.onClick.AddListener(OnClickBtnSetting);
	}

	protected override void RemoveListeners()
	{
		monoData.btnQuit.onClick.RemoveListener(OnClickBtnQuit);
		monoData.btnReturn.onClick.RemoveListener(OnClickBtnReturn);
		monoData.btnSetting.onClick.AddListener(OnClickBtnSetting);
	}
}
