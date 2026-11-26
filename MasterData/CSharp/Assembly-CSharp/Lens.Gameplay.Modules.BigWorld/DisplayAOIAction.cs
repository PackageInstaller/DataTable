using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public sealed class DisplayAOIAction : BattleDebugAction
{
	public DisplayAOIAction()
	{
		Group = "Preview";
		SaveKey = "AOIDebug_DisplayAOIStatus";
		DisplayName = "显示AOI调试参数";
		ShortCut = KeyCode.F11;
		SubShortCut = KeyCode.LeftControl;
		OnActiveUpdate = Update;
		OnActiveChanged = SetActive;
		extraPanelProvider = VisualizeDebugManager.AOIPanel();
		extraPanelProvider.SetTitle("AOI Debug");
	}

	private void SetActive(bool active)
	{
	}

	private void Update(float dt)
	{
	}

	private void BuildText()
	{
	}

	private string BeautifyText(Color color, string text)
	{
		string text2 = ColorUtility.ToHtmlStringRGB(color);
		return "<color=#" + text2 + ">" + text + "</color>";
	}
}
