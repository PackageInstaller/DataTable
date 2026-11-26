using System.Text;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace VirtualTexture.Clipmap;

public class ClipDebugObject
{
	private ClipConfigs _configs;

	private ClipDatas _datas;

	private ClipDebugFinalizer _finalizer;

	private ClipFileLogger _logger;

	private ClipITChecker _checker;

	private ClipITModeResolver _itModeResolver = new ClipITModeResolver();

	private float3 _lastLoggedTerrainPos = new float3(float.MaxValue);

	public ClipConfigs Configs => _configs;

	public ClipDatas Datas => _datas;

	public ClipDebugFinalizer Finalizer => _finalizer;

	public ClipFileLogger Logger => _logger;

	public ClipITChecker Checker => _checker;

	public void Init(ClipConfigs configs, Texture2D debugTexture, Vector2 texWorldSize, string assetPath = null)
	{
		_configs = configs;
		_datas = new ClipDatas();
		ClipInitSystem.Init(_configs, _datas);
		ClipInitSystem.CreateIT(_configs, _datas);
		_finalizer = new ClipDebugFinalizer();
		_finalizer.DebugTexture = debugTexture;
		_finalizer.TexWorldSize = texWorldSize;
		_finalizer.AssetPath = assetPath;
		_finalizer.ITUpdater.Init(_datas);
		_logger = new ClipFileLogger();
		_logger.Init();
		_finalizer.Logger = _logger;
		_checker = new ClipITChecker(_logger);
		LogConfigs(configs, texWorldSize);
	}

	public void Update(float3 worldPos)
	{
		using (ClipProfilerHelper.DebugObjectUpdate.Auto())
		{
			if (_configs != null && _datas != null && _finalizer != null)
			{
				float3 originPos = _configs.terrainConfigs.OriginPos;
				float3 terrainPos = worldPos - originPos;
				bool flag = _itModeResolver.Resolve(_configs, _datas.PageTempDatas);
				if (flag)
				{
					_finalizer.ResetClearPagesBookkeeping(_datas);
					_finalizer.Update(_configs, _datas, flag);
					_finalizer.RebuildIndirectionTexture(_configs, _datas, terrainPos);
				}
				else
				{
					_finalizer.ITUpdater.BeginITUpdate();
					_finalizer.ProcessEvictPages(_configs, _datas);
					_finalizer.ProcessClearPages(_configs, _datas);
					_finalizer.Update(_configs, _datas, flag);
					_finalizer.ITUpdater.EndITUpdate();
				}
				if (_datas.PageTempDatas.AddPages.Length > 0)
				{
					LogObserverPosition(terrainPos);
				}
			}
		}
	}

	private void LogObserverPosition(float3 terrainPos)
	{
		if (_logger != null && _logger.EnableFileLog && !(math.distancesq(terrainPos, _lastLoggedTerrainPos) < 0.001f))
		{
			_lastLoggedTerrainPos = terrainPos;
			NativeArray<ClipMips> mips = _datas.PageDatas.Mips;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append($"[Observer] terrainPos=({terrainPos.x:F1},{terrainPos.y:F1},{terrainPos.z:F1})");
			for (int i = 0; i < mips.Length; i++)
			{
				mips.get_Item(i);
				int num = _configs.PageWorldSize << i;
				int num2 = (int)math.floor(terrainPos.x / (float)num);
				int num3 = (int)math.floor(terrainPos.z / (float)num);
				stringBuilder.Append($" mip{i}_center=({num2},{num3})");
			}
			_logger.Log(stringBuilder.ToString());
		}
	}

	public void Dispose()
	{
		if (_configs != null && _datas != null)
		{
			ClipInitSystem.Dispose(_configs, _datas);
		}
		if (_logger != null)
		{
			_logger.Dispose();
			_logger = null;
		}
		_finalizer = null;
		_datas = null;
	}

	private void LogConfigs(ClipConfigs configs, Vector2 texWorldSize)
	{
		if (_logger == null)
		{
			return;
		}
		_logger.Log("[ClipDebugObject] === Configuration ===");
		_logger.Log($"[ClipDebugObject] PageWorldSize={configs.PageWorldSize} MaxMip={configs.MaxMip} " + $"PagePhysicalSize={configs.PagePhysicalSize} PhysicalTextureSize={configs.PhysicalTextureSize} " + $"MaxPagePerFrame={configs.MaxPagePerFrame}");
		_logger.Log($"[ClipDebugObject] DefaultLoadRange={configs.DefaultLoadRange}");
		_logger.Log($"[ClipDebugObject] OriginPos=({configs.terrainConfigs.OriginPos.x}," + $"{configs.terrainConfigs.OriginPos.y},{configs.terrainConfigs.OriginPos.z}) " + $"SectorSize={configs.terrainConfigs.SectorSize}");
		_logger.Log($"[ClipDebugObject] ITUpdateMode={configs.ITUpdateMode} " + $"AutoRebuildAccumulatedThreshold={configs.AutoRebuildAccumulatedThreshold} " + $"AutoRebuildFrameThreshold={configs.AutoRebuildFrameThreshold}");
		_logger.Log($"[ClipDebugObject] TexWorldSize=({texWorldSize.x},{texWorldSize.y})");
		if (configs.OverrideLoadRanges != null)
		{
			string text = string.Join(",", configs.OverrideLoadRanges);
			_logger.Log("[ClipDebugObject] OverrideLoadRanges=[" + text + "]");
		}
		if (_datas?.PageDatas != null)
		{
			int width = _datas.PageDatas.IndirectionTexture.width;
			_logger.Log($"[ClipDebugObject] IT size={width}x{width} " + $"wrapMode={_datas.PageDatas.IndirectionTexture.wrapMode}");
			NativeArray<ClipMips> mips = _datas.PageDatas.Mips;
			for (int i = 0; i < mips.Length; i++)
			{
				ClipMips clipMips = mips.get_Item(i);
				_logger.Log($"[ClipDebugObject] Mip[{i}]: loadRange={clipMips.LoadRange} " + $"pageNum={clipMips.PageNum} pageOffset={clipMips.PageOffset} " + $"pageSize={configs.PageWorldSize << i}m");
			}
			int length = _datas.PageDatas.Pages.Length;
			_logger.Log($"[ClipDebugObject] Total pages={length}");
		}
	}
}
