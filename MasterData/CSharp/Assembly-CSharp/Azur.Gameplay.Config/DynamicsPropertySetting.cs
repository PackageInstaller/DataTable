using System;
using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.Config;

[CreateAssetMenu(fileName = "DynamicsPropertySetting", menuName = "Gameplay/DynamicsPropertySetting")]
public class DynamicsPropertySetting : ScriptableObject
{
	[Serializable]
	public struct IntData
	{
		public string name;

		public int value;
	}

	[Serializable]
	public struct StringData
	{
		public string name;

		public string value;
	}

	[Serializable]
	public struct BoolData
	{
		public string name;

		public bool value;
	}

	[Serializable]
	public struct FloatData
	{
		public string name;

		public float value;
	}

	public List<IntData> GraphDesignIntParam = new List<IntData>();

	public List<StringData> GraphDesignStringParam = new List<StringData>();

	public List<BoolData> GraphDesignBoolParam = new List<BoolData>();

	public List<FloatData> GraphDesignFloatParam = new List<FloatData>();

	public IReadOnlyList<IntData> GetIntDatas => GraphDesignIntParam;

	public IReadOnlyList<StringData> GetStringDatas => GraphDesignStringParam;

	public IReadOnlyList<BoolData> GetBoolDatas => GraphDesignBoolParam;

	public IReadOnlyList<FloatData> GetFloatDatas => GraphDesignFloatParam;

	public void SetToPropertyVariable(IPropertyVariable propertyVariable)
	{
		if (propertyVariable != null)
		{
			for (int i = 0; i < GetBoolDatas.Count; i++)
			{
				propertyVariable.SetConfigData(GetBoolDatas.get_Item(i).name, GetBoolDatas.get_Item(i).value);
			}
			for (int j = 0; j < GetFloatDatas.Count; j++)
			{
				propertyVariable.SetConfigData(GetFloatDatas.get_Item(j).name, GetFloatDatas.get_Item(j).value);
			}
			for (int k = 0; k < GetIntDatas.Count; k++)
			{
				propertyVariable.SetConfigData(GetIntDatas.get_Item(k).name, GetIntDatas.get_Item(k).value);
			}
			for (int l = 0; l < GetStringDatas.Count; l++)
			{
				propertyVariable.SetConfigData(GetStringDatas.get_Item(l).name, GetStringDatas.get_Item(l).value);
			}
		}
	}
}
