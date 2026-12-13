using System;

public sealed class PocoMethodAttribute : Attribute
{
	public string Name { get; private set; }

	public PocoMethodAttribute(string _1)
	{
		Name = _1;
	}
}
