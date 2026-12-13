using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPetInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPetInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChdDb25maWdEYXRhUGV0SW5mby5wcm90bxIUQmxhY2tKYWNrLkNvbmZpZ0Rh\n            dGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZpbmUucHJv\n            dG8i7QEKEUNvbmZpZ0RhdGFQZXRJbmZvEgoKAklEGAIgASgFEgwKBEljb24Y\n            AyABKAkSDQoFSW1hZ2UYBCABKAkSDAoETW9kZRgFIAEoCRISCgpNb2RlbFNj\n            YWxlGAYgASgFEg4KBlJhcml0eRgHIAEoBRIQCghQbGF0Zm9ybRgIIAMoCRIa\n            ChJNb2RlbFN0YWdlUG9zUG9pbnQYCSABKAkSFwoPU3RhZ2VTaG93U2hhZG93\n            GAogASgIEg4KBklzSGlkZRgLIAEoCBISCgpOYW1lU3RyS2V5GAwgASgJEhIK\n            CkRlc2NTdHJLZXkYDSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPetInfo), ConfigDataPetInfo.Parser, new string[12]
			{
				"ID", "Icon", "Image", "Mode", "ModelScale", "Rarity", "Platform", "ModelStagePosPoint", "StageShowShadow", "IsHide",
				"NameStrKey", "DescStrKey"
			}, null, null, null)
		}));
	}
}
