using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class CommonReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static CommonReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChNvYmplY3QvY29tbW9uLnByb3RvEgxwcm90b19vYmplY3QiKgoHVmVjdG9y" + "MxIJCgF4GAEgASgCEgkKAXkYAiABKAISCQoBehgDIAEoAiLAAQoHVGlwc1Bh" + "bRILCgN0eXAYASABKAUSCwoDc3RyGAIgASgJEgsKA2kzMhgDIAEoBRILCgNp" + "NjQYBCABKAMSIgoDcG9zGAUgASgLMhUucHJvdG9fb2JqZWN0LlZlY3RvcjMS" + "LwoFaXRlbXMYBiADKAsyIC5wcm90b19vYmplY3QuVGlwc1BhbS5JdGVtc0Vu" + "dHJ5GiwKCkl0ZW1zRW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVlGAIgASgD" + "OgI4ASIcCgpBcnJheUludDMyEg4KBmlkTGlzdBgBIAMoBSotCgxQYXRoTm9k" + "ZVR5cGUSEAoMUGF0aE5vZGVOb25lEAASCwoHT2ZmTGluaxABKpcBCg9USVBT" + "X1BBUkFNX1RZUEUSEAoMVElQU19QVF9Ob25lEAASEgoOVElQU19QVF9TVFJJ" + "TkcQARIVChFUSVBTX1BUX0lOVDMyX05VTRACEhUKEVRJUFNfUFRfSU5UNjRf" + "TlVNEAMSFAoQVElQU19QVF9JVEVNX01BUBAEEhoKFlRJUFNfUFRfQkVIQVZJ" + "T1JfTElNSVQQBSpBCg5BVFRSX0RBVEFfVFlQRRIOCgpBX0RfVF9Ob25lEAAS" + "DQoJQV9EX1RfSU5UEAESEAoMQV9EX1RfV2FuUGVyEAIqZQoMUkVGUkVTSF9U" + "WVBFEg8KC1JfVF9ERUZBVUxUEAASDAoIUl9UX0hPVVIQARILCgdSX1RfREFZ" + "EAISDAoIUl9UX1dFRUsQAxINCglSX1RfTU9OVEgQBBIMCghSX1RfWUVBUhAF" + "QhdaFXB4L3Byb3RvL3Byb3RvX29iamVjdGIGcHJvdG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(new Type[4]
		{
			typeof(PathNodeType),
			typeof(TIPS_PARAM_TYPE),
			typeof(ATTR_DATA_TYPE),
			typeof(REFRESH_TYPE)
		}, new GeneratedClrTypeInfo[3]
		{
			new GeneratedClrTypeInfo(typeof(Vector3), Vector3.Parser, new string[3] { "X", "Y", "Z" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TipsPam), TipsPam.Parser, new string[6] { "Typ", "Str", "I32", "I64", "Pos", "Items" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(ArrayInt32), ArrayInt32.Parser, new string[1] { "IdList" }, null, null, null)
		}));
	}
}
