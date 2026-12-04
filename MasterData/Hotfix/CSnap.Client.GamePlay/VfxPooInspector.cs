using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using CustomGamePlay;
using UnityEngine;
using cfg.common;

public class VfxPooInspector : MonoBehaviour
{
	[SerializeField]
	public Dictionary<string, int> AssetEffectCount = new Dictionary<string, int>();

	private VFXService _vfxService;

	private TBVFXConfig _tbvfxConfig;

	private World _world;

	public static bool OpenVfxPooInspector;

	public void Initialize(World world, VFXService vfxService)
	{
		_vfxService = vfxService;
		_world = world;
	}

	private void Update()
	{
		if (!OpenVfxPooInspector || _world == null)
		{
			return;
		}
		if (_tbvfxConfig == null)
		{
			_tbvfxConfig = _world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TBVFXConfig;
		}
		if (_vfxService == null)
		{
			return;
		}
		AssetEffectCount.Clear();
		foreach (int key in _vfxService.AllActiveVFX.Keys)
		{
			if (_tbvfxConfig[key] != null)
			{
				AssetEffectCount.Add($"index {key}  name:{_tbvfxConfig[key].AssetName}", _vfxService.AllActiveVFX.get_Item(key).Count);
			}
		}
	}
}
