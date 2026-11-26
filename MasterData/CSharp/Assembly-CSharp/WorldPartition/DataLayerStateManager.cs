using System;
using Unity.Jobs;

namespace WorldPartition;

public class DataLayerStateManager : IDisposable
{
	private DataLayerData dataLayerData;

	public bool IsDirty { get; private set; }

	public int DataLayerCount => dataLayerData.Count;

	public void Initialize(ref DataLayerData data)
	{
		dataLayerData = data;
		for (int i = 0; i < data.Count; i++)
		{
			data.EffectiveStates.set_Item(i, data.RequestedStates.get_Item(i));
		}
		IsDirty = true;
	}

	public DataLayerState GetStateByIndex(int index)
	{
		if (index < 0 || index >= dataLayerData.RequestedStates.Length)
		{
			return DataLayerState.Unloaded;
		}
		return dataLayerData.RequestedStates.get_Item(index);
	}

	public DataLayerState GetEffectiveStateByIndex(int index)
	{
		if (index < 0 || index >= dataLayerData.EffectiveStates.Length)
		{
			return DataLayerState.Unloaded;
		}
		return dataLayerData.EffectiveStates.get_Item(index);
	}

	public void SetStateByIndex(int index, DataLayerState state)
	{
		if (index >= 0 && index < dataLayerData.RequestedStates.Length && dataLayerData.RequestedStates.get_Item(index) != state)
		{
			dataLayerData.RequestedStates.set_Item(index, state);
			IsDirty = true;
		}
	}

	public void ApplyParentChildConstraint()
	{
		if (!dataLayerData.HasDataLayerHierarchy)
		{
			for (int i = 0; i < dataLayerData.Count; i++)
			{
				dataLayerData.EffectiveStates.set_Item(i, dataLayerData.RequestedStates.get_Item(i));
			}
		}
		else
		{
			new DataLayerParentChildConstraintJob
			{
				parentDataLayerIndices = dataLayerData.ParentDataLayerIndices,
				depthSortedIndices = dataLayerData.DepthSortedIndices,
				requestedStates = dataLayerData.RequestedStates,
				effectiveStates = dataLayerData.EffectiveStates
			}.Run();
		}
	}

	public void ClearDirty()
	{
		IsDirty = false;
	}

	public void Dispose()
	{
	}
}
