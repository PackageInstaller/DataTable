using System.ComponentModel;
using UnityEngine.Timeline;

namespace GF.DarKov.Cutscene;

[DisplayName("镜头-归还")]
[MenuCategory("新暗区演出系统")]
[CustomStyle("DarKovCutscene_CameraRelease")]
public sealed class DarKovCutsceneClipCameraRelease : DarKovCutsceneCameraClipBase
{
	public override string TaskKey => "Camera.Release";

	public override FPHHMNIFGGA UpdateType => FPHHMNIFGGA.Clip;

	public override string DisplayTitle => "归还镜头";
}
