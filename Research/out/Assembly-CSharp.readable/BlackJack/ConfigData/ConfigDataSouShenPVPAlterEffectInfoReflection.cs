using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenPVPAlterEffectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenPVPAlterEffectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhU291U2hlblBWUEFsdGVyRWZmZWN0SW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8i1wIKI0NvbmZpZ0RhdGFTb3VTaGVuUFZQ\r\n            QWx0ZXJFZmZlY3RJbmZvEgoKAklEGAIgASgFEg8KB2dyb3VwSWQYAyABKAUS\r\n            EwoLVmFsaWRQZXJpb2QYBCABKAUSUAoTQ2FyZEdyb3VwU2VsZWN0VHlwZRgF\r\n            IAEoDjIzLkJsYWNrSmFjay5Db25maWdEYXRhLlNvdVNoZW5QVlBDYXJkR3Jv\r\n            dXBTZWxlY3RUeXBlEhcKD1ByZUNhcmRHcm91cElkcxgGIAMoBRIdChVhdHRh\r\n            Y2tCYXR0bGVBc3NlcnRJZHMYByADKAUSHQoVZGVmZW5kQmF0dGxlQXNzZXJ0\r\n            SWRzGAggAygFEhgKEENhcmRDdXN0b21CdWZJZHMYCSADKAUSDAoESWNvbhgK\r\n            IAEoCRISCgpOYW1lU3RyS2V5GAsgASgJEhkKEURlc2NyaXB0aW9uU3RyS2V5\r\n            GAwgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenPVPAlterEffectInfo), ConfigDataSouShenPVPAlterEffectInfo.Parser, new string[11]
			{
				"ID", "groupId", "ValidPeriod", "CardGroupSelectType", "PreCardGroupIds", "attackBattleAssertIds", "defendBattleAssertIds", "CardCustomBufIds", "Icon", "NameStrKey",
				"DescriptionStrKey"
			}, null, null, null)
		}));
	}
}
