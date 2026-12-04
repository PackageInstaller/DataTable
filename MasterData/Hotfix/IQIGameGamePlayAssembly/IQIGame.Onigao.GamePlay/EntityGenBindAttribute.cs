using System;

namespace IQIGame.Onigao.GamePlay;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public class EntityGenBindAttribute : Attribute
{
	public string Name { get; }

	public EntityGenBindAttribute(string name)
	{
		Name = name;
	}
}
