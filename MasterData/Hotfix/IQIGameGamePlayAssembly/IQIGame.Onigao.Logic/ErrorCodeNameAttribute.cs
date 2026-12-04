using System;

namespace IQIGame.Onigao.Logic;

[AttributeUsage(AttributeTargets.Field)]
public class ErrorCodeNameAttribute : Attribute
{
	public string name { get; set; }

	public ErrorCodeNameAttribute(string name)
	{
		this.name = name;
	}
}
