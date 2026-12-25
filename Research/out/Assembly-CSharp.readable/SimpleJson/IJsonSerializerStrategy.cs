using System;
using System.CodeDom.Compiler;

namespace SimpleJson;

[GeneratedCode("simple-json", "1.0.0")]
public interface IJsonSerializerStrategy
{
	bool TrySerializeNonPrimitiveObject(object p1, out object p2);

	object DeserializeObject(object p1, Type p2);
}
