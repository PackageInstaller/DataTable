using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class CollectProperty : BaseProperty
{
	public bool haveHitPoint;

	public Vector3 hitPoint;

	public int collectEntityId;

	public int targetGuid;

	public ECollectType collectType;

	public bool slidingMove;

	public int weaponId;

	public Vector3 destination;

	public bool collectComplete;

	public void SetHaveHitPoint(bool haveHitPoint)
	{
		this.haveHitPoint = haveHitPoint;
	}

	public void SetHitPoint(Vector3 hitPoint)
	{
		this.hitPoint = hitPoint;
	}

	public void SetCollectEntityId(int collectEntityId)
	{
		this.collectEntityId = collectEntityId;
	}

	public void SetTargetGuid(int targetGuid)
	{
		this.targetGuid = targetGuid;
	}

	public void SetCollectType(ECollectType collectType)
	{
		this.collectType = collectType;
	}

	public void SetSlidingMove(bool slidingMove)
	{
		this.slidingMove = slidingMove;
	}

	public void SetWeaponId(int weaponId)
	{
		this.weaponId = weaponId;
	}

	public void SetDestination(Vector3 destination)
	{
		this.destination = destination;
	}

	public void SetCollectComplete(bool collectComplete)
	{
		this.collectComplete = collectComplete;
	}

	public override void OnReset()
	{
		base.OnReset();
		hitPoint = Vector3.zero;
		haveHitPoint = false;
		collectEntityId = 0;
		targetGuid = 0;
		collectType = ECollectType.None;
		slidingMove = false;
		weaponId = 0;
		destination = Vector3.zero;
		collectComplete = false;
	}
}
