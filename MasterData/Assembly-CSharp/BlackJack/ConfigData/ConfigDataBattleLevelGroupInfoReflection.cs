using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleLevelGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleLevelGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiRDb25maWdEYXRhQmF0dGxlTGV2ZWxHcm91cEluZm8ucHJvdG8SFEJsYWNr\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\n            YXRhRGVmaW5lLnByb3RvIpIBCh5Db25maWdEYXRhQmF0dGxlTGV2ZWxHcm91\n            cEluZm8SCgoCSUQYAiABKAUSMgoJR3JvdXBUeXBlGAMgASgOMh8uQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEuR3JvdXBUeXBlEgwKBEljb24YBCABKAkSDgoGVW5s\n            b2NrGAUgASgJEhIKCk5hbWVTdHJLZXkYBiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleLevelGroupInfo), ConfigDataBattleLevelGroupInfo.Parser, new string[5] { "ID", "GroupType", "Icon", "Unlock", "NameStrKey" }, null, null, null)
		}));
	}
}
