using System;
using System.Collections.Generic;
using UnityEngine;

public class ArmyStatusBaseModel
{
	private Dictionary<AttributeType, float> _arrAttributeOriginValue = new Dictionary<AttributeType, float>();

	private Dictionary<AttributeType, float> _arrAttributeDynamicValue = new Dictionary<AttributeType, float>();

	protected void InitAttribute(AttributeType type, float value)
	{
		_arrAttributeOriginValue.set_Item(type, value);
		_arrAttributeDynamicValue.set_Item(type, value);
	}

	public void SetOrigin(AttributeType type, int value)
	{
		int dynamic = GetDynamic(type);
		_arrAttributeOriginValue.set_Item(type, Convert.ToSingle(value));
	}

	public void SetDynamic(AttributeType type, int value)
	{
		int dynamic = GetDynamic(type);
		_arrAttributeDynamicValue.set_Item(type, Convert.ToSingle(value));
		BattleEventSystem.Inst.DispatchUnitAttributeEvent(type, (this as BaseUnitModel).dynamicId, dynamic);
	}

	public string GetDynamicSerializeStr()
	{
		return WMJson.Serialize(_arrAttributeDynamicValue);
	}

	public void DynamicDeserialize(string dynamicStr)
	{
		Dictionary<string, object> dictionary = WMJson.Deserialize(dynamicStr) as Dictionary<string, object>;
		foreach (KeyValuePair<string, object> item in dictionary)
		{
			AttributeType key = (AttributeType)Enum.Parse(typeof(AttributeType), item.Key);
			float value = float.Parse(item.Value.ToString());
			_arrAttributeDynamicValue.set_Item(key, value);
		}
	}

	public int GetOrigin(AttributeType type)
	{
		return GetAttribute(_arrAttributeOriginValue, type);
	}

	public int GetDynamic(AttributeType type)
	{
		return GetAttribute(_arrAttributeDynamicValue, type);
	}

	private int GetAttribute(Dictionary<AttributeType, float> dic, AttributeType type)
	{
		try
		{
			return Convert.ToInt32(dic.get_Item(type));
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Concat(new object[4] { "Convert attribute failed, type:", type, " ", ex }));
			return 0;
		}
	}

	public Dictionary<int, float> CopyOriginValue()
	{
		Dictionary<int, float> dictionary = new Dictionary<int, float>();
		foreach (KeyValuePair<AttributeType, float> item in _arrAttributeOriginValue)
		{
			dictionary.Add((int)item.Key, item.Value);
		}
		return dictionary;
	}

	public Dictionary<int, float> CopyDynamicValue()
	{
		Dictionary<int, float> dictionary = new Dictionary<int, float>();
		foreach (KeyValuePair<AttributeType, float> item in _arrAttributeDynamicValue)
		{
			dictionary.Add((int)item.Key, item.Value);
		}
		return dictionary;
	}
}
