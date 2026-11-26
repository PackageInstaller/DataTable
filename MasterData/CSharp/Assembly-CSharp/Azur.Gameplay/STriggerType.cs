using System.Collections.Generic;

namespace Azur.Gameplay;

public class STriggerType
{
	public const string PanelOpenAudio = "panelOpenAudio";

	public const string PanelBgmAudio = "panelBgmAudio";

	public const string PanelCloseAudio = "panelCloseAudio";

	public const string PanelStateAudio = "panelStateAudio";

	public const string ButtonClickAudio = "buttonClickAudio";

	public const string ButtonDoubleClickAudio = "buttonDoubleClickAudio";

	public const string ButtonDownAudio = "buttonDownAudio";

	public const string ButtonEnterAudio = "buttonEnterAudio";

	public const string ButtonExitAudio = "buttonExitAudio";

	public const string ButtonLongClickAudio = "buttonLongClickAudio";

	public const string ButtonLongPressAudio = "buttonLongPressAudio";

	public const string ToggleDownAudio = "toggleDownAudio";

	public const string ToggleEnterAudio = "toggleEnterAudio";

	public const string ToggleExitAudio = "toggleExitAudio";

	private static readonly Dictionary<string, string> audioDefault = new Dictionary<string, string>
	{
		["buttonClickAudio"] = "Play_SFX_System_UI_General_Click",
		["buttonDoubleClickAudio"] = "",
		["buttonDownAudio"] = "Play_SFX_System_UI_General_Click",
		["buttonEnterAudio"] = "",
		["buttonExitAudio"] = "",
		["buttonLongClickAudio"] = "",
		["buttonLongPressAudio"] = "",
		["panelBgmAudio"] = "",
		["panelCloseAudio"] = "Play_SFX_System_UI_General_Frame_Close",
		["panelOpenAudio"] = "Play_SFX_System_UI_General_Frame_Open",
		["toggleDownAudio"] = "Play_SFX_System_UI_General_Click",
		["toggleEnterAudio"] = "",
		["toggleExitAudio"] = ""
	};

	public static string GetDefault(string trigger)
	{
		audioDefault.TryGetValue(trigger, out var value);
		return value;
	}
}
