using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataDelegateMissionSlotInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataDelegateMissionSlotInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhRGVsZWdhdGVNaXNzaW9uU2xvdEluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIkwKIUNvbmZpZ0RhdGFEZWxlZ2F0ZU1pc3Np\r\n            b25TbG90SW5mbxIKCgJJRBgCIAEoBRINCgVMZXZlbBgDIAEoBRIMCgRTbG90\r\n            GAQgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDelegateMissionSlotInfo), ConfigDataDelegateMissionSlotInfo.Parser, new string[3] { "ID", "Level", "Slot" }, null, null, null)
		}));
	}
}
