using System;
using System.Diagnostics;
using AzurEngine.Streaming.BRG;
using UnityEngine;

namespace Azur.Gameplay.World.BRG;

[Serializable]
public class BRGRenderData
{
	public int prefabHash;

	public int worldItemId;

	public int homeObjectBrgId;

	public BaseBRGRenderBlock baseRenderBlock;

	public BRGItemType brgItemType
	{
		get
		{
			if (worldItemId != 0)
			{
				return BRGItemType.WorldItem;
			}
			if (homeObjectBrgId != 0)
			{
				return BRGItemType.HomeObject;
			}
			return BRGItemType.None;
		}
	}

	public virtual AoiPrototype Convert2BRGNativeData(int id, InstObj instObj)
	{
		return new AoiPrototype
		{
			aoiInstObjId = id,
			instObj = instObj
		};
	}

	[Conditional("UNITY_EDITOR")]
	public virtual void OnGenerateDataStart(GameObject go)
	{
	}

	[Conditional("UNITY_EDITOR")]
	public virtual void OnHandlePerLod(int lodIndex, LODGroup lodGroup, LOD lod)
	{
	}

	[Conditional("UNITY_EDITOR")]
	public virtual void OnHandlePerRender(int lodIndex, int renderIndex, Renderer renderer)
	{
	}

	[Conditional("UNITY_EDITOR")]
	public virtual void OnSaveMaterial(int lodIndex, int materialIndex, Material mat, ref string newMatName)
	{
	}
}
