using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using RecastUnity;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class LevelPlayNavigationCtrl : TNavigationController
{
	public LevelPlayRegionController regionCtrl => parent as LevelPlayRegionController;

	public IntPtr navMeshScene => _navMeshScene;

	protected override bool isActiveRecastObstacle => false;

	protected override void OnModuleGameplayInit()
	{
		regionCtrl.sceneCtrl.AddFirstPreloadAfterScene(LoadRegionNavigation);
	}

	protected override void OnSceneLoaded()
	{
	}

	private async UniTask LoadRegionNavigation()
	{
		if (_navMeshScene != IntPtr.Zero)
		{
			RecastDll.RecastClear(_navMeshScene);
		}
		LevelPlayController levelPlayCtrl = regionCtrl.levelPlayCtrl;
		int id = regionCtrl.cfgRegionPack.cfgRegionInstance.Id;
		if (!levelPlayCtrl.isLocal || !levelPlayCtrl.navFilesForLocal.TryGetValue(id, out var value))
		{
			string navMesh = regionCtrl.cfgRegionPack.cfgScene.NavMesh;
			ResLoader resloader = ResLoader.Create();
			string path = PathConstant.GetNavMeshCfg(navMesh);
			TextAsset textAsset = await resloader.LoadABAssetAwait<TextAsset>(path);
			if (textAsset == null)
			{
				LogGame.LogError("Load NavMesh failed:" + path);
			}
			value = textAsset.bytes;
			resloader.Put2Pool();
		}
		_navMeshScene = RecastDll.RecastLoad(-1, value, value.Length, isTileCache: true);
		Bounds bounds;
		if (_navMeshScene == IntPtr.Zero)
		{
			LogGame.LogError("Init NavMesh failed." + PathConstant.GetNavMeshCfg(regionCtrl.cfgRegionPack.cfgScene.NavMesh));
		}
		else if (RecastUtility.RecastTryGetBounds(_navMeshScene, out bounds))
		{
			base.bounds = bounds;
			Vector3 min = base.bounds.min;
			Vector3 size = base.bounds.size;
			boundsRect = new Rect(min.x, min.z, size.x, size.z);
		}
		else
		{
			LogGame.LogError("NavMesh get bounds failed");
		}
	}

	protected override void OnDispose()
	{
		base.OnDispose();
	}
}
