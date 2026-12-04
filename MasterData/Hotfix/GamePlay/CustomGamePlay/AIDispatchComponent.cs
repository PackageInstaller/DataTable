using CSnap.Core;
using CustomGamePlay.Math;
using Entitas;
using UnityEngine;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class AIDispatchComponent : BaseComponent
{
	public Vector3 CacheCoverPosition;

	public int PatrolSplineIndex;

	public int CurIndexOfPath = -1;

	public int NextIndexOfPath = -1;

	public IDispatchRole DispatchRole { get; set; }

	public IDispatchArea Area => DispatchRole.Area;

	public IDispatchArea AssignedArea => DispatchRole.AssignedArea;

	public bool HasInitialized { get; private set; }

	public Entity OwnerEntity { get; private set; }

	public AIDispatchConfig DispatchConfig { get; private set; } = new AIDispatchConfig();

	public void SetInitialized(Entity owner)
	{
		OwnerEntity = owner;
		HasInitialized = true;
	}

	public AIDispatchComponent()
	{
		DispatchRole = new DispatchRole();
		CacheCoverPosition = AIUtility.InvalidLocation.ToVector3();
	}

	public override void OnReset()
	{
		HasInitialized = false;
		PatrolSplineIndex = 0;
		CacheCoverPosition = default;
		CurIndexOfPath = -1;
		NextIndexOfPath = -1;
	}
}
