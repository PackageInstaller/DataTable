using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenPVPSeasonInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenPVPSeasonInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhU291U2hlblBWUFNlYXNvbkluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIuYBCh5Db25maWdEYXRhU291U2hlblBWUFNlYXNv\r\n            bkluZm8SCgoCSUQYAiABKAUSFwoPU2Vhc29uU3RhcnRUaW1lGAMgASgJEhUK\r\n            DVNlYXNvbkVuZFRpbWUYBCABKAkSRAoNQ2FyZEdyb3VwVHlwZRgFIAEoDjIt\r\n            LkJsYWNrSmFjay5Db25maWdEYXRhLlNvdVNoZW5QVlBDYXJkR3JvdXBUeXBl\r\n            EhUKDUFsdGVyRWZmZWN0SWQYBiABKAUSFwoPUHJlQ2FyZEdyb3VwSWRzGAcg\r\n            AygFEhIKCkRlc2NTdHJLZXkYCCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenPVPSeasonInfo), ConfigDataSouShenPVPSeasonInfo.Parser, new string[7] { "ID", "SeasonStartTime", "SeasonEndTime", "CardGroupType", "AlterEffectId", "PreCardGroupIds", "DescStrKey" }, null, null, null)
		}));
	}
}
