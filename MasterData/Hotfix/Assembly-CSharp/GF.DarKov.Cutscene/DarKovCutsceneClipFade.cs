using System.ComponentModel;
using UnityEngine;
using UnityEngine.Timeline;

namespace GF.DarKov.Cutscene;

[DisplayName("流程-黑幕过渡")]
[CustomStyle("DarKovCutscene_Fade")]
[MenuCategory("新暗区演出系统")]
public sealed class DarKovCutsceneClipFade : DarKovCutsceneFlowClipBase
{
	[Range(0f, 1f)]
	public float alpha = 1f;

	public override string TaskKey => "Screen.Fade";

	public override FPHHMNIFGGA UpdateType => FPHHMNIFGGA.Clip;

	public override string DisplayTitle => "黑幕过渡";

	public override void JIBALHGIGND(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		alpha = BLBAOLKJKLI.alpha;
	}

	public override void GFNMCEJHOEN(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		BLBAOLKJKLI.alpha = alpha;
	}
}
