using System;

namespace Lens.Gameplay.Tools;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
public class CsvColumnAttribute : Attribute
{
	public int index;

	public string describe;

	public string type;

	public string scope;

	public string version;

	public CsvColumnAttribute(int index, string describe, string type, string scope, string version = "")
	{
		this.index = index;
		this.describe = describe;
		this.type = type;
		this.scope = scope.ToLower();
		this.version = version ?? string.Empty;
	}
}
