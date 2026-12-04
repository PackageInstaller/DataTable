using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using RecastUnity;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class MainCityNavigationCtrl : TNavigationController
{
	public MainCityRegionCtrl regionCtrl => parent as MainCityRegionCtrl;

	protected override bool isActiveRecastObstacle => true;

	protected override void OnModuleGameplayInit()
	{
		regionCtrl.sceneCtrl.AddFirstPreloadAfterScene(LoadRecast);
	}

	protected override void OnSceneLoaded()
	{
	}

	private async UniTask LoadRecast()
	{
		if (_navMeshScene != IntPtr.Zero)
		{
			RecastDll.RecastClear(_navMeshScene);
		}
		string path = PathConstant.GetNavMeshCfg(regionCtrl.cfgScene.NavMesh);
		ResLoader resloader = ResLoader.Create();
		TextAsset textAsset = await resloader.LoadABAssetAwait<TextAsset>(path);
		if (textAsset == null)
		{
			LogGame.LogError("Load NavMesh failed:" + path);
		}
		byte[] bytes = textAsset.bytes;
		resloader.Put2Pool();
		_navMeshScene = RecastDll.RecastLoad(-2, bytes, bytes.Length, isTileCache: true);
		Bounds bounds;
		if (_navMeshScene == IntPtr.Zero)
		{
			LogGame.LogError("Init NavMesh failed." + path);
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
