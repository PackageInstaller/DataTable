using Lens.Gameplay.Tools.VisualizeDebugTool;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.DebugActions;

public class DisplayMovieCaptureAction : BattleDebugAction
{
	private IPanelProvider dispayPanel;

	public DisplayMovieCaptureAction()
	{
		Group = "Preview";
		SaveKey = "";
		DisplayName = "显示屏幕录制面板";
		ShortCut = KeyCode.M;
		SubShortCut = KeyCode.LeftControl;
		OnActiveUpdate = Update;
		OnActiveChanged = SetActive;
		extraPanelProvider = VisualizeDebugManager.MovieCapturePanel();
	}

	private void SetActive(bool active)
	{
		MovieCapturePanel movieCapturePanel = extraPanelProvider as MovieCapturePanel;
		if (movieCapturePanel != null)
		{
			if (active)
			{
				movieCapturePanel.transform.parent.gameObject.SetActive(value: true);
				movieCapturePanel.OnPlaneOpen();
			}
			else
			{
				movieCapturePanel.transform.parent.gameObject.SetActive(value: false);
				movieCapturePanel.OnPlaneClose();
			}
		}
	}

	private void Update(float dt)
	{
		MovieCapturePanel movieCapturePanel = extraPanelProvider as MovieCapturePanel;
		if (movieCapturePanel != null)
		{
			movieCapturePanel.OnUpdate();
		}
	}
}
