using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;

namespace SimpleJson;

[GeneratedCode("simple-json", "1.0.0")]
[EditorBrowsable(EditorBrowsableState.Never)]
public class JsonArray : List<object>
{
	public JsonArray()
	{
	}

	public JsonArray(int p1)
		: base(p1)
	{
	}

	public override string ToString()
	{
		return SimpleJson.SerializeObject(this) ?? string.Empty;
	}
}
