using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Extension;

public static class VegetationUtility
{
	public static int MaxCell = 10000;

	public static float CellSize = 4f;

	public static float HalfCellSize = 2f;

	public static int MaxVertexCountInGrid = 5000;

	public static Vector3 CellScale => new Vector3(CellSize, 0f, CellSize);

	private static (Mesh mesh, Material mat)? GetMeshAndMatByGameObject(GameObject go)
	{
		Mesh mesh = go.GetComponentInChildren<MeshFilter>()?.sharedMesh;
		Material material = go.GetComponentInChildren<Renderer>()?.sharedMaterial;
		if (mesh == null || material == null)
		{
			Debug.LogError($"写入Buffer失败，材质或网格不存在：{go}");
			return null;
		}
		return (mesh, material);
	}

	public static bool WriteVegetationBlock(GameObject go, VegetationBlock block, Vector3 pos)
	{
		(Mesh, Material)? meshAndMatByGameObject = GetMeshAndMatByGameObject(go);
		if (!meshAndMatByGameObject.HasValue)
		{
			return false;
		}
		Color white = Color.white;
		Vector4 vector = new Vector4(white.r, white.g, white.b, 0f);
		Vector4 groundColor = GetGroundColor(RenderPassEvent.AfterRenderingOpaques, pos);
		block.AddVegetation(meshAndMatByGameObject.Value.Item1, meshAndMatByGameObject.Value.Item2, pos, vector, groundColor);
		return true;
	}

	public static Vector4 GetGroundColor(RenderPassEvent _event, Vector3 pos)
	{
		SceneViewBake.BakeData cachedBakeData = SceneViewBake.Instance.GetCachedBakeData(_event);
		if (cachedBakeData != null)
		{
			Vector3 screenPos = cachedBakeData.cameraData.camera.WorldToScreenPoint(pos);
			return cachedBakeData.GetRawPixel(screenPos);
		}
		return default;
	}

	public static Vector4 GetDefaultGroundColor(Vector3 pos)
	{
		return GetGroundColor(RenderPassEvent.AfterRenderingOpaques, pos);
	}

	public static Vector4 GetGradientColor(Vector4 blendColor, Gradient gradient, float time, VegetationBlock.ColorAction action)
	{
		Vector4 result = blendColor;
		if (action == VegetationBlock.ColorAction.GradientMultiply || action == VegetationBlock.ColorAction.GradientOverlay)
		{
			result = gradient.Evaluate(time);
		}
		return result;
	}

	public static bool BrushColorToBlock(GameObject go, VegetationBlock block, Vector3 center, float radius, Vector4 mainColor, Gradient mainGradient, VegetationBlock.ColorAction mainAction, Vector4 groundColor, Gradient groundGradient, VegetationBlock.ColorAction groundAction, bool sampleGround)
	{
		(Mesh, Material)? meshAndMatByGameObject = GetMeshAndMatByGameObject(go);
		if (!meshAndMatByGameObject.HasValue)
		{
			return false;
		}
		return BrushColorToBlock(meshAndMatByGameObject.Value.Item1, meshAndMatByGameObject.Value.Item2, block, center, radius, mainColor, mainGradient, mainAction, groundColor, groundGradient, groundAction, sampleGround);
	}

	public static bool BrushColorToBlock(Mesh mesh, Material mat, VegetationBlock block, Vector3 center, float radius, Vector4 mainColor, Gradient mainGradient, VegetationBlock.ColorAction mainAction, Vector4 groundColor, Gradient groundGradient, VegetationBlock.ColorAction groundAction, bool sampleGround)
	{
		List<VegetationBlock.FilterData> datasInRange = block.GetDatasInRange(mesh, mat, center, radius);
		if ((datasInRange?.Count ?? 0) < 1)
		{
			return false;
		}
		for (int i = 0; i < datasInRange.Count; i++)
		{
			int index = datasInRange.get_Item(i).index;
			int type = datasInRange.get_Item(i).type;
			float distance = datasInRange.get_Item(i).distance;
			float4 srcMainColor = datasInRange.get_Item(i).srcMainColor;
			float4 srcGroundColor = datasInRange.get_Item(i).srcGroundColor;
			float3 posWS = datasInRange.get_Item(i).posWS;
			float4 dist = GetGradientColor(mainColor, mainGradient, distance, mainAction);
			float4 float5 = block.BlendColor(srcMainColor, dist, mainColor.w, mainAction);
			block.SetMainColor(type, index, new float3(float5.x, float5.y, float5.z));
			float4 dist2 = GetGradientColor(groundColor, groundGradient, distance, groundAction);
			float4 src = (sampleGround ? ((float4)GetGroundColor(RenderPassEvent.AfterRenderingOpaques, new Vector3(posWS.x, posWS.y, posWS.z))) : srcGroundColor);
			float4 float6 = block.BlendColor(src, dist2, groundColor.w, groundAction);
			block.SetGroundColor(type, index, new float3(float6.x, float6.y, float6.z));
		}
		return true;
	}

	public static bool DelectBufferToBlock(GameObject go, VegetationBlock block, Vector3 center, float radius, Func<Vector2, bool> checkNoise)
	{
		(Mesh, Material)? meshAndMatByGameObject = GetMeshAndMatByGameObject(go);
		if (!meshAndMatByGameObject.HasValue)
		{
			return false;
		}
		return DelectBufferToBlock(meshAndMatByGameObject.Value.Item1, meshAndMatByGameObject.Value.Item2, block, center, radius, checkNoise);
	}

	public static bool DelectBufferToBlock(Mesh mesh, Material mat, VegetationBlock block, Vector3 center, float radius, Func<Vector2, bool> checkNoise)
	{
		List<VegetationBlock.FilterData> datasInRange = block.GetDatasInRange(mesh, mat, center, radius);
		if (datasInRange == null || datasInRange.Count < 1)
		{
			return false;
		}
		foreach (IGrouping<int, VegetationBlock.FilterData> item in from d in datasInRange
			group d by d.type)
		{
			List<int> index = (from it in item
				where checkNoise(new Vector2(it.posWS.x, it.posWS.z))
				select it.index).ToList();
			block.RemoveVegetation(item.Key, index);
		}
		return true;
	}

	public static (int row, int col) GetPointCell(float3 pos)
	{
		int num = (int)(pos.z / CellSize);
		if (math.sign(pos.z) < 0f)
		{
			num--;
		}
		int num2 = (int)(pos.x / CellSize);
		if (math.sign(pos.x) < 0f)
		{
			num2--;
		}
		return (row: num, col: num2);
	}
}
