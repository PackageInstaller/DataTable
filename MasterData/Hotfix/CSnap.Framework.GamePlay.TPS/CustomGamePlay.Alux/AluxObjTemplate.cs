using System;
using UnityEngine;

namespace CustomGamePlay.Alux;

public class AluxObjTemplate : Attribute
{
	public Type[] Dependencies;

	public AluxObjTemplate(params Type[] dependencies)
	{
		Dependencies = dependencies;
	}

	public bool Check(GameObject gameObject)
	{
		Type[] dependencies = Dependencies;
		foreach (Type type in dependencies)
		{
			if (!gameObject.GetComponent(type))
			{
				return false;
			}
		}
		return true;
	}
}
