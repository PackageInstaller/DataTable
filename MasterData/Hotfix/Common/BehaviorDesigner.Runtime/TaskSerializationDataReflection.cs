using System;
using Google.Protobuf.Reflection;

namespace BehaviorDesigner.Runtime;

public static class TaskSerializationDataReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static TaskSerializationDataReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChtUYXNrU2VyaWFsaXphdGlvbkRhdGEucHJvdG8SGEJlaGF2aW9yRGVzaWdu" + "ZXIuUnVudGltZSJ9ChZGaWVsZFNlcmlhbGl6YXRpb25EYXRhEhAKCHR5cGVO" + "YW1lGAEgAygJEhUKDWZpZWxkTmFtZUhhc2gYAiADKAUSEgoKc3RhcnRJbmRl" + "eBgDIAMoBRIUCgxkYXRhUG9zaXRpb24YBCADKAUSEAoIYnl0ZURhdGEYBSAB" + "KAwi/wEKFVRhc2tTZXJpYWxpemF0aW9uRGF0YRINCgV0eXBlcxgBIAMoCRIT" + "CgtwYXJlbnRJbmRleBgCIAMoBRISCgpzdGFydEluZGV4GAMgAygFEhoKEnZh" + "cmlhYmxlU3RhcnRJbmRleBgEIAMoBRJQChZmaWVsZFNlcmlhbGl6YXRpb25E" + "YXRhGAUgASgLMjAuQmVoYXZpb3JEZXNpZ25lci5SdW50aW1lLkZpZWxkU2Vy" + "aWFsaXphdGlvbkRhdGESGQoRSlNPTlNlcmlhbGl6YXRpb24YBiABKAkSDwoH" + "VmVyc2lvbhgHIAEoCRIUCgxiZWhhdmlvck5hbWUYCCABKAliBnByb3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(FieldSerializationData), FieldSerializationData.Parser, new string[5] { "TypeName", "FieldNameHash", "StartIndex", "DataPosition", "ByteData" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(TaskSerializationData), TaskSerializationData.Parser, new string[8] { "Types_", "ParentIndex", "StartIndex", "VariableStartIndex", "FieldSerializationData", "JSONSerialization", "Version", "BehaviorName" }, null, null, null, null)
		}));
	}
}
