using System.ComponentModel;
using UnityEngine.Timeline;

namespace GF.DarKov.Cutscene;

[DisplayName("流程-业务信号")]
[HideInMenu]
[CustomStyle("DarKovCutscene_Signal")]
public sealed class DarKovCutsceneMarkerSignal : DarKovCutsceneMarkerBase
{
	public string signal = string.Empty;

	public override string TaskKey => "Flow.Signal";

	public override string DisplayTitle
	{
		get
		{
			if (!string.IsNullOrEmpty(signal))
			{
				return "信号:" + signal;
			}
			return "业务信号";
		}
	}

	public override void GFNMCEJHOEN(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		BLBAOLKJKLI.signal = signal;
	}

	public override void JIBALHGIGND(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		signal = ((BLBAOLKJKLI.signal != null) ? BLBAOLKJKLI.signal : string.Empty);
	}
}
