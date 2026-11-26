using System;
using System.Collections.Generic;
using System.Linq;
using Azur.GamePlay.World.MonoComponents;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Gameplay.World.Units.World.RenderersEffect;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Units.World;

public class RenderersEffectComponent : AzurUnitComponent, IUnitComponentWorldUpdate, IUnitBaseUpdate<IUnitComponentWorldUpdate>, IWorldUnitUpdateOwner
{
	private RenderersMeshComponent m_RenderersMeshComponent;

	private WorldUnit m_WorldUnit;

	private EntityHandle m_WorldEntity;

	private Dictionary<EffectExecuteType, List<IWorldRendererExecute>> m_CacheExecuteDic = new Dictionary<EffectExecuteType, List<IWorldRendererExecute>>();

	private Dictionary<int, IWorldRendererExecute> m_RunningExecuteDict = new Dictionary<int, IWorldRendererExecute>();

	private Dictionary<int, Action<bool>> m_FinishCallbackDict = new Dictionary<int, Action<bool>>();

	private int m_Uid;

	private int GetUID => m_Uid++;

	bool IUnitComponentWorldUpdate.FollowOwnerUpdateLod => true;

	private T GetExecuteData<T>() where T : ExecuteData
	{
		T val = ClassManager.Get<T>();
		val.uid = GetUID;
		val.finishCallback = FinishExecuteCallback;
		val.OnReset();
		return val;
	}

	protected override void OnCreate()
	{
		m_WorldUnit = m_Target as WorldUnit;
	}

	private WorldEntity GetWorldEntity()
	{
		if (m_WorldEntity == null || m_WorldEntity.entity == null)
		{
			WorldEntity instance = m_WorldUnit.GetInstance<WorldEntity>();
			if (instance == null)
			{
				MJLog.LogError("RenderersEffectComponent Entity 还没有创建", ELogModule.Renderers);
				return null;
			}
			m_WorldEntity = instance.BindHandle;
		}
		return m_WorldEntity.GetEntity<WorldEntity>();
	}

	private IReadOnlyList<Renderer> GetNormalRendererListByItemModelControl()
	{
		WorldEntity worldEntity = GetWorldEntity();
		if (worldEntity == null || worldEntity.model == null)
		{
			MJLog.LogError("RenderersEffectComponent 获取Entity model为空", ELogModule.Renderers);
			return null;
		}
		if (!(worldEntity.model is ItemModelControl itemModelControl))
		{
			return null;
		}
		return itemModelControl.GetNormalRenderers();
	}

	private RenderersMeshComponent GetMeshComponent()
	{
		if (!m_RenderersMeshComponent)
		{
			if (GetWorldEntity() == null)
			{
				MJLog.LogError("RenderersEffectComponent 获取Entity为空", ELogModule.Renderers);
				return null;
			}
			if (GetWorldEntity().model == null)
			{
				MJLog.LogError("RenderersEffectComponent 获取Entity model为空", ELogModule.Renderers);
				return null;
			}
			m_RenderersMeshComponent = GetWorldEntity().model.Get<RenderersMeshComponent>();
			if (m_RenderersMeshComponent == null || m_RenderersMeshComponent.meltRenderers == null || m_RenderersMeshComponent.scanRenderers == null)
			{
				MJLog.LogError("RenderersEffectComponent 获取Entity model RenderersMeshComponent为空", ELogModule.Renderers);
				return null;
			}
		}
		return m_RenderersMeshComponent;
	}

	private IReadOnlyList<Renderer> GetRendererList()
	{
		IReadOnlyList<Renderer> normalRendererListByItemModelControl = GetNormalRendererListByItemModelControl();
		if (normalRendererListByItemModelControl != null)
		{
			return normalRendererListByItemModelControl;
		}
		if (!GetMeshComponent())
		{
			return null;
		}
		return GetMeshComponent().meltRenderers.ToList();
	}

	private bool GetExecute(EffectExecuteType type, out IWorldRendererExecute execute)
	{
		execute = null;
		if (m_CacheExecuteDic.TryGetValue(type, out var value) && value != null && value.Count > 0)
		{
			execute = value.get_Item(0);
			value.RemoveAt(0);
			return true;
		}
		if (type == EffectExecuteType.Dissolve)
		{
			execute = new DissolveExecute();
		}
		else
		{
			MJLog.LogError("RenderersEffectComponent 没有实现表现效果", ELogModule.Renderers);
		}
		return true;
	}

	public bool StopExecute(int uid)
	{
		if (m_RunningExecuteDict.TryGetValue(uid, out var value))
		{
			value.Stop(isForce: false);
			return true;
		}
		return false;
	}

	public bool PlayDissolve(float dissolveTime, bool isShow, float dissolveDelayTime, Action<bool> finishCallback, out int uid)
	{
		IReadOnlyList<Renderer> rendererList = GetRendererList();
		if (rendererList == null)
		{
			uid = 0;
			MJLog.LogError("RenderersEffectComponent 获取Renderer为空", ELogModule.Renderers);
			return false;
		}
		DissolveExecuteData executeData = GetExecuteData<DissolveExecuteData>();
		uid = executeData.uid;
		executeData.isShow = isShow;
		executeData.delaySolveTime = dissolveDelayTime;
		executeData.showTime = dissolveTime;
		executeData.rendererMeshes.AddRange(rendererList);
		m_FinishCallbackDict.Add(executeData.uid, finishCallback);
		if (GetExecute(EffectExecuteType.Dissolve, out var execute))
		{
			execute.Play(executeData);
			m_RunningExecuteDict.Add(executeData.uid, execute);
		}
		ClassManager.Free(executeData);
		return true;
	}

	private void FinishExecuteCallback(int uid, bool isFinish)
	{
		if (m_FinishCallbackDict.TryGetValue(uid, out var value))
		{
			value?.Invoke(isFinish);
			m_FinishCallbackDict.Remove(uid);
		}
		RecycleExecute(uid);
	}

	private void RecycleExecute(int uid)
	{
		if (m_RunningExecuteDict.TryGetValue(uid, out var value))
		{
			if (m_CacheExecuteDic.TryGetValue(EffectExecuteType.Dissolve, out var value2))
			{
				value2.Add(value);
			}
			else
			{
				value2 = new List<IWorldRendererExecute>();
				value2.Add(value);
				m_CacheExecuteDic.Add(EffectExecuteType.Dissolve, value2);
			}
			m_RunningExecuteDict.Remove(uid);
		}
	}

	protected override void OnDispose()
	{
		foreach (IWorldRendererExecute value in m_RunningExecuteDict.Values)
		{
			value.Stop(isForce: false);
		}
		m_RunningExecuteDict.Clear();
		m_FinishCallbackDict.Clear();
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
		List<IWorldRendererExecute> list = AzurCollectionPool<List<IWorldRendererExecute>, IWorldRendererExecute>.Get();
		foreach (KeyValuePair<int, IWorldRendererExecute> item in m_RunningExecuteDict)
		{
			list.Add(item.Value);
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			list.get_Item(num).Update(deltaTime);
		}
		list.Clear();
		AzurCollectionPool<List<IWorldRendererExecute>, IWorldRendererExecute>.Release(list);
	}

	public void OnDelayDestroyUpdate(float deltaTime)
	{
		List<IWorldRendererExecute> list = AzurCollectionPool<List<IWorldRendererExecute>, IWorldRendererExecute>.Get();
		foreach (KeyValuePair<int, IWorldRendererExecute> item in m_RunningExecuteDict)
		{
			list.Add(item.Value);
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			list.get_Item(num).Update(deltaTime);
		}
		list.Clear();
		AzurCollectionPool<List<IWorldRendererExecute>, IWorldRendererExecute>.Release(list);
	}

	UnitUpdateBucketConfig IUnitBaseUpdate<IUnitComponentWorldUpdate>.GetUpdateBucketConfig()
	{
		return UnitUpdateBucketConfig.CreateEveryFrame(shouldCheckDirty: false, accumulateDeltaTimeWhenLodSkipped: true);
	}

	void IUnitBaseUpdate<IUnitComponentWorldUpdate>.Update(in UpdateContext context)
	{
		OnWorldUpdate(context.deltaTime);
	}
}
