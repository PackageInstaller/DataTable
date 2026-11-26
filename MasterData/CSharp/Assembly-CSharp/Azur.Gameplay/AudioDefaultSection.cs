using System;

namespace Azur.Gameplay;

[Serializable]
public struct AudioDefaultSection
{
	public string buttonClickAudio { get; set; }

	public string buttonDoubleClickAudio { get; set; }

	public string buttonDownAudio { get; set; }

	public string buttonEnterAudio { get; set; }

	public string buttonExitAudio { get; set; }

	public string buttonLongClickAudio { get; set; }

	public string buttonLongPressAudio { get; set; }

	public string panelBgmAudio { get; set; }

	public string panelCloseAudio { get; set; }

	public string panelOpenAudio { get; set; }

	public string toggleDownAudio { get; set; }

	public string toggleEnterAudio { get; set; }

	public string toggleExitAudio { get; set; }
}
