using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Unity.Mathematics;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.FarmOneStroke;

public struct FarmOneStrokeInitData
{
	public List<FarmOneStrokeCellInit> cells;

	public int2 startGrid;

	public int2 endGrid;

	public int2 triggerAGrid;

	public int shovelInteractId;

	public string shovelInteractBtnName;

	public float shovelUiHorizontalOffsetPixels;

	public int cameraConfigIdStart;

	public int cameraConfigIdA;

	public float cameraBlendStart;

	public float cameraBlendA;

	public WorldCameraConst.EBlendStyle cameraBlendStyle;

	public string cameraAnchorStartTag;

	public string cameraAnchorATag;

	public FarmOneStrokeCameraCircleConfig cameraCircleConfig;

	public int followPetConfigId;

	public string followPetTag;

	public float followPetDistance;

	public float followPetMoveSpeed;

	public float followPetSowMoveSpeed;

	public string waterPuzzleTimelineName;

	public float waterPuzzleFallbackSeconds;

	public float effectScale_Q1;

	public float seedToGrowDelayAfterWaterSkillSeconds;

	public uint cropSeedId;

	public float seedToGrowVisualFallbackSeconds;

	public float growToMatureVisualFallbackSeconds;

	public int woodPetConfigId;

	public Vector3 woodPetSpawnLocalOffset;

	public int woodPetSpawnRotationY;

	public string entryNpcTag;

	public string finTarTag;

	public float growToMatureDelayAfterWoodSkillSeconds;

	public Action onSuccess;

	public Action onFail;

	public Action onCancel;
}
