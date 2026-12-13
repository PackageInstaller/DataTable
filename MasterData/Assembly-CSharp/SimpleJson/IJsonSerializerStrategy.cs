using System;
using System.CodeDom.Compiler;

namespace SimpleJson;

[GeneratedCode("simple-json", "1.0.0")]
public interface IJsonSerializerStrategy
{
	bool TrySerializeNonPrimitiveObject(object _1, out object _1);

	object DeserializeObject(object _1, Type _1);
}
