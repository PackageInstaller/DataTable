using System.ComponentModel;
using UnityEngine.Timeline;

namespace GF.DarKov.Cutscene;

[HideInMenu]
[DisplayName("流程-上报本关结算")]
[CustomStyle("DarKovCutscene_Signal")]
public sealed class DarKovCutsceneMarkerFinishStage : DarKovCutsceneMarkerBase
{
	public bool win = true;

	public override string TaskKey => "Flow.FinishStage";

	public override string DisplayTitle
	{
		get
		{
			if (!win)
			{
				return "上报结算:失败";
			}
			return "上报结算:通关";
		}
	}

	public override void JIBALHGIGND(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		win = BLBAOLKJKLI.win;
	}

	public override void GFNMCEJHOEN(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		BLBAOLKJKLI.win = win;
	}
}
