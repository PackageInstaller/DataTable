using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.Modules.BigWorld;

public class ChangePropertyConditionArrayObject : IClass
{
	public struct ServerRuntimeInfo
	{
		public float changeCount;

		public float lastOutPut;

		public float changeValue;

		public uint layer;
	}

	private int m_currentFrequency;

	private float m_lastOutPut;

	private float m_changeValue;

	private int m_changeCount;

	private bool m_executed;

	public ChangePropertyInfo changePropertyConfig;

	public EntityHandle sourceEntity;

	public EntityHandle executeEntity;

	public List<ChangePropertyConditionObject> changePropertyConditionObjects = new List<ChangePropertyConditionObject>();

	public ChangePropertyElement.OnExecuteElementDelegate OnChangeProperty;

	public ChangePropertyElement.OnElementResetDelegate OnElementReset;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public uint index { get; private set; }

	public bool isFree { get; private set; }

	public int layer { get; set; }

	public void SetIndex(int _index)
	{
		index = (uint)_index;
	}

	public void CombineLayer(int addLayer)
	{
		layer += addLayer;
		if (m_executed && TryGetChangeCount(out var _))
		{
			float changeValue = m_changeValue;
			OnChangeProperty?.Invoke(changePropertyConfig, ref m_changeValue, ref m_lastOutPut, m_changeCount * addLayer);
			m_changeValue += changeValue;
		}
	}

	public void DecreaseLayer(int reduceLayer)
	{
		layer -= reduceLayer;
		float changeValue = m_changeValue;
		float changeValue2 = m_lastOutPut * (float)reduceLayer * (float)m_changeCount;
		OnElementReset?.Invoke(changePropertyConfig, ref changeValue2);
		m_changeValue = changeValue - changeValue2;
	}

	public void OnReset()
	{
		OnElementReset?.Invoke(changePropertyConfig, ref m_changeValue);
		if (executeEntity != null && executeEntity.IsValid())
		{
			RemoveElementCountChangedHandle();
		}
		for (int i = 0; i < changePropertyConditionObjects.Count; i++)
		{
			ClassManager.Free(changePropertyConditionObjects.get_Item(i));
		}
		changePropertyConditionObjects.Clear();
		OnChangeProperty = null;
		OnElementReset = null;
		sourceEntity = null;
		executeEntity = null;
		m_lastOutPut = 0f;
		m_changeValue = 0f;
		m_currentFrequency = 0;
		m_changeCount = 0;
		m_executed = false;
		layer = 0;
		ClassManager.Free(changePropertyConfig);
		changePropertyConfig = null;
		isFree = false;
		index = 0u;
	}

	public void AddElementCountChangedHandle()
	{
		if (changePropertyConfig.checkType != ChangePropertyConditionData.ECheckType.OnCalculateDamage)
		{
			executeEntity.GetEntity<AliveEntity>().data.AddElementCountChangedHandle(OnValidatorEvent);
		}
	}

	public void RemoveElementCountChangedHandle()
	{
		if (changePropertyConfig.checkType != ChangePropertyConditionData.ECheckType.OnCalculateDamage)
		{
			executeEntity.GetEntity<AliveEntity>().data.RemoveElementCountChangedHandle(OnValidatorEvent);
		}
	}

	private void BeforeExecute()
	{
		if (m_executed && changePropertyConfig.checkType == ChangePropertyConditionData.ECheckType.Away && !TryGetChangeCount(out var _))
		{
			ResetValue();
		}
	}

	private bool TryGetChangeCount(out int changeCount)
	{
		changeCount = 0;
		for (int i = 0; i < changePropertyConditionObjects.Count; i++)
		{
			if (!changePropertyConditionObjects.get_Item(i).CheckCondition(sourceEntity, executeEntity, ref changeCount))
			{
				return false;
			}
		}
		if (changeCount == 0)
		{
			changeCount = 1;
		}
		return true;
	}

	public void ResetValue()
	{
		OnElementReset?.Invoke(changePropertyConfig, ref m_changeValue);
		m_lastOutPut = 0f;
		m_changeValue = 0f;
		m_currentFrequency = 0;
		m_changeCount = 0;
		m_executed = false;
	}

	public void Execute()
	{
		BeforeExecute();
		if (CanChange() && TryGetChangeCount(out var changeCount))
		{
			m_executed = true;
			m_changeCount = changeCount;
			OnChangeProperty?.Invoke(changePropertyConfig, ref m_changeValue, ref m_lastOutPut, m_changeCount * layer);
		}
	}

	public void OnValidatorEvent(EElementCountChangedEvent type, int cnt)
	{
		if (type == changePropertyConfig.frequencyType && changePropertyConfig.changeType == TChangePropertyElementParams.EChangeType.BattleProperty && changePropertyConfig.frequency > 0 && m_executed)
		{
			m_currentFrequency++;
			if (m_currentFrequency >= changePropertyConfig.frequency)
			{
				isFree = true;
			}
		}
	}

	private bool CanChange()
	{
		return !m_executed;
	}

	public ChangePropertyConditionArrayObjectRuntimeData Parse()
	{
		return new ChangePropertyConditionArrayObjectRuntimeData
		{
			currentFrequency = m_currentFrequency,
			lastOutPut = m_lastOutPut,
			changeValue = m_changeValue,
			changeCount = m_changeCount,
			executed = m_executed,
			isFree = isFree
		};
	}

	public void Load(ChangePropertyConditionArrayObjectRuntimeData changePropertyConditionArrayObjectRuntimeData)
	{
		m_currentFrequency = changePropertyConditionArrayObjectRuntimeData.currentFrequency;
		m_lastOutPut = changePropertyConditionArrayObjectRuntimeData.lastOutPut;
		m_changeValue = changePropertyConditionArrayObjectRuntimeData.changeValue;
		m_changeCount = changePropertyConditionArrayObjectRuntimeData.changeCount;
		m_executed = changePropertyConditionArrayObjectRuntimeData.executed;
		isFree = changePropertyConditionArrayObjectRuntimeData.isFree;
	}

	public void OnSyncServerData(ServerRuntimeInfo serverRuntimeInfo)
	{
	}
}
