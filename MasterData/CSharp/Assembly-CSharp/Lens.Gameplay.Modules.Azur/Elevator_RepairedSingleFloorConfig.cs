using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class Elevator_RepairedSingleFloorConfig
{
	public int floorIndex;

	public Vector3 floorPosition;

	public GameObject callInteractPoint;

	public int callConfigId = 4110;

	public List<Elevator_AnimationPlayPair> callAnimationPlayPairList = new List<Elevator_AnimationPlayPair>();

	public string callAudioName = "Play_SFX_World_GPO_Facility_Handle";

	public List<GameObject> scanLightRootList;

	public List<Renderer> scanLightRendererList = new List<Renderer>();

	public GameObject moveInteractPoint;

	public List<Elevator_AnimationPlayPair> moveAnimationPlayPairList = new List<Elevator_AnimationPlayPair>();

	public string moveAudioName = string.Empty;

	public GameObject moveAudioSourcePoint;

	private Elevator_AnimationPlayPair CustomAddCallAnimationPlayPair()
	{
		return new Elevator_AnimationPlayPair
		{
			animationPlayer = null,
			animationName = "anim_elevator_01_Call"
		};
	}

	private Elevator_AnimationPlayPair CustomAddMoveAnimationPlayPair()
	{
		return new Elevator_AnimationPlayPair
		{
			animationPlayer = null,
			animationName = "anim_elevator_01_Move"
		};
	}
}
