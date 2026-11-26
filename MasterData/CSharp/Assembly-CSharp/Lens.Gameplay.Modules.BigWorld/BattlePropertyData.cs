using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Service;
using Lens.Framework;
using Lens.Framework.Utility;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Modules.BigWorld;

public class BattlePropertyData : IClass, IBattlePropertyData
{
	public class DynamicBattlePropertyValue
	{
		private Dictionary<int, float> m_propertyValues;

		private Dictionary<int, float> propertyValues
		{
			get
			{
				if (m_propertyValues == null)
				{
					m_propertyValues = DictionaryPool<int, float>.Get();
				}
				return m_propertyValues;
			}
		}

		public void Clear()
		{
			if (m_propertyValues != null)
			{
				DictionaryPool<int, float>.Release(m_propertyValues);
				m_propertyValues = null;
			}
		}

		public void SetValue(int tag, float value)
		{
			propertyValues.set_Item(tag, value);
		}

		public void CopyTo(DynamicBattlePropertyValue target)
		{
			target.Clear();
			foreach (KeyValuePair<int, float> propertyValue in propertyValues)
			{
				target.SetValue(propertyValue.Key, propertyValue.Value);
			}
		}

		public float GetValue(int tag)
		{
			if (propertyValues.TryGetValue(tag, out var value))
			{
				return value;
			}
			return 0f;
		}

		public float GetValue(List<int> tags = null)
		{
			float num = 0f;
			if (propertyValues.TryGetValue(0, out var value))
			{
				num = value;
			}
			if (tags != null)
			{
				for (int i = 0; i < tags.Count; i++)
				{
					if (tags.get_Item(i) != 0 && propertyValues.TryGetValue(tags.get_Item(i), out value))
					{
						num += value;
					}
				}
			}
			return num;
		}

		public void ToSyncBattleAttributeChangeInfo(List<BattleAttrValue> attrValues, int subType)
		{
			foreach (KeyValuePair<int, float> propertyValue in propertyValues)
			{
				BattleAttrValue battleAttrValue = ProtoFactory.Get<BattleAttrValue>();
				battleAttrValue.attrType = (uint)subType;
				battleAttrValue.value = propertyValue.Value;
				battleAttrValue.attrTag = (uint)propertyValue.Key;
				attrValues.Add(battleAttrValue);
			}
		}
	}

	public struct ForceValue
	{
		public int forceIndex;

		public float value;
	}

	public const int s_none_force_value = -100000;

	private EventListHandler<int, EntitySyncBattleProperty.BattleAttrSubType> m_dynamicBattlePropertyChangeEvent = new EventListHandler<int, EntitySyncBattleProperty.BattleAttrSubType>();

	public DynamicBattlePropertyValue dynamicBaseChangeValue = new DynamicBattlePropertyValue();

	public DynamicBattlePropertyValue dynamicExtraChangeValue = new DynamicBattlePropertyValue();

	public DynamicBattlePropertyValue dynamicChangePercentValue = new DynamicBattlePropertyValue();

	private Dictionary<int, ForceValue> m_forceValues = new Dictionary<int, ForceValue>();

	private int m_forceIndex = 1;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int id { get; private set; }

	public bool isRatio { get; private set; }

	public float ratio { get; private set; }

	public bool useMininumValue { get; private set; }

	public bool useMaximumValue { get; private set; }

	public int minimumValue { get; private set; }

	public int maximumValue { get; private set; }

	public float externalBaseProperty { get; private set; }

	public float externalExtraValue { get; private set; }

	public float externalPercentValue { get; private set; }

	public float baseValue { get; private set; }

	public float forceValue { get; private set; }

	public bool isForce { get; private set; }

	public bool isReadOnly { get; private set; }

	float IBattlePropertyData.externalBaseProperty => externalBaseProperty;

	float IBattlePropertyData.externalExtraValue => externalExtraValue;

	float IBattlePropertyData.externalPercentValue => externalPercentValue;

	float IBattlePropertyData.baseValue => baseValue;

	public void RegisterDynamicBattleChangeEvent(Action<int, EntitySyncBattleProperty.BattleAttrSubType> _onChangeEvent)
	{
		m_dynamicBattlePropertyChangeEvent?.Add(_onChangeEvent);
	}

	public void RemoveDynamicBattleChangeEvent(Action<int, EntitySyncBattleProperty.BattleAttrSubType> _onChangeEvent)
	{
		m_dynamicBattlePropertyChangeEvent?.Remove(_onChangeEvent);
	}

	public void OnReset()
	{
		id = 0;
		externalBaseProperty = 0f;
		externalExtraValue = 0f;
		externalPercentValue = 0f;
		baseValue = 0f;
		dynamicBaseChangeValue.Clear();
		dynamicExtraChangeValue.Clear();
		dynamicChangePercentValue.Clear();
		isForce = false;
		forceValue = 0f;
		isReadOnly = false;
		m_forceIndex = 0;
		m_forceValues.Clear();
		m_dynamicBattlePropertyChangeEvent?.Clear();
	}

	public void CopyData(BattlePropertyData data)
	{
		id = data.id;
		externalBaseProperty = data.externalBaseProperty;
		externalExtraValue = data.externalExtraValue;
		externalPercentValue = data.externalPercentValue;
		isRatio = data.isRatio;
		useMininumValue = data.useMininumValue;
		minimumValue = data.minimumValue;
		useMaximumValue = data.useMaximumValue;
		maximumValue = data.maximumValue;
		baseValue = data.baseValue;
		ratio = data.ratio;
		data.dynamicBaseChangeValue.CopyTo(dynamicBaseChangeValue);
		data.dynamicExtraChangeValue.CopyTo(dynamicExtraChangeValue);
		data.dynamicChangePercentValue.CopyTo(dynamicChangePercentValue);
		forceValue = data.forceValue;
		isForce = data.isForce;
	}

	public void SetPropertyId(int propertyId)
	{
		id = propertyId;
		ratio = 1f;
		TDBattleInfo data = TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(id);
		if (data != null)
		{
			switch (data.isCalRatio)
			{
			case 1:
				ratio = 10000f;
				break;
			case 2:
				ratio = 1000f;
				break;
			default:
				ratio = 1f;
				break;
			}
			isRatio = data.isRatio == 1;
			useMininumValue = data.useMininumValue;
			minimumValue = data.minimumValue;
			useMaximumValue = data.useMaximumValue;
			maximumValue = data.maximumValue;
		}
	}

	public float GetPropertyValue(bool isRatio, List<int> tags = null)
	{
		float num = 0f;
		float num2 = (isRatio ? ratio : 1f);
		num = ((!isForce) ? (((dynamicBaseChangeValue.GetValue(tags) + baseValue) * (1f + dynamicChangePercentValue.GetValue(tags)) + dynamicExtraChangeValue.GetValue(tags)) / num2) : (forceValue / num2));
		float min = num;
		float max = num;
		if (useMininumValue)
		{
			min = (float)minimumValue / ratio;
		}
		if (useMaximumValue)
		{
			max = (float)maximumValue / ratio;
		}
		return Mathf.Clamp(num, min, max);
	}

	public void RefreshForceValue()
	{
		isForce = m_forceValues.Count > 0;
		if (!isForce)
		{
			forceValue = -100000f;
			return;
		}
		if (m_forceValues.TryGetValue(0, out var value))
		{
			forceValue = value.value;
			return;
		}
		int num = 0;
		foreach (ForceValue value2 in m_forceValues.Values)
		{
			if (value2.forceIndex > num)
			{
				num = value2.forceIndex;
			}
		}
		forceValue = m_forceValues.get_Item(num).value;
	}

	public void SetExternalBaseProperty(float value)
	{
		externalBaseProperty = value;
		RefreshBaseProperty();
	}

	public void SetExternalExtraValue(float value)
	{
		externalExtraValue = value;
		RefreshBaseProperty();
	}

	public void SetExternalPercentValue(float value)
	{
		externalPercentValue = value;
		RefreshBaseProperty();
	}

	public void SetForceValue(float _forceValue, bool notifyChange = true)
	{
		if (_forceValue == -100000f)
		{
			RemoveForceValue(notifyChange);
			return;
		}
		m_forceValues.set_Item(0, new ForceValue
		{
			forceIndex = 0,
			value = _forceValue
		});
		RefreshForceValue();
		if (notifyChange)
		{
			m_dynamicBattlePropertyChangeEvent?.Invoke(id, EntitySyncBattleProperty.BattleAttrSubType.ForceValue);
		}
	}

	public void RemoveForceValue(bool notifyChange = true)
	{
		if (m_forceValues.ContainsKey(0))
		{
			m_forceValues.Remove(0);
		}
		RefreshForceValue();
		if (notifyChange)
		{
			m_dynamicBattlePropertyChangeEvent?.Invoke(id, EntitySyncBattleProperty.BattleAttrSubType.ForceValue);
		}
	}

	public void SetDynamicBaseChangeValue(float _baseChangeValue, int tag, bool notifyChange = true)
	{
		if (!Mathf.Approximately(dynamicBaseChangeValue.GetValue(tag), _baseChangeValue))
		{
			dynamicBaseChangeValue.SetValue(tag, _baseChangeValue);
			if (notifyChange)
			{
				m_dynamicBattlePropertyChangeEvent?.Invoke(id, EntitySyncBattleProperty.BattleAttrSubType.BaseChangeValue);
			}
		}
	}

	public void SetDynamicExtraChangeValue(float _extraChangeValue, int tag, bool notifyChange = true)
	{
		if (!Mathf.Approximately(dynamicExtraChangeValue.GetValue(tag), _extraChangeValue))
		{
			dynamicExtraChangeValue.SetValue(tag, _extraChangeValue);
			if (notifyChange)
			{
				m_dynamicBattlePropertyChangeEvent?.Invoke(id, EntitySyncBattleProperty.BattleAttrSubType.ExtraChangeValue);
			}
		}
	}

	public void SetDynamicChangePercent(float _percent, int tag, bool notifyChange = true)
	{
		if (!Mathf.Approximately(dynamicChangePercentValue.GetValue(tag), _percent))
		{
			dynamicChangePercentValue.SetValue(tag, _percent);
			if (notifyChange)
			{
				m_dynamicBattlePropertyChangeEvent?.Invoke(id, EntitySyncBattleProperty.BattleAttrSubType.ChangePercent);
			}
		}
	}

	public void SetIsReadOnly(bool _isReadOnly)
	{
		isReadOnly = _isReadOnly;
	}

	public void RefreshBaseProperty()
	{
		baseValue = externalBaseProperty * (1f + externalPercentValue) + externalExtraValue;
	}

	public int AddForceValue(float value)
	{
		m_forceIndex++;
		m_forceValues.set_Item(m_forceIndex, new ForceValue
		{
			forceIndex = m_forceIndex,
			value = value
		});
		RefreshForceValue();
		return m_forceIndex;
	}

	public void RemoveForceValue(int id)
	{
		if (m_forceValues.ContainsKey(id))
		{
			m_forceValues.Remove(id);
		}
		RefreshForceValue();
	}

	public BattleAttrbuteChangeInfo GetBattleAttributeChangeInfo()
	{
		if (GetPropertyValue(isRatio: false) == 0f)
		{
			return null;
		}
		BattleAttrbuteChangeInfo battleAttrbuteChangeInfo = ProtoFactory.Get<BattleAttrbuteChangeInfo>();
		battleAttrbuteChangeInfo.attrId = (uint)id;
		for (int i = 0; i < 7; i++)
		{
			EntitySyncBattleProperty.BattleAttrSubType battleAttrSubType = (EntitySyncBattleProperty.BattleAttrSubType)i;
			switch (battleAttrSubType)
			{
			case EntitySyncBattleProperty.BattleAttrSubType.BaseValue:
				if (externalBaseProperty != 0f)
				{
					BattleAttrValue battleAttrValue = ProtoFactory.Get<BattleAttrValue>();
					battleAttrValue.attrType = (uint)battleAttrSubType;
					battleAttrValue.value = externalBaseProperty;
					battleAttrbuteChangeInfo.attrValues.Add(battleAttrValue);
				}
				break;
			case EntitySyncBattleProperty.BattleAttrSubType.ExtraValue:
				if (externalExtraValue != 0f)
				{
					BattleAttrValue battleAttrValue = ProtoFactory.Get<BattleAttrValue>();
					battleAttrValue.attrType = (uint)battleAttrSubType;
					battleAttrValue.value = externalExtraValue;
					battleAttrbuteChangeInfo.attrValues.Add(battleAttrValue);
				}
				break;
			case EntitySyncBattleProperty.BattleAttrSubType.PercentValue:
				if (externalPercentValue != 0f)
				{
					BattleAttrValue battleAttrValue = ProtoFactory.Get<BattleAttrValue>();
					battleAttrValue.attrType = (uint)battleAttrSubType;
					battleAttrValue.value = externalPercentValue;
					battleAttrbuteChangeInfo.attrValues.Add(battleAttrValue);
				}
				break;
			case EntitySyncBattleProperty.BattleAttrSubType.BaseChangeValue:
				dynamicBaseChangeValue.ToSyncBattleAttributeChangeInfo(battleAttrbuteChangeInfo.attrValues, i);
				break;
			case EntitySyncBattleProperty.BattleAttrSubType.ExtraChangeValue:
				dynamicExtraChangeValue.ToSyncBattleAttributeChangeInfo(battleAttrbuteChangeInfo.attrValues, i);
				break;
			case EntitySyncBattleProperty.BattleAttrSubType.ChangePercent:
				dynamicChangePercentValue.ToSyncBattleAttributeChangeInfo(battleAttrbuteChangeInfo.attrValues, i);
				break;
			case EntitySyncBattleProperty.BattleAttrSubType.ForceValue:
			{
				BattleAttrValue battleAttrValue = ProtoFactory.Get<BattleAttrValue>();
				battleAttrValue.attrType = (uint)battleAttrSubType;
				battleAttrValue.value = forceValue;
				battleAttrbuteChangeInfo.attrValues.Add(battleAttrValue);
				break;
			}
			}
		}
		return battleAttrbuteChangeInfo;
	}

	float IBattlePropertyData.GetDynamicExtraChangeValue()
	{
		return dynamicExtraChangeValue.GetValue();
	}

	float IBattlePropertyData.GetDynamicChangePercentValue()
	{
		return dynamicChangePercentValue.GetValue();
	}
}
