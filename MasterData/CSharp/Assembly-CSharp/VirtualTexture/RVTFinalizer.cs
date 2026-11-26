using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace VirtualTexture;

public class RVTFinalizer : VTFinalizer
{
	private class ShaderIDS
	{
		public static int _UVPrmID = Shader.PropertyToID("_UVPrm");
	}

	private VTConfigs _commonConfigs;

	private VTData _data;

	private new RVTConfigs _configs;

	private Material _genRTMaterial;

	private RenderTexture[] _rt;

	private RenderTargetIdentifier[] _rtIds;

	private VTEncoder _encoder;

	private RenderTexture[] _atlasRT;

	private RenderTargetIdentifier[] _atlasRTIds;

	private VTEncoder _atlasEncoder;

	private int _currentAtlasGridSize;

	private List<int> _validPages = new List<int>();

	private HashSet<Action<CommandBuffer>> _updatedActions = new HashSet<Action<CommandBuffer>>();

	public RVTConfigs Configs => _configs;

	public RenderTexture[] EncoderBuffers => _encoder.EncoderBuffers;

	public RVTFinalizer(VTConfigs commonConfigs, RVTConfigs configs)
	{
		_commonConfigs = commonConfigs;
		_data = _commonConfigs.Data;
		_configs = configs ?? throw new ArgumentNullException("configs");
		_pendingSet = _commonConfigs.Data.FeedbackOutput;
		_configs.RTSize = new int2(commonConfigs.TileSizeWithBoarder, commonConfigs.TileSizeWithBoarder);
		_configs.TileNum = new int2(_configs.TexSize.x / _commonConfigs.TileSize, _configs.TexSize.y / _commonConfigs.TileSize);
		int mipmapCount = VTUtils.GetMipmapCount(_configs.TileNum.x, _configs.TileNum.y);
		_configs.MaxMip = mipmapCount - 1;
		_offsetsInIT = new int[mipmapCount];
		_configs.IsMobile = commonConfigs.UseMobileFormats;
		GraphicsFormat[] formats = _commonConfigs.Formats;
		InitRT(formats);
		_encoder = new VTEncoder();
		_encoder.Init(configs.CompressShader, commonConfigs.UseMobileFormats, _commonConfigs.Formats, _rt, _configs.RTSize.x, _configs.RTSize.y, _configs.EnableEncoderOptimized);
	}

	private void InitRT(GraphicsFormat[] formats)
	{
		int num = formats.Length;
		_rt = new RenderTexture[num];
		_rtIds = new RenderTargetIdentifier[num];
		for (int i = 0; i < num; i++)
		{
			_rt[i] = GetRT(formats[i]);
			_rtIds[i] = new RenderTargetIdentifier(_rt[i]);
		}
	}

	public int GetGroupCount(int layer)
	{
		return _encoder.GetGroupCount(layer);
	}

	private static Vector4 GetUVPrm(int2 localCoord, int2 tileSize, int2 texSize, int boarder, int mip)
	{
		texSize.x >>= mip;
		texSize.y >>= mip;
		int num = localCoord.x * tileSize.x - boarder;
		int num2 = boarder * 2 + tileSize.x;
		int num3 = localCoord.y * tileSize.y - boarder;
		int num4 = boarder * 2 + tileSize.y;
		float num5 = texSize.x;
		float num6 = texSize.y;
		return new Vector4((float)num2 / num5, (float)num4 / num6, (float)num / num5, (float)num3 / num6);
	}

	private void EnsureAtlasResources(int pageCount)
	{
		int value = Mathf.CeilToInt(Mathf.Sqrt(pageCount));
		value = Mathf.Clamp(value, 1, 4);
		if (value != _currentAtlasGridSize)
		{
			DisposeAtlasResources();
			_currentAtlasGridSize = value;
			int width = _configs.RTSize.x * value;
			int height = _configs.RTSize.y * value;
			GraphicsFormat[] formats = _commonConfigs.Formats;
			_atlasRT = new RenderTexture[formats.Length];
			_atlasRTIds = new RenderTargetIdentifier[formats.Length];
			for (int i = 0; i < formats.Length; i++)
			{
				_atlasRT[i] = new RenderTexture(width, height, (i == 0) ? 24 : 0)
				{
					graphicsFormat = GraphicsFormat.R8G8B8A8_UNorm,
					enableRandomWrite = true,
					name = $"VT Atlas RT {i}"
				};
				_atlasRT[i].Create();
				_atlasRTIds[i] = new RenderTargetIdentifier(_atlasRT[i]);
			}
			if (_commonConfigs.UseCompress)
			{
				_atlasEncoder = new VTEncoder();
				_atlasEncoder.Init(_configs.CompressShader, _commonConfigs.UseMobileFormats, _commonConfigs.Formats, _atlasRT, width, height, _configs.EnableEncoderOptimized);
			}
		}
	}

	private void DisposeAtlasResources()
	{
		if (_atlasRT != null)
		{
			for (int i = 0; i < _atlasRT.Length; i++)
			{
				if (_atlasRT[i] != null)
				{
					_atlasRT[i].Release();
					_atlasRT[i] = null;
				}
			}
			_atlasRT = null;
			_atlasRTIds = null;
		}
		if (_atlasEncoder != null)
		{
			_atlasEncoder.Dispose();
			_atlasEncoder = null;
		}
		_currentAtlasGridSize = 0;
	}

	private void DrawPage(CommandBuffer cmd, int pageIndex)
	{
		VTPageData pageData = _data.GetPageData(pageIndex);
		if (pageData.tileIndex < 0)
		{
			return;
		}
		VTTextureObject texObj = _data.GetTexObj(pageData.texObjIndex);
		if (texObj == null || !texObj.TryGetRenderConfigs(EVTRenderUsage.PageTexture, out var configs))
		{
			return;
		}
		Vector4 uVPrm = GetUVPrm(pageData.OtCoord, _commonConfigs.TileSize, _configs.TexSize, _commonConfigs.BoarderSize, pageData.mip);
		MaterialPropertyBlock block = configs.Block;
		block.SetVector(ShaderIDS._UVPrmID, uVPrm);
		cmd.SetRenderTarget(_rtIds, BuiltinRenderTextureType.None);
		cmd.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
		cmd.ClearRenderTarget(clearDepth: true, clearColor: true, Color.clear);
		cmd.DrawMesh(VTUtils.fullscreenMesh, Matrix4x4.identity, pageData.alwaysInCache ? configs.FallbackMat : configs.Mat, 0, configs.RenderPass, block);
		if (_commonConfigs.UseCompress)
		{
			for (int i = 0; i < _rt.Length; i++)
			{
				_encoder.Dispatch(cmd, i);
			}
			Texture[] encoderBuffers = _encoder.EncoderBuffers;
			texObj.OnFinalizerCallback(pageIndex, encoderBuffers, cmd, _encoder.GetGroupCount(0));
		}
		else
		{
			Texture[] encoderBuffers = _rt;
			texObj.OnFinalizerCallback(pageIndex, encoderBuffers, cmd, _configs.RTSize.x);
		}
	}

	private void DrawPagesAtlas(CommandBuffer cmd)
	{
		int num = _validPages.Count;
		if (num > 16)
		{
			num = 16;
		}
		EnsureAtlasResources(num);
		int currentAtlasGridSize = _currentAtlasGridSize;
		int x = _configs.RTSize.x;
		int y = _configs.RTSize.y;
		cmd.SetRenderTarget(_atlasRTIds, BuiltinRenderTextureType.None);
		cmd.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
		cmd.ClearRenderTarget(clearDepth: true, clearColor: true, Color.clear);
		for (int i = 0; i < num; i++)
		{
			int index = _validPages.get_Item(i);
			VTPageData pageData = _data.GetPageData(index);
			VTTextureObject texObj = _data.GetTexObj(pageData.texObjIndex);
			if (texObj != null && texObj.TryGetRenderConfigs(EVTRenderUsage.PageTexture, out var configs))
			{
				int num2 = i % currentAtlasGridSize;
				int num3 = i / currentAtlasGridSize;
				cmd.SetViewport(new Rect(num2 * x, num3 * y, x, y));
				Vector4 uVPrm = GetUVPrm(pageData.OtCoord, _commonConfigs.TileSize, _configs.TexSize, _commonConfigs.BoarderSize, pageData.mip);
				MaterialPropertyBlock block = configs.Block;
				block.SetVector(ShaderIDS._UVPrmID, uVPrm);
				cmd.DrawMesh(VTUtils.fullscreenMesh, Matrix4x4.identity, pageData.alwaysInCache ? configs.FallbackMat : configs.Mat, 0, configs.RenderPass, block);
			}
		}
		Texture[] textures;
		int srcSize;
		if (_commonConfigs.UseCompress)
		{
			for (int j = 0; j < _atlasRT.Length; j++)
			{
				_atlasEncoder.Dispatch(cmd, j);
			}
			Texture[] encoderBuffers = _atlasEncoder.EncoderBuffers;
			textures = encoderBuffers;
			srcSize = _encoder.GetGroupCount(0);
		}
		else
		{
			Texture[] encoderBuffers = _atlasRT;
			textures = encoderBuffers;
			srcSize = x;
		}
		for (int k = 0; k < num; k++)
		{
			int num4 = _validPages.get_Item(k);
			VTPageData pageData2 = _data.GetPageData(num4);
			VTTextureObject texObj2 = _data.GetTexObj(pageData2.texObjIndex);
			if (texObj2 != null)
			{
				int num5 = k % currentAtlasGridSize;
				int num6 = k / currentAtlasGridSize;
				int srcOffsetX;
				int srcOffsetY;
				if (_commonConfigs.UseCompress)
				{
					int groupCount = _encoder.GetGroupCount(0);
					srcOffsetX = num5 * groupCount;
					srcOffsetY = num6 * groupCount;
				}
				else
				{
					srcOffsetX = num5 * x;
					srcOffsetY = num6 * y;
				}
				texObj2.OnFinalizerCallback(num4, textures, cmd, srcSize, srcOffsetX, srcOffsetY);
			}
		}
	}

	public override void Update(bool executeImmediately = false)
	{
		if (!_pendingSet.IsCreated || _pendingSet.IsEmpty)
		{
			return;
		}
		CommandBuffer commandBuffer = CommandBufferPool.Get("RVT Finalizer");
		_updatedActions.Clear();
		if (!_configs.UseAtlas)
		{
			foreach (int item in _pendingSet)
			{
				VTPageData pageData = _data.GetPageData(item);
				VTTextureObject texObj = _data.GetTexObj(pageData.texObjIndex);
				if (texObj != null && pageData.tileIndex >= 0)
				{
					Action<CommandBuffer> onFinalizerUpdatedAction = texObj.GetOnFinalizerUpdatedAction();
					if (onFinalizerUpdatedAction != null)
					{
						_updatedActions.Add(onFinalizerUpdatedAction);
					}
					DrawPage(commandBuffer, item);
				}
			}
		}
		else
		{
			_validPages.Clear();
			foreach (int item2 in _pendingSet)
			{
				VTPageData pageData2 = _data.GetPageData(item2);
				VTTextureObject texObj2 = _data.GetTexObj(pageData2.texObjIndex);
				if (texObj2 != null && pageData2.tileIndex >= 0)
				{
					Action<CommandBuffer> onFinalizerUpdatedAction2 = texObj2.GetOnFinalizerUpdatedAction();
					if (onFinalizerUpdatedAction2 != null)
					{
						_updatedActions.Add(onFinalizerUpdatedAction2);
					}
					_validPages.Add(item2);
				}
			}
			if (_validPages.Count > 0)
			{
				if (_validPages.Count == 1)
				{
					DrawPage(commandBuffer, _validPages.get_Item(0));
				}
				else
				{
					DrawPagesAtlas(commandBuffer);
				}
			}
		}
		_pendingSet.Clear();
		foreach (Action<CommandBuffer> updatedAction in _updatedActions)
		{
			updatedAction(commandBuffer);
		}
		if (executeImmediately || VTFinalizerFeature.Instance == null)
		{
			Graphics.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
			CommandBufferPool.Release(commandBuffer);
		}
		else
		{
			VTFinalizerFeature.Instance.AddPendingCommand(commandBuffer);
		}
	}

	private RenderTexture GetRT(GraphicsFormat format)
	{
		RenderTexture renderTexture = new RenderTexture(_configs.RTSize.x, _configs.RTSize.y, 0, GraphicsFormat.R8G8B8A8_UNorm);
		renderTexture.enableRandomWrite = false;
		renderTexture.useMipMap = false;
		renderTexture.filterMode = FilterMode.Point;
		renderTexture.wrapMode = TextureWrapMode.Clamp;
		renderTexture.Create();
		return renderTexture;
	}

	public override void Dispose()
	{
		if (_rt != null)
		{
			for (int i = 0; i < _rt.Length; i++)
			{
				if (_rt[i] != null)
				{
					_rt[i].Release();
					_rt[i] = null;
				}
			}
			_rt = null;
			_rtIds = null;
		}
		if (_genRTMaterial != null)
		{
			UnityEngine.Object.DestroyImmediate(_genRTMaterial, allowDestroyingAssets: false);
			_genRTMaterial = null;
		}
		if (_encoder != null)
		{
			_encoder.Dispose();
			_encoder = null;
		}
		DisposeAtlasResources();
		_updatedActions?.Clear();
		_updatedActions = null;
		_commonConfigs = null;
		_configs = null;
	}
}
