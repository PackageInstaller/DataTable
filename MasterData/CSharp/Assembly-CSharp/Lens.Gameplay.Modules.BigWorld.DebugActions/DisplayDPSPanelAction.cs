using Lens.Gameplay.Tools.VisualizeDebugTool;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.DebugActions;

public class DisplayDPSPanelAction : BattleDebugAction
{
	public DisplayDPSPanelAction()
	{
		Group = "Preview";
		SaveKey = "DisplayDPSPanelAction";
		DisplayName = "显示DPS统计面板";
		ShortCut = KeyCode.F2;
		SubShortCut = KeyCode.LeftControl;
		OnActiveUpdate = Update;
		OnActiveChanged = SetActive;
		extraPanelProvider = VisualizeDebugManager.DPSRecordPanel();
	}

	private void SetActive(bool active)
	{
		DPSRecordPanel dPSRecordPanel = extraPanelProvider as DPSRecordPanel;
		if (dPSRecordPanel != null)
		{
			if (active)
			{
				dPSRecordPanel.OnPlaneOpen();
			}
			else
			{
				dPSRecordPanel.OnPlaneClose();
			}
		}
	}

	private void Update(float dt)
	{
		DPSRecordPanel dPSRecordPanel = extraPanelProvider as DPSRecordPanel;
		if (dPSRecordPanel != null)
		{
			dPSRecordPanel.OnUpdate();
		}
	}
}
