using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataClimbTowerTreaureBoxEventInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataClimbTowerTreaureBoxEventInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ci1Db25maWdEYXRhQ2xpbWJUb3dlclRyZWF1cmVCb3hFdmVudEluZm8ucHJv\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIkUKJ0NvbmZpZ0RhdGFDbGltYlRv\n            d2VyVHJlYXVyZUJveEV2ZW50SW5mbxIKCgJJRBgCIAEoBRIOCgZSZXdhcmQY\n            AyABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataClimbTowerTreaureBoxEventInfo), ConfigDataClimbTowerTreaureBoxEventInfo.Parser, new string[2] { "ID", "Reward" }, null, null, null)
		}));
	}
}
