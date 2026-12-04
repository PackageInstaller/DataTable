using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class LevelPlayDisplayObjCtrl : TDisplayObjController
{
	private LevelPlayRegionController regionCtrl => Singleton<LevelPlayModule>.Instance.levelPlay.regionCtrl;

	protected override Action<Func<UniTask>> AddPreloadAfterScene => regionCtrl.sceneCtrl.AddPreloadAfterScene;

	protected override Rect terrainBoundsRect => regionCtrl.navigationCtrl.boundsRect;

	protected override TViewEntity playerAvatarEntity => regionCtrl.entityCtrl.GetMainCharacter();

	protected override void OnModuleGameplayInit()
	{
		base.OnModuleGameplayInit();
	}

	private void Underexposure(IReadOnlyList<float> dynParams, bool isRevert)
	{
		LevelPlayCameraCtrl cameraCtrl = regionCtrl.cameraCtrl;
		LevelPlayPostprocessCtrl postprocessCtrl = regionCtrl.postprocessCtrl;
		if (!isRevert)
		{
			float value = ((dynParams != null && dynParams.Count >= 1) ? dynParams.get_Item(0) : (-8f));
			float intensity = ((dynParams != null && dynParams.Count >= 2) ? dynParams.get_Item(1) : 0.9f);
			float smoothness = ((dynParams != null && dynParams.Count >= 3) ? dynParams.get_Item(2) : 1f);
			cameraCtrl.ChangeExposure((AdjustExposureType)3, value);
			postprocessCtrl.SetVignette(intensity, smoothness);
		}
		else
		{
			cameraCtrl.RevertExposure();
			postprocessCtrl.RevertVignette();
		}
	}

	public void OnAddEntity(LevelPlayRealityEntity entity)
	{
		if (entity != null && entity.cfgEntity != null && entity.cfgEntity.ViewTriggerAction != 0)
		{
			CfgLevelEntityViewTriggerAction cfgLevelEntityViewTriggerAction = TableCenter.levelEntityViewTriggerAction.Get(entity.cfgEntity.ViewTriggerAction);
			Vector3 center = cfgLevelEntityViewTriggerAction.BoxCenter.ToVector3(100f);
			Vector3 size = cfgLevelEntityViewTriggerAction.BoxSize.ToVector3(100f);
			AddObject(entity.gameObject, new Bounds(center, size), cfgLevelEntityViewTriggerAction.ActionType, cfgLevelEntityViewTriggerAction.RestoreOnFarAway, cfgLevelEntityViewTriggerAction.DynamicParam);
		}
	}

	public void OnRemoveEntity(LevelPlayRealityEntity entity)
	{
		if (entity != null && entity.cfgEntity != null && !(entity.gameObject == null) && entity.cfgEntity.ViewTriggerAction != 0)
		{
			RemoveObject(entity.gameObject);
		}
	}

	public void UpdateEntity(LevelPlayRealityEntity entity)
	{
		if (entity != null && entity.cfgEntity != null && entity.cfgEntity.ViewTriggerAction != 0 && _objects.TryGetValue(entity.gameObject.GetInstanceID(), out var value))
		{
			UpdateBvhTree(value);
		}
	}

	protected override void OnDispose()
	{
		base.OnDispose();
	}
}
