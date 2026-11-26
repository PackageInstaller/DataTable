using System;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Unity.Mathematics;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.FarmOneStroke;

public struct FarmOneStrokeKiBoInit
{
	public int petConfigId;

	public string petTag;

	public float followDistance;

	public float followMoveSpeed;

	public float sowMoveSpeed;

	public string waterPuzzleTimelineName;

	public float waterPuzzleFallbackSeconds;

	public float waterPuzzleEffectScale;

	public float seedToGrowDelayAfterWaterSkillSeconds;

	public float seedToGrowVisualFallbackSeconds;

	public PlayableUnit playableUnit;

	public Transform playerTransform;

	public Func<int2, Vector3> getGridCenter;

	public Func<int2, string> getGridTag;

	public Func<int2, EntityHandle> getFieldEntity;

	public Func<int2, bool> hasSeedPendingWatering;

	public Action<GameObject> onWateringStarted;

	public Action<int2, Action<bool>> onFieldSeedToGrowVisual;

	public Action<int2> onFieldGrowConfirmed;

	public Func<int2> getLatestLegalGrid;

	public Func<EFarmPlayerActionState> getPlayerState;
}
