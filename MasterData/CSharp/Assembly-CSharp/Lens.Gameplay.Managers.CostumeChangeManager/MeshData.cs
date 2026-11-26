using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class MeshData
{
	public string meshName;

	public Mesh mesh;

	[Obsolete("等待使用工具全部替换和删除")]
	public Material material;

	public Material[] materials;

	public int shadowPassIndex;

	public bool hasShadows;

	public BoneData[] bones;

	public int[] useBoneHashes;

	public bool isMaterialValid
	{
		get
		{
			if (!material)
			{
				if (materials != null && materials.Length != 0)
				{
					return !(materials[0] != null);
				}
				return true;
			}
			return false;
		}
	}

	public void RefreshShadow()
	{
		if (materials == null)
		{
			shadowPassIndex = 0;
		}
		else
		{
			for (int i = 0; i < materials.Length; i++)
			{
				int num = materials[i].FindPass("ShadowCaster");
				if (num >= 0)
				{
					shadowPassIndex = num;
					break;
				}
			}
		}
		hasShadows = shadowPassIndex >= 0;
	}
}
