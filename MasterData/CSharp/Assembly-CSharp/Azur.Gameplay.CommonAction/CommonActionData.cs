using System;
using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.CommonAction;

[Serializable]
public class CommonActionData : ICommonActionData
{
	public List<CommonActionParam<int>> intParams;

	public List<CommonActionParam<float>> floatParams;

	public List<CommonActionParam<bool>> boolParams;

	public List<CommonActionParam<string>> strParams;

	public List<CommonActionParam<Vector3>> vec3Params;

	public void ClearAll()
	{
		intParams?.Clear();
		floatParams?.Clear();
		boolParams?.Clear();
		strParams?.Clear();
		vec3Params?.Clear();
	}

	public bool GetParamInt(string name, out int value)
	{
		value = 0;
		if (intParams == null)
		{
			return false;
		}
		for (int i = 0; i < intParams.Count; i++)
		{
			if (intParams.get_Item(i).name == name)
			{
				value = intParams.get_Item(i).value;
				return true;
			}
		}
		return false;
	}

	public bool GetParamStr(string name, out string value)
	{
		value = null;
		if (strParams == null)
		{
			return false;
		}
		for (int i = 0; i < strParams.Count; i++)
		{
			if (strParams.get_Item(i).name == name)
			{
				value = strParams.get_Item(i).value;
				return true;
			}
		}
		return false;
	}

	public bool GetParamBool(string name, out bool value)
	{
		value = false;
		if (boolParams == null)
		{
			return false;
		}
		for (int i = 0; i < boolParams.Count; i++)
		{
			if (boolParams.get_Item(i).name == name)
			{
				value = boolParams.get_Item(i).value;
				return true;
			}
		}
		return false;
	}

	public bool GetParamFloat(string name, out float value)
	{
		value = 0f;
		if (floatParams == null)
		{
			return false;
		}
		for (int i = 0; i < floatParams.Count; i++)
		{
			if (floatParams.get_Item(i).name == name)
			{
				value = floatParams.get_Item(i).value;
				return true;
			}
		}
		return false;
	}

	public bool GetParamVec3(string name, out Vector3 value)
	{
		value = default;
		if (vec3Params == null)
		{
			return false;
		}
		for (int i = 0; i < vec3Params.Count; i++)
		{
			if (vec3Params.get_Item(i).name == name)
			{
				value = vec3Params.get_Item(i).value;
				return true;
			}
		}
		return false;
	}

	public void SetParamInt(string paramName, int paramValue)
	{
		if (intParams == null)
		{
			intParams = new List<CommonActionParam<int>>();
		}
		for (int i = 0; i < intParams.Count; i++)
		{
			if (intParams.get_Item(i).name == paramName)
			{
				CommonActionParam<int> value = intParams.get_Item(i);
				value.value = paramValue;
				intParams.set_Item(i, value);
				return;
			}
		}
		intParams.Add(new CommonActionParam<int>
		{
			name = paramName,
			value = paramValue
		});
	}

	public void SetParamStr(string paramName, string paramValue)
	{
		if (strParams == null)
		{
			strParams = new List<CommonActionParam<string>>();
		}
		for (int i = 0; i < strParams.Count; i++)
		{
			if (strParams.get_Item(i).name == paramName)
			{
				CommonActionParam<string> value = strParams.get_Item(i);
				value.value = paramValue;
				strParams.set_Item(i, value);
				return;
			}
		}
		strParams.Add(new CommonActionParam<string>
		{
			name = paramName,
			value = paramValue
		});
	}

	public void SetParamBool(string paramName, bool paramValue)
	{
		if (boolParams == null)
		{
			boolParams = new List<CommonActionParam<bool>>();
		}
		for (int i = 0; i < boolParams.Count; i++)
		{
			if (boolParams.get_Item(i).name == paramName)
			{
				CommonActionParam<bool> value = boolParams.get_Item(i);
				value.value = paramValue;
				boolParams.set_Item(i, value);
				return;
			}
		}
		boolParams.Add(new CommonActionParam<bool>
		{
			name = paramName,
			value = paramValue
		});
	}

	public void SetParamFloat(string paramName, float paramValue)
	{
		if (floatParams == null)
		{
			floatParams = new List<CommonActionParam<float>>();
		}
		for (int i = 0; i < floatParams.Count; i++)
		{
			if (floatParams.get_Item(i).name == paramName)
			{
				CommonActionParam<float> value = floatParams.get_Item(i);
				value.value = paramValue;
				floatParams.set_Item(i, value);
				return;
			}
		}
		floatParams.Add(new CommonActionParam<float>
		{
			name = paramName,
			value = paramValue
		});
	}

	public void SetParamVec3(string paramName, Vector3 paramValue)
	{
		if (vec3Params == null)
		{
			vec3Params = new List<CommonActionParam<Vector3>>();
		}
		for (int i = 0; i < vec3Params.Count; i++)
		{
			if (vec3Params.get_Item(i).name == paramName)
			{
				CommonActionParam<Vector3> value = vec3Params.get_Item(i);
				value.value = paramValue;
				vec3Params.set_Item(i, value);
				return;
			}
		}
		vec3Params.Add(new CommonActionParam<Vector3>
		{
			name = paramName,
			value = paramValue
		});
	}

	public void SaveAsset()
	{
		throw new NotImplementedException();
	}

	public bool GetEditorDirty()
	{
		throw new NotImplementedException();
	}
}
