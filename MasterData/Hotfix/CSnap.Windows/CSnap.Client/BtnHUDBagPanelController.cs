using CSnap.Core;
using UnityEngine.UI;

namespace CSnap.Client;

public class BtnHUDBagPanelController : LobbyBasePanelController
{
	private MonoBtnHUDBagPanelController monoData;

	private HudState _hudState = HudState.ShowMiniMap | HudState.GameResultHideUI | HudState.PlotHideUI | HudState.TimelineHideUI | HudState.FullScreenHideUI;

	protected override void OnOpen()
	{
		base.OnOpen();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnClose()
	{
		base.OnClose();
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

	private void OnBtnClick()
	{
		if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("BackpackPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("BackpackPanelController");
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.ShowScreen("BackpackPanelController");
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBtnHUDBagPanelController>();
		}
	}

	protected override void AddListeners()
	{
		GetComponent<Button>().onClick.AddListener(OnBtnClick);
	}

	protected override void RemoveListeners()
	{
		GetComponent<Button>().onClick.RemoveListener(OnBtnClick);
	}
}
