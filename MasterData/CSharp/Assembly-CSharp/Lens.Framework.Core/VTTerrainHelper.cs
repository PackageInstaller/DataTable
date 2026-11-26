using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using UnityEngine.Rendering.Azur.GPUDrivenTerrain;
using VirtualTexture;
using VirtualTexture.Clipmap;

namespace Lens.Framework.Core;

public class VTTerrainHelper : IDisposable
{
	private VTObject _vtObj;

	private RVTFinalizer _rvt;

	private VTTerrainConfigs _vtTerrainConfigs;

	private Dictionary<int2, VTTerrainTile> _tileMap = new Dictionary<int2, VTTerrainTile>(9);

	private HashSet<int2> _newTiles = new HashSet<int2>(9);

	private HashSet<VTTerrainTile> _oldTiles = new HashSet<VTTerrainTile>(9);

	private Vector4 _VTPrm;

	private HashSet<MaterialPropertyBlock> _blocks = new HashSet<MaterialPropertyBlock>(9);

	private Dictionary<int, Vector4> _properties = new Dictionary<int, Vector4>();

	private bool _useClipmap;

	private ClipObject _clipmap;

	public bool UseClipmap => _useClipmap;

	public static void SyncConfigs(VTTerrainConfigs vtTerrainConfigs, GPUTerrainConfigBase terrainConfigs)
	{
		Vector3 origin = terrainConfigs.origin;
		Vector2Int size = terrainConfigs.size;
		vtTerrainConfigs.WorldBounds.xMin = origin.x;
		vtTerrainConfigs.WorldBounds.yMin = origin.z;
		vtTerrainConfigs.WorldBounds.width = size.x;
		vtTerrainConfigs.WorldBounds.height = size.y;
		vtTerrainConfigs.SectorSize = GPUTerrainConfigBase.terrainSectorSize;
		vtTerrainConfigs.RVT.TexSize = vtTerrainConfigs.VT.TileSize * vtTerrainConfigs.PageNumPerSector;
	}

	public static VTTextureObject MakeTexObj(VTConfigs vtConfigs, VTFinalizer finalizer, VTTerrainConfigs configs, VTTerrainTile tile, Rect terrainBounds)
	{
		VTTextureObjectConfigs vTTextureObjectConfigs = new VTTextureObjectConfigs();
		vTTextureObjectConfigs.RTSize = vtConfigs.TileSizeWithBoarder;
		vTTextureObjectConfigs.TexSize = configs.PageNumPerSector * vtConfigs.TileSize;
		VTTextureObject vTTextureObject = new VTTextureObject(vtConfigs, vTTextureObjectConfigs, finalizer);
		_ = tile.RenderConfigs;
		vTTextureObject.AddRenderConfigs(EVTRenderUsage.PageTexture, tile.RenderConfigs);
		uint x = (uint)(configs.PageNumPerSector * tile.Coord.x % vtConfigs.IndirectionSize);
		uint y = (uint)(configs.PageNumPerSector * tile.Coord.y % vtConfigs.IndirectionSize);
		vTTextureObject.Offsets[0] = MortonCode.Encode(x, y);
		return vTTextureObject;
	}

	public VTTerrainHelper(VTTerrainConfigs vtTerrainConfigs)
	{
		_vtTerrainConfigs = vtTerrainConfigs;
		_useClipmap = VTTerrainGlobalConfigs.UseClipmap;
		if (_useClipmap)
		{
			vtTerrainConfigs.VT.Init();
			_clipmap = new ClipObject();
			ClipConfigs configs = BuildClipConfigs(vtTerrainConfigs.VT, vtTerrainConfigs);
			_clipmap.Init(configs, vtTerrainConfigs.VT, vtTerrainConfigs.RVT, vtTerrainConfigs.WorldBounds, vtTerrainConfigs.TerrainMat, vtTerrainConfigs.TerrainFallbackMat, vtTerrainConfigs.PagePass);
			_VTPrm = _clipmap.VTPrm;
			return;
		}
		VTConfigs vT = vtTerrainConfigs.VT;
		vT.ITUseAllocator = false;
		_vtObj = new VTObject();
		_vtObj.Init(vT);
		_rvt = new RVTFinalizer(vtTerrainConfigs.VT, vtTerrainConfigs.RVT);
		int indirectionSize = vT.IndirectionSize;
		int num = _vtTerrainConfigs.SectorSize / _vtTerrainConfigs.PageNumPerSector;
		int num2 = indirectionSize * num;
		_VTPrm.x = num2;
		_VTPrm.y = num2;
		_VTPrm.z = vT.ITTileNum;
		_VTPrm.w = vT.PTTileNum;
	}

	public VTObject GetVTObject()
	{
		return _vtObj;
	}

	public VTTerrainConfigs GetVTTerrainConfigs()
	{
		return _vtTerrainConfigs;
	}

	public RVTFinalizer GetFinalizer()
	{
		return _rvt;
	}

	public ClipObject GetClipObject()
	{
		return _clipmap;
	}

	public void SetMaterialProperty(int id, Vector4 value)
	{
		_properties.set_Item(id, value);
		foreach (MaterialPropertyBlock block in _blocks)
		{
			block.SetVector(id, value);
		}
	}

	private void RefreshProperties(MaterialPropertyBlock block)
	{
		foreach (KeyValuePair<int, Vector4> property in _properties)
		{
			block.SetVector(property.Key, property.Value);
		}
	}

	public void SetMaterial(Material terrainMaterial, Material fallbackMaterial)
	{
		if (_useClipmap)
		{
			_vtTerrainConfigs.TerrainMat = terrainMaterial;
			_vtTerrainConfigs.TerrainFallbackMat = fallbackMaterial;
			_clipmap.SetMaterial(terrainMaterial, fallbackMaterial);
			return;
		}
		_vtTerrainConfigs.TerrainMat = terrainMaterial;
		_vtTerrainConfigs.TerrainFallbackMat = fallbackMaterial;
		terrainMaterial.SetTexture("_ITTex", _vtObj.IndirectionTable.Rt);
		for (int i = 0; i < _vtObj.PhysicalTable.Textures.Length; i++)
		{
			Texture2DArray value = _vtObj.PhysicalTable.Textures[i];
			terrainMaterial.SetTexture($"_PTTex{i}", value);
		}
		terrainMaterial.SetVector("_VTPrm", _VTPrm);
		terrainMaterial.SetVector("_BoarderPrm", _vtTerrainConfigs.VT.BoarderPrm);
	}

	public void RefreshSectors(List<TerrainSector> sectors)
	{
		try
		{
			if (_useClipmap)
			{
				UpdateClipmapSectorBounds(sectors);
				return;
			}
			foreach (KeyValuePair<int2, VTTerrainTile> item in _tileMap)
			{
				_oldTiles.Add(item.Value);
			}
			for (int i = 0; i < sectors.Count; i++)
			{
				TerrainSector terrainSector = sectors.get_Item(i);
				int2 int5 = new int2(terrainSector.coord.x, terrainSector.coord.y);
				if (_tileMap.TryGetValue(int5, out var value))
				{
					_oldTiles.Remove(value);
				}
				else
				{
					_newTiles.Add(int5);
				}
			}
			foreach (VTTerrainTile oldTile in _oldTiles)
			{
				oldTile.TexObj.UnbindFromVT(_vtObj);
				_tileMap.Remove(oldTile.Coord);
				_blocks.Remove(oldTile.RenderConfigs.Block);
			}
			_oldTiles.Clear();
			foreach (int2 newTile in _newTiles)
			{
				VTTerrainTile vTTerrainTile = MakeTile(newTile);
				vTTerrainTile.TexObj.BindToVT(_vtObj);
				_tileMap.set_Item(newTile, vTTerrainTile);
				RefreshProperties(vTTerrainTile.RenderConfigs.Block);
				_blocks.Add(vTTerrainTile.RenderConfigs.Block);
			}
			_newTiles.Clear();
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	private void UpdateClipmapSectorBounds(List<TerrainSector> sectors)
	{
		if (_clipmap != null && _clipmap.Configs != null)
		{
			float3 originPos = _clipmap.Configs.terrainConfigs.OriginPos;
			float4 sectorBounds = new float4(float.MaxValue, float.MaxValue, float.MinValue, float.MinValue);
			for (int i = 0; i < sectors.Count; i++)
			{
				TerrainSector terrainSector = sectors.get_Item(i);
				int2 int5 = new int2(terrainSector.coord.x, terrainSector.coord.y);
				Rect worldBounds = _vtTerrainConfigs.WorldBounds;
				float num = worldBounds.xMin + (float)(_vtTerrainConfigs.SectorSize * int5.x) - originPos.x;
				float num2 = worldBounds.yMin + (float)(_vtTerrainConfigs.SectorSize * int5.y) - originPos.z;
				float y = num + (float)_vtTerrainConfigs.SectorSize;
				float y2 = num2 + (float)_vtTerrainConfigs.SectorSize;
				sectorBounds.x = math.min(sectorBounds.x, num);
				sectorBounds.y = math.min(sectorBounds.y, num2);
				sectorBounds.z = math.max(sectorBounds.z, y);
				sectorBounds.w = math.max(sectorBounds.w, y2);
			}
			_clipmap.UpdateSectorBounds(sectorBounds);
		}
	}

	public void Update(float3 cameraPosition, bool executeImmediately = true)
	{
		if (_useClipmap)
		{
			_clipmap.Update(cameraPosition);
		}
		else
		{
			_vtObj.Update(executeImmediately);
		}
	}

	public void Dispose()
	{
		if (_useClipmap)
		{
			if (_clipmap != null)
			{
				_clipmap.Dispose();
				_clipmap = null;
			}
		}
		else
		{
			if (_vtObj == null)
			{
				return;
			}
			foreach (KeyValuePair<int2, VTTerrainTile> item in _tileMap)
			{
				item.Value.TexObj.Dispose();
			}
			_tileMap.Clear();
			_newTiles.Clear();
			_oldTiles.Clear();
			_blocks.Clear();
			if (_vtObj != null)
			{
				VTManager.Inst.UnRegist(_vtObj);
				_vtObj.Dispose();
				_vtObj = null;
			}
			_rvt.Dispose();
			_rvt = null;
			_vtTerrainConfigs = null;
		}
	}

	private VTTerrainTile MakeTile(int2 coord)
	{
		VTTerrainTile vTTerrainTile = new VTTerrainTile();
		vTTerrainTile.Coord = coord;
		Vector2 min = _vtTerrainConfigs.WorldBounds.min;
		vTTerrainTile.WorldBounds.xMin = min.x + (float)(_vtTerrainConfigs.SectorSize * coord.x);
		vTTerrainTile.WorldBounds.yMin = min.y + (float)(_vtTerrainConfigs.SectorSize * coord.y);
		vTTerrainTile.WorldBounds.width = _vtTerrainConfigs.SectorSize;
		vTTerrainTile.WorldBounds.height = _vtTerrainConfigs.SectorSize;
		Rect worldBounds = vTTerrainTile.WorldBounds;
		Rect worldBounds2 = _vtTerrainConfigs.WorldBounds;
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		materialPropertyBlock.SetVector("_LocalBounds", new Vector4(worldBounds.width, worldBounds.height, worldBounds.xMin, worldBounds.yMin));
		materialPropertyBlock.SetVector("_WorldBounds", new Vector4(worldBounds2.width, worldBounds2.height, worldBounds2.xMin, worldBounds2.yMin));
		materialPropertyBlock.SetVector("_Coord", new Vector4(coord.x, coord.y, 0f, 1f));
		vTTerrainTile.RenderConfigs.Mat = _vtTerrainConfigs.TerrainMat;
		vTTerrainTile.RenderConfigs.FallbackMat = _vtTerrainConfigs.TerrainFallbackMat;
		vTTerrainTile.RenderConfigs.Block = materialPropertyBlock;
		vTTerrainTile.RenderConfigs.RenderPass = _vtTerrainConfigs.PagePass;
		vTTerrainTile.TexObj = MakeTexObj(_vtTerrainConfigs.VT, _rvt, _vtTerrainConfigs, vTTerrainTile, worldBounds2);
		return vTTerrainTile;
	}

	public ClipMemoryStats GetClipmapMemoryStats()
	{
		if (_clipmap != null)
		{
			return _clipmap.GetMemoryStats();
		}
		return null;
	}

	private ClipConfigs BuildClipConfigs(VTConfigs vtConfigs, VTTerrainConfigs terrainConfigs)
	{
		ClipConfigs clipConfigs = new ClipConfigs
		{
			PageWorldSize = terrainConfigs.SectorSize / terrainConfigs.PageNumPerSector,
			MaxMip = vtConfigs.MaxMip,
			TileSize = vtConfigs.TileSize,
			BoarderSize = vtConfigs.BoarderSize,
			PagePhysicalSize = vtConfigs.TileSizeWithBoarder,
			PhysicalTextureSize = vtConfigs.PhysicalSize,
			Formats = vtConfigs.Formats,
			terrainConfigs = 
			{
				SectorSize = terrainConfigs.SectorSize,
				OriginPos = new float3(terrainConfigs.WorldBounds.xMin, 0f, terrainConfigs.WorldBounds.yMin)
			}
		};
		ClipmapSupplementConfigs clipmapSupplement = terrainConfigs.ClipmapSupplement;
		clipConfigs.MaxPagePerFrame = clipmapSupplement.MaxPagePerFrame;
		clipConfigs.UseAtlas = clipmapSupplement.UseAtlas;
		clipConfigs.AtlasGridSize = clipmapSupplement.AtlasGridSize;
		clipConfigs.ITComputeShader = clipmapSupplement.ITComputeShader;
		clipConfigs.DefaultLoadRange = clipmapSupplement.DefaultLoadRange;
		clipConfigs.OverrideLoadRanges = clipmapSupplement.OverrideLoadRanges;
		clipConfigs.UseFullValidate = clipmapSupplement.UseFullValidate;
		clipConfigs.ITUpdateMode = clipmapSupplement.ITUpdateMode;
		clipConfigs.AutoRebuildAccumulatedThreshold = clipmapSupplement.AutoRebuildAccumulatedThreshold;
		clipConfigs.AutoRebuildFrameThreshold = clipmapSupplement.AutoRebuildFrameThreshold;
		clipConfigs.SkipMips = ((clipmapSupplement.SkipMips != null && clipmapSupplement.SkipMips.Count > 0) ? new List<int>(clipmapSupplement.SkipMips) : null);
		clipConfigs.FinalizerIdleThreshold = clipmapSupplement.FinalizerIdleThreshold;
		return clipConfigs;
	}
}
