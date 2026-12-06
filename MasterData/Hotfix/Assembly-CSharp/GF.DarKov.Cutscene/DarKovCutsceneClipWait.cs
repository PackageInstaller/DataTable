using System.ComponentModel;
using UnityEngine.Timeline;

namespace GF.DarKov.Cutscene;

[MenuCategory("新暗区演出系统")]
[CustomStyle("DarKovCutscene_Wait")]
[DisplayName("流程-等待")]
public sealed class DarKovCutsceneClipWait : DarKovCutsceneFlowClipBase
{
	public override string TaskKey => "Flow.Wait";

	public override FPHHMNIFGGA UpdateType => FPHHMNIFGGA.Clip;

	public override string DisplayTitle => "等待";
}
