using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class MainCityPermanentResource : IDisposable
{
	public ResLoader resloader { get; private set; }

	public GameObject GeneralFullScreenFadeOut { get; private set; }

	public MainCityPermanentResource()
	{
		resloader = ResLoader.Create();
	}

	public async UniTask LoadResource()
	{
		GeneralFullScreenFadeOut = await resloader.LoadABAssetAwait<GameObject>("Res/03_Prefabs/UI/Common/GeneralFullScreenFadeOut.prefab");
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
