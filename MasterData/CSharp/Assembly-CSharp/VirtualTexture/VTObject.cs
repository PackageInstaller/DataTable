using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace VirtualTexture;

public class VTObject
{
	private VTConfigs _configs;

	private VTUpdater _updater;

	private VTIndirectionTable _indirectTable;

	private VTPhysicalTable _physicalTable;

	private VTPhysicalSystem _physicalSystem;

	private VTIndirectionSystem _indirectionSystem;

	private VTPageCollectorSystem _pageCollectorSystem;

	private VTFeedbackProcessSystem _feedbackProcessSystem;

	private HashSet<VTFinalizer> _finalizers = new HashSet<VTFinalizer>();

	private HashSet<VTTextureObject> _texObjs = new HashSet<VTTextureObject>();

	private uint _selfIndex = uint.MaxValue;

	public VTConfigs Configs => _configs;

	public VTIndirectionTable IndirectionTable => _indirectTable;

	public VTPhysicalTable PhysicalTable => _physicalTable;

	public VTPhysicalSystem PhysicalSystem => _physicalSystem;

	public VTIndirectionSystem IndirectionSystem => _indirectionSystem;

	public VTPageCollectorSystem PageCollectorSystem => _pageCollectorSystem;

	public VTFeedbackProcessSystem FeedbackProcessSystem
	{
		get
		{
			return _feedbackProcessSystem;
		}
		set
		{
			_feedbackProcessSystem = value;
		}
	}

	public uint SelfIndex => _selfIndex;

	public bool IsValid
	{
		get
		{
			if (_selfIndex != uint.MaxValue)
			{
				return _configs != null;
			}
			return false;
		}
	}

	public void Init(VTConfigs configs)
	{
		_selfIndex = VTManager.Inst.Regist(this);
		configs.Init();
		_configs = configs;
		_configs.VTIndex = _selfIndex;
		_configs.Data = new VTData();
		VTInitSystem.Initialize(_configs);
		_indirectTable = new VTIndirectionTable(configs);
		_physicalTable = new VTPhysicalTable(configs);
		_configs.Data.PhysicalTable = _physicalTable;
		_updater = new VTUpdater(configs, _indirectTable, _physicalTable);
		_physicalSystem = new VTPhysicalSystem(configs, _configs.Data);
		_indirectionSystem = new VTIndirectionSystem(configs, _configs.Data);
		_pageCollectorSystem = new VTPageCollectorSystem(configs, _configs.Data, _indirectionSystem, _physicalSystem);
	}

	public void BindFinalizer(VTTextureObject texObj)
	{
		if (!_texObjs.Add(texObj))
		{
			return;
		}
		texObj.Finalizer?.SetVTConfigs(_configs);
		if (VTGlobalConfigs.UseNewSystemArchitecture)
		{
			if (!_indirectionSystem.BindFinalizer(texObj))
			{
				_texObjs.Remove(texObj);
				return;
			}
			_finalizers.Add(texObj.Finalizer);
			texObj.RegistCallback(OnFinalizerCallbackNew, AfterUpdatePagesNew);
			LockAndProcessMaxMipPages(texObj);
			return;
		}
		if (!_indirectTable.BindFinalizer(texObj, _configs))
		{
			_texObjs.Remove(texObj);
			return;
		}
		_finalizers.Add(texObj.Finalizer);
		texObj.RegistCallback(_updater.OnFinalizerCallback, _updater.AfterUpdatePages);
		int maxValidOffsetIndex = texObj.Configs.MaxValidOffsetIndex;
		uint num = texObj.Configs.Offsets[maxValidOffsetIndex];
		int num2 = (texObj.PageX >> maxValidOffsetIndex) * (texObj.PageY >> maxValidOffsetIndex);
		for (int i = 0; i < num2; i++)
		{
			long num3 = num + i;
			int pageIndex = _indirectTable.GetPageIndex((int)num3, maxValidOffsetIndex);
			if (pageIndex >= 0)
			{
				VTPageSystem.LockAndProcess(pageIndex, _configs);
			}
		}
	}

	private void LockAndProcessMaxMipPages(VTTextureObject texObj)
	{
		int maxValidOffsetIndex = texObj.Configs.MaxValidOffsetIndex;
		uint num = texObj.Configs.Offsets[maxValidOffsetIndex];
		int num2 = (texObj.PageX >> maxValidOffsetIndex) * (texObj.PageY >> maxValidOffsetIndex);
		for (int i = 0; i < num2; i++)
		{
			MortonCode.Decode((uint)(num + i), out var x, out var y);
			int pageIndex = _indirectionSystem.GetPageIndex((int)x, (int)y, maxValidOffsetIndex);
			if (pageIndex >= 0)
			{
				_configs.Data.SetPageAlwaysInCache(pageIndex, value: true);
				_pageCollectorSystem.ProcessForFlagNone(pageIndex);
			}
		}
	}

	public void SetFeedbackConfigs(VTFeedbackConfigs feedbackConfigs)
	{
		_updater?.SetFeedbackConfigs(feedbackConfigs);
	}

	public void UnbindFinalizer(VTTextureObject texObj)
	{
		if (_texObjs.Remove(texObj))
		{
			if (VTGlobalConfigs.UseNewSystemArchitecture)
			{
				_indirectionSystem.UnbindFinalizer(texObj);
				return;
			}
			_updater.UnbindTexObj(texObj);
			_indirectTable.UnbindFinalizer(texObj, _physicalTable, _configs);
		}
	}

	public int ProcessFeedback(NativeList<uint4> datas, int maxProcess)
	{
		if (VTGlobalConfigs.UseNewSystemArchitecture)
		{
			return _pageCollectorSystem.ProcessForFlagNoneBatch(datas.AsArray(), maxProcess);
		}
		return _updater.Process(datas, maxProcess);
	}

	public int ProcessFeedback(NativeArray<uint4> datas, int maxProcess)
	{
		if (VTGlobalConfigs.UseNewSystemArchitecture)
		{
			return _pageCollectorSystem.ProcessForFlagNoneBatch(datas, maxProcess);
		}
		return _updater.Process(datas, maxProcess);
	}

	public void ProcessFeedback(uint4 data)
	{
		if (data.w != _selfIndex)
		{
			return;
		}
		if (VTGlobalConfigs.UseNewSystemArchitecture)
		{
			int pageIndex = _indirectionSystem.GetPageIndex((int)data.x, (int)data.y, (int)data.z);
			if (pageIndex >= 0)
			{
				_pageCollectorSystem.ProcessForFlagNone(pageIndex);
			}
		}
		else if (_updater != null)
		{
			_updater.Process(data.x, data.y, (int)data.z);
		}
	}

	public void ProcessLruRefresh(NativeArray<uint4> pages)
	{
		_updater?.ProcessLruRefresh(pages);
	}

	public NativeHashMap<uint, int> GetPageKeyToIndexMap()
	{
		return (_configs?.Data?.GetPageKeyToIndexMap()).GetValueOrDefault();
	}

	public NativeArray<VTPageData> GetPageStatusArray()
	{
		return (_configs?.Data?.GetPageDataArray()).GetValueOrDefault();
	}

	public NativeArray<VTPageData> GetPageDataArray()
	{
		return (_configs?.Data?.GetPageDataArray()).GetValueOrDefault();
	}

	public NativeArray<int> GetMipOffsets()
	{
		return (_configs?.Data?.GetMipOffsets()).GetValueOrDefault();
	}

	public uint GetLayerIndex()
	{
		return (uint)(((int?)_configs?.Data?.LayerIndex) ?? (-1));
	}

	public int GetIndirectionSize()
	{
		return (_configs?.Data?.IndirectionSize).GetValueOrDefault();
	}

	public int GetMaxMip()
	{
		return (_configs?.Data?.MaxMip).GetValueOrDefault();
	}

	public void Update(bool executeImmediately = true)
	{
		try
		{
			foreach (VTFinalizer finalizer in _finalizers)
			{
				if (finalizer is RVTFinalizer rVTFinalizer)
				{
					rVTFinalizer.Update(executeImmediately);
				}
				else
				{
					finalizer.Update();
				}
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	private void OnFinalizerCallbackNew(int pageIndex, Texture[] textures, CommandBuffer cmd, int srcSize, int srcOffsetX = 0, int srcOffsetY = 0)
	{
		VTPageData pageData = _configs.Data.GetPageData(pageIndex);
		if (textures != null && pageData.tileIndex >= 0)
		{
			_pageCollectorSystem.SetPageStatus(pageIndex, pageData.alwaysInCache ? LoadFlag.FLAG_IGNORE : LoadFlag.FLAG_LOADED);
			_pageCollectorSystem.UpdateCachedPhysData(pageIndex);
			if (_pageCollectorSystem.TryGetOldPage(pageIndex, out var oldPageIndex))
			{
				_pageCollectorSystem.RemapSubPageIndirect(oldPageIndex);
				_pageCollectorSystem.RemoveOldPage(pageIndex);
			}
			_indirectionSystem.AddIndirectUpdatePage(pageIndex, pageData.mip);
			_pageCollectorSystem.AddToPendingSubPageUpdates(pageIndex);
			TileData tileData = _configs.Data.PhysicalData.GetTileData(pageData.tileIndex);
			Texture2DArray[] textures2 = _configs.Data.PhysicalData.Textures;
			for (int i = 0; i < textures2.Length && i < textures.Length; i++)
			{
				cmd.CopyTexture(textures[i], 0, 0, srcOffsetX, srcOffsetY, srcSize, srcSize, textures2[i], tileData.depth, 0, (int)tileData.rectX, (int)tileData.rectY);
			}
		}
	}

	private void AfterUpdatePagesNew(CommandBuffer cmd)
	{
		_pageCollectorSystem.ProcessPendingSubPageUpdates();
		_indirectionSystem.UpdateIndirectTexture(cmd, VTGlobalConfigs.ExecuteImmediately);
	}

	public void Dispose()
	{
		if (!IsValid)
		{
			return;
		}
		_selfIndex = uint.MaxValue;
		_configs = null;
		_updater.Dispose();
		_indirectTable.Dispose();
		_physicalTable.Dispose();
		_physicalSystem?.Dispose();
		_indirectionSystem?.Dispose();
		_pageCollectorSystem?.Dispose();
		foreach (VTFinalizer finalizer in _finalizers)
		{
			finalizer.Dispose();
		}
		_finalizers.Clear();
		foreach (VTTextureObject texObj in _texObjs)
		{
			texObj.Dispose();
		}
		_texObjs.Clear();
	}
}
