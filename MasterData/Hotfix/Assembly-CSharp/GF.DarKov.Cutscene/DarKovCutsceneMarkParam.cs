using System;
using System.Collections.Generic;

namespace GF.DarKov.Cutscene;

[Serializable]
public sealed class DarKovCutsceneMarkParam
{
	public bool visible = true;

	public bool win = true;

	public bool holdTimeline;

	public bool frozen = true;

	public bool skipExit;

	public uint encounterId;

	public int encounterAction;

	public float fireDelay;

	public float flightSeconds = 0.1f;

	public string reactionClip;

	public int reactionLayer;

	public bool deathReaction;

	public float yaw;

	public float speed;

	public int speedGear;

	public float alpha = 1f;

	public float fadeSeconds;

	public int layerIndex;

	public int targetCastId;

	public int followCastId;

	public int lookAtCastId;

	public int ease = 1;

	public int cameraMode;

	public float fov;

	public uint avgId;

	public string anchorName;

	public string clipName;

	public string signal;

	public DarKovCutsceneVec3 position;

	public DarKovCutsceneVec3 euler;

	public DarKovCutsceneVec3 target;

	public List<DarKovCutsceneWaypoint> waypoints = new List<DarKovCutsceneWaypoint>();

	public List<DarKovCutsceneCameraPoint> points = new List<DarKovCutsceneCameraPoint>();
}
