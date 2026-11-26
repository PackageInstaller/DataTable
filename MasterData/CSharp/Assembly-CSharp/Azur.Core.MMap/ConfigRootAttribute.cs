using System;

namespace Azur.Core.MMap;

public class ConfigRootAttribute : Attribute
{
	public Type idType { get; private set; }

	public ConfigRootAttribute(Type idType = null)
	{
		this.idType = idType ?? typeof(int);
	}
}
