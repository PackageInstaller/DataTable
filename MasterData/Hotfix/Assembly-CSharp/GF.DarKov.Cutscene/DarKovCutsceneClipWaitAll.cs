using System.ComponentModel;
using UnityEngine.Timeline;

namespace GF.DarKov.Cutscene;

[DisplayName("流程-同步点")]
[MenuCategory("新暗区演出系统")]
[CustomStyle("DarKovCutscene_WaitAll")]
public sealed class DarKovCutsceneClipWaitAll : DarKovCutsceneFlowClipBase
{
	public override string TaskKey => "Flow.WaitAll";

	public override FPHHMNIFGGA UpdateType
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	public override string DisplayTitle => "同步点";

	public override bool PFOKMMGMFHF(DarKovCutsceneCastEntry CPKFOMPAIPO, out string MOCNOCHBIGD)
	{
		MOCNOCHBIGD = string.Empty;
		return true;
	}
}
