using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class DelayTipData : UIOptions
{
	public int Delay { get; set; }

	public string Forward { get; set; }

	public string Backward { get; set; }

	public Action OnClose { get; set; }

	public new uint objIndex { get; set; }

	public new int version { get; set; }

	public new void OnReset()
	{
		Delay = 0;
		Forward = string.Empty;
		Backward = string.Empty;
		OnClose = null;
	}
}
