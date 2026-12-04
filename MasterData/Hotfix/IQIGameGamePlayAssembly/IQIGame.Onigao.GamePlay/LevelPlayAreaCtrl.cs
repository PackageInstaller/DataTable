using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class LevelPlayAreaCtrl : LevelPlaySubBaseCtrl
{
	public HashSet<int> areaEffectMapping = new HashSet<int>();

	public HashSet<int> globalEffectMapping = new HashSet<int>();

	public EntityParamArea currentAreaParam { get; private set; }

	public LevelPlayBaseEntity currentAreaEntity { get; private set; }

	private void ExitCurrentArea()
	{
		if (currentAreaParam != null)
		{
			if (currentAreaParam.cameraCid != 0)
			{
				regionCtrl.cameraCtrl.RecoverCameraAfterExitArea();
			}
			ClearAreaEffect();
			currentAreaParam = null;
			currentAreaEntity = null;
		}
	}

	private async UniTask EnterNewArea(EntityParamArea newArea, LevelPlayBaseEntity areaEntity, bool instantly = false)
	{
		currentAreaParam = newArea;
		currentAreaEntity = areaEntity;
		if (currentAreaParam.cameraCid > 0)
		{
			regionCtrl.cameraCtrl.SetCharacterCameraWhenEnterArea(currentAreaParam.cameraCid, instantly);
		}
		Vector3 unityPosOfData = areaEntity.unityPosOfData;
		List<UniTask> tasks = ListPool<UniTask>.Get();
		try
		{
			if (currentAreaParam.sceneEffectCid > 0)
			{
				tasks.Add(ShowSceneEffectById(currentAreaParam.sceneEffectCid, SceneEffectType.Area, unityPosOfData, playStartPart: false));
			}
			DynLevelEntity dynLevelEntity = areaEntity.GetDynLevelEntity();
			if (dynLevelEntity?.areaEffectCids != null)
			{
				foreach (int areaEffectCid in dynLevelEntity.areaEffectCids)
				{
					if (areaEffectCid != currentAreaParam.sceneEffectCid)
					{
						tasks.Add(ShowSceneEffectById(areaEffectCid, SceneEffectType.Area, unityPosOfData, playStartPart: false));
					}
				}
			}
			await UniTask.WhenAll(tasks);
		}
		finally
		{
			ListPool<UniTask>.Put(tasks);
		}
	}

	public void AreaListParamChanged(IReadOnlyList<BaseEntityDynamicParam> paramValueList, IReadOnlyList<LevelPlayBaseEntity> entityList)
	{
		if (paramValueList.Count == 0)
		{
			ExitCurrentArea();
			MsgDispatcher.Broadcast(MsgEventType.Level_TriggerAreaChanged);
			return;
		}
		if (currentAreaParam == null)
		{
			EnterNewArea(paramValueList.get_Item(0) as EntityParamArea, entityList.get_Item(0)).Forget();
			MsgDispatcher.Broadcast(MsgEventType.Level_TriggerAreaChanged);
			return;
		}
		for (int i = 0; i < paramValueList.Count; i++)
		{
			if (currentAreaParam == paramValueList.get_Item(i))
			{
				return;
			}
		}
		ExitCurrentArea();
		EnterNewArea(paramValueList.get_Item(0) as EntityParamArea, entityList.get_Item(0)).Forget();
		MsgDispatcher.Broadcast(MsgEventType.Level_TriggerAreaChanged);
	}

	public void OnNotifyChangeAreaEffectGroup(int areaEntityId, int sceneEffectId, bool isAdd)
	{
		bool flag = areaEntityId <= 0;
		LevelPlayBaseEntity value = null;
		if (flag)
		{
			List<int> effectCids = regionCtrl.levelRegion.effectCids;
			if (isAdd)
			{
				effectCids.Add(sceneEffectId);
			}
			else
			{
				effectCids.Remove(sceneEffectId);
			}
		}
		else if (regionCtrl.entityCtrl.entitys.TryGetValue(areaEntityId, out value))
		{
			value.GetDynLevelEntity().ChangeAreaEffect(sceneEffectId, isAdd);
		}
		if (isAdd)
		{
			if (flag)
			{
				ShowSceneEffectById(sceneEffectId, SceneEffectType.Global, default, playStartPart: true).Forget();
			}
			else if (value != null)
			{
				ShowSceneEffectById(sceneEffectId, SceneEffectType.Area, value.unityPosOfData, playStartPart: true).Forget();
			}
		}
		else if (flag)
		{
			RemoveSceneEffectById(sceneEffectId, SceneEffectType.Global);
		}
		else if (value != null)
		{
			RemoveSceneEffectById(sceneEffectId, SceneEffectType.Area);
		}
	}

	public async UniTask ShowSceneEffectById(int sceneEffectId, SceneEffectType sceneEffectType, Vector3 entityPos, bool playStartPart)
	{
		HashSet<int> mapping = sceneEffectType switch
		{
			SceneEffectType.Global => globalEffectMapping, 
			SceneEffectType.Area => areaEffectMapping, 
			_ => null, 
		};
		if (mapping == null || mapping.Contains(sceneEffectId))
		{
			return;
		}
		LevelPlayEffectCtrl entityCtrl = regionCtrl.effectCtrl;
		LevelSceneEffectView levelSceneEffectView = entityCtrl.PrepareSceneEffect(sceneEffectId);
		if (levelSceneEffectView == null)
		{
			return;
		}
		mapping.Add(sceneEffectId);
		bool loaded = false;
		try
		{
			Vector3 vector = TableCenter.levelSceneEffect.Get(sceneEffectId).Position.ToVector3(100f);
			loaded = await entityCtrl.LoadSceneEffect(levelSceneEffectView, entityPos + vector, playStartPart) != EntityLoadState.Error;
		}
		finally
		{
			if (!loaded && mapping.Remove(sceneEffectId))
			{
				entityCtrl.HideSceneEffect(sceneEffectId, isInstantly: true);
			}
		}
	}

	public bool RemoveSceneEffectById(int sceneEffectId, SceneEffectType sceneEffectType)
	{
		switch (sceneEffectType)
		{
		case SceneEffectType.Area:
			areaEffectMapping.Remove(sceneEffectId);
			break;
		case SceneEffectType.Global:
			globalEffectMapping.Remove(sceneEffectId);
			break;
		default:
			return false;
		}
		regionCtrl.effectCtrl.HideSceneEffect(sceneEffectId, isInstantly: false);
		return true;
	}

	public void ClearAreaEffect()
	{
		ClearEffects(areaEffectMapping);
	}

	public void ClearGlobalEffect()
	{
		ClearEffects(globalEffectMapping);
	}

	private void ClearEffects(HashSet<int> mapping)
	{
		List<int> list = ListPool<int>.Get();
		try
		{
			list.AddRange(mapping);
			mapping.Clear();
			foreach (int item in list)
			{
				regionCtrl.effectCtrl.HideSceneEffect(item, isInstantly: true);
			}
		}
		finally
		{
			ListPool<int>.Put(list);
		}
	}

	protected override void OnModuleGameplayInit()
	{
		regionCtrl.sceneCtrl.AddAsyncPreloadBeforeClose(PreloadInitialArea);
	}

	private async UniTask PreloadInitialArea()
	{
		List<UniTask> tasks = ListPool<UniTask>.Get();
		try
		{
			foreach (int effectCid in regionCtrl.levelRegion.effectCids)
			{
				tasks.Add(ShowSceneEffectById(effectCid, SceneEffectType.Global, default, playStartPart: false));
			}
			LevelPlayBaseEntity initialAreaEntity = regionCtrl.entityCtrl.GetInitialAreaEntity();
			if (initialAreaEntity != null)
			{
				EntityParamArea newArea = (EntityParamArea)initialAreaEntity.GetDynLevelEntity().levelEntityConfig.paramMap.get_Item(EntityDynamicParamType.Area);
				tasks.Add(EnterNewArea(newArea, initialAreaEntity, instantly: true));
			}
			await UniTask.WhenAll(tasks);
			if (regionCtrl.isValid)
			{
				regionCtrl.cameraCtrl.ForceRefresh();
			}
		}
		finally
		{
			ListPool<UniTask>.Put(tasks);
		}
	}

	protected override void OnSceneLoaded()
	{
		MsgDispatcher.AddListener<int, int, bool>(MsgEventType.Level_NotifyChangeAreaEffectGroup, OnNotifyChangeAreaEffectGroup);
		if (currentAreaParam != null)
		{
			MsgDispatcher.Broadcast(MsgEventType.Level_TriggerAreaChanged);
		}
		foreach (int effectCid in regionCtrl.levelRegion.effectCids)
		{
			ShowSceneEffectById(effectCid, SceneEffectType.Global, default, playStartPart: false).Forget();
		}
	}

	protected override void OnDispose()
	{
		MsgDispatcher.RemoveListener<int, int, bool>(MsgEventType.Level_NotifyChangeAreaEffectGroup, OnNotifyChangeAreaEffectGroup);
		ClearAreaEffect();
		ClearGlobalEffect();
	}
}
