using System;
using System.Collections.Generic;
using IQIGame.Extension.Transfer;
using IQIGame.Rendering;
using UnityEngine;

namespace IQIGame.Extension;

public sealed class DataTransferHandle : ITransferBehavior, IDisposable
{
	private Dictionary<int, HashSet<Material>> materialsMap;

	private Dictionary<string, BaseVolume> volumes;

	private ITransferPropertyTarget componentTarget;

	public DataTransferHandle(string title, GameObject go)
	{
		volumes = new Dictionary<string, BaseVolume>();
		Renderer[] componentsInChildren = go.GetComponentsInChildren<Renderer>();
		materialsMap = new Dictionary<int, HashSet<Material>>();
		GameRender.TryFindMaterialsMapByRenderer(go, componentsInChildren, materialsMap);
		componentTarget = GetTransferPropertyTarget(go);
	}

	private ITransferPropertyTarget GetTransferPropertyTarget(GameObject go)
	{
		if (go == null)
		{
			return null;
		}
		MonoBehaviour[] components = go.GetComponents<MonoBehaviour>();
		for (int i = 0; i < components.Length; i++)
		{
			if (components[i] is ITransferPropertyTarget result)
			{
				return result;
			}
		}
		return null;
	}

	private BaseVolume GetVolume(TransferMixKey key)
	{
		if (volumes.TryGetValue(key.volumeLink, out var value))
		{
			return value;
		}
		value = GameRenderPostProcess.Instance.GetVolume(key.volumeType, GameRenderPostProcess.VolumeCameraType.MainCamera);
		if (value != null)
		{
			volumes.Add(key.volumeLink, value);
		}
		return value;
	}

	public bool HasProperty(TransferMixKey key)
	{
		switch (key.transferType)
		{
		case DataTransferType.Material:
			return true;
		case DataTransferType.Volume:
		case DataTransferType.GlobalFeature:
			return true;
		case DataTransferType.SingleMaterial:
			if (key.usingMaterial != null && key.materialProperties != null)
			{
				return key.materialProperties.Count > 0;
			}
			return false;
		case DataTransferType.Component:
			if (componentTarget != null)
			{
				return componentTarget.HasTransferProperty(key);
			}
			return false;
		default:
			return false;
		}
	}

	private void SetAllMaterialProperty(TransferMixValue value)
	{
		Material usingMaterial = value.usingMaterial;
		if (usingMaterial == null)
		{
			return;
		}
		int instanceID = usingMaterial.GetInstanceID();
		if (!materialsMap.TryGetValue(instanceID, out var value2))
		{
			return;
		}
		foreach (Material item in value2)
		{
			DataTransferUtility.SetMaterialProps(item, value.materialProperties);
		}
	}

	public void SetProperty(TransferMixKey key, TransferMixValue value)
	{
		SetProperty(key, value, deferComponentUpdates: false);
	}

	public void SetProperty(TransferMixKey key, TransferMixValue value, bool deferComponentUpdates)
	{
		switch (key.transferType)
		{
		case DataTransferType.Material:
			if (materialsMap == null || materialsMap.Count < 1)
			{
				break;
			}
			{
				foreach (KeyValuePair<int, HashSet<Material>> item in materialsMap)
				{
					foreach (Material item2 in item.Value)
					{
						DataTransferUtility.SetMaterialTrackValue(item2, key, value);
					}
				}
				break;
			}
		case DataTransferType.Volume:
			DataTransferUtility.SetVolumeTrackValue(GetVolume(key), key, value);
			break;
		case DataTransferType.GlobalFeature:
			DataTransferUtility.SetShaderGlobalTrackValue(key, value);
			break;
		case DataTransferType.SingleMaterial:
			SetAllMaterialProperty(value);
			break;
		case DataTransferType.Component:
			if (deferComponentUpdates && componentTarget is IDeferredTransferPropertyTarget deferredTransferPropertyTarget)
			{
				deferredTransferPropertyTarget.SetDeferredTransferProperty(key, value);
			}
			else
			{
				componentTarget?.SetTransferProperty(key, value);
			}
			break;
		}
	}

	public TransferMixValue GetProperty(TransferMixKey key)
	{
		switch (key.transferType)
		{
		case DataTransferType.Material:
			return default;
		case DataTransferType.Volume:
			return DataTransferUtility.GetVolumeTrackValue(GetVolume(key), key);
		case DataTransferType.GlobalFeature:
			return DataTransferUtility.GetGlobalFeatureTrackValue(key);
		case DataTransferType.SingleMaterial:
			return DataTransferUtility.GetMaterialProps(key);
		case DataTransferType.Component:
			if (componentTarget == null)
			{
				return default;
			}
			return componentTarget.GetTransferProperty(key);
		default:
			return default;
		}
	}

	public TransferRecordedValue RecordProperty(TransferMixKey key)
	{
		if (key.transferType == DataTransferType.Material)
		{
			TransferRecordedValue result = default;
			if (materialsMap == null || materialsMap.Count < 1)
			{
				return result;
			}
			result.materialValues = new List<MaterialRecordedValue>(materialsMap.Count);
			{
				foreach (KeyValuePair<int, HashSet<Material>> item in materialsMap)
				{
					foreach (Material item2 in item.Value)
					{
						if (key.valueType == GameRender.PropertyType.Bool || item2.HasProperty(key.propertyKey))
						{
							result.materialValues.Add(new MaterialRecordedValue
							{
								materialId = item.Key,
								value = DataTransferUtility.GetMaterialTrackValue(item2, key)
							});
							break;
						}
					}
				}
				return result;
			}
		}
		return new TransferRecordedValue
		{
			singleValue = GetProperty(key)
		};
	}

	public void RestoreProperty(TransferMixKey key, TransferRecordedValue record)
	{
		if (key.transferType == DataTransferType.Material)
		{
			if (materialsMap == null || materialsMap.Count < 1 || record.materialValues == null)
			{
				return;
			}
			for (int i = 0; i < record.materialValues.Count; i++)
			{
				MaterialRecordedValue materialRecordedValue = record.materialValues.get_Item(i);
				if (!materialsMap.TryGetValue(materialRecordedValue.materialId, out var value))
				{
					continue;
				}
				foreach (Material item in value)
				{
					DataTransferUtility.SetMaterialTrackValue(item, key, materialRecordedValue.value);
				}
			}
		}
		else
		{
			SetProperty(key, record.singleValue);
		}
		volumes.Clear();
	}

	public void Dispose()
	{
		materialsMap.Clear();
		volumes.Clear();
		componentTarget = null;
	}
}
