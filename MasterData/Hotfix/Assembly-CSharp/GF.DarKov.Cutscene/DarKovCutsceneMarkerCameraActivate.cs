using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.Timeline;

namespace GF.DarKov.Cutscene;

[CustomStyle("DarKovCutscene_CameraActivate")]
[DisplayName("镜头-启用镜头")]
[HideInMenu]
public sealed class DarKovCutsceneMarkerCameraActivate : DarKovCutsceneMarkerBase
{
	public ALMAEPFPMNA cameraMode;

	public float fov;

	public Vector3 position;

	public Vector3 euler;

	public string anchorName = string.Empty;

	public int followCastId;

	public int lookAtCastId;

	public override string TaskKey => "Camera.Activate";

	public override string DisplayTitle => "启用镜头";

	public int BoundCastId => cameraMode switch
	{
		ALMAEPFPMNA.LookAtActor => lookAtCastId, 
		ALMAEPFPMNA.FollowActor => followCastId, 
		_ => 0, 
	};

	public override void GFNMCEJHOEN(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		BLBAOLKJKLI.position = DarKovCutsceneVec3.From(position);
		BLBAOLKJKLI.euler = DarKovCutsceneVec3.From(euler);
		BLBAOLKJKLI.anchorName = anchorName;
		BLBAOLKJKLI.followCastId = followCastId;
		BLBAOLKJKLI.lookAtCastId = lookAtCastId;
		BLBAOLKJKLI.cameraMode = (int)cameraMode;
		BLBAOLKJKLI.fov = fov;
	}

	public override void JIBALHGIGND(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		position = BLBAOLKJKLI.position.ToVector3();
		euler = BLBAOLKJKLI.euler.ToVector3();
		anchorName = ((BLBAOLKJKLI.anchorName != null) ? BLBAOLKJKLI.anchorName : string.Empty);
		followCastId = BLBAOLKJKLI.followCastId;
		lookAtCastId = BLBAOLKJKLI.lookAtCastId;
		cameraMode = (ALMAEPFPMNA)BLBAOLKJKLI.cameraMode;
		fov = BLBAOLKJKLI.fov;
	}

	public override void FJCAJIGDLOP(List<int> NMAPONJLMBF)
	{
		if (NMAPONJLMBF != null)
		{
			if (followCastId != 0)
			{
				NMAPONJLMBF.Add(followCastId);
			}
			if (lookAtCastId != 0)
			{
				NMAPONJLMBF.Add(lookAtCastId);
			}
		}
	}
}
