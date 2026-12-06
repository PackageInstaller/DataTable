using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine.Timeline;

namespace GF.DarKov.Cutscene;

[DisplayName("镜头-运镜")]
[MenuCategory("新暗区演出系统")]
[CustomStyle("DarKovCutscene_CameraMove")]
public sealed class DarKovCutsceneClipCameraMove : DarKovCutsceneCameraClipBase
{
	public List<DarKovCutsceneCameraPosePoint> points = new List<DarKovCutsceneCameraPosePoint>();

	public ANENOMHFKMJ ease = ANENOMHFKMJ.Smooth;

	public ALMAEPFPMNA cameraMode;

	public override string TaskKey => "Camera.Move";

	public override FPHHMNIFGGA UpdateType => FPHHMNIFGGA.Clip;

	public override string DisplayTitle => "运镜(" + ((points != null) ? points.Count : 0) + "点)";

	public override void JIBALHGIGND(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		ease = (ANENOMHFKMJ)BLBAOLKJKLI.ease;
		cameraMode = (ALMAEPFPMNA)BLBAOLKJKLI.cameraMode;
		if (points == null)
		{
			points = new List<DarKovCutsceneCameraPosePoint>();
		}
		points.Clear();
		if (BLBAOLKJKLI.points == null)
		{
			return;
		}
		for (int i = 0; i < BLBAOLKJKLI.points.Count; i++)
		{
			DarKovCutsceneCameraPoint darKovCutsceneCameraPoint = BLBAOLKJKLI.points.get_Item(i);
			if (darKovCutsceneCameraPoint != null)
			{
				DarKovCutsceneCameraPosePoint darKovCutsceneCameraPosePoint = new DarKovCutsceneCameraPosePoint();
				darKovCutsceneCameraPosePoint.t = darKovCutsceneCameraPoint.t;
				darKovCutsceneCameraPosePoint.position = darKovCutsceneCameraPoint.position.ToVector3();
				darKovCutsceneCameraPosePoint.euler = darKovCutsceneCameraPoint.euler.ToVector3();
				darKovCutsceneCameraPosePoint.anchorName = ((darKovCutsceneCameraPoint.anchorName != null) ? darKovCutsceneCameraPoint.anchorName : string.Empty);
				darKovCutsceneCameraPosePoint.fov = darKovCutsceneCameraPoint.fov;
				points.Add(darKovCutsceneCameraPosePoint);
			}
		}
	}

	public override void GFNMCEJHOEN(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		BLBAOLKJKLI.ease = (int)ease;
		BLBAOLKJKLI.cameraMode = (int)cameraMode;
		BLBAOLKJKLI.points.Clear();
		if (points == null)
		{
			return;
		}
		for (int i = 0; i < points.Count; i++)
		{
			DarKovCutsceneCameraPosePoint darKovCutsceneCameraPosePoint = points.get_Item(i);
			if (darKovCutsceneCameraPosePoint != null)
			{
				BLBAOLKJKLI.points.Add(new DarKovCutsceneCameraPoint
				{
					t = darKovCutsceneCameraPosePoint.t,
					position = DarKovCutsceneVec3.From(darKovCutsceneCameraPosePoint.position),
					euler = DarKovCutsceneVec3.From(darKovCutsceneCameraPosePoint.euler),
					anchorName = darKovCutsceneCameraPosePoint.anchorName,
					fov = darKovCutsceneCameraPosePoint.fov
				});
			}
		}
	}
}
