using System;
using IQIGame.Rendering;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
public class IQIGameSignAttribute : Attribute
{
	public string name;

	public GameRender.PropertyType type;

	public int guiSign = 1;

	public string overrideField;

	public IQIGameSignAttribute(string n, GameRender.PropertyType t = GameRender.PropertyType.None, int sign = 1, string field = null)
	{
		name = n;
		type = t;
		guiSign = sign;
		overrideField = field;
	}
}
