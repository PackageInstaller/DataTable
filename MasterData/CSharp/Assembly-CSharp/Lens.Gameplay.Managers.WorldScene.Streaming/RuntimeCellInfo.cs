using System.Runtime.InteropServices;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct RuntimeCellInfo
{
	public int si;

	public byte fL;

	public byte gL;

	public uint GetFootstepSwitchId(float height, FootstepAreaInfo info)
	{
		if (fL <= 0 || info.footPalette == null)
		{
			return 0u;
		}
		for (int num = si + fL - 1; num >= si; num--)
		{
			float num2 = FootstepAreaConstants.DecodeHeightDm(info.heightDm[num], info.baseY);
			if (Mathf.Abs(height - num2) < 0.5f)
			{
				return info.footPalette[info.idIndices[num]];
			}
		}
		return 0u;
	}

	public uint GetGrassState(float height, FootstepAreaInfo info)
	{
		if (gL <= 0 || info.grassPalette == null)
		{
			return 0u;
		}
		int num = si + fL;
		for (int num2 = num + gL - 1; num2 >= num; num2--)
		{
			float num3 = FootstepAreaConstants.DecodeHeightDm(info.heightDm[num2], info.baseY);
			if (Mathf.Abs(height - num3) < 0.5f)
			{
				return info.grassPalette[info.idIndices[num2]];
			}
		}
		return 0u;
	}
}
