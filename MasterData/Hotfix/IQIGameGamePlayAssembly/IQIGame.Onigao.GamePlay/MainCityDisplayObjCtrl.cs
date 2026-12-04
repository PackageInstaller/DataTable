using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class MainCityDisplayObjCtrl : TDisplayObjController
{
	private MainCityRegionCtrl regionCtrl => Singleton<MainCityModule>.Instance.mainController.regionCtrl;

	protected override Action<Func<UniTask>> AddPreloadAfterScene => regionCtrl.sceneCtrl.AddPreloadAfterScene;

	protected override Rect terrainBoundsRect => regionCtrl.navigationCtrl.boundsRect;

	protected override TViewEntity playerAvatarEntity => regionCtrl.entityCtrl.playerAvatarEntity;
}
