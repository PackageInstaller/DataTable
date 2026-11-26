using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

public class FootstepAreaBlock : BaseCacheData<FootstepAreaBlock>
{
	public int blockID;

	public FootstepAreaInfo footstepAreaInfo;

	public uint cellBinaryOffset;

	public uint cellBinaryLength;

	public uint GetFootstepIndex(Vector3 pos)
	{
		if (footstepAreaInfo == null)
		{
			return 0u;
		}
		if (footstepAreaInfo.runtimeCellInfos != null)
		{
			RuntimeCellInfo? runtimeStepCell = GetRuntimeStepCell(pos);
			if (runtimeStepCell.HasValue)
			{
				return runtimeStepCell.Value.GetFootstepSwitchId(pos.y, footstepAreaInfo);
			}
			return 0u;
		}
		return GetStepCell(pos)?.GetFootstepSwitchId(pos.y) ?? 0;
	}

	public uint GetGrassIndex(Vector3 pos)
	{
		if (footstepAreaInfo == null)
		{
			return 0u;
		}
		if (footstepAreaInfo.runtimeCellInfos != null)
		{
			RuntimeCellInfo? runtimeStepCell = GetRuntimeStepCell(pos);
			if (runtimeStepCell.HasValue)
			{
				return runtimeStepCell.Value.GetGrassState(pos.y, footstepAreaInfo);
			}
			return 0u;
		}
		return GetStepCell(pos)?.GetGrassState(pos.y) ?? 0;
	}

	public void OnDrawGizmos()
	{
	}

	public void Clear()
	{
		footstepAreaInfo = null;
	}

	private CellInfo GetStepCell(Vector3 pos)
	{
		CellInfo[] array = footstepAreaInfo?.cellInfos;
		if (array != null)
		{
			int blockIndex = FootstepAreaConstants.GetBlockIndex(blockID, pos, FootstepAreaConstants.baseBlockSize);
			if (blockIndex >= 0 && blockIndex < array.Length)
			{
				return array[blockIndex];
			}
		}
		return null;
	}

	private RuntimeCellInfo? GetRuntimeStepCell(Vector3 pos)
	{
		RuntimeCellInfo[] array = footstepAreaInfo?.runtimeCellInfos;
		if (array != null)
		{
			int blockIndex = FootstepAreaConstants.GetBlockIndex(blockID, pos, FootstepAreaConstants.baseBlockSize);
			if (blockIndex >= 0 && blockIndex < array.Length)
			{
				return array[blockIndex];
			}
		}
		return null;
	}
}
