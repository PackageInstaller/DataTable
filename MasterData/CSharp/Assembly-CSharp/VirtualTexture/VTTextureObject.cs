using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace VirtualTexture;

public class VTTextureObject : IDisposable
{
	private class FeedbackProperties
	{
		public static int PagePrmId = Shader.PropertyToID("_PagePrm");

		public static int VTPrmId = Shader.PropertyToID("_VTPrm");

		public Vector4 PagePrm;

		public Vector4 VTPrm;
	}

	private VTConfigs _commonConfigs;

	private VTTextureObjectConfigs _configs;

	private VTFinalizer _finalizer;

	protected VTFinalizerCallback _callback;

	protected Action<CommandBuffer> _afterUpdatePages;

	private FeedbackProperties _feedbackProperties = new FeedbackProperties();

	private HashSet<Material> _feedbackMaterials = new HashSet<Material>();

	private Dictionary<EVTRenderUsage, VTRenderConfigs> _renderConfigsMap = new Dictionary<EVTRenderUsage, VTRenderConfigs>();

	public int TexObjIndex { get; internal set; } = -1;

	public VTConfigs CommonConfigs => _commonConfigs;

	public VTTextureObjectConfigs Configs => _configs;

	public VTFinalizer Finalizer => _finalizer;

	public int PageX => _configs.TileNum.x;

	public int PageY => _configs.TileNum.y;

	public int MaxMip => _configs.MaxMip;

	public uint[] Offsets => _configs.Offsets;

	public int MaxValidOffsetIndex => _configs.MaxValidOffsetIndex;

	public VTTextureObject(VTConfigs commonConfigs, VTTextureObjectConfigs configs, VTFinalizer finalizer)
	{
		_commonConfigs = commonConfigs;
		_configs = configs;
		_finalizer = finalizer;
		_configs.TileNum = new int2(_configs.TexSize.x / _commonConfigs.TileSize, _configs.TexSize.y / _commonConfigs.TileSize);
		int mipmapCount = VTUtils.GetMipmapCount(_configs.TileNum.x, _configs.TileNum.y);
		_configs.MaxMip = mipmapCount - 1;
		_configs.Offsets = new uint[mipmapCount];
		_configs.Offsets[0] = uint.MaxValue;
		if (finalizer is RVTFinalizer finalizer2 && VTFinalizerFeature.Instance != null)
		{
			VTFinalizerFeature.Instance.RegisterFinalizer(finalizer2);
		}
	}

	public void AddRenderConfigs(EVTRenderUsage usage, VTRenderConfigs renderConfigs)
	{
		_renderConfigsMap.set_Item(usage, renderConfigs);
	}

	public void RemoveRenderConfigs(EVTRenderUsage usage)
	{
		_renderConfigsMap.Remove(usage);
	}

	public bool TryGetRenderConfigs(EVTRenderUsage eUsage, out VTRenderConfigs configs)
	{
		return _renderConfigsMap.TryGetValue(eUsage, out configs);
	}

	private void RefreshFeedbackProperties(Material mat)
	{
		mat.SetVector(FeedbackProperties.PagePrmId, _feedbackProperties.PagePrm);
		mat.SetVector(FeedbackProperties.VTPrmId, _feedbackProperties.VTPrm);
	}

	public void RegistFeedbackMaterial(Material mat)
	{
		if (_feedbackMaterials.Add(mat))
		{
			RefreshFeedbackProperties(mat);
		}
	}

	public void RegistCallback(VTFinalizerCallback callback, Action<CommandBuffer> afterUpdatePages)
	{
		_callback = callback;
		_afterUpdatePages = afterUpdatePages;
	}

	public void BindToVT(VTObject vtObj)
	{
		vtObj.BindFinalizer(this);
		MortonCode.Decode(_configs.Offsets[0], out var x, out var y);
		Vector4 pagePrm = new Vector4(PageX, PageY, x, y);
		_feedbackProperties.PagePrm = pagePrm;
		_feedbackProperties.VTPrm = new Vector4(_configs.TexSize.x, _configs.TexSize.y, _configs.MaxMip, _configs.MipBias);
		foreach (Material feedbackMaterial in _feedbackMaterials)
		{
			RefreshFeedbackProperties(feedbackMaterial);
		}
	}

	public void UnbindFromVT(VTObject vtObj)
	{
		vtObj.UnbindFinalizer(this);
	}

	public void OnFinalizerCallback(int pageIndex, Texture[] textures, CommandBuffer cmd, int srcSize, int srcOffsetX = 0, int srcOffsetY = 0)
	{
		_callback?.Invoke(pageIndex, textures, cmd, srcSize, srcOffsetX, srcOffsetY);
	}

	public Action<CommandBuffer> GetOnFinalizerUpdatedAction()
	{
		return _afterUpdatePages;
	}

	public void OnFinalizerUpdatedPages(CommandBuffer cmd)
	{
		_afterUpdatePages?.Invoke(cmd);
	}

	public void Dispose()
	{
		if (_finalizer is RVTFinalizer finalizer && VTFinalizerFeature.Instance != null)
		{
			VTFinalizerFeature.Instance.UnregisterFinalizer(finalizer);
		}
		_callback = null;
		_afterUpdatePages = null;
		_feedbackMaterials.Clear();
		_renderConfigsMap.Clear();
		_commonConfigs = null;
		_configs = null;
		_finalizer = null;
	}
}
