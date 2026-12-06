using System.ComponentModel;
using UnityEngine;
using UnityEngine.Timeline;

namespace GF.DarKov.Cutscene;

[HideInMenu]
[DisplayName("演员-瞬时置位")]
[CustomStyle("DarKovCutscene_ActorPlaceAt")]
public sealed class DarKovCutsceneMarkerActorPlaceAt : DarKovCutsceneMarkerBase
{
	public Vector3 position;

	public float yaw;

	public string anchorName = string.Empty;

	public override string TaskKey => "Actor.PlaceAt";

	public override LJEDEACNLEH RequiredCap
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	public override string DisplayTitle => "瞬时置位";

	public override void JIBALHGIGND(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		position = BLBAOLKJKLI.position.ToVector3();
		yaw = BLBAOLKJKLI.yaw;
		anchorName = ((BLBAOLKJKLI.anchorName != null) ? BLBAOLKJKLI.anchorName : string.Empty);
	}

	public override void GFNMCEJHOEN(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		BLBAOLKJKLI.position = DarKovCutsceneVec3.From(position);
		BLBAOLKJKLI.yaw = yaw;
		BLBAOLKJKLI.anchorName = anchorName;
	}
}
