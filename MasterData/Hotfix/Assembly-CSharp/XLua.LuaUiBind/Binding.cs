using System;
using Sirenix.OdinInspector;
using UnityEngine;

namespace XLua.LuaUiBind;

[Serializable]
public class Binding : ISearchFilterable
{
	[SerializeField]
	private string name = "";

	[SerializeField]
	public Component objectValue;

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	public bool IsMatch(string IEENFCGNHEG)
	{
		return Name.Equals(IEENFCGNHEG);
	}

	public override string ToString()
	{
		return "Name: " + Name + "    Value: " + objectValue.name;
	}
}
