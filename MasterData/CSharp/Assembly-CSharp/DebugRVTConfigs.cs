using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DebugRVTConfigs
{
	public int TexSize;

	public int TileSize;

	public int Boarder;

	public int PTTileNum;

	public int ITMin;

	public int ITMax;

	public ComputeShader CompressShader;

	public Material RenderPageMaterial;

	public int ShaderPass;

	public List<Material> FeedbackMaterials = new List<Material>();

	public List<Renderer> FeedbackRenderers = new List<Renderer>();

	public int RealTileSize => TileSize + Boarder * 2;

	public int PTSize => PTTileNum * (TileSize + Boarder * 2);
}
