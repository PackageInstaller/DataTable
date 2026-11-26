using Lens.Gameplay.Tools.VisualizeDebugTool;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class DisplayInputInfoAction : BattleDebugAction
{
	public DisplayInputInfoAction()
	{
		Group = "Preview";
		SaveKey = "BattleDebug_DisplayInputInfoAction";
		DisplayName = "显示输入状态";
		ShortCut = KeyCode.KeypadPeriod;
		OnActiveUpdate = Update;
		OnActiveChanged = SetActive;
		extraPanelProvider = VisualizeDebugManager.InputPanel();
		extraPanelProvider.SetTitle("Token");
	}

	private void SetActive(bool active)
	{
	}

	private void Update(float dt)
	{
		(extraPanelProvider as InfoInputDebugPanel).UpdateInputInfoItem();
	}
}
