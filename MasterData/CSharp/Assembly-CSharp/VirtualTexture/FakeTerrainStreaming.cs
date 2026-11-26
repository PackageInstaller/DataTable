using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace VirtualTexture;

public class FakeTerrainStreaming
{
	public TerrainConfigs Configs;

	public Dictionary<int2, TerrainTile> TileMap = new Dictionary<int2, TerrainTile>();

	public VTObject VTObj;

	public VTConfigs VTCommonConfigs;

	public VTFinalizer Finalizer;

	public MonoFakeTerrainQuad Quad;

	public VTDemo5 Demo5;

	public void Update(Vector3 pos, HashSet<int2> newTiles, HashSet<int2> oldTiles)
	{
		if (Quad == null)
		{
			Quad = new MonoFakeTerrainQuad();
			Quad.Init();
		}
		Vector2 vector = new Vector2(pos.x, pos.z) - Configs.WorldBounds.min;
		int2 int5 = new int2(Mathf.FloorToInt(vector.x / (float)Configs.TileSizeWithBoarder), Mathf.FloorToInt(vector.y / (float)Configs.TileSizeWithBoarder));
		foreach (KeyValuePair<int2, TerrainTile> item in TileMap)
		{
			oldTiles.Add(item.Key);
		}
		for (int i = -Configs.LoadRange; i <= Configs.LoadRange; i++)
		{
			for (int j = -Configs.LoadRange; j <= Configs.LoadRange; j++)
			{
				int2 int6 = new int2(i, j);
				int2 int7 = int5 + int6;
				if (int7.x >= 0 && int7.y >= 0)
				{
					if (!TileMap.ContainsKey(int7))
					{
						newTiles.Add(int7);
					}
					oldTiles.Remove(int7);
				}
			}
		}
		foreach (int2 oldTile in oldTiles)
		{
			TileMap.get_Item(oldTile).TexObj.UnbindFromVT(VTObj);
			TileMap.Remove(oldTile);
		}
		foreach (int2 newTile in newTiles)
		{
			TileMap.set_Item(newTile, MakeTile(newTile, int5));
			TileMap.get_Item(newTile).TexObj.BindToVT(VTObj);
		}
		for (int k = -Configs.LoadRange; k <= Configs.LoadRange; k++)
		{
			for (int l = -Configs.LoadRange; l <= Configs.LoadRange; l++)
			{
				int2 int8 = new int2(k, l);
				int2 key = int5 + int8;
				if (TileMap.ContainsKey(key))
				{
					VTRenderConfigs renderQuadConfigs = TileMap.get_Item(key).RenderQuadConfigs;
					Quad.ConfigsMap.set_Item(int8, renderQuadConfigs);
					VTConfigs commonConfigs = TileMap.get_Item(key).TexObj.CommonConfigs;
					Vector4 value = new Vector4(Configs.PageNumPerTile, commonConfigs.ITTileNum, commonConfigs.PTTileNum, 0f);
					Vector4 uVInIT = TileMap.get_Item(key).TexObj.Configs.GetUVInIT(commonConfigs.ITTileNum);
					renderQuadConfigs.Block.SetVector("_UVPrm", uVInIT);
					renderQuadConfigs.Block.SetVector("_TileNums", value);
					renderQuadConfigs.Block.SetVector("_BoarderParam", commonConfigs.BoarderPrm);
				}
			}
		}
		Quad.Refresh(Demo5.IndirectionTex, Demo5.Textures[0]);
	}

	public TerrainTile MakeTile(int2 coord, int2 centerCoord)
	{
		TerrainTile terrainTile = new TerrainTile();
		terrainTile.Coord = coord;
		terrainTile.LocalCoord = coord - centerCoord;
		int tileSize = Configs.TileSize;
		Vector2 vector = Configs.WorldBounds.min + new Vector2((float)(-tileSize) * 0.5f, (float)(-tileSize) * 0.5f);
		terrainTile.WorldBounds.width = tileSize;
		terrainTile.WorldBounds.height = tileSize;
		terrainTile.WorldBounds.center = new Vector2((float)(coord.x * tileSize) + vector.x, (float)(coord.y * tileSize) + vector.y);
		terrainTile.RenderConfigs.Mat = Configs.TerrainMat;
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		terrainTile.RenderConfigs.Block = materialPropertyBlock;
		terrainTile.RenderConfigs.RenderPass = 1;
		terrainTile.RenderQuadConfigs.Mat = new Material(Configs.TerrainSampleMat);
		terrainTile.RenderQuadConfigs.Block = new MaterialPropertyBlock();
		terrainTile.RenderQuadConfigs.RenderPass = 0;
		Rect worldBounds = terrainTile.WorldBounds;
		materialPropertyBlock.SetVector("_LocalBounds", new Vector4(worldBounds.width, worldBounds.height, worldBounds.xMin, worldBounds.yMin));
		materialPropertyBlock.SetVector("_WorldBounds", new Vector4(Configs.WorldBounds.width, Configs.WorldBounds.height, Configs.WorldBounds.xMin, Configs.WorldBounds.yMin));
		terrainTile.TexObj = MakeTexObj(VTCommonConfigs, Finalizer, Configs, terrainTile, Configs.WorldBounds);
		return terrainTile;
	}

	public static VTTextureObject MakeTexObj(VTConfigs vtConfigs, VTFinalizer finalizer, TerrainConfigs configs, TerrainTile tile, Rect terrainBounds)
	{
		VTTextureObjectConfigs vTTextureObjectConfigs = new VTTextureObjectConfigs();
		vTTextureObjectConfigs.RTSize = configs.TileSizeWithBoarder;
		vTTextureObjectConfigs.TexSize = configs.PageNumPerTile * configs.TileSize;
		VTTextureObject vTTextureObject = new VTTextureObject(vtConfigs, vTTextureObjectConfigs, finalizer);
		_ = tile.RenderConfigs;
		vTTextureObject.AddRenderConfigs(EVTRenderUsage.PageTexture, tile.RenderConfigs);
		uint x = (uint)(configs.PageNumPerTile * tile.Coord.x % vtConfigs.IndirectionSize);
		uint y = (uint)(configs.PageNumPerTile * tile.Coord.y % vtConfigs.IndirectionSize);
		vTTextureObject.Offsets[0] = MortonCode.Encode(x, y);
		return vTTextureObject;
	}
}
