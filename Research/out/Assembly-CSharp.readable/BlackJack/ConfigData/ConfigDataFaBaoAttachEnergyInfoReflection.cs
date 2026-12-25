using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFaBaoAttachEnergyInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFaBaoAttachEnergyInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhRmFCYW9BdHRhY2hFbmVyZ3lJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byKYAQofQ29uZmlnRGF0YUZhQmFvQXR0YWNoRW5l\r\n            cmd5SW5mbxIKCgJJRBgCIAEoBRI/Cg5DYXJyeVNsb3RQcm9wcxgDIAMoCzIn\r\n            LkJsYWNrSmFjay5Db25maWdEYXRhLkNhcnJ5U2xvdFByb3BJbmZvEg4KBlJ1\r\n            bGVJZBgEIAEoBRIYChBFZmZlY3REZXNjU3RyS2V5GAUgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFaBaoAttachEnergyInfo), ConfigDataFaBaoAttachEnergyInfo.Parser, new string[4] { "ID", "CarrySlotProps", "RuleId", "EffectDescStrKey" }, null, null, null)
		}));
	}
}
