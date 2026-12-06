using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine.Timeline;

namespace GF.DarKov.Cutscene;

[DisplayName("演员-转向")]
[MenuCategory("新暗区演出系统")]
[CustomStyle("DarKovCutscene_ActorFace")]
public sealed class DarKovCutsceneClipActorFace : DarKovCutsceneActorClipBase
{
	public float yaw;

	public int targetCastId;

	public override string TaskKey => "Actor.Face";

	public override FPHHMNIFGGA UpdateType => FPHHMNIFGGA.Clip;

	public override LJEDEACNLEH RequiredCap
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public override string DisplayTitle
	{
		get
		{
			if (targetCastId != 0)
			{
				return "转向演员 " + targetCastId;
			}
			return "转向";
		}
	}

	public override void FJCAJIGDLOP(List<int> NMAPONJLMBF)
	{
		DarKovCutsceneClipBase.FJCOOAOCCFF(NMAPONJLMBF, targetCastId);
	}

	public override void JIBALHGIGND(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		yaw = BLBAOLKJKLI.yaw;
		targetCastId = BLBAOLKJKLI.targetCastId;
	}

	public override void GFNMCEJHOEN(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		BLBAOLKJKLI.yaw = yaw;
		BLBAOLKJKLI.targetCastId = targetCastId;
	}
}
