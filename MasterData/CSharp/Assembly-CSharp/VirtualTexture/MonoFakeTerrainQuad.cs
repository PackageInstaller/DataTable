using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace VirtualTexture;

public class MonoFakeTerrainQuad
{
	public Dictionary<int2, VTRenderConfigs> ConfigsMap = new Dictionary<int2, VTRenderConfigs>();

	public List<MeshRenderer> Renderers = new List<MeshRenderer>();

	public GameObject Root;

	public List<GameObject> Children = new List<GameObject>();

	public void Refresh(Texture IT, Texture PT)
	{
		int num = 0;
		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				int2 key = new int2(i, j);
				VTRenderConfigs vTRenderConfigs = ConfigsMap.get_Item(key);
				vTRenderConfigs.Mat.SetPass(vTRenderConfigs.RenderPass);
				vTRenderConfigs.Mat.SetTexture("_MainTex", PT);
				vTRenderConfigs.Mat.SetTexture("_ITTex", IT);
				Renderers.get_Item(num).sharedMaterial = vTRenderConfigs.Mat;
				Renderers.get_Item(num).SetPropertyBlock(vTRenderConfigs.Block);
				num++;
			}
		}
	}

	public void Init()
	{
		if (null == Root)
		{
			Root = new GameObject("TerrainRoot");
		}
		Children.Clear();
		Renderers.Clear();
		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				int2 int5 = new int2(i, j);
				GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
				gameObject.name = int5.ToString();
				gameObject.transform.SetParent(Root.transform, worldPositionStays: false);
				gameObject.transform.localPosition = new Vector3(int5.x, int5.y, 0f);
				Children.Add(gameObject);
				Renderers.Add(gameObject.GetComponentInChildren<MeshRenderer>());
			}
		}
	}
}
