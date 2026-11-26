using System;
using Azur.Gameplay.Units;

namespace Azur.Gameplay.WorldPlayable;

public abstract class AzurUnitCreateComponent : PlayableObjectComponent
{
	internal Action<AzurUnitCreateComponent> onUnitInitializedInternal;

	public PlayableObjectSpawner belongObject => m_Target as PlayableObjectSpawner;

	protected override void OnCreate()
	{
		CreateUnit();
	}

	protected override void OnDispose()
	{
		DestroyUnit();
	}

	internal virtual void CreateUnit()
	{
		AzurUnit unit = ProduceUnit();
		InitUnit(unit);
	}

	internal virtual void DestroyUnit()
	{
		DisposeUnit();
		belongObject?.SetAzurUnit(null);
	}

	protected abstract AzurUnit ProduceUnit();

	protected virtual void OnInitUnit()
	{
		belongObject.AddComponentToSealedUnit<AzurUnitVisibleComponent>();
	}

	protected virtual void InitAddedUnitComponents()
	{
		foreach (AzurUnitComponentBase addedSealedUnitComponent in belongObject.addedSealedUnitComponents)
		{
			addedSealedUnitComponent.OnInit();
		}
	}

	protected virtual void StartAddedUnitComponents()
	{
		foreach (AzurUnitComponentBase addedSealedUnitComponent in belongObject.addedSealedUnitComponents)
		{
			addedSealedUnitComponent.OnStart();
		}
	}

	protected void InitUnit(AzurUnit unit)
	{
		if (unit != null)
		{
			belongObject?.SetAzurUnit(unit);
			OnInitUnit();
			InitAddedUnitComponents();
			StartAddedUnitComponents();
			onUnitInitializedInternal?.Invoke(this);
			belongObject?.TriggerAzurUnitCreateAction();
		}
	}

	protected abstract void DisposeUnit();
}
