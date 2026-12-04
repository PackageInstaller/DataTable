using System;
using System.Collections.Generic;
using IQIGame.Extension;

namespace IQIGame.Onigao.GamePlay;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public class EntityGenPrebindAttribute : Attribute
{
	public static readonly List<Type> spePluginTypes = new List<Type> { typeof(OperableCharacter) };

	public string Name { get; }

	public EntityGenPrebindAttribute(string name)
	{
		Name = name;
	}
}
