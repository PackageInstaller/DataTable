using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataNoviceMissionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataNoviceMissionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhTm92aWNlTWlzc2lvbkluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvImwKG0NvbmZpZ0RhdGFOb3ZpY2VNaXNzaW9uSW5mbxIK\r\n            CgJJRBgCIAEoBRITCgtBY2NlcHRRdWVzdBgDIAMoBRIUCgxBY3RpdmF0ZVRp\r\n            bWUYBCABKAUSFgoORGVhY3RpdmF0ZVRpbWUYBSABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataNoviceMissionInfo), ConfigDataNoviceMissionInfo.Parser, new string[4] { "ID", "AcceptQuest", "ActivateTime", "DeactivateTime" }, null, null, null)
		}));
	}
}
