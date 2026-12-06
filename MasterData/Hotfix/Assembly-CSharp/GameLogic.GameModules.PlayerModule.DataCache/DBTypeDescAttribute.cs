using System;

namespace GameLogic.GameModules.PlayerModule.DataCache;

[AttributeUsage(AttributeTargets.Field)]
public class DBTypeDescAttribute : Attribute
{
	public string Name { get; set; }

	public DBTypeDescAttribute(string name)
	{
		Name = name;
	}
}
