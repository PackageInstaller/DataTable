using System;
using Azur.Gameplay.Config;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;
using YooAsset;

namespace Azur.Gameplay.WorldGraph;

public abstract class AzurGraphOwnerCreateDataBase : IClass
{
	public int Id { get; private set; }

	public int GetConfigId { get; private set; }

	public GraphManager azurGraphManager { get; private set; }

	public EntityHandle entityEntity { get; private set; }

	public ulong unitId { get; private set; }

	public IPropertyVariable propertyVariable { get; private set; }

	public GameObject attachObj { get; private set; }

	public Action initSuccessCallback { get; private set; }

	public Action stopCallback { get; private set; }

	public Action deserializeCallback { get; private set; }

	public Action<bool> finishCallback { get; private set; }

	public LoadPriority graphLoadPriority { get; private set; }

	public GraphOwner.FirstActivation firstActivation { get; private set; } = GraphOwner.FirstActivation.Async;

	public bool asyncLoad { get; private set; } = true;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void SetId(int id)
	{
		Id = id;
	}

	public abstract EAzurGraphOwnerType GetGraphType();

	public void SetConfigId(int id)
	{
		GetConfigId = id;
	}

	public void SetAzurGraphManager(GraphManager manager)
	{
		azurGraphManager = manager;
	}

	public void SetEntityEntity(EntityHandle entity)
	{
		entityEntity = entity;
	}

	public void SetUnitId(ulong id)
	{
		unitId = id;
	}

	public void SetPropertyVariable(IPropertyVariable variable)
	{
		propertyVariable = variable;
	}

	public void SetAttachObj(GameObject obj)
	{
		attachObj = obj;
	}

	public void SetInitSuccessCallback(Action callback)
	{
		initSuccessCallback = callback;
	}

	public void SetStopCallback(Action callback)
	{
		stopCallback = callback;
	}

	public void SetDeserializeCallback(Action callback)
	{
		deserializeCallback = callback;
	}

	public void SetFinishCallback(Action<bool> callback)
	{
		finishCallback = callback;
	}

	public void SetGraphLoadPriority(LoadPriority priority)
	{
		graphLoadPriority = priority;
	}

	public void SetFirstActivation(GraphOwner.FirstActivation activation)
	{
		firstActivation = activation;
	}

	public void SetAsyncLoad(bool load)
	{
		asyncLoad = load;
	}

	public void OnReset()
	{
		attachObj = null;
		entityEntity = null;
		azurGraphManager = null;
		propertyVariable = null;
		initSuccessCallback = null;
		stopCallback = null;
		deserializeCallback = null;
		finishCallback = null;
		Id = 0;
		GetConfigId = 0;
		unitId = 0uL;
		graphLoadPriority = LoadPriority.High;
		firstActivation = GraphOwner.FirstActivation.Async;
		asyncLoad = true;
		OnClear();
	}

	protected virtual void OnClear()
	{
	}
}
