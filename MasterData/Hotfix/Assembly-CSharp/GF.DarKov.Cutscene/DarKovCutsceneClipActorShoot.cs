using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.Timeline;

namespace GF.DarKov.Cutscene;

[MenuCategory("新暗区演出系统")]
[DisplayName("演员-射击")]
public sealed class DarKovCutsceneClipActorShoot : DarKovCutsceneActorClipBase
{
	public string clipName = string.Empty;

	public int layerIndex;

	public float fadeSeconds;

	public int targetCastId;

	public Vector3 target = Vector3.zero;

	public float fireDelay;

	public float flightSeconds = 0.1f;

	public string reactionClip = string.Empty;

	public int reactionLayer;

	public bool deathReaction;

	public override string TaskKey => "Actor.Shoot";

	public override FPHHMNIFGGA UpdateType
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	public override string DisplayTitle => "演员-射击";

	public override LJEDEACNLEH RequiredCap => LJEDEACNLEH.Shoot;

	public override void GFNMCEJHOEN(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		BLBAOLKJKLI.clipName = clipName;
		BLBAOLKJKLI.layerIndex = layerIndex;
		BLBAOLKJKLI.fadeSeconds = fadeSeconds;
		BLBAOLKJKLI.targetCastId = targetCastId;
		BLBAOLKJKLI.target = DarKovCutsceneVec3.From(target);
		BLBAOLKJKLI.fireDelay = fireDelay;
		BLBAOLKJKLI.flightSeconds = flightSeconds;
		BLBAOLKJKLI.reactionClip = reactionClip;
		BLBAOLKJKLI.reactionLayer = reactionLayer;
		BLBAOLKJKLI.deathReaction = deathReaction;
	}

	public override void JIBALHGIGND(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		clipName = BLBAOLKJKLI.clipName;
		layerIndex = BLBAOLKJKLI.layerIndex;
		fadeSeconds = BLBAOLKJKLI.fadeSeconds;
		targetCastId = BLBAOLKJKLI.targetCastId;
		target = BLBAOLKJKLI.target.ToVector3();
		fireDelay = BLBAOLKJKLI.fireDelay;
		flightSeconds = BLBAOLKJKLI.flightSeconds;
		reactionClip = BLBAOLKJKLI.reactionClip;
		reactionLayer = BLBAOLKJKLI.reactionLayer;
		deathReaction = BLBAOLKJKLI.deathReaction;
	}

	public override bool PFOKMMGMFHF(DarKovCutsceneCastEntry CPKFOMPAIPO, out string MOCNOCHBIGD)
	{
		MOCNOCHBIGD = string.Empty;
		return true;
	}

	public override void FJCAJIGDLOP(List<int> NMAPONJLMBF)
	{
		DarKovCutsceneClipBase.FJCOOAOCCFF(NMAPONJLMBF, targetCastId);
	}
}
