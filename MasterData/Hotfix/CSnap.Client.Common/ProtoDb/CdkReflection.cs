using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class CdkReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static CdkReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CgxkYi9jZGsucHJvdG8SCHByb3RvX2RiIpcCCghDREtHcm91cBIKCgJpZBgB" + "IAEoBBIQCghvcGVyYXRvchgCIAEoCRIOCgZwcmVmaXgYAyABKAkSEQoJdGlt" + "ZXN0YW1wGAQgASgDEg0KBWt0eXBlGAUgASgFEg0KBWNvdW50GAYgASgFEg4K" + "BmV4cGlyZRgHIAEoAxIsCgVpdGVtcxgIIAMoCzIdLnByb3RvX2RiLkNES0dy" + "b3VwLkl0ZW1zRW50cnkSDAoEbmFtZRgJIAEoCRIfCgRrZXlzGAogAygLMhEu" + "cHJvdG9fZGIuQ0RLRGF0YRIRCglzdGFydFRpbWUYCyABKAMaLAoKSXRlbXNF" + "bnRyeRILCgNrZXkYASABKAUSDQoFdmFsdWUYAiABKAM6AjgBIjsKB0NES0Rh" + "dGESCwoDa2V5GAEgASgJEhAKCHVzZWRVc2VyGAIgASgNEhEKCXVzZWRDb3Vu" + "dBgDIAEoBUITWhFweC9wcm90by9wcm90b19kYmIGcHJvdG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(CDKGroup), CDKGroup.Parser, new string[11]
			{
				"Id", "Operator", "Prefix", "Timestamp", "Ktype", "Count", "Expire", "Items", "Name", "Keys",
				"StartTime"
			}, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(CDKData), CDKData.Parser, new string[3] { "Key", "UsedUser", "UsedCount" }, null, null, null)
		}));
	}
}
