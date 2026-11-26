using UnityEngine;

namespace Azur.Gameplay.WorldPlayable;

public class JengaArchiveContributor : ArchiveContributorBase<JengaArchiveInfo>
{
	public int pendingPlacedCount;

	public ulong pendingPerfectFlags;

	public int pendingLoopEffectCount;

	public int[] pendingSculptureSpawnerIds;

	public Vector3[] pendingSculptureLocalPositions;

	protected override void OnApplyArchive(JengaArchiveInfo info)
	{
	}

	protected override bool OnRecordArchive(JengaArchiveInfo info)
	{
		info.placedCount = pendingPlacedCount;
		info.perfectFlags = pendingPerfectFlags;
		info.loopEffectCount = pendingLoopEffectCount;
		info.sculptureSpawnerIds = pendingSculptureSpawnerIds;
		info.sculptureLocalPositions = pendingSculptureLocalPositions;
		return true;
	}

	public override void OnReset()
	{
		pendingPlacedCount = 0;
		pendingPerfectFlags = 0uL;
		pendingLoopEffectCount = 0;
		pendingSculptureSpawnerIds = null;
		pendingSculptureLocalPositions = null;
		base.OnReset();
	}
}
