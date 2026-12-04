using CSnap.Core;
using UnityEngine.UI;

namespace CSnap.Client;

public class SettingPanelController : LobbyBasePanelController
{
	private MonoSettingPanelController monoData;

	public Button _button;

	private HudState _hudState = HudState.ShowMiniMap | HudState.GameResultHideUI | HudState.PlotHideUI | HudState.TimelineHideUI;

	protected override void OnOpen()
	{
		base.OnOpen();
		_button?.onClick.AddListener(OnClickBtnSetting);
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnClose()
	{
		base.OnClose();
		_button?.onClick.RemoveListener(OnClickBtnSetting);
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
		}
		else
		{
			Show();
		}
	}

	private void OnClickBtnSetting()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SettingWindowController");
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSettingPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
