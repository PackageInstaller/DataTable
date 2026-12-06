using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.Timeline;

namespace GF.DarKov.Cutscene;

[CustomStyle("DarKovCutscene_ActorMoveTo")]
[MenuCategory("新暗区演出系统")]
[DisplayName("演员-移动到点")]
public sealed class DarKovCutsceneClipActorMoveTo : DarKovCutsceneActorClipBase
{
	public Vector3 target;

	public List<Vector3> waypoints = new List<Vector3>();

	public float speed;

	public string anchorName = string.Empty;

	public int speedGear;

	public bool holdTimeline;

	public override string TaskKey => "Actor.MoveTo";

	public override FPHHMNIFGGA UpdateType
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	public override LJEDEACNLEH RequiredCap
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override string DisplayTitle => "移动到点";

	public override void JIBALHGIGND(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		target = BLBAOLKJKLI.target.ToVector3();
		speed = BLBAOLKJKLI.speed;
		anchorName = ((BLBAOLKJKLI.anchorName != null) ? BLBAOLKJKLI.anchorName : string.Empty);
		speedGear = BLBAOLKJKLI.speedGear;
		holdTimeline = BLBAOLKJKLI.holdTimeline;
		if (waypoints == null)
		{
			waypoints = new List<Vector3>();
		}
		waypoints.Clear();
		int num = 0;
		while (BLBAOLKJKLI.waypoints != null && num < BLBAOLKJKLI.waypoints.Count)
		{
			DarKovCutsceneWaypoint darKovCutsceneWaypoint = BLBAOLKJKLI.waypoints.get_Item(num);
			if (darKovCutsceneWaypoint != null)
			{
				waypoints.Add(darKovCutsceneWaypoint.p.ToVector3());
			}
			num++;
		}
	}

	public override bool PFOKMMGMFHF(DarKovCutsceneCastEntry CPKFOMPAIPO, out string MOCNOCHBIGD)
	{
		if (CPKFOMPAIPO != null && CPKFOMPAIPO.layer == INAFPMBCJEN.Spawn && speed <= 0f && CPKFOMPAIPO.actorSource != EHMENGELHLJ.Character)
		{
			MOCNOCHBIGD = "表演替身的走位速度为 0 且不是人形来源,取不到档位速度,不会移动也不会到点";
			return false;
		}
		MOCNOCHBIGD = string.Empty;
		return true;
	}

	public override void GFNMCEJHOEN(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		BLBAOLKJKLI.target = DarKovCutsceneVec3.From(target);
		BLBAOLKJKLI.speed = speed;
		BLBAOLKJKLI.anchorName = anchorName;
		BLBAOLKJKLI.speedGear = speedGear;
		BLBAOLKJKLI.holdTimeline = holdTimeline;
		BLBAOLKJKLI.waypoints.Clear();
		if (waypoints != null)
		{
			for (int i = 0; i < waypoints.Count; i++)
			{
				BLBAOLKJKLI.waypoints.Add(new DarKovCutsceneWaypoint
				{
					p = DarKovCutsceneVec3.From(waypoints.get_Item(i))
				});
			}
		}
	}
}
