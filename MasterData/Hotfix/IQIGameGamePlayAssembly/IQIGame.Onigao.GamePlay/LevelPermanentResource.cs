using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class LevelPermanentResource : IDisposable
{
	public ResLoader resloader { get; private set; }

	public GameObject GeneralFullScreenFadeOut { get; private set; }

	public CameraShakeAsset cameraShakeAsset { get; private set; }

	public LevelPermanentResource()
	{
		resloader = ResLoader.Create();
	}

	public async UniTask LoadResource()
	{
		UniTask<GameObject> uniTask = resloader.LoadABAssetAwait<GameObject>("Res/03_Prefabs/UI/Common/GeneralFullScreenFadeOut.prefab");
		UniTask<CameraShakeAsset> cameraShakeAssetTask = resloader.LoadABAssetAwait<CameraShakeAsset>(PathConstant.GetCameraShakeAsset());
		GeneralFullScreenFadeOut = await uniTask;
		cameraShakeAsset = await cameraShakeAssetTask;
		if (resloader != null)
		{
			Canvas component = GeneralFullScreenFadeOut.GetComponent<Canvas>();
			component.worldCamera = ManagerCenter.UI.UICamera;
			component.sortingLayerName = EUILayer.LowerNormal.ToString();
			component.sortingOrder = -1;
		}
	}

	public void Dispose()
	{
		if (resloader != null)
		{
			ResLoader resLoader = resloader;
			resloader = null;
			resLoader.Put2Pool();
		}
	}
}
